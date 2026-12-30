using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Media.Imaging;

namespace MonitorPresets
{
    public partial class MainWindow
    {
        class ProfileCategoryItem
        {
            public MarkedName Name { get; set; }
            public NameKind Kind { get; set; }
            public Brush Brush { get; set; }
            public double IconWidth { get; set; }
            public double Opacity { get; set; }
        }

        class ProfileItem : INotifyPropertyChanged
        {
            public ProfileBinding Profile;
            public List<ProfileCategoryItem> Categories { get; set; }
            public MarkedName DisplayName { get { return Profile == null ? new MarkedName(NameKind.Profile, "") : NameMarks.ProfileName(Profile.name); } }
            public string Info { get { return Profile == null ? "" : Profile.Description; } }
            bool applied;
            public bool Applied
            {
                get { return applied; }
                set
                {
                    if (applied == value) return;
                    applied = value;
                    PropertyChangedEventHandler handler = PropertyChanged;
                    if (handler != null) handler(this, new PropertyChangedEventArgs("Applied"));
                }
            }
            public event PropertyChangedEventHandler PropertyChanged;
        }

        // Предупреждение перед захватом снимка: Enter выбирает «Отмена».
        class ProfileShotWarningDialog : Window
        {
            public ProfileShotWarningDialog()
            {
                Title = Loc.T("Сделать скриншот");
                Width = 430;
                SizeToContent = SizeToContent.Height;
                ResizeMode = ResizeMode.NoResize;
                WindowStartupLocation = WindowStartupLocation.CenterOwner;
                Background = (Brush)FindResource("WindowBg");

                var root = new StackPanel { Margin = new Thickness(16) };
                root.Children.Add(new TextBlock
                {
                    Text = Loc.T("Для корректного отображения предпросмотра лучше сначала применить профиль"),
                    Foreground = (Brush)FindResource("Fg"),
                    TextWrapping = TextWrapping.Wrap,
                    Margin = new Thickness(0, 0, 0, 16)
                });
                var row = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
                var cancel = new Button
                {
                    Content = Loc.T("Отмена"),
                    Width = 90,
                    IsDefault = true,
                    IsCancel = true,
                    Margin = new Thickness(0, 0, 8, 0)
                };
                var proceed = new Button { Content = Loc.T("Продолжить"), Width = 110 };
                cancel.Click += delegate { DialogResult = false; };
                proceed.Click += delegate { DialogResult = true; };
                row.Children.Add(cancel);
                row.Children.Add(proceed);
                root.Children.Add(row);
                Content = root;
                Localizer.Apply(this);
            }
        }

        List<ProfileBinding> profiles = new List<ProfileBinding>();
        BitmapImage profileShotImage;
        ShotViewer profileViewer;
        bool previewResizing;

        public ProfileBinding SelectedProfile
        {
            get
            {
                if (ProfilesList == null) return null;
                ProfileItem it = ProfilesList.SelectedItem as ProfileItem;
                return it == null ? null : it.Profile;
            }
        }

        public void RefreshProfiles()
        {
            if (ProfilesList == null) return;
            profiles = ProfileStore.Load();
            List<ProfileItem> items = profiles.Select(p => new ProfileItem { Profile = p, Categories = BuildCategories(p) }).ToList();
            ProfilesList.ItemsSource = items;
            if (profiles.Count > 0) ProfilesList.SelectedIndex = 0;
            else { ProfilesList.SelectedIndex = -1; RenderProfilePreview(); }
            RefreshAppliedMarks();
        }

        void ProfilesList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_suppress || ProfilesList == null || ProfileSchemeToggle == null || ProfileBrightnessToggle == null) return;
            ProfileBinding p = SelectedProfile;
            _suppress = true;
            try
            {
                ProfileSchemeToggle.IsChecked = p != null && p.applyScheme && p.ApplyLayout;
                ProfileIconsToggle.IsChecked = p != null && p.applyIcons;
                ProfileWindowsToggle.IsChecked = p != null && p.applyWindows;
                ProfileBrightnessToggle.IsChecked = p != null && p.ApplyBrightness;
                ProfileDimmingToggle.IsChecked = p != null && p.ApplyDimming;
                RefreshProfileDataToggles(p);
            }
            finally { _suppress = false; }
            RenderProfilePreview();
        }

        List<ProfileCategoryItem> BuildCategories(ProfileBinding p)
        {
            var list = new List<ProfileCategoryItem>();
            if (p == null) return list;

            Brush fallback = FindResource("FgDimStrong") as Brush;

            string scheme = ProfileStore.SchemeOf(p);
            if (!string.IsNullOrEmpty(scheme) && scheme != ProfileStore.None)
            {
                Scheme sc = SchemeOfProfile(p);
                bool hasBrightness = sc != null && sc.HasBrightnessData && p.ApplyBrightness;
                bool hasDimming = sc != null && sc.HasDimmingData && p.ApplyDimming;
                MarkedName marked = sc != null
                    ? NameMarks.SchemeName(scheme, hasBrightness, hasDimming)
                    : new MarkedName(NameKind.Scheme, scheme);
                Brush brush = new SchemeIconBrushConverter().Convert(marked, typeof(Brush), "profileCard", CultureInfo.InvariantCulture) as Brush ?? fallback;
                list.Add(new ProfileCategoryItem
                {
                    Name = marked,
                    Kind = NameKind.Scheme,
                    Brush = brush,
                    IconWidth = 13,
                    Opacity = p.applyScheme ? 1.0 : 0.55
                });
            }

            string icons = ProfileStore.IconsOf(p);
            if (!string.IsNullOrEmpty(icons) && icons != ProfileStore.None)
            {
                list.Add(new ProfileCategoryItem
                {
                    Name = NameMarks.IconName(icons),
                    Kind = NameKind.Icon,
                    Brush = fallback,
                    IconWidth = 13,
                    Opacity = p.applyIcons ? 1.0 : 0.55
                });
            }

            string windows = ProfileStore.WindowsOf(p);
            if (!string.IsNullOrEmpty(windows) && windows != ProfileStore.None)
            {
                list.Add(new ProfileCategoryItem
                {
                    Name = NameMarks.WindowName(windows),
                    Kind = NameKind.Window,
                    Brush = fallback,
                    IconWidth = 13,
                    Opacity = p.applyWindows ? 1.0 : 0.55
                });
            }

            if (list.Count == 0)
            {
                list.Add(new ProfileCategoryItem
                {
                    Name = new MarkedName(NameKind.None, Loc.T("Нет применённых категорий")),
                    Kind = NameKind.None,
                    Brush = fallback,
                    IconWidth = 0,
                    Opacity = 1.0
                });
            }
            return list;
        }

        Scheme SchemeOfProfile(ProfileBinding p)
        {
            string name = ProfileStore.SchemeOf(p);
            if (string.IsNullOrEmpty(name) || name == "-") return null;
            return SchemeStore.LoadAll().FirstOrDefault(x => x.name == name);
        }

        void RefreshProfileDataToggles(ProfileBinding p)
        {
            if (ProfileBrightnessToggle == null || ProfileDimmingToggle == null) return;
            Scheme s = SchemeOfProfile(p);
            bool savedBrightness = p != null && p.ApplyBrightness;
            bool savedDimming = p != null && p.ApplyDimming;
            bool hasScheme = p != null && !string.IsNullOrEmpty(p.scheme) && p.scheme != ProfileStore.None;
            bool hasIcons = p != null && !string.IsNullOrEmpty(p.icons) && p.icons != ProfileStore.None;
            bool hasWindows = p != null && !string.IsNullOrEmpty(p.windows) && p.windows != ProfileStore.None;
            if (ProfileSchemeToggle != null)
            {
                ProfileSchemeToggle.IsEnabled = hasScheme;
                if (!hasScheme) ProfileSchemeToggle.IsChecked = false;
            }
            if (ProfileIconsToggle != null)
            {
                ProfileIconsToggle.IsEnabled = hasIcons;
                if (!hasIcons) ProfileIconsToggle.IsChecked = false;
            }
            if (ProfileWindowsToggle != null)
            {
                ProfileWindowsToggle.IsEnabled = hasWindows;
                if (!hasWindows) ProfileWindowsToggle.IsChecked = false;
            }
            // Яркость/затемнение доступны, когда схема выбрана и содержит данные,
            // даже если раскладка мониторов выключена.
            SchemeDataAvailability.Apply(ProfileBrightnessToggle, s != null && s.HasBrightnessData, savedBrightness, hasScheme);
            SchemeDataAvailability.Apply(ProfileDimmingToggle, s != null && s.HasDimmingData, savedDimming, hasScheme);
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
                hit = ParentOf(hit);
            }
        }

        void ProfileApplyFlag_Changed(object sender, RoutedEventArgs e)
        {
            if (_suppress || ProfileSchemeToggle == null) return;
            ProfileBinding p = SelectedProfile;
            if (p == null) return;
            if (ReferenceEquals(sender, ProfileSchemeToggle))
            {
                if (ProfileSchemeToggle.IsEnabled)
                {
                    p.applyLayout = ProfileSchemeToggle.IsChecked == true;
                    // Схема-источник остаётся выбранной, чтобы яркость/затемнение можно было применять без раскладки.
                    if (!string.IsNullOrEmpty(p.scheme) && p.scheme != ProfileStore.None) p.applyScheme = true;
                }
            }
            else if (ReferenceEquals(sender, ProfileIconsToggle))
                p.applyIcons = ProfileIconsToggle.IsEnabled ? ProfileIconsToggle.IsChecked == true : p.applyIcons;
            else if (ReferenceEquals(sender, ProfileWindowsToggle))
                p.applyWindows = ProfileWindowsToggle.IsEnabled ? ProfileWindowsToggle.IsChecked == true : p.applyWindows;
            else
            {
                if (ProfileSchemeToggle.IsEnabled)
                {
                    p.applyLayout = ProfileSchemeToggle.IsChecked == true;
                    if (!string.IsNullOrEmpty(p.scheme) && p.scheme != ProfileStore.None) p.applyScheme = true;
                }
                p.applyIcons = ProfileIconsToggle.IsEnabled ? ProfileIconsToggle.IsChecked == true : p.applyIcons;
                p.applyWindows = ProfileWindowsToggle.IsEnabled ? ProfileWindowsToggle.IsChecked == true : p.applyWindows;
            }
            RefreshProfileDataToggles(p);
            if (ProfileBrightnessToggle != null && ProfileBrightnessToggle.IsEnabled)
                p.applyBrightness = ProfileBrightnessToggle.IsChecked == true;
            if (ProfileDimmingToggle != null && ProfileDimmingToggle.IsEnabled)
                p.applyDimming = ProfileDimmingToggle.IsChecked == true;
            ProfileStore.Save(profiles);
        }

        void ProfileBrightnessToggle_Click(object sender, RoutedEventArgs e)
        {
            if (_suppress || ProfileBrightnessToggle == null) return;
            if (!ProfileBrightnessToggle.IsEnabled) return;
            ProfileBinding p = SelectedProfile;
            if (p == null) return;
            p.applyBrightness = ProfileBrightnessToggle.IsChecked == true;
            ProfileStore.Save(profiles);
        }

        void ProfileDimmingToggle_Click(object sender, RoutedEventArgs e)
        {
            if (_suppress || ProfileDimmingToggle == null) return;
            if (!ProfileDimmingToggle.IsEnabled) return;
            ProfileBinding p = SelectedProfile;
            if (p == null) return;
            p.applyDimming = ProfileDimmingToggle.IsChecked == true;
            ProfileStore.Save(profiles);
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

        // Предпросмотр читает сохранённые имена напрямую: Apply-флаги влияют
        // только на применение и не должны скрывать уже сохранённый снимок.
        string ProfilePreviewName(ProfileBinding p)
        {
            if (p == null) return ProfileStore.None;
            if (PreviewSchemeCheck.IsChecked == true)
                return string.IsNullOrEmpty(p.scheme) ? ProfileStore.None : p.scheme;
            if (PreviewIconsCheck.IsChecked == true)
                return string.IsNullOrEmpty(p.icons) ? ProfileStore.None : p.icons;
            return string.IsNullOrEmpty(p.windows) ? ProfileStore.None : p.windows;
        }

        string ProfilePreviewPath(ProfileBinding p)
        {
            if (p == null || PreviewSchemeCheck == null || PreviewIconsCheck == null) return null;
            string s = ProfilePreviewName(p);
            if (s == ProfileStore.None) return null;
            if (PreviewSchemeCheck.IsChecked == true) return DesktopCapture.PathOf(s);
            if (PreviewIconsCheck.IsChecked == true) return IconLayoutStore.ShotPathOf(s);
            return WindowLayoutStore.ShotPathOf(s);
        }

        void RenderProfilePreview()
        {
            if (ProfilePreviewCanvas == null || PreviewSchemeCheck == null || PreviewIconsCheck == null
                || ProfilePreviewCaption == null || ProfilePreviewImage == null) return;
            ProfileBinding p = SelectedProfile;
            bool scheme = PreviewSchemeCheck.IsChecked == true;
            ProfilePreviewCanvas.Visibility = scheme ? Visibility.Visible : Visibility.Collapsed;
            ProfilePreviewImage.Visibility = scheme ? Visibility.Collapsed : Visibility.Visible;
            if (p == null)
            {
                SetPreviewCaption(NameKind.Profile, "");
                return;
            }
            string path = ProfilePreviewPath(p);
            if (scheme)
            {
                string s = ProfilePreviewName(p);
                Scheme pr = SchemeStore.LoadAll().FirstOrDefault(x => x.name == s) ?? new Scheme { name = s };
                PreviewHelper.RenderMonitors(ProfilePreviewCanvas, pr, path,
                    true, ref profileShotImage, delegate(string key) { return (Brush)FindResource(key); });
                SetPreviewCaption(NameKind.Scheme, s);
            }
            else
            {
                BitmapImage img = PreviewHelper.LoadShot(path, ref profileShotImage);
                ProfilePreviewImage.Source = img;
                bool iconsPreview = PreviewIconsCheck.IsChecked == true;
                SetPreviewCaption(iconsPreview ? NameKind.Icon : NameKind.Window,
                    img == null ? "−" : Path.GetFileNameWithoutExtension(path));
            }
        }

        void SetPreviewCaption(NameKind kind, string name)
        {
            if (ProfilePreviewCaptionIcon == null || ProfilePreviewCaptionText == null) return;
            bool hasName = !string.IsNullOrEmpty(name) && name != ProfileStore.None;
            string key = kind == NameKind.Scheme ? "SchemeMarkGeometry"
                : kind == NameKind.Icon ? "IconMarkGeometry"
                : kind == NameKind.Window ? "WindowMarkGeometry"
                : "ProfileMarkGeometry";
            ProfilePreviewCaptionIcon.Data = hasName ? (Geometry)FindResource(key) : null;
            ProfilePreviewCaptionText.Text = hasName ? name : "−";
        }

        // Первая отрисовка профилей происходит до измерения ScrollViewer, поэтому
        // масштаб считается по запасной ширине. После измерения перерисовываем вид.
        void ProfilePreviewScroll_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (previewResizing) return;
            previewResizing = true;
            try { RenderProfilePreview(); }
            finally { previewResizing = false; }
        }

        void ProfilePreview_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            ProfileBinding p = SelectedProfile;
            string path = ProfilePreviewPath(p);
            if (string.IsNullOrEmpty(path)) return;
            var bounds = new List<CfgMonitor>();
            if (p != null && PreviewSchemeCheck.IsChecked == true)
            {
                string s = ProfilePreviewName(p);
                Scheme pr = SchemeStore.LoadAll().FirstOrDefault(x => x.name == s);
                if (pr != null) bounds = SchemeLayout.Load(pr);
            }
            PreviewHelper.OpenShot(this, path, p == null ? "" : p.name, bounds, profileViewer,
                delegate(ShotViewer v) { profileViewer = v; });
        }

        // Снимок обновляет снимок выбранной в предпросмотре категории, а не Apply-флаги.
        void BtnProfileShot_Click(object sender, RoutedEventArgs e)
        {
            ProfileBinding p = SelectedProfile;
            if (p == null) { Warn(Loc.T("Выберите профиль.")); return; }
            string name = ProfilePreviewName(p);
            if (string.IsNullOrEmpty(name) || name == ProfileStore.None)
            {
                Warn(Loc.T("Выберите категорию для снимка."));
                return;
            }
            if (AppUiSettings.ForbidScreenshots)
            {
                Warn(Loc.T("Создание скриншотов запрещено в настройках."));
                return;
            }
            var confirm = new ProfileShotWarningDialog { Owner = this };
            if (confirm.ShowDialog() != true) return;

            bool scheme = PreviewSchemeCheck.IsChecked == true;
            bool iconsPreview = PreviewIconsCheck.IsChecked == true;
            string path;
            string meta;
            List<IntPtr> keep = null;
            if (scheme)
            {
                path = DesktopCapture.PathOf(name);
                meta = DesktopCapture.MetaPathOf(name);
            }
            else if (iconsPreview)
            {
                path = IconLayoutStore.ShotPathOf(name);
                meta = IconLayoutStore.MetaPathOf(name);
            }
            else
            {
                path = WindowLayoutStore.ShotPathOf(name);
                meta = WindowLayoutStore.MetaPathOf(name);
                keep = new List<IntPtr>();
                WindowLayout layout = WindowLayoutStore.Load(name);
                if (layout != null)
                {
                    foreach (WindowInfo info in WindowLayoutStore.EnumerateForPicker(false, false))
                    {
                        foreach (WindowEntry entry in layout.Windows)
                        {
                            if (string.Equals(info.Proc, entry.Proc, StringComparison.OrdinalIgnoreCase) &&
                                string.Equals(info.Title, entry.Title, StringComparison.OrdinalIgnoreCase))
                            {
                                keep.Add(info.Hwnd);
                                break;
                            }
                        }
                    }
                }
            }

            IntPtr hwnd = new System.Windows.Interop.WindowInteropHelper(this).Handle;
            SetStatus(Loc.T("Снимаю предпросмотр..."));
            Task.Run(delegate
            {
                bool shotOk = false;
                try
                {
                    shotOk = scheme || iconsPreview
                        ? DesktopCapture.Save(path, hwnd, meta)
                        : DesktopCapture.SaveSelectedWindows(path, keep, hwnd, meta);
                }
                catch (Exception ex) { Log.Write("profile preview shot: " + ex.Message); }
                Dispatcher.Invoke(delegate
                {
                    if (shotOk)
                    {
                        // Файл перезаписан: сброс кэша, иначе предпросмотр покажет старый снимок.
                        ShotCache.Release(path);
                        PreviewHelper.ReleaseShot(ref profileShotImage);
                        RenderProfilePreview();
                        SetStatus(Loc.T("Снимок предпросмотра сохранён: ") + name);
                    }
                    else Warn(Loc.T("Не удалось сохранить снимок предпросмотра."));
                });
            });
        }

        void BtnProfileNew_Click(object sender, RoutedEventArgs e) { EditProfile(null); }

        void BtnProfileEdit_Click(object sender, RoutedEventArgs e)
        {
            ProfileBinding p = SelectedProfile;
            if (p == null) { Warn(Loc.T("Выберите профиль.")); return; }
            EditProfile(p);
        }

        void BtnProfileDuplicate_Click(object sender, RoutedEventArgs e)
        {
            ProfileBinding p = SelectedProfile;
            if (p == null) { Warn(Loc.T("Выберите профиль.")); return; }
            ProfileBinding copy = new ProfileBinding
            {
                name = p.name + Loc.T(" (копия)"),
                scheme = p.scheme, icons = p.icons, windows = p.windows,
                applyScheme = p.applyScheme, applyIcons = p.applyIcons, applyWindows = p.applyWindows,
                applyBrightness = p.applyBrightness, applyDimming = p.applyDimming
            };
            profiles.Add(copy);
            ProfileStore.Save(profiles);
            RefreshProfiles();
        }

        void BtnProfileDelete_Click(object sender, RoutedEventArgs e)
        {
            ProfileBinding p = SelectedProfile;
            if (p == null) { Warn(Loc.T("Выберите профиль.")); return; }
            if (ThemedMessageBox.Show(Loc.T("Удалить профиль «") + p.name + "»?", Loc.T("Профили"),
                    MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
            string oldName = p.name;
            profiles.Remove(p);
            ProfileStore.Save(profiles);
            SyncShortcutRemove(ShortcutStore.Profile, oldName);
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
            string oldName = editing != null ? editing.name : null;
            target.name = dlg.Chosen.Name;
            target.scheme = dlg.Chosen.Scheme;
            target.icons = dlg.Chosen.Icons;
            target.windows = dlg.Chosen.Windows;
            target.applyScheme = dlg.Chosen.ApplyScheme;
            target.applyIcons = dlg.Chosen.ApplyIcons;
            target.applyWindows = dlg.Chosen.ApplyWindows;
            target.applyBrightness = dlg.Chosen.ApplyBrightness;
            target.applyDimming = dlg.Chosen.ApplyDimming;
            ProfileStore.Save(profiles);
            if (!string.IsNullOrEmpty(oldName) && oldName != target.name)
                SyncShortcutRename(ShortcutStore.Profile, oldName, target.name);
            RefreshProfiles();
        }

        // Этап 10: «Показать план» из контекстного меню профиля (Dry-run, без применения).
        void ProfileMenuPlan_Click(object sender, RoutedEventArgs e)
        {
            ProfileBinding p = SelectedProfile;
            if (p == null) { Warn(Loc.T("Выберите профиль.")); return; }
            string schemeSource = ProfileStore.SchemeOf(p);
            string layoutScheme = ProfileStore.LayoutSchemeOf(p);
            string icons = ProfileStore.IconsOf(p);
            string windows = ProfileStore.WindowsOf(p);
            bool applyLayout = layoutScheme != ProfileStore.None;
            bool applyBrightness = p.ApplyBrightness && schemeSource != ProfileStore.None;
            bool applyDimming = p.ApplyDimming && schemeSource != ProfileStore.None;
            Scheme scheme = schemeSource != ProfileStore.None ? SchemeStore.FindScheme(schemeSource) : null;
            List<string> lines = DryRunPlan.Build(scheme, schemeSource, icons, windows, applyBrightness, applyDimming, applyLayout);
            DryRunPlan.Show(Loc.T("План применения — профиль «") + p.name + "»", lines);
        }

        void BtnProfileApply_Click(object sender, RoutedEventArgs e)
        {
            ProfileBinding p = SelectedProfile;
            if (p == null) { Warn(Loc.T("Выберите профиль.")); return; }
            if (_applying) { Warn(Loc.T("Применение уже выполняется.")); return; }
            ApplyProfile(p);
        }

        public bool ApplyProfile(ProfileBinding p)
        {
            if (p == null) return false;
            string schemeSource = ProfileStore.SchemeOf(p);
            string layoutScheme = ProfileStore.LayoutSchemeOf(p);
            string icons = ProfileStore.IconsOf(p);
            string windows = ProfileStore.WindowsOf(p);
            bool applyLayout = layoutScheme != ProfileStore.None;
            bool applyBrightness = p.ApplyBrightness && schemeSource != ProfileStore.None;
            bool applyDimming = p.ApplyDimming && schemeSource != ProfileStore.None;
            bool hasSchemeData = applyLayout || applyBrightness || applyDimming;
            string schemeForApply = hasSchemeData ? schemeSource : ProfileStore.None;
            if (schemeForApply == ProfileStore.None && icons == ProfileStore.None && windows == ProfileStore.None)
            {
                Warn(Loc.T("В профиле нет категорий для применения."));
                return false;
            }
            CompatibilityResult compat = ProfileCompatibility.Check(p);
            if (!compat.Ok)
            {
                if (ThemedMessageBox.Show(compat.Message + Loc.T("\n\nПрименить всё равно?"), Loc.T("Совместимость профиля"),
                        MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return false;
            }
            else if (compat.Warning) LogUi(compat.Message);
            _applying = true;
            try
            {
                bool ok = App.ApplyBinding(schemeForApply, icons, windows, Loc.T("Профиль: ") + p.name,
                    applyBrightness, applyDimming, applyLayout, delegate(string s) { LogUi(s); }, profileName: p.name);
                SetStatus(ok ? Loc.T("Профиль применён: ") + p.name : Loc.T("Не удалось применить профиль"));
                return ok;
            }
            finally { _applying = false; }
        }
    }
}
