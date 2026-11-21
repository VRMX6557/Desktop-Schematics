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
        void BtnIconsSave_Click(object sender, RoutedEventArgs e)
        {
            Preset p = Selected;
            if (p == null) { Warn("Выберите пресет."); return; }
            string dok = Tools.PresetFile(p.name, ".dok");
            string png = DesktopCapture.PathOf(p.name);
            string presetName = p.name;
            // Дескриптор окна нужно получить на UI-потоке до ухода в фон.
            IntPtr hwnd = new System.Windows.Interop.WindowInteropHelper(this).Handle;
            BtnIconsSave.IsEnabled = false;
            SetStatus("Сохраняю значки и снимок рабочего стола...");

            Task.Run(delegate
            {
                bool iconsOk = false, shotOk = false;
                bool shotSkipped = AppUiSettings.ForbidScreenshots;
                string error = "";
                try { MonitorService.DesktopOkSave(dok); iconsOk = true; }
                catch (Exception ex) { error = "Ошибка DesktopOK: " + ex.Message; Log.Write("DesktopOK save: " + ex); }
                // Снимок всегда охватывает все мониторы (виртуальный экран).
                if (!shotSkipped)
                {
                    try { shotOk = DesktopCapture.Save(png, hwnd); }
                    catch (Exception ex)
                    {
                        error += (error.Length > 0 ? " " : "") + "Ошибка снимка: " + ex.Message;
                        Log.Write("desktop capture: " + ex);
                    }
                }
                Dispatcher.Invoke(delegate
                {
                    BtnIconsSave.IsEnabled = true;
                    if (error.Length > 0) Warn(error);
                    if (iconsOk)
                    {
                        LogUi("Значки сохранены в: " + dok);
                        Preset cur = presets.FirstOrDefault(x => x.name == presetName);
                        if (cur != null)
                        {
                            cur.iconsSaved = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
                            PresetStore.Save(cur);
                            ShowDetails(cur);
                        }
                    }
                    if (shotOk && !shotSkipped)
                    {
                        LogUi("Снимок рабочего стола (все мониторы) сохранён: " + png);
                        // Файл перезаписан — сбрасываем кэш декодирования, иначе превью
                        // покажет старый снимок.
                        currentShotPath = null;
                        currentShotImage = null;
                        currentShotPreset = null;
                        RenderPresetPreview(Selected != null && Selected.name == presetName ? Selected : null);
                    }
                    if (shotOk && !shotSkipped) SetStatus("Значки и снимок рабочего стола сохранены: " + presetName);
                    else if (shotSkipped) SetStatus(Loc.T("Значки сохранены, создание снимка запрещено"));
                    else SetStatus("Снимок стола не удался" + (iconsOk ? " (значки сохранены)" : ""));
                });
            });
        }

        // Применить значки — прежняя загрузка сохранённой раскладки через DesktopOK.
        void BtnIconsApply_Click(object sender, RoutedEventArgs e)
        {
            Preset p = Selected;
            if (p == null) { Warn("Выберите пресет."); return; }
            string dok = Tools.PresetFile(p.name, ".dok");
            if (!System.IO.File.Exists(dok)) { Warn("Сначала сохраните значки для этого пресета."); return; }
            try
            {
                MonitorService.DesktopOkLoad(dok);
                LogUi("Значки загружены из: " + dok);
            }
            catch (Exception ex) { Warn("Ошибка загрузки значков: " + ex.Message); }
        }

        // Загрузить значки — импорт выбранной раскладки из библиотеки в выбранный
        // пресет: заменяем .dok/.png/.shot.txt, но НЕ применяем раскладку к столу.
        void BtnIconsLoad_Click(object sender, RoutedEventArgs e)
        {
            Preset p = Selected;
            if (p == null) { Warn("Выберите пресет."); return; }
            string icon = SelectedIcon;
            if (string.IsNullOrEmpty(icon)) { Warn("Выберите раскладку значков."); return; }

            string srcDok = IconLayoutStore.PathOf(icon);
            string srcPng = IconLayoutStore.ShotPathOf(icon);
            string srcMeta = IconLayoutStore.MetaPathOf(icon);
            string dstDok = Tools.PresetFile(p.name, ".dok");
            string dstPng = DesktopCapture.PathOf(p.name);
            string dstMeta = DesktopCapture.MetaPathOf(p.name);

            if (!System.IO.File.Exists(srcDok)) { Warn("У выбранной раскладки нет сохранённых значков."); return; }
            try
            {
                System.IO.File.Copy(srcDok, dstDok, true);
                bool shotCopied = false;
                if (System.IO.File.Exists(srcPng))
                {
                    System.IO.File.Copy(srcPng, dstPng, true);
                    shotCopied = true;
                }
                if (System.IO.File.Exists(srcMeta)) System.IO.File.Copy(srcMeta, dstMeta, true);

                p.iconsSaved = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
                PresetStore.Save(p);

                // Файл снимка перезаписан — сбрасываем кэш, иначе превью покажет старый кадр.
                currentShotPath = null;
                currentShotImage = null;
                currentShotPreset = null;
                RenderPresetPreview(p);

                string msg = "Значки импортированы из раскладки «" + icon + "» в пресет «" + p.name + "» (без применения)";
                LogUi(msg);
                SetStatus(msg + (shotCopied ? "" : " (снимок раскладки отсутствует)"));
            }
            catch (Exception ex) { Warn("Ошибка импорта значков: " + ex.Message); }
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

        // В списке имена показываются с меткой, а в файлах лежат без неё.
        string SelectedPresetName
        {
            get { return NameMarks.Strip(NameMarks.Preset, IconPresetPicker.SelectedItem as string); }
        }

        void RefreshIconLibrary()
        {
            var items = new List<IconItem>();
            foreach (string name in IconLayoutStore.List())
                items.Add(new IconItem { Name = name, Saved = IconLayoutStore.SavedAt(name) });
            IconList.ItemsSource = items;
            if (items.Count > 0) IconList.SelectedIndex = 0;
            else ShowIconDetails(null);

            string cur = SelectedPresetName;
            IconPresetPicker.ItemsSource = presets.Select(p => NameMarks.PresetName(p.name)).ToList();
            if (cur != null && IconPresetPicker.Items.Contains(NameMarks.PresetName(cur)))
                IconPresetPicker.SelectedItem = NameMarks.PresetName(cur);
            else if (presets.Count > 0) IconPresetPicker.SelectedIndex = 0;
        }

        void IconList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ShowIconDetails(SelectedIcon);
        }

        void ShowIconDetails(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                IconDetails.Text = Loc.T("Выберите раскладку слева.");
                return;
            }
            var links = presets.Where(p => string.Equals(p.iconLayout, name, StringComparison.OrdinalIgnoreCase))
                               .Select(p => p.name).ToList();
            IconDetails.Text = Loc.T("Сохранена: ") + IconLayoutStore.SavedAt(name) +
                "\n" + Loc.T("Снимок рабочего стола: ") +
                    (IconLayoutStore.HasShot(name) ? Loc.T("есть") : Loc.T("нет")) +
                (links.Count > 0 ? "\n" + Loc.T("Привязана к пресетам: ") + string.Join(", ", links.ToArray()) : "");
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
            BtnIconSaveCurrent.IsEnabled = false;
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
                    BtnIconSaveCurrent.IsEnabled = true;
                    if (error.Length > 0) Warn(error);
                    if (iconsOk)
                    {
                        RefreshIconLibrary();
                        var iconItems = IconList.ItemsSource as IEnumerable<IconItem>;
                        IconItem saved = iconItems == null ? null
                            : iconItems.FirstOrDefault(x => string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase));
                        if (saved != null) IconList.SelectedItem = saved;
                        LogUi(Loc.T("Раскладка значков сохранена: ") + name);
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

        void BtnIconFromPreset_Click(object sender, RoutedEventArgs e)
        {
            Preset p = presets.FirstOrDefault(x => x.name == SelectedPresetName);
            if (p == null) { Warn(Loc.T("Выберите пресет.")); return; }
            string name = AskIconName(string.IsNullOrEmpty(p.iconLayout) ? p.name : p.iconLayout, false);
            if (name == null) return;
            try
            {
                IconLayoutStore.SaveFromPreset(name, p);
                RefreshIconLibrary();
                LogUi("Раскладка значков скопирована из пресета: " + p.name + " → " + name);
            }
            catch (Exception ex) { Warn("Ошибка копирования значков: " + ex.Message); }
        }

        void BtnIconLoad_Click(object sender, RoutedEventArgs e)
        {
            string name = SelectedIcon;
            if (string.IsNullOrEmpty(name)) { Warn("Выберите раскладку значков."); return; }
            try
            {
                IconLayoutStore.Load(name);
                LogUi("Раскладка значков загружена: " + name);
                SetStatus("Раскладка значков загружена: " + name);
            }
            catch (Exception ex) { Warn("Ошибка загрузки значков: " + ex.Message); }
        }

        void BtnIconRename_Click(object sender, RoutedEventArgs e)
        {
            string old = SelectedIcon;
            if (string.IsNullOrEmpty(old)) { Warn("Выберите раскладку значков."); return; }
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
                RefreshPresets();
                RefreshIconLibrary();
                LogUi("Раскладка значков переименована: " + old + " → " + dlg.Result);
            }
            catch (Exception ex) { Warn("Ошибка переименования: " + ex.Message); }
        }

        void BtnIconBind_Click(object sender, RoutedEventArgs e)
        {
            string name = SelectedIcon;
            Preset p = presets.FirstOrDefault(x => x.name == SelectedPresetName);
            if (string.IsNullOrEmpty(name)) { Warn("Выберите раскладку значков."); return; }
            if (p == null) { Warn(Loc.T("Выберите пресет.")); return; }
            try
            {
                p.iconLayout = name;
                PresetStore.Save(p);
                ShowIconDetails(name);
                LogUi("Раскладка «" + name + "» привязана к пресету «" + p.name + "».");
                SetStatus("Раскладка значков привязана: " + name);
            }
            catch (Exception ex) { Warn("Ошибка привязки: " + ex.Message); }
        }

        void BtnIconDelete_Click(object sender, RoutedEventArgs e)
        {
            string name = SelectedIcon;
            if (string.IsNullOrEmpty(name)) { Warn("Выберите раскладку значков."); return; }
            var r = System.Windows.MessageBox.Show(this, "Удалить раскладку значков «" + name + "»?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (r != MessageBoxResult.Yes) return;
            try
            {
                IconLayoutStore.Delete(name);
                RefreshPresets();
                RefreshIconLibrary();
                LogUi("Раскладка значков удалена: " + name);
            }
            catch (Exception ex) { Warn("Ошибка удаления: " + ex.Message); }
        }
    }
}
