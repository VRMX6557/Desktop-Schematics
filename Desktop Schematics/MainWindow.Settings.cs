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
                SettingsMarks.IsChecked = selMarks;
                SettingsAutostart.IsChecked = selAutostart;
                SettingsShowLog.IsChecked = selShowLog;
                SettingsBackground.IsChecked = selBackground;
                SettingsForbidScreenshots.IsChecked = selForbidScreenshots;

                // Голосовой ввод: первый пункт — системное устройство по умолчанию.
                VoiceDeviceCombo.Items.Clear();
                VoiceDeviceCombo.Items.Add(Loc.T("Устройство по умолчанию"));
                foreach (string device in VoiceTriggerService.ListInputDevices())
                {
                    if (string.Equals(device, "Устройство по умолчанию", StringComparison.Ordinal)) continue;
                    VoiceDeviceCombo.Items.Add(device);
                }
                VoiceDeviceCombo.SelectedIndex = selVoiceDevice >= 0 && selVoiceDevice < VoiceDeviceCombo.Items.Count
                    ? selVoiceDevice : 0;
                VoiceAllowRecording.IsChecked = selVoiceAllow;
                VoiceDeviceCombo.IsEnabled = selVoiceAllow;

                Visibility logVisibility = selShowLog ? Visibility.Visible : Visibility.Collapsed;
                LogLabel.Visibility = logVisibility;
                LogBox.Visibility = logVisibility;
                // При скрытом журнале превью занимает освободившееся место снизу.
                PreviewRow.Height = selShowLog ? new GridLength(240) : new GridLength(1, GridUnitType.Star);
                LogRow.Height = selShowLog ? new GridLength(1, GridUnitType.Star) : new GridLength(0);
                // При скрытом журнале низ карточки совпадает с низом обводки «Применить».
                DetailsBorder.Margin = selShowLog ? new Thickness(0, 0, 0, 8) : new Thickness(0);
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

        void SettingsMarks_Changed(object sender, RoutedEventArgs e)
        {
            if (_suppress) return;
            App.AppliedSettings.Clear();
            selMarks = SettingsMarks.IsChecked == true;
            UpdatePendingMarkers();
        }

        void SettingsShowLog_Changed(object sender, RoutedEventArgs e)
        {
            if (_suppress) return;
            App.AppliedSettings.Clear();
            selShowLog = SettingsShowLog.IsChecked == true;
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

        void VoiceAllowRecording_Changed(object sender, RoutedEventArgs e)
        {
            if (_suppress) return;
            App.AppliedSettings.Clear();
            selVoiceAllow = VoiceAllowRecording.IsChecked == true;
            VoiceDeviceCombo.IsEnabled = selVoiceAllow;
            UpdatePendingMarkers();
        }

        void VoiceDeviceCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_suppress) return;
            App.AppliedSettings.Clear();
            selVoiceDevice = VoiceDeviceCombo.SelectedIndex;
            UpdatePendingMarkers();
        }

        bool HasPendingChanges()
        {
            return selTheme != baseTheme
                || selLang != baseLang
                || selAutostart != baseAutostart
                || selMarks != baseMarks
                || selShowLog != baseShowLog
                || selBackground != baseBackground
                || selForbidScreenshots != baseForbidScreenshots
                || selVoiceAllow != baseVoiceAllow
                || selVoiceDevice != baseVoiceDevice;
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
            SetItalic(SettingsMarks, selMarks != baseMarks);
            SetItalic(SettingsShowLog, selShowLog != baseShowLog);
            SetItalic(SettingsBackground, selBackground != baseBackground);
            SetItalic(SettingsForbidScreenshots, selForbidScreenshots != baseForbidScreenshots);
            SetItalic(VoiceAllowRecording, selVoiceAllow != baseVoiceAllow);
            SetItalic(VoiceDeviceCombo, selVoiceDevice != baseVoiceDevice);
            BtnSettingsApply.IsEnabled = HasPendingChanges();
        }

        // Единственная точка записи отложенных настроек.
        void ApplyPendingSettings()
        {
            if (!HasPendingChanges()) return;

            bool themeChanged = selTheme != baseTheme;
            bool langChanged = selLang != baseLang;

            AppSettings.Theme = selTheme;
            AppSettings.Lang = selLang;
            AutoStart.Set(selAutostart);
            AppUiSettings.Marks = selMarks;
            AppUiSettings.ShowLog = selShowLog;
            AppUiSettings.RunInBackground = selBackground;
            AppUiSettings.ForbidScreenshots = selForbidScreenshots;
            App.SetRunInBackground(selBackground);

            // Напротив применённых пунктов загорается зелёная точка вместо синей.
            App.AppliedSettings.Clear();
            if (themeChanged) App.AppliedSettings.Add("theme");
            if (langChanged) App.AppliedSettings.Add("lang");
            if (selAutostart != baseAutostart) App.AppliedSettings.Add("autostart");
            if (selMarks != baseMarks) App.AppliedSettings.Add("marks");
            if (selShowLog != baseShowLog) App.AppliedSettings.Add("showlog");
            if (selBackground != baseBackground) App.AppliedSettings.Add("background");
            if (selForbidScreenshots != baseForbidScreenshots) App.AppliedSettings.Add("screenshots");
            if (selVoiceAllow != baseVoiceAllow || selVoiceDevice != baseVoiceDevice) App.AppliedSettings.Add("voice");

            VoiceSettings voice = VoiceStore.Load();
            voice.allowRecording = selVoiceAllow;
            voice.deviceIndex = selVoiceDevice;
            VoiceStore.Save(voice);
            VoiceTriggerService.Instance.ApplySettings(voice, EventStore.Load().rules);
            baseVoiceAllow = selVoiceAllow;
            baseVoiceDevice = selVoiceDevice;

            SetStatus(Loc.T("Настройки применены."));

            // Базовое значение обновляем до пересоздания окна: иначе новый экземпляр
            // увидит старый флаг и покажет чекбокс как изменённый.
            baseForbidScreenshots = selForbidScreenshots;

            if (themeChanged || langChanged)
            {
                if (themeChanged) App.ApplyResources();
                // Окно пересоздаётся один раз для темы и/или языка.
                ((App)Application.Current).RebuildUiPublic();
                MainWindow current = Application.Current.MainWindow as MainWindow;
                if (current != null) current.SetStatusExternal(Loc.T("Настройки применены."));
                return;
            }

            baseTheme = selTheme;
            baseLang = selLang;
            baseAutostart = selAutostart;
            baseMarks = selMarks;
            baseShowLog = selShowLog;
            baseBackground = selBackground;

            try
            {
                RefreshPresets();
                RefreshIconLibrary();
                RefreshHotkeys();
                RefreshEvents();
            }
            catch (Exception ex) { Warn("Ошибка обновления меток: " + ex.Message); }

            Visibility logVisibility = selShowLog ? Visibility.Visible : Visibility.Collapsed;
            LogLabel.Visibility = logVisibility;
            LogBox.Visibility = logVisibility;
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
            catch (Exception ex) { Warn("Ошибка открытия журнала: " + ex.Message); }
        }

        void BtnSettingsClearLog_Click(object sender, RoutedEventArgs e)
        {
            string path = Path.Combine(Path.GetTempPath(), "DesktopSchematics.log");
            try
            {
                if (File.Exists(path)) File.WriteAllText(path, "");
                LogBox.Clear();
                SetStatus("Готово.");
            }
            catch (Exception ex) { Warn("Ошибка очистки журнала: " + ex.Message); }
        }

        // Немедленное действие: удаление старых снимков не ждёт «Применить».
        void BtnDeleteScreenshots_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show(Loc.T("Удалить все сохранённые скриншоты?"), Loc.T("Удалить скриншоты"),
                MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
            int n = Tools.DeleteScreenshots();
            SetStatus(Loc.T("Удалено снимков: ") + n);
            Log.Write("screenshots deleted: " + n);
        }
    }
}
