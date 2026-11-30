using System;
using System.Windows;

namespace MonitorPresets
{
    public partial class MainWindow : Window
    {
        void CreateShortcut(string category, string name)
        {
            if (string.IsNullOrEmpty(name)) return;

            string id = null;
            try
            {
                ShortcutEntry entry = ShortcutStore.Add(category, name);
                if (entry == null) return;
                id = entry.Id;
                string icon = ShortcutIcons.Ensure(entry);
                ShortcutLink.Create(entry, ShortcutStore.Load(), icon);
            }
            catch (Exception ex)
            {
                if (!string.IsNullOrEmpty(id)) ShortcutStore.Remove(category, name);
                ThemedMessageBox.Show(this, "Не удалось создать ярлык: " + ex.Message,
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        void ProfileShortcut_Click(object sender, RoutedEventArgs e)
        {
            MarkedName item = ProfilesList.SelectedItem as MarkedName;
            if (item != null) CreateShortcut(ShortcutStore.Profile, item.Name);
        }

        void SchemeShortcut_Click(object sender, RoutedEventArgs e)
        {
            string name = SchemeNameFromMenu(sender);
            if (!string.IsNullOrEmpty(name)) CreateShortcut(ShortcutStore.Scheme, name);
        }

        void IconShortcut_Click(object sender, RoutedEventArgs e)
        {
            MarkedName item = IconList.SelectedItem as MarkedName;
            if (item != null) CreateShortcut(ShortcutStore.Icons, item.Name);
        }

        void WindowShortcut_Click(object sender, RoutedEventArgs e)
        {
            MarkedName item = WindowList.SelectedItem as MarkedName;
            if (item != null) CreateShortcut(ShortcutStore.Windows, item.Name);
        }
    }
}
