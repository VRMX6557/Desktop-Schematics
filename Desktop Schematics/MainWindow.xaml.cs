using System;
using System.Collections.Generic;
using System.ComponentModel;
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
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using Microsoft.Win32;              // SaveFileDialog (WPF)
using WinForms = System.Windows.Forms;

namespace MonitorPresets
{
    // Подсказка чекбокса горячей клавиши зависит от состояния привязки.


    public partial class MainWindow : Window
    {
        List<EditableMonitor> editorMonitors = new List<EditableMonitor>();
        Dictionary<EditableMonitor, Border> editorBoxes = new Dictionary<EditableMonitor, Border>();
        Dictionary<EditableMonitor, System.Windows.Shapes.Path> editorPrimaryBoxes = new Dictionary<EditableMonitor, System.Windows.Shapes.Path>();
        Dictionary<EditableMonitor, TextBox[]> editorPosBoxes = new Dictionary<EditableMonitor, TextBox[]>(); // [0]=X, [1]=Y — точечное обновление координат без пересборки списка
        EditableMonitor selectedEm;
        BitmapImage currentShotImage;  // decoded once, reused by the preview
        ShotViewer shotViewer;
        int _lastMainTabIndex;
        bool _suppress;
        bool _applying;
        bool _applyingScheme;
        bool _settingPrimary;
        bool _pickerSync;
        // Отложенное применение: базовые (сохранённые) и выбранные в UI значения.
        string baseTheme;
        string baseLang;
        string baseAccent;
        string baseDensity;
        bool baseAutostart;
        bool baseBackground;
        bool baseForbidScreenshots;
        bool baseReadOnly;
        bool baseShowStatusBar;
        string selTheme;
        string selLang;
        string selAccent;
        string selDensity;
        bool selAutostart;
        bool selBackground;
        bool selForbidScreenshots;
        bool selReadOnly;
        bool selShowStatusBar;
        Point _dragStart;
        bool _dragPending;
        // Одноразовый шлагбаум: гасит отложенное SelectionChanged после загрузки схемы пресета.
        bool suppressNextSchemeAutoRefresh;
        // Пока true, возврат на вкладку «Схема» не должен перезахватывать актуальные мониторы.
        bool showingPresetScheme;
        // Публичный интерфейс для XAML-триггера пустого списка («Создать»).
        public static string PickerCreateText { get { return Loc.T("Создать"); } }
        public bool SelectedRunInBackground { get { return selBackground; } }
        string currentShotPath;       // снимок стола в текущем предпросмотре
        ContextMenu _hkEmptyMenu;     // меню по пустому месту колонки горячих клавиш
        ContextMenu _hkItemMenu;      // меню по привязке (дублировать/изменить/удалить)
        ContextMenu _evEmptyMenu;     // меню по пустому месту колонки событий
        ContextMenu _evItemMenu;      // меню по правилу события

        class IconItem : INotifyPropertyChanged
        {
            public string Name { get; set; }
            public string Saved { get; set; }
            public MarkedName DisplayName
            {
                get { return NameMarks.IconName(Name); }
            }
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

        public MainWindow()
        {
            InitializeComponent();
            // Иконка группы панели задач должна быть appicon.ico независимо от
            // ярлыка, через который запущено приложение. HWND уже создан здесь.
            SourceInitialized += delegate
            {
                try { ShortcutLink.SetWindowAppIdentity(new WindowInteropHelper(this).Handle); }
                catch (Exception ex) { Log.Write("window app identity error: " + ex.Message); }
            };
            Localizer.Apply(this);
            SchemeGateSync.Apply(null, SchemeBrightnessToggle, SchemeDimmingToggle);
            RefreshWindowTitle();
            Loaded += delegate { Localizer.Apply(this); };
            _hkEmptyMenu = FindResource("HotkeyEmptyMenu") as ContextMenu;
            _hkItemMenu = FindResource("HotkeyItemMenu") as ContextMenu;
            _evEmptyMenu = FindResource("EventEmptyMenu") as ContextMenu;
            _evItemMenu = FindResource("EventItemMenu") as ContextMenu;
            TranslateMenu(_hkEmptyMenu);
            TranslateMenu(_hkItemMenu);
            TranslateMenu(_evEmptyMenu);
            TranslateMenu(_evItemMenu);
            // ItemContainerStyle не попадает в визуальное дерево: Localizer не переводит
            // Setter Value, поэтому подсказки пустых списков локализуем явно.
            LocalizeItemContainerToolTip(ProfilesList);
            LocalizeItemContainerToolTip(IconList);
            LocalizeItemContainerToolTip(WindowList);
            PreviewKeyDown += Scheme_PreviewKeyDown;
            PreviewKeyDown += TabSwitch_PreviewKeyDown;
            PreviewKeyDown += Undo_PreviewKeyDown;
            UndoStore.Changed += UndoStore_Changed;
            ApplyProgress.Changed += ApplyProgress_Changed;
            AutomationPause.Changed += AutomationPause_Changed;
            GuestMode.Changed += GuestMode_Changed;
            AppliedState.Changed += AppliedState_Changed;
            Closing += delegate { if (!App.BackgroundActive) DimOverlayManager.CloseAll(); };
            DemoMode.Changed += DemoMode_Changed;
            Closed += delegate { DemoMode.Changed -= DemoMode_Changed; };
            Closed += delegate { UndoStore.Changed -= UndoStore_Changed; };
            Closed += delegate { ApplyProgress.Changed -= ApplyProgress_Changed; };
            Closed += delegate { AutomationPause.Changed -= AutomationPause_Changed; };
            Closed += delegate { GuestMode.Changed -= GuestMode_Changed; };
            Closed += delegate { AppliedState.Changed -= AppliedState_Changed; };
            Closed += delegate { StopStatusClock(); };
            // База и выбранные значения совпадают: до «Применить» меняется только UI.
            // Инициализация идёт до RefreshSettingsUi(), который читает sel* для контролов.
            baseTheme = AppSettings.Theme;
            baseLang = AppSettings.Lang;
            baseAccent = AppSettings.Accent;
            baseDensity = AppSettings.ListDensity;
            baseAutostart = AutoStart.IsEnabled();
            baseBackground = AppUiSettings.RunInBackground;
            baseForbidScreenshots = AppUiSettings.ForbidScreenshots;
            baseReadOnly = AppUiSettings.ReadOnly;
            baseShowStatusBar = AppSettings.ShowStatusBar;
            selTheme = baseTheme;
            selLang = baseLang;
            selAccent = baseAccent;
            selDensity = baseDensity;
            selAutostart = baseAutostart;
            selBackground = baseBackground;
            selForbidScreenshots = baseForbidScreenshots;
            selReadOnly = baseReadOnly;
            selShowStatusBar = baseShowStatusBar;
            RefreshSettingsUi();
            try { RefreshIconLibrary(); }
            catch (Exception ex) { Log.Write("icon library refresh error: " + ex); }
            try { RefreshWindowLibrary(); }
            catch (Exception ex) { Log.Write("window library refresh error: " + ex); }
            try { RefreshProfiles(); }
            catch (Exception ex) { Log.Write("profiles refresh error: " + ex); }
            try { RefreshHotkeys(); }
            catch (Exception ex) { Log.Write("hotkeys refresh error: " + ex); }
            try { InitConnectionTab(); }
            catch (Exception ex) { Log.Write("connection tab init error: " + ex); }
            try { RefreshEvents(); }
            catch (Exception ex) { Log.Write("events refresh error: " + ex); }
            RefreshDemoUi();
            LogUi(Loc.T("Приложение запущено."));
            RefreshUndoUi();
            RefreshApplyProgressUi();
            RefreshPauseUi();
            RefreshGuestUi();
            RefreshReadOnlyUi();
            RefreshStatusInfo();
            StartStatusClock();
            SetStatus(Loc.T("Готово."));
        }

        static void LocalizeItemContainerToolTip(ListBox list)
        {
            if (list == null || list.ItemContainerStyle == null) return;
            foreach (object o in list.ItemContainerStyle.Setters)
            {
                Setter setter = o as Setter;
                if (setter == null || setter.Property != ToolTipService.ToolTipProperty) continue;
                if (setter.Value is string)
                {
                    try { setter.Value = Loc.T((string)setter.Value); }
                    catch (InvalidOperationException) { /* стиль уже запечатан */ }
                }
            }
        }

        static void TranslateMenu(ContextMenu menu)
        {
            if (menu == null) return;
            foreach (object o in menu.Items)
            {
                MenuItem item = o as MenuItem;
                if (item != null && item.Header is string)
                    item.Header = Loc.T((string)item.Header);
            }
        }

        // ======================= logging / status =======================
        void LogUi(string s)
        {
            LogBox.AppendText("[" + DateTime.Now.ToString("HH:mm:ss") + "] " + Loc.Msg(s) + Environment.NewLine);
            LogBox.ScrollToEnd();
            Log.Write(s);
        }
        void SetStatus(string s, NameKind? kind = null)
        {
            StatusMark.Data = kind.HasValue ? MarkVisual.GeometryFor(StatusMark, kind.Value) : null;
            StatusMark.Visibility = kind.HasValue && AppUiSettings.Marks ? Visibility.Visible : Visibility.Collapsed;
            StatusLabel.Text = Loc.Msg(s);
        }
        public void SetStatusExternal(string s) { SetStatus(s); }
        public void LogUiExternal(string s) { LogUi(s); }

        // ======================= этап 31: индикатор применения =======================
        void ApplyProgress_Changed() { RefreshApplyProgressUi(); }

        void RefreshApplyProgressUi()
        {
            if (ApplyProgressPanel == null) return;
            if (!Dispatcher.CheckAccess())
            {
                Dispatcher.BeginInvoke(new Action(RefreshApplyProgressUi));
                return;
            }
            bool active = ApplyProgress.IsActive;
            ApplyProgressPanel.Visibility = active ? Visibility.Visible : Visibility.Collapsed;
            ApplyProgressText.Text = active ? Loc.T("Применяю…") + " " + ApplyProgress.Label : "";
        }

        // ======================= этап 30: пауза автоматизации =======================
        void AutomationPause_Changed() { RefreshPauseUi(); }

        void RefreshPauseUi()
        {
            if (PauseBadge == null) return;
            if (!Dispatcher.CheckAccess())
            {
                Dispatcher.BeginInvoke(new Action(RefreshPauseUi));
                return;
            }
            bool paused = AutomationPause.IsPaused;
            PauseBadge.Visibility = paused ? Visibility.Visible : Visibility.Collapsed;
            PauseBadgeText.Text = paused ? ("⏸ " + AutomationPause.StatusText()) : "";
        }

        // ======================= этап 68: гостевой режим =======================
        void GuestMode_Changed() { RefreshGuestUi(); }

        void RefreshGuestUi()
        {
            if (GuestBadge == null) return;
            if (!Dispatcher.CheckAccess())
            {
                Dispatcher.BeginInvoke(new Action(RefreshGuestUi));
                return;
            }
            bool active = GuestMode.IsActive;
            GuestBadge.Visibility = active ? Visibility.Visible : Visibility.Collapsed;
            GuestBadgeText.Text = active ? ("⏱ " + GuestMode.StatusText()) : "";
            if (BtnGuestReturn != null)
            {
                BtnGuestReturn.Visibility = active ? Visibility.Visible : Visibility.Collapsed;
                BtnGuestReturn.Content = Loc.T("Вернуть сейчас");
            }
        }

        void BtnGuestReturn_Click(object sender, RoutedEventArgs e)
        {
            if (!GuestMode.IsActive) return;
            GuestMode.ReturnNow();
            SetStatus(Loc.T("Гостевой режим завершён."));
            LogUi(Loc.T("Гостевой режим завершён."));
        }

        // ======================= этап 41: только чтение =======================
        void RefreshReadOnlyUi()
        {
            if (ReadOnlyBadge == null) return;
            if (!Dispatcher.CheckAccess())
            {
                Dispatcher.BeginInvoke(new Action(RefreshReadOnlyUi));
                return;
            }
            ReadOnlyBadge.Visibility = AppUiSettings.ReadOnly ? Visibility.Visible : Visibility.Collapsed;
        }

        // ======================= этап 5: отмена применения =======================
        void UndoStore_Changed() { RefreshUndoUi(); }

        void RefreshUndoUi()
        {
            if (BtnUndo == null) return;
            if (!Dispatcher.CheckAccess())
            {
                Dispatcher.BeginInvoke(new Action(RefreshUndoUi));
                return;
            }
            bool can = UndoStore.CanUndo;
            string label = can ? UndoStore.TopLabel : "";
            BtnUndo.Visibility = can ? Visibility.Visible : Visibility.Collapsed;
            BtnUndo.Content = can ? (Loc.T("Отменить: ") + label) : "";
            BtnUndo.ToolTip = can ? (Loc.T("Отменить: ") + label) : null;
        }

        void RunUndo()
        {
            if (!UndoStore.CanUndo) return;
            UndoStore.TryUndo(delegate(string msg)
            {
                SetStatus(msg);
                LogUi(msg);
            });
        }

        void BtnUndo_Click(object sender, RoutedEventArgs e)
        {
            RunUndo();
        }

        // Горячая клавиша отмены без подсказки в интерфейсе (не в полях ввода).
        void Undo_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.Z) return;
            if (Keyboard.Modifiers != ModifierKeys.Control) return;
            DependencyObject src = e.OriginalSource as DependencyObject;
            while (src != null)
            {
                if (src is TextBoxBase || src is PasswordBox || src is ComboBox) return;
                src = VisualTreeHelper.GetParent(src);
            }
            if (!UndoStore.CanUndo) return;
            e.Handled = true;
            RunUndo();
        }

        // ======================= window layout library =======================
        class WindowItem : INotifyPropertyChanged
        {
            public string Name { get; set; }
            public string Saved { get; set; }
            // В списке имя показывается с меткой, в файлах хранится без неё.
            public MarkedName DisplayName { get { return NameMarks.WindowName(Name); } }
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



        void Warn(string msg)
        {
            ThemedMessageBox.Show(this, Loc.Msg(msg), "Desktop Schematics", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        // ======================= вкладка «Настройки» =======================
        // Подставляет выбранные (ещё не применённые) значения в контролы вкладки.
        // Файловые настройки здесь не читаются: источник — поля sel*.


        // Кнопка «Применить» активна только при отличии выбранных значений от базовых.


        // Дата сборки текущей версии. Меняется вместе с атрибутами сборки.
        const string BuildDate = "30.12.2026";

        // Версия для пользователя: строковая из AssemblyInformationalVersion,
        // при её отсутствии — числовая версия сборки.
        public void RefreshWindowTitle()
        {
            Title = "Desktop Schematics v" + AppVersion() + DemoMode.TitleSuffix;
        }

        void AppliedState_Changed()
        {
            if (!Dispatcher.CheckAccess())
            {
                Dispatcher.BeginInvoke(new Action(AppliedState_Changed));
                return;
            }
            RefreshAppliedMarks();
            RefreshStatusInfo();
        }

        // Этап 43: обновляет рантайм-метки «применено сейчас» без пересборки списков.
        void RefreshAppliedMarks()
        {
            if (ProfilesList != null)
            {
                IEnumerable<ProfileItem> pitems = ProfilesList.ItemsSource as IEnumerable<ProfileItem>;
                if (pitems != null)
                {
                    foreach (ProfileItem it in pitems)
                        it.Applied = it.Profile != null && AppliedState.IsApplied("profile", it.Profile.name);
                }
            }
            if (IconList != null)
            {
                IEnumerable<IconItem> iitems = IconList.ItemsSource as IEnumerable<IconItem>;
                if (iitems != null)
                {
                    foreach (IconItem it in iitems)
                        it.Applied = AppliedState.IsApplied("icons", it.Name);
                }
            }
            if (WindowList != null)
            {
                IEnumerable<WindowItem> witems = WindowList.ItemsSource as IEnumerable<WindowItem>;
                if (witems != null)
                {
                    foreach (WindowItem it in witems)
                        it.Applied = AppliedState.IsApplied("windows", it.Name);
                }
            }
            if (SchemePicker != null)
            {
                foreach (object o in SchemePicker.Items)
                {
                    MarkedName m = o as MarkedName;
                    if (m == null) continue;
                    m.Applied = m.Kind == NameKind.Scheme && AppliedState.IsApplied("scheme", m.Name);
                }
            }
        }

        void DemoMode_Changed()
        {
            try
            {
                if (!Dispatcher.CheckAccess())
                {
                    Dispatcher.BeginInvoke(new Action(DemoMode_Changed));
                    return;
                }
                RefreshWindowTitle();
                RefreshDemoUi();
                RefreshPauseUi();
                RefreshReadOnlyUi();
                baseReadOnly = AppUiSettings.ReadOnly;
                selReadOnly = baseReadOnly;
                if (DemoMode.Enabled && DemoTab != null && DemoMode.SelectDemoTabOnChange)
                {
                    MainTabs.SelectedItem = DemoTab;
                }
                RefreshSchemePicker();
                RefreshProfiles();
                RefreshIconLibrary();
                RefreshWindowLibrary();
                RefreshHotkeys();
                RefreshEvents();
                SetStatus(DemoMode.Enabled ? (DemoMode.StatusPrefix + Loc.T("Демо-режим включён")) : Loc.T("Демо-режим выключен"));
                LogUi(DemoMode.Enabled ? (DemoMode.StatusPrefix + Loc.T("Демо-режим включён (данные в памяти).")) : Loc.T("Демо-режим выключен."));
            }
            catch (Exception ex)
            {
                Log.Write("DemoMode_Changed error: " + ex.Message);
            }
        }

        static string AppVersion()
        {
            try
            {
                Assembly assembly = Assembly.GetExecutingAssembly();
                object[] attrs = assembly.GetCustomAttributes(
                    typeof(AssemblyInformationalVersionAttribute), false);
                if (attrs != null && attrs.Length > 0)
                {
                    string info = ((AssemblyInformationalVersionAttribute)attrs[0]).InformationalVersion;
                    if (!string.IsNullOrEmpty(info)) return info;
                }
                Version v = assembly.GetName().Version;
                return v != null ? v.ToString() : "—";
            }
            catch { return "—"; }
        }

        void BtnAbout_Click(object sender, RoutedEventArgs e)
        {
            string logPath = Path.Combine(Path.GetTempPath(), "DesktopSchematics.log");
            new AboutDialog(AppVersion(), BuildDate, Tools.Root, logPath) { Owner = this }.ShowDialog();
        }

        void EmptyViewRoot_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Process.Start("explorer.exe", "\"" + Tools.Root + "\"");
                Log.Write("open app root: " + Tools.Root);
            }
            catch (Exception ex) { Warn(Loc.T("Ошибка открытия папки: ") + ex.Message); }
        }

        void RenderIconPreview()
        {
            if (IconPreviewImage == null) return;
            string name = SelectedIcon;
            string path = string.IsNullOrEmpty(name) ? null : IconLayoutStore.ShotPathOf(name);
            BitmapImage img = PreviewHelper.LoadShot(path, ref currentShotImage);
            currentShotPath = img == null ? null : path;
            IconPreviewImage.Source = img;
            IconPreviewHint.Visibility = img == null ? Visibility.Visible : Visibility.Collapsed;
        }

        void IconPreview_Click(object sender, MouseButtonEventArgs e)
        {
            if (string.IsNullOrEmpty(currentShotPath)) return;
            PreviewHelper.OpenShot(this, currentShotPath, SelectedIcon ?? Loc.T("Снимок"), new List<CfgMonitor>(), shotViewer,
                delegate(ShotViewer v) { shotViewer = v; });
        }

        // ======================= scheme editor =======================
        // Live /stab rows plus disabled monitors that Windows still knows about.

        // Цифры 1-6 (и цифровой блок) переключают вкладки, когда окно активно
        // и фокус не находится в поле ввода. Модификаторы Ctrl/Alt/Win игнорируем,
        // чтобы не перехватывать чужие сочетания.
        void TabSwitch_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (!IsActive) return;
            ModifierKeys mods = Keyboard.Modifiers;
            if ((mods & (ModifierKeys.Control | ModifierKeys.Alt | ModifierKeys.Windows)) != ModifierKeys.None) return;

            int index = -1;
            switch (e.Key)
            {
                case Key.D1:
                case Key.NumPad1: index = 0; break;
                case Key.D2:
                case Key.NumPad2: index = 1; break;
                case Key.D3:
                case Key.NumPad3: index = 2; break;
                case Key.D4:
                case Key.NumPad4: index = 3; break;
                case Key.D5:
                case Key.NumPad5: index = 4; break;
                case Key.D6:
                case Key.NumPad6: index = 5; break;
                default: return;
            }

            // Не переключаем вкладку, пока пользователь печатает: проверяем и сам
            // источник события, и всех его родителей (TextBox внутри шаблона и т.п.).
            DependencyObject src = e.OriginalSource as DependencyObject;
            while (src != null)
            {
                if (src is TextBoxBase || src is PasswordBox || src is ComboBox) return;
                src = VisualTreeHelper.GetParent(src);
            }

            MainTabs.SelectedIndex = index;
            e.Handled = true;
        }

    }
}
