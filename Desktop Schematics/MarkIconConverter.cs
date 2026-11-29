using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Shapes;

namespace MonitorPresets
{
    // Преобразует тип имени в геометрию векторной метки из Themes/Common.xaml.
    public sealed class MarkIconConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return MarkVisual.GeometryOf(null, value is NameKind ? (NameKind?)value : null);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return null;
        }
    }

    // Строит иконку+текст там, где нельзя использовать DataTemplate (ComboBoxItem, MenuItem, TextBox).
    public static class MarkVisual
    {
        public static Geometry GeometryFor(FrameworkElement owner, NameKind kind)
        {
            return GeometryOf(owner, kind);
        }

        internal static Geometry GeometryOf(FrameworkElement owner, NameKind? kind)
        {
            if (!kind.HasValue) return null;
            Application app = Application.Current;
            if (app == null) return null;
            switch (kind.Value)
            {
                case NameKind.Profile: return app.TryFindResource("ProfileMarkGeometry") as Geometry;
                case NameKind.Scheme: return app.TryFindResource("SchemeMarkGeometry") as Geometry;
                case NameKind.Icon: return app.TryFindResource("IconMarkGeometry") as Geometry;
                case NameKind.Window: return app.TryFindResource("WindowMarkGeometry") as Geometry;
                case NameKind.NoScheme: return app.TryFindResource("SchemeMarkGeometry") as Geometry;
                case NameKind.CreateScheme: return app.TryFindResource("CreateMarkGeometry") as Geometry;
                case NameKind.None: return null;
                default: return null;
            }
        }

        public static StackPanel Label(FrameworkElement owner, NameKind kind, string text)
        {
            StackPanel panel = new StackPanel { Orientation = Orientation.Horizontal };
            if (AppUiSettings.Marks)
            {
                Geometry geometry = GeometryFor(owner, kind);
                if (geometry != null)
                {
                    Path icon = new Path
                    {
                        Data = geometry,
                        Style = owner.TryFindResource("ListMarkIcon") as Style,
                        Margin = new Thickness(0, 0, 5, 0),
                        IsHitTestVisible = false
                    };
                    panel.Children.Add(icon);
                }
            }
            panel.Children.Add(new TextBlock { Text = text ?? "" });
            return panel;
        }
    }
}
