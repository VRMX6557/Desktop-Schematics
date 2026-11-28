using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace MonitorPresets
{
    // Преобразует тип имени в геометрию векторной метки из Themes/Common.xaml.
    public sealed class MarkIconConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (!(value is NameKind)) return null;
            Application app = Application.Current;
            if (app == null) return null;
            switch ((NameKind)value)
            {
                case NameKind.Profile: return app.TryFindResource("ProfileMarkGeometry");
                case NameKind.Scheme: return app.TryFindResource("SchemeMarkGeometry");
                case NameKind.Icon: return app.TryFindResource("IconMarkGeometry");
                case NameKind.Window: return app.TryFindResource("WindowMarkGeometry");
                default: return null;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return null;
        }
    }
}
