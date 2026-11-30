using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace MonitorPresets
{
    public partial class MainWindow : Window
    {
        bool updatingThemes;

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
                ThemeSecondary.IsEnabled = !builtIn;
                ThemeGradient.IsEnabled = !builtIn;
                ThemeCornerRadius.IsEnabled = !builtIn;
                ThemeBackground.IsEnabled = !builtIn;
                ThemeTransparency.IsEnabled = !builtIn;
                BtnThemeApply.IsEnabled = !builtIn;
                BtnThemeRestore.IsEnabled = true;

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
            IconThemeStore.Add(null);
            RefreshIconThemes();
            ThemeAccent.Focus();
        }

        void IconThemeEdit_Click(object sender, RoutedEventArgs e)
        {
            ThemeAccent.Focus();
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
    }
}
