using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using Microsoft.Win32;              // SaveFileDialog (WPF)
using WinForms = System.Windows.Forms;

namespace MonitorPresets
{
    public class HotkeyTooltipConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            bool enabled = value is bool && (bool)value;
            return Loc.T(enabled ? "Горячая клавиша активна" : "Горячая клавиша неактивна");
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return null;
        }
    }

    // Служебная последняя строка списка горячих клавиш — кнопка «Создать».
    public class HotkeyCreateMarker { }

    // Выбирает шаблон обычной привязки или шаблон кнопки создания.
    public class HotkeyItemTemplateSelector : DataTemplateSelector
    {
        public DataTemplate EntryTemplate { get; set; }
        public DataTemplate CreateTemplate { get; set; }

        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            return item is HotkeyCreateMarker ? CreateTemplate : EntryTemplate;
        }
    }

    // Имя типа события в истории показывается локализованно.
    public class EventTypeNameConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return EventStore.TypeName(value as string);
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return null;
        }
    }

    // Служебная последняя строка списка событий — кнопка «Создать».
    public class EventCreateMarker { }

    // Выбирает карточку правила, строку истории или кнопку создания.
    // Разделитель — обычный Separator, он рисуется своим шаблоном элемента управления.
    public class EventItemTemplateSelector : DataTemplateSelector
    {
        public DataTemplate EntryTemplate { get; set; }
        public DataTemplate HistoryTemplate { get; set; }
        public DataTemplate CreateTemplate { get; set; }

        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            if (item is EventCreateMarker) return CreateTemplate;
            if (item is EventRecord) return HistoryTemplate;
            if (item is EventBinding) return EntryTemplate;
            return null;
        }
    }

    // Theme list miniatures: #RRGGBB/#AARRGGBB string -> brush.
    public sealed class ThemeColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string text = value as string;
            if (string.IsNullOrEmpty(text)) return System.Windows.Media.Brushes.Transparent;
            try
            {
                System.Drawing.Color c = System.Drawing.ColorTranslator.FromHtml(text);
                return new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromArgb(c.A, c.R, c.G, c.B));
            }
            catch
            {
                return System.Windows.Media.Brushes.Transparent;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return Binding.DoNothing;
        }
    }
}
