using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace MonitorPresets
{
    // Компактные пилюли данных монитора: только значение, цвет унаследован от кисти данных.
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
            root.Children.Add(Pill("SchemeDataSunBrush", brightness, hasBrightness, res));
            root.Children.Add(Pill("SchemeDataMoonBrush", dimming, hasDimming, res));
            return root;
        }

        static Border Pill(string brushKey, int? value, bool hasValue, Func<string, Brush> res)
        {
            string resource = hasValue ? brushKey : "FgDimStrong";
            SolidColorBrush tint = res(resource) as SolidColorBrush;
            Color color = tint != null ? tint.Color : Colors.Gray;
            string textValue = hasValue && value.HasValue ? value.Value.ToString() : "\u2014";
            TextBlock text = new TextBlock
            {
                Text = textValue,
                Foreground = new SolidColorBrush(color),
                FontSize = 9,
                FontWeight = FontWeights.SemiBold,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                TextAlignment = TextAlignment.Center
            };
            return new Border
            {
                Width = 22,
                Height = 14,
                Margin = new Thickness(2, 0, 0, 0),
                Background = new SolidColorBrush(Color.FromArgb(0x2E, color.R, color.G, color.B)),
                BorderBrush = new SolidColorBrush(color),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(5),
                Padding = new Thickness(0),
                Child = text
            };
        }
    }
}
