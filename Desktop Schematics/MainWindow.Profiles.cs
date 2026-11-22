using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace MonitorPresets
{
    public partial class MainWindow
    {
        class ProfileItem
        {
            public ProfileBinding Profile;
            public bool IsNew { get; set; }
            public string DisplayName { get { return Profile == null ? "" : NameMarks.ProfileName(Profile.name); } }
            public string Info { get { return Profile == null ? "" : Profile.Description; } }
        }

        List<ProfileBinding> profiles = new List<ProfileBinding>();
        BitmapImage profileShotImage;
        ShotViewer profileViewer;

        public ProfileBinding SelectedProfile
        {
            get
            {
                if (ProfilesList == null) return null;
                ProfileItem it = ProfilesList.SelectedItem as ProfileItem;
                return it == null || it.IsNew ? null : it.Profile;
            }
        }

        public void RefreshProfiles()
        {
            if (ProfilesList == null) return;
            profiles = ProfileStore.Load();
            List<ProfileItem> items = profiles.Select(p => new ProfileItem { Profile = p }).ToList();
            items.Add(new ProfileItem { IsNew = true });
            ProfilesList.ItemsSource = items;
            if (profiles.Count > 0) ProfilesList.SelectedIndex = 0;
            else { ProfilesList.SelectedIndex = -1; RenderProfilePreview(); }
        }

        void ProfilesList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_suppress || ProfilesList == null || ApplySchemeCheck == null) return;
            ProfileBinding p = SelectedProfile;
            _suppress = true;
            try
            {
                ApplySchemeCheck.IsChecked = p != null && p.applyScheme;
                ApplyIconsCheck.IsChecked = p != null && p.applyIcons;
                ApplyWindowsCheck.IsChecked = p != null && p.applyWindows;
            }
            finally { _suppress = false; }
            RenderProfilePreview();
        }

        void ProfilesList_PreviewMouseRightButtonUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (ProfilesList == null) return;
            DependencyObject hit = ProfilesList.InputHitTest(e.GetPosition(ProfilesList)) as DependencyObject;
            while (hit != null)
            {
                ListBoxItem item = hit as ListBoxItem;
                if (item != null)
                {
                    int index = ProfilesList.ItemContainerGenerator.IndexFromContainer(item);
                    if (index >= 0) ProfilesList.SelectedIndex = index;
                    return;
                }
                hit = VisualTreeHelper.GetParent(hit);
            }
        }

        void ProfileApplyFlag_Changed(object sender, RoutedEventArgs e)
        {
            if (_suppress || ApplySchemeCheck == null) return;
            ProfileBinding p = SelectedProfile;
            if (p == null) return;
            p.applyScheme = ApplySchemeCheck.IsChecked == true;
            p.applyIcons = ApplyIconsCheck.IsChecked == true;
            p.applyWindows = ApplyWindowsCheck.IsChecked == true;
            ProfileStore.Save(profiles);
            RenderProfilePreview();
        }

        void ProfilePreviewOnly_Changed(object sender, RoutedEventArgs e)
        {
            if (PreviewSchemeCheck == null) return;
            ProfilePreviewOnly(sender == PreviewSchemeCheck ? "scheme"
                : sender == PreviewIconsCheck ? "icons" : "windows");
        }

        void ProfilePreviewOnly(string which)
        {
            if (_suppress || PreviewSchemeCheck == null || PreviewIconsCheck == null || PreviewWindowsCheck == null) return;
            _suppress = true;
            try
            {
                if (which == "scheme")
                {
                    PreviewSchemeCheck.IsChecked = true;
                    PreviewIconsCheck.IsChecked = false;
                    PreviewWindowsCheck.IsChecked = false;
                }
                else if (which == "icons")
                {
                    PreviewSchemeCheck.IsChecked = false;
                    PreviewIconsCheck.IsChecked = true;
                    PreviewWindowsCheck.IsChecked = false;
                }
                else
                {
                    PreviewSchemeCheck.IsChecked = false;
                    PreviewIconsCheck.IsChecked = false;
                    PreviewWindowsCheck.IsChecked = true;
                }
            }
            finally { _suppress = false; }
            RenderProfilePreview();
        }

        string ProfilePreviewPath(ProfileBinding p)
        {
            if (p == null || PreviewSchemeCheck == null || PreviewIconsCheck == null) return null;
            if (PreviewSchemeCheck.IsChecked == true)
            {
                string s = ProfileStore.SchemeOf(p);
                return s == ProfileStore.None ? null : DesktopCapture.PathOf(s);
            }
            if (PreviewIconsCheck.IsChecked == true)
            {
                string s = ProfileStore.IconsOf(p);
                return s == ProfileStore.None ? null : IconLayoutStore.ShotPathOf(s);
            }
            string w = ProfileStore.WindowsOf(p);
            return w == ProfileStore.None ? null : WindowLayoutStore.ShotPathOf(w);
        }

        void RenderProfilePreview()
        {
            if (ProfilePreviewCanvas == null || PreviewSchemeCheck == null || PreviewIconsCheck == null
                || ProfilePreviewHint == null || ProfilePreviewCaption == null || ProfilePreviewImage == null) return;
            ProfileBinding p = SelectedProfile;
            bool scheme = PreviewSchemeCheck.IsChecked == true;
            ProfilePreviewCanvas.Visibility = scheme ? Visibility.Visible : Visibility.Collapsed;
            ProfilePreviewImage.Visibility = scheme ? Visibility.Collapsed : Visibility.Visible;
            string name = "";
            if (p == null)
            {
                ProfilePreviewCaption.Text = "";
                ProfilePreviewHint.Visibility = Visibility.Collapsed;
                return;
            }
            string path = ProfilePreviewPath(p);
            if (scheme)
            {
                string s = ProfileStore.SchemeOf(p);
                Scheme pr = SchemeStore.LoadAll().FirstOrDefault(x => x.name == s) == null ? new Scheme { name = s } : SchemeStore.LoadAll().FirstOrDefault(x => x.name == s);
                if (pr == null) pr = new Scheme { name = s };
                ProfilePreviewHint.Text = PreviewHelper.RenderMonitors(ProfilePreviewCanvas, pr, path,
                    true, ref profileShotImage, delegate(string key) { return (Brush)FindResource(key); });
                ProfilePreviewHint.Visibility = Visibility.Visible;
                ProfilePreviewCaption.Text = "Схема: " + NameMarks.SchemeName(s == ProfileStore.None ? "−" : s);
            }
            else
            {
                BitmapImage img = PreviewHelper.LoadShot(path, ref profileShotImage);
                ProfilePreviewImage.Source = img;
                ProfilePreviewHint.Visibility = img == null ? Visibility.Visible : Visibility.Collapsed;
                ProfilePreviewCaption.Text = (PreviewIconsCheck.IsChecked == true ? "Значки: " : "Окна: ")
                    + NameMarks.IconName(img == null ? "−" : Path.GetFileNameWithoutExtension(path));
            }
        }

        void ProfilePreview_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            ProfileBinding p = SelectedProfile;
            string path = ProfilePreviewPath(p);
            if (string.IsNullOrEmpty(path)) return;
            var bounds = new List<CfgMonitor>();
            if (p != null && PreviewSchemeCheck.IsChecked == true)
            {
                string s = ProfileStore.SchemeOf(p);
                Scheme pr = SchemeStore.LoadAll().FirstOrDefault(x => x.name == s) == null ? new Scheme { name = s } : SchemeStore.LoadAll().FirstOrDefault(x => x.name == s);
                if (pr != null) bounds = SchemeLayout.Load(pr);
            }
            PreviewHelper.OpenShot(this, path, p == null ? "" : p.name, bounds, profileViewer,
                delegate(ShotViewer v) { profileViewer = v; });
        }

        void BtnProfileNew_Click(object sender, RoutedEventArgs e) { EditProfile(null); }

        void BtnProfileEdit_Click(object sender, RoutedEventArgs e)
        {
            ProfileBinding p = SelectedProfile;
            if (p == null) { Warn("Выберите профиль."); return; }
            EditProfile(p);
        }

        void BtnProfileDuplicate_Click(object sender, RoutedEventArgs e)
        {
            ProfileBinding p = SelectedProfile;
            if (p == null) { Warn("Выберите профиль."); return; }
            ProfileBinding copy = new ProfileBinding
            {
                name = p.name + " (копия)",
                scheme = p.scheme, icons = p.icons, windows = p.windows,
                applyScheme = p.applyScheme, applyIcons = p.applyIcons, applyWindows = p.applyWindows
            };
            profiles.Add(copy);
            ProfileStore.Save(profiles);
            RefreshProfiles();
        }

        void BtnProfileDelete_Click(object sender, RoutedEventArgs e)
        {
            ProfileBinding p = SelectedProfile;
            if (p == null) { Warn("Выберите профиль."); return; }
            if (MessageBox.Show("Удалить профиль «" + p.name + "»?", "Профили",
                    MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
            profiles.Remove(p);
            ProfileStore.Save(profiles);
            RefreshProfiles();
        }

        void EditProfile(ProfileBinding editing)
        {
            var schemes = SchemeStore.LoadAll().Select(x => x.name).ToList();
            var icons = IconLayoutStore.List();
            var windows = WindowLayoutStore.List();
            var dlg = new ProfileDialog(schemes, icons, windows, editing) { Owner = this };
            if (dlg.ShowDialog() != true || dlg.Chosen == null) return;
            ProfileBinding target = editing;
            if (target == null)
            {
                target = new ProfileBinding();
                profiles.Add(target);
            }
            target.name = dlg.Chosen.Name;
            target.scheme = dlg.Chosen.Scheme;
            target.icons = dlg.Chosen.Icons;
            target.windows = dlg.Chosen.Windows;
            target.applyScheme = dlg.Chosen.ApplyScheme;
            target.applyIcons = dlg.Chosen.ApplyIcons;
            target.applyWindows = dlg.Chosen.ApplyWindows;
            ProfileStore.Save(profiles);
            RefreshProfiles();
        }

        void BtnProfileApply_Click(object sender, RoutedEventArgs e)
        {
            ProfileBinding p = SelectedProfile;
            if (p == null) { Warn("Выберите профиль."); return; }
            if (_applying) { Warn("Применение уже выполняется."); return; }
            ApplyProfile(p);
        }

        public bool ApplyProfile(ProfileBinding p)
        {
            if (p == null) return false;
            string scheme = ProfileStore.SchemeOf(p);
            string icons = ProfileStore.IconsOf(p);
            string windows = ProfileStore.WindowsOf(p);
            if (scheme == ProfileStore.None && icons == ProfileStore.None && windows == ProfileStore.None)
            {
                Warn("В профиле нет категорий для применения.");
                return false;
            }
            CompatibilityResult compat = ProfileCompatibility.Check(p);
            if (!compat.Ok)
            {
                if (MessageBox.Show(compat.Message + "\n\nПрименить всё равно?", "Совместимость профиля",
                        MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return false;
            }
            else if (compat.Warning) LogUi(compat.Message);
            _applying = true;
            try
            {
                bool ok = App.ApplyBinding(scheme, icons, windows, "Профиль: " + p.name, delegate(string s) { LogUi(s); });
                SetStatus(ok ? "Профиль применён: " + p.name : "Не удалось применить профиль");
                return ok;
            }
            finally { _applying = false; }
        }
    }
}
