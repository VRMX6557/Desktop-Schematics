using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace MonitorPresets
{
    // Оверлей прямоугольников мониторов поверх снимка рабочего стола.
    public partial class ShotViewer
    {
        // Прямоугольники мониторов поверх снимка. Координаты мониторов из .cfg
        // физические, поэтому переводим их в пиксели снимка по его метаданным.
        void BuildBoundsOverlay(Canvas overlay, BitmapImage bmp, string presetName, List<CfgMonitor> monitors)
        {
            if (monitors == null || monitors.Count == 0) return;

            int sx, sy, sw, sh;
            if (!DesktopCapture.LoadMeta(presetName, out sx, out sy, out sw, out sh) || sw <= 0 || sh <= 0)
            {
                sx = monitors[0].PosX;
                sy = monitors[0].PosY;
                int right = sx + monitors[0].Width, bottom = sy + monitors[0].Height;
                foreach (CfgMonitor cm in monitors)
                {
                    sx = Math.Min(sx, cm.PosX);
                    sy = Math.Min(sy, cm.PosY);
                    right = Math.Max(right, cm.PosX + cm.Width);
                    bottom = Math.Max(bottom, cm.PosY + cm.Height);
                }
                sw = Math.Max(1, right - sx);
                sh = Math.Max(1, bottom - sy);
            }

            double kx = (double)bmp.PixelWidth / sw;
            double ky = (double)bmp.PixelHeight / sh;
            double line = Math.Max(2, bmp.PixelWidth / 500.0);
            double font = Math.Max(14, bmp.PixelWidth / 90.0);

            foreach (CfgMonitor cm in monitors)
            {
                double x = (cm.PosX - sx) * kx;
                double y = (cm.PosY - sy) * ky;
                double w = cm.Width * kx;
                double h = cm.Height * ky;
                if (w <= 0 || h <= 0) continue;
                if (x + w <= 0 || y + h <= 0 || x >= bmp.PixelWidth || y >= bmp.PixelHeight) continue;

                Brush color = !cm.Enabled ? (Brush)FindResource("FgDim")
                            : cm.Primary ? (Brush)FindResource("PrimaryCol")
                            : new SolidColorBrush(Color.FromArgb(0xFF, 0x5A, 0xD0, 0xFF));
                var rect = new Border
                {
                    Width = w,
                    Height = h,
                    BorderBrush = color,
                    BorderThickness = new Thickness(line),
                    Background = new SolidColorBrush(Color.FromArgb(0x12, 0x00, 0x00, 0x00)),
                    SnapsToDevicePixels = true
                };
                Canvas.SetLeft(rect, x);
                Canvas.SetTop(rect, y);
                overlay.Children.Add(rect);

                if (w >= font * 6 && h >= font * 3)
                {
                    var label = new Border
                    {
                        Background = new SolidColorBrush(Color.FromArgb(0xD0, 0x10, 0x10, 0x12)),
                        Padding = new Thickness(font * 0.3),
                        Child = new TextBlock
                        {
                            Text = cm.Label + (cm.Primary ? " ★" : "") + "  " + cm.Width + "×" + cm.Height,
                            Foreground = color,
                            FontSize = font,
                            FontWeight = FontWeights.SemiBold
                        }
                    };
                    Canvas.SetLeft(label, x + line);
                    Canvas.SetTop(label, y + line);
                    overlay.Children.Add(label);
                }
            }
        }
    }
}
