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
        // Сохранить текущие значки и снимок рабочего стола в библиотеку раскладок.
        void BtnIconsSave_Click(object sender, RoutedEventArgs e)
        {
            string name = AskIconName(SelectedIcon, true);
            if (name == null) return;
            string dok = IconLayoutStore.PathOf(name);
            string png = IconLayoutStore.ShotPathOf(name);
            // Дескриптор окна нужно получить на UI-потоке до ухода в фон.
            IntPtr hwnd = new System.Windows.Interop.WindowInteropHelper(this).Handle;
            SetStatus(Loc.T("Сохраняю значки и снимок рабочего стола..."));

            Task.Run(delegate
            {
                bool iconsOk = false, shotOk = false;
                bool shotSkipped = AppUiSettings.ForbidScreenshots;
                string error = "";
                // Нативно через SysListView32 (.dok), без сторонней утилиты.
                try { iconsOk = DesktopIcons.IconsSave(dok); }
                catch (Exception ex) { error = Loc.T("Ошибка сохранения значков: ") + ex.Message; Log.Write("icons save: " + ex); }
                // Снимок всегда охватывает все мониторы (виртуальный экран).
                if (!shotSkipped)
                {
                    try { shotOk = DesktopCapture.Save(png, hwnd); }
                    catch (Exception ex)
                    {
                        error += (error.Length > 0 ? " " : "") + Loc.T("Ошибка снимка: ") + ex.Message;
                        Log.Write("desktop capture: " + ex);
                    }
                }
                Dispatcher.Invoke(delegate
                {
                    if (error.Length > 0) Warn(error);
                    if (iconsOk)
                    {
                        LogUi(Loc.T("Значки сохранены в: ") + dok);
                        RefreshIconLibrary();
                        var iconItems = IconList.ItemsSource as IEnumerable<IconItem>;
                        IconItem saved = iconItems == null ? null
                            : iconItems.FirstOrDefault(x => string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase));
                        if (saved != null) IconList.SelectedItem = saved;
                        ShowIconDetails(name);
                    }
                    if (shotOk && !shotSkipped)
                    {
                        LogUi(Loc.T("Снимок рабочего стола (все мониторы) сохранён: ") + png);
                        // Файл перезаписан — сбрасываем кэш декодирования, иначе превью
                        // покажет старый снимок.
                        currentShotPath = null;
                        PreviewHelper.ReleaseShot(ref currentShotImage);
                        RenderIconPreview();
                    }
                    if (shotOk && !shotSkipped) SetStatus(Loc.T("Значки и снимок рабочего стола сохранены: ") + name);
                    else if (shotSkipped) SetStatus(Loc.T("Значки сохранены, создание снимка запрещено"));
                    else SetStatus(iconsOk ? Loc.T("Снимок стола не удался (значки сохранены)") : Loc.T("Снимок стола не удался"));
                });
            });
        }

        // Этап 10: «Показать план» из контекстного меню раскладки значков.
        void IconMenuPlan_Click(object sender, RoutedEventArgs e)
        {
            string icon = SelectedIcon;
            if (string.IsNullOrEmpty(icon)) { Warn(Loc.T("Выберите раскладку значков.")); return; }
            List<string> lines = DryRunPlan.Build(null, "", icon, "-", false, false, false);
            DryRunPlan.Show(Loc.T("План применения — значки «") + icon + "»", lines);
        }

        // Применить значки — загрузка выбранной раскладки нативно через SysListView32.
        void BtnIconsApply_Click(object sender, RoutedEventArgs e)
        {
            string icon = SelectedIcon;
            if (string.IsNullOrEmpty(icon)) { Warn(Loc.T("Выберите раскладку значков.")); return; }
            string dok = IconLayoutStore.PathOf(icon);
            if (!System.IO.File.Exists(dok)) { Warn(Loc.T("У выбранной раскладки нет сохранённых значков.")); return; }
            try
            {
                string undoLabel = UndoStore.LabelFor("", "", icon, "-");
                UndoCapture undoCapture = UndoStore.Capture(undoLabel, false, true, false);
                bool changed;
                DesktopIcons.IconsLoad(dok, out changed);
                AppliedState.SetIcons(icon);
                if (changed)
                {
                    UndoStore.Push(undoCapture);
                    LogUi(Loc.T("Значки загружены из: ") + dok);
                }
                else
                {
                    SetStatus(Loc.T("Изменений не требуется."));
                    LogUi(Loc.T("Изменений не требуется."));
                }
            }
            catch (Exception ex) { Warn(Loc.T("Ошибка загрузки значков: ") + ex.Message); }
        }

        // Загрузить значки — применить выбранную раскладку из библиотеки к столу.
        void BtnIconsLoad_Click(object sender, RoutedEventArgs e)
        {
            string icon = SelectedIcon;
            if (string.IsNullOrEmpty(icon)) { Warn(Loc.T("Выберите раскладку значков.")); return; }
            try
            {
                string undoLabel = UndoStore.LabelFor("", "", icon, "-");
                UndoCapture undoCapture = UndoStore.Capture(undoLabel, false, true, false);
                bool changed;
                IconLayoutStore.Load(icon, out changed);
                AppliedState.SetIcons(icon);
                if (changed)
                {
                    UndoStore.Push(undoCapture);
                    LogUi(Loc.T("Раскладка значков загружена: ") + icon);
                    SetStatus(Loc.T("Раскладка значков загружена: ") + icon);
                }
                else
                {
                    SetStatus(Loc.T("Изменений не требуется."));
                    LogUi(Loc.T("Изменений не требуется."));
                }
            }
            catch (Exception ex) { Warn(Loc.T("Ошибка загрузки значков: ") + ex.Message); }
        }

        // ======================= icon layout library =======================
        string SelectedIcon
        {
            get
            {
                var it = IconList.SelectedItem as IconItem;
                return it == null ? null : it.Name;
            }
        }

        void RefreshIconLibrary()
        {
            var items = new List<IconItem>();
            foreach (string name in IconLayoutStore.List())
                items.Add(new IconItem { Name = name, Saved = IconLayoutStore.SavedAt(name) });
            IconList.ItemsSource = items;
            if (items.Count > 0) IconList.SelectedIndex = 0;
            else ShowIconDetails(null);
            RefreshAppliedMarks();
        }

        void IconList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ShowIconDetails(SelectedIcon);
            RenderIconPreview();
        }

        void ShowIconDetails(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                IconDetails.Text = Loc.T("Выберите раскладку слева.");
                return;
            }
            IconDetails.Text = Loc.T("Сохранена: ") + IconLayoutStore.SavedAt(name) +
                "\n" + Loc.T("Снимок рабочего стола: ") +
                    (IconLayoutStore.HasShot(name) ? Loc.T("есть") : Loc.T("нет"));
        }

        string AskIconName(string initial, bool allowExisting)
        {
            // При сохранении текущих значков разрешаем перезаписывать существующую
            // раскладку: иначе новые иконки уходят в файл с другим именем, а старая
            // раскладка остаётся с устаревшими положениями.
            var dlg = new RenameDialog(initial ?? "", IconLayoutStore.List(),
                Loc.T("Имя раскладки значков"),
                Loc.T("Новое имя раскладки значков:"),
                Loc.T("Введите имя раскладки значков."),
                Loc.T("Раскладка с таким именем уже существует."),
                Loc.T("Раскладка значков"),
                allowExisting,
                prefix: NameMarks.Icon) { Owner = this };
            if (dlg.ShowDialog() != true) return null;
            return dlg.Result;
        }

        void BtnIconSaveCurrent_Click(object sender, RoutedEventArgs e)
        {
            string name = AskIconName(SelectedIcon, true);
            if (name == null) return;
            // Дескриптор окна нужен на UI-потоке до ухода в фон.
            IntPtr hwnd = new System.Windows.Interop.WindowInteropHelper(this).Handle;
            SetStatus(Loc.T("Сохраняю значки и снимок рабочего стола..."));
            bool shotSkipped = AppUiSettings.ForbidScreenshots;
            Task.Run(delegate
            {
                bool iconsOk = false, shotOk = false;
                string error = "";
                try
                {
                    shotOk = IconLayoutStore.SaveCurrentWithShot(name, hwnd);
                    iconsOk = true;
                }
                catch (Exception ex)
                {
                    error = Loc.T("Ошибка сохранения значков: ") + ex.Message;
                    Log.Write("icon layout save: " + ex);
                }
                Dispatcher.Invoke(delegate
                {
                    if (error.Length > 0) Warn(error);
                    if (iconsOk)
                    {
                        RefreshIconLibrary();
                        var iconItems = IconList.ItemsSource as IEnumerable<IconItem>;
                        IconItem saved = iconItems == null ? null
                            : iconItems.FirstOrDefault(x => string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase));
                        if (saved != null) IconList.SelectedItem = saved;
                        LogUi(Loc.T("Раскладка значков сохранена: ") + name);
                        // Снимок перезаписан: сбросить кэш, иначе preview покажет старый файл.
                        currentShotPath = null;
                        PreviewHelper.ReleaseShot(ref currentShotImage);
                        RenderIconPreview();
                        ShowIconDetails(name);
                    }
                    if (shotSkipped && iconsOk)
                    {
                        SetStatus(Loc.T("Значки сохранены, создание снимка запрещено"));
                    }
                    else if (shotOk)
                    {
                        LogUi(Loc.T("Снимок рабочего стола (все мониторы) сохранён: ") + IconLayoutStore.ShotPathOf(name));
                        SetStatus(Loc.T("Значки и снимок рабочего стола сохранены: ") + name);
                    }
                    else
                    {
                        SetStatus(iconsOk
                            ? Loc.T("Раскладка значков сохранена, снимок стола не удался: ") + name
                            : Loc.T("Не удалось сохранить раскладку значков: ") + name);
                    }
                });
            });
        }

        // Создать раскладку значков — тот же сценарий, что и «Сохранить текущие».
        void BtnIconNew_Click(object sender, RoutedEventArgs e)
        {
            BtnIconSaveCurrent_Click(sender, e);
        }

        void IconList_PreviewMouseRightButtonUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (IconList == null) return;
            DependencyObject hit = IconList.InputHitTest(e.GetPosition(IconList)) as DependencyObject;
            while (hit != null)
            {
                ListBoxItem item = hit as ListBoxItem;
                if (item != null)
                {
                    int index = IconList.ItemContainerGenerator.IndexFromContainer(item);
                    if (index >= 0) IconList.SelectedIndex = index;
                    return;
                }
                hit = ParentOf(hit);
            }
        }

        // Дублировать выбранную раскладку под новым именем.
        void BtnIconDuplicate_Click(object sender, RoutedEventArgs e)
        {
            string icon = SelectedIcon;
            if (string.IsNullOrEmpty(icon)) { Warn(Loc.T("Выберите раскладку значков.")); return; }
            string name = AskIconName(icon, false);
            if (name == null) return;
            try
            {
                IconLayoutStore.Save(name, IconLayoutStore.PathOf(icon));
                RefreshIconLibrary();
                LogUi(Loc.T("Раскладка значков скопирована: ") + icon + " → " + name);
            }
            catch (Exception ex) { Warn(Loc.T("Ошибка копирования значков: ") + ex.Message); }
        }

        void BtnIconLoad_Click(object sender, RoutedEventArgs e)
        {
            string name = SelectedIcon;
            if (string.IsNullOrEmpty(name)) { Warn(Loc.T("Выберите раскладку значков.")); return; }
            try
            {
                IconLayoutStore.Load(name);
                AppliedState.SetIcons(name);
                LogUi(Loc.T("Раскладка значков загружена: ") + name);
                SetStatus(Loc.T("Раскладка значков загружена: ") + name);
            }
            catch (Exception ex) { Warn(Loc.T("Ошибка загрузки значков: ") + ex.Message); }
        }

        void BtnIconRename_Click(object sender, RoutedEventArgs e)
        {
            string old = SelectedIcon;
            if (string.IsNullOrEmpty(old)) { Warn(Loc.T("Выберите раскладку значков.")); return; }
            var dlg = new RenameDialog(old, IconLayoutStore.List().Where(x => x != old),
                Loc.T("Переименовать раскладку значков"),
                Loc.T("Новое имя раскладки значков:"),
                Loc.T("Введите имя раскладки значков."),
                Loc.T("Раскладка с таким именем уже существует."),
                Loc.T("Раскладка значков"),
                prefix: NameMarks.Icon) { Owner = this };
            if (dlg.ShowDialog() != true) return;
            try
            {
                IconLayoutStore.Rename(old, dlg.Result);
                SyncShortcutRename(ShortcutStore.Icons, old, dlg.Result);
                RefreshIconLibrary();
                LogUi(Loc.T("Раскладка значков переименована: ") + old + " → " + dlg.Result);
            }
            catch (Exception ex) { Warn(Loc.T("Ошибка переименования: ") + ex.Message); }
        }

        void BtnIconBind_Click(object sender, RoutedEventArgs e)
        {
            BtnIconLoad_Click(sender, e);
        }

        void BtnIconDelete_Click(object sender, RoutedEventArgs e)
        {
            string name = SelectedIcon;
            if (string.IsNullOrEmpty(name)) { Warn(Loc.T("Выберите раскладку значков.")); return; }
            var r = ThemedMessageBox.Show(this, Loc.T("Удалить раскладку значков «") + name + "»?",
                Loc.T("Подтверждение"), MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (r != MessageBoxResult.Yes) return;
            try
            {
                IconLayoutStore.Delete(name);
                SyncShortcutRemove(ShortcutStore.Icons, name);
                RefreshIconLibrary();
                LogUi(Loc.T("Раскладка значков удалена: ") + name);
            }
            catch (Exception ex) { Warn(Loc.T("Ошибка удаления: ") + ex.Message); }
        }
    }
}
