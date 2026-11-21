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
    public class HotkeyTooltipConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            bool enabled = value is bool && (bool)value;
            return Loc.T(enabled ? "Горячая клавиша активна" : "Горячая клавиша неактивна");
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return null;
        }
    }

    // Служебная последняя строка списка горячих клавиш — кнопка «Создать».
    public class HotkeyCreateMarker { }

    // Выбирает шаблон обычной привязки или шаблон кнопки создания.
    public class HotkeyItemTemplateSelector : DataTemplateSelector
    {
        public DataTemplate EntryTemplate { get; set; }
        public DataTemplate CreateTemplate { get; set; }

        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            return item is HotkeyCreateMarker ? CreateTemplate : EntryTemplate;
        }
    }

    // Имя типа события в истории показывается локализованно.
    public class EventTypeNameConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return EventStore.TypeName(value as string);
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return null;
        }
    }

    // Служебная последняя строка списка событий — кнопка «Создать».
    public class EventCreateMarker { }

    // Выбирает карточку правила, строку истории или кнопку создания.
    // Разделитель — обычный Separator, он рисуется своим шаблоном элемента управления.
    public class EventItemTemplateSelector : DataTemplateSelector
    {
        public DataTemplate EntryTemplate { get; set; }
        public DataTemplate HistoryTemplate { get; set; }
        public DataTemplate CreateTemplate { get; set; }

        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            if (item is EventCreateMarker) return CreateTemplate;
            if (item is EventRecord) return HistoryTemplate;
            if (item is EventBinding) return EntryTemplate;
            return null;
        }
    }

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
        void RefreshPresets()
        {
            presets = PresetStore.LoadAll();
            _pickerSync = true;
            PresetList.ItemsSource = presets;
            var names = presets.Select(p => p.name).ToList();
            names.Add(PickerCreate); // «Создать» всегда последним
            PresetPicker.ItemsSource = names;
            if (presets.Count > 0)
            {
                PresetList.SelectedIndex = 0;
                PresetPicker.SelectedIndex = 0;
            }
            else
            {
                PresetPicker.SelectedIndex = 0;
                ShowDetails(null);
            }
            _pickerSync = false;
        }

        Preset Selected
        {
            get { return PresetList.SelectedItem as Preset; }
        }

        void PresetList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Preset sel = Selected;
            if (!_pickerSync && (string)PresetPicker.SelectedItem != (sel == null ? null : sel.name))
            {
                _pickerSync = true;
                PresetPicker.SelectedItem = sel == null ? (object)PickerCreate : sel.name;
                _pickerSync = false;
            }
            if (editingPreset != null && editingPreset != sel)
            {
                // Старая схема больше не соответствует выбранному пресету — сбрасываем её,
                // иначе «Сохранить» запишет мониторы от прежнего пресета в новый.
                editingPreset = null;
                editorMonitors.Clear();
                editorBoxes.Clear();
                editorPrimaryBoxes.Clear();
                editorPosBoxes.Clear();
                selectedEm = null;
                EditorList.Children.Clear();
                SchemeCanvas.Children.Clear();
                SchemeHint.Text = "Схема сброшена при смене пресета — нажмите «Обновить»";
            }
            ApplyWithIconsCheck.IsChecked = sel == null || sel.desktopok;
            ShowDetails(sel);
        }

        // ===== drag & drop reordering of presets =====
        void PresetList_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            _dragStart = e.GetPosition(null);
            _dragPending = true;
        }

        void PresetList_MouseMove(object sender, MouseEventArgs e)
        {
            if (!_dragPending || e.LeftButton != MouseButtonState.Pressed) return;
            Vector v = _dragStart - e.GetPosition(null);
            if (Math.Abs(v.X) < 8 && Math.Abs(v.Y) < 8) return;
            _dragPending = false;
            Preset p = Selected;
            if (p == null) return;
            DragDrop.DoDragDrop(PresetList, p, DragDropEffects.Move);
        }

        void PresetList_DragOver(object sender, DragEventArgs e)
        {
            e.Effects = e.Data.GetDataPresent(typeof(Preset)) ? DragDropEffects.Move : DragDropEffects.None;
            e.Handled = true;
        }

        void PresetList_Drop(object sender, DragEventArgs e)
        {
            e.Handled = true;
            Preset src = e.Data.GetData(typeof(Preset)) as Preset;
            if (src == null) return;
            Point pt = e.GetPosition(PresetList);
            DependencyObject elt = PresetList.InputHitTest(pt) as DependencyObject;
            while (elt != null && !(elt is ListBoxItem)) elt = VisualTreeHelper.GetParent(elt);
            int idx = elt == null ? presets.Count : PresetList.ItemContainerGenerator.IndexFromContainer(elt);
            if (idx < 0) idx = presets.Count;
            int old = presets.IndexOf(src);
            if (old < 0 || old == idx) return;
            presets.RemoveAt(old);
            if (old < idx) idx--;
            if (idx < 0) idx = 0;
            if (idx > presets.Count) idx = presets.Count;
            presets.Insert(idx, src);
            PresetStore.SaveOrder(presets);
            PresetList.Items.Refresh();
            _pickerSync = true;
            var names = presets.Select(p => p.name).ToList();
            names.Add(PickerCreate);
            PresetPicker.ItemsSource = names;
            PresetList.SelectedItem = src;
            PresetPicker.SelectedItem = src.name;
            _pickerSync = false;
            LogUi("Порядок пресетов изменён: " + src.name);
            SetStatus("Порядок пресетов сохранён: " + src.name);
        }

        void PresetPicker_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_pickerSync) return;
            string name = ((ComboBox)sender).SelectedItem as string;
            if (name == null) return;
            if (name == PickerCreate)
            {
                Preset cur = Selected;
                _pickerSync = true;
                PresetPicker.SelectedItem = cur == null ? (object)PickerCreate : cur.name;
                _pickerSync = false;
                CreateFromCurrentState();
                return;
            }
            Preset p = presets.FirstOrDefault(x => x.name == name);
            if (p == null) return;
            if (PresetList.SelectedItem != p) PresetList.SelectedItem = p;
            OpenPresetScheme(p, false);
        }

        void ShowDetails(Preset p)
        {
            DetailsPanel.Children.Clear();
            if (p == null)
            {
                DetailsPanel.Children.Add(new TextBlock
                {
                    Text = "Выберите пресет слева или создайте новый.",
                    Foreground = (Brush)FindResource("FgDim"),
                    TextWrapping = TextWrapping.Wrap
                });
                RenderPresetPreview(null);
                return;
            }
            var title = new TextBlock { Text = NameMarks.PresetName(p.name), FontSize = 17, FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 0, 0, 4) };
            var sub = new TextBlock { Text = Loc.T("создан: ") + (p.created.Length > 0 ? p.created : "—"), Foreground = (Brush)FindResource("FgDim"), FontSize = 11, Margin = new Thickness(0, 0, 0, 10) };
            DetailsPanel.Children.Add(title);
            DetailsPanel.Children.Add(sub);
            DetailsPanel.Children.Add(new TextBlock { Text = Loc.T("Сначала расширенный режим: ") + (p.extendFirst ? Loc.T("да") : Loc.T("нет")), Margin = new Thickness(0, 0, 0, 2) });
            DetailsPanel.Children.Add(new TextBlock { Text = Loc.T("Восстанавливать значки: ") + (p.desktopok ? Loc.T("да") : Loc.T("нет")), Margin = new Thickness(0, 0, 0, 2) });
            string saved = p.iconsSaved;
            if (string.IsNullOrEmpty(saved))
            {
                string dok = Tools.PresetFile(p.name, ".dok");
                saved = System.IO.File.Exists(dok)
                    ? System.IO.File.GetLastWriteTime(dok).ToString("yyyy-MM-dd HH:mm") : "—";
            }
            DetailsPanel.Children.Add(new TextBlock
            {
                Text = Loc.T("Значки сохранены: ") + saved,
                Foreground = (Brush)FindResource("FgDim"),
                FontSize = 11,
                Margin = new Thickness(0, 0, 0, 10)
            });
            RenderPresetPreview(p);
        }

        // ======================= preset scheme preview =======================
        bool PreviewLabels
        {
            get { return ShowLabelsCheck == null || ShowLabelsCheck.IsChecked == true; }
        }

        void PreviewLabels_Changed(object sender, RoutedEventArgs e)
        {
            // IsChecked в XAML срабатывает во время InitializeComponent, когда canvas ещё нет.
            if (PreviewCanvas == null) return;
            RenderPresetPreview(Selected);
        }

        static Brush BuildMonitorBrush(CfgMonitor cm, BitmapImage shot, int sx, int sy, int sw, int sh)
        {
            // Выключенные мониторы заливаются непрозрачным цветом — снимок сквозь них не просвечивает.
            if (shot == null || !cm.Enabled)
                return new SolidColorBrush(cm.Enabled
                    ? Color.FromArgb(0xB3, 0x3E, 0x3E, 0x42)
                    : Color.FromArgb(0xFF, 0x2A, 0x2A, 0x2E));
            double vx = (cm.PosX - sx) / (double)sw;
            double vy = (cm.PosY - sy) / (double)sh;
            double vw = cm.Width / (double)sw;
            double vh = cm.Height / (double)sh;
            vx = Math.Max(0, Math.Min(1, vx)); vy = Math.Max(0, Math.Min(1, vy));
            // Обрезаем область по границам снимка: иначе WPF рисует прозрачную зону,
            // и она выглядит серой полосой (монитор выходит за виртуальный экран).
            vw = Math.Max(0, Math.Min(1 - vx, vw));
            vh = Math.Max(0, Math.Min(1 - vy, vh));
            if (vw <= 0 || vh <= 0)
                return new SolidColorBrush(Color.FromArgb(0xB3, 0x3E, 0x3E, 0x42));
            return new ImageBrush
            {
                ImageSource = shot,
                Stretch = Stretch.Fill,
                ViewboxUnits = BrushMappingMode.RelativeToBoundingBox,
                Viewbox = new Rect(vx, vy, vw, vh)
            };
        }

        void RenderPresetPreview(Preset p)
        {
            PreviewCanvas.Children.Clear();
            LoadPreviewShot(p);
            List<CfgMonitor> items = PresetLayout.Load(p);
            if (items.Count == 0)
            {
                PreviewHint.Text = p == null ? "" : "нет снимка конфигурации (.cfg)";
                PreviewCanvas.Children.Add(new TextBlock
                {
                    Text = p == null ? "" : "Снимок конфигурации пресета отсутствует",
                    Foreground = (Brush)FindResource("FgDim"),
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                });
                return;
            }
            int on = items.Count(i => i.Enabled);
            PreviewHint.Text = items.Count + " " + Loc.T("мониторов, включено:") + " " + on;

            double cw = PreviewCanvas.ActualWidth > 10 ? PreviewCanvas.ActualWidth : 520;
            double ch = PreviewCanvas.ActualHeight > 10 ? PreviewCanvas.ActualHeight : 180;
            double minX = items.Min(i => i.PosX), minY = items.Min(i => i.PosY);
            double maxX = items.Max(i => i.PosX + i.Width), maxY = items.Max(i => i.PosY + i.Height);
            double scale = Math.Min((cw - 30) / Math.Max(1, maxX - minX), (ch - 30) / Math.Max(1, maxY - minY));

            // Load the saved desktop screenshot once and crop a region per monitor.
            BitmapImage shotImg = null;
            int sx = (int)minX, sy = (int)minY, sw = (int)Math.Max(1, maxX - minX), sh = (int)Math.Max(1, maxY - minY);
            if (p != null && !string.IsNullOrEmpty(currentShotPath) && File.Exists(currentShotPath))
            {
                int mx, my, mw, mh;
                if (DesktopCapture.LoadMeta(p.name, out mx, out my, out mw, out mh) && mw > 0 && mh > 0)
                {
                    sx = mx; sy = my; sw = mw; sh = mh;
                }
                // Уже загружен и заморожен в LoadPreviewShot — не декодируем второй раз.
                shotImg = currentShotImage;
            }

            foreach (CfgMonitor cm in items)
            {
                double bw = Math.Max(24, cm.Width * scale), bh = Math.Max(20, cm.Height * scale);
                var box = new Border
                {
                    Width = bw,
                    Height = bh,
                    CornerRadius = new CornerRadius(4),
                    Background = BuildMonitorBrush(cm, shotImg, sx, sy, sw, sh),
                    BorderBrush = (Brush)FindResource(!cm.Enabled ? "FgDim"
                        : cm.Primary ? "PrimaryCol" : "BorderCol"),
                    BorderThickness = new Thickness(cm.Enabled && cm.Primary ? 2 : 1)
                };
                var sp = new StackPanel { VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Center };
                sp.Children.Add(new TextBlock
                {
                    Text = cm.Label + (cm.Primary ? "  ★" : ""),
                    FontWeight = FontWeights.SemiBold,
                    TextAlignment = TextAlignment.Center,
                    TextWrapping = TextWrapping.Wrap,
                    MaxWidth = Math.Max(24, bw - 6)
                });
                sp.Children.Add(new TextBlock
                {
                    Text = cm.Width + "×" + cm.Height,
                    Foreground = (Brush)FindResource("FgDim"),
                    FontSize = 10,
                    HorizontalAlignment = HorizontalAlignment.Center
                });
                sp.Children.Add(new TextBlock
                {
                    Text = cm.PosX + ", " + cm.PosY,
                    Foreground = (Brush)FindResource("Accent"),
                    FontSize = 10,
                    HorizontalAlignment = HorizontalAlignment.Center
                });
                if (!cm.Enabled) sp.Children.Add(new TextBlock
                {
                    Text = "ВЫКЛЮЧЕН",
                    Foreground = (Brush)FindResource("FgDim"),
                    FontSize = 10,
                    HorizontalAlignment = HorizontalAlignment.Center
                });
                // Подписи можно отключить — тогда снимок виден целиком, без затемнения.
                // В обычном режиме подложка легкая, а текст читается за счёт тени.
                if (shotImg == null || PreviewLabels)
                {
                    byte scrimAlpha = shotImg == null ? (byte)0xB3
                                    : (cm.Enabled ? (byte)0x2E : (byte)0x00);
                    if (shotImg != null)
                    {
                        foreach (UIElement el in sp.Children)
                        {
                            TextBlock tb = el as TextBlock;
                            if (tb != null)
                                tb.Effect = new DropShadowEffect
                                {
                                    Color = Colors.Black,
                                    ShadowDepth = 1,
                                    BlurRadius = 2,
                                    Opacity = 0.95,
                                    Direction = 90
                                };
                        }
                    }
                    box.Child = new Border
                    {
                        Background = new SolidColorBrush(Color.FromArgb(scrimAlpha, 0x00, 0x00, 0x00)),
                        CornerRadius = new CornerRadius(2),
                        Padding = new Thickness(3, 2, 3, 2),
                        Child = sp
                    };
                }
                Canvas.SetLeft(box, (cm.PosX - minX) * scale + 15);
                Canvas.SetTop(box, (cm.PosY - minY) * scale + 15);
                PreviewCanvas.Children.Add(box);
            }
        }

        void LoadPreviewShot(Preset p)
        {
            if (p == null)
            {
                currentShotPath = null;
                currentShotPreset = null;
                currentShotImage = null;
                return;
            }
            string path = DesktopCapture.PathOf(p.name);
            if (!File.Exists(path))
            {
                currentShotPath = null;
                currentShotPreset = null;
                currentShotImage = null;
                return;
            }
            // Превью перерисовывается на каждом SizeChanged — не открываем и не
            // декодируем один и тот же файл заново. Инвалидация — в BtnIconsSave_Click
            // после перезаписи снимка.
            if (currentShotImage != null &&
                string.Equals(currentShotPath, path, StringComparison.OrdinalIgnoreCase) &&
                currentShotPreset != null &&
                string.Equals(currentShotPreset.name, p.name, StringComparison.OrdinalIgnoreCase))
            {
                currentShotPreset = p;
                return;
            }
            try
            {
                BitmapImage img;
                using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    img = new BitmapImage();
                    img.BeginInit();
                    img.CacheOption = BitmapCacheOption.OnLoad;
                    img.StreamSource = fs;
                    img.EndInit();
                }
                img.Freeze();
                currentShotImage = img;
                currentShotPath = path;
                currentShotPreset = p;
            }
            catch (Exception ex) { LogUi("Не удалось загрузить снимок стола: " + ex.ToString()); }
        }

        void PreviewShot_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(currentShotPath) || !File.Exists(currentShotPath)) return;
            if (shotViewer != null && shotViewer.IsLoaded)
            {
                shotViewer.Activate();
                return;
            }
            string name = currentShotPreset != null ? currentShotPreset.name : "Пресет";
            try
            {
                List<CfgMonitor> bounds = currentShotPreset == null
                    ? new List<CfgMonitor>() : PresetLayout.Load(currentShotPreset);
                shotViewer = new ShotViewer(currentShotPath, name, bounds) { Owner = this };
                shotViewer.Closed += delegate { shotViewer = null; };
                shotViewer.Show();
            }
            catch (Exception ex) { LogUi("Не удалось открыть снимок стола: " + ex.Message); }
        }

        void BtnViewScheme_Click(object sender, RoutedEventArgs e)
        {
            Preset p = Selected;
            if (p == null) { Warn("Выберите пресет."); return; }
            OpenPresetScheme(p, false);
        }

        void OpenPresetScheme(Preset p, bool edit)
        {
            List<CfgMonitor> items = PresetLayout.Load(p);
            if (items.Count == 0) { Warn("У пресета нет снимка конфигурации (.cfg)."); return; }

            var names = Tools.LoadNames();
            editorMonitors.Clear();
            editorBoxes.Clear();
            editorPrimaryBoxes.Clear();
            editorPosBoxes.Clear();
            foreach (CfgMonitor cm in items)
            {
                var mi = new MonitorInfo
                {
                    Name = cm.Name,
                    MonitorId = cm.MonitorId,
                    ShortId = cm.ShortId,
                    MonitorName = cm.Label,
                    Width = cm.Width,
                    Height = cm.Height,
                    Freq = cm.Freq,
                    PosX = cm.PosX,
                    PosY = cm.PosY,
                    Active = cm.Enabled,
                    Disconnected = false,
                    Primary = cm.Primary,
                    ResolutionText = cm.Width + " X " + cm.Height,
                    PositionText = cm.PosX + ", " + cm.PosY,
                    FrequencyText = cm.Freq + " Hz",
                    OrientationText = cm.OrientIndex == 1 ? "90 Degrees"
                        : cm.OrientIndex == 2 ? "180 Degrees"
                        : cm.OrientIndex == 3 ? "270 Degrees" : "Default"
                };
                var em = new EditableMonitor
                {
                    Info = mi,
                    X = cm.PosX,
                    Y = cm.PosY,
                    Freq = cm.Freq > 0 ? cm.Freq : 60,
                    OrientIndex = Math.Max(0, Math.Min(3, cm.OrientIndex)),
                    Primary = cm.Primary,
                    Enabled = cm.Enabled
                };
                string key = cm.MonitorId.Length > 0 ? cm.MonitorId : cm.Name;
                em.CustomName = names.ContainsKey(key) ? names[key] : "";
                editorMonitors.Add(em);
            }
            selectedEm = null;
            RenderScheme();
            BuildEditorPanel();
            editingPreset = edit ? p : null;
            SchemeHint.Text = Loc.Msg(edit
                ? "Пресет «" + p.name + "»: «Сохранить» — в файл пресета, «Применить» — на мониторы без сохранения"
                : "Схема пресета «" + p.name + "» (не применена)");
            _suppressSchemeAutoRefresh = true;
            MainTabs.SelectedIndex = 1;
            _suppressSchemeAutoRefresh = false;
            SetStatus(edit
                ? "Редактируется пресет «" + p.name + "». «Сохранить» меняет файл пресета; «Применить» — только мониторы."
                : "Просмотр схемы пресета «" + p.name + "». Текущие мониторы не изменены.");
        }

        // ======================= preset actions =======================
        void BtnNew_Click(object sender, RoutedEventArgs e) { CreateOrEdit(null); }
        void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            Preset p = Selected;
            if (p == null) { Warn("Выберите пресет."); return; }
            // If there is no saved layout yet, fall back to the metadata dialog.
            if (PresetLayout.Load(p).Count == 0) { CreateOrEdit(p); return; }
            OpenPresetScheme(p, true);
        }

        void BtnRename_Click(object sender, RoutedEventArgs e)
        {
            Preset p = Selected;
            if (p == null) { Warn("Выберите пресет."); return; }
            var dlg = new RenameDialog(p.name, presets.Where(x => x != p).Select(x => x.name),
                prefix: NameMarks.Preset) { Owner = this };
            if (dlg.ShowDialog() != true) return;
            try
            {
                string oldName = p.name;
                PresetStore.Rename(p, dlg.Result);
                RefreshPresets();
                _pickerSync = true;
                PresetList.SelectedItem = presets.FirstOrDefault(x => x.name == dlg.Result);
                PresetPicker.SelectedItem = dlg.Result;
                _pickerSync = false;
                LogUi("Пресет «" + oldName + "» переименован в «" + dlg.Result + "».");
                SetStatus("Пресет переименован: " + dlg.Result);
            }
            catch (Exception ex) { Warn("Не удалось переименовать пресет: " + ex.Message); }
        }

        void BtnDuplicate_Click(object sender, RoutedEventArgs e)
        {
            Preset p = Selected;
            if (p == null) { Warn(Loc.T("Выберите пресет.")); return; }
            try
            {
                string oldName = p.name;
                string newName = PresetStore.Duplicate(oldName);
                RefreshPresets();
                _pickerSync = true;
                Preset target = presets.FirstOrDefault(x => x.name == newName);
                PresetList.SelectedItem = target;
                PresetPicker.SelectedItem = newName;
                _pickerSync = false;
                if (target != null) ShowDetails(target);
                LogUi(Loc.T("Пресет скопирован: ") + oldName + " → " + newName);
                SetStatus(Loc.T("Пресет скопирован: ") + newName);
            }
            catch (Exception ex) { Warn("Не удалось скопировать пресет: " + ex.Message); }
        }

        void CreateOrEdit(Preset editing)
        {
            editingPreset = null;
            var mons = MonitorService.GetMonitors().Where(m => m.Active && !m.Disconnected).ToList();
            if (mons.Count == 0) { Warn("Не удалось получить список мониторов (MultiMonitorTool не найден?)."); return; }

            var dlg = new PresetDialog(mons, editing) { Owner = this };
            if (dlg.ShowDialog() != true) return;
            Preset pr = dlg.Result;

            string oldName = editing != null ? editing.name : null;
            bool renamed = oldName != null && !string.Equals(oldName, pr.name, StringComparison.OrdinalIgnoreCase);
            try
            {
                // При переименовании переносим только те сайдкары, которые НЕ перезаписываются
                // свежим снимком конфигурации (.cfg создаётся заново ниже).
                if (renamed)
                {
                    foreach (string ext in new[] { ".dok", ".png", ".shot.txt" })
                    {
                        string dir = Tools.DirForExt(ext);
                        if (!System.IO.Directory.Exists(dir)) System.IO.Directory.CreateDirectory(dir);
                        string a = System.IO.Path.Combine(dir, Tools.SafeName(oldName) + ext);
                        string b = System.IO.Path.Combine(dir, Tools.SafeName(pr.name) + ext);
                        try
                        {
                            if (System.IO.File.Exists(a))
                            {
                                if (System.IO.File.Exists(b)) System.IO.File.Delete(b);
                                System.IO.File.Move(a, b);
                            }
                        }
                        catch (Exception ex) { LogUi("Не удалось перенести " + ext + ": " + ex.Message); }
                    }
                }
                PresetStore.Save(pr);
                MonitorService.SaveConfig(Tools.PresetFile(pr.name, ".cfg"));
                if (renamed) PresetStore.Delete(oldName);

                RefreshPresets();
                PresetList.SelectedItem = presets.FirstOrDefault(x => x.name == pr.name);
                LogUi(editing == null ? "Создан пресет: " + pr.name : "Изменён пресет: " + pr.name);
                SetStatus("Пресет сохранён: " + pr.name);
            }
            catch (Exception ex) { Warn("Не удалось сохранить пресет: " + ex.Message); }
        }

        // «Создать» in the preset picker: one-click preset from the current monitor state.
        void CreateFromCurrentState()
        {
            var mons = CaptureAllMonitors();
            if (mons.Count == 0) { Warn("Не удалось получить текущее состояние мониторов."); return; }

            string name;
            int n = 1;
            do { name = "Новый " + n++; } while (presets.Any(p => p.name == name));

            var pr = new Preset
            {
                name = name,
                created = DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
                extendFirst = true,
                desktopok = true
            };
            foreach (MonitorInfo mi in mons)
            {
                pr.monitors.Add(new MonitorRef
                {
                    name = mi.Name,
                    shortId = DisplayId(mi),
                    monitorId = mi.MonitorId,
                    enabled = mi.Active,
                    primary = mi.Primary,
                    summary = string.Format("{0}  {1}×{2} @{3} Hz  {4}, {5}{6}",
                        DisplayId(mi), mi.Width, mi.Height, mi.Freq > 0 ? mi.Freq : 60, mi.PosX, mi.PosY,
                        mi.Primary ? "  [основной]" : "")
                });
            }
            if (!pr.monitors.Any(m => m.primary))
            {
                var first = pr.monitors.FirstOrDefault(m => m.enabled);
                if (first != null) first.primary = true;
            }

            try
            {
                PresetStore.Save(pr);
                MonitorService.SaveConfig(Tools.PresetFile(pr.name, ".cfg"));

                RefreshPresets();
                Preset target = presets.FirstOrDefault(p => p.name == pr.name);
                _pickerSync = true;
                PresetList.SelectedItem = target;
                PresetPicker.SelectedItem = pr.name;
                _pickerSync = false;
                editingPreset = null;
                if (target != null) OpenPresetScheme(target, true);
                LogUi("Создан пресет «" + pr.name + "» из текущего состояния мониторов.");
                SetStatus("Создан пресет «" + pr.name + "» из текущего состояния мониторов.");
            }
            catch (Exception ex) { Warn("Не удалось создать пресет: " + ex.Message); }
        }

        void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            Preset p = Selected;
            if (p == null) { Warn("Выберите пресет."); return; }
            var r = System.Windows.MessageBox.Show(this, "Удалить пресет «" + p.name + "» (вместе с .cfg и .dok)?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (r != MessageBoxResult.Yes) return;
            try
            {
                PresetStore.Delete(p.name);
                RefreshPresets();
                LogUi("Удалён пресет: " + p.name);
            }
            catch (Exception ex) { Warn("Не удалось удалить пресет: " + ex.Message); }
        }

        // ======================= hotkeys =======================
        void RefreshHotkeys()
        {
            var items = new List<object>();
            foreach (HotkeyBinding h in HotkeyStore.Load()) items.Add(h);
            items.Add(new HotkeyCreateMarker());
            HotkeyList.ItemsSource = items;
        }

        HotkeyBinding SelectedHotkey
        {
            get { return HotkeyList.SelectedItem as HotkeyBinding; }
        }

        void HotkeyList_PreviewMouseRightButtonUp(object sender, MouseButtonEventArgs e)
        {
            // По строке — меню строки; по пустому месту — меню колонки.
            DependencyObject hit = HotkeyList.InputHitTest(e.GetPosition(HotkeyList)) as DependencyObject;
            while (hit != null && !(hit is ListBoxItem))
                hit = VisualTreeHelper.GetParent(hit);
            ListBoxItem row = hit as ListBoxItem;
            object item = row == null ? null : HotkeyList.ItemContainerGenerator.ItemFromContainer(row);
            // Строка «Создать» тоже является ListBoxItem, растянутым на всю ширину списка.
            // По ней должно открываться меню колонки, а не меню карточки.
            if (item is HotkeyBinding)
            {
                HotkeyList.SelectedItem = item;
                HotkeyList.ContextMenu = _hkItemMenu;
                return;
            }

            e.Handled = true;
            HotkeyList.SelectedItem = null;
            HotkeyList.ContextMenu = _hkEmptyMenu;
            if (_hkEmptyMenu != null)
            {
                _hkEmptyMenu.PlacementTarget = HotkeyList;
                _hkEmptyMenu.IsOpen = true;
            }
        }

        // Подсказка открывается правым краем у курсора — сдвигаем на свою ширину,
        // чтобы левый верхний угол совпадал с курсором.
        void ToolTip_Opened(object sender, RoutedEventArgs e)
        {
            ToolTip tip = sender as ToolTip;
            if (tip == null) return;
            double w = tip.ActualWidth;
            if (w <= 0)
            {
                tip.Measure(new Size(2000, 2000));
                w = tip.DesiredSize.Width;
            }
            if (w > 0) tip.HorizontalOffset = w;
        }

        // Контекстное меню открывается по умолчанию правым краем у курсора.
        // Сдвигаем его на собственную ширину: левый верхний угол совпадает с курсором.
        void ContextMenu_Opened(object sender, RoutedEventArgs e)
        {
            ContextMenu menu = sender as ContextMenu;
            if (menu == null) return;
            double w = menu.ActualWidth;
            if (w <= 0)
            {
                menu.Measure(new Size(2000, 2000));
                w = menu.DesiredSize.Width;
            }
            if (w > 0)
            {
                menu.HorizontalOffset = w;
                Log.Write("menu width=" + w.ToString("F0") + " offset=" + menu.HorizontalOffset.ToString("F0"));
            }
        }

        void HotkeyMenuCreate_Click(object sender, RoutedEventArgs e)
        {
            EditHotkey(null, false);
        }

        void HotkeyItemDuplicate_Click(object sender, RoutedEventArgs e)
        {
            EditHotkey(SelectedHotkey, true);
        }

        void HotkeyItemEdit_Click(object sender, RoutedEventArgs e)
        {
            EditHotkey(SelectedHotkey, false);
        }

        void EditHotkey(HotkeyBinding existing, bool duplicate)
        {
            if (existing == null && duplicate) return;
            var names = new List<string>();
            foreach (Preset p in PresetStore.LoadAll()) names.Add(p.name);
            var iconNames = IconLayoutStore.List();
            if (names.Count == 0 && iconNames.Count == 0)
            {
                Warn(Loc.T("Пресет не найден"));
                return;
            }

            var dlg = new HotkeyDialog(existing, names, iconNames, duplicate);
            dlg.Owner = this;
            if (dlg.ShowDialog() != true || dlg.Result == null) return;

            var items = HotkeyStore.Load();
            if (existing == null || duplicate)
            {
                items.Add(dlg.Result);
            }
            else
            {
                for (int i = 0; i < items.Count; i++)
                {
                    if (string.Equals(items[i].combo, existing.combo, StringComparison.OrdinalIgnoreCase))
                    {
                        // Редактирование не должно включать отключённую ранее привязку.
                        dlg.Result.enabled = existing.enabled;
                        items[i] = dlg.Result;
                        break;
                    }
                }
            }
            CommitHotkeys(items);
        }

        void HotkeyItemDelete_Click(object sender, RoutedEventArgs e)
        {
            HotkeyBinding b = SelectedHotkey;
            if (b == null) { Warn(Loc.T("Выберите горячую клавишу.")); return; }
            var r = System.Windows.MessageBox.Show(this,
                Loc.T("Удалить привязку «") + b.combo + "»?",
                Loc.T("Подтверждение"), MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (r != MessageBoxResult.Yes) return;

            var items = HotkeyStore.Load();
            for (int i = 0; i < items.Count; i++)
            {
                if (string.Equals(items[i].combo, b.combo, StringComparison.OrdinalIgnoreCase))
                {
                    items.RemoveAt(i);
                    break;
                }
            }
            CommitHotkeys(items);
            LogUi(Loc.T("Удалена привязка: ") + b.combo);
        }

        void HotkeyMenuImport_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog();
            dlg.Title = Loc.T("Импорт привязок");
            dlg.Filter = "Hotkeys (*.hotkeys.json)|*.hotkeys.json|JSON (*.json)|*.json";
            dlg.InitialDirectory = Tools.Root;
            if (dlg.ShowDialog(this) != true) return;

            List<HotkeyBinding> incoming;
            try { incoming = HotkeyStore.ReadFile(dlg.FileName); }
            catch (Exception ex) { Warn(ex.Message); return; }

            var items = HotkeyStore.Load();
            var used = new List<string>();
            foreach (HotkeyBinding h in items) used.Add(h.combo);
            var names = new List<string>();
            foreach (Preset p in PresetStore.LoadAll()) names.Add(p.name);
            var iconNames = IconLayoutStore.List();

            int added = 0, skipped = 0;
            foreach (HotkeyBinding b in incoming)
            {
                if (b == null) { skipped++; continue; }
                if (HotkeyStore.Validate(b, used, names, iconNames) != null) { skipped++; continue; }
                items.Add(b);
                used.Add(b.combo);
                added++;
            }

            CommitHotkeys(items);
            LogUi(Loc.T("Импортировано: ") + added + " / " + skipped);
        }

        void CommitHotkeys(List<HotkeyBinding> items)
        {
            HotkeyStore.Save(items);
            RefreshHotkeys();
            List<string> failed = HotkeyManager.Reload();
            if (failed.Count > 0)
            {
                string msg = Loc.T("Не удалось зарегистрировать: ") + string.Join(", ", failed.ToArray());
                LogUi(msg);
                SetStatus(msg);
            }
            else
            {
                SetStatus(Loc.T("Горячие клавиши сохранены") + ": " + items.Count);
            }
        }

        // Чекбокс в карточке: сохраняем флаг и сразу перерегистрируем горячие клавиши.
        void HotkeyEnabled_Click(object sender, RoutedEventArgs e)
        {
            var cb = sender as CheckBox;
            var b = cb == null ? null : cb.DataContext as HotkeyBinding;
            if (b == null) return;

            b.enabled = cb.IsChecked == true;
            var items = new List<HotkeyBinding>();
            foreach (object o in HotkeyList.ItemsSource)
            {
                var h = o as HotkeyBinding;
                if (h != null) items.Add(h);
            }
            HotkeyStore.Save(items);
            List<string> failed = HotkeyManager.Reload();
            if (failed.Count > 0)
                SetStatus(Loc.T("Не удалось зарегистрировать: ") + string.Join(", ", failed.ToArray()));
            else
                SetStatus(b.enabled
                    ? Loc.T("Горячая клавиша включена")
                    : Loc.T("Горячая клавиша отключена"));
        }

        // ======================= события =======================
        // Публичный доступ из App: обновить список после записи истории события.
        // Показывать в колонке «События» правила или историю (переключается кнопкой).
        bool _eventHistoryVisible;

        public void RefreshEventsPublic() { RefreshEvents(); }

        void BtnEventHistory_Click(object sender, RoutedEventArgs e)
        {
            _eventHistoryVisible = !_eventHistoryVisible;
            BtnEventHistory.Content = Loc.T(_eventHistoryVisible ? "Правила" : "История");
            BtnEventHistory.ToolTip = Loc.T(_eventHistoryVisible ? "Показать правила событий" : "Показать историю событий");
            BtnEventClearHistory.Visibility = _eventHistoryVisible ? Visibility.Visible : Visibility.Collapsed;
            RefreshEvents();
        }

        void RefreshEvents()
        {
            var data = EventStore.Load();
            var items = new List<object>();
            if (_eventHistoryVisible)
            {
                // История показывается отдельно, по кнопке, без дублей в списке правил.
                int start = Math.Max(0, data.history.Count - 20);
                for (int i = start; i < data.history.Count; i++) items.Add(data.history[i]);
            }
            else
            {
                foreach (EventBinding b in data.rules) items.Add(b);
                items.Add(new EventCreateMarker());
            }
            EventList.ItemsSource = items;
        }

        // Правила берём из списка: чекбокс меняет объект на месте, перечитывать файл не нужно.
        List<EventBinding> CurrentEventRules()
        {
            var rules = new List<EventBinding>();
            if (EventList.ItemsSource == null) return rules;
            foreach (object o in EventList.ItemsSource)
            {
                var b = o as EventBinding;
                if (b != null) rules.Add(b);
            }
            return rules;
        }

        // Сохраняем правила вместе с историей, иначе правка правил вытерла бы журнал.
        void CommitEvents(List<EventBinding> rules)
        {
            EventStore.Save(rules, EventStore.Load().history);
            EventManager.Reload();
            RefreshEvents();
        }

        EventBinding SelectedEvent
        {
            get { return EventList.SelectedItem as EventBinding; }
        }

        void EventList_PreviewMouseRightButtonUp(object sender, MouseButtonEventArgs e)
        {
            // По строке правила — меню правила; по истории, разделителю и пустому
            // месту — меню колонки.
            DependencyObject hit = EventList.InputHitTest(e.GetPosition(EventList)) as DependencyObject;
            while (hit != null && !(hit is ListBoxItem))
                hit = VisualTreeHelper.GetParent(hit);
            ListBoxItem row = hit as ListBoxItem;
            object item = row == null ? null : EventList.ItemContainerGenerator.ItemFromContainer(row);
            if (item is EventBinding)
            {
                EventList.SelectedItem = item;
                EventList.ContextMenu = _evItemMenu;
                return;
            }

            e.Handled = true;
            EventList.SelectedItem = null;
            EventList.ContextMenu = _evEmptyMenu;
            if (_evEmptyMenu != null)
            {
                _evEmptyMenu.PlacementTarget = EventList;
                _evEmptyMenu.IsOpen = true;
            }
        }

        void EventMenuCreate_Click(object sender, RoutedEventArgs e) { EditEvent(null, false); }
        void EventMenuEdit_Click(object sender, RoutedEventArgs e) { EditEvent(SelectedEvent, false); }
        void EventMenuDuplicate_Click(object sender, RoutedEventArgs e) { EditEvent(SelectedEvent, true); }

        void EditEvent(EventBinding existing, bool duplicate)
        {
            // Правило с неизвестным типом открывать нельзя: правка испортила бы его.
            // Оно остаётся в списке и удаляется через контекстное меню.
            if (existing != null && Array.IndexOf(EventStore.Types, existing.type) < 0)
            {
                Warn(Loc.T("Неизвестное событие")); return;
            }

            // Дублирование заполняет форму из исходного правила, но отдельным объектом:
            // правка дубля не должна менять оригинал.
            EventBinding seed = existing;
            if (existing != null && duplicate)
                seed = new EventBinding
                {
                    type = existing.type,
                    preset = existing.preset,
                    icons = existing.icons,
                    enabled = existing.enabled,
                    param = existing.param,
                    delay = existing.delay
                };
            var dlg = new EventDialog(seed) { Owner = this };
            if (dlg.ShowDialog() != true || dlg.Binding == null) return;

            List<EventBinding> rules = CurrentEventRules();
            if (existing != null && !duplicate)
            {
                int idx = rules.IndexOf(existing);
                if (idx >= 0) rules[idx] = dlg.Binding;
                else rules.Add(dlg.Binding);
            }
            else rules.Add(dlg.Binding);

            CommitEvents(rules);
            LogUi(existing == null || duplicate
                ? Loc.T("Правило события создано")
                : Loc.T("Правило события изменено"));
            SetStatus(Loc.T("Правила событий сохранены"));
        }

        void EventMenuDelete_Click(object sender, RoutedEventArgs e)
        {
            EventBinding b = SelectedEvent;
            if (b == null) { Warn(Loc.T("Выберите правило события.")); return; }
            var r = System.Windows.MessageBox.Show(this,
                Loc.T("Удалить правило «") + b.Description + "»?",
                Loc.T("Подтверждение"), MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (r != MessageBoxResult.Yes) return;

            List<EventBinding> rules = CurrentEventRules();
            rules.Remove(b);
            CommitEvents(rules);
            LogUi(Loc.T("Удалено правило события: ") + b.Description);
        }

        void EventClearHistory_Click(object sender, RoutedEventArgs e)
        {
            var r = System.Windows.MessageBox.Show(this,
                Loc.T("Очистить историю событий?"),
                Loc.T("Подтверждение"), MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (r != MessageBoxResult.Yes) return;
            EventStore.Save(EventStore.Load().rules, new List<EventRecord>());
            RefreshEvents();
            SetStatus(Loc.T("История событий очищена"));
        }

        // Чекбокс в карточке и пункт меню «Включить-Выключить» меняют один и тот же флаг.
        void EventEnabled_Click(object sender, RoutedEventArgs e)
        {
            EventBinding b = null;
            CheckBox cb = sender as CheckBox;
            bool fromCheck = cb != null;
            if (fromCheck) b = cb.DataContext as EventBinding;
            else
            {
                MenuItem item = sender as MenuItem;
                if (item != null) b = EventList.SelectedItem as EventBinding;
            }
            if (b == null) return;

            b.enabled = fromCheck ? cb.IsChecked == true : !b.enabled;
            CommitEvents(CurrentEventRules());
            SetStatus(b.enabled
                ? Loc.T("Правило события включено")
                : Loc.T("Правило события отключено"));
        }

        void BtnApply_Click(object sender, RoutedEventArgs e)
        {
            Preset p = Selected;
            if (p == null) { Warn("Выберите пресет."); return; }
            if (_applying) { Warn("Применение уже выполняется, подождите."); return; }
            var r = System.Windows.MessageBox.Show(this,
                "Применить пресет «" + p.name + "»?\nМониторы временно переключатся (обычно 5–15 секунд).",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (r != MessageBoxResult.Yes) return;

            _applying = true;
            BtnApply.IsEnabled = false;
            SetStatus("Применяю пресет: " + p.name + " ...");
            LogUi("Применяю пресет: " + p.name);
            bool withIcons = ApplyWithIconsCheck.IsChecked == true;
            string presetName = p.name;

            // Снимок списка: фоновый поток не должен зависеть от изменений UI.
            var ap = new Preset { name = p.name, created = p.created, extendFirst = p.extendFirst,
                desktopok = withIcons,
                monitors = p.monitors.Select(m => new MonitorRef
                {
                    name = m.name, shortId = m.shortId, monitorId = m.monitorId,
                    summary = m.summary, enabled = m.enabled, primary = m.primary
                }).ToList() };

            if (!App.ApplyPresetInBackground(ap, "button", withIcons, delegate(string result)
            {
                _applying = false;
                BtnApply.IsEnabled = true;
                LogUi("Готово: " + result);
                SetStatus("Пресет применён: " + presetName + " — " + result);
            }))
            {
                _applying = false;
                BtnApply.IsEnabled = true;
                Warn("Применение уже выполняется, подождите.");
            }
        }

        void PresetList_PreviewMouseRightButtonUp(object sender, MouseButtonEventArgs e)
        {
            DependencyObject hit = PresetList.InputHitTest(e.GetPosition(PresetList)) as DependencyObject;
            bool onItem = false;
            while (hit != null)
            {
                if (hit is ListBoxItem) { onItem = true; break; }
                hit = VisualTreeHelper.GetParent(hit);
            }
            if (onItem)
            {
                PresetList.ContextMenu = _itemMenu;
                return;
            }
            e.Handled = true;
            ContextMenu menu = FindResource("PresetListEmptyMenu") as ContextMenu;
            if (menu == null) return;
            PresetList.ContextMenu = menu;
            menu.PlacementTarget = PresetList;
            menu.IsOpen = true;
        }

        void EmptyExport_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new SaveFileDialog();
            dlg.FileName = "presets.mppack";
            dlg.InitialDirectory = Tools.Root;
            dlg.Filter = "Пакет пресетов (*.mppack)|*.mppack";
            if (dlg.ShowDialog(this) != true) return;
            try
            {
                PresetStore.ExportAll(dlg.FileName);
                LogUi("Экспортированы пресеты: " + dlg.FileName);
                SetStatus("Экспортировано: " + dlg.FileName);
            }
            catch (Exception ex) { Warn("Ошибка экспорта: " + ex.Message); }
        }

        void EmptyImport_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog();
            dlg.InitialDirectory = Tools.Root;
            dlg.Filter = "Пакет (*.mppack)|*.mppack|Файл пресета (*.preset.json)|*.preset.json";
            if (dlg.ShowDialog(this) != true) return;
            try
            {
                List<string> names;
                if (dlg.FileName.EndsWith(".mppack", StringComparison.OrdinalIgnoreCase))
                {
                    var groups = PresetStore.ReadPackage(dlg.FileName);
                    var preview = new ImportDialog(groups, dlg.FileName) { Owner = this };
                    if (preview.ShowDialog() != true) return;
                    PresetStore.BackupPresets();
                    names = PresetStore.ImportGroups(groups, preview.Selected);
                }
                else names = PresetStore.ImportSingleJson(dlg.FileName);
                RefreshPresets();
                if (names.Count > 0)
                {
                    Preset target = presets.FirstOrDefault(x => x.name == names[0]);
                    if (target != null)
                    {
                        _pickerSync = true;
                        PresetList.SelectedItem = target;
                        PresetPicker.SelectedItem = target.name;
                        _pickerSync = false;
                        ShowDetails(target);
                    }
                }
                LogUi("Импортировано пресетов: " + names.Count);
                SetStatus("Импортировано: " + string.Join(", ", names.ToArray()));
            }
            catch (Exception ex) { Warn("Ошибка импорта: " + ex.Message); }
        }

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
                string error = "";
                try { MonitorService.DesktopOkSave(dok); iconsOk = true; }
                catch (Exception ex) { error = "Ошибка DesktopOK: " + ex.Message; Log.Write("DesktopOK save: " + ex); }
                // Снимок всегда охватывает все мониторы (виртуальный экран).
                try { shotOk = DesktopCapture.Save(png, hwnd); }
                catch (Exception ex)
                {
                    error += (error.Length > 0 ? " " : "") + "Ошибка снимка: " + ex.Message;
                    Log.Write("desktop capture: " + ex);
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
                    if (shotOk)
                    {
                        LogUi("Снимок рабочего стола (все мониторы) сохранён: " + png);
                        // Файл перезаписан — сбрасываем кэш декодирования, иначе превью
                        // покажет старый снимок.
                        currentShotPath = null;
                        currentShotImage = null;
                        currentShotPreset = null;
                        RenderPresetPreview(Selected != null && Selected.name == presetName ? Selected : null);
                    }
                    if (shotOk) SetStatus("Значки и снимок рабочего стола сохранены: " + presetName);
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
                    if (shotOk)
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

        // ======================= window layout library =======================
        class WindowItem
        {
            public string Name { get; set; }
            public string Saved { get; set; }
            // В списке имя показывается с меткой, в файлах хранится без неё.
            public string DisplayName { get { return NameMarks.WindowName(Name); } }
        }

        string currentWindowShotPath;
        string currentWindowShotName;
        BitmapImage currentWindowShotImage;

        string SelectedWindow
        {
            get
            {
                var it = WindowList.SelectedItem as WindowItem;
                return it == null ? null : it.Name;
            }
        }

        void RefreshWindowLibrary()
        {
            var items = new List<WindowItem>();
            foreach (string name in WindowLayoutStore.List())
            {
                WindowLayout layout = WindowLayoutStore.Load(name);
                items.Add(new WindowItem { Name = name, Saved = layout == null ? "" : layout.SavedAt });
            }
            WindowList.ItemsSource = items;
            if (items.Count > 0) WindowList.SelectedIndex = 0;
            else ShowWindowDetails(null);
        }

        void WindowList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ShowWindowDetails(SelectedWindow);
            RenderWindowPreview();
        }

        void ShowWindowDetails(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                WindowDetails.Text = Loc.T("Выберите раскладку слева.");
                return;
            }
            WindowLayout layout = WindowLayoutStore.Load(name);
            int count = layout == null || layout.Windows == null ? 0 : layout.Windows.Count;
            WindowDetails.Text = Loc.T("Окон в раскладке: ") + count + "\n" +
                Loc.T("Снимок: ") + (WindowLayoutStore.HasShot(name) ? Loc.T("есть") : Loc.T("нет"));
        }

        string AskWindowName(string initial, bool allowExisting)
        {
            var dlg = new RenameDialog(initial ?? "", WindowLayoutStore.List(),
                Loc.T("Имя раскладки окон"),
                Loc.T("Новое имя раскладки окон:"),
                Loc.T("Введите имя раскладки окон."),
                Loc.T("Раскладка с таким именем уже существует."),
                Loc.T("Раскладка окон"),
                allowExisting,
                prefix: NameMarks.Window) { Owner = this };
            if (dlg.ShowDialog() != true) return null;
            return dlg.Result;
        }

        void BtnWindowSaveCurrent_Click(object sender, RoutedEventArgs e)
        {
            List<WindowInfo> infos = WindowLayoutStore.Enumerate();
            if (infos.Count == 0) { Warn(Loc.T("Открытых окон не найдено.")); return; }

            var picker = new WindowPickerDialog(infos, null) { Owner = this };
            if (picker.ShowDialog() != true) return;

            List<WindowEntry> chosen = picker.Result;
            if (picker.Result == null || picker.Result.Count == 0)
            {
                Warn(Loc.T("Не выбрано ни одного окна. Снимок не создан."));
                return;
            }

            string name = AskWindowName(SelectedWindow, true);
            if (name == null) return;

            // Descriptor of selected windows for the capture: SaveSelectedWindows
            // minimizes every other window, so we must know which ones to keep.
            var keep = new List<IntPtr>();
            foreach (WindowInfo info in infos)
            {
                foreach (WindowEntry entry in chosen)
                {
                    if (string.Equals(info.Proc, entry.Proc, StringComparison.OrdinalIgnoreCase) &&
                        string.Equals(info.Title, entry.Title, StringComparison.OrdinalIgnoreCase))
                    {
                        keep.Add(info.Hwnd);
                        break;
                    }
                }
            }

            var layout = new WindowLayout
            {
                Name = name,
                Mode = picker.Mode,
                Windows = chosen
            };
            IntPtr hwnd = new System.Windows.Interop.WindowInteropHelper(this).Handle;
            BtnWindowSaveCurrent.IsEnabled = false;
            SetStatus(Loc.T("Сохраняю раскладку окон и снимок..."));
            Task.Run(delegate
            {
                bool saved = false, shotOk = false;
                string error = "";
                try
                {
                    shotOk = DesktopCapture.SaveSelectedWindows(
                        WindowLayoutStore.ShotPathOf(name), keep, hwnd,
                        WindowLayoutStore.MetaPathOf(name));
                    WindowLayoutStore.Save(layout);
                    saved = true;
                }
                catch (Exception ex)
                {
                    error = Loc.T("Ошибка сохранения раскладки окон: ") + ex.Message;
                    Log.Write("window layout save: " + ex);
                }
                Dispatcher.Invoke(delegate
                {
                    BtnWindowSaveCurrent.IsEnabled = true;
                    if (error.Length > 0) Warn(error);
                    if (saved)
                    {
                        RefreshWindowLibrary();
                        var items = WindowList.ItemsSource as IEnumerable<WindowItem>;
                        WindowItem savedItem = items == null ? null
                            : items.FirstOrDefault(x => string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase));
                        if (savedItem != null) WindowList.SelectedItem = savedItem;
                        LogUi(Loc.T("Раскладка окон сохранена: ") + name);
                        SetStatus(shotOk
                            ? Loc.T("Раскладка окон и снимок сохранены: ") + name
                            : Loc.T("Раскладка сохранена, снимок не удался: ") + name);
                    }
                    else SetStatus(Loc.T("Не удалось сохранить раскладку окон: ") + name);
                });
            });
        }

        void BtnWindowLoad_Click(object sender, RoutedEventArgs e)
        {
            string name = SelectedWindow;
            if (string.IsNullOrEmpty(name)) { Warn(Loc.T("Выберите раскладку окон.")); return; }
            try
            {
                WindowLayout layout = WindowLayoutStore.Load(name);
                if (layout == null) { Warn(Loc.T("Раскладка окон не найдена.")); return; }
                int moved = WindowLayoutStore.Restore(layout);
                int total = layout.Windows == null ? 0 : layout.Windows.Count;
                string msg = Loc.T("Перемещено") + " " + moved + " " + Loc.T("из") + " " + total;
                LogUi(Loc.T("Раскладка окон загружена: ") + name + " — " + msg);
                SetStatus(msg);
            }
            catch (Exception ex) { Warn(Loc.T("Ошибка загрузки окон: ") + ex.Message); }
        }

        void BtnWindowRename_Click(object sender, RoutedEventArgs e)
        {
            string old = SelectedWindow;
            if (string.IsNullOrEmpty(old)) { Warn(Loc.T("Выберите раскладку окон.")); return; }
            var dlg = new RenameDialog(old, WindowLayoutStore.List().Where(x => x != old),
                Loc.T("Переименовать раскладку окон"),
                Loc.T("Новое имя раскладки окон:"),
                Loc.T("Введите имя раскладки окон."),
                Loc.T("Раскладка с таким именем уже существует."),
                Loc.T("Раскладка окон"),
                prefix: NameMarks.Window) { Owner = this };
            if (dlg.ShowDialog() != true) return;
            try
            {
                WindowLayoutStore.Rename(old, dlg.Result);
                RefreshWindowLibrary();
                LogUi(Loc.T("Раскладка окон переименована: ") + old + " → " + dlg.Result);
            }
            catch (Exception ex) { Warn(Loc.T("Ошибка переименования: ") + ex.Message); }
        }

        void BtnWindowDelete_Click(object sender, RoutedEventArgs e)
        {
            string name = SelectedWindow;
            if (string.IsNullOrEmpty(name)) { Warn(Loc.T("Выберите раскладку окон.")); return; }
            var r = System.Windows.MessageBox.Show(this,
                Loc.T("Удалить раскладку окон «") + name + "»?",
                Loc.T("Подтверждение"), MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (r != MessageBoxResult.Yes) return;
            try
            {
                WindowLayoutStore.Delete(name);
                RefreshWindowLibrary();
                LogUi(Loc.T("Раскладка окон удалена: ") + name);
            }
            catch (Exception ex) { Warn(Loc.T("Ошибка удаления: ") + ex.Message); }
        }

        void RenderWindowPreview()
        {
            if (WindowPreviewImage == null) return;
            string name = SelectedWindow;
            string path = string.IsNullOrEmpty(name) ? null : WindowLayoutStore.ShotPathOf(name);
            if (string.IsNullOrEmpty(path) || !File.Exists(path))
            {
                WindowPreviewImage.Source = null;
                WindowPreviewHint.Text = Loc.T("Снимок раскладки не найден");
                WindowPreviewHint.Visibility = Visibility.Visible;
                currentWindowShotPath = null;
                currentWindowShotImage = null;
                return;
            }
            if (currentWindowShotImage != null &&
                string.Equals(currentWindowShotPath, path, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(currentWindowShotName, name, StringComparison.OrdinalIgnoreCase))
            {
                WindowPreviewImage.Source = currentWindowShotImage;
                WindowPreviewHint.Visibility = Visibility.Collapsed;
                return;
            }
            try
            {
                BitmapImage img;
                using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    img = new BitmapImage();
                    img.BeginInit();
                    img.CacheOption = BitmapCacheOption.OnLoad;
                    img.StreamSource = fs;
                    img.EndInit();
                }
                img.Freeze();
                currentWindowShotImage = img;
                currentWindowShotPath = path;
                currentWindowShotName = name;
                WindowPreviewImage.Source = img;
                WindowPreviewHint.Visibility = Visibility.Collapsed;
            }
            catch (Exception ex) { Log.Write("window layout preview: " + ex.Message); }
        }

        void WindowPreview_Click(object sender, MouseButtonEventArgs e)
        {
            if (string.IsNullOrEmpty(currentWindowShotPath) || !File.Exists(currentWindowShotPath)) return;
            if (shotViewer != null && shotViewer.IsLoaded) shotViewer.Close();
            try
            {
                shotViewer = new ShotViewer(currentWindowShotPath, currentWindowShotName ?? Loc.T("Окна"),
                    new List<CfgMonitor>()) { Owner = this };
                shotViewer.Show();
            }
            catch (Exception ex) { Warn(Loc.T("Ошибка открытия снимка: ") + ex.Message); }
        }

        void Warn(string msg)
        {
            System.Windows.MessageBox.Show(this, Loc.Msg(msg), "Desktop Schematics", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        // ======================= вкладка «Настройки» =======================
        // Подставляет выбранные (ещё не применённые) значения в контролы вкладки.
        // Файловые настройки здесь не читаются: источник — поля sel*.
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

        // Прежние обработчики кнопок оставлены тонкими обёртками: XAML больше их не вызывает,
        // но старые вызовы теперь тоже только меняют выбранное значение, не записывая файлы.
        void SettingsTheme_Click(object sender, RoutedEventArgs e)
        {
            SettingsThemeCombo_SelectionChanged(sender, null);
        }

        void SettingsLang_Click(object sender, RoutedEventArgs e)
        {
            SettingsLangCombo_SelectionChanged(sender, null);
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
        bool HasPendingChanges()
        {
            return selTheme != baseTheme
                || selLang != baseLang
                || selAutostart != baseAutostart
                || selMarks != baseMarks
                || selShowLog != baseShowLog
                || selBackground != baseBackground;
        }

        // Пять точек и кнопка применения синхронизированы с состоянием изменений.
        void UpdatePendingMarkers()
        {
            ThemeDirty.Visibility = selTheme != baseTheme ? Visibility.Visible : Visibility.Collapsed;
            LangDirty.Visibility = selLang != baseLang ? Visibility.Visible : Visibility.Collapsed;
            AutostartDirty.Visibility = selAutostart != baseAutostart ? Visibility.Visible : Visibility.Collapsed;
            MarksDirty.Visibility = selMarks != baseMarks ? Visibility.Visible : Visibility.Collapsed;
            ShowLogDirty.Visibility = selShowLog != baseShowLog ? Visibility.Visible : Visibility.Collapsed;
            BackgroundDirty.Visibility = selBackground != baseBackground ? Visibility.Visible : Visibility.Collapsed;
            BtnSettingsApply.IsEnabled = HasPendingChanges();
            UpdateAppliedMarkers();
        }

        // Зелёные точки показывают пункты, применённые последним нажатием «Применить».
        // Синяя точка (pending) имеет приоритет, пока изменение не применено.
        void UpdateAppliedMarkers()
        {
            ThemeApplied.Visibility = App.AppliedSettings.Contains("theme") ? Visibility.Visible : Visibility.Collapsed;
            LangApplied.Visibility = App.AppliedSettings.Contains("lang") ? Visibility.Visible : Visibility.Collapsed;
            AutostartApplied.Visibility = App.AppliedSettings.Contains("autostart") ? Visibility.Visible : Visibility.Collapsed;
            MarksApplied.Visibility = App.AppliedSettings.Contains("marks") ? Visibility.Visible : Visibility.Collapsed;
            ShowLogApplied.Visibility = App.AppliedSettings.Contains("showlog") ? Visibility.Visible : Visibility.Collapsed;
            BackgroundApplied.Visibility = App.AppliedSettings.Contains("background") ? Visibility.Visible : Visibility.Collapsed;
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
            App.SetRunInBackground(selBackground);

            // Напротив применённых пунктов загорается зелёная точка вместо синей.
            App.AppliedSettings.Clear();
            if (themeChanged) App.AppliedSettings.Add("theme");
            if (langChanged) App.AppliedSettings.Add("lang");
            if (selAutostart != baseAutostart) App.AppliedSettings.Add("autostart");
            if (selMarks != baseMarks) App.AppliedSettings.Add("marks");
            if (selShowLog != baseShowLog) App.AppliedSettings.Add("showlog");
            if (selBackground != baseBackground) App.AppliedSettings.Add("background");
            UpdateAppliedMarkers();

            SetStatus(Loc.T("Настройки применены."));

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
        List<MonitorInfo> CaptureAllMonitors()
        {
            var mons = MonitorService.GetMonitors()
                .Where(m => (m.Active || !m.Disconnected) && m.Name.Length > 0).ToList();

            // /stab omits some disabled monitors completely. Add them back from the
            // saved configs, but only if Windows still knows that display name.
            var sel = PresetList.SelectedItem as Preset;
            var physical = DisplayDevices.AllNames();
            foreach (CfgMonitor cm in PresetLayout.KnownMonitors(sel == null ? null : sel.name))
            {
                if (!physical.Contains(cm.Name)) continue;
                if (mons.Any(m => string.Equals(m.Name, cm.Name, StringComparison.OrdinalIgnoreCase) ||
                    (cm.MonitorId.Length > 0 && string.Equals(m.MonitorId, cm.MonitorId, StringComparison.OrdinalIgnoreCase))))
                    continue;
                mons.Add(new MonitorInfo
                {
                    Name = cm.Name,
                    MonitorId = cm.MonitorId,
                    ShortId = cm.ShortId,
                    ResolutionText = cm.Width + " X " + cm.Height,
                    PositionText = cm.PosX + ", " + cm.PosY,
                    FrequencyText = cm.Freq > 0 ? cm.Freq.ToString() : "0",
                    OrientationText = cm.OrientIndex == 1 ? "90 Degrees" :
                                      cm.OrientIndex == 2 ? "180 Degrees" :
                                      cm.OrientIndex == 3 ? "270 Degrees" : "Default",
                    Active = false,
                    Disconnected = false,
                    Primary = false,
                    PosX = cm.PosX, PosY = cm.PosY,
                    Width = cm.Width, Height = cm.Height, Freq = cm.Freq
                });
            }
            return mons;
        }

        // При переключении на вкладку «Схема» обновляем список мониторов,
        // как по кнопке «Обновить» (только при реальной смене вкладки).
        void MainTabs_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (MainTabs == null || MainTabs.SelectedIndex != 1) return;
            if (_suppressSchemeAutoRefresh) return;
            BtnRefreshScheme_Click(this, null);
        }

        void BtnRefreshScheme_Click(object sender, RoutedEventArgs e)
        {
            editingPreset = null;   // ручной захват — это уже не редактирование пресета
            var mons = CaptureAllMonitors();
            if (mons.Count == 0) { Warn("Не удалось получить список мониторов."); return; }
            editorMonitors.Clear();
            editorBoxes.Clear();
            editorPrimaryBoxes.Clear();
            editorPosBoxes.Clear();
            var names = Tools.LoadNames();
            var scales = Tools.LoadScales();
            foreach (MonitorInfo mi in mons)
            {
                int oi;
                int.TryParse(mi.OrientIndex, out oi);
                oi = Math.Max(0, Math.Min(3, oi));
                var em = new EditableMonitor();
                em.Info = mi;
                string key = NameKey(mi);
                em.CustomName = names.ContainsKey(key) ? names[key] : "";
                em.DpiScale = scales.ContainsKey(key) ? scales[key] : 100;
                em.X = mi.PosX;
                em.Y = mi.PosY;
                em.Freq = mi.Freq > 0 ? mi.Freq : 60;
                em.OrientIndex = oi;
                em.Primary = mi.Primary;
                em.Enabled = mi.Active;
                editorMonitors.Add(em);
            }
            if (editorMonitors.All(m => !m.Primary))
            {
                var first = editorMonitors.FirstOrDefault(m => m.Enabled);
                if (first != null) first.Primary = true;
            }
            RenderScheme();
            BuildEditorPanel();
            UpdateZoomLabel();
            int offCount = editorMonitors.Count(m => !m.Enabled);
            SchemeHint.Text = "Захвачено мониторов: " + editorMonitors.Count +
                (offCount > 0 ? "  (выключено: " + offCount + ")" : "");
            SetStatus("Схема обновлена (" + editorMonitors.Count + " мониторов" +
                (offCount > 0 ? ", выключено: " + offCount : "") + ").");
        }

        void BuildEditorPanel()
        {
            EditorList.Children.Clear();
            editorBoxes.Clear();
            editorPosBoxes.Clear();
            // Текущий основной монитор — всегда первым в списке.
            foreach (EditableMonitor em in editorMonitors.OrderByDescending(m => m.Primary))
            {
                var emLocal = em;
                var box = new Border
                {
                    Background = (Brush)FindResource("PanelBg"),
                    BorderBrush = (Brush)FindResource(em == selectedEm ? "Accent" : "BorderCol"),
                    BorderThickness = new Thickness(em == selectedEm ? 2 : 1),
                    CornerRadius = new CornerRadius(3),
                    Padding = new Thickness(10),
                    Margin = new Thickness(0, 0, 0, 8),
                    Tag = em
                };
                box.MouseLeftButtonDown += delegate { SelectFromEditor(emLocal); };
                string dispId = DisplayId(em.Info);
                var head = new TextBlock
                {
                    Text = em.CustomName.Length > 0
                        ? em.CustomName + "  (" + dispId + ")"
                        : dispId + (em.Info.MonitorName.Length > 0 ? "  —  " + em.Info.MonitorName : ""),
                    FontWeight = FontWeights.SemiBold,
                    Margin = new Thickness(0, 0, 0, 8)
                };

                // Звездочка «Основной» слева от названия: серая — не выбрана, жёлтая — выбрана.
                var headRow = new Grid { Margin = new Thickness(0, 0, 0, 8) };
                headRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                headRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                head.Margin = new Thickness(0, 0, 0, 0);
                head.TextTrimming = TextTrimming.CharacterEllipsis;
                Grid.SetColumn(head, 1);
                headRow.Children.Add(head);
                var star = new TextBlock
                {
                    Text = "★",
                    FontSize = 12,
                    Foreground = em.Primary ? (Brush)new SolidColorBrush(Colors.Gold) : (Brush)FindResource("FgDim"),
                    Margin = new Thickness(0, 0, 6, 0),
                    VerticalAlignment = VerticalAlignment.Center,
                    HorizontalAlignment = HorizontalAlignment.Left,
                    Cursor = Cursors.Hand,
                    ToolTip = "Основной монитор",
                    // Увеличиваем визуально, не меняя высоту строки; сдвиг вверх выравнивает
                    // центр звезды с центром строки названия (у глифа «★» низкий визуальный центр).
                    RenderTransform = new TransformGroup
                    {
                        Children = new TransformCollection
                        {
                            new ScaleTransform(1.6, 1.6),
                            new TranslateTransform(0, -2)
                        }
                    },
                    RenderTransformOrigin = new Point(0.5, 0.5)
                };
                star.MouseLeftButtonDown += delegate(object s2, MouseButtonEventArgs e2)
                {
                    SetPrimary(emLocal);
                    e2.Handled = true;
                };
                Grid.SetColumn(star, 0);
                headRow.Children.Add(star);
                editorPrimaryBoxes[emLocal] = star;

                // user-defined name
                var nameRow = new StackPanel { Margin = new Thickness(0, 0, 0, 8) };
                nameRow.Children.Add(new TextBlock { Text = "Своё имя монитора (пусто = " + dispId + "):", Foreground = (Brush)FindResource("FgDim"), FontSize = 11, Margin = new Thickness(0, 0, 0, 2) });
                var nameBox = new TextBox { Text = em.CustomName };
                nameBox.LostFocus += delegate
                {
                    string v = nameBox.Text.Trim();
                    if (v == emLocal.CustomName) return;
                    emLocal.CustomName = v;
                    Tools.SaveName(NameKey(emLocal.Info), v);
                    head.Text = v.Length > 0 ? v + "  (" + DisplayId(emLocal.Info) + ")" : DisplayId(emLocal.Info) + (emLocal.Info.MonitorName.Length > 0 ? "  —  " + emLocal.Info.MonitorName : "");
                    RenderScheme();
                    SetStatus("Имя монитора " + DisplayId(emLocal.Info) + ": " + (v.Length > 0 ? "«" + v + "»" : "сброшено"));
                };
                nameRow.Children.Add(nameBox);

                var grid = new Grid();
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

                // left column: orientation + frequency
                var left = new StackPanel { Margin = new Thickness(0, 0, 12, 0) };
                left.Children.Add(new TextBlock { Text = "Ориентация:", Foreground = (Brush)FindResource("FgDim"), FontSize = 11, Margin = new Thickness(0, 0, 0, 2) });
                var cbo = new ComboBox { Margin = new Thickness(0, 0, 0, 8) };
                cbo.Items.Add("0° (по умолчанию)");
                cbo.Items.Add("90°");
                cbo.Items.Add("180°");
                cbo.Items.Add("270°");
                cbo.SelectedIndex = Math.Max(0, Math.Min(3, em.OrientIndex));
                cbo.SelectionChanged += delegate { emLocal.OrientIndex = cbo.SelectedIndex; };
                left.Children.Add(cbo);

                left.Children.Add(new TextBlock { Text = "Частота (Гц):", Foreground = (Brush)FindResource("FgDim"), FontSize = 11, Margin = new Thickness(0, 0, 0, 2) });
                var freqBox = new TextBox { Text = em.Freq.ToString(), Margin = new Thickness(0, 0, 0, 8) };
                freqBox.LostFocus += delegate
                {
                    int f;
                    if (int.TryParse(freqBox.Text, out f) && f > 0) emLocal.Freq = f;
                    else freqBox.Text = emLocal.Freq.ToString();
                };
                left.Children.Add(freqBox);

                // right column: positions + checkboxes
                var right = new StackPanel();
                right.Children.Add(new TextBlock { Text = "Позиция X:", Foreground = (Brush)FindResource("FgDim"), FontSize = 11, Margin = new Thickness(0, 0, 0, 2) });
                var xBox = new TextBox { Text = em.X.ToString(), Margin = new Thickness(0, 0, 0, 8) };
                xBox.LostFocus += delegate
                {
                    int v;
                    if (int.TryParse(xBox.Text, out v)) { emLocal.X = v; RenderScheme(); }
                    else xBox.Text = emLocal.X.ToString();
                };
                right.Children.Add(xBox);
                right.Children.Add(new TextBlock { Text = "Позиция Y:", Foreground = (Brush)FindResource("FgDim"), FontSize = 11, Margin = new Thickness(0, 0, 0, 2) });
                var yBox = new TextBox { Text = em.Y.ToString(), Margin = new Thickness(0, 0, 0, 8) };
                yBox.LostFocus += delegate
                {
                    int v;
                    if (int.TryParse(yBox.Text, out v)) { emLocal.Y = v; RenderScheme(); }
                    else yBox.Text = emLocal.Y.ToString();
                };
                right.Children.Add(yBox);

                // Нижний ряд: Разрешение, Масштаб, Состояние — в одну линию, одинаковая ширина списков и отступы.
                var controlsRow = new StackPanel { Orientation = Orientation.Horizontal };

                // Разрешение
                var resCol = new StackPanel { Margin = new Thickness(0, 0, 8, 0) };
                resCol.Children.Add(new TextBlock { Text = "Разрешение:", Foreground = (Brush)FindResource("FgDim"), FontSize = 11, Margin = new Thickness(0, 0, 0, 2) });
                var resBox = new ComboBox { IsEditable = true, Width = 100, Margin = new Thickness(0, 0, 0, 2) };
                foreach (string r in DisplayModes.GetResolutions(em.Info.Name)) resBox.Items.Add(r);
                string curRes = em.Info.Width + "×" + em.Info.Height;
                if (!resBox.Items.Contains(curRes)) resBox.Items.Insert(0, curRes);
                resBox.Text = curRes;
                Action<string> applyRes = delegate(string text)
                {
                    string[] parts = text.Split(new[] { '×', 'x', 'X' }, StringSplitOptions.RemoveEmptyEntries);
                    int w2, h2;
                    if (parts.Length >= 2 && int.TryParse(parts[0].Trim(), out w2) && int.TryParse(parts[1].Trim(), out h2) && w2 > 0 && h2 > 0)
                    {
                        emLocal.Info.Width = w2; emLocal.Info.Height = h2;
                        RenderScheme();
                        SetStatus("Разрешение " + emLocal.Info.ShortId + ": " + w2 + "×" + h2);
                    }
                    else resBox.Text = emLocal.Info.Width + "×" + emLocal.Info.Height;
                };
                resBox.LostFocus += delegate { applyRes(resBox.Text); };
                resBox.SelectionChanged += delegate
                {
                    if (resBox.SelectedItem != null) applyRes((string)resBox.SelectedItem);
                };
                resBox.KeyDown += delegate(object s2, KeyEventArgs ke)
                {
                    if (ke.Key == Key.Enter) applyRes(resBox.Text);
                };
                resCol.Children.Add(resBox);
                controlsRow.Children.Add(resCol);

                // Масштаб отображения Windows для этого монитора (только запись в настройки).
                var dpiCol = new StackPanel { Margin = new Thickness(0, 0, 8, 0) };
                dpiCol.Children.Add(new TextBlock { Text = "Масштаб:", Foreground = (Brush)FindResource("FgDim"), FontSize = 11, Margin = new Thickness(0, 0, 0, 2), HorizontalAlignment = HorizontalAlignment.Left });
                var dpiBox = new ComboBox { Margin = new Thickness(0, 0, 0, 2), Width = 100 };
                int[] dpiValues = { 100, 125, 150, 175, 200 };
                foreach (int dv in dpiValues) dpiBox.Items.Add(dv + "%");
                int sel = 0;
                for (int i = 0; i < dpiValues.Length; i++) if (dpiValues[i] == emLocal.DpiScale) sel = i;
                dpiBox.SelectedIndex = sel;
                dpiBox.SelectionChanged += delegate
                {
                    if (dpiBox.SelectedIndex < 0) return;
                    emLocal.DpiScale = dpiValues[dpiBox.SelectedIndex];
                    Tools.SaveScale(NameKey(emLocal.Info), emLocal.DpiScale);
                    RenderScheme();
                    SetStatus("Масштаб " + NameOf(emLocal) + ": " + emLocal.DpiScale + "% (записано в настройки)");
                };
                dpiCol.Children.Add(dpiBox);
                controlsRow.Children.Add(dpiCol);

                // Состояние
                var stateCol = new StackPanel { Margin = new Thickness(0, 0, 8, 0) };
                stateCol.Children.Add(new TextBlock { Text = "Состояние:", Foreground = (Brush)FindResource("FgDim"), FontSize = 11, Margin = new Thickness(0, 0, 0, 2) });
                var enBox = new ComboBox { Width = 100, Margin = new Thickness(0, 0, 0, 2) };
                enBox.Items.Add("Вкл");
                enBox.Items.Add("Выкл");
                enBox.SelectedIndex = em.Enabled ? 0 : 1;
                enBox.SelectionChanged += delegate
                {
                    emLocal.Enabled = enBox.SelectedIndex == 0;
                    RenderScheme();
                };
                stateCol.Children.Add(enBox);
                controlsRow.Children.Add(stateCol);

                Grid.SetColumn(left, 0);
                Grid.SetColumn(right, 1);
                grid.Children.Add(left);
                grid.Children.Add(right);

                var sp = new StackPanel();
                sp.Children.Add(headRow);
                sp.Children.Add(nameRow);
                sp.Children.Add(grid);
                sp.Children.Add(controlsRow);
                box.Child = sp;
                editorBoxes[em] = box;
                editorPosBoxes[em] = new TextBox[] { xBox, yBox };
                EditorList.Children.Add(box);
            }
        }

        // Highlight the same monitor in both the settings list and the scheme.
        void HighlightEditorBoxes()
        {
            foreach (var kv in editorBoxes)
            {
                bool sel = kv.Key == selectedEm;
                kv.Value.BorderBrush = (Brush)FindResource(sel ? "Accent" : "BorderCol");
                kv.Value.BorderThickness = new Thickness(sel ? 2 : 1);
            }
        }

        void SelectFromEditor(EditableMonitor em)
        {
            if (selectedEm == em) return;
            selectedEm = em;
            HighlightEditorBoxes();
            RenderScheme();
        }

        void SetPrimary(EditableMonitor who)
        {
            if (_settingPrimary) return;
            _settingPrimary = true;
            try
            {
                foreach (EditableMonitor em in editorMonitors) em.Primary = (em == who);
                foreach (var kv in editorPrimaryBoxes)
                    kv.Value.Foreground = kv.Key == who
                        ? (Brush)new SolidColorBrush(Colors.Gold)
                        : (Brush)FindResource("FgDim");
                BuildEditorPanel();   // основной монитор поднимается наверх списка
                RenderScheme();
            }
            finally { _settingPrimary = false; }
        }

        // Пользовательский масштаб схемы колесом мыши: 1.0 = автоматическое вписывание.
        double schemeZoomFactor = 1.0;

        // Сдвиг просмотра: прибавляется к экранным координатам мониторов и не меняет
        // их реальные X/Y. Позволяет «двигаться» по схеме перетаскиванием пустого поля.
        double schemePanX = 0, schemePanY = 0;
        bool panning;
        Point panStart;
        double panStartX, panStartY;

        double CurrentScale()
        {
            double cw = SchemeCanvas.ActualWidth > 10 ? SchemeCanvas.ActualWidth : 600;
            double ch = SchemeCanvas.ActualHeight > 10 ? SchemeCanvas.ActualHeight : 320;
            double minX = editorMonitors.Min(m => m.X);
            double minY = editorMonitors.Min(m => m.Y);
            double maxX = editorMonitors.Max(m => m.X + m.Info.Width);
            double maxY = editorMonitors.Max(m => m.Y + m.Info.Height);
            double w = Math.Max(1, maxX - minX), h = Math.Max(1, maxY - minY);
            double fit = Math.Max(0.0001, Math.Min((cw - 40) / w, (ch - 40) / h));
            return Math.Max(0.00001, fit * schemeZoomFactor);
        }

        void UpdateZoomLabel()
        {
            SchemeZoomLabel.Text = "Масштаб: " + Math.Round(schemeZoomFactor * 100) + "%";
        }

        void SchemeCanvas_MouseWheel(object sender, MouseWheelEventArgs e)
        {
            if (editorMonitors.Count == 0) return;
            double k = e.Delta > 0 ? 1.12 : 1.0 / 1.12;
            schemeZoomFactor = Math.Max(0.15, Math.Min(8.0, schemeZoomFactor * k));
            UpdateZoomLabel();
            RenderScheme();
            e.Handled = true;
        }

        void BtnZoomReset_Click(object sender, RoutedEventArgs e)
        {
            schemeZoomFactor = 1.0;
            schemePanX = 0;
            schemePanY = 0;
            UpdateZoomLabel();
            RenderScheme();
        }

        // --- панорамирование схемы перетаскиванием по пустому полю ---
        void SchemeCanvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            // По монитору событие гасится его собственным обработчиком (e.Handled = true),
            // поэтому сюда попадает только клик по пустому полю Canvas.
            if (e.OriginalSource != sender) return;
            panning = true;
            panStart = e.GetPosition(SchemeCanvas);
            panStartX = schemePanX;
            panStartY = schemePanY;
            SchemeCanvas.CaptureMouse();
            SchemeCanvas.Cursor = Cursors.ScrollAll;
            e.Handled = true;
        }

        void SchemeCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (!panning) return;
            Point p = e.GetPosition(SchemeCanvas);
            schemePanX = panStartX + (p.X - panStart.X);
            schemePanY = panStartY + (p.Y - panStart.Y);
            RenderScheme();
            e.Handled = true;
        }

        void EndSchemePan()
        {
            if (!panning) return;
            panning = false;
            SchemeCanvas.Cursor = Cursors.Hand;
            SchemeCanvas.ReleaseMouseCapture();
            RenderScheme(); // вернуть курсоры мониторов с ScrollAll на SizeAll
        }

        void SchemeCanvas_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            EndSchemePan();
            e.Handled = true;
        }

        void SchemeCanvas_LostMouseCapture(object sender, MouseEventArgs e)
        {
            EndSchemePan();
        }

        // у выключенных мониторов Short ID и Monitor ID пустые — используем имя DISPLAYx
        static string DisplayId(MonitorInfo mi)
        {
            return mi.ShortId.Length > 0 ? mi.ShortId : mi.Name;
        }
        static string NameKey(MonitorInfo mi)
        {
            return mi.MonitorId.Length > 0 ? mi.MonitorId : DisplayId(mi);
        }
        string NameOf(EditableMonitor em)
        {
            return em.CustomName.Length > 0 ? em.CustomName : DisplayId(em.Info);
        }

        void RenderScheme()
        {
            SchemeCanvas.Children.Clear();
            if (editorMonitors.Count == 0) return;
            double scale = CurrentScale();
            double minX = editorMonitors.Min(m => m.X);
            double minY = editorMonitors.Min(m => m.Y);
            foreach (EditableMonitor em in editorMonitors)
            {
                bool on = em.Enabled;
                var border = new Border
                {
                    Width = Math.Max(30, em.Info.Width * scale),
                    Height = Math.Max(24, em.Info.Height * scale),
                    CornerRadius = new CornerRadius(4),
                    Background = on
                        ? (Brush)new SolidColorBrush(Color.FromArgb(0xB3, 0x3E, 0x3E, 0x42))
                        : (Brush)FindResource("PanelBg"),
                    // Blue = currently selected monitor (same as in settings).
                    // Green = primary monitor, so it no longer conflicts with selection.
                    BorderBrush = (Brush)FindResource(!on ? "FgDim"
                        : em == selectedEm ? "Accent" : em.Primary ? "PrimaryCol" : "BorderCol"),
                    BorderThickness = new Thickness(em == selectedEm || (on && em.Primary) ? 2 : 1),
                    Opacity = on ? 1 : 0.8,
                    Cursor = panning ? Cursors.ScrollAll : Cursors.SizeAll,
                    Tag = em
                };
                Canvas.SetZIndex(border, on ? 1 : 0);
                var sp = new StackPanel { VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Center };
                // Название центрируется само по себе; звезда висит слева и не влияет на центр.
                var nameWrap = new Grid { HorizontalAlignment = HorizontalAlignment.Center };
                var nameLine = new TextBlock
                {
                    Text = NameOf(em),
                    FontWeight = FontWeights.SemiBold,
                    TextAlignment = TextAlignment.Center,
                    TextWrapping = TextWrapping.Wrap,
                    MaxWidth = Math.Max(30, em.Info.Width * scale) - 8
                };
                nameWrap.Children.Add(nameLine);
                if (em.Primary)
                    nameWrap.Children.Add(new TextBlock
                    {
                        Text = "★",
                        Foreground = (Brush)new SolidColorBrush(Colors.Gold),
                        FontWeight = FontWeights.SemiBold,
                        HorizontalAlignment = HorizontalAlignment.Left,
                        VerticalAlignment = VerticalAlignment.Center,
                        Margin = new Thickness(-18, 0, 0, 0)
                    });
                sp.Children.Add(nameWrap);
                sp.Children.Add(new TextBlock
                {
                    Text = em.Info.Width + "x" + em.Info.Height + ", " + em.DpiScale + "%",
                    Foreground = (Brush)FindResource("FgDim"),
                    FontSize = 10,
                    HorizontalAlignment = HorizontalAlignment.Center
                });
                sp.Children.Add(new TextBlock
                {
                    Text = em.X + ", " + em.Y,
                    Foreground = (Brush)FindResource("Accent"),
                    FontSize = 10,
                    HorizontalAlignment = HorizontalAlignment.Center
                });
                if (!on) sp.Children.Add(new TextBlock
                {
                    Text = "ВЫКЛЮЧЕН",
                    Foreground = (Brush)FindResource("FgDim"),
                    FontSize = 10,
                    HorizontalAlignment = HorizontalAlignment.Center
                });
                border.Child = sp;

                double left = (em.X - minX) * scale + 20 + schemePanX;
                double top = (em.Y - minY) * scale + 20 + schemePanY;
                Canvas.SetLeft(border, left);
                Canvas.SetTop(border, top);
                border.MouseLeftButtonDown += SchemeBorder_MouseLeftButtonDown;
                border.MouseMove += SchemeBorder_MouseMove;
                border.MouseLeftButtonUp += SchemeBorder_MouseLeftButtonUp;
                border.LostMouseCapture += delegate { if (dragging) FinishDrag(); };
                SchemeCanvas.Children.Add(border);
            }
        }

        // --- drag ---
        EditableMonitor dragEm;
        Border dragBorder;
        Brush dragOrigBg;
        Point dragStart;
        int dragStartX, dragStartY;
        bool dragging;
        int dragOrigZ;
        double dragScale;            // scale frozen at drag start (stable while moving)
        int dragMinX, dragMinY;      // origin frozen at drag start

        void SchemeBorder_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            dragBorder = sender as Border;
            if (dragBorder == null) return;
            dragEm = dragBorder.Tag as EditableMonitor;
            dragStart = e.GetPosition(SchemeCanvas);
            dragStartX = dragEm.X;
            dragStartY = dragEm.Y;
            dragScale = CurrentScale();
            dragMinX = editorMonitors.Min(m => m.X);
            dragMinY = editorMonitors.Min(m => m.Y);
            selectedEm = dragEm;
            // highlight and scroll the editor panel to this monitor
            HighlightEditorBoxes();
            Border editBox;
            if (editorBoxes.TryGetValue(dragEm, out editBox)) editBox.BringIntoView();
            dragging = true;
            dragBorder.CaptureMouse();
            dragOrigBg = dragBorder.Background;
            dragBorder.Background = new SolidColorBrush(Color.FromArgb(0xFF, 0xF5, 0xA6, 0x23)); // как в Windows
            dragBorder.Opacity = 0.95;
            dragOrigZ = Canvas.GetZIndex(dragBorder);
            Canvas.SetZIndex(dragBorder, 50); // always visible while dragging
            e.Handled = true;
        }

        // Candidate rect must not overlap any other enabled monitor (touching edges is fine).
        bool RectFits(int x, int y, int w, int h)
        {
            foreach (EditableMonitor o in editorMonitors)
            {
                if (o == dragEm || !o.Enabled) continue;
                int ox = o.X, oy = o.Y, ow = o.Info.Width, oh = o.Info.Height;
                int ovX = Math.Min(x + w, ox + ow) - Math.Max(x, ox);
                int ovY = Math.Min(y + h, oy + oh) - Math.Max(y, oy);
                if (ovX > 0 && ovY > 0) return false;
            }
            return true;
        }

        // Мониторы обязаны образовать непрерывную область без наложений, как в Windows.
        // Возвращает ближайшую к (nx,ny) позицию, где перемещаемый монитор касается
        // кромки хотя бы одного включённого монитора. Кнопка «Прилипание» и Shift
        // включают только точное выравнивание краёв и центров в пределах порога.
        int[] ResolveToContact(int nx, int ny)
        {
            int w = dragEm.Info.Width, h = dragEm.Info.Height;
            double scale = dragScale > 0.0001 ? dragScale : CurrentScale();
            double thr = 20 / scale;                       // ~20 экранных px, как в Windows
            bool fineAlign = SnapToggle.IsChecked == true &&
                             (Keyboard.Modifiers & ModifierKeys.Shift) == ModifierKeys.None;

            var candidates = new List<int[]>();
            var fine = new List<int[]>();
            foreach (EditableMonitor o in editorMonitors)
            {
                if (o == dragEm || !o.Enabled) continue;
                int ox = o.X, oy = o.Y, ow = o.Info.Width, oh = o.Info.Height;

                // Касание по вертикальной кромке: X вплотную, проекция по Y пересекается.
                int loY = oy - h + 1, hiY = oy + oh - 1;
                foreach (int cx in new[] { ox - w, ox + ow })
                {
                    int[] ys = { Math.Min(hiY, Math.Max(loY, ny)), oy, oy + oh - h, oy + oh / 2 - h / 2 };
                    for (int i = 0; i < ys.Length; i++)
                    {
                        if (ys[i] < loY || ys[i] > hiY) continue;
                        int[] c = { cx, ys[i] };
                        if (!RectFits(c[0], c[1], w, h)) continue;
                        candidates.Add(c);
                        if (i > 0) fine.Add(c);
                    }
                }

                // Касание по горизонтальной кромке: Y вплотную, проекция по X пересекается.
                int loX = ox - w + 1, hiX = ox + ow - 1;
                foreach (int cy in new[] { oy - h, oy + oh })
                {
                    int[] xs = { Math.Min(hiX, Math.Max(loX, nx)), ox, ox + ow - w, ox + ow / 2 - w / 2 };
                    for (int i = 0; i < xs.Length; i++)
                    {
                        if (xs[i] < loX || xs[i] > hiX) continue;
                        int[] c = { xs[i], cy };
                        if (!RectFits(c[0], c[1], w, h)) continue;
                        candidates.Add(c);
                        if (i > 0) fine.Add(c);
                    }
                }
            }

            Func<int[], double> dist = c => Math.Abs(c[0] - nx) + Math.Abs(c[1] - ny);
            if (fineAlign)
            {
                int[] best = null;
                double bestD = double.MaxValue;
                foreach (int[] c in fine)
                {
                    double d = dist(c);
                    if (d <= thr && d < bestD) { bestD = d; best = c; }
                }
                if (best != null) return new[] { best[0], best[1] };
            }

            if (candidates.Count == 0) return new[] { nx, ny }; // не с кем касаться
            int[] nearest = null;
            double nearestD = double.MaxValue;
            foreach (int[] c in candidates)
            {
                double d = dist(c);
                if (d < nearestD) { nearestD = d; nearest = c; }
            }
            return new[] { nearest[0], nearest[1] };
        }

        void SchemeBorder_MouseMove(object sender, MouseEventArgs e)
        {
            if (!dragging || dragBorder == null || dragEm == null) return;
            Point p = e.GetPosition(SchemeCanvas);
            double scale = dragScale > 0.0001 ? dragScale : CurrentScale();
            int nx = dragStartX + (int)Math.Round((p.X - dragStart.X) / scale);
            int ny = dragStartY + (int)Math.Round((p.Y - dragStart.Y) / scale);
            // Во время драга позиция свободная: перекрытия и отрыв допустимы.
            // Запрет зазоров и наложений применяется только при отпускании.
            double left = (nx - dragMinX) * scale + 20;
            double top = (ny - dragMinY) * scale + 20;
            Canvas.SetLeft(dragBorder, left);
            Canvas.SetTop(dragBorder, top);
            dragEm.X = nx;
            dragEm.Y = ny;
            var sp = dragBorder.Child as StackPanel;
            if (sp != null && sp.Children.Count > 2)
                ((TextBlock)sp.Children[2]).Text = nx + ", " + ny;
        }

        void SchemeBorder_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (!dragging) return;
            FinishDrag();
        }

        void FinishDrag()
        {
            dragging = false;
            if (dragBorder != null)
            {
                dragBorder.ReleaseMouseCapture();
                dragBorder.Opacity = 1;
                if (dragOrigBg != null) dragBorder.Background = dragOrigBg;
                Canvas.SetZIndex(dragBorder, dragOrigZ);
            }
            // При отпускании монитор всегда притягивается к касанию с соседом
            // и не может остаться в перекрытии — как в настройках Windows.
            bool resolved = false;
            if (dragEm != null)
            {
                int[] fin = ResolveToContact(dragEm.X, dragEm.Y);
                if (fin[0] != dragEm.X || fin[1] != dragEm.Y)
                {
                    dragEm.X = fin[0]; dragEm.Y = fin[1];
                    resolved = true;
                }
            }
            // Re-render the WHOLE scheme: positions and scale change after a drop,
            // otherwise the other boxes stay at stale coordinates and look overlapping.
            RenderScheme();
            BuildEditorPanel();
            SetStatus("Позиция " + (dragEm != null ? DisplayId(dragEm.Info) : "") + ": " +
                (dragEm != null ? dragEm.X + ", " + dragEm.Y : "") + (resolved ? " (притянуто к соседу)" : ""));
        }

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

        // Arrow keys nudge the selected monitor precisely (Ctrl = 1 px, otherwise 10 px).
        void Scheme_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (selectedEm == null || dragging) return;
            if (e.OriginalSource is TextBox || e.OriginalSource is ComboBox ||
                e.OriginalSource is CheckBox || e.OriginalSource is Button ||
                e.OriginalSource is ScrollViewer || e.OriginalSource is ListBox) return;
            // Стрелки должны двигать монитор только когда фокус в редакторе схемы,
            // иначе они перехватываются у списка пресетов и других элементов.
            DependencyObject src = e.OriginalSource as DependencyObject;
            bool inEditor = false;
            while (src != null)
            {
                if (src == EditorList || src == SchemeCanvas) { inEditor = true; break; }
                src = VisualTreeHelper.GetParent(src);
            }
            if (!inEditor) return;
            int step = (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control ? 1 : 10;
            int dx = 0, dy = 0;
            switch (e.Key)
            {
                case Key.Left: dx = -step; break;
                case Key.Right: dx = step; break;
                case Key.Up: dy = -step; break;
                case Key.Down: dy = step; break;
                default: return;
            }
            selectedEm.X += dx;
            selectedEm.Y += dy;
            RenderScheme();
            // Точечно обновляем поля X/Y в редакторе, не пересобирая весь список
            // (иначе при удержании стрелок заново создаются все TextBox/ComboBox).
            TextBox[] posBoxes;
            if (editorPosBoxes.TryGetValue(selectedEm, out posBoxes) && posBoxes != null && posBoxes.Length == 2)
            {
                posBoxes[0].Text = selectedEm.X.ToString();
                posBoxes[1].Text = selectedEm.Y.ToString();
            }
            else BuildEditorPanel();
            SetStatus("Позиция " + DisplayId(selectedEm.Info) + ": " + selectedEm.X + ", " + selectedEm.Y);
            e.Handled = true;
        }

        // ======================= scheme snapshot / save to preset =======================
        List<EditableMonitor> SchemeSnapshot()
        {
            return editorMonitors.Select(m => new EditableMonitor
            {
                Info = m.Info, X = m.X, Y = m.Y, Freq = m.Freq,
                OrientIndex = m.OrientIndex, Primary = m.Primary,
                Enabled = m.Enabled, CustomName = m.CustomName
            }).ToList();
        }

        void SaveSchemeToPreset(Preset target, List<EditableMonitor> snapshot)
        {
            var refs = new List<MonitorRef>();
            foreach (EditableMonitor em in snapshot)
            {
                string id = DisplayId(em.Info);
                string key = NameKey(em.Info);
                MonitorRef old = target.monitors.FirstOrDefault(r =>
                    (key.Length > 0 && string.Equals(r.monitorId, key, StringComparison.OrdinalIgnoreCase)) ||
                    (r.name.Length > 0 && string.Equals(r.name, em.Info.Name, StringComparison.OrdinalIgnoreCase)) ||
                    (r.shortId.Length > 0 && string.Equals(r.shortId, id, StringComparison.OrdinalIgnoreCase)));
                MonitorRef mr = old ?? new MonitorRef();
                mr.name = em.Info.Name;
                mr.shortId = id;
                mr.monitorId = em.Info.MonitorId;
                mr.summary = string.Format("{0}  {1}×{2} @{3} Hz  {4}, {5}{6}",
                    id, em.Info.Width, em.Info.Height, em.Freq, em.X, em.Y,
                    em.Primary ? "  [основной]" : "");
                mr.enabled = em.Enabled;
                mr.primary = em.Primary;
                refs.Add(mr);
            }
            target.monitors = refs;
            try
            {
                PresetStore.Save(target);
                PresetLayout.SaveConfig(target, snapshot);
            }
            catch (Exception ex) { Warn("Не удалось сохранить схему: " + ex.Message); return; }
            ShowDetails(target);
            PresetList.Items.Refresh();
            LogUi("Пресет «" + target.name + "» перезаписан схемой редактора.");
        }

        void BtnSaveScheme_Click(object sender, RoutedEventArgs e)
        {
            if (editorMonitors.Count == 0) { Warn("Сначала нажмите «Обновить», чтобы загрузить схему."); return; }
            Preset target = editingPreset ?? Selected;
            if (target == null) { Warn("Выберите пресет в списке, в который нужно сохранить схему."); return; }
            var confirm = System.Windows.MessageBox.Show(this,
                "Сохранить схему в пресет «" + target.name + "»?\nРасположение мониторов не будет изменено.",
                "Сохранение схемы", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (confirm != MessageBoxResult.Yes) return;

            SaveSchemeToPreset(target, SchemeSnapshot());
            SchemeHint.Text = "Схема сохранена в пресет «" + target.name + "» (не применена)";
            SetStatus("Схема сохранена в пресет «" + target.name + "». Мониторы не изменены.");
        }

        // ======================= apply scheme =======================
        void BtnApplyScheme_Click(object sender, RoutedEventArgs e)
        {
            if (_applyingScheme) { Warn("Применение схемы уже выполняется, подождите."); return; }
            if (editorMonitors.Count == 0) { Warn("Сначала нажмите «Обновить», чтобы захватить мониторы."); return; }
            var confirm = System.Windows.MessageBox.Show(this,
                "Применить схему расположения? Позиции, ориентация и частота будут выставлены как в редакторе.\nПресет НЕ будет изменён — для этого используйте «Сохранить».",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (confirm != MessageBoxResult.Yes) return;

            // Snapshot: the background task must not depend on the UI changing.
            var snapshot = SchemeSnapshot();
            // Applying a scheme never writes preset files — use «Сохранить» for that.

            string args = MonitorService.BuildSetMonitorsArgs(snapshot.Where(m => m.Enabled));
            var off = snapshot.Where(m => !m.Enabled).Select(m => DisplayId(m.Info)).ToArray();
            SetStatus("Применяю схему...");
            LogUi("/SetMonitors " + args + (off.Length > 0 ? "  + выключение: " + string.Join(" ", off) : ""));
            BtnApplyScheme.IsEnabled = false;
            _applyingScheme = true;
            // /extend меняет раскладку мониторов — гасим события на время применения,
            // иначе новое WM_DISPLAYCHANGE снова вызвало бы применение схемы.
            EventManager.SetApplying(true);

            Task.Run(delegate
            {
                bool applied = false;
                List<MonitorInfo> snap;
                for (int attempt = 0; attempt < 2 && !applied; attempt++)
                {
                    try
                    {
                        // Windows 11 24H2 can silently ignore all display changes
                        // (see MultiMonitorTool readme). /extend resets that state.
                        if (attempt > 0)
                        {
                            Log.Write("apply scheme: повтор после DisplaySwitch /extend");
                            MonitorService.Extend();
                            MonitorService.WaitStable(out snap);
                        }
                        if (off.Length > 0)
                        {
                            MonitorService.Disable(string.Join(" ", off));
                            if (!MonitorService.WaitForDisabled(off, out snap))
                                Log.Write("apply scheme: /disable не возымел действия");
                        }
                        // Вместо слепых пауз опрашиваем состояние после каждой команды.
                        if (args.Length > 0)
                        {
                            MonitorService.SetMonitors(args);
                            applied = MonitorService.WaitForLayout(snapshot, out snap);
                        }
                        else applied = MonitorService.WaitForDisabled(off, out snap);
                        if (!applied) Log.Write("apply scheme attempt " + (attempt + 1) + " had no effect");
                    }
                    catch (Exception ex) { Log.Write("SetMonitors error: " + ex); }
                }
                bool ok = applied;
                Dispatcher.Invoke(delegate
                {
                    EventManager.SetApplying(false);
                    BtnApplyScheme.IsEnabled = true;
                    _applyingScheme = false;
                    if (ok)
                    {
                        SetStatus("Схема применена и проверена по текущему состоянию мониторов. Пресет не изменён.");
                        LogUi("Схема применена (проверено); пресет не изменён.");
                    }
                    else
                    {
                        SetStatus("НЕ УДАЛОСЬ применить схему: Windows отклонил изменение. Попробуйте ещё раз или отключите/включите монитор в настройках Windows.");
                        LogUi("ОШИБКА: схема не применилась");
                    }
                });
            });
        }
    }
}
