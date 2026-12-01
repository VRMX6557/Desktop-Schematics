using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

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
                RenderBasePreview(theme);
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
            if (ThemeFormPreviewImage == null) return;
            try
            {
                IconThemeEntry tmp = new IconThemeEntry();
                if (source != null) CopyTheme(source, tmp);
                FillSnapshotFromForm(tmp);
                ThemeFormPreviewImage.Source = RenderThemePreviewImage(tmp);
            }
            catch { ThemeFormPreviewImage.Source = null; }
        }

        void RenderBasePreview(IconThemeEntry theme)
        {
            if (ThemePreviewImage == null) return;
            try { ThemePreviewImage.Source = RenderThemePreviewImage(theme); }
            catch { ThemePreviewImage.Source = null; }
        }

        static System.Windows.Media.Imaging.BitmapSource RenderThemePreviewImage(IconThemeEntry theme)
        {
            System.Drawing.Bitmap source = PreviewSample();
            if (source == null) return null;
            try
            {
                if (theme == null || IconThemeStore.IsDefault(theme.Id))
                    return ToBitmapSource(source);
                bool plate = string.Equals(theme.Mode, IconThemeStore.ModePlateGlyph, StringComparison.OrdinalIgnoreCase);
                System.Drawing.Bitmap rendered = plate
                    ? IconThemeArt.PlateTint(source, theme)
                    : IconThemeArt.Tint(source, theme);
                try { return ToBitmapSource(rendered); }
                finally { rendered.Dispose(); }
            }
            catch { return null; }
        }

        static System.Drawing.Bitmap previewSample;
        static System.Drawing.Bitmap PreviewSample()
        {
            if (previewSample != null) return previewSample;
            try
            {
                string exe = System.Reflection.Assembly.GetExecutingAssembly().Location;
                previewSample = IconThemeArt.Extract(exe);
            }
            catch { previewSample = null; }
            if (previewSample == null) previewSample = BuildSyntheticSample();
            return previewSample;
        }

        static System.Drawing.Bitmap BuildSyntheticSample()
        {
            var bmp = new System.Drawing.Bitmap(64, 64, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            using (var g = System.Drawing.Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(System.Drawing.Color.Transparent);
                using (var br = new System.Drawing.SolidBrush(System.Drawing.Color.White))
                    g.FillEllipse(br, 8, 8, 48, 48);
            }
            return bmp;
        }

        static System.Windows.Media.Imaging.BitmapSource ToBitmapSource(System.Drawing.Bitmap bmp)
        {
            using (var ms = new System.IO.MemoryStream())
            {
                bmp.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                ms.Position = 0;
                var img = new System.Windows.Media.Imaging.BitmapImage();
                img.BeginInit();
                img.CacheOption = System.Windows.Media.Imaging.BitmapCacheOption.OnLoad;
                img.StreamSource = ms;
                img.EndInit();
                img.Freeze();
                return img;
            }
        }

        static void CopyTheme(IconThemeEntry from, IconThemeEntry to)
        {
            to.Id = from.Id; to.Name = from.Name; to.Accent = from.Accent; to.Secondary = from.Secondary;
            to.Gradient = from.Gradient; to.CornerRadius = from.CornerRadius; to.Background = from.Background;
            to.Transparency = from.Transparency; to.BuiltIn = from.BuiltIn; to.Mode = from.Mode;
            to.PlateColor1 = from.PlateColor1; to.PlateColor2 = from.PlateColor2; to.GlyphColor = from.GlyphColor;
            to.PlateGradient = from.PlateGradient; to.PlateAngle = from.PlateAngle; to.PlateOpacity = from.PlateOpacity;
            to.GlyphOpacity = from.GlyphOpacity; to.PlateRadiusPercent = from.PlateRadiusPercent;
            to.MaskThreshold = from.MaskThreshold; to.Created = from.Created; to.IsActive = from.IsActive;
        }

        void FillSnapshotFromForm(IconThemeEntry tmp)
        {
            if (ThemeModeCombo != null)
                tmp.Mode = ThemeModeCombo.SelectedIndex == 1 ? IconThemeStore.ModePlateGlyph : "";
            if (ThemeAccent != null) tmp.Accent = ThemeAccent.Text.Trim();
            if (ThemeSecondary != null) tmp.Secondary = ThemeSecondary.Text.Trim();
            if (ThemeGradient != null) tmp.Gradient = ThemeGradient.IsChecked == true;
            if (ThemeCornerRadius != null) tmp.CornerRadius = FormInt(ThemeCornerRadius, tmp.CornerRadius);
            if (ThemeBackground != null) tmp.Background = ThemeBackground.Text.Trim();
            if (ThemeTransparency != null) tmp.Transparency = FormInt(ThemeTransparency, tmp.Transparency);
            if (ThemePlateColor1 != null) tmp.PlateColor1 = ThemePlateColor1.Text.Trim();
            if (ThemePlateColor2 != null) tmp.PlateColor2 = ThemePlateColor2.Text.Trim();
            if (ThemeGlyphColor != null) tmp.GlyphColor = ThemeGlyphColor.Text.Trim();
            if (ThemePlateGradient != null) tmp.PlateGradient = ThemePlateGradient.IsChecked == true;
            if (ThemePlateAngle != null) tmp.PlateAngle = FormInt(ThemePlateAngle, tmp.PlateAngle);
            if (ThemePlateOpacity != null) tmp.PlateOpacity = FormInt(ThemePlateOpacity, tmp.PlateOpacity);
            if (ThemeGlyphOpacity != null) tmp.GlyphOpacity = FormInt(ThemeGlyphOpacity, tmp.GlyphOpacity);
            if (ThemePlateRadiusPercent != null) tmp.PlateRadiusPercent = FormInt(ThemePlateRadiusPercent, tmp.PlateRadiusPercent);
            if (ThemeMaskThreshold != null) tmp.MaskThreshold = FormInt(ThemeMaskThreshold, tmp.MaskThreshold);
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
