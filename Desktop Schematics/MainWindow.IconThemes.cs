using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace MonitorPresets
{
    public partial class MainWindow : Window
    {
        bool updatingThemes;
        IconThemeEntry formTheme;
        bool formNew;

        public IconThemeEntry SelectedIconTheme
        {
            get { return ThemeList == null ? null : ThemeList.SelectedItem as IconThemeEntry; }
            set { if (ThemeList != null) ThemeList.SelectedItem = value; }
        }

        void RefreshIconThemes()
        {
            updatingThemes = true;
            try
            {
                IconThemeState state = IconThemeStore.Load();
                IconThemeStore.Save(state);
                foreach (IconThemeEntry item in state.Themes)
                {
                    if (item == null) continue;
                    item.IsActive = string.Equals(item.Id, state.ActiveId, StringComparison.OrdinalIgnoreCase);
                    item.ModeLabel = string.IsNullOrEmpty(item.Mode)
                        ? "Tint" : Loc.T("Подложка + глиф");
                    if (string.IsNullOrEmpty(item.Created)) item.Created = "—";
                }
                ThemeList.ItemsSource = state.Themes;

                IconThemeEntry selected = null;
                foreach (IconThemeEntry theme in state.Themes)
                {
                    if (string.Equals(theme.Id, state.ActiveId, StringComparison.OrdinalIgnoreCase))
                    {
                        selected = theme;
                        break;
                    }
                }
                if (selected == null && state.Themes.Count > 0) selected = state.Themes[0];
                ThemeList.SelectedItem = selected;
                ThemeAskNew.IsChecked = state.AskOnCreate;
                UpdateThemeControls();
            }
            finally
            {
                updatingThemes = false;
            }
        }

        void UpdateThemeControls()
        {
            updatingThemes = true;
            try
            {
                IconThemeEntry theme = SelectedIconTheme;
                bool builtIn = theme == null || IconThemeStore.IsDefault(theme.Id);

                ThemeAccent.IsEnabled = !builtIn;
                ThemePreviewPanel.DataContext = theme;
                ThemeSecondary.IsEnabled = !builtIn;
                ThemeGradient.IsEnabled = !builtIn;
                ThemeCornerRadius.IsEnabled = !builtIn;
                ThemeBackground.IsEnabled = !builtIn;
                ThemeTransparency.IsEnabled = !builtIn;
                BtnThemeApply.IsEnabled = true;
                BtnThemeRestore.IsEnabled = true;
                if (BtnThemeEdit != null) BtnThemeEdit.IsEnabled = !builtIn;
                if (BtnThemeDuplicate != null) BtnThemeDuplicate.IsEnabled = !builtIn;
                if (BtnThemeRename != null) BtnThemeRename.IsEnabled = !builtIn;
                if (BtnThemeDelete != null) BtnThemeDelete.IsEnabled = !builtIn;
                if (ThemeMeta != null)
                    ThemeMeta.Text = theme == null ? "" :
                        Loc.T("Режим: ") + (theme.ModeLabel ?? "Tint") + " · " +
                        Loc.T("Создана: ") + (theme.Created ?? "—") + " · " +
                        Loc.T("Активна: ") + (theme.IsActive ? Loc.T("да") : Loc.T("нет"));

                ThemePreviewTitle.Text = theme == null ? Loc.T("Шаблон темы") : theme.Name;
                if (builtIn)
                    ThemePreviewHint.Text = Loc.T("Исходный значок без темы, запрос не показывается.");
                else
                    ThemePreviewHint.Text = Loc.T("Шаблон применяется ко всем .lnk на рабочем столе.");

                if (theme == null) return;
                ThemeAccent.Text = theme.Accent ?? "";
                ThemeSecondary.Text = theme.Secondary ?? "";
                ThemeGradient.IsChecked = theme.Gradient;
                ThemeCornerRadius.Text = theme.CornerRadius.ToString(CultureInfo.InvariantCulture);
                ThemeBackground.Text = theme.Background ?? "";
                ThemeTransparency.Text = theme.Transparency.ToString(CultureInfo.InvariantCulture);
            }
            finally
            {
                updatingThemes = false;
            }
        }

        void ThemeList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateThemeControls();
        }

        void ThemeContextMenu_Opened(object sender, RoutedEventArgs e)
        {
            bool builtIn = SelectedIconTheme == null || IconThemeStore.IsDefault(SelectedIconTheme.Id);
            ThemeEditItem.IsEnabled = !builtIn;
            ThemeDuplicateItem.IsEnabled = !builtIn;
            ThemeDeleteItem.IsEnabled = !builtIn;
        }

        void BtnIconThemeNew_Click(object sender, RoutedEventArgs e)
        {
            ShowThemeForm(null);
        }

        void BtnThemeEdit_Click(object sender, RoutedEventArgs e)
        {
            ShowThemeForm(SelectedIconTheme);
        }

        void IconThemeEdit_Click(object sender, RoutedEventArgs e)
        {
            ShowThemeForm(SelectedIconTheme);
        }

        void IconThemeDuplicate_Click(object sender, RoutedEventArgs e)
        {
            IconThemeEntry theme = SelectedIconTheme;
            if (theme == null) return;
            IconThemeStore.Duplicate(theme.Id);
            RefreshIconThemes();
        }

        void IconThemeDelete_Click(object sender, RoutedEventArgs e)
        {
            IconThemeEntry theme = SelectedIconTheme;
            if (theme == null || IconThemeStore.IsDefault(theme.Id)) return;
            MessageBoxResult answer = ThemedMessageBox.Show(this,
                Loc.T("Удалить тему ") + theme.Name + "?",
                Loc.T("Тема"), MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (answer != MessageBoxResult.Yes) return;
            IconThemeStore.Remove(theme.Id);
            RefreshIconThemes();
            IconThemeService.ApplyAll();
            LogUi(Loc.T("Тема удалена."));
        }

        void BtnThemeApply_Click(object sender, RoutedEventArgs e)
        {
            IconThemeEntry theme = SelectedIconTheme;
            if (theme == null || IconThemeStore.IsDefault(theme.Id)) return;
            IconThemeStore.SetActive(theme.Id);
            IconThemeService.ApplyAll();
            RefreshIconThemes();
            LogUi(Loc.T("Тема применена ко всем .lnk."));
        }

        void BtnThemeRestore_Click(object sender, RoutedEventArgs e)
        {
            IconThemeStore.SetActive(IconThemeStore.DefaultId);
            IconThemeService.RestoreAll();
            RefreshIconThemes();
            LogUi(Loc.T("Стандартные значки восстановлены."));
        }

        void ThemeAskNew_Changed(object sender, RoutedEventArgs e)
        {
            if (updatingThemes) return;
            IconThemeStore.SetAskOnCreate(ThemeAskNew.IsChecked == true);
        }

        void ThemeField_Changed(object sender, RoutedEventArgs e)
        {
            if (updatingThemes) return;
            IconThemeEntry theme = SelectedIconTheme;
            if (theme == null || IconThemeStore.IsDefault(theme.Id)) return;

            int value;
            theme.Accent = ThemeAccent.Text;
            theme.Secondary = ThemeSecondary.Text;
            theme.Gradient = ThemeGradient.IsChecked == true;
            if (int.TryParse(ThemeCornerRadius.Text, NumberStyles.Integer,
                             CultureInfo.InvariantCulture, out value))
                theme.CornerRadius = value;
            theme.Background = ThemeBackground.Text;
            if (int.TryParse(ThemeTransparency.Text, NumberStyles.Integer,
                             CultureInfo.InvariantCulture, out value))
                theme.Transparency = value;

            IconThemeState state = IconThemeStore.Load();
            foreach (IconThemeEntry item in state.Themes)
            {
                if (string.Equals(item.Id, theme.Id, StringComparison.OrdinalIgnoreCase))
                {
                    item.Accent = theme.Accent;
                    item.Secondary = theme.Secondary;
                    item.Gradient = theme.Gradient;
                    item.CornerRadius = theme.CornerRadius;
                    item.Background = theme.Background;
                    item.Transparency = theme.Transparency;
                    break;
                }
            }
            IconThemeStore.Save(state);
        }

        void ShowThemeForm(IconThemeEntry theme)
        {
            formTheme = theme;
            formNew = theme == null;
            IconThemeEntry source = theme ?? new IconThemeEntry();
            ThemeName.Text = formNew ? "" : (theme.Name ?? "");
            ThemePlateColor1.Text = source.PlateColor1 ?? "";
            ThemePlateColor2.Text = source.PlateColor2 ?? "";
            ThemeGlyphColor.Text = source.GlyphColor ?? "";
            ThemePlateGradient.IsChecked = source.PlateGradient;
            ThemePlateAngle.Text = source.PlateAngle.ToString(CultureInfo.InvariantCulture);
            ThemePlateOpacity.Text = source.PlateOpacity.ToString(CultureInfo.InvariantCulture);
            ThemeGlyphOpacity.Text = source.GlyphOpacity.ToString(CultureInfo.InvariantCulture);
            ThemePlateRadiusPercent.Text = source.PlateRadiusPercent.ToString(CultureInfo.InvariantCulture);
            ThemeMaskThreshold.Text = source.MaskThreshold.ToString(CultureInfo.InvariantCulture);
            ThemeModeCombo.SelectedIndex = string.Equals(source.Mode, IconThemeStore.ModePlateGlyph,
                StringComparison.OrdinalIgnoreCase) ? 1 : 0;
            ThemeFormError.Visibility = Visibility.Collapsed;
            ThemeFormPreview.DataContext = source;
            ThemePreviewPanel.Visibility = Visibility.Collapsed;
            ThemeFormPanel.Visibility = Visibility.Visible;
            UpdateThemeFormPreview();
        }

        void HideThemeForm()
        {
            ThemeFormPanel.Visibility = Visibility.Collapsed;
            ThemePreviewPanel.Visibility = Visibility.Visible;
            formTheme = null;
            formNew = false;
        }

        void ThemeModeCombo_Changed(object sender, SelectionChangedEventArgs e)
        {
            UpdateThemeFormPreview();
        }

        void ThemeFormField_Changed(object sender, RoutedEventArgs e)
        {
            UpdateThemeFormPreview();
        }

        void UpdateThemeFormPreview()
        {
            bool plate = ThemeModeCombo != null && ThemeModeCombo.SelectedIndex == 1;
            if (ThemePlateFields != null)
                ThemePlateFields.Visibility = plate ? Visibility.Visible : Visibility.Collapsed;
            IconThemeEntry source = ThemeFormPreview == null ? null : ThemeFormPreview.DataContext as IconThemeEntry;
            if (source != null && ThemePlateColor1 != null) source.PlateColor1 = ThemePlateColor1.Text.Trim();
        }

        void BtnThemeCancel_Click(object sender, RoutedEventArgs e)
        {
            HideThemeForm();
        }

        static int FormInt(TextBox box, int fallback)
        {
            int value;
            return int.TryParse(box.Text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out value)
                ? value : fallback;
        }

        void ApplyFormTo(IconThemeEntry target, string name)
        {
            target.Name = name;
            target.Mode = ThemeModeCombo.SelectedIndex == 1 ? IconThemeStore.ModePlateGlyph : "";
            target.PlateColor1 = ThemePlateColor1.Text.Trim();
            target.PlateColor2 = ThemePlateColor2.Text.Trim();
            target.GlyphColor = ThemeGlyphColor.Text.Trim();
            target.PlateGradient = ThemePlateGradient.IsChecked == true;
            target.PlateAngle = FormInt(ThemePlateAngle, 160);
            target.PlateOpacity = FormInt(ThemePlateOpacity, 100);
            target.GlyphOpacity = FormInt(ThemeGlyphOpacity, 100);
            target.PlateRadiusPercent = FormInt(ThemePlateRadiusPercent, 22);
            target.MaskThreshold = FormInt(ThemeMaskThreshold, 128);
            if (string.IsNullOrEmpty(target.Created))
                target.Created = System.DateTime.Now.ToString("dd.MM.yyyy");
        }

        void BtnThemeSave_Click(object sender, RoutedEventArgs e)
        {
            string name = ThemeName.Text.Trim();
            var state = IconThemeStore.Load();
            bool duplicate = false;
            foreach (IconThemeEntry item in state.Themes)
                if (item != null && !string.Equals(item.Id, formTheme == null ? "" : formTheme.Id,
                                                   StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(item.Name, name, StringComparison.OrdinalIgnoreCase)) duplicate = true;
            if (string.IsNullOrEmpty(name) || duplicate)
            {
                ThemeFormError.Text = string.IsNullOrEmpty(name)
                    ? Loc.T("Введите имя темы.") : Loc.T("Тема с таким именем уже существует.");
                ThemeFormError.Visibility = Visibility.Visible;
                return;
            }

            string id;
            if (formNew)
            {
                id = IconThemeStore.Add(name).Id;
                state = IconThemeStore.Load();
            }
            else
            {
                id = formTheme.Id;
            }
            foreach (IconThemeEntry item in state.Themes)
            {
                if (item != null && string.Equals(item.Id, id, StringComparison.OrdinalIgnoreCase))
                {
                    ApplyFormTo(item, name);
                    break;
                }
            }
            IconThemeStore.Save(state);
            HideThemeForm();
            RefreshIconThemes();
            System.Collections.IEnumerable items = ThemeList.ItemsSource as System.Collections.IEnumerable;
            if (items != null)
                foreach (object o in items)
                {
                    IconThemeEntry entry = o as IconThemeEntry;
                    if (entry != null && string.Equals(entry.Id, id, StringComparison.OrdinalIgnoreCase))
                    {
                        SelectedIconTheme = entry;
                        break;
                    }
                }
        }

        void BtnThemeRename_Click(object sender, RoutedEventArgs e)
        {
            IconThemeEntry theme = SelectedIconTheme;
            if (theme == null || IconThemeStore.IsDefault(theme.Id)) return;
            var names = new List<string>();
            foreach (IconThemeEntry item in IconThemeStore.Load().Themes)
                if (item != null) names.Add(item.Name);
            var dlg = new RenameDialog(theme.Name, names);
            if (dlg.ShowDialog() == true && IconThemeStore.Rename(theme.Id, dlg.Result))
                RefreshIconThemes();
        }
    }
}
