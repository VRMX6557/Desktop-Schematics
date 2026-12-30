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
    public partial class MainWindow : Window
    {
        string currentWindowShotPath;
        string currentWindowShotName;
        BitmapImage currentWindowShotImage;

        string SelectedWindow
        {
            get
            {
                var it = WindowList.SelectedItem as WindowItem;
                return it == null ? null : it.Name;
            }
        }

        void RefreshWindowLibrary()
        {
            var items = new List<WindowItem>();
            foreach (string name in WindowLayoutStore.List())
            {
                WindowLayout layout = WindowLayoutStore.Load(name);
                items.Add(new WindowItem { Name = name, Saved = layout == null ? "" : layout.SavedAt });
            }
            WindowList.ItemsSource = items;
            if (items.Count > 0) WindowList.SelectedIndex = 0;
            else ShowWindowDetails(null);
            RefreshAppliedMarks();
        }

        void WindowList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ShowWindowDetails(SelectedWindow);
            RenderWindowPreview();
        }

        void ShowWindowDetails(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                WindowDetails.Text = Loc.T("Выберите раскладку слева.");
                return;
            }
            WindowLayout layout = WindowLayoutStore.Load(name);
            int count = layout == null || layout.Windows == null ? 0 : layout.Windows.Count;
            WindowDetails.Text = Loc.T("Окон в раскладке: ") + count + "\n" +
                Loc.T("Снимок: ") + (WindowLayoutStore.HasShot(name) ? Loc.T("есть") : Loc.T("нет"));
        }

        string AskWindowName(string initial, bool allowExisting)
        {
            var dlg = new RenameDialog(initial ?? "", WindowLayoutStore.List(),
                Loc.T("Имя раскладки окон"),
                Loc.T("Новое имя раскладки окон:"),
                Loc.T("Введите имя раскладки окон."),
                Loc.T("Раскладка с таким именем уже существует."),
                Loc.T("Раскладка окон"),
                allowExisting,
                prefix: NameMarks.Window) { Owner = this };
            if (dlg.ShowDialog() != true) return null;
            return dlg.Result;
        }

        void BtnWindowSaveCurrent_Click(object sender, RoutedEventArgs e)
        {
            List<WindowInfo> infos = WindowLayoutStore.EnumerateForPicker(true, true);
            if (infos.Count == 0) { Warn(Loc.T("Открытых окон не найдено.")); return; }

            var picker = new WindowPickerDialog(infos, null) { Owner = this };
            picker.NameBox.Text = SelectedWindow ?? "";   // имя задаётся в главном окне
            if (picker.ShowDialog() != true) return;

            List<WindowEntry> chosen = picker.Result;
            if (picker.Result == null || picker.Result.Count == 0)
            {
                Warn(Loc.T("Не выбрано ни одного окна. Снимок не создан."));
                return;
            }

            string name = (picker.NameBox.Text ?? "").Trim();
            if (name.Length == 0) { Warn(Loc.T("Введите имя раскладки окон.")); return; }
            if (name.IndexOfAny(System.IO.Path.GetInvalidFileNameChars()) >= 0)
            {
                Warn(Loc.T("Имя содержит недопустимые для файла символы."));
                return;
            }

            // Descriptor of selected windows for the capture: SaveSelectedWindows
            // minimizes every other window, so we must know which ones to keep.
            var keep = new List<IntPtr>();
            foreach (WindowInfo info in infos)
            {
                foreach (WindowEntry entry in chosen)
                {
                    if (string.Equals(info.Proc, entry.Proc, StringComparison.OrdinalIgnoreCase) &&
                        string.Equals(info.Title, entry.Title, StringComparison.OrdinalIgnoreCase))
                    {
                        keep.Add(info.Hwnd);
                        break;
                    }
                }
            }

            var layout = new WindowLayout
            {
                Name = name,
                Mode = picker.Mode,
                Windows = chosen
            };
            IntPtr hwnd = new System.Windows.Interop.WindowInteropHelper(this).Handle;
            SetStatus(Loc.T("Сохраняю раскладку окон и снимок..."));
            Task.Run(delegate
            {
                bool saved = false, shotOk = false;
                bool shotSkipped = AppUiSettings.ForbidScreenshots;
                string error = "";
                try
                {
                    if (!shotSkipped)
                    {
                        shotOk = DesktopCapture.SaveSelectedWindows(
                            WindowLayoutStore.ShotPathOf(name), keep, hwnd,
                            WindowLayoutStore.MetaPathOf(name));
                    }
                    WindowLayoutStore.Save(layout);
                    saved = true;
                }
                catch (Exception ex)
                {
                    error = Loc.T("Ошибка сохранения раскладки окон: ") + ex.Message;
                    Log.Write("window layout save: " + ex);
                }
                Dispatcher.Invoke(delegate
                {
                    if (error.Length > 0) Warn(error);
                    if (saved)
                    {
                        RefreshWindowLibrary();
                        var items = WindowList.ItemsSource as IEnumerable<WindowItem>;
                        WindowItem savedItem = items == null ? null
                            : items.FirstOrDefault(x => string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase));
                        if (savedItem != null) WindowList.SelectedItem = savedItem;
                        LogUi(Loc.T("Раскладка окон сохранена: ") + name);
                        if (shotSkipped) SetStatus(Loc.T("Раскладка сохранена: ") + name);
                        else SetStatus(shotOk
                            ? Loc.T("Раскладка окон и снимок сохранены: ") + name
                            : Loc.T("Раскладка сохранена, снимок не удался: ") + name);
                    }
                    else SetStatus(Loc.T("Не удалось сохранить раскладку окон: ") + name);
                });
            });
        }

        // Создать раскладку окон — тот же сценарий, что и «Выбрать окна».
        void BtnWindowNew_Click(object sender, RoutedEventArgs e)
        {
            BtnWindowSaveCurrent_Click(sender, e);
        }

        void WindowList_PreviewMouseRightButtonUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (WindowList == null) return;
            DependencyObject hit = WindowList.InputHitTest(e.GetPosition(WindowList)) as DependencyObject;
            while (hit != null)
            {
                ListBoxItem item = hit as ListBoxItem;
                if (item != null)
                {
                    int index = WindowList.ItemContainerGenerator.IndexFromContainer(item);
                    if (index >= 0) WindowList.SelectedIndex = index;
                    return;
                }
                hit = ParentOf(hit);
            }
        }

        void BtnWindowDuplicate_Click(object sender, RoutedEventArgs e)
        {
            string old = SelectedWindow;
            if (string.IsNullOrEmpty(old)) { Warn(Loc.T("Выберите раскладку окон.")); return; }
            WindowLayout src = WindowLayoutStore.Load(old);
            if (src == null) { Warn(Loc.T("Раскладка окон не найдена.")); return; }
            string name = AskWindowName(old, false);
            if (name == null) return;
            var copy = new WindowLayout { Name = name, Mode = src.Mode, Windows = src.Windows };
            try
            {
                WindowLayoutStore.Save(copy);
                RefreshWindowLibrary();
                LogUi(Loc.T("Раскладка окон скопирована: ") + old + " -> " + name);
            }
            catch (Exception ex) { Warn(Loc.T("Ошибка копирования окон: ") + ex.Message); }
        }

        // Этап 10: «Показать план» из контекстного меню раскладки окон.
        void WindowMenuPlan_Click(object sender, RoutedEventArgs e)
        {
            string name = SelectedWindow;
            if (string.IsNullOrEmpty(name)) { Warn(Loc.T("Выберите раскладку окон.")); return; }
            List<string> lines = DryRunPlan.Build(null, "", "-", name, false, false, false);
            DryRunPlan.Show(Loc.T("План применения — окна «") + name + "»", lines);
        }

        async void BtnWindowLoad_Click(object sender, RoutedEventArgs e)
        {
            string name = SelectedWindow;
            if (string.IsNullOrEmpty(name)) { Warn(Loc.T("Выберите раскладку окон.")); return; }
            try
            {
                WindowLayout layout = WindowLayoutStore.Load(name);
                if (layout == null) { Warn(Loc.T("Раскладка окон не найдена.")); return; }
                string undoLabel = UndoStore.LabelFor("", "", "", name);
                if (WindowLayoutStore.IsAlreadyApplied(layout))
                {
                    AppliedState.SetWindows(name);
                    SetStatus(Loc.T("Изменений не требуется."));
                    LogUi(Loc.T("Изменений не требуется."));
                    return;
                }
                UndoCapture undoCapture = UndoStore.Capture(undoLabel, false, false, true);
                int moved = await WindowLayoutStore.RestoreAsync(layout);
                AppliedState.SetWindows(name);
                UndoStore.Push(undoCapture);
                int total = layout.Windows == null ? 0 : layout.Windows.Count;
                string msg = Loc.T("Перемещено") + " " + moved + " " + Loc.T("из") + " " + total;
                LogUi(Loc.T("Раскладка окон загружена: ") + name + " — " + msg);
                SetStatus(msg);
            }
            catch (Exception ex) { Warn(Loc.T("Ошибка загрузки окон: ") + ex.Message); }
        }

        void BtnWindowRename_Click(object sender, RoutedEventArgs e)
        {
            string old = SelectedWindow;
            if (string.IsNullOrEmpty(old)) { Warn(Loc.T("Выберите раскладку окон.")); return; }
            WindowLayout existing = WindowLayoutStore.Load(old);
            if (existing == null) { Warn(Loc.T("Раскладка окон не найдена.")); return; }

            List<WindowInfo> infos = WindowLayoutStore.EnumerateForPicker(true, true);
            List<WindowEntry> saved = existing.Windows == null ? new List<WindowEntry>() : existing.Windows;
            var picker = new WindowPickerDialog(infos, saved) { Owner = this };
            picker.NameBox.Text = old;
            picker.OpenAppsCheck.IsChecked = string.Equals(existing.Mode, "OpenAndMove", StringComparison.OrdinalIgnoreCase);
            picker.RememberMinimizedCheck.IsChecked = existing.RememberMinimized;
            if (picker.ShowDialog() != true) return;

            string name = (picker.NameBox.Text ?? "").Trim();
            if (name.Length == 0) { Warn(Loc.T("Введите имя раскладки окон.")); return; }
            if (name.IndexOfAny(System.IO.Path.GetInvalidFileNameChars()) >= 0)
            {
                Warn(Loc.T("Имя содержит недопустимые для файла символы."));
                return;
            }

            bool renamed = !string.Equals(old, name, StringComparison.OrdinalIgnoreCase);
            if (renamed && WindowLayoutStore.List().Any(x => string.Equals(x, name, StringComparison.OrdinalIgnoreCase)))
            {
                Warn(Loc.T("Раскладка с таким именем уже существует."));
                return;
            }

            var updated = new WindowLayout
            {
                Name = name,
                SavedAt = existing.SavedAt ?? "",
                Mode = picker.Mode,
                Windows = picker.Result == null ? new List<WindowEntry>() : picker.Result,
                RememberMinimized = picker.RememberMinimized
            };

            try
            {
                if (renamed) WindowLayoutStore.Rename(old, name);
                WindowLayoutStore.Save(updated);   // перезаписывает только эту раскладку после OK; отмена выше ничего не меняет
                if (renamed) SyncShortcutRename(ShortcutStore.Windows, old, name);
                RefreshWindowLibrary();
                LogUi(Loc.T("Раскладка окон изменена: ") + name);
            }
            catch (Exception ex)
            {
                if (renamed)
                {
                    try { WindowLayoutStore.Rename(name, old); }
                    catch (Exception rollbackEx) { Log.Write("window layout rename rollback failed: " + rollbackEx.Message); }
                }
                Warn(Loc.T("Ошибка изменения раскладки окон: ") + ex.Message);
            }
        }

        void BtnWindowDelete_Click(object sender, RoutedEventArgs e)
        {
            string name = SelectedWindow;
            if (string.IsNullOrEmpty(name)) { Warn(Loc.T("Выберите раскладку окон.")); return; }
            var r = ThemedMessageBox.Show(this,
                Loc.T("Удалить раскладку окон «") + name + "»?",
                Loc.T("Подтверждение"), MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (r != MessageBoxResult.Yes) return;
            try
            {
                WindowLayoutStore.Delete(name);
                SyncShortcutRemove(ShortcutStore.Windows, name);
                RefreshWindowLibrary();
                LogUi(Loc.T("Раскладка окон удалена: ") + name);
            }
            catch (Exception ex) { Warn(Loc.T("Ошибка удаления: ") + ex.Message); }
        }

        void RenderWindowPreview()
        {
            if (WindowPreviewImage == null) return;
            string name = SelectedWindow;
            string path = string.IsNullOrEmpty(name) ? null : WindowLayoutStore.ShotPathOf(name);
            BitmapImage img = PreviewHelper.LoadShot(path, ref currentWindowShotImage);
            currentWindowShotPath = img == null ? null : path;
            currentWindowShotName = img == null ? null : name;
            WindowPreviewImage.Source = img;
            WindowPreviewHint.Text = Loc.T("Снимок раскладки не найден");
            WindowPreviewHint.Visibility = img == null ? Visibility.Visible : Visibility.Collapsed;
        }

        void WindowPreview_Click(object sender, MouseButtonEventArgs e)
        {
            if (string.IsNullOrEmpty(currentWindowShotPath)) return;
            PreviewHelper.OpenShot(this, currentWindowShotPath, currentWindowShotName ?? Loc.T("Окна"),
                new List<CfgMonitor>(), shotViewer, delegate(ShotViewer v) { shotViewer = v; });
        }
    }
}
