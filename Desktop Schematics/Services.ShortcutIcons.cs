using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Brush = System.Windows.Media.Brush;
using Pen = System.Windows.Media.Pen;
using Point = System.Windows.Point;
using SolidColorBrush = System.Windows.Media.SolidColorBrush;
using Color = System.Drawing.Color;

namespace MonitorPresets
{
    // Иконки ярлыков: векторные знаки категорий из Themes/Common.xaml,
    // те же, что приложение показывает в списках, на прозрачном фоне.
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

        // Зеркало геометрий из Themes/Common.xaml — используется только тогда,
        // когда WPF-приложение ещё не создано (например, в харнесе).
        const string ProfileMarkGeometry = "M1.2,2.2 L4.6,2.2 L4.6,9.8 L1.2,9.8 Z M7.4,2.2 L10.8,2.2 L10.8,9.8 L7.4,9.8 Z M4.6,4.6 L6,6 L7.4,4.6 M4.6,7.4 L6,6 L7.4,7.4";
        const string SchemeMarkGeometry = "M1,1.5 L11,1.5 L11,8.5 L1,8.5 Z M4,10.5 L8,10.5 M6,8.5 L6,10.5";
        const string IconMarkGeometry = "M1,1 L5,1 L5,5 L1,5 Z M7,1 L11,1 L11,5 L7,5 Z M1,7 L5,7 L5,11 L1,11 Z M7,7 L11,7 L11,11 L7,11 Z";
        const string WindowMarkGeometry = "M4.5,1 L11,1 L11,7.5 L4.5,7.5 Z M1,4.5 L1,11 L7.5,11";

        static NameKind KindFor(string category)
        {
            if (category == ShortcutStore.Profile) return NameKind.Profile;
            if (category == ShortcutStore.Scheme) return NameKind.Scheme;
            if (category == ShortcutStore.Icons) return NameKind.Icon;
            if (category == ShortcutStore.Windows) return NameKind.Window;
            return NameKind.Profile;
        }

        static string FallbackGeometry(NameKind kind)
        {
            if (kind == NameKind.Scheme) return SchemeMarkGeometry;
            if (kind == NameKind.Icon) return IconMarkGeometry;
            if (kind == NameKind.Window) return WindowMarkGeometry;
            return ProfileMarkGeometry;
        }

        public static Geometry GeometryFor(string category)
        {
            NameKind kind = KindFor(category);
            Geometry geometry = null;
            Application app = Application.Current;
            if (app != null) geometry = MarkVisual.GeometryFor(null, kind);
            if (geometry == null) geometry = Geometry.Parse(FallbackGeometry(kind));
            return geometry;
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

        static Brush BrushForEntry(ShortcutEntry entry)
        {
            Application app = Application.Current;
            if (app != null)
            {
                if (entry.Category == ShortcutStore.Scheme)
                {
                    Scheme scheme = SchemeStore.LoadAll().FirstOrDefault(s => s.name == entry.Name);
                    MarkedName mark = NameMarks.SchemeName(entry.Name ?? "",
                        scheme != null && scheme.HasBrightnessData,
                        scheme != null && scheme.HasDimmingData);
                    object converted = new SchemeIconBrushConverter().Convert(
                        mark, typeof(Brush), null, CultureInfo.CurrentCulture);
                    Brush schemeBrush = converted as Brush;
                    if (schemeBrush != null) return schemeBrush;
                }
                else
                {
                    Brush accent = app.TryFindResource("ApplyIconGlyph") as Brush;
                    if (accent != null) return accent;
                }
            }

            string[] colors = entry.Category == ShortcutStore.Scheme
                ? SchemeColors(entry)
                : new string[] { string.Equals(AppSettings.EffectiveTheme, "light", StringComparison.OrdinalIgnoreCase) ? LightAccent : DarkAccent };
            if (colors.Length == 2) return TwoTone(MediaColor(ColorFor(colors[0])), MediaColor(ColorFor(colors[1])));
            return new SolidColorBrush(MediaColor(ColorFor(colors[0])));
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
            Geometry geometry = GeometryFor(entry.Category);
            Brush brush = BrushForEntry(entry);

            const int size = 32;
            const double padding = 2.0;
            double scale = (size - padding * 2.0) / 12.0;

            RenderTargetBitmap target = new RenderTargetBitmap(size, size, 96, 96, PixelFormats.Pbgra32);
            DrawingVisual visual = new DrawingVisual();
            using (DrawingContext context = visual.RenderOpen())
            {
                Geometry scaled = geometry.Clone();
                TransformGroup group = new TransformGroup();
                group.Children.Add(new ScaleTransform(scale, scale));
                scaled.Transform = group;
                context.PushTransform(new TranslateTransform(padding, padding));
                context.DrawGeometry(null, new Pen(brush, 1.2 * scale), scaled);
                context.Pop();
            }
            target.Render(visual);

            PngBitmapEncoder encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(target));
            using (MemoryStream stream = new MemoryStream())
            {
                encoder.Save(stream);
                stream.Position = 0;
                return new Bitmap(stream);
            }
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

        static System.Windows.Media.Color MediaColor(Color color)
        {
            return System.Windows.Media.Color.FromArgb(color.A, color.R, color.G, color.B);
        }

        static LinearGradientBrush TwoTone(System.Windows.Media.Color sunColor, System.Windows.Media.Color moonColor)
        {
            LinearGradientBrush brush = new LinearGradientBrush();
            brush.StartPoint = new Point(0, 0.5);
            brush.EndPoint = new Point(1, 0.5);
            brush.GradientStops.Add(new GradientStop(sunColor, 0.0));
            brush.GradientStops.Add(new GradientStop(sunColor, 0.5));
            brush.GradientStops.Add(new GradientStop(moonColor, 0.5));
            brush.GradientStops.Add(new GradientStop(moonColor, 1.0));
            return brush;
        }

        public static void WriteIco(Bitmap bitmap, string path)
        {
            // One PNG frame per size. 256 stays a PNG (allowed by the ICO format).
            int[] sizes = new int[] { 16, 32, 48, 256 };
            byte[][] frames = new byte[sizes.Length][];
            for (int i = 0; i < sizes.Length; i++)
            {
                using (Bitmap frame = new Bitmap(bitmap, new System.Drawing.Size(sizes[i], sizes[i])))
                using (MemoryStream stream = new MemoryStream())
                {
                    frame.Save(stream, ImageFormat.Png);
                    frames[i] = stream.ToArray();
                }
            }
            using (FileStream file = new FileStream(path, FileMode.Create, FileAccess.Write))
            using (BinaryWriter writer = new BinaryWriter(file))
            {
                writer.Write((short)0);
                writer.Write((short)1);
                writer.Write((short)sizes.Length);
                int offset = 6 + 16 * sizes.Length;
                for (int i = 0; i < sizes.Length; i++)
                {
                    writer.Write((byte)sizes[i]);
                    writer.Write((byte)sizes[i]);
                    writer.Write((byte)0);
                    writer.Write((byte)0);
                    writer.Write((short)1);
                    writer.Write((short)32);
                    writer.Write(frames[i].Length);
                    writer.Write(offset);
                    offset += frames[i].Length;
                }
                for (int i = 0; i < sizes.Length; i++) writer.Write(frames[i]);
            }
        }
    }
}
