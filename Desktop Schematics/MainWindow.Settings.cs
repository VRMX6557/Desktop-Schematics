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
        void RefreshSettingsUi()
        {
            _suppress = true;
            try
            {
                if (SettingsThemeCombo.Items.Count >= 3)
                {
                    // Localizer не переводит ComboBoxItem.Content — задаём значения здесь.
                    // Системный пункт первый, как просил пользователь.
                    string t0 = Loc.T("Системная"), t1 = Loc.T("Тёмная"), t2 = Loc.T("Светлая");
                    ((ComboBoxItem)SettingsThemeCombo.Items[0]).Content = Loc.T("Системная");
                    ((ComboBoxItem)SettingsThemeCombo.Items[1]).Content = t1;
                    ((ComboBoxItem)SettingsThemeCombo.Items[2]).Content = t2;
                    FitComboWidth(SettingsThemeCombo, t0, t1, t2);
                    SettingsThemeCombo.SelectedIndex = selTheme == "dark" ? 1 : selTheme == "light" ? 2 : 0;
                }
                if (SettingsLangCombo.Items.Count >= 3)
                {
                    string l0 = Loc.T("Системный"), l1 = Loc.T("Русский"), l2 = Loc.T("English");
                    ((ComboBoxItem)SettingsLangCombo.Items[0]).Content = Loc.T("Системный");
                    ((ComboBoxItem)SettingsLangCombo.Items[1]).Content = l1;
                    ((ComboBoxItem)SettingsLangCombo.Items[2]).Content = l2;
                    FitComboWidth(SettingsLangCombo, l0, l1, l2);
                    SettingsLangCombo.SelectedIndex = selLang == "ru" ? 1 : selLang == "en" ? 2 : 0;
                }
                // Оба списка одинаковой ширины — берём максимум из двух подгонок.
                SettingsThemeCombo.Width = SettingsLangCombo.Width =
                    Math.Max(SettingsThemeCombo.Width, SettingsLangCombo.Width);
                SettingsAutostart.IsChecked = selAutostart;
                SettingsBackground.IsChecked = selBackground;
                SettingsForbidScreenshots.IsChecked = selForbidScreenshots;
                SettingsReadOnly.IsChecked = selReadOnly;
            }
            finally { _suppress = false; }
            UpdatePendingMarkers();
        }

        // Ширина списка подгоняется под самый длинный пункт (включая «Системная/Системный»).
        void FitComboWidth(ComboBox combo, string a, string b, string c)
        {
            Typeface face = new Typeface(combo.FontFamily, combo.FontStyle, combo.FontWeight, combo.FontStretch);
            var ft = new FormattedText(a, CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
                face, combo.FontSize, Brushes.Black, 1.0);
            double w = ft.Width;
            foreach (string s in new[] { b, c })
            {
                ft = new FormattedText(s, CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
                    face, combo.FontSize, Brushes.Black, 1.0);
                if (ft.Width > w) w = ft.Width;
            }
            combo.Width = Math.Ceiling(w) + 42; // запас под стрелку и отступы
        }

        void SettingsThemeCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_suppress) return;
            App.AppliedSettings.Clear();
            selTheme = SettingsThemeCombo.SelectedIndex == 0 ? "system" : SettingsThemeCombo.SelectedIndex == 2 ? "light" : "dark";
            UpdatePendingMarkers();
        }

        void SettingsLangCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_suppress) return;
            App.AppliedSettings.Clear();
            selLang = SettingsLangCombo.SelectedIndex == 0 ? "system" : SettingsLangCombo.SelectedIndex == 2 ? "en" : "ru";
            UpdatePendingMarkers();
        }

        void SettingsAutostart_Changed(object sender, RoutedEventArgs e)
        {
            if (_suppress) return;
            App.AppliedSettings.Clear();
            selAutostart = SettingsAutostart.IsChecked == true;
            UpdatePendingMarkers();
        }

        void SettingsBackground_Changed(object sender, RoutedEventArgs e)
        {
            if (_suppress) return;
            App.AppliedSettings.Clear();
            selBackground = SettingsBackground.IsChecked == true;
            UpdatePendingMarkers();
        }

        void SettingsForbidScreenshots_Changed(object sender, RoutedEventArgs e)
        {
            if (_suppress) return;
            App.AppliedSettings.Clear();
            selForbidScreenshots = SettingsForbidScreenshots.IsChecked == true;
            UpdatePendingMarkers();
        }

        void SettingsReadOnly_Changed(object sender, RoutedEventArgs e)
        {
            if (_suppress) return;
            App.AppliedSettings.Clear();
            selReadOnly = SettingsReadOnly.IsChecked == true;
            UpdatePendingMarkers();
        }

        bool HasPendingChanges()
        {
            return selTheme != baseTheme
                || selLang != baseLang
                || selAutostart != baseAutostart
                || selBackground != baseBackground
                || selForbidScreenshots != baseForbidScreenshots
                || selReadOnly != baseReadOnly;
        }

        // Курсивом показываем неприменённое изменение пункта.
        static void SetItalic(FrameworkElement element, bool italic)
        {
            FontStyle style = italic ? FontStyles.Italic : FontStyles.Normal;
            TextBlock text = element as TextBlock;
            if (text != null) { text.FontStyle = style; return; }
            Control control = element as Control;
            if (control != null) control.FontStyle = style;
        }

        // Курсив и кнопка применения синхронизированы с состоянием изменений.
        void UpdatePendingMarkers()
        {
            SetItalic(ThemeLabel, selTheme != baseTheme);
            SetItalic(LangLabel, selLang != baseLang);
            SetItalic(SettingsAutostart, selAutostart != baseAutostart);
            SetItalic(SettingsBackground, selBackground != baseBackground);
            SetItalic(SettingsForbidScreenshots, selForbidScreenshots != baseForbidScreenshots);
            SetItalic(SettingsReadOnly, selReadOnly != baseReadOnly);
            BtnSettingsApply.IsEnabled = HasPendingChanges();
        }

        // Единственная точка записи отложенных настроек.
        void ApplyPendingSettings()
        {
            if (DemoMode.Enabled)
            {
                // В демо-режиме «Только чтение» можно переключить только в памяти для проверки UI.
                if (selReadOnly != baseReadOnly)
                {
                    AppUiSettings.ReadOnly = selReadOnly;
                    baseReadOnly = selReadOnly;
                    App.AppliedSettings.Clear();
                    App.AppliedSettings.Add("readonly");
                    RefreshSettingsUi();
                    RefreshReadOnlyUi();
                    SetStatus(DemoMode.StatusPrefix + Loc.T("Режим только чтение переключён (демо)."));
                    return;
                }
                SetStatus(DemoMode.StatusPrefix + Loc.T("Настройки не применяются в демо-режиме (реальные файлы/автозапуск не изменяются)."));
                return;
            }
            if (!HasPendingChanges()) return;

            bool themeChanged = selTheme != baseTheme;
            bool langChanged = selLang != baseLang;

            AppSettings.Theme = selTheme;
            AppSettings.Lang = selLang;
            // Старый ключ "marks" больше не пишется и не влияет на интерфейс:
            // метки показываются всегда (AppUiSettings.Marks).
            AutoStart.Set(selAutostart);
            AppUiSettings.RunInBackground = selBackground;
            AppUiSettings.ForbidScreenshots = selForbidScreenshots;
            AppUiSettings.ReadOnly = selReadOnly;
            App.SetRunInBackground(selBackground);

            // Напротив применённых пунктов загорается зелёная точка вместо синей.
            App.AppliedSettings.Clear();
            if (themeChanged) App.AppliedSettings.Add("theme");
            if (langChanged) App.AppliedSettings.Add("lang");
            if (selAutostart != baseAutostart) App.AppliedSettings.Add("autostart");
            if (selBackground != baseBackground) App.AppliedSettings.Add("background");
            if (selForbidScreenshots != baseForbidScreenshots) App.AppliedSettings.Add("screenshots");
            if (selReadOnly != baseReadOnly) App.AppliedSettings.Add("readonly");

            SetStatus(Loc.T("Настройки применены."));

            // Базовое значение обновляем до пересоздания окна.
            baseForbidScreenshots = selForbidScreenshots;
            baseReadOnly = selReadOnly;
            RefreshReadOnlyUi();

            if (themeChanged || langChanged)
            {
                if (themeChanged)
                {
                    ShortcutIcons.InvalidateAll();
                    App.ApplyResources();
                }
                // Окно пересоздаётся один раз для темы и/или языка.
                ((App)Application.Current).RebuildUiPublic();
                MainWindow current = Application.Current.MainWindow as MainWindow;
                if (current != null) current.SetStatusExternal(Loc.T("Настройки применены."));
                return;
            }

            baseTheme = selTheme;
            baseLang = selLang;
            baseAutostart = selAutostart;
            baseBackground = selBackground;

            try
            {

                RefreshIconLibrary();
                RefreshHotkeys();
                RefreshEvents();
            }
            catch (Exception ex) { Warn(Loc.T("Ошибка обновления меток: ") + ex.Message); }

            RefreshSettingsUi();
        }

        void SettingsApply_Click(object sender, RoutedEventArgs e)
        {
            ApplyPendingSettings();
        }

        void BtnSettingsOpenFolder_Click(object sender, RoutedEventArgs e)
        {
            EmptyViewRoot_Click(sender, e);
        }

        void BtnSettingsOpenLog_Click(object sender, RoutedEventArgs e)
        {
            string path = Path.Combine(Path.GetTempPath(), "DesktopSchematics.log");
            try
            {
                Process.Start("notepad.exe", "\"" + path + "\"");
                Log.Write("open log: " + path);
            }
            catch (Exception ex) { Warn(Loc.T("Ошибка открытия журнала: ") + ex.Message); }
        }

        void BtnSettingsClearLog_Click(object sender, RoutedEventArgs e)
        {
            string path = Path.Combine(Path.GetTempPath(), "DesktopSchematics.log");
            try
            {
                if (File.Exists(path)) File.WriteAllText(path, "");
                LogBox.Clear();
                SetStatus(Loc.T("Готово."));
            }
            catch (Exception ex) { Warn(Loc.T("Ошибка очистки журнала: ") + ex.Message); }
        }

        // Немедленное действие: удаление старых снимков не ждёт «Применить».
        void BtnDeleteScreenshots_Click(object sender, RoutedEventArgs e)
        {
            if (ThemedMessageBox.Show(Loc.T("Удалить все сохранённые скриншоты?"), Loc.T("Удалить скриншоты"),
                MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
            int n = Tools.DeleteScreenshots();
            SetStatus(Loc.T("Удалено снимков: ") + n);
            Log.Write("screenshots deleted: " + n);
        }
    }
}
