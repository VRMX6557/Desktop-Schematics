using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace MonitorPresets
{
    // Цвет иконки схемы кодирует сохранённые данные яркости и затемнения.
    // Окраска не зависит от AppUiSettings.Marks: иконка схемы показывается всегда.
    public sealed class SchemeIconBrushConverter : IValueConverter
    {
        static LinearGradientBrush twoTone;
        static Color cachedSun;
        static Color cachedMoon;
        static bool hasCache;

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            Application app = Application.Current;
            if (app == null) return null;
            MarkedName item = value as MarkedName;
            if (item == null)
                return app.TryFindResource("ApplyIconGlyph") as Brush;
            bool profileCard = "profileCard".Equals(parameter as string, StringComparison.Ordinal);
            if (item.Kind == NameKind.NoScheme)
                return app.TryFindResource("EmptySchemeIconBrush") as Brush;
            if (item.Kind == NameKind.CreateScheme)
                return app.TryFindResource("CreateSchemeIconBrush") as Brush;

            Brush sun = app.TryFindResource("SchemeDataSunBrush") as Brush;
            Brush moon = app.TryFindResource("SchemeDataMoonBrush") as Brush;
            Brush baseBrush = app.TryFindResource("ApplyIconGlyph") as Brush;
            Brush neutralBrush = profileCard ? (app.TryFindResource("FgDimStrong") as Brush ?? baseBrush) : baseBrush;
            if (item.Kind == NameKind.None)
                return neutralBrush;

            if (item.HasBrightness && item.HasDimming)
            {
                SolidColorBrush sunSolid = sun as SolidColorBrush;
                SolidColorBrush moonSolid = moon as SolidColorBrush;
                if (sunSolid == null || moonSolid == null) return baseBrush;
                return TwoTone(sunSolid.Color, moonSolid.Color) ?? baseBrush;
            }
            if (item.HasBrightness) return sun ?? baseBrush;
            if (item.HasDimming) return moon ?? baseBrush;
            return neutralBrush;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return null;
        }

        static Brush TwoTone(Color sunColor, Color moonColor)
        {
            if (hasCache && cachedSun == sunColor && cachedMoon == moonColor) return twoTone;
            LinearGradientBrush brush = new LinearGradientBrush();
            brush.StartPoint = new Point(0, 0.5);
            brush.EndPoint = new Point(1, 0.5);
            brush.GradientStops.Add(new GradientStop(sunColor, 0.0));
            brush.GradientStops.Add(new GradientStop(sunColor, 0.5));
            brush.GradientStops.Add(new GradientStop(moonColor, 0.5));
            brush.GradientStops.Add(new GradientStop(moonColor, 1.0));
            brush.Freeze();
            twoTone = brush;
            cachedSun = sunColor;
            cachedMoon = moonColor;
            hasCache = true;
            return brush;
        }
    }
}
