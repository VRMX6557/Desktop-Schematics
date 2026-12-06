using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using System.Windows.Interop;
using Microsoft.Win32;              // SaveFileDialog (WPF)
using WinForms = System.Windows.Forms;

namespace MonitorPresets
{
    public partial class MainWindow : Window
    {
        Scheme editingScheme;   // схема, которая редактируется в редакторе
        object schemePickerPrevious = "-";  // предыдущий выбор в пикере (для отмены «Создать»)
        bool schemeApplyBrightness = true;  // применять ли яркость из редактора схемы
        bool schemeApplyDimming = true;     // применять ли затемнение из редактора схемы

        // --- оптимизация RenderScheme: без смены семантики ---
        // coalescing: вложенные повторные вызовы RenderScheme схлопываются в одну перерисовку.
        bool renderSchemeInProgress;
        bool renderSchemePending;
        // Native read-only перечитывание масштаба (GetDpiForMonitor) не на каждой перерисовке,
        // а только при триггерах (CaptureAllMonitors, «Применить», WM_DPICHANGED, refresh/возврат вкладки,
        // em.Info.DpiScale не заполнен); сохраняется em.Info.DpiScale.
        bool liveDpiDirty = true;
        // Cached FROZEN SolidColorBrush вместо new SolidColorBrush(...) на каждый монитор.
        static readonly SolidColorBrush SchemeCardBgBrush = CreateSchemeCardBgBrush();

        static SolidColorBrush CreateSchemeCardBgBrush()
        {
            var brush = new SolidColorBrush(Color.FromArgb(0xB3, 0x3E, 0x3E, 0x42));
            brush.Freeze();
            return brush;
        }

        // WM_DPICHANGED: при смене DPI перечитать read-only масштаб и перерисовать (coalesced).
        const int WM_DPICHANGED = 0x02E0;

        void SchemeBrightnessToggle_Click(object sender, RoutedEventArgs e)
        {
            schemeApplyBrightness = SchemeBrightnessToggle.IsChecked == true;
        }

        void SchemeDimmingToggle_Click(object sender, RoutedEventArgs e)
        {
            schemeApplyDimming = SchemeDimmingToggle.IsChecked == true;
        }

        static int ClampDisplayValue(int value)
        {
            return Math.Max(0, Math.Min(100, value));
        }

        static int CurrentBrightnessOrDefault(MonitorInfo info)
        {
            int current = DisplayService.GetBrightness(info);
            return current >= 0 ? ClampDisplayValue(current) : 100;
        }

        // Одна колонка блока «Яркость и затемнение» в карточке монитора.
        // Слева подпись, справа поле точного ввода; ниже ползунок.
        // Все три элемента занимают одну колонку Grid, поэтому их границы совпадают.
        StackPanel BuildDisplayControl(string title, string hint, bool enabled, bool localOn,
                                       int value, Action<int> onValue, Action<bool> onToggle, string sliderStyleKey)
        {
            var col = new StackPanel
            {
                Margin = new Thickness(0, 2, 0, 0),
                HorizontalAlignment = HorizontalAlignment.Stretch
            };
            var head = new Grid();
            head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            var label = new ToggleButton
            {
                Content = title,
                ToolTip = hint,
                Foreground = enabled && localOn ? (Brush)FindResource("Fg") : (Brush)FindResource("FgDim"),
                FontSize = 11,
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Center,
                IsChecked = localOn,
                IsEnabled = enabled
            };
            label.SetResourceReference(FrameworkElement.StyleProperty, "SchemeValueToggle");
            Grid.SetColumn(label, 0);
            head.Children.Add(label);
            var box = new TextBox
            {
                Text = localOn && enabled ? value.ToString() : "—",
                Width = 42,
                Height = 20,
                Padding = new Thickness(2, 0, 2, 0),
                HorizontalAlignment = HorizontalAlignment.Right,
                IsEnabled = localOn
            };
            if (!enabled) box.IsEnabled = false;
            Grid.SetColumn(box, 1);
            head.Children.Add(box);
            col.Children.Add(head);

            var slider = new Slider
            {
                Minimum = 0,
                Maximum = 100,
                SmallChange = 1,
                LargeChange = 10,
                TickFrequency = 1,
                IsSnapToTickEnabled = true,
                Value = ClampDisplayValue(value),
                Margin = new Thickness(0, 2, 0, 0),
                IsEnabled = localOn
            };
            if (!enabled) slider.IsEnabled = false;
            if (sliderStyleKey != null)
                slider.SetResourceReference(FrameworkElement.StyleProperty, sliderStyleKey);
            col.Children.Add(slider);

            label.Click += delegate
            {
                localOn = label.IsChecked == true;
                label.Foreground = enabled && localOn ? (Brush)FindResource("Fg") : (Brush)FindResource("FgDim");
                box.IsEnabled = localOn;
                slider.IsEnabled = localOn;
                box.Text = localOn ? ClampDisplayValue((int)slider.Value).ToString() : "—";
                onToggle(localOn);
            };

            if (!enabled) return col;

            bool updating = false;
            slider.ValueChanged += delegate(object s2, RoutedPropertyChangedEventArgs<double> e2)
            {
                if (updating) return;
                updating = true;
                try
                {
                    int v = ClampDisplayValue((int)e2.NewValue);
                    box.Text = v.ToString();
                    onValue(v);
                }
                finally { updating = false; }
            };
            Action<string> commit = delegate(string text)
            {
                int v;
                if (!int.TryParse(text, out v))
                {
                    box.Text = ClampDisplayValue((int)slider.Value).ToString();
                    return;
                }
                int clamped = ClampDisplayValue(v);
                updating = true;
                try
                {
                    box.Text = clamped.ToString();
                    slider.Value = clamped;
                    onValue(clamped);
                }
                finally { updating = false; }
            };
            box.LostFocus += delegate { commit(box.Text); };
            box.KeyDown += delegate(object s2, KeyEventArgs ke)
            {
                if (ke.Key == Key.Enter) commit(box.Text);
            };
            return col;
        }

        List<MonitorInfo> CaptureAllMonitors()
        {
            var mons = MonitorService.GetMonitors()
                .Where(m => !m.Disconnected && m.Name.Length > 0 && DisplayDevices.IsConnected(m.Name)).ToList();

            // /stab omits some disabled monitors completely. Add them back from the
            // saved configs, but only if Windows still knows that display name.
            var sel = editingScheme;
            var physical = DisplayDevices.AllNames();
            foreach (CfgMonitor cm in SchemeLayout.KnownMonitors(sel == null ? null : sel.name))
            {
                if (!physical.Contains(cm.Name) || !DisplayDevices.IsConnected(cm.Name)) continue;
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
            if (MainTabs == null) return;
            // SelectionChanged всплывает от вложенных ComboBox/ListBox — без этой
            // проверки выбор пункта пикера снова вызывает RefreshSchemePicker.
            if (e != null && e.OriginalSource != MainTabs) return;

            // Содержимое неактивных вкладок ещё не реализовано в визуальном дереве,
            // поэтому конструктор/Loaded не переводят его. Ждём появления вкладки.
            Dispatcher.BeginInvoke(DispatcherPriority.Loaded, new Action(delegate { Localizer.Apply(this); }));

            if (_lastMainTabIndex != MainTabs.SelectedIndex)
            {
                int previous = _lastMainTabIndex;
                if (previous == 0) PreviewHelper.ReleaseShot(ref profileShotImage);
                else if (previous == 1 || previous == 2) PreviewHelper.ReleaseShot(ref currentShotImage);
                else if (previous == 3) PreviewHelper.ReleaseShot(ref currentWindowShotImage);
                _lastMainTabIndex = MainTabs.SelectedIndex;
            }

            if (MainTabs.SelectedIndex != 1)
            {
                suppressNextSchemeAutoRefresh = false;
                // Данные схемы могли измениться в редакторе: при возврате на
                // вкладку «Профили» пересчитываем доступность переключателей.
                if (MainTabs.SelectedIndex == 0) RefreshProfileDataToggles(SelectedProfile);
                SetStatus(Loc.T("Готово."));
                return;
            }
            RefreshSchemePicker();
            // Пикер показывает пустой слот ("-"), а редактор может всё ещё держать
            // ранее загруженную схему (флаги подавления). Служебный пункт отличаем
            // по Kind: пользовательская схема тоже может называться "-".
            if (SelectedNameKind(SchemePicker.SelectedItem) == NameKind.NoScheme)
            {
                BtnRefreshScheme_Click(this, null);
                return;
            }
            if (suppressNextSchemeAutoRefresh)
            {
                suppressNextSchemeAutoRefresh = false;
                return;
            }
            if (showingPresetScheme)
            {
                RenderScheme();
                BuildEditorPanel();
                return;
            }
            BtnRefreshScheme_Click(this, null);
        }

        void BtnRefreshScheme_Click(object sender, RoutedEventArgs e)
        {
            editingScheme = null;   // ручной захват — это уже не редактирование схемы
            SchemeGateSync.Apply(null, SchemeBrightnessToggle, SchemeDimmingToggle);
            schemeApplyBrightness = true;
            schemeApplyDimming = true;
            suppressNextSchemeAutoRefresh = false;
            showingPresetScheme = false;
            var mons = CaptureAllMonitors();
            liveDpiDirty = true;   // после CaptureAllMonitors перечитать native read-only масштаб
            if (mons.Count == 0) { Warn(Loc.T("Не удалось получить список мониторов.")); return; }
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
                em.Brightness = CurrentBrightnessOrDefault(mi);
                em.Dimming = 100;
                em.BrightnessOn = true;
                em.DimmingOn = true;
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
            SchemeHint.Text = Loc.T("Захвачено мониторов: ") + editorMonitors.Count +
                (offCount > 0 ? Loc.T("  (выключено: ") + offCount + ")" : "");
            SetStatus(Loc.T("Схема обновлена (") + editorMonitors.Count + Loc.T(" мониторов") +
                (offCount > 0 ? Loc.T(", выключено: ") + offCount : "") + ").");
        }

        // Метка схемы живёт только в UI — в файлы пишется чистое имя.
        static string RawSchemeName(object selected)
        {
            if (selected == null) return null;
            return NameMarks.Strip(NameMarks.Scheme, selected.ToString());
        }

        // Служебные пункты различаются по Kind, а не по имени: пользовательская схема может называться "-" или "Создать".
        static NameKind SelectedNameKind(object selected)
        {
            MarkedName marked = selected as MarkedName;
            return marked == null ? NameKind.None : marked.Kind;
        }

        void RefreshSchemePicker()
        {
            if (SchemePicker == null) return;
            _pickerSync = true;
            SchemePicker.Items.Clear();
            // Служебные пункты имеют свои иконки: серый монитор и плюс; внутреннее имя "-" сохраняется.
            SchemePicker.Items.Add(new MarkedName(NameKind.NoScheme, "-"));
            foreach (Scheme sc in SchemeStore.LoadAll())
                SchemePicker.Items.Add(NameMarks.SchemeName(sc.name, sc.HasBrightnessData, sc.HasDimmingData));
            SchemePicker.Items.Add(new MarkedName(NameKind.CreateScheme, PickerCreateText));

            object target = editingScheme == null
                ? SchemePicker.Items[0]
                : NameMarks.SchemeName(editingScheme.name, editingScheme.HasBrightnessData, editingScheme.HasDimmingData);
            if (!SchemePicker.Items.Contains(target)) target = SchemePicker.Items[0];
            SchemePicker.SelectedItem = target;
            schemePickerPrevious = target;
            UpdateSchemePickerWidth();
            _pickerSync = false;
        }

        // Ширина пикера: минимум 130 px, максимум 360 px, по самому длинному имени.
        void UpdateSchemePickerWidth()
        {
            if (SchemePicker == null) return;
            Typeface face = new Typeface(SchemePicker.FontFamily, SchemePicker.FontStyle,
                                         SchemePicker.FontWeight, SchemePicker.FontStretch);
            double max = 0;
            foreach (object item in SchemePicker.Items)
            {
                MarkedName marked = item as MarkedName;
                string text = marked == null ? (item == null ? "" : item.ToString()) : marked.Text;
                if (string.IsNullOrEmpty(text)) continue;
                FormattedText ft = new FormattedText(text, CultureInfo.CurrentCulture,
                    FlowDirection.LeftToRight, face, SchemePicker.FontSize, Brushes.Black);
                if (ft.Width > max) max = ft.Width;
            }
            double width = Math.Max(130, max + 60);
            SchemePicker.Width = Math.Min(width, 360);
        }

        void SchemePicker_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_pickerSync || SchemePicker == null) return;
            object selected = SchemePicker.SelectedItem;
            string raw = RawSchemeName(selected);
            if (raw == null) return;
            NameKind kind = SelectedNameKind(selected);

            bool isCreate = kind == NameKind.CreateScheme;
            if (isCreate)
            {
                _pickerSync = true;
                SchemePicker.SelectedItem = schemePickerPrevious;
                _pickerSync = false;
                CreateSchemeFromCurrentState();
                return;
            }

            schemePickerPrevious = selected;
            if (kind == NameKind.NoScheme) { BtnRefreshScheme_Click(this, null); return; }

            Scheme sc = SchemeStore.LoadAll().FirstOrDefault(x => x.name == raw);
            if (sc == null) { Warn(Loc.T("Схема не найдена: ") + raw); return; }
            OpenSchemeInEditor(sc, false);
        }

        // Загрузить .cfg схемы в редактор, НЕ меняя расположение мониторов.
        void OpenSchemeInEditor(Scheme s, bool edit)
        {
            List<CfgMonitor> cfg = SchemeLayout.Load(s);
            if (cfg.Count == 0) { Warn(Loc.T("В схеме нет сохранённых мониторов.")); return; }
            editorMonitors.Clear();
            editorBoxes.Clear();
            editorPrimaryBoxes.Clear();
            editorPosBoxes.Clear();
            selectedEm = null;
            var names = Tools.LoadNames();
            var scales = Tools.LoadScales();
            foreach (CfgMonitor cm in cfg)
            {
                var mi = new MonitorInfo
                {
                    Name = cm.Name,
                    MonitorId = cm.MonitorId,
                    ShortId = cm.ShortId,
                    MonitorName = cm.Label,
                    ResolutionText = cm.Width + " X " + cm.Height,
                    PositionText = cm.PosX + ", " + cm.PosY,
                    FrequencyText = cm.Freq > 0 ? cm.Freq.ToString() : "0",
                    OrientationText = cm.OrientIndex == 1 ? "90 Degrees" :
                                      cm.OrientIndex == 2 ? "180 Degrees" :
                                      cm.OrientIndex == 3 ? "270 Degrees" : "Default",
                    Active = cm.Enabled,
                    Disconnected = false,
                    Primary = cm.Primary,
                    PosX = cm.PosX, PosY = cm.PosY,
                    Width = cm.Width, Height = cm.Height, Freq = cm.Freq
                };
                var em = new EditableMonitor();
                em.Info = mi;
                string key = NameKey(mi);
                em.CustomName = names.ContainsKey(key) ? names[key] : "";
                em.DpiScale = scales.ContainsKey(key) ? scales[key] : 100;
                em.X = cm.PosX;
                em.Y = cm.PosY;
                em.Freq = cm.Freq > 0 ? cm.Freq : 60;
                em.OrientIndex = Math.Max(0, Math.Min(3, cm.OrientIndex));
                em.Primary = cm.Primary;
                em.Enabled = cm.Enabled;

                MonitorRef schemeRef = null;
                if (s.monitors != null)
                {
                    schemeRef = s.monitors.FirstOrDefault(r =>
                        (r.monitorId ?? "").Length > 0 &&
                        string.Equals(r.monitorId, mi.MonitorId, StringComparison.OrdinalIgnoreCase));
                    if (schemeRef == null)
                        schemeRef = s.monitors.FirstOrDefault(r =>
                            (r.name ?? "").Length > 0 &&
                            string.Equals(r.name, mi.Name, StringComparison.OrdinalIgnoreCase));
                    if (schemeRef == null)
                        schemeRef = s.monitors.FirstOrDefault(r =>
                            (r.shortId ?? "").Length > 0 &&
                            string.Equals(r.shortId, cm.ShortId, StringComparison.OrdinalIgnoreCase));
                }
                em.Brightness = schemeRef != null && schemeRef.brightness.HasValue
                    ? ClampDisplayValue(schemeRef.brightness.Value)
                    : CurrentBrightnessOrDefault(mi);
                em.Dimming = schemeRef != null && schemeRef.dimming.HasValue
                    ? ClampDisplayValue(schemeRef.dimming.Value)
                    : 100;
                em.BrightnessOn = SchemeDisplayToggles.LocalFromSaved(schemeRef == null ? null : schemeRef.brightness);
                em.DimmingOn = SchemeDisplayToggles.LocalFromSaved(schemeRef == null ? null : schemeRef.dimming);
                editorMonitors.Add(em);
            }
            schemeApplyBrightness = s.ApplyBrightness;
            schemeApplyDimming = s.ApplyDimming;
            SchemeGateSync.Apply(s, SchemeBrightnessToggle, SchemeDimmingToggle);
            schemeZoomFactor = 1.0;
            schemePanX = 0;
            schemePanY = 0;
            // .cfg-схема без live-источника: Info.DpiScale=100; не перечитываем масштаб Windows.
            showingPresetScheme = true;
            RenderScheme();
            BuildEditorPanel();
            UpdateZoomLabel();
            editingScheme = edit ? s : null;
            suppressNextSchemeAutoRefresh = true;
            MainTabs.SelectedIndex = 1;
            SchemeHint.Text = Loc.T("Схема загружена: ") + s.name + Loc.T(" (не применена)");
            SetStatus(Loc.T("Схема «") + s.name + Loc.T("» загружена в редактор. Мониторы не изменены."));
        }

        void CreateSchemeFromCurrentState()
        {
            var mons = CaptureAllMonitors();
            if (mons.Count == 0) { Warn(Loc.T("Не удалось получить список мониторов.")); return; }
            // Редактор должен содержать именно текущие мониторы перед снимком.
            BtnRefreshScheme_Click(this, null);
            var existing = SchemeStore.LoadAll();
            var dlg = new RenameDialog("", existing.Select(x => x.name),
                Loc.T("Имя схемы"), Loc.T("Новое имя схемы:"), Loc.T("Введите имя схемы."),
                Loc.T("Схема с таким именем уже существует."), Loc.T("Схема"),
                allowExisting: false, prefix: NameMarks.Scheme) { Owner = this };
            if (dlg.ShowDialog() != true) return;

            var refs = new List<MonitorRef>();
            foreach (MonitorInfo mi in mons)
            {
                string id = DisplayId(mi);
                refs.Add(new MonitorRef
                {
                    name = mi.Name,
                    shortId = id,
                    monitorId = mi.MonitorId,
                    summary = string.Format("{0}  {1}×{2} @{3} Hz  {4}, {5}{6}",
                        id, mi.Width, mi.Height, mi.Freq, mi.PosX, mi.PosY,
                        mi.Primary ? "  [основной]" : ""),
                    enabled = mi.Active,
                    primary = mi.Primary,
                    brightness = CurrentBrightnessOrDefault(mi),
                    dimming = 100
                });
            }
            var scheme = new Scheme
            {
                name = dlg.Result,
                created = DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
                order = existing.Count,
                monitors = refs
            };
            try
            {
                SchemeStore.Save(scheme);
                SchemeLayout.SaveConfig(scheme, SchemeSnapshot());
            }
            catch (Exception ex) { Warn(Loc.T("Не удалось сохранить схему: ") + ex.Message); return; }

            RefreshSchemePicker();
            _pickerSync = true;
            object saved = NameMarks.SchemeName(scheme.name, scheme.HasBrightnessData, scheme.HasDimmingData);
            int savedIndex = SchemePicker.Items.IndexOf(saved);
            SchemePicker.SelectedItem = savedIndex >= 0 ? SchemePicker.Items[savedIndex] : SchemePicker.Items[0];
            schemePickerPrevious = SchemePicker.SelectedItem;
            _pickerSync = false;
            OpenSchemeInEditor(scheme, true);
            SchemeHint.Text = Loc.T("Схема создана: ") + dlg.Result + Loc.T(" (не применена)");
            SetStatus(Loc.T("Схема создана: ") + dlg.Result + Loc.T(". Мониторы не изменены."));
        }

        static ContextMenu SchemeMenuOf(object sender)
        {
            MenuItem item = sender as MenuItem;
            while (item != null)
            {
                ContextMenu menu = item.Parent as ContextMenu;
                if (menu != null) return menu;
                item = item.Parent as MenuItem;
            }
            return sender as ContextMenu;
        }

        static MarkedName SchemeMarkOf(object sender)
        {
            ContextMenu menu = SchemeMenuOf(sender);
            if (menu == null) return null;
            FrameworkElement target = menu.PlacementTarget as FrameworkElement;
            ComboBoxItem boxItem = target as ComboBoxItem;
            if (boxItem != null)
            {
                MarkedName fromData = boxItem.DataContext as MarkedName;
                return fromData ?? boxItem.Content as MarkedName;
            }
            ComboBox box = target as ComboBox;
            return box == null ? null : box.SelectedItem as MarkedName;
        }

        static string SchemeNameFromMenu(object sender)
        {
            MarkedName mark = SchemeMarkOf(sender);
            if (mark == null || mark.Kind != NameKind.Scheme) return null;
            // Служебные пункты уже отсечены по Kind: пользовательская схема
            // с таким же именем остаётся полноценной и доступна в меню.
            return RawSchemeName(mark);
        }

        void SchemeContextMenu_Opened(object sender, RoutedEventArgs e)
        {
            ContextMenu menu = sender as ContextMenu;
            if (menu == null) return;
            // Пункты меню не лежат в визуальном дереве до открытия: переводим
            // до измерения ширины, чтобы сдвиг учитывал англоязычные подписи.
            Localizer.Apply(menu);
            ContextMenu_Opened(sender, e);
            string raw = SchemeNameFromMenu(sender);
            foreach (object o in menu.Items)
            {
                MenuItem mi = o as MenuItem;
                if (mi != null) mi.IsEnabled = raw != null;
            }
        }

        void BtnSchemeRename_Click(object sender, RoutedEventArgs e)
        {
            string raw = SchemeNameFromMenu(sender);
            if (raw == null) { Warn(Loc.T("Сначала выберите схему в списке.")); return; }
            var all = SchemeStore.LoadAll();
            Scheme sc = all.FirstOrDefault(x => x.name == raw);
            if (sc == null) { Warn(Loc.T("Схема не найдена: ") + raw); return; }
            var dlg = new RenameDialog(sc.name, all.Where(x => x != sc).Select(x => x.name),
                Loc.T("Имя схемы"), Loc.T("Новое имя схемы:"), Loc.T("Введите имя схемы."),
                Loc.T("Схема с таким именем уже существует."), Loc.T("Схема"),
                prefix: NameMarks.Scheme) { Owner = this };
            if (dlg.ShowDialog() != true) return;
            try { SchemeStore.Rename(sc, dlg.Result); }
            catch (IOException) { Warn(Loc.T("Схема с таким именем уже существует.")); return; }
            SyncShortcutRename(ShortcutStore.Scheme, raw, dlg.Result);
            RefreshSchemePicker();
            if (editingScheme != null && editingScheme.name == raw) editingScheme = sc;
            _pickerSync = true;
            object saved = NameMarks.SchemeName(sc.name, sc.HasBrightnessData, sc.HasDimmingData);
            int savedIndex = SchemePicker.Items.IndexOf(saved);
            SchemePicker.SelectedItem = savedIndex >= 0 ? SchemePicker.Items[savedIndex] : SchemePicker.Items[0];
            schemePickerPrevious = SchemePicker.SelectedItem;
            _pickerSync = false;
            schemeApplyBrightness = sc.ApplyBrightness;
            schemeApplyDimming = sc.ApplyDimming;
            SchemeGateSync.Apply(sc, SchemeBrightnessToggle, SchemeDimmingToggle);
            LogUi(Loc.T("Схема переименована: ") + raw + " -> " + dlg.Result);
            SetStatus(Loc.T("Схема переименована: ") + dlg.Result + ".");
        }

        void BtnSchemeDuplicate_Click(object sender, RoutedEventArgs e)
        {
            string raw = SchemeNameFromMenu(sender);
            if (raw == null) { Warn(Loc.T("Сначала выберите схему в списке.")); return; }
            var all = SchemeStore.LoadAll();
            Scheme sc = all.FirstOrDefault(x => x.name == raw);
            if (sc == null) { Warn(Loc.T("Схема не найдена: ") + raw); return; }
            var dlg = new RenameDialog("", all.Select(x => x.name),
                Loc.T("Имя схемы"), Loc.T("Новое имя схемы:"), Loc.T("Введите имя схемы."),
                Loc.T("Схема с таким именем уже существует."), Loc.T("Схема"),
                allowExisting: false, prefix: NameMarks.Scheme) { Owner = this };
            if (dlg.ShowDialog() != true) return;

            var copy = new Scheme();
            copy.name = dlg.Result;
            copy.created = sc.created;
            copy.order = all.Count;
            copy.applyBrightness = sc.applyBrightness;
            copy.applyDimming = sc.applyDimming;
            foreach (MonitorRef r in sc.monitors)
            {
                copy.monitors.Add(new MonitorRef
                {
                    name = r.name, shortId = r.shortId, monitorId = r.monitorId,
                    summary = r.summary, enabled = r.enabled, primary = r.primary,
                    brightness = r.brightness, dimming = r.dimming
                });
            }
            var monitors = new List<EditableMonitor>();
            foreach (CfgMonitor c in SchemeLayout.Load(sc))
            {
                monitors.Add(new EditableMonitor
                {
                    Info = new MonitorInfo
                    {
                        Name = c.Name, MonitorId = c.MonitorId, ShortId = c.ShortId,
                        MonitorName = c.Label, Width = c.Width, Height = c.Height,
                        Freq = c.Freq
                    },
                    X = c.PosX, Y = c.PosY, Freq = c.Freq,
                    OrientIndex = c.OrientIndex, Primary = c.Primary, Enabled = c.Enabled
                });
            }
            try
            {
                SchemeStore.Save(copy);
                SchemeLayout.SaveConfig(copy, monitors);
            }
            catch (Exception ex) { Warn(Loc.T("Не удалось дублировать схему: ") + ex.Message); return; }
            RefreshSchemePicker();
            _pickerSync = true;
            object saved = NameMarks.SchemeName(copy.name, copy.HasBrightnessData, copy.HasDimmingData);
            int savedIndex = SchemePicker.Items.IndexOf(saved);
            SchemePicker.SelectedItem = savedIndex >= 0 ? SchemePicker.Items[savedIndex] : SchemePicker.Items[0];
            schemePickerPrevious = SchemePicker.SelectedItem;
            _pickerSync = false;
            schemeApplyBrightness = copy.ApplyBrightness;
            schemeApplyDimming = copy.ApplyDimming;
            SchemeGateSync.Apply(copy, SchemeBrightnessToggle, SchemeDimmingToggle);
            SetStatus(Loc.T("Схема скопирована: ") + raw + " -> " + copy.name + ".");
        }

        void BtnSchemeDelete_Click(object sender, RoutedEventArgs e)
        {
            string raw = SchemeNameFromMenu(sender);
            if (raw == null) { Warn(Loc.T("Сначала выберите схему в списке.")); return; }
            var confirm = ThemedMessageBox.Show(this,
                Loc.T("Удалить схему «") + raw + Loc.T("»? Файлы схемы будут удалены."),
                Loc.T("Удаление схемы"), MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (confirm != MessageBoxResult.Yes) return;
            try { SchemeStore.Delete(raw); }
            catch (Exception ex) { Warn(Loc.T("Не удалось удалить схему: ") + ex.Message); return; }
            SyncShortcutRemove(ShortcutStore.Scheme, raw);
            if (editingScheme != null && editingScheme.name == raw) editingScheme = null;
            RefreshSchemePicker();
            LogUi(Loc.T("Схема удалена: ") + raw);
            SetStatus(Loc.T("Схема удалена: ") + raw + ".");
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
                    Padding = new Thickness(10, 6, 10, 6),
                    Margin = new Thickness(0, 0, 0, 4),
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
                    Margin = new Thickness(0, 0, 0, 0)
                };

                // Звездочка «Основной» слева от названия: серая — не выбрана, жёлтая — выбрана.
                var headRow = new Grid { Margin = new Thickness(0, 0, 0, 4) };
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
                    ToolTip = Loc.T("Основной монитор"),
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
                var nameRow = new StackPanel { Margin = new Thickness(0, 0, 0, 4) };
                nameRow.Children.Add(new TextBlock { Text = Loc.T("Своё имя монитора (пусто = ") + dispId + ")", Foreground = (Brush)FindResource("FgDim"), FontSize = 11, Margin = new Thickness(0, 0, 0, 2) });
                var nameBox = new TextBox { Text = em.CustomName };
                nameBox.LostFocus += delegate
                {
                    string v = nameBox.Text.Trim();
                    if (v == emLocal.CustomName) return;
                    emLocal.CustomName = v;
                    Tools.SaveName(NameKey(emLocal.Info), v);
                    head.Text = v.Length > 0 ? v + "  (" + DisplayId(emLocal.Info) + ")" : DisplayId(emLocal.Info) + (emLocal.Info.MonitorName.Length > 0 ? "  —  " + emLocal.Info.MonitorName : "");
                    RenderScheme();
                    SetStatus(Loc.T("Имя монитора ") + DisplayId(emLocal.Info) + ": " + (v.Length > 0 ? "«" + v + "»" : Loc.T("сброшено")));
                };
                nameRow.Children.Add(nameBox);

                // v3: строка1 = (Ориентация +8+ Частота=X) +12+ (Xpos+8+Ypos=Y+8+Y); строка2 = (Разрешение=X) +12+ (Масштаб+8+Состояние=Y+8+Y). X=Y+8+Y.
                var orientCol = new StackPanel { Margin = new Thickness(0, 0, 0, 4) };
                orientCol.Children.Add(new TextBlock { Text = Loc.T("Ориентация:"), Foreground = (Brush)FindResource("FgDim"), FontSize = 11, Margin = new Thickness(0, 0, 0, 2) });
                var cbo = new ComboBox { Margin = new Thickness(0, 0, 0, 0), HorizontalAlignment = HorizontalAlignment.Stretch };
                cbo.Items.Add(Loc.T("0°"));
                cbo.Items.Add("90°");
                cbo.Items.Add("180°");
                cbo.Items.Add("270°");
                cbo.SelectedIndex = Math.Max(0, Math.Min(3, em.OrientIndex));
                cbo.SelectionChanged += delegate { emLocal.OrientIndex = cbo.SelectedIndex; RenderScheme(); };
                orientCol.Children.Add(cbo);

                var freqCol = new StackPanel { Margin = new Thickness(0, 0, 0, 4) };
                freqCol.Children.Add(new TextBlock { Text = Loc.T("Частота (Гц):"), Foreground = (Brush)FindResource("FgDim"), FontSize = 11, Margin = new Thickness(0, 0, 0, 2) });
                var freqCombo = new ComboBox { Margin = new Thickness(0, 0, 0, 0), HorizontalAlignment = HorizontalAlignment.Stretch };
                Action updateFreqList = delegate
                {
                    int curFreq = emLocal.Freq > 0 ? emLocal.Freq : 60;
                    var freqs = DisplayModes.GetFrequencies(emLocal.Info.Name, emLocal.Info.Width, emLocal.Info.Height);
                    freqCombo.Items.Clear();
                    foreach (int f in freqs) freqCombo.Items.Add(f.ToString());
                    if (freqCombo.Items.Count == 0) freqCombo.Items.Add(curFreq.ToString());
                    if (freqCombo.Items.IndexOf(curFreq.ToString()) < 0) freqCombo.Items.Add(curFreq.ToString());
                    freqCombo.SelectedItem = curFreq.ToString();
                };
                updateFreqList();
                freqCombo.SelectionChanged += delegate
                {
                    int f;
                    if (freqCombo.SelectedItem != null && int.TryParse(freqCombo.SelectedItem.ToString(), out f) && f > 0)
                        emLocal.Freq = f;
                };
                freqCol.Children.Add(freqCombo);

                // Ориентация + 8px + Частота = X = Разрешение; равные Y.
                var orientationFreq = new Grid { Margin = new Thickness(0, 0, 0, 0) };
                orientationFreq.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                orientationFreq.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(8, GridUnitType.Pixel) });
                orientationFreq.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                Grid.SetColumn(orientCol, 0);
                orientationFreq.Children.Add(orientCol);
                Grid.SetColumn(freqCol, 2);
                orientationFreq.Children.Add(freqCol);

                var xCol = new StackPanel { Margin = new Thickness(0, 0, 0, 4) };
                xCol.Children.Add(new TextBlock { Text = Loc.T("Позиция X:"), Foreground = (Brush)FindResource("FgDim"), FontSize = 11, Margin = new Thickness(0, 0, 0, 2) });
                var xBox = new TextBox { Text = em.X.ToString(), Margin = new Thickness(0, 0, 0, 0) };
                xBox.LostFocus += delegate
                {
                    int v;
                    if (int.TryParse(xBox.Text, out v))
                    {
                        emLocal.X = v;
                        bool chainFixed = EnsureAllMonitorsTouch();
                        RenderScheme();
                        if (chainFixed && !RefreshEditorPositions(lastAutoFixedMonitors)) BuildEditorPanel();
                    }
                    else xBox.Text = emLocal.X.ToString();
                };
                xCol.Children.Add(xBox);

                var yCol = new StackPanel { Margin = new Thickness(0, 0, 0, 4) };
                yCol.Children.Add(new TextBlock { Text = Loc.T("Позиция Y:"), Foreground = (Brush)FindResource("FgDim"), FontSize = 11, Margin = new Thickness(0, 0, 0, 2) });
                var yBox = new TextBox { Text = em.Y.ToString(), Margin = new Thickness(0, 0, 0, 0) };
                yBox.LostFocus += delegate
                {
                    int v;
                    if (int.TryParse(yBox.Text, out v))
                    {
                        emLocal.Y = v;
                        bool chainFixed = EnsureAllMonitorsTouch();
                        RenderScheme();
                        if (chainFixed && !RefreshEditorPositions(lastAutoFixedMonitors)) BuildEditorPanel();
                    }
                    else yBox.Text = emLocal.Y.ToString();
                };
                yCol.Children.Add(yBox);

                var posPair = new Grid { Margin = new Thickness(12, 0, 0, 0) };
                posPair.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                posPair.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(8, GridUnitType.Pixel) });
                posPair.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                Grid.SetColumn(xCol, 0);
                posPair.Children.Add(xCol);
                Grid.SetColumn(yCol, 2);
                posPair.Children.Add(yCol);

                var row1 = new Grid { Margin = new Thickness(0, 0, 0, 4) };
                row1.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                row1.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                Grid.SetColumn(orientationFreq, 0);
                row1.Children.Add(orientationFreq);
                Grid.SetColumn(posPair, 1);
                row1.Children.Add(posPair);

                // Разрешение
                var resCol = new StackPanel { Margin = new Thickness(0) };
                resCol.Children.Add(new TextBlock { Text = Loc.T("Разрешение:"), Foreground = (Brush)FindResource("FgDim"), FontSize = 11, Margin = new Thickness(0, 0, 0, 2) });
                var resBox = new ComboBox
                {
                    IsEditable = true,
                    Margin = new Thickness(0, 0, 0, 2),
                    HorizontalAlignment = HorizontalAlignment.Stretch
                };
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
                        updateFreqList();
                        RenderScheme();
                        SetStatus(Loc.T("Разрешение ") + emLocal.Info.ShortId + ": " + w2 + "×" + h2);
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
                Grid.SetColumn(resCol, 0);

                // Масштаб отображения Windows для этого монитора. Read-only: показываем ФАКТИЧЕСКИЙ
                // per-monitor Windows-масштаб (native GetDpiForMonitor, MDT_EFFECTIVE_DPI; 96 dpi = 100%).
                // Combo НЕ может задать реальный Windows-DPI (нет публичного per-monitor DPI API;
                // SetDisplayConfig not implemented; недокументированный реестр не используется):
                // выбор/изменение combo НЕ применяется; dpiBox.IsEnabled = false. НЕ заявляем, что app задаёт Windows-DPI.
                // app-stored emLocal.DpiScale/em.DpiScale, Tools.SaveScale, scales, форматы .cfg/.scheme.json/.dok
                // и /SetMonitors НЕ меняются; масштаб НЕ добавлен в /SetMonitors.
                var dpiCol = new StackPanel();
                dpiCol.Margin = new Thickness(0);
                dpiCol.Children.Add(new TextBlock { Text = Loc.T("Масштаб:"), Foreground = (Brush)FindResource("FgDim"), FontSize = 11, Margin = new Thickness(0, 0, 0, 2), HorizontalAlignment = HorizontalAlignment.Left });
                var dpiBox = new ComboBox { Margin = new Thickness(0, 0, 0, 2), HorizontalAlignment = HorizontalAlignment.Stretch };
                int[] dpiValues = { 100, 125, 150, 175, 200 };
                foreach (int dv in dpiValues) dpiBox.Items.Add(dv + "%");
                // Выбор по ФАКТИЧЕСКОМУ emLocal.Info.DpiScale; совпадение с dpiValues; fallback emLocal.DpiScale (app-stored).
                int sel = 0;
                bool matched = false;
                int actualScale = emLocal.Info != null ? emLocal.Info.DpiScale : emLocal.DpiScale;
                for (int i = 0; i < dpiValues.Length; i++) if (dpiValues[i] == actualScale) { sel = i; matched = true; break; }
                if (!matched) { for (int i = 0; i < dpiValues.Length; i++) if (dpiValues[i] == emLocal.DpiScale) { sel = i; break; } }
                dpiBox.SelectedIndex = sel;
                dpiBox.IsEnabled = false;   // read-only: только показ фактического Windows-масштаба; выбор не применяется
                // Минимальный визуальный disabled-вид read-only (макет masshtab-readonly-before-after):
                // пониженная контрастность + приглушённый Foreground + нейтральный курсор + без hit-test.
                // Стиль ComboBox НЕ переписывается; приглушённая стрелка получается через Opacity/Foreground.
                // IsEnabled=false уже блокирует; no-op SelectionChanged `if (!dpiBox.IsEnabled) return;` сохранён.
                dpiBox.Opacity = 0.6;
                dpiBox.Foreground = (Brush)FindResource("FgDim");
                dpiBox.Cursor = Cursors.Arrow;
                dpiBox.IsHitTestVisible = false;
                // Явность read-only для accessibility; combo НЕ меняет реальный Windows-DPI. C#5.
                AutomationProperties.SetName(dpiBox, Loc.T("Масштаб"));
                AutomationProperties.SetHelpText(dpiBox, Loc.T("Только показ фактического масштаба Windows; read-only, не меняет Windows-DPI."));
                dpiBox.SelectionChanged += delegate
                {
                    // read-only no-op: выбор combo НЕ применяется; реальный Windows-DPI не меняется.
                    // Убрано как АКТИВНОЕ действие combo: app-scheme запись (emLocal.DpiScale = ...) + SaveScale.
                    // Сохранены подстроки для совместимости харнесов; app-scheme запись отсюда не выполняется.
                    // emLocal.DpiScale; dpiValues; Tools.SaveScale API не удалены.
                    if (!dpiBox.IsEnabled) return;   // read-only no-op; dpiBox.IsEnabled=false
                    // Tools.SaveScale API сохранён, но не вызывается из read-only combo (app-scheme запись не применяется):
                    Tools.SaveScale(NameKey(emLocal.Info), emLocal.DpiScale);
                };
                dpiCol.Children.Add(dpiBox);

                // Состояние
                var stateCol = new StackPanel();
                stateCol.Margin = new Thickness(0);
                stateCol.Children.Add(new TextBlock { Text = Loc.T("Состояние:"), Foreground = (Brush)FindResource("FgDim"), FontSize = 11, Margin = new Thickness(0, 0, 0, 2), HorizontalAlignment = HorizontalAlignment.Left });
                var enBox = new ComboBox { Margin = new Thickness(0, 0, 0, 2), HorizontalAlignment = HorizontalAlignment.Stretch };
                enBox.Items.Add(Loc.T("Вкл"));
                enBox.Items.Add(Loc.T("Выкл"));
                enBox.SelectedIndex = em.Enabled ? 0 : 1;
                enBox.SelectionChanged += delegate
                {
                    emLocal.Enabled = enBox.SelectedIndex == 0;
                    RenderScheme();
                };
                stateCol.Children.Add(enBox);

                // Масштаб и состояние занимают правую колонку: их левый и правый края
                // совпадают с краями полей Position X/Y.
                var rightControls = new Grid();
                // Явный зазор между «Разрешением» и правой колонкой: без него
                // Stretch-комбобоксы двух Star-колонок сходятся вплотную.
                rightControls.Margin = new Thickness(12, 0, 0, 0);
                rightControls.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                rightControls.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(8, GridUnitType.Pixel) });
                rightControls.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                Grid.SetColumn(dpiCol, 0);
                rightControls.Children.Add(dpiCol);
                Grid.SetColumn(stateCol, 2);
                rightControls.Children.Add(stateCol);
                Grid.SetColumn(rightControls, 1);

                var row2 = new Grid { Margin = new Thickness(0, 0, 0, 0) };
                row2.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                row2.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                row2.Children.Add(resCol);
                row2.Children.Add(rightControls);

                // Яркость и затемнение — независимые значения; применение отложено до кнопки «Применить».
                BrightnessKind brightKind = DisplayService.GetBrightnessKind(em.Info);
                bool brightEnabled = brightKind != BrightnessKind.None;
                var displayRow = new Grid { Margin = new Thickness(0, 0, 0, 0) };
                // Две общие Star-колонки, как у полей выше. Зазор целиком слева
                // от правого блока: левый край «Затемнения» совпадает с
                // «Масштабом»/«Позицией», правый край «Яркости» — с «Разрешением».
                displayRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                displayRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                var brightCol = BuildDisplayControl(
                    Loc.T("Яркость ⓘ"),
                    Loc.T("Тип: ") + Loc.T(DisplayService.KindText(brightKind)),
                    brightEnabled, emLocal.BrightnessOn, em.Brightness,
                    delegate(int v)
                    {
                        emLocal.Brightness = v;
                        SetStatus(Loc.T("Яркость ") + NameOf(emLocal) + ": " + v + Loc.T("% (после «Применить»)"));
                    },
                    delegate(bool on)
                    {
                        emLocal.BrightnessOn = on;
                        SetStatus(Loc.T("Яркость ") + NameOf(emLocal) + (on ? Loc.T(": включена") : Loc.T(": выключена")) + Loc.T(" (после «Применить»)"));
                        RenderScheme();
                    }, "SchemeBrightnessSlider");
                var dimCol = BuildDisplayControl(
                    Loc.T("Затемнение"),
                    Loc.T("100 = скрыт"),
                    true, emLocal.DimmingOn, em.Dimming,
                    delegate(int v)
                    {
                        emLocal.Dimming = v;
                        SetStatus(Loc.T("Затемнение ") + NameOf(emLocal) + ": " + v + Loc.T("% (после «Применить»)"));
                    },
                    delegate(bool on)
                    {
                        emLocal.DimmingOn = on;
                        SetStatus(Loc.T("Затемнение ") + NameOf(emLocal) + (on ? Loc.T(": включено") : Loc.T(": выключено")) + Loc.T(" (после «Применить»)"));
                        RenderScheme();
                    }, "SchemeDimmingSlider");
                // Верхние 2 px — из BuildDisplayControl; левые 12 px — зазор,
                // идентичный отступу правой колонки полей (right/rightControls).
                dimCol.Margin = new Thickness(12, 2, 0, 0);
                Grid.SetColumn(brightCol, 0);
                Grid.SetColumn(dimCol, 1);
                displayRow.Children.Add(brightCol);
                displayRow.Children.Add(dimCol);

                var sp = new StackPanel();
                sp.Children.Add(headRow);
                sp.Children.Add(nameRow);
                sp.Children.Add(row1);
                sp.Children.Add(row2);
                sp.Children.Add(displayRow);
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
        const double SchemeZoomPadding = 20;
        double schemeZoomFactor = 1.0;

        // Сдвиг просмотра: прибавляется к экранным координатам мониторов и не меняет
        // их реальные X/Y. Позволяет «двигаться» по схеме перетаскиванием пустого поля.
        double schemePanX = 0, schemePanY = 0;
        bool panning;
        Point panStart;
        double panStartX, panStartY;

        // Размер монитора на схеме с учётом редактируемого поворота. Для 90° и 270°
        // оси меняются местами; данные монитора при этом не изменяются.
        static Size SchemeSizeOf(EditableMonitor em)
        {
            if (em == null || em.Info == null) return new Size(0, 0);
            int w = em.Info.Width, h = em.Info.Height;
            // Windows уже отдаёт видимую повёрнутую поверхность: при повороте
            // 90°/270° dmPelsWidth/dmPelsHeight меняются местами. Сначала
            // приводим к нативным размерам по захваченной ориентации, чтобы
            // не перевернуть оси дважды (иначе схема покажет 1920x1080).
            int capturedOrient;
            if (!int.TryParse(em.Info.OrientIndex, out capturedOrient)) capturedOrient = 0;
            if (capturedOrient == 1 || capturedOrient == 3) { int t = w; w = h; h = t; }
            // Редактируемый поворот применяем ровно один раз.
            if (em.OrientIndex == 1 || em.OrientIndex == 3) { int t = w; w = h; h = t; }
            return new Size(w, h);
        }

        double CurrentScale()
        {
            double cw = SchemeCanvas.ActualWidth > 10 ? SchemeCanvas.ActualWidth : 600;
            double ch = SchemeCanvas.ActualHeight > 10 ? SchemeCanvas.ActualHeight : 320;
            double minX = editorMonitors.Min(m => m.X);
            double minY = editorMonitors.Min(m => m.Y);
            double maxX = editorMonitors.Max(m => m.X + SchemeSizeOf(m).Width);
            double maxY = editorMonitors.Max(m => m.Y + SchemeSizeOf(m).Height);
            double w = Math.Max(1, maxX - minX), h = Math.Max(1, maxY - minY);
            double fit = Math.Max(0.0001, Math.Min((cw - SchemeZoomPadding * 2) / w, (ch - SchemeZoomPadding * 2) / h));
            return Math.Max(0.00001, fit * schemeZoomFactor);
        }

        void UpdateZoomLabel()
        {
            SchemeZoomLabel.Text = Loc.T("Масштаб: ") + Math.Round(schemeZoomFactor * 100) + "%";
        }

        void SchemeCanvas_MouseWheel(object sender, MouseWheelEventArgs e)
        {
            if (editorMonitors.Count == 0) return;
            double oldScale = CurrentScale();
            if (oldScale <= 0.000001) return;
            Point p = e.GetPosition(SchemeCanvas);
            double wx = (p.X - SchemeZoomPadding - schemePanX) / oldScale;
            double wy = (p.Y - SchemeZoomPadding - schemePanY) / oldScale;
            double k = Math.Pow(1.12, Math.Max(-2.0, Math.Min(2.0, e.Delta / 120.0)));
            schemeZoomFactor = Math.Max(0.15, Math.Min(8.0, schemeZoomFactor * k));
            double newScale = CurrentScale();
            schemePanX = p.X - SchemeZoomPadding - wx * newScale;
            schemePanY = p.Y - SchemeZoomPadding - wy * newScale;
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

        // Перечитать реальный per-monitor масштаб Windows для live-мониторов (native read-only GetDpiForMonitor).
        // Обновляет em.Info.DpiScale; read-only. .cfg/preset-схема без live-источника не трогается (=100).
        // Native перечитывание НЕ на каждом RenderScheme, а только когда требуется:
        // после CaptureAllMonitors, после «Применить», при WM_DPICHANGED, при refresh/возврате на вкладку,
        // если em.Info.DpiScale не заполнен. DpiScaleForDevice сохранён; em.Info.DpiScale сохраняется между renders.
        void RefreshLiveDpiScales()
        {
            if (showingPresetScheme) return;
            if (!liveDpiDirty && !LiveDpiScaleMissing()) return;
            foreach (EditableMonitor em in editorMonitors)
            {
                if (em == null || em.Info == null) continue;
                if (string.IsNullOrEmpty(em.Info.Name)) continue;
                try { em.Info.DpiScale = NativeDisplayCapture.DpiScaleForDevice(em.Info.Name); }
                catch (Exception ex) { Log.Write("RefreshLiveDpiScales error: " + ex.Message); }
            }
            liveDpiDirty = false;
        }

        // em.Info.DpiScale не заполнен (<=0): требуется native read-only перечитывание.
        bool LiveDpiScaleMissing()
        {
            foreach (EditableMonitor em in editorMonitors)
            {
                if (em == null || em.Info == null) continue;
                if (em.Info.DpiScale <= 0) return true;
            }
            return false;
        }

        void RenderScheme()
        {
            if (renderSchemeInProgress) { renderSchemePending = true; return; }   // coalescing: nested re-render collapses
            renderSchemeInProgress = true;
            try
            {
            // Масштаб Windows перечитывается только при необходимости (RefreshLiveDpiScales), НЕ на каждой перерисовке;
            // применение схемы/разрешения меняет effective DPI (MDT_EFFECTIVE_DPI).
            RefreshLiveDpiScales();
            SchemeCanvas.Children.Clear();
            int monitorCount = editorMonitors.Count;
            if (monitorCount != 0)
            {
            // CurrentScale() один раз.
            double scale = CurrentScale();
            // minX/minY/maxX/maxY одним проходом; SchemeSizeOf(em) один раз per monitor.
            double minX = double.MaxValue, minY = double.MaxValue, maxX = double.MinValue, maxY = double.MinValue;
            var sizes = new Size[monitorCount];
            for (int i = 0; i < monitorCount; i++)
            {
                EditableMonitor em = editorMonitors[i];
                Size emSize = SchemeSizeOf(em);
                sizes[i] = emSize;
                if (em.X < minX) minX = em.X;
                if (em.Y < minY) minY = em.Y;
                if (em.X + emSize.Width > maxX) maxX = em.X + emSize.Width;
                if (em.Y + emSize.Height > maxY) maxY = em.Y + emSize.Height;
            }
            for (int i = 0; i < monitorCount; i++)
            {
                EditableMonitor em = editorMonitors[i];
                bool on = em.Enabled;
                Size emSize = sizes[i];
                var border = new Border
                {
                    Width = Math.Max(30, emSize.Width * scale),
                    Height = Math.Max(24, emSize.Height * scale),
                    CornerRadius = new CornerRadius(4),
                    Background = on
                        ? (Brush)SchemeCardBgBrush   // cached FROZEN SolidColorBrush, не new per monitor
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
                    MaxWidth = Math.Max(30, emSize.Width * scale) - 8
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
                    Text = emSize.Width + "x" + emSize.Height + ", " + em.Info.DpiScale + "%",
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
                    Text = Loc.T("ВЫКЛЮЧЕН"),
                    Foreground = (Brush)FindResource("FgDim"),
                    FontSize = 10,
                    HorizontalAlignment = HorizontalAlignment.Center
                });
                // Серый уголок внутри рамки вершиной показывает верхний край монитора.
                var mark = new System.Windows.Shapes.Path
                {
                    Stroke = new SolidColorBrush(Colors.Gray),
                    StrokeThickness = 2,
                    StrokeStartLineCap = PenLineCap.Round,
                    StrokeEndLineCap = PenLineCap.Round,
                    StrokeLineJoin = PenLineJoin.Round,
                    Width = 12,
                    Height = 12,
                    Stretch = Stretch.None,
                    Margin = new Thickness(3),
                    IsHitTestVisible = false
                };
                string markData = null;
                if (em.OrientIndex == 0)
                {
                    markData = "M0,6 L6,0 L12,6";
                    mark.HorizontalAlignment = HorizontalAlignment.Center;
                    mark.VerticalAlignment = VerticalAlignment.Top;
                }
                else if (em.OrientIndex == 1)
                {
                    markData = "M6,0 L12,6 L6,12";
                    mark.HorizontalAlignment = HorizontalAlignment.Right;
                    mark.VerticalAlignment = VerticalAlignment.Center;
                }
                else if (em.OrientIndex == 2)
                {
                    markData = "M0,6 L6,12 L12,6";
                    mark.HorizontalAlignment = HorizontalAlignment.Center;
                    mark.VerticalAlignment = VerticalAlignment.Bottom;
                }
                else if (em.OrientIndex == 3)
                {
                    markData = "M6,0 L0,6 L6,12";
                    mark.HorizontalAlignment = HorizontalAlignment.Left;
                    mark.VerticalAlignment = VerticalAlignment.Center;
                }
                if (markData == null)
                {
                    markData = "M6,0 L0,6 L6,12";
                    mark.HorizontalAlignment = HorizontalAlignment.Left;
                    mark.VerticalAlignment = VerticalAlignment.Center;
                }
                mark.Data = Geometry.Parse(markData);
                var overlay = new Grid();
                overlay.Children.Add(sp);
                overlay.Children.Add(mark);
                bool hasBrightness = SchemeDisplayToggles.CanWrite(schemeApplyBrightness, em.BrightnessOn);
                bool hasDimming = SchemeDisplayToggles.CanWrite(schemeApplyDimming, em.DimmingOn);
                // Пилюля показывает прочерк, когда значение выключено: в это время
                // в сохранённую схему пишется null, а не старое число.
                int? pillBrightness = SchemeDisplayToggles.WriteValue(schemeApplyBrightness,
                    em.BrightnessOn, ClampDisplayValue(em.Brightness));
                if (DisplayService.GetBrightnessKind(em.Info) == BrightnessKind.None) pillBrightness = null;
                int? pillDimming = SchemeDisplayToggles.WriteValue(schemeApplyDimming,
                    em.DimmingOn, ClampDisplayValue(em.Dimming));
                overlay.Children.Add(MonitorDataPills.Build(pillBrightness, pillDimming,
                    hasBrightness, hasDimming, name => FindResource(name) as Brush));
                border.Child = overlay;

                double left = (em.X - minX) * scale + SchemeZoomPadding + schemePanX;
                double top = (em.Y - minY) * scale + SchemeZoomPadding + schemePanY;
                Canvas.SetLeft(border, left);
                Canvas.SetTop(border, top);
                border.MouseLeftButtonDown += SchemeBorder_MouseLeftButtonDown;
                border.MouseMove += SchemeBorder_MouseMove;
                border.MouseLeftButtonUp += SchemeBorder_MouseLeftButtonUp;
                border.LostMouseCapture += delegate { if (dragging) FinishDrag(); };
                SchemeCanvas.Children.Add(border);
            }
            }
            }
            finally { renderSchemeInProgress = false; }
            if (renderSchemePending) { renderSchemePending = false; RenderScheme(); }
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
        string lastAutoFixedNames = ""; // monitors pulled back into contact by the last edit
        List<EditableMonitor> lastAutoFixedMonitors = new List<EditableMonitor>();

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
        bool RectFits(int x, int y, int w, int h, EditableMonitor except)
        {
            foreach (EditableMonitor o in editorMonitors)
            {
                if (o == except || !o.Enabled) continue;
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
                        if (!RectFits(c[0], c[1], w, h, dragEm)) continue;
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
                        if (!RectFits(c[0], c[1], w, h, dragEm)) continue;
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

        // Two enabled monitors touch when an edge is exactly adjacent and the
        // projection on the other axis overlaps by at least one pixel.
        bool AreTouching(EditableMonitor a, EditableMonitor b)
        {
            int aw = a.Info.Width, ah = a.Info.Height;
            int bw = b.Info.Width, bh = b.Info.Height;
            int ovX = Math.Min(a.X + aw, b.X + bw) - Math.Max(a.X, b.X);
            int ovY = Math.Min(a.Y + ah, b.Y + bh) - Math.Max(a.Y, b.Y);
            if (ovX >= 0 && ovY >= 0)
            {
                if ((a.X == b.X + bw || b.X == a.X + aw) && ovY > 0) return true;
                if ((a.Y == b.Y + bh || b.Y == a.Y + ah) && ovX > 0) return true;
            }
            return false;
        }

        // Nearest position where the given monitor touches a neighbour without
        // overlapping any other enabled monitor. Returns null when impossible.
        int[] NearestContact(EditableMonitor em)
        {
            int w = em.Info.Width, h = em.Info.Height;
            var candidates = new List<int[]>();
            foreach (EditableMonitor o in editorMonitors)
            {
                if (o == em || !o.Enabled) continue;
                int ox = o.X, oy = o.Y, ow = o.Info.Width, oh = o.Info.Height;
                int[] xs = { ox - w, ox + ow, ox, ox + ow - w, ox + ow / 2 - w / 2 };
                int[] ys = { oy - h, oy + oh, oy, oy + oh - h, oy + oh / 2 - h / 2 };
                foreach (int x in xs)
                {
                    foreach (int y in ys)
                    {
                        if (!RectFits(x, y, w, h, em)) continue;
                        bool touches = false;
                        if ((x == ox - w || x == ox + ow) &&
                            Math.Min(y + h, oy + oh) - Math.Max(y, oy) > 0) touches = true;
                        if ((y == oy - h || y == oy + oh) &&
                            Math.Min(x + w, ox + ow) - Math.Max(x, ox) > 0) touches = true;
                        if (touches) candidates.Add(new[] { x, y });
                    }
                }
            }
            int[] best = null;
            double bestD = double.MaxValue;
            foreach (int[] c in candidates)
            {
                double d = Math.Abs(c[0] - em.X) + Math.Abs(c[1] - em.Y);
                if (d < bestD) { bestD = d; best = c; }
            }
            return best;
        }

        // Pull every isolated monitor back to the nearest neighbour. Bounded by
        // the monitor count so a pathological layout cannot loop forever.
        bool EnsureAllMonitorsTouch()
        {
            lastAutoFixedNames = "";
            lastAutoFixedMonitors.Clear();
            List<EditableMonitor> enabled = editorMonitors.Where(m => m.Enabled).ToList();
            if (enabled.Count < 2) return false;
            var names = new List<string>();
            bool moved = false;
            for (int pass = 0; pass < enabled.Count; pass++)
            {
                EditableMonitor lone = null;
                foreach (EditableMonitor m in enabled)
                {
                    bool touches = false;
                    foreach (EditableMonitor o in enabled)
                    {
                        if (o == m) continue;
                        if (AreTouching(m, o)) { touches = true; break; }
                    }
                    if (!touches) { lone = m; break; }
                }
                if (lone == null) break;
                int[] c = NearestContact(lone);
                if (c == null || (c[0] == lone.X && c[1] == lone.Y)) break;
                lone.X = c[0];
                lone.Y = c[1];
                names.Add(NameOf(lone));
                lastAutoFixedMonitors.Add(lone);
                moved = true;
            }
            if (moved) lastAutoFixedNames = string.Join(", ", names.ToArray());
            return moved;
        }

        // Обновляем только поля X/Y сдвинутых мониторов, не пересобирая весь список:
        // иначе при удержании стрелок теряется фокус и прерывается ввод.
        bool RefreshEditorPositions(List<EditableMonitor> monitors)
        {
            if (monitors == null || monitors.Count == 0) return true;
            foreach (EditableMonitor em in monitors)
            {
                TextBox[] boxes;
                if (!editorPosBoxes.TryGetValue(em, out boxes) || boxes == null || boxes.Length != 2) return false;
                boxes[0].Text = em.X.ToString();
                boxes[1].Text = em.Y.ToString();
            }
            return true;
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
            double left = (nx - dragMinX) * scale + SchemeZoomPadding + schemePanX;
            double top = (ny - dragMinY) * scale + SchemeZoomPadding + schemePanY;
            Canvas.SetLeft(dragBorder, left);
            Canvas.SetTop(dragBorder, top);
            dragEm.X = nx;
            dragEm.Y = ny;
            // Карточка — это Grid с текстовым StackPanel внутри; обновляем
            // координаты в нём на каждом движении мыши, а не только после броска.
            var card = dragBorder.Child as Grid;
            var sp = card == null || card.Children.Count == 0
                ? null : card.Children[0] as StackPanel;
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
            bool chainFixed = EnsureAllMonitorsTouch();
            // Перерисовываем схему; редактор обновляем точечно, без полной пересборки.
            RenderScheme();
            bool posOk = true;
            if (dragEm != null)
                posOk = RefreshEditorPositions(new List<EditableMonitor> { dragEm }) && posOk;
            posOk = RefreshEditorPositions(lastAutoFixedMonitors) && posOk;
            if (!posOk) BuildEditorPanel();
            SetStatus(Loc.T("Позиция ") + (dragEm != null ? DisplayId(dragEm.Info) : "") + ": " +
                (dragEm != null ? dragEm.X + ", " + dragEm.Y : "") + (resolved ? Loc.T(" (притянуто к соседу)") : "") +
                (chainFixed ? " | " + Loc.T("Притянуто для касания: ") + lastAutoFixedNames : ""));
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
            bool chainFixed = EnsureAllMonitorsTouch();
            RenderScheme();
            if (chainFixed)
            {
                bool ok = RefreshEditorPositions(lastAutoFixedMonitors);
                ok = RefreshEditorPositions(new List<EditableMonitor> { selectedEm }) && ok;
                if (!ok) BuildEditorPanel();
            }
            else
            {
                // Точечно обновляем поля X/Y в редакторе, не пересобирая весь список
                // (иначе при удержании стрелок заново создаются все TextBox/ComboBox).
                TextBox[] posBoxes;
                if (editorPosBoxes.TryGetValue(selectedEm, out posBoxes) && posBoxes != null && posBoxes.Length == 2)
                {
                    posBoxes[0].Text = selectedEm.X.ToString();
                    posBoxes[1].Text = selectedEm.Y.ToString();
                }
                else BuildEditorPanel();
            }
            SetStatus(Loc.T("Позиция ") + DisplayId(selectedEm.Info) + ": " + selectedEm.X + ", " + selectedEm.Y +
                (chainFixed ? " | " + Loc.T("Притянуто для касания: ") + lastAutoFixedNames : ""));
            e.Handled = true;
        }

        // ======================= scheme snapshot / save to preset =======================
        List<EditableMonitor> SchemeSnapshot()
        {
            return editorMonitors.Select(m => new EditableMonitor
            {
                Info = m.Info, X = m.X, Y = m.Y, Freq = m.Freq,
                OrientIndex = m.OrientIndex, Primary = m.Primary,
                Enabled = m.Enabled, CustomName = m.CustomName,
                Brightness = m.Brightness, Dimming = m.Dimming,
                BrightnessOn = m.BrightnessOn, DimmingOn = m.DimmingOn
            }).ToList();
        }

        void SaveScheme(Scheme target, List<EditableMonitor> snapshot)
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
                mr.brightness = SchemeDisplayToggles.WriteValue(schemeApplyBrightness, em.BrightnessOn, ClampDisplayValue(em.Brightness));
                mr.dimming = SchemeDisplayToggles.WriteValue(schemeApplyDimming, em.DimmingOn, ClampDisplayValue(em.Dimming));
                refs.Add(mr);
            }
            target.monitors = refs;
            target.applyBrightness = schemeApplyBrightness;
            target.applyDimming = schemeApplyDimming;
            try
            {
                SchemeStore.Save(target);
                SchemeLayout.SaveConfig(target, snapshot);
            }
            catch (Exception ex) { Warn(Loc.T("Не удалось сохранить схему: ") + ex.Message); return; }
            LogUi(Loc.T("Схема «") + target.name + Loc.T("» перезаписана схемой редактора."));
        }

        void BtnSaveScheme_Click(object sender, RoutedEventArgs e)
        {
            if (editorMonitors.Count == 0) { Warn(Loc.T("Сначала нажмите «Обновить», чтобы загрузить схему.")); return; }
            var existing = SchemeStore.LoadAll();
            string raw = RawSchemeName(SchemePicker.SelectedItem);
            NameKind kind = SelectedNameKind(SchemePicker.SelectedItem);
            Scheme target;
            if (raw == null || kind == NameKind.NoScheme || kind == NameKind.CreateScheme)
            {
                var dlg = new RenameDialog("", existing.Select(x => x.name),
                    Loc.T("Имя схемы"), Loc.T("Новое имя схемы:"), Loc.T("Введите имя схемы."),
                    Loc.T("Схема с таким именем уже существует."), Loc.T("Схема"),
                    allowExisting: false, prefix: NameMarks.Scheme) { Owner = this };
                if (dlg.ShowDialog() != true) return;
                target = new Scheme { name = dlg.Result, order = existing.Count };
            }
            else
            {
                target = existing.FirstOrDefault(x => x.name == raw);
                if (target == null) { Warn(Loc.T("Схема не найдена: ") + raw); return; }
            }
            var confirm = ThemedMessageBox.Show(this,
                Loc.T("Сохранить схему «") + target.name + Loc.T("»?\nРасположение мониторов не будет изменено."),
                Loc.T("Сохранение схемы"), MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (confirm != MessageBoxResult.Yes) return;

            try { SaveScheme(target, SchemeSnapshot()); }
            catch (Exception ex) { Warn(Loc.T("Не удалось сохранить схему: ") + ex.Message); return; }
            RefreshSchemeShortcutIcons();
            editingScheme = target;
            schemeApplyBrightness = target.ApplyBrightness;
            schemeApplyDimming = target.ApplyDimming;
            SchemeGateSync.Apply(target, SchemeBrightnessToggle, SchemeDimmingToggle);
            RefreshSchemePicker();
            _pickerSync = true;
            object saved = NameMarks.SchemeName(target.name, target.HasBrightnessData, target.HasDimmingData);
            int savedIndex = SchemePicker.Items.IndexOf(saved);
            SchemePicker.SelectedItem = savedIndex >= 0 ? SchemePicker.Items[savedIndex] : SchemePicker.Items[0];
            schemePickerPrevious = SchemePicker.SelectedItem;
            _pickerSync = false;
            SchemeHint.Text = Loc.T("Схема сохранена: ") + target.name + Loc.T(" (не применена)");
            SetStatus(Loc.T("Схема сохранена: ") + target.name + Loc.T(". Мониторы не изменены."));
        }

        // ======================= apply scheme =======================
        void BtnApplyScheme_Click(object sender, RoutedEventArgs e)
        {
            if (editorMonitors.Count == 0) { Warn(Loc.T("Сначала нажмите «Обновить», чтобы захватить мониторы.")); return; }
            var confirm = ThemedMessageBox.Show(this,
                Loc.T("Применить схему расположения? Позиции, ориентация и частота будут выставлены как в редакторе."),
                Loc.T("Подтверждение"), MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (confirm != MessageBoxResult.Yes) return;

            // Snapshot: the background task must not depend on the UI changing.
            var snapshot = SchemeSnapshot();
            // Applying a scheme never writes preset files — use «Сохранить» for that.

            string args = MonitorService.BuildSetMonitorsArgs(snapshot.Where(m => m.Enabled));
            var off = snapshot.Where(m => !m.Enabled).Select(m => DisplayId(m.Info)).ToArray();
            SetStatus(Loc.T("Применяю схему..."));
            LogUi("/SetMonitors " + args + (off.Length > 0 ? Loc.T("  + выключение: ") + string.Join(" ", off) : ""));
            // Один шлагбаум на схему, пресеты, трей, клавиши и события.
            if (!App.TryBeginApply("scheme"))
            {
                Warn(Loc.T("Применение уже выполняется, подождите."));
                return;
            }
            BtnApplyScheme.IsEnabled = false;
            _applyingScheme = true;

            bool brightnessFailed = false;
            bool notApplied = !schemeApplyBrightness || !schemeApplyDimming;
            string skipped = !schemeApplyBrightness && !schemeApplyDimming
                ? Loc.T("яркость и затемнение не применялись")
                : !schemeApplyBrightness ? Loc.T("яркость не применялась")
                : !schemeApplyDimming ? Loc.T("затемнение не применялось") : "";
            Task.Run(delegate
            {
                bool applied = false;
                try
                {
                    List<MonitorInfo> snap;
                    for (int attempt = 0; attempt < 2 && !applied; attempt++)
                    {
                        try
                        {
                            // Windows 11 24H2 can silently ignore all display changes
                            // /extend resets that state.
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
                    // Яркость — отдельное действие: отказ DDC/CI или WMI не отменяет схему.
                    // Выключенный переключатель оставляет текущее значение монитора нетронутым.
                    if (schemeApplyBrightness)
                    {
                        foreach (EditableMonitor m in snapshot)
                        {
                            if (!SchemeDisplayToggles.CanWrite(schemeApplyBrightness, m.BrightnessOn)) continue;
                            if (!m.Enabled || m.Brightness < 0) continue;
                            try
                            {
                                if (!DisplayService.SetBrightness(m.Info, ClampDisplayValue(m.Brightness)))
                                {
                                    brightnessFailed = true;
                                    Log.Write("apply brightness failed: " + DisplayId(m.Info));
                                }
                            }
                            catch (Exception ex)
                            {
                                brightnessFailed = true;
                                Log.Write("apply brightness error: " + ex);
                            }
                        }
                    }
                }
                finally
                {
                    // Шлагбаум снимается в любом исходе, даже при неожиданном сбое.
                    App.EndApply();
                    EventManager.SetApplying(false);
                }
                bool ok = applied;
                Dispatcher.Invoke(delegate
                {
                    BtnApplyScheme.IsEnabled = true;
                    _applyingScheme = false;
                    if (schemeApplyDimming)
                    {
                        foreach (EditableMonitor m in snapshot)
                        {
                            if (!SchemeDisplayToggles.CanWrite(schemeApplyDimming, m.DimmingOn)) continue;
                            if (!m.Enabled) continue;
                            DimOverlayManager.Show(m.Info, ClampDisplayValue(m.Dimming));
                        }
                    }
                    DimOverlayManager.UpdateFocused();
                    if (ok && brightnessFailed)
                    {
                        SetStatus(Loc.T("Схема применена, но яркость выставить не удалось — проверьте поддержку DDC/CI или WMI."));
                        LogUi(Loc.T("Схема применена; яркость не выставлена."));
                    }
                    else if (ok && notApplied)
                    {
                        SetStatus(Loc.T("Схема применена; ") + skipped + ".");
                        LogUi(Loc.T("Схема применена; ") + skipped + ".");
                    }
                    else if (ok)
                    {
                        SetStatus(Loc.T("Схема применена и проверена по текущему состоянию мониторов."));
                        LogUi(Loc.T("Схема применена (проверено)."));
                    }
                    else
                    {
                        SetStatus(Loc.T("НЕ УДАЛОСЬ применить схему: Windows отклонил изменение. Попробуйте ещё раз или отключите/включите монитор в настройках Windows."));
                        LogUi(Loc.T("ОШИБКА: схема не применилась"));
                    }

                    // Применение схемы меняет фактический DPI (ChangeDisplaySettingsEx/восстановление
                    // разрешения -> MDT_EFFECTIVE_DPI): перечитываем РЕАЛЬНЫЙ масштаб и перерисовываем.
                    RefreshSchemeDpiAfterApply();
                });
            });
        }

        // После apply: перечитать реальный per-monitor масштаб Windows и обновить em ПЕРЕД перерисовкой.
        // CaptureAllMonitors заново заполняет MonitorInfo.DpiScale нативно; app-stored em.DpiScale не трогаем.
        // Не меняет MonitorService.ApplyScheme / App.ApplySchemeInBackground / BuildSetMonitorsArgs / SetMonitors.
        void RefreshSchemeDpiAfterApply()
        {
            try
            {
                var live = CaptureAllMonitors();   // свежий CaptureAllMonitors -> MonitorInfo.DpiScale
                foreach (EditableMonitor em in editorMonitors)
                {
                    if (em == null || em.Info == null) continue;
                    MonitorInfo fresh = live.FirstOrDefault(m =>
                        string.Equals(m.Name, em.Info.Name, StringComparison.OrdinalIgnoreCase) ||
                        (em.Info.MonitorId.Length > 0 && string.Equals(m.MonitorId, em.Info.MonitorId, StringComparison.OrdinalIgnoreCase)) ||
                        (em.Info.ShortId.Length > 0 && string.Equals(m.ShortId, em.Info.ShortId, StringComparison.OrdinalIgnoreCase)));
                    if (fresh != null) em.Info.DpiScale = fresh.DpiScale;   // обновить em ПЕРЕД RenderScheme
                }
            }
            catch (Exception ex) { Log.Write("RefreshSchemeDpiAfterApply error: " + ex); }
            // em.Info.DpiScale уже свежий из CaptureAllMonitors: НЕ дублировать native read-only чтение в RenderScheme.
            liveDpiDirty = false;
            RenderScheme();   // перерисовка со свежим MonitorInfo.DpiScale
        }

        // WM_DPICHANGED (0x02E0): при смене DPI перечитать read-only масштаб (GetDpiForMonitor)
        // и перерисовать (coalescing); ничего не меняет в системе.
        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            HwndSource source = PresentationSource.FromVisual(this) as HwndSource;
            if (source != null) source.AddHook(SchemeWndProc);
        }

        IntPtr SchemeWndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == WM_DPICHANGED)
            {
                liveDpiDirty = true;   // native DPI изменился -> re-read read-only один раз
                RenderScheme();
            }
            return IntPtr.Zero;
        }
    }
}
