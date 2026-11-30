using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace MonitorPresets
{
    public partial class MainWindow : Window
    {
        // InputHitTest can return a Run inside a TextBlock. VisualTreeHelper.GetParent
        // throws for TextElement, so walk text parents separately.
        static DependencyObject ParentOf(DependencyObject obj)
        {
            TextElement text = obj as TextElement;
            if (text != null) return text.Parent;
            if (obj is Visual || obj is Visual3D) return VisualTreeHelper.GetParent(obj);
            return null;
        }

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

                try
                {
                    IconThemeState themeState = IconThemeStore.Load();
                    IconThemeEntry active = IconThemeStore.Find(themeState.ActiveId);
                    if (themeState.AskOnCreate && active != null &&
                        !IconThemeStore.IsDefault(active.Id))
                    {
                        MessageBoxResult answer = ThemedMessageBox.Show(this,
                            Loc.T("Применить текущую тему?"), Loc.T("Тема"),
                            MessageBoxButton.YesNo, MessageBoxImage.Question);
                        if (answer == MessageBoxResult.Yes)
                        {
                            string linkPath = Path.Combine(ShortcutLink.DesktopDirectory,
                                ShortcutLink.FileName(entry, ShortcutStore.Load()));
                            IconThemeService.ApplyNewShortcut(entry, linkPath);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Log.Write("icon theme prompt error: " + ex.Message);
                }
            }
            catch (Exception ex)
            {
                if (!string.IsNullOrEmpty(id)) ShortcutStore.RemoveById(id);
                ThemedMessageBox.Show(this, Loc.T("Не удалось создать ярлык: ") + ex.Message,
                    Loc.T("Ошибка"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        void ProfileShortcut_Click(object sender, RoutedEventArgs e)
        {
            ProfileItem item = ProfilesList.SelectedItem as ProfileItem;
            if (item != null && item.Profile != null) CreateShortcut(ShortcutStore.Profile, item.Profile.name);
        }

        void SchemeShortcut_Click(object sender, RoutedEventArgs e)
        {
            string name = SchemeNameFromMenu(sender);
            if (!string.IsNullOrEmpty(name)) CreateShortcut(ShortcutStore.Scheme, name);
        }

        void IconShortcut_Click(object sender, RoutedEventArgs e)
        {
            IconItem item = IconList.SelectedItem as IconItem;
            if (item != null) CreateShortcut(ShortcutStore.Icons, item.Name);
        }

        void WindowShortcut_Click(object sender, RoutedEventArgs e)
        {
            WindowItem item = WindowList.SelectedItem as WindowItem;
            if (item != null) CreateShortcut(ShortcutStore.Windows, item.Name);
        }

        void SyncShortcutRename(string category, string oldName, string newName)
        {
            if (string.IsNullOrEmpty(oldName) || string.IsNullOrEmpty(newName) || oldName == newName) return;
            try
            {
                ShortcutEntry entry = ShortcutStore.Find(category, oldName);
                if (entry == null) return;
                List<ShortcutEntry> all = ShortcutStore.Load();
                string icon = ShortcutIcons.Ensure(entry, true);
                if (!ShortcutStore.Rename(category, oldName, newName)) return;
                try
                {
                    ShortcutLink.Rename(entry, newName, all, icon);
                }
                catch (Exception ex)
                {
                    ShortcutStore.Rename(category, newName, oldName);
                    Log.Write("shortcut rename error: " + ex.Message);
                }
            }
            catch (Exception ex)
            {
                Log.Write("shortcut rename sync error: " + ex.Message);
            }
        }

        void SyncShortcutRemove(string category, string name)
        {
            if (string.IsNullOrEmpty(name)) return;
            try
            {
                ShortcutEntry entry = ShortcutStore.Find(category, name);
                if (entry == null) return;
                List<ShortcutEntry> all = ShortcutStore.Load();
                if (!ShortcutStore.Remove(category, name)) return;
                ShortcutLink.Remove(entry, all);
            }
            catch (Exception ex)
            {
                Log.Write("shortcut remove sync error: " + ex.Message);
            }
        }

        void RefreshSchemeShortcutIcons()
        {
            foreach (ShortcutEntry entry in ShortcutStore.Load())
            {
                if (entry != null && entry.Category == ShortcutStore.Scheme)
                    ShortcutIcons.Ensure(entry, true);
            }
        }
    }
}
