using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace MonitorPresets
{
    // [Char] ☀ U+2600 / ☾ U+263D: компактные пилюли данных монитора.
    internal static class MonitorDataPills
    {
        public static StackPanel Build(int? brightness, int? dimming,
            bool hasBrightness, bool hasDimming, Func<string, Brush> res)
        {
            StackPanel root = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Top,
                Margin = new Thickness(0, 3, 3, 0),
                IsHitTestVisible = false
            };
            root.Children.Add(Pill(((char)0x2600).ToString(), brightness, hasBrightness, res));
            root.Children.Add(Pill(((char)0x263D).ToString(), dimming, hasDimming, res));
            return root;
        }

        static Border Pill(string glyph, int? value, bool hasValue, Func<string, Brush> res)
        {
            TextBlock text = new TextBlock
            {
                Text = glyph + " " + (hasValue && value.HasValue ? value.Value.ToString() : "—"),
                Foreground = res("TileFg"),
                FontSize = 9,
                FontWeight = FontWeights.SemiBold,
                Margin = new Thickness(2, 0, 0, 0)
            };
            return new Border
            {
                Background = new SolidColorBrush(Color.FromArgb(0xD9, 0x1E, 0x1E, 0x20)),
                BorderBrush = res("BorderCol"),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(5),
                Padding = new Thickness(4, 1, 4, 1),
                Child = text
            };
        }
    }
}
