using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;

namespace MonitorPresets
{
    // Общая логика предпросмотра. Используется вкладками «Пресеты», «Значки»,
    // «Окна» и «Профили», чтобы загрузка снимка, отрисовка мониторов и открытие
    // просмотрщика не дублировались в каждой вкладке.
    public static class PreviewHelper
    {
        // Путь снимка хранится рядом с самим изображением: по нему определяем,
        // можно ли переиспользовать уже декодированный и замороженный кадр.
        static readonly ConditionalWeakTable<BitmapImage, string> ShotPaths =
            new ConditionalWeakTable<BitmapImage, string>();

        public static BitmapImage LoadShot(string path, ref BitmapImage cache)
        {
            if (string.IsNullOrEmpty(path) || !File.Exists(path))
            {
                cache = null;
                return null;
            }
            if (cache != null)
            {
                string cached;
                if (ShotPaths.TryGetValue(cache, out cached) &&
                    string.Equals(cached, path, StringComparison.OrdinalIgnoreCase)) return cache;
            }
            try
            {
                BitmapImage img;
                using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    img = new BitmapImage();
                    img.BeginInit();
                    img.CacheOption = BitmapCacheOption.OnLoad;
                    img.StreamSource = fs;
                    img.EndInit();
                }
                img.Freeze();
                cache = img;
                ShotPaths.Remove(img);
                ShotPaths.Add(img, path);
                return img;
            }
            catch (Exception ex)
            {
                Log.Write("preview shot load: " + ex.Message);
                cache = null;
                return null;
            }
        }

        static Brush BuildMonitorBrush(CfgMonitor cm, BitmapImage shot, int sx, int sy, int sw, int sh)
        {
            if (shot == null || !cm.Enabled)
                return new SolidColorBrush(cm.Enabled
                    ? Color.FromArgb(0xB3, 0x3E, 0x3E, 0x42)
                    : Color.FromArgb(0xFF, 0x2A, 0x2A, 0x2E));
            double vx = (cm.PosX - sx) / (double)sw;
            double vy = (cm.PosY - sy) / (double)sh;
            double vw = cm.Width / (double)sw;
            double vh = cm.Height / (double)sh;
            vx = Math.Max(0, Math.Min(1, vx));
            vy = Math.Max(0, Math.Min(1, vy));
            vw = Math.Max(0, Math.Min(1 - vx, vw));
            vh = Math.Max(0, Math.Min(1 - vy, vh));
            if (vw <= 0 || vh <= 0)
                return new SolidColorBrush(Color.FromArgb(0xB3, 0x3E, 0x3E, 0x42));
            return new ImageBrush
            {
                ImageSource = shot,
                Stretch = Stretch.Fill,
                ViewboxUnits = BrushMappingMode.RelativeToBoundingBox,
                Viewbox = new Rect(vx, vy, vw, vh)
            };
        }

        // Рисует прямоугольники мониторов на canvas и возвращает текст подсказки.
        public static string RenderMonitors(Canvas canvas, Scheme scheme, string shotPath, bool labels,
            ref BitmapImage cache, Func<string, Brush> res)
        {
            canvas.Children.Clear();
            List<CfgMonitor> items = SchemeLayout.Load(scheme);
            if (items.Count == 0)
            {
                var watermark = new TextBlock
                {
                    Text = scheme == null ? "" : "Снимок конфигурации схемы отсутствует",
                    Foreground = res("FgDim")
                };
                Canvas.SetRight(watermark, 8);
                Canvas.SetBottom(watermark, 8);
                canvas.Children.Add(watermark);
                return scheme == null ? "" : "нет снимка конфигурации (.cfg)";
            }
            int on = items.Count(i => i.Enabled);
            string hint = items.Count + " " + Loc.T("мониторов, включено:") + " " + on;

            double cw = canvas.ActualWidth > 10 ? canvas.ActualWidth : (canvas.Width > 10 ? canvas.Width : 520);
            double ch = canvas.ActualHeight > 10 ? canvas.ActualHeight : 180;
            double minX = items.Min(i => i.PosX), minY = items.Min(i => i.PosY);
            double maxX = items.Max(i => i.PosX + i.Width), maxY = items.Max(i => i.PosY + i.Height);
            double scale = (cw - 30) / Math.Max(1, maxX - minX);

            BitmapImage shotImg = null;
            int sx = (int)minX, sy = (int)minY, sw = (int)Math.Max(1, maxX - minX), sh = (int)Math.Max(1, maxY - minY);
            if (scheme != null && !string.IsNullOrEmpty(shotPath))
            {
                int mx, my, mw, mh;
                if (DesktopCapture.LoadMeta(scheme.name, out mx, out my, out mw, out mh) && mw > 0 && mh > 0)
                {
                    sx = mx;
                    sy = my;
                    sw = mw;
                    sh = mh;
                }
                shotImg = LoadShot(shotPath, ref cache);
            }

            foreach (CfgMonitor cm in items)
            {
                double bw = Math.Max(24, cm.Width * scale), bh = Math.Max(20, cm.Height * scale);
                var box = new Border
                {
                    Width = bw,
                    Height = bh,
                    CornerRadius = new CornerRadius(4),
                    Background = BuildMonitorBrush(cm, shotImg, sx, sy, sw, sh),
                    BorderBrush = res(!cm.Enabled ? "FgDim" : cm.Primary ? "PrimaryCol" : "BorderCol"),
                    BorderThickness = new Thickness(cm.Enabled && cm.Primary ? 2 : 1)
                };
                var sp = new StackPanel { VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Center };
                sp.Children.Add(new TextBlock
                {
                    Text = cm.Label + (cm.Primary ? "  ★" : ""),
                    FontWeight = FontWeights.SemiBold,
                    TextAlignment = TextAlignment.Center,
                    TextWrapping = TextWrapping.Wrap,
                    MaxWidth = Math.Max(24, bw - 6)
                });
                sp.Children.Add(new TextBlock
                {
                    Text = cm.Width + "×" + cm.Height,
                    Foreground = res("FgDim"),
                    FontSize = 10,
                    HorizontalAlignment = HorizontalAlignment.Center
                });
                sp.Children.Add(new TextBlock
                {
                    Text = cm.PosX + ", " + cm.PosY,
                    Foreground = res("Accent"),
                    FontSize = 10,
                    HorizontalAlignment = HorizontalAlignment.Center
                });
                if (!cm.Enabled) sp.Children.Add(new TextBlock
                {
                    Text = "ВЫКЛЮЧЕН",
                    Foreground = res("FgDim"),
                    FontSize = 10,
                    HorizontalAlignment = HorizontalAlignment.Center
                });
                if (shotImg == null || labels)
                {
                    byte scrimAlpha = shotImg == null ? (byte)0xB3 : (cm.Enabled ? (byte)0x2E : (byte)0x00);
                    if (shotImg != null)
                    {
                        foreach (UIElement el in sp.Children)
                        {
                            TextBlock tb = el as TextBlock;
                            if (tb != null)
                                tb.Effect = new DropShadowEffect
                                {
                                    Color = Colors.Black,
                                    ShadowDepth = 1,
                                    BlurRadius = 2,
                                    Opacity = 0.95,
                                    Direction = 90
                                };
                        }
                    }
                    box.Child = new Border
                    {
                        Background = new SolidColorBrush(Color.FromArgb(scrimAlpha, 0x00, 0x00, 0x00)),
                        CornerRadius = new CornerRadius(2),
                        Padding = new Thickness(3, 2, 3, 2),
                        Child = sp
                    };
                }
                Canvas.SetLeft(box, (cm.PosX - minX) * scale + 15);
                Canvas.SetTop(box, (cm.PosY - minY) * scale + 15);
                canvas.Children.Add(box);
            }
            canvas.Height = Math.Max(ch, (maxY - minY) * scale + 30);
            return hint;
        }

        public static void OpenShot(Window owner, string path, string name, List<CfgMonitor> bounds,
            ShotViewer current, Action<ShotViewer> setViewer)
        {
            if (string.IsNullOrEmpty(path) || !File.Exists(path)) return;
            if (current != null && current.IsLoaded)
            {
                current.Activate();
                return;
            }
            if (current != null)
            {
                try { current.Close(); }
                catch (Exception ex) { Log.Write("preview shot close: " + ex.Message); }
                setViewer(null);
            }
            try
            {
                var v = new ShotViewer(path, name, bounds) { Owner = owner };
                v.Closed += delegate { setViewer(null); };
                setViewer(v);
                v.Show();
            }
            catch (Exception ex) { Log.Write("preview shot open: " + ex.Message); }
        }
    }
}
