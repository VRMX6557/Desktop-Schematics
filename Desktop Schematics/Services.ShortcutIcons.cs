using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;

namespace MonitorPresets
{
    // Иконки ярлыков: только знак категории на прозрачном фоне.
    public static class ShortcutIcons
    {
        public static bool TransparentBackground = true;

        const string DarkAccent = "#FF58B6FF";
        const string DarkSun = "#FFD35C";
        const string DarkMoon = "#FFC9AEFF";
        const string DarkNeutral = "#FFC8C8CE";
        const string LightAccent = "#FF0E6FAE";
        const string LightSun = "#FF995F00";
        const string LightMoon = "#FF6A3FB0";
        const string LightNeutral = "#FF404048";

        public static string GlyphFor(string category)
        {
            if (category == ShortcutStore.Profile) return "\u25A3";
            if (category == ShortcutStore.Scheme) return "\u25A4";
            if (category == ShortcutStore.Icons) return "\u25C6";
            if (category == ShortcutStore.Windows) return "\u25E7";
            return "\u25A3";
        }

        public static string[] SchemeColors(ShortcutEntry entry)
        {
            bool light = string.Equals(AppSettings.EffectiveTheme, "light", StringComparison.OrdinalIgnoreCase);
            string sun = light ? LightSun : DarkSun;
            string moon = light ? LightMoon : DarkMoon;
            string neutral = light ? LightNeutral : DarkNeutral;

            Scheme scheme = SchemeStore.LoadAll().FirstOrDefault(s => s.name == entry.Name);
            if (scheme == null) return new string[] { neutral };

            bool HasBrightnessData = scheme.HasBrightnessData;
            bool HasDimmingData = scheme.HasDimmingData;
            if (HasBrightnessData && HasDimmingData)
                return new string[] { sun, moon };
            if (HasBrightnessData)
                return new string[] { sun };
            if (HasDimmingData)
                return new string[] { moon };
            return new string[] { neutral };
        }

        public static string Ensure(ShortcutEntry entry)
        {
            return Ensure(entry, false);
        }

        public static string Ensure(ShortcutEntry entry, bool force)
        {
            string dir = Path.Combine(Tools.Root, "shortcut-icons");
            Directory.CreateDirectory(dir);
            string path = Path.Combine(dir, Tools.SafeName(entry.Id) + ".ico");
            if (File.Exists(path) && !force) return path;

            using (Bitmap bitmap = BuildIcon(entry))
                WriteIco(bitmap, path);
            return path;
        }

        public static Bitmap BuildIcon(ShortcutEntry entry)
        {
            string glyph = GlyphFor(entry.Category);
            string[] colors = entry.Category == ShortcutStore.Scheme
                ? SchemeColors(entry)
                : new string[] { string.Equals(AppSettings.EffectiveTheme, "light", StringComparison.OrdinalIgnoreCase) ? LightAccent : DarkAccent };

            Bitmap bitmap = new Bitmap(32, 32, PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(bitmap))
            {
                g.Clear(Color.Transparent);
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                using (Font font = new Font("Segoe UI Symbol", 26f, FontStyle.Regular, GraphicsUnit.Pixel))
                using (StringFormat format = new StringFormat())
                {
                    format.Alignment = StringAlignment.Center;
                    format.LineAlignment = StringAlignment.Center;
                    Rectangle bounds = new Rectangle(0, 0, 32, 32);
                    if (colors.Length == 2)
                    {
                        g.SetClip(new Rectangle(0, 0, 16, 32));
                        g.DrawString(glyph, font, BrushFor(colors[0]), bounds, format);
                        g.SetClip(new Rectangle(16, 0, 16, 32));
                        g.DrawString(glyph, font, BrushFor(colors[1]), bounds, format);
                        g.ResetClip();
                    }
                    else
                    {
                        g.DrawString(glyph, font, BrushFor(colors[0]), bounds, format);
                    }
                }
            }
            return bitmap;
        }

        public static void InvalidateAll()
        {
            string dir = Path.Combine(Tools.Root, "shortcut-icons");
            if (!Directory.Exists(dir)) return;
            foreach (string path in Directory.GetFiles(dir, "*.ico"))
            {
                try { File.Delete(path); }
                catch (Exception ex) { Log.Write("shortcut icon cleanup error: " + ex.Message); }
            }
        }

        public static Color ColorFor(string hex)
        {
            return ColorTranslator.FromHtml(hex);
        }

        static Brush BrushFor(string hex)
        {
            return new SolidBrush(ColorFor(hex));
        }

        static void WriteIco(Bitmap bitmap, string path)
        {
            byte[] png;
            using (MemoryStream stream = new MemoryStream())
            {
                bitmap.Save(stream, ImageFormat.Png);
                png = stream.ToArray();
            }
            using (FileStream file = new FileStream(path, FileMode.Create, FileAccess.Write))
            using (BinaryWriter writer = new BinaryWriter(file))
            {
                writer.Write((short)0);
                writer.Write((short)1);
                writer.Write((short)1);
                writer.Write((byte)32);
                writer.Write((byte)32);
                writer.Write((byte)0);
                writer.Write((byte)0);
                writer.Write((short)1);
                writer.Write((short)32);
                writer.Write(png.Length);
                writer.Write(22);
                writer.Write(png);
            }
        }
    }
}
