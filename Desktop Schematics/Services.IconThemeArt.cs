using System;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;

namespace MonitorPresets
{
    // Извлечение исходной иконки .lnk, тонировка по шаблону темы и кэш результата.
    public static class IconThemeArt
    {
        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        static extern int ExtractIconEx(string file, int index,
                                        out IntPtr large, out IntPtr small, uint count);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool DestroyIcon(IntPtr handle);

        public static void SplitIconLocation(string location, out string path, out int index)
        {
            path = "";
            index = 0;
            if (string.IsNullOrEmpty(location)) return;

            string text = location.Trim();
            int comma = text.LastIndexOf(',');
            if (comma > 0)
            {
                string tail = text.Substring(comma + 1).Trim();
                int parsed;
                if (int.TryParse(tail, out parsed))
                {
                    index = parsed;
                    text = text.Substring(0, comma).Trim();
                }
            }
            if (text.Length >= 2 && text[0] == '"' && text[text.Length - 1] == '"')
                text = text.Substring(1, text.Length - 2);
            path = text;
        }

        public static Bitmap Extract(string location)
        {
            string path;
            int index;
            SplitIconLocation(location, out path, out index);
            if (string.IsNullOrEmpty(path)) return null;
            path = Environment.ExpandEnvironmentVariables(path);
            if (!File.Exists(path)) return null;

            IntPtr large = IntPtr.Zero;
            IntPtr small = IntPtr.Zero;
            try
            {
                if (ExtractIconEx(path, index, out large, out small, 1) <= 0) return null;
                IntPtr chosen = large != IntPtr.Zero ? large : small;
                if (chosen == IntPtr.Zero) return null;
                using (Icon icon = Icon.FromHandle(chosen))
                    return new Bitmap(icon.ToBitmap());
            }
            catch
            {
                return null;
            }
            finally
            {
                if (large != IntPtr.Zero) DestroyIcon(large);
                if (small != IntPtr.Zero && small != large) DestroyIcon(small);
            }
        }

        public static Bitmap Tint(Bitmap source, IconThemeEntry theme)
        {
            if (theme != null && string.Equals(theme.Mode, IconThemeStore.ModePlateGlyph,
                                              StringComparison.OrdinalIgnoreCase))
                return PlateTint(source, theme);

            const int size = 32;
            Bitmap result = new Bitmap(size, size, System.Drawing.Imaging.PixelFormat.Format32bppArgb);

            string accentHex = theme != null && !string.IsNullOrEmpty(theme.Accent)
                ? theme.Accent : "#FF58B6FF";
            string secondaryHex = theme != null && !string.IsNullOrEmpty(theme.Secondary)
                ? theme.Secondary : accentHex;
            Color accent = ColorTranslator.FromHtml(accentHex);
            Color secondary = ColorTranslator.FromHtml(secondaryHex);
            bool gradient = theme != null && theme.Gradient;
            int radius = theme == null ? 8 : theme.CornerRadius;
            if (radius < 0) radius = 0;
            if (radius > size / 2) radius = size / 2;
            int transparency = theme == null ? 100 : theme.Transparency;
            if (transparency < 0) transparency = 0;
            if (transparency > 100) transparency = 100;

            Color background = Color.FromArgb(0, 0, 0, 0);
            int backgroundAlpha = 0;
            if (theme != null && !string.IsNullOrEmpty(theme.Background))
            {
                background = ColorTranslator.FromHtml(theme.Background);
                backgroundAlpha = (int)Math.Round(background.A * (100 - transparency) / 100.0);
            }

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    if (!InsideRounded(x, y, size, radius)) continue;

                    Color pixel = Sample(source, x, y, size);
                    if (pixel.A == 0 && backgroundAlpha == 0) continue;

                    double luminance = (0.299 * pixel.R + 0.587 * pixel.G + 0.114 * pixel.B) / 255.0;
                    double factor = 0.55 + 0.45 * luminance;
                    Color tone = accent;
                    if (gradient && size > 1)
                        tone = Mix(accent, secondary, x / (double)(size - 1));

                    Color fg = Color.FromArgb(
                        pixel.A,
                        Clamp(tone.R * factor),
                        Clamp(tone.G * factor),
                        Clamp(tone.B * factor));

                    Color final = fg;
                    if (backgroundAlpha > 0)
                        final = Composite(fg, background, backgroundAlpha);
                    result.SetPixel(x, y, final);
                }
            }
            return result;
        }

        // PlateGlyph mode: rounded plate + recolor of the glyph silhouette.
        // The old Tint mode above is intentionally untouched.
        public static Bitmap PlateTint(Bitmap source, IconThemeEntry theme)
        {
            const int size = 32;
            Bitmap result = new Bitmap(size, size, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            string c1 = theme != null && !string.IsNullOrEmpty(theme.PlateColor1) ? theme.PlateColor1 : "#FF7850";
            string c2 = theme != null && !string.IsNullOrEmpty(theme.PlateColor2) ? theme.PlateColor2 : "#C82878";
            string gc = theme != null && !string.IsNullOrEmpty(theme.GlyphColor) ? theme.GlyphColor : "#FFFFFF";
            Color p1 = ColorTranslator.FromHtml(c1);
            Color p2 = ColorTranslator.FromHtml(c2);
            Color glyphColor = ColorTranslator.FromHtml(gc);
            bool grad = theme != null && theme.PlateGradient;
            int angle = theme == null ? 160 : theme.PlateAngle;
            int plateAlpha = Scale(theme == null ? 100 : theme.PlateOpacity);
            int glyphAlpha = Scale(theme == null ? 100 : theme.GlyphOpacity);
            int percent = theme == null ? 22 : theme.PlateRadiusPercent;
            if (percent < 0) percent = 0;
            if (percent > 50) percent = 50;
            int radius = size * percent / 100;
            int threshold = theme == null ? 128 : theme.MaskThreshold;
            if (threshold < 0) threshold = 0;
            if (threshold > 255) threshold = 255;
            bool alphaMask = AlphaMask(source);

            double rad = angle * System.Math.PI / 180.0;
            double dx = System.Math.Cos(rad);
            double dy = System.Math.Sin(rad);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    if (!InsideRounded(x, y, size, radius)) continue;
                    double t = 0.5 + ((x - (size - 1) / 2.0) * dx + (y - (size - 1) / 2.0) * dy) / size;
                    if (t < 0) t = 0;
                    if (t > 1) t = 1;
                    Color baseColor = grad ? Mix(p1, p2, t) : p1;
                    Color plate = Color.FromArgb(Clamp(baseColor.A * plateAlpha / 255.0), baseColor.R, baseColor.G, baseColor.B);
                    Color pixel = Sample(source, x, y, size);
                    bool isGlyph = alphaMask ? pixel.A > 0 : Luminance(pixel) * 255.0 >= threshold;
                    if (!isGlyph)
                    {
                        result.SetPixel(x, y, plate);
                        continue;
                    }
                    Color fg = Color.FromArgb(glyphAlpha, glyphColor.R, glyphColor.G, glyphColor.B);
                    result.SetPixel(x, y, Composite(fg, plate, plate.A));
                }
            }
            return result;
        }

        static int Scale(int percent)
        {
            if (percent < 0) percent = 0;
            if (percent > 100) percent = 100;
            return (int)System.Math.Round(255.0 * percent / 100.0);
        }

        static double Luminance(Color color)
        {
            return (0.299 * color.R + 0.587 * color.G + 0.114 * color.B) / 255.0;
        }

        static bool AlphaMask(Bitmap source)
        {
            if (source == null) return false;
            for (int y = 0; y < source.Height; y++)
                for (int x = 0; x < source.Width; x++)
                    if (source.GetPixel(x, y).A < 255) return true;
            return false;
        }

        public static string CachePath(IconThemeEntry theme, string sourceLocation)
        {
            StringBuilder seed = new StringBuilder();
            if (theme != null)
            {
                seed.Append(theme.Id ?? "").Append('|');
                seed.Append(theme.Name ?? "").Append('|');
                seed.Append(theme.Mode ?? "").Append('|');
                seed.Append(theme.PlateColor1 ?? "").Append('|');
                seed.Append(theme.PlateColor2 ?? "").Append('|');
                seed.Append(theme.GlyphColor ?? "").Append('|');
                seed.Append(theme.PlateGradient ? "1" : "0").Append('|');
                seed.Append(theme.PlateAngle).Append('|');
                seed.Append(theme.PlateOpacity).Append('|');
                seed.Append(theme.GlyphOpacity).Append('|');
                seed.Append(theme.PlateRadiusPercent).Append('|');
                seed.Append(theme.MaskThreshold).Append('|');
                seed.Append(theme.Accent ?? "").Append('|');
                seed.Append(theme.Accent ?? "").Append('|');
                seed.Append(theme.Secondary ?? "").Append('|');
                seed.Append(theme.Gradient ? "1" : "0").Append('|');
                seed.Append(theme.CornerRadius).Append('|');
                seed.Append(theme.Background ?? "").Append('|');
                seed.Append(theme.Transparency).Append('|');
            }
            seed.Append(sourceLocation ?? "");
            byte[] hash = MD5.Create().ComputeHash(Encoding.UTF8.GetBytes(seed.ToString()));
            string hex = BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
            return Path.Combine(Path.Combine(Tools.Root, "icon-theme-cache"), hex + ".ico");
        }

        static Color Sample(Bitmap source, int x, int y, int size)
        {
            if (source == null || source.Width == 0 || source.Height == 0)
                return Color.FromArgb(0, 0, 0, 0);
            int sx = source.Width <= size ? x : x * source.Width / size;
            int sy = source.Height <= size ? y : y * source.Height / size;
            if (sx >= source.Width) sx = source.Width - 1;
            if (sy >= source.Height) sy = source.Height - 1;
            return source.GetPixel(sx, sy);
        }

        static bool InsideRounded(int x, int y, int size, int radius)
        {
            if (radius <= 0) return true;
            int last = size - 1;
            bool left = x < radius;
            bool right = x > last - radius;
            bool top = y < radius;
            bool bottom = y > last - radius;
            if (!((left || right) && (top || bottom))) return true;

            int cx = left ? radius : last - radius;
            int cy = top ? radius : last - radius;
            double dx = x - cx;
            double dy = y - cy;
            return dx * dx + dy * dy <= radius * radius;
        }

        static Color Mix(Color a, Color b, double t)
        {
            return Color.FromArgb(
                Lerp(a.R, b.R, t),
                Lerp(a.G, b.G, t),
                Lerp(a.B, b.B, t));
        }

        static int Lerp(int a, int b, double t)
        {
            return Clamp(a + (b - a) * t);
        }

        static int Clamp(double value)
        {
            if (value < 0) return 0;
            if (value > 255) return 255;
            return (int)Math.Round(value);
        }

        static Color Composite(Color foreground, Color background, int backgroundAlpha)
        {
            double fa = foreground.A / 255.0;
            double ba = backgroundAlpha / 255.0;
            double outA = fa + ba * (1.0 - fa);
            if (outA <= 0) return Color.FromArgb(0, 0, 0, 0);
            double outR = (foreground.R * fa + background.R * ba * (1.0 - fa)) / outA;
            double outG = (foreground.G * fa + background.G * ba * (1.0 - fa)) / outA;
            double outB = (foreground.B * fa + background.B * ba * (1.0 - fa)) / outA;
            return Color.FromArgb(Clamp(outA * 255.0), Clamp(outR), Clamp(outG), Clamp(outB));
        }
    }
}
