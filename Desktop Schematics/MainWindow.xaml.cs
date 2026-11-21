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
    // Подсказка чекбокса горячей клавиши зависит от состояния привязки.


    public partial class MainWindow : Window
    {
        List<Preset> presets = new List<Preset>();
        List<EditableMonitor> editorMonitors = new List<EditableMonitor>();
        Dictionary<EditableMonitor, Border> editorBoxes = new Dictionary<EditableMonitor, Border>();
        Dictionary<EditableMonitor, TextBlock> editorPrimaryBoxes = new Dictionary<EditableMonitor, TextBlock>();
        Dictionary<EditableMonitor, TextBox[]> editorPosBoxes = new Dictionary<EditableMonitor, TextBox[]>(); // [0]=X, [1]=Y — точечное обновление координат без пересборки списка
        EditableMonitor selectedEm;
        Preset editingPreset;   // preset being re-edited; «Сохранить» writes it back
        BitmapImage currentShotImage;  // decoded once, reused by the preview
        ShotViewer shotViewer;
        bool _suppress;
        bool _applying;
        bool _applyingScheme;
        bool _settingPrimary;
        bool _pickerSync;
        // Отложенное применение: базовые (сохранённые) и выбранные в UI значения.
        string baseTheme;
        string baseLang;
        bool baseAutostart;
        bool baseMarks;
        bool baseShowLog;
        bool baseBackground;
        string selTheme;
        string selLang;
        bool selAutostart;
        bool selMarks;
        bool selShowLog;
        bool selBackground;
        Point _dragStart;
        bool _dragPending;
        bool _suppressSchemeAutoRefresh;
        const string PickerCreate = "Создать";
        string currentShotPath;       // снимок стола в текущем предпросмотре
        Preset currentShotPreset;     // пресет, которому принадлежит снимок
        ContextMenu _itemMenu;        // меню по клику на пресет (переименовать/удалить)
        ContextMenu _hkEmptyMenu;     // меню по пустому месту колонки горячих клавиш
        ContextMenu _hkItemMenu;      // меню по привязке (дублировать/изменить/удалить)
        ContextMenu _evEmptyMenu;     // меню по пустому месту колонки событий
        ContextMenu _evItemMenu;      // меню по правилу события

        class IconItem
        {
            public string Name { get; set; }
            public string Saved { get; set; }
            public string DisplayName
            {
                get { return NameMarks.IconName(Name); }
            }
        }

        public MainWindow()
        {
            InitializeComponent();
            Localizer.Apply(this);
            Title = "Desktop Schematics — " + AppVersion();
            TitleVersionText.Text = AppVersion();
            Loaded += delegate { Localizer.Apply(this); };
            _itemMenu = PresetList.ContextMenu;
            _hkEmptyMenu = FindResource("HotkeyEmptyMenu") as ContextMenu;
            _hkItemMenu = FindResource("HotkeyItemMenu") as ContextMenu;
            _evEmptyMenu = FindResource("EventEmptyMenu") as ContextMenu;
            _evItemMenu = FindResource("EventItemMenu") as ContextMenu;
            TranslateMenu(_hkEmptyMenu);
            TranslateMenu(_hkItemMenu);
            TranslateMenu(_evEmptyMenu);
            TranslateMenu(_evItemMenu);
            PreviewKeyDown += Scheme_PreviewKeyDown;
            PreviewKeyDown += TabSwitch_PreviewKeyDown;
            PreviewCanvas.SizeChanged += delegate { RenderPresetPreview(Selected); };
            PresetList.PreviewMouseLeftButtonUp += delegate { _dragPending = false; };
            // База и выбранные значения совпадают: до «Применить» меняется только UI.
            // Инициализация идёт до RefreshSettingsUi(), который читает sel* для контролов.
            baseTheme = AppSettings.Theme;
            baseLang = AppSettings.Lang;
            baseAutostart = AutoStart.IsEnabled();
            baseMarks = AppUiSettings.Marks;
            baseShowLog = AppUiSettings.ShowLog;
            baseBackground = AppUiSettings.RunInBackground;
            selTheme = baseTheme;
            selLang = baseLang;
            selAutostart = baseAutostart;
            selMarks = baseMarks;
            selShowLog = baseShowLog;
            selBackground = baseBackground;
            RefreshSettingsUi();
            try { RefreshPresets(); }
            catch (Exception ex) { Log.Write("startup refresh error: " + ex); }
            try { RefreshIconLibrary(); }
            catch (Exception ex) { Log.Write("icon library refresh error: " + ex); }
            try { RefreshWindowLibrary(); }
            catch (Exception ex) { Log.Write("window library refresh error: " + ex); }
            try { RefreshHotkeys(); }
            catch (Exception ex) { Log.Write("hotkeys refresh error: " + ex); }
            try { RefreshEvents(); }
            catch (Exception ex) { Log.Write("events refresh error: " + ex); }
            LogUi(Loc.T("Приложение запущено."));
            SetStatus("Готово.");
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
        void SetStatus(string s) { StatusText.Text = Loc.Msg(s); }
        public void SetStatusExternal(string s) { SetStatus(s); }
        public void LogUiExternal(string s) { LogUi(s); }

        // ======================= presets list =======================


        // ======================= hotkeys =======================


        // ======================= события =======================
        // Публичный доступ из App: обновить список после записи истории события.
        // Показывать в колонке «События» правила или историю (переключается кнопкой).






        // ======================= window layout library =======================
        class WindowItem
        {
            public string Name { get; set; }
            public string Saved { get; set; }
            // В списке имя показывается с меткой, в файлах хранится без неё.
            public string DisplayName { get { return NameMarks.WindowName(Name); } }
        }



        void Warn(string msg)
        {
            System.Windows.MessageBox.Show(this, Loc.Msg(msg), "Desktop Schematics", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        // ======================= вкладка «Настройки» =======================
        // Подставляет выбранные (ещё не применённые) значения в контролы вкладки.
        // Файловые настройки здесь не читаются: источник — поля sel*.


        // Перетаскивание окна за собственной заголовок (WindowStyle=None).
        void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2)
            {
                WindowState = WindowState == WindowState.Maximized
                    ? WindowState.Normal : WindowState.Maximized;
                return;
            }
            if (e.ButtonState == MouseButtonState.Pressed) DragMove();
        }

        void TitleMinButton_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        void TitleMaxButton_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState == WindowState.Maximized
                ? WindowState.Normal : WindowState.Maximized;
        }

        void TitleCloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        // Кнопка «Применить» активна только при отличии выбранных значений от базовых.


        // Дата сборки текущей версии. Меняется вместе с атрибутами сборки.
        const string BuildDate = "21.11.2026";

        // Версия для пользователя: строковая из AssemblyInformationalVersion,
        // при её отсутствии — числовая версия сборки.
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
            string text =
                Loc.T("Программа") + ": Desktop Schematics\n" +
                Loc.T("Версия") + ": " + AppVersion() + "\n" +
                Loc.T("Дата сборки") + ": " + BuildDate + "\n" +
                Loc.T("Путь программы") + ": " + Tools.Root + "\n" +
                Loc.T("Путь журнала") + ": " + logPath;
            MessageBox.Show(this, text, Loc.T("О программе"), MessageBoxButton.OK, MessageBoxImage.Information);
        }

        void EmptyViewRoot_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Process.Start("explorer.exe", Tools.Root);
                Log.Write("open app root: " + Tools.Root);
            }
            catch (Exception ex) { Warn("Ошибка открытия папки: " + ex.Message); }
        }

        void IconPresetPicker_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            RenderIconPreview();
        }

        void RenderIconPreview()
        {
            if (IconPreviewImage == null) return;
            string name = SelectedPresetName;
            Preset p = presets.FirstOrDefault(x => x.name == name);
            if (p == null)
            {
                IconPreviewImage.Source = null;
                IconPreviewHint.Visibility = Visibility.Visible;
                return;
            }
            LoadPreviewShot(p);
            if (currentShotImage == null)
            {
                IconPreviewImage.Source = null;
                IconPreviewHint.Visibility = Visibility.Visible;
                return;
            }
            IconPreviewHint.Visibility = Visibility.Collapsed;
            IconPreviewImage.Source = currentShotImage;
        }

        void IconPreview_Click(object sender, MouseButtonEventArgs e)
        {
            if (string.IsNullOrEmpty(currentShotPath)) return;
            try
            {
                string name = SelectedPresetName;
                Preset p = presets.FirstOrDefault(x => x.name == name);
                var bounds = p == null ? new List<CfgMonitor>() : PresetLayout.Load(p);
                if (shotViewer != null && shotViewer.IsLoaded)
                {
                    shotViewer.Close();
                    shotViewer = null;
                }
                shotViewer = new ShotViewer(currentShotPath, name ?? "Снимок", bounds) { Owner = this };
                shotViewer.Show();
            }
            catch (Exception ex) { Warn("Ошибка открытия снимка: " + ex.Message); }
        }

        // ======================= scheme editor =======================
        // Live /stab rows plus disabled monitors that Windows still knows about.

        // Цифры 1/2/3/4 (и цифровой блок) переключают вкладки, когда окно активно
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
