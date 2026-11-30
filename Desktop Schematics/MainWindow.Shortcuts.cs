using System;
using System.Collections.Generic;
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
                ThemedMessageBox.Show(this, Loc.T("Не удалось создать ярлык: ") + ex.Message,
                    Loc.T("Ошибка"), MessageBoxButton.OK, MessageBoxImage.Error);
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

        void SyncShortcutRename(string category, string oldName, string newName)
        {
            if (string.IsNullOrEmpty(oldName) || string.IsNullOrEmpty(newName) || oldName == newName) return;
            ShortcutEntry entry = ShortcutStore.Find(category, oldName);
            if (entry == null) return;
            List<ShortcutEntry> all = ShortcutStore.Load();
            string icon = ShortcutIcons.Ensure(entry);
            if (!ShortcutStore.Rename(category, oldName, newName)) return;
            try
            {
                ShortcutLink.Rename(entry, newName, all, icon);
            }
            catch (Exception ex)
            {
                Log.Write("shortcut rename error: " + ex.Message);
            }
        }

        void SyncShortcutRemove(string category, string name)
        {
            if (string.IsNullOrEmpty(name)) return;
            ShortcutEntry entry = ShortcutStore.Find(category, name);
            if (entry == null) return;
            if (!ShortcutStore.Remove(category, name)) return;
            try
            {
                ShortcutLink.Remove(entry, ShortcutStore.Load());
            }
            catch (Exception ex)
            {
                Log.Write("shortcut remove error: " + ex.Message);
            }
        }

        void RefreshSchemeShortcutIcons()
        {
            foreach (ShortcutEntry entry in ShortcutStore.Load())
            {
                if (entry != null && entry.Category == ShortcutStore.Scheme)
                    ShortcutIcons.Ensure(entry);
            }
        }
    }
}
