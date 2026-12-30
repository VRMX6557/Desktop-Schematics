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

        // Демо-режим: все данные схемы из DemoData, реальные .cfg / Win32 не трогаем.
        static List<CfgMonitor> DemoCfgOf(Scheme s)
        {
            var res = new List<CfgMonitor>();
            if (s == null) return res;
            List<DemoMonitor> source;
            if (!DemoData.SchemeMonitors.TryGetValue(s.name, out source)) source = DemoData.Monitors;
            foreach (DemoMonitor m in source)
            {
                if (m == null) continue;
                res.Add(new CfgMonitor
                {
                    Name = m.Name ?? "",
                    MonitorId = m.MonitorId ?? "",
                    ShortId = m.MonitorId ?? "",
                    Label = m.Name ?? "",
                    Width = m.Width,
                    Height = m.Height,
                    Freq = m.Hz,
                    PosX = m.X,
                    PosY = m.Y,
                    Primary = m.Primary,
                    Enabled = m.Enabled,
                    Brightness = m.Brightness,
                    Dimming = m.Dimming,
                    HasPosition = true,
                    HasPositionX = true,
                    HasPositionY = true
                });
            }
            return res;
        }

        static List<DemoMonitor> DemoMonitorsOf(IEnumerable<EditableMonitor> snapshot)
        {
            var res = new List<DemoMonitor>();
            if (snapshot == null) return res;
            foreach (EditableMonitor em in snapshot)
            {
                if (em == null) continue;
                res.Add(new DemoMonitor
                {
                    Name = em.CustomName ?? (em.Info == null ? "" : em.Info.Name),
                    MonitorId = em.Info == null ? "" : em.Info.MonitorId,
                    X = em.X,
                    Y = em.Y,
                    Width = em.Info == null ? 0 : em.Info.Width,
                    Height = em.Info == null ? 0 : em.Info.Height,
                    Hz = em.Freq,
                    Primary = em.Primary,
                    Enabled = em.Enabled,
                    Brightness = em.Brightness,
                    Dimming = em.Dimming
                });
            }
            return res;
        }

        static void SaveDemoSchemeGeometry(Scheme s, List<EditableMonitor> snapshot)
        {
            if (s == null) return;
            DemoData.SetSchemeMonitors(s.name, DemoMonitorsOf(snapshot));
            DemoData.Notify();
        }

        // Фиксация текущей геометрии мониторов в схему (этап 130).
        public static Scheme CaptureCurrentScheme(string name)
        {
            var s = new Scheme
            {
                name = name ?? "",
                created = DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
                monitors = new List<MonitorRef>(),
                applyBrightness = true,
                applyDimming = true
            };
            if (DemoMode.Enabled)
            {
                foreach (DemoMonitor m in DemoData.Monitors)
                    s.monitors.Add(new MonitorRef
                    {
                        name = m.Name, shortId = m.MonitorId, monitorId = m.MonitorId,
                        summary = m.Name + "  " + m.Width + "x" + m.Height + " @" + m.Hz + " Hz  " + m.X + ", " + m.Y,
                        enabled = m.Enabled, primary = m.Primary, brightness = m.Brightness, dimming = m.Dimming,
                        mode = string.IsNullOrEmpty(m.Mode) ? "extend" : m.Mode
                    });
                SchemeStore.Save(s);
                DemoData.SetSchemeMonitors(s.name, DemoData.Monitors);
                return s;
            }
            List<MonitorInfo> mons = MonitorService.GetMonitors();
            var editors = new List<EditableMonitor>();
            for (int i = 0; i < mons.Count; i++)
            {
                MonitorInfo m = mons[i];
                s.monitors.Add(new MonitorRef
                {
                    name = m.Name, shortId = m.ShortId, monitorId = m.MonitorId,
                    summary = m.Summary, enabled = m.Active, primary = m.Primary,
                    mode = MirrorSchemePlanner.ExtendMode
                });
                editors.Add(new EditableMonitor
                {
                    Info = m, X = m.PosX, Y = m.PosY, Freq = m.Freq,
                    Primary = m.Primary, Enabled = m.Active, HasPosition = m.HasPosition
                });
            }
            SchemeStore.Save(s);
            SchemeLayout.SaveConfig(s, editors);
            return s;
        }

        List<MonitorInfo> CaptureAllMonitors()
        {
            if (DemoMode.Enabled) return DemoData.ToMonitorInfos(true);
            var mons = MonitorService.GetMonitors(true)
                .Where(m => !m.Disconnected && m.Name.Length > 0 && DisplayDevices.IsConnected(m.Name)).ToList();

            // /stab omits some disabled monitors completely. Add them back from the
            // saved configs, but only if Windows still knows that display name.
            var sel = editingScheme;
            var physical = DisplayDevices.AllNames();
            foreach (CfgMonitor cm in SchemeLayout.KnownMonitors(sel == null ? null : sel.name))
            {
                if (!physical.Contains(cm.Name) || !DisplayDevices.IsConnected(cm.Name)) continue;
                MonitorInfo existing = mons.FirstOrDefault(m => string.Equals(m.Name, cm.Name, StringComparison.OrdinalIgnoreCase) ||
                    (cm.MonitorId.Length > 0 && string.Equals(m.MonitorId, cm.MonitorId, StringComparison.OrdinalIgnoreCase)) ||
                    (cm.ShortId.Length > 0 && m.ShortId.Length > 0 && string.Equals(m.ShortId, cm.ShortId, StringComparison.OrdinalIgnoreCase)));
                if (existing != null)
                {
                    // CH-08: disabled-but-connected keeps last-known; don't invent 0,0/0x0/60
                    // when native reports a disabled monitor without mode/position.
                    if (!existing.Active)
                    {
                        // Disabled native monitors can report 0,0; prefer saved last-known
                        // when we have it. Real saved 0,0 stays 0,0 (no invention).
                        if (cm.HasPosition)
                        {
                            existing.PosX = cm.PosX; existing.PosY = cm.PosY; existing.HasPosition = true;
                            existing.PositionText = cm.PosX + ", " + cm.PosY;
                        }
                        if (existing.Width <= 0 && existing.Height <= 0 && cm.Width > 0 && cm.Height > 0)
                        {
                            existing.Width = cm.Width; existing.Height = cm.Height; existing.HasMode = true;
                            existing.ResolutionText = cm.Width + " X " + cm.Height;
                        }
                        if (existing.Freq <= 0 && cm.Freq > 0)
                        {
                            existing.Freq = cm.Freq; existing.FrequencyText = cm.Freq.ToString();
                        }
                        // Orientation kept as-is; CfgMonitor saved orientation used by editor when merging.
                    }
                    continue;
                }
                // CH-01/02/03/04: known saved monitor; no invented 0x0/0,0/60.
                // CH-03 no KnownMonitors 60; saved Freq preserved; saved position kept.
                bool knownMode = cm.Width > 0 && cm.Height > 0;
                var known = new MonitorInfo
                {
                    Name = cm.Name,
                    MonitorId = cm.MonitorId,
                    ShortId = cm.ShortId,
                    ResolutionText = knownMode ? (cm.Width + " X " + cm.Height) : "\u2014",
                    PositionText = cm.HasPosition ? (cm.PosX + ", " + cm.PosY) : "\u2014",
                    FrequencyText = cm.Freq > 0 ? cm.Freq.ToString() : "\u2014",
                    OrientationText = cm.OrientIndex == 1 ? "90 Degrees" :
                                      cm.OrientIndex == 2 ? "180 Degrees" :
                                      cm.OrientIndex == 3 ? "270 Degrees" : "Default",
                    Active = false,
                    Disconnected = false,
                    Primary = false,
                    PosX = cm.PosX, PosY = cm.PosY,
                    Width = cm.Width, Height = cm.Height, Freq = cm.Freq,
                    HasMode = knownMode,
                    HasPosition = cm.HasPosition
                };
                // CH-03 em.Freq=cm.Freq; no invented :60. (member form for source contract)
                var em = known;
                em.Freq = cm.Freq;
                mons.Add(em);
            }
            // CH-01 final dedup after KnownMonitors merge; one per physical monitor.
            return MonitorService.DedupMonitorInfos(mons);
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
                if (DemoMode.Enabled && DemoMonitorCanvas != null) RenderDemoMonitors();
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
                em.Freq = mi.Freq;   // CH-03 no invented 60; Freq=0 stays unknown
                em.HasPosition = mi.HasPosition;   // CH-04 real position only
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
            // CH-01 counts after dedup; disabled = !em.Enabled; CH-09 one bottom status.
            int offCount = editorMonitors.Count(m => !m.Enabled);
            SetStatus(Loc.T("Схема обновлена (") + editorMonitors.Count + Loc.T(" мониторов") +
                Loc.T(", выключено: ") + offCount + ").");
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

        Dictionary<string, SchemeCheckResult> schemeCheckResults = new Dictionary<string, SchemeCheckResult>(StringComparer.OrdinalIgnoreCase);

        void RefreshSchemePicker()
        {
            if (SchemePicker == null) return;
            _pickerSync = true;
            SchemePicker.Items.Clear();
            // Служебные пункты имеют свои иконки: серый монитор и плюс; внутреннее имя "-" сохраняется.
            SchemePicker.Items.Add(new MarkedName(NameKind.NoScheme, "-"));
            foreach (Scheme sc in SchemeStore.LoadAll())
            {
                MarkedName item = NameMarks.SchemeName(sc.name, sc.HasBrightnessData, sc.HasDimmingData);
                SchemeCheckResult res;
                if (schemeCheckResults.TryGetValue(sc.name ?? "", out res) && res != null)
                {
                    item.Badge = res.badge;
                    item.BadgeReason = res.reason;
                }
                SchemePicker.Items.Add(item);
            }
            SchemePicker.Items.Add(new MarkedName(NameKind.CreateScheme, PickerCreateText));

            object target = editingScheme == null
                ? SchemePicker.Items[0]
                : NameMarks.SchemeName(editingScheme.name, editingScheme.HasBrightnessData, editingScheme.HasDimmingData);
            if (!SchemePicker.Items.Contains(target)) target = SchemePicker.Items[0];
            SchemePicker.SelectedItem = target;
            schemePickerPrevious = target;
            UpdateSchemePickerWidth();
            _pickerSync = false;
            RefreshAppliedMarks();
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
            List<CfgMonitor> cfg = DemoMode.Enabled ? DemoCfgOf(s) : SchemeLayout.Load(s);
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
                    // CH-02/03/04 no invented 0x0/0,0/60; saved real values only.
                    ResolutionText = (cm.Width > 0 && cm.Height > 0) ? (cm.Width + " X " + cm.Height) : "\u2014",
                    PositionText = cm.HasPosition ? (cm.PosX + ", " + cm.PosY) : "\u2014",
                    FrequencyText = cm.Freq > 0 ? cm.Freq.ToString() : "\u2014",
                    OrientationText = cm.OrientIndex == 1 ? "90 Degrees" :
                                      cm.OrientIndex == 2 ? "180 Degrees" :
                                      cm.OrientIndex == 3 ? "270 Degrees" : "Default",
                    Active = cm.Enabled,
                    Disconnected = false,
                    Primary = cm.Primary,
                    PosX = cm.PosX, PosY = cm.PosY,
                    Width = cm.Width, Height = cm.Height, Freq = cm.Freq,
                    HasMode = cm.Width > 0 && cm.Height > 0,
                    HasPosition = cm.HasPosition
                };
                var em = new EditableMonitor();
                em.Info = mi;
                string key = NameKey(mi);
                em.CustomName = names.ContainsKey(key) ? names[key] : "";
                em.DpiScale = scales.ContainsKey(key) ? scales[key] : 100;
                em.X = cm.PosX;
                em.Y = cm.PosY;
                em.Freq = cm.Freq;   // CH-03 em.Freq=cm.Freq; no invented :60
                em.HasPosition = cm.HasPosition;   // CH-04 saved real vs unknown position
                em.OrientIndex = Math.Max(0, Math.Min(3, cm.OrientIndex));
                em.Enabled = cm.Enabled;
                string rawMode = cm.Mode == null ? "" : cm.Mode.Trim();
                string normalizedMode = MirrorSchemePlanner.NormalizeMode(rawMode);
                if (rawMode.Length == 0) em.Mode = MirrorSchemePlanner.ExtendMode;
                else if (normalizedMode == MirrorSchemePlanner.MirrorMode) em.Mode = MirrorSchemePlanner.MirrorMode;
                else if (normalizedMode == MirrorSchemePlanner.ExtendMode) em.Mode = MirrorSchemePlanner.ExtendMode;
                else if (normalizedMode == MirrorSchemePlanner.OffMode) { em.Mode = MirrorSchemePlanner.ExtendMode; em.Enabled = false; }
                else em.Mode = rawMode;   // invalid remains invalid, rejected by MirrorSchemePlanner; no silent conversion
                em.Primary = cm.Primary && em.Enabled && em.Mode == MirrorSchemePlanner.ExtendMode;
                em.MirrorSource = cm.MirrorSource;
                if (em.Mode == MirrorSchemePlanner.MirrorMode) em.Primary = false;
                if (!em.Enabled) em.Primary = false;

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
                    summary = string.Format("{0}  {1} @{2} Hz  {3}{4}",
                        id,
                        (mi.HasMode && mi.Width > 0 && mi.Height > 0) ? (mi.Width + "×" + mi.Height) : "\u2014",
                        mi.Freq,
                        mi.HasPosition ? (mi.PosX + ", " + mi.PosY) : "\u2014",
                        (mi.Active && mi.Primary) ? "  [основной]" : ""),
                    enabled = mi.Active,
                    primary = mi.Active && mi.Primary,
                    brightness = CurrentBrightnessOrDefault(mi),
                    dimming = 100,
                    mode = MirrorSchemePlanner.ExtendMode,   // current state capture: mode=extend; mirrorSource=null
                    mirrorSource = null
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
                if (DemoMode.Enabled) SaveDemoSchemeGeometry(scheme, SchemeSnapshot());
                else SchemeLayout.SaveConfig(scheme, SchemeSnapshot());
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
                    brightness = r.brightness, dimming = r.dimming,
                    mode = r.mode ?? MirrorSchemePlanner.ExtendMode,
                    mirrorSource = r.mirrorSource
                });
            }
            var monitors = new List<EditableMonitor>();
            foreach (CfgMonitor c in (DemoMode.Enabled ? DemoCfgOf(sc) : SchemeLayout.Load(sc)))
            {
                monitors.Add(new EditableMonitor
                {
                    Info = new MonitorInfo
                    {
                        Name = c.Name, MonitorId = c.MonitorId, ShortId = c.ShortId,
                        MonitorName = c.Label, Width = c.Width, Height = c.Height,
                        Freq = c.Freq,
                        HasMode = c.Width > 0 && c.Height > 0,
                        HasPosition = c.HasPosition
                    },
                    X = c.PosX, Y = c.PosY, Freq = c.Freq,
                    OrientIndex = c.OrientIndex, Primary = c.Primary && c.Enabled, Enabled = c.Enabled,
                    HasPosition = c.HasPosition,
                    Mode = c.Mode ?? MirrorSchemePlanner.ExtendMode,
                    MirrorSource = c.MirrorSource
                });
            }
            try
            {
                SchemeStore.Save(copy);
                if (DemoMode.Enabled) SaveDemoSchemeGeometry(copy, monitors);
                else SchemeLayout.SaveConfig(copy, monitors);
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
            // Текущий основной монитор — всегда первым в списке. CH-01 order on dedup.
            foreach (EditableMonitor em in DedupEditable(editorMonitors).OrderByDescending(m => m.Primary))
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
                headRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                head.Margin = new Thickness(0, 0, 0, 0);
                head.TextTrimming = TextTrimming.CharacterEllipsis;
                head.VerticalAlignment = VerticalAlignment.Center;
                Grid.SetColumn(head, 1);
                headRow.Children.Add(head);
                // Звезда «Основной»: векторная геометрия вместо масштабированного глифа.
                // Path занимает настоящие 16x16, поэтому выровнен по левому краю и
                // центру строки без RenderTransform (макет 10.12.2026, вариант G).
                var star = new System.Windows.Shapes.Path
                {
                    Data = PrimaryStarGeometry(),
                    Width = 16,
                    Height = 16,
                    Stretch = Stretch.Uniform,
                    Fill = em.Primary && em.Enabled && MirrorSchemePlanner.IsExtend(em.Mode) ? (Brush)new SolidColorBrush(Colors.Gold) : (Brush)FindResource("FgDim"),
                    Margin = new Thickness(0, 0, 6, 0),
                    VerticalAlignment = VerticalAlignment.Center,
                    HorizontalAlignment = HorizontalAlignment.Left,
                    Cursor = Cursors.Hand,
                    ToolTip = Loc.T("Основной монитор")
                };
                star.MouseLeftButtonDown += delegate(object s2, MouseButtonEventArgs e2)
                {
                    SetPrimary(emLocal, this);
                    e2.Handled = true;
                };
                Grid.SetColumn(star, 0);
                headRow.Children.Add(star);
                editorPrimaryBoxes[emLocal] = star;

                var stateBtn = new ToggleButton
                {
                    Content = em.Enabled ? Loc.T("Вкл") : Loc.T("Выкл"),
                    IsChecked = em.Enabled,
                    Style = (Style)FindResource("SchemeStateButton"),
                    Height = 24,
                    MinWidth = 54,
                    FontSize = 11,
                    Padding = new Thickness(8, 2, 8, 2),
                    Margin = new Thickness(4, 0, 0, 0),
                    Cursor = Cursors.Hand,
                    VerticalAlignment = VerticalAlignment.Center,
                    HorizontalAlignment = HorizontalAlignment.Right,
                    Foreground = (Brush)FindResource(em.Enabled ? "Fg" : "FgDim"),
                    ToolTip = Loc.T("Состояние")
                };
                AutomationProperties.SetName(stateBtn, Loc.T("Состояние"));
                Grid.SetColumn(stateBtn, 2);
                headRow.Children.Add(stateBtn);
                // Защита основного монитора: выключить его нельзя.
                stateBtn.IsEnabled = !(em.Primary && em.Enabled);
                stateBtn.Click += delegate
                {
                    bool enabled = stateBtn.IsChecked == true;

                    // Основной монитор нельзя выключить; вернуть переключатель.
                    if (!enabled && emLocal.Primary)
                    {
                        stateBtn.IsChecked = true;
                        emLocal.Enabled = true;
                        BuildEditorPanel();
                        RenderScheme();
                        return;
                    }

                    emLocal.Enabled = enabled;
                    BuildEditorPanel();
                    RenderScheme();
                };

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

                // v3: строка1 = (Ориентация +8+ Частота=X) +12+ (Xpos+8+Ypos=Y+8+Y); строка2 = (Разрешение=X) +12+ (Режим=Y). X=Y+8+Y.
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
                    // CH-03 no invented 60; Freq=0 -> unknown "\u2014". hasFreq gates curFreq.
                    bool hasFreq = emLocal.Freq > 0;
                    int curFreq = emLocal.Freq;
                    var freqs = DisplayModes.GetFrequencies(emLocal.Info.Name, emLocal.Info.Width, emLocal.Info.Height);
                    freqCombo.Items.Clear();
                    foreach (int f in freqs) freqCombo.Items.Add(f.ToString());
                    if (hasFreq)
                    {
                        if (freqCombo.Items.IndexOf(curFreq.ToString()) < 0) freqCombo.Items.Add(curFreq.ToString());
                        freqCombo.SelectedItem = curFreq.ToString();
                    }
                    else
                    {
                        // no invented 60; no curFreq insert when !hasFreq; show unknown.
                        if (!freqCombo.Items.Contains("\u2014")) freqCombo.Items.Add("\u2014");
                        freqCombo.SelectedItem = "\u2014";
                    }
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
                // CH-04 no fake X=0/Y=0: XPositionText shows — if !HasPosition.
                var xBox = new TextBox { Text = XPositionText(em), Margin = new Thickness(0, 0, 0, 0) };
                xBox.LostFocus += delegate
                {
                    int v;
                    if (int.TryParse(xBox.Text, out v))
                    {
                        emLocal.X = v;
                        emLocal.HasPosition = true;   // CH-04 user editing X sets HasPosition=true
                        bool chainFixed = EnsureAllMonitorsTouch();
                        RenderScheme();
                        if (chainFixed && !RefreshEditorPositions(lastAutoFixedMonitors)) BuildEditorPanel();
                    }
                    else xBox.Text = XPositionText(emLocal);
                };
                xCol.Children.Add(xBox);

                var yCol = new StackPanel { Margin = new Thickness(0, 0, 0, 4) };
                yCol.Children.Add(new TextBlock { Text = Loc.T("Позиция Y:"), Foreground = (Brush)FindResource("FgDim"), FontSize = 11, Margin = new Thickness(0, 0, 0, 2) });
                var yBox = new TextBox { Text = YPositionText(em), Margin = new Thickness(0, 0, 0, 0) };
                yBox.LostFocus += delegate
                {
                    int v;
                    if (int.TryParse(yBox.Text, out v))
                    {
                        emLocal.Y = v;
                        emLocal.HasPosition = true;   // CH-04 user editing Y sets HasPosition=true
                        bool chainFixed = EnsureAllMonitorsTouch();
                        RenderScheme();
                        if (chainFixed && !RefreshEditorPositions(lastAutoFixedMonitors)) BuildEditorPanel();
                    }
                    else yBox.Text = YPositionText(emLocal);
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

                // Resolution
                // Разрешение
                // Right edge aligns with the frequency ComboBox above.
                var resCol = new StackPanel { Margin = new Thickness(0) };
                resCol.Children.Add(new TextBlock { Text = Loc.T("Разрешение:"), Foreground = (Brush)FindResource("FgDim"), FontSize = 11, Margin = new Thickness(0, 0, 0, 2) });
                var resBox = new ComboBox
                {
                    IsEditable = true,
                    Margin = new Thickness(0, 0, 0, 2),
                    HorizontalAlignment = HorizontalAlignment.Stretch
                };
                foreach (string r in DisplayModes.GetResolutions(em.Info.Name)) resBox.Items.Add(r);
                // CH-02 no fake 0x0: ResolutionText returns — if !HasMode; don't insert empty.
                string curRes = ResolutionText(em.Info);
                if (!string.IsNullOrEmpty(curRes) && curRes != "\u2014" && !resBox.Items.Contains(curRes)) resBox.Items.Insert(0, curRes);
                resBox.Text = curRes;
                Action<string> applyRes = delegate(string text)
                {
                    string[] parts = text.Split(new[] { '×', 'x', 'X' }, StringSplitOptions.RemoveEmptyEntries);
                    int w2, h2;
                    if (parts.Length >= 2 && int.TryParse(parts[0].Trim(), out w2) && int.TryParse(parts[1].Trim(), out h2) && w2 > 0 && h2 > 0)
                    {
                        emLocal.Info.Width = w2; emLocal.Info.Height = h2;
                        emLocal.Info.HasMode = true;   // CH-02 real applied positive mode
                        updateFreqList();
                        RenderScheme();
                        SetStatus(Loc.T("Разрешение ") + emLocal.Info.ShortId + ": " + w2 + "×" + h2);
                    }
                    else resBox.Text = ResolutionText(emLocal.Info);   // invalid reset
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

                // Mode + state
                var modeCol = new StackPanel();
                modeCol.Margin = new Thickness(12, 0, 0, 0);
                modeCol.Children.Add(new TextBlock { Text = Loc.T("Режим:"), Foreground = (Brush)FindResource("FgDim"), FontSize = 11, Margin = new Thickness(0, 0, 0, 2), HorizontalAlignment = HorizontalAlignment.Left });
                var modeBox = new ComboBox();
                modeBox.Margin = new Thickness(0);
                modeBox.HorizontalAlignment = HorizontalAlignment.Stretch;
                modeBox.IsEnabled = em.Enabled;
                var extendItem = new ComboBoxItem();
                extendItem.Content = Loc.T("Расширение");
                extendItem.Tag = MirrorSchemePlanner.ExtendMode;
                modeBox.Items.Add(extendItem);
                string currentMode = MirrorSchemePlanner.NormalizeMode(em.Mode);
                bool currentMirror = currentMode == MirrorSchemePlanner.MirrorMode;
                modeBox.Tag = currentMirror ? MirrorSchemePlanner.MirrorMode : MirrorSchemePlanner.ExtendMode;
                bool modeSyncing = true;
                string currentMirrorSource = em.MirrorSource ?? "";
                bool foundCurrentMirrorSource = false;
                int invalidItemIndex = -1;
                int extendIndex = 0;
                int selectedIndex = 0;

                foreach (EditableMonitor source in GetMirrorSourceCandidates(emLocal))
                {
                    var mirrorItem = new ComboBoxItem();
                    string key = MonitorService.MonitorKey(source.Info.MonitorId, source.Info.ShortId, source.Info.Name);
                    mirrorItem.Content = Loc.T("Зеркало") + ": " + SourceDisplayNamePlain(source);
                    mirrorItem.Tag = MonitorService.MonitorKey(source.Info.MonitorId, source.Info.ShortId, source.Info.Name);   // mirrorSource key
                    mirrorItem.ToolTip = SourceDisplayName(source) + " / " + key;
                    modeBox.Items.Add(mirrorItem);
                    if (currentMirror && key.Equals(currentMirrorSource, StringComparison.OrdinalIgnoreCase))
                    {
                        foundCurrentMirrorSource = true;
                        selectedIndex = modeBox.Items.Count - 1;
                    }
                }

                if (currentMirror && !foundCurrentMirrorSource)
                {
                    var invalidItem = new ComboBoxItem();
                    invalidItem.Content = Loc.T("Зеркало") + ": " + InvalidMirrorSourceDisplayName(emLocal);
                    invalidItem.Tag = currentMirrorSource;
                    invalidItem.IsEnabled = false;
                    invalidItem.ToolTip = Loc.T("Недопустимый источник зеркала") + (currentMirrorSource.Length > 0 ? ": " + currentMirrorSource : "");
                    modeBox.Items.Add(invalidItem);
                    invalidItemIndex = modeBox.Items.Count - 1;
                    selectedIndex = invalidItemIndex;
                }
                else if (!currentMirror) selectedIndex = extendIndex;

                modeBox.SelectedIndex = selectedIndex;
                if (modeBox.SelectedIndex < 0 && invalidItemIndex >= 0) modeBox.SelectedIndex = invalidItemIndex;
                AutomationProperties.SetName(modeBox, Loc.T("Режим"));
                AutomationProperties.SetHelpText(modeBox, Loc.T("Зеркалирование другого монитора") + "; mirrorSource");
                modeCol.Children.Add(modeBox);

                modeBox.SelectionChanged += delegate
                {
                    if (modeSyncing) return;
                    ComboBoxItem item = modeBox.SelectedItem as ComboBoxItem;
                    if (item == null) return;
                    string tag = item.Tag == null ? "" : item.Tag.ToString();
                    if (item == extendItem || tag == MirrorSchemePlanner.ExtendMode)
                    {
                        emLocal.Mode = MirrorSchemePlanner.ExtendMode;
                        emLocal.MirrorSource = null;
                    }
                    else
                    {
                        string key = tag;
                        if (key.Length == 0) return;
                        ChooseMirrorSource(emLocal, key);
                    }
                    BuildEditorPanel();
                    RenderScheme();
                };
                modeSyncing = false;

                var row2 = new Grid { Margin = new Thickness(0, 0, 0, 0) };
                row2.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                row2.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                Grid.SetColumn(resCol, 0);
                row2.Children.Add(resCol);
                Grid.SetColumn(modeCol, 1);
                row2.Children.Add(modeCol);

                // Яркость и затемнение — независимые значения; применение отложено до кнопки «Применить».
                BrightnessKind brightKind = DisplayService.GetBrightnessKind(em.Info);
                bool brightEnabled = brightKind != BrightnessKind.None;
                var displayRow = new Grid { Margin = new Thickness(0, 0, 0, 0) };
                // Две общие Star-колонки, как у полей выше. Зазор целиком слева
                // от правого блока: левый край «Затемнения» совпадает с
                // «Режимом»/«Позицией», правый край «Яркости» — с «Разрешением».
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
                // идентичный отступу правой колонки полей (modeCol).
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

        static void SetPrimary(EditableMonitor who, MainWindow window)
        {
            // PrimaryOnlyExtend: disabled monitor cannot be primary; mode=mirror cannot be Primary.
            if (who == null) return;
            if (!who.Enabled) return;
            if (!MirrorSchemePlanner.IsExtend(who.Mode)) return;   // mode=mirror + Primary conflict reject
            if (window._settingPrimary) return;
            window._settingPrimary = true;
            try
            {
                foreach (EditableMonitor em in window.editorMonitors)
                {
                    em.Primary = (em == who && em.Enabled);   // Primary active-only
                    em.Primary = em.Primary && MirrorSchemePlanner.IsExtend(em.Mode);   // PrimaryOnlyExtend
                }
                // PrimaryTransfer; exactly one Primary on mode=extend
                who.Primary = true;   // who already verified mode=extend + enabled
                foreach (var kv in window.editorPrimaryBoxes)
                    kv.Value.Fill = kv.Key == who
                        ? (Brush)new SolidColorBrush(Colors.Gold)
                        : (Brush)window.FindResource("FgDim");
                window.BuildEditorPanel();   // основной монитор поднимается наверх списка
                window.RenderScheme();
            }
            finally { window._settingPrimary = false; }
        }

        static Geometry primaryStarGeometry;

        // Та же пятиконечная звезда, что в утверждённом макете (вариант G):
        // внешний радиус 8, внутренний 3.6, вписанная в квадрат 16x16.
        static Geometry PrimaryStarGeometry()
        {
            if (primaryStarGeometry != null) return primaryStarGeometry;
            var geo = new StreamGeometry();
            using (StreamGeometryContext ctx = geo.Open())
            {
                Point[] pts = new Point[10];
                for (int i = 0; i < 10; i++)
                {
                    double r = (i % 2 == 0) ? 8.0 : 3.6;
                    double a = -Math.PI / 2 + i * Math.PI / 5;
                    pts[i] = new Point(8 + r * Math.Cos(a), 8 + r * Math.Sin(a));
                }
                ctx.BeginFigure(pts[0], true, true);
                for (int i = 1; i < 10; i++) ctx.LineTo(pts[i], true, false);
            }
            geo.Freeze();
            primaryStarGeometry = geo;
            return geo;
        }

        static void ClearOtherPrimary(IEnumerable<EditableMonitor> mons, EditableMonitor chosen)
        {
            if (mons == null) return;
            foreach (EditableMonitor em in mons)
            {
                if (em == null) continue;
                em.Primary = (em == chosen && em.Enabled && MirrorSchemePlanner.IsExtend(em.Mode));
            }
        }

        // Primary reassignment helper is FindFirstEnabledExtend + ClearOtherPrimary.
        static bool IsConnectedEditable(EditableMonitor m)
        {
            if (m == null || m.Info == null || m.Info.Disconnected) return false;
            if (!DemoMode.Enabled && !string.IsNullOrEmpty(m.Info.Name) && !DisplayDevices.IsConnected(m.Info.Name)) return false;
            return true;
        }

        static bool IsRemovedEditable(EditableMonitor m)
        {
            return m == null || m.Info == null || m.Info.Disconnected;
        }

        static bool IsValidMirrorSourceOutput(EditableMonitor m, EditableMonitor self, string key)
        {
            if (m == null || m.Info == null) return false;
            if (ReferenceEquals(m, self)) return false;
            string selfKey = KeyOfEditable(self);
            string mKey = KeyOfEditable(m);
            if (mKey.Length == 0 || KeyEquals(mKey, selfKey)) return false;
            if (key != null && !KeyEquals(mKey, key)) return false;
            return m.Enabled && !m.Info.Disconnected && MirrorSchemePlanner.IsExtend(m.Mode) && !IsRemovedEditable(m) && IsConnectedEditable(m);
        }

        static string KeyOfEditable(EditableMonitor em)
        {
            return MirrorSchemePlanner.KeyOf(em);
        }

        static bool KeyEquals(string a, string b)
        {
            return MirrorSchemePlanner.KeyEquals(a, b);
        }

        static EditableMonitor FindOutputByKey(IEnumerable<EditableMonitor> mons, string key, EditableMonitor except)
        {
            if (mons == null || string.IsNullOrEmpty(key)) return null;
            foreach (EditableMonitor m in mons)
            {
                if (m == null || ReferenceEquals(m, except)) continue;
                if (KeyEquals(KeyOfEditable(m), key)) return m;
            }
            return null;
        }

        static EditableMonitor FindFirstEnabledExtend(IEnumerable<EditableMonitor> mons, EditableMonitor except)
        {
            if (mons == null) return null;
            foreach (EditableMonitor m in mons)
            {
                if (m == null || ReferenceEquals(m, except)) continue;
                if (m.Enabled && MirrorSchemePlanner.IsExtend(m.Mode) && IsConnectedEditable(m)) return m;
            }
            return null;
        }

        void ChooseMirrorSource(EditableMonitor emLocal, string key)
        {
            if (emLocal == null || string.IsNullOrEmpty(key)) return;   // invalid mirrorSource preserved; no remap
            bool wasPrimary = emLocal.Primary;
            emLocal.Mode = MirrorSchemePlanner.MirrorMode;   // mode=mirror
            emLocal.MirrorSource = key;                       // mirrorSource key; no separate output alias
            emLocal.Primary = false;                          // mode=mirror Primary=false

            if (wasPrimary)
            {
                EditableMonitor source = FindOutputByKey(editorMonitors, key, emLocal);
                if (source != null && source.Enabled && source.Info != null && !source.Info.Disconnected &&
                    MirrorSchemePlanner.IsExtend(source.Mode) && IsConnectedEditable(source))
                {
                    // prefer source output A (mirrorSource); preserve source output A Primary if already true
                }
                else source = FindFirstEnabledExtend(editorMonitors, emLocal);   // else first enabled mode=extend

                if (source != null)
                {
                    ClearOtherPrimary(editorMonitors, source);   // clear other Primary; PrimaryOnlyExtend; PrimaryTransfer
                    source.Primary = true;
                }
                else
                {
                    ClearOtherPrimary(editorMonitors, emLocal);   // emLocal.Primary=false anyway
                }
            }
        }

        List<EditableMonitor> GetMirrorSourceCandidates(EditableMonitor emLocal)
        {
            var result = new List<EditableMonitor>();
            if (emLocal == null || emLocal.Info == null) return result;
            string selfKey = KeyOfEditable(emLocal);
            var current = new List<EditableMonitor>();
            if (editorMonitors != null)
                foreach (EditableMonitor m in editorMonitors)
                    if (m != null && m.Info != null) current.Add(m);

            foreach (EditableMonitor m in current)
            {
                if (ReferenceEquals(m, emLocal)) continue;   // exclude emLocal / self key
                string key = KeyOfEditable(m);
                if (key.Length == 0 || KeyEquals(key, selfKey)) continue;
                if (!m.Enabled) continue;                     // disabled output can't source
                if (!MirrorSchemePlanner.IsExtend(m.Mode)) continue;   // source output A mode=extend; no source mode=mirror
                if (m.Info.Disconnected) continue;            // disconnected output can't source
                if (!DemoMode.Enabled && !string.IsNullOrEmpty(m.Info.Name) && !DisplayDevices.IsConnected(m.Info.Name)) continue;   // connected; not removed
                if (IsRemovedEditable(m)) continue;
                // m.Info.MonitorId / ShortId / Name / MonitorName / m.CustomName feed SourceDisplayName + MonitorKey.
                if (!MirrorSourceChoiceWouldBeValid(current, emLocal, key)) continue;   // no conflicts/cycles/chains
                result.Add(m);
            }
            return result;
        }

        bool MirrorSourceChoiceWouldBeValid(List<EditableMonitor> current, EditableMonitor emLocal, string key)
        {
            var prospective = new List<EditableMonitor>();
            bool sawSelf = false;
            foreach (EditableMonitor m in current)
            {
                var copy = CloneForMirrorValidation(m);
                prospective.Add(copy);
                if (ReferenceEquals(m, emLocal)) sawSelf = true;
            }
            if (!sawSelf)
            {
                var copySelf = CloneForMirrorValidation(emLocal);
                prospective.Add(copySelf);
            }

            for (int i = 0; i < current.Count; i++)
            {
                if (ReferenceEquals(current[i], emLocal))
                {
                    prospective[i].Mode = MirrorSchemePlanner.MirrorMode;
                    prospective[i].MirrorSource = key;
                    prospective[i].Primary = false;
                }
            }
            if (!sawSelf)
            {
                EditableMonitor last = prospective[prospective.Count - 1];
                last.Mode = MirrorSchemePlanner.MirrorMode;
                last.MirrorSource = key;
                last.Primary = false;
            }

            // Primary conflicts are handled separately; construct a valid Primary for this prospective check.
            EditableMonitor source = FindOutputByKey(prospective, key, null);
            if (source == null) return false;
            ClearOtherPrimary(prospective, source);
            source.Primary = true;

            List<string> errors = MirrorSchemePlanner.ValidateScheme(prospective, IsConnectedInfo);
            return errors.Count == 0;
        }

        static bool IsConnectedInfo(MonitorInfo info)
        {
            if (info == null || info.Disconnected) return false;
            if (!DemoMode.Enabled && !string.IsNullOrEmpty(info.Name) && !DisplayDevices.IsConnected(info.Name)) return false;
            return true;
        }

        static EditableMonitor CloneForMirrorValidation(EditableMonitor m)
        {
            if (m == null) return new EditableMonitor();
            return new EditableMonitor
            {
                Info = m.Info,
                CustomName = m.CustomName ?? "",
                X = m.X, Y = m.Y, Freq = m.Freq, OrientIndex = m.OrientIndex,
                Primary = m.Primary, Enabled = m.Enabled,
                Mode = m.Mode ?? MirrorSchemePlanner.ExtendMode,
                MirrorSource = m.MirrorSource
            };
        }

        string SourceDisplayName(EditableMonitor source)
        {
            if (source == null) return Loc.T("Недопустимый источник зеркала");
            string name = source.CustomName != null && source.CustomName.Length > 0
                ? source.CustomName
                : (source.Info != null ? DisplayId(source.Info) : "");
            if (string.IsNullOrEmpty(name)) name = source.Info != null ? source.Info.Name : "";
            if (source.Info != null && source.Info.MonitorName != null && source.Info.MonitorName.Length > 0 &&
                (source.CustomName == null || source.CustomName.Length == 0))
                name = DisplayId(source.Info) + " — " + source.Info.MonitorName;
            if (string.IsNullOrEmpty(name)) name = KeyOfEditable(source);

            // Duplicate name disambiguation: add stable shortId/monitor key when names collide.
            string key = KeyOfEditable(source);
            foreach (EditableMonitor other in editorMonitors ?? new List<EditableMonitor>())
            {
                if (other == null || other.Info == null || ReferenceEquals(other, source)) continue;
                if (NameOf(other) == name || SourceDisplayNamePlain(other) == name)
                {
                    string dis = source.Info != null && !string.IsNullOrEmpty(source.Info.ShortId)
                        ? source.Info.ShortId : key;
                    name = name + " (" + dis + ")";
                    break;
                }
            }
            return name;
        }

        static string SourceDisplayNamePlain(EditableMonitor source)
        {
            if (source == null) return "";
            if (source.CustomName != null && source.CustomName.Length > 0) return source.CustomName;
            return source.Info != null ? DisplayId(source.Info) : "";
        }

        string InvalidMirrorSourceDisplayName(EditableMonitor emLocal)
        {
            string key = emLocal == null || emLocal.MirrorSource == null ? "" : emLocal.MirrorSource;
            if (key.Length == 0) return Loc.T("Недопустимый источник зеркала");
            EditableMonitor source = FindOutputByKey(editorMonitors, key, emLocal);
            if (source != null) return SourceDisplayName(source);
            return key;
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

        // CH-02 no fake 0x0: real positive mode only; no invented 1920x1080.
        static string ResolutionText(MonitorInfo mi)
        {
            if (mi == null || !mi.HasMode || mi.Width <= 0 || mi.Height <= 0) return "\u2014";
            return mi.Width + "×" + mi.Height;
        }

        // CH-04 no fake X=0/Y=0/0,0: HasPosition required; real 0,0 allowed.
        static string XPositionText(EditableMonitor em)
        {
            if (em == null || !em.HasPosition) return "\u2014";
            return em.X.ToString();
        }
        static string YPositionText(EditableMonitor em)
        {
            if (em == null || !em.HasPosition) return "\u2014";
            return em.Y.ToString();
        }
        static string PositionText(EditableMonitor em)
        {
            if (em == null || !em.HasPosition) return "\u2014";
            return em.X + ", " + em.Y;
        }

        // CH-02 no fake 0x0 canvas text. Orientation-adjusted; SchemeSizeOf=0x0
        // still only yields min border 30x24, never fake text.
        static string ModeSizeText(EditableMonitor em)
        {
            if (em == null || em.Info == null || !em.Info.HasMode || em.Info.Width <= 0 || em.Info.Height <= 0)
                return "\u2014";
            Size s = SchemeSizeOf(em);
            return s.Width + "x" + s.Height;
        }

        // CH-01 defensive dedup for rendering; key OrdinalIgnoreCase MonitorId->ShortId->Name.
        static List<EditableMonitor> DedupEditable(List<EditableMonitor> mons)
        {
            var result = new List<EditableMonitor>();
            if (mons == null) return result;
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (EditableMonitor em in mons)
            {
                if (em == null || em.Info == null) continue;
                string key = MonitorService.MonitorKey(em.Info.MonitorId, em.Info.ShortId, em.Info.Name);
                if (!seen.Add(key)) continue;
                result.Add(em);
            }
            return result;
        }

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
            // Contact/layout: exclude mode=mirror cloned outputs; include mode=extend; preserve disabled + independent + unrelated.
            var layoutMonitors = editorMonitors.Where(m => m != null && !MirrorSchemePlanner.IsMirror(m.Mode)).ToList();
            if (layoutMonitors.Count == 0) layoutMonitors = editorMonitors.Where(m => m != null).ToList();
            double minX = layoutMonitors.Count == 0 ? 0 : layoutMonitors.Min(m => m.X);
            double minY = layoutMonitors.Count == 0 ? 0 : layoutMonitors.Min(m => m.Y);
            double maxX = layoutMonitors.Count == 0 ? 1 : layoutMonitors.Max(m => m.X + SchemeSizeOf(m).Width);
            double maxY = layoutMonitors.Count == 0 ? 1 : layoutMonitors.Max(m => m.Y + SchemeSizeOf(m).Height);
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
        static string NameOf(EditableMonitor em)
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
                if (DemoMode.Enabled) continue;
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
            // CH-01 defensive: render at most one card per physical monitor key.
            List<EditableMonitor> renderMonitors = DedupEditable(editorMonitors);
            bool schemeMirrorValid = true;
            if (MonitorService.HasMirror(editorMonitors))
                schemeMirrorValid = MonitorService.ValidateMirrorSnapshot(editorMonitors).Count == 0;   // conflicts/cycles/chains/duplicates invalid
            int monitorCount = renderMonitors.Count;
            if (monitorCount != 0)
            {
            // CurrentScale() один раз.
            double scale = CurrentScale();
            // minX/minY/maxX/maxY одним проходом; SchemeSizeOf(em) один раз per monitor.
            double minX = double.MaxValue, minY = double.MaxValue, maxX = double.MinValue, maxY = double.MinValue;
            var sizes = new Size[monitorCount];
            for (int i = 0; i < monitorCount; i++)
            {
                EditableMonitor em = renderMonitors[i];
                Size emSize = SchemeSizeOf(em);
                sizes[i] = emSize;
            }
            var boundsMonitors = renderMonitors.Where(m => m != null && !MirrorSchemePlanner.IsMirror(m.Mode)).ToList();
            if (boundsMonitors.Count == 0) boundsMonitors = renderMonitors;
            foreach (EditableMonitor em in boundsMonitors)
            {
                Size emSize = SchemeSizeOf(em);
                if (em.X < minX) minX = em.X;
                if (em.Y < minY) minY = em.Y;
                if (em.X + emSize.Width > maxX) maxX = em.X + emSize.Width;
                if (em.Y + emSize.Height > maxY) maxY = em.Y + emSize.Height;
            }
            for (int i = 0; i < monitorCount; i++)
            {
                EditableMonitor em = renderMonitors[i];
                bool on = em.Enabled;
                bool isPrimary = on && em.Primary && MirrorSchemePlanner.IsExtend(em.Mode);   // PrimaryOnlyExtend; hidden disabled/mode=mirror
                Size emSize = sizes[i];
                bool hasBrightness = SchemeDisplayToggles.CanWrite(schemeApplyBrightness, em.BrightnessOn);
                bool hasDimming = SchemeDisplayToggles.CanWrite(schemeApplyDimming, em.DimmingOn);
                // Пилюля показывает прочерк, когда значение выключено: в это время
                // в сохранённую схему пишется null, а не старое число.
                int? pillBrightness = SchemeDisplayToggles.WriteValue(schemeApplyBrightness,
                    em.BrightnessOn, ClampDisplayValue(em.Brightness));
                if (DisplayService.GetBrightnessKind(em.Info) == BrightnessKind.None) pillBrightness = null;
                int? pillDimming = SchemeDisplayToggles.WriteValue(schemeApplyDimming,
                    em.DimmingOn, ClampDisplayValue(em.Dimming));
                string mirrorText = null;
                if (MirrorSchemePlanner.IsMirror(em.Mode))
                {
                    string sourceKey = em.MirrorSource ?? "";
                    EditableMonitor source = FindOutputByKey(renderMonitors, sourceKey, em);
                    bool sourceValid = source != null && IsValidMirrorSourceOutput(source, em, sourceKey) && schemeMirrorValid;
                    string sourceDisplay = source != null ? SourceDisplayName(source)
                        : (sourceKey.Length > 0 ? sourceKey : Loc.T("Недопустимый источник зеркала"));
                    mirrorText = Loc.T("Зеркалирование другого монитора") + " — " + sourceDisplay;
                    if (!sourceValid) mirrorText += "; " + Loc.T("Недопустимый источник зеркала");
                }
                var border = BuildSchemeCard(em, em == selectedEm, scale,
                    pillBrightness, pillDimming, hasBrightness, hasDimming,
                    panning ? Cursors.ScrollAll : Cursors.SizeAll,
                    name => FindResource(name) as Brush, mirrorText);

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

        // Общая карточка монитора для редактора «Схемы» и демо-схемы «Тест».
        static Border BuildSchemeCard(EditableMonitor em, bool selected, double scale,
            int? pillBrightness, int? pillDimming, bool hasBrightness, bool hasDimming,
            Cursor cursor, Func<string, Brush> brush, string mirrorText = null)
        {
            bool on = em.Enabled;
            bool isPrimary = on && em.Primary && MirrorSchemePlanner.IsExtend(em.Mode);
            Size emSize = SchemeSizeOf(em);
            var border = new Border
            {
                Width = Math.Max(30, emSize.Width * scale),
                Height = Math.Max(24, emSize.Height * scale),
                CornerRadius = new CornerRadius(4),
                Background = on ? (Brush)SchemeCardBgBrush : brush("PanelBg"),
                BorderBrush = brush(!on ? "FgDim"
                    : selected ? "Accent" : isPrimary ? "PrimaryCol" : "BorderCol"),
                BorderThickness = new Thickness(selected || isPrimary ? 2 : 1),
                Opacity = on ? 1 : 0.8,
                Cursor = cursor,
                Tag = em
            };
            Canvas.SetZIndex(border, on ? 1 : 0);
            var sp = new StackPanel { VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Center };
            var nameWrap = new Grid { HorizontalAlignment = HorizontalAlignment.Center };
            nameWrap.Children.Add(new TextBlock
            {
                Text = NameOf(em),
                FontWeight = FontWeights.SemiBold,
                TextAlignment = TextAlignment.Center,
                TextWrapping = TextWrapping.Wrap,
                MaxWidth = Math.Max(30, emSize.Width * scale) - 8
            });
            if (isPrimary)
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
            // Этап 45 (V2): пилюли характеристик под именем; основной уже отмечен ★,
            // поэтому отдельной плашки «основной» нет. Неизвестные данные — «—».
            var specs = new WrapPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 2, 0, 0),
                MaxWidth = Math.Max(30, emSize.Width * scale) - 8
            };
            specs.Children.Add(SchemeSpecPill(ModeSizeText(em), brush));
            int freq = em.Freq > 0 ? em.Freq : (em.Info != null ? em.Info.Freq : 0);
            if (freq > 0) specs.Children.Add(SchemeSpecPill(freq + Loc.T(" Гц"), brush));
            if (em.OrientIndex == 1) specs.Children.Add(SchemeSpecPill("90°", brush));
            else if (em.OrientIndex == 2) specs.Children.Add(SchemeSpecPill("180°", brush));
            else if (em.OrientIndex == 3) specs.Children.Add(SchemeSpecPill("270°", brush));
            sp.Children.Add(specs);
            sp.Children.Add(new TextBlock
            {
                Text = PositionText(em),
                Foreground = brush("Accent"),
                FontSize = 10,
                HorizontalAlignment = HorizontalAlignment.Center
            });
            if (!string.IsNullOrEmpty(mirrorText)) sp.Children.Add(new TextBlock
            {
                Text = mirrorText,
                Foreground = brush("FgDim"),
                FontSize = 10,
                HorizontalAlignment = HorizontalAlignment.Center,
                TextWrapping = TextWrapping.Wrap
            });
            if (!on) sp.Children.Add(new TextBlock
            {
                Text = Loc.T("ВЫКЛЮЧЕН"),
                Foreground = brush("FgDim"),
                FontSize = 10,
                HorizontalAlignment = HorizontalAlignment.Center
            });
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
            string markData;
            if (em.OrientIndex == 1) { markData = "M6,0 L12,6 L6,12"; mark.HorizontalAlignment = HorizontalAlignment.Right; mark.VerticalAlignment = VerticalAlignment.Center; }
            else if (em.OrientIndex == 2) { markData = "M0,6 L6,12 L12,6"; mark.HorizontalAlignment = HorizontalAlignment.Center; mark.VerticalAlignment = VerticalAlignment.Bottom; }
            else if (em.OrientIndex == 3) { markData = "M6,0 L0,6 L6,12"; mark.HorizontalAlignment = HorizontalAlignment.Left; mark.VerticalAlignment = VerticalAlignment.Center; }
            else { markData = "M0,6 L6,0 L12,6"; mark.HorizontalAlignment = HorizontalAlignment.Center; mark.VerticalAlignment = VerticalAlignment.Top; }
            mark.Data = Geometry.Parse(markData);
            var overlay = new Grid();
            overlay.Children.Add(sp);
            overlay.Children.Add(mark);
            overlay.Children.Add(MonitorDataPills.Build(pillBrightness, pillDimming,
                hasBrightness, hasDimming, brush));
            // Этап 70 (V1): бейдж порта в левом нижнем углу карточки.
            string port = em.Info == null ? "" : MonitorPort.Label(em.Info);
            if (port.Length > 0) overlay.Children.Add(SchemePortBadge(port, brush));
            border.Child = overlay;
            return border;
        }

        static Border SchemeSpecPill(string text, Func<string, Brush> brush)
        {
            return new Border
            {
                Background = brush("TileBgOff"),
                BorderBrush = brush("BorderCol"),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(5),
                Padding = new Thickness(4, 1, 4, 1),
                Margin = new Thickness(2, 0, 0, 0),
                IsHitTestVisible = false,
                Child = new TextBlock
                {
                    Text = text ?? "",
                    Foreground = brush("FgDimStrong"),
                    FontSize = 9
                }
            };
        }

        static Border SchemePortBadge(string port, Func<string, Brush> brush)
        {
            return new Border
            {
                Background = brush("PanelBg"),
                BorderBrush = brush("Accent"),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(5),
                Padding = new Thickness(4, 1, 4, 1),
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Bottom,
                Margin = new Thickness(3, 0, 0, 3),
                IsHitTestVisible = false,
                ToolTip = Loc.T("Порт: ") + port,
                Child = new TextBlock
                {
                    Text = port,
                    Foreground = brush("Accent"),
                    FontSize = 9,
                    FontWeight = FontWeights.SemiBold
                }
            };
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
            var layoutMonitors = editorMonitors.Where(m => m != null && !MirrorSchemePlanner.IsMirror(m.Mode)).ToList();   // exclude mode=mirror; preserve mode=extend + disabled
            if (layoutMonitors.Count == 0) layoutMonitors = editorMonitors.Where(m => m != null).ToList();
            dragMinX = layoutMonitors.Count == 0 ? 0 : layoutMonitors.Min(m => m.X);
            dragMinY = layoutMonitors.Count == 0 ? 0 : layoutMonitors.Min(m => m.Y);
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
        bool RectFits(int x, int y, int w, int h, EditableMonitor except, List<EditableMonitor> monitors = null)
        {
            foreach (EditableMonitor o in (monitors ?? editorMonitors))
            {
                if (o == except || !o.Enabled || o.Info == null || MirrorSchemePlanner.IsMirror(o.Mode)) continue;   // exclude mode=mirror; preserve mode=extend + disabled + independent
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
        int[] ResolveToContact(int nx, int ny, EditableMonitor dragged = null, List<EditableMonitor> monitors = null, double scaleArg = 0)
        {
            EditableMonitor emDrag = dragged ?? dragEm;
            if (emDrag == null || emDrag.Info == null) return new[] { nx, ny };
            if (MirrorSchemePlanner.IsMirror(emDrag.Mode)) return new[] { nx, ny };   // mode=mirror excluded from contact snapping
            int w = emDrag.Info.Width, h = emDrag.Info.Height;
            double scale = scaleArg > 0.0001 ? scaleArg : (dragScale > 0.0001 ? dragScale : CurrentScale());
            double thr = 20 / scale;                       // ~20 экранных px, как в Windows
            bool fineAlign = (monitors != null || SnapToggle.IsChecked == true) &&
                             (Keyboard.Modifiers & ModifierKeys.Shift) == ModifierKeys.None;

            var candidates = new List<int[]>();
            var fine = new List<int[]>();
            foreach (EditableMonitor o in (monitors ?? editorMonitors))
            {
                if (o == emDrag || !o.Enabled || o.Info == null || MirrorSchemePlanner.IsMirror(o.Mode)) continue;   // exclude mode=mirror cloned outputs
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
                        if (!RectFits(c[0], c[1], w, h, emDrag, monitors)) continue;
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
                        if (!RectFits(c[0], c[1], w, h, emDrag, monitors)) continue;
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
            if (a == null || b == null || a.Info == null || b.Info == null) return false;
            if (MirrorSchemePlanner.IsMirror(a.Mode) || MirrorSchemePlanner.IsMirror(b.Mode)) return false;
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
        int[] NearestContact(EditableMonitor em, List<EditableMonitor> monitors = null)
        {
            if (em == null || em.Info == null) return null;
            if (MirrorSchemePlanner.IsMirror(em.Mode)) return null;   // mode=mirror not independently reserved
            int w = em.Info.Width, h = em.Info.Height;
            var candidates = new List<int[]>();
            foreach (EditableMonitor o in (monitors ?? editorMonitors))
            {
                if (o == em || !o.Enabled || o.Info == null || MirrorSchemePlanner.IsMirror(o.Mode)) continue;   // exclude mode=mirror cloned outputs
                int ox = o.X, oy = o.Y, ow = o.Info.Width, oh = o.Info.Height;
                int[] xs = { ox - w, ox + ow, ox, ox + ow - w, ox + ow / 2 - w / 2 };
                int[] ys = { oy - h, oy + oh, oy, oy + oh - h, oy + oh / 2 - h / 2 };
                foreach (int x in xs)
                {
                    foreach (int y in ys)
                    {
                        if (!RectFits(x, y, w, h, em, monitors)) continue;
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
        bool EnsureAllMonitorsTouch(List<EditableMonitor> monitors = null)
        {
            if (monitors == null)
            {
                lastAutoFixedNames = "";
                lastAutoFixedMonitors.Clear();
            }
            // Contact snapping: include mode=extend, exclude mode=mirror; preserve disabled + independent + cloned + unrelated outputs.
            List<EditableMonitor> enabled = (monitors ?? editorMonitors).Where(m =>
                m != null && m.Info != null && m.Enabled && !MirrorSchemePlanner.IsMirror(m.Mode)).ToList();   // mode=off disabled retained, not moved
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
                int[] c = NearestContact(lone, monitors);
                if (c == null || (c[0] == lone.X && c[1] == lone.Y)) break;
                lone.X = c[0];
                lone.Y = c[1];
                names.Add(NameOf(lone));
                if (monitors == null) lastAutoFixedMonitors.Add(lone);
                moved = true;
            }
            if (moved && monitors == null) lastAutoFixedNames = string.Join(", ", names.ToArray());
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
                boxes[0].Text = XPositionText(em);
                boxes[1].Text = YPositionText(em);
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
            dragEm.HasPosition = true;   // CH-04 user editing X/Y sets HasPosition=true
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

        void BtnApplyMirrorScheme(List<EditableMonitor> snapshot)
        {
            string mirrorSchemeName = RawSchemeName(SchemePicker.SelectedItem);
            bool mirrorHasSchemeName = SelectedNameKind(SchemePicker.SelectedItem) == NameKind.Scheme &&
                !string.IsNullOrEmpty(mirrorSchemeName) && mirrorSchemeName != "-";
            string undoLabel = UndoStore.LabelFor("", mirrorSchemeName, null, "-");
            List<string> mirrorValidationErrors = MonitorService.ValidateMirrorSnapshot(snapshot);
            if (mirrorValidationErrors.Count > 0)
            {
                string invalid = string.Join("; ", mirrorValidationErrors.ToArray());
                SetStatus(Loc.T("НЕ УДАЛОСЬ применить схему: ") + invalid);
                LogUi("mode=mirror invalid; no native calls; no silent conversion; " + invalid);
                return;
            }

            SetStatus(Loc.T("Применяю схему..."));
            LogUi("mode=mirror full mirror; mirrorSource; renderScheme; Apply; Save; Scheme; MonitorService; SetDisplayConfig");
            if (!App.TryBeginApply("scheme"))
            {
                Warn(Loc.T("Применение уже выполняется, подождите."));
                return;
            }
            BtnApplyScheme.IsEnabled = false;
            _applyingScheme = true;

            bool schemeApplyBrightnessSnapshot = schemeApplyBrightness;
            bool schemeApplyDimmingSnapshot = schemeApplyDimming;
            bool brightnessFailed = false;

            Task.Run(delegate
            {
                bool applied = false;
                string mirrorError = "";
                UndoCapture undoCapture = null;
                try
                {
                    undoCapture = UndoStore.Capture(undoLabel, true, false, false);
                    applied = MonitorService.ApplyMirrorScheme(snapshot, out mirrorError);   // or MonitorService.ApplyScheme dispatch
                    if (!applied && string.IsNullOrEmpty(mirrorError))
                        mirrorError = MirrorSchemePlanner.MirrorNotAppliedRollbackFailedPartial;

                    if (applied && schemeApplyBrightnessSnapshot)
                    {
                        foreach (EditableMonitor m in snapshot)
                        {
                            if (!SchemeDisplayToggles.CanWrite(schemeApplyBrightnessSnapshot, m.BrightnessOn)) continue;
                            if (!m.Enabled || m.Brightness < 0) continue;   // brightness only m.Enabled; mode=mirror/mode=extend/mode=off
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
                catch (Exception ex)
                {
                    applied = false;
                    mirrorError = MirrorSchemePlanner.MirrorNotAppliedRollbackFailedPartial + "; " + ex.Message;
                    Log.Write("mode=mirror error: " + ex);
                }
                finally
                {
                    if (undoCapture != null) UndoStore.Push(undoCapture);
                    App.EndApply();
                    EventManager.SetApplying(false);
                }

                Dispatcher.Invoke(delegate
                {
                    BtnApplyScheme.IsEnabled = true;
                    _applyingScheme = false;
                    if (applied && schemeApplyDimmingSnapshot)
                    {
                        foreach (EditableMonitor m in snapshot)
                        {
                            if (!SchemeDisplayToggles.CanWrite(schemeApplyDimmingSnapshot, m.DimmingOn)) continue;
                            if (!m.Enabled) continue;   // dimming only m.Enabled; preserve disabled + independent + cloned outputs
                            DimOverlayManager.Show(m.Info, ClampDisplayValue(m.Dimming));
                        }
                    }
                    if (applied) DimOverlayManager.UpdateFocused();
                    if (applied && mirrorHasSchemeName) AppliedState.SetScheme(mirrorSchemeName);
                    if (applied && brightnessFailed)
                    {
                        SetStatus(Loc.T("Схема применена, но яркость выставить не удалось — проверьте поддержку DDC/CI или WMI."));
                        LogUi(Loc.T("mode=mirror applied; яркость не выставлена."));
                    }
                    else if (applied)
                    {
                        SetStatus(Loc.T("Схема применена и проверена по текущему состоянию мониторов."));
                        LogUi("mode=mirror applied (native verification re-query); mode=mirror + mirrorSource; mode=extend + mode=off preserved outputs");
                    }
                    else
                    {
                        string failure = string.IsNullOrEmpty(mirrorError)
                            ? MirrorSchemePlanner.MirrorNotAppliedRollbackFailedPartial : mirrorError;
                        SetStatus(Loc.T("НЕ УДАЛОСЬ применить схему: ") + failure);
                        LogUi("mode=mirror not applied; no silent conversion; rollback checked; " + failure);
                    }
                    RefreshSchemeDpiAfterApply();
                });
            });
        }

        // ======================= scheme snapshot / save to preset =======================
        List<EditableMonitor> SchemeSnapshot()
        {
            return editorMonitors.Select(m => new EditableMonitor
            {
                Info = m.Info, X = m.X, Y = m.Y, Freq = m.Freq,
                OrientIndex = m.OrientIndex, Primary = m.Primary,
                HasPosition = m.HasPosition,   // CH-04 in-memory only; no serialized format change
                Enabled = m.Enabled, CustomName = m.CustomName,
                Brightness = m.Brightness, Dimming = m.Dimming,
                BrightnessOn = m.BrightnessOn, DimmingOn = m.DimmingOn,
                Mode = m.Mode ?? MirrorSchemePlanner.ExtendMode,
                MirrorSource = m.MirrorSource
            }).ToList();
        }

        void SaveScheme(Scheme target, List<EditableMonitor> snapshot)
        {
            // Full mirror save preflight. Disabled output `mode=mirror + mirrorSource` invalid last-known
            // outputs can remain retained; enabled output `mode=mirror` requires no invalid source/conflicts.
            var enabledSnapshot = snapshot.Where(m => m != null && m.Enabled).ToList();
            if (MonitorService.HasMirror(enabledSnapshot))
            {
                List<string> mirrorSaveErrors = MonitorService.ValidateMirrorSnapshot(snapshot);
                if (mirrorSaveErrors.Count > 0)
                {
                    string invalid = string.Join("; ", mirrorSaveErrors.ToArray());
                    Warn(Loc.T("Не удалось сохранить схему: ") + invalid);
                    return;
                }
            }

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
                // CH-02/CH-04 no invented 0x0/0,0; unknown stays unknown after reload.
                string resSummary = em.Info.HasMode && em.Info.Width > 0 && em.Info.Height > 0
                    ? (em.Info.Width + "×" + em.Info.Height) : "\u2014";
                string posSummary = em.HasPosition ? (em.X + ", " + em.Y) : "\u2014";
                mr.summary = string.Format("{0}  {1} @{2} Hz  {3}{4}",
                    id, resSummary, em.Freq, posSummary,
                    (em.Enabled && em.Primary && MirrorSchemePlanner.IsExtend(em.Mode)) ? "  [основной]" : "");
                mr.enabled = em.Enabled;
                mr.primary = em.Enabled && em.Primary && MirrorSchemePlanner.IsExtend(em.Mode);   // PrimaryOnlyExtend; PrimaryTransfer handled in editor
                mr.mode = MirrorSchemePlanner.NormalizeMode(em.Mode);
                if (mr.mode != MirrorSchemePlanner.MirrorMode && mr.mode != MirrorSchemePlanner.ExtendMode && mr.mode != MirrorSchemePlanner.OffMode)
                    mr.mode = em.Mode ?? MirrorSchemePlanner.ExtendMode;   // no silent invalid -> extend
                if (mr.mode == MirrorSchemePlanner.OffMode)
                {
                    // mode=off shorthand disabled; mode=off itself is not serialized.
                    mr.mode = MirrorSchemePlanner.ExtendMode;
                    mr.enabled = false;
                    mr.primary = false;
                }
                mr.mirrorSource = em.MirrorSource;   // retained last-known for disabled outputs; no mirrorSource remap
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
                if (DemoMode.Enabled) SaveDemoSchemeGeometry(target, snapshot);
                else SchemeLayout.SaveConfig(target, snapshot);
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
            SetStatus(Loc.T("Схема сохранена: ") + target.name + Loc.T(". Мониторы не изменены."));
        }

        // Этап 67: пакетная проверка всех схем (dry-run, метки в выпадающем списке схем).
        void SchemeMenuCheckAll_Click(object sender, RoutedEventArgs e)
        {
            List<SchemeCheckResult> results = DryRunPlan.CheckAllSchemes();
            schemeCheckResults.Clear();
            int ok = 0, warn = 0, err = 0;
            foreach (SchemeCheckResult r in results)
            {
                schemeCheckResults[r.name ?? ""] = r;
                if (r.error) err++;
                else if (r.warn) warn++;
                else ok++;
            }
            RefreshSchemePicker();
            string summary = Loc.T("Проверено схем: ") + results.Count +
                " (" + Loc.T("готово") + ": " + ok + ", " + Loc.T("замечаний") + ": " + warn + ", " + Loc.T("ошибок") + ": " + err + ")";
            SetStatus(summary);
            LogUi(summary);
        }

        // Этап 10: «Показать план» из контекстного меню схемы (Dry-run, без применения).
        void SchemeMenuPlan_Click(object sender, RoutedEventArgs e)
        {
            string raw = RawSchemeName(SchemePicker.SelectedItem);
            Scheme s = string.IsNullOrEmpty(raw) ? null : SchemeStore.FindScheme(raw);
            if (s == null) { Warn(Loc.T("Выберите схему.")); return; }
            List<string> lines = DryRunPlan.Build(s, raw, "-", "-", s.ApplyBrightness, s.ApplyDimming, true);
            DryRunPlan.Show(Loc.T("План применения — схема «") + raw + "»", lines);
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

            // Демо-режим: применяем схему к демо-мониторам, не вызывая Win32 / .cfg.
            string currentName = RawSchemeName(SchemePicker.SelectedItem);
            string undoLabel = UndoStore.LabelFor("", currentName, null, "-");
            if (DemoMode.Enabled)
            {
                Scheme targetScheme = SchemeStore.LoadAll().FirstOrDefault(x => string.Equals(x.name, currentName, StringComparison.OrdinalIgnoreCase));
                UndoCapture demoUndo = UndoStore.Capture(undoLabel, true, false, false);
                DemoData.Monitors.Clear();
                DemoData.Monitors.AddRange(DemoMonitorsOf(snapshot));
                if (targetScheme != null) SaveDemoSchemeGeometry(targetScheme, snapshot);
                if (targetScheme != null) AppliedState.SetScheme(targetScheme.name);
                UndoStore.Push(demoUndo);
                DemoData.AddLog("Применена схема редактора (демо): " + (targetScheme == null ? "(без имени)" : targetScheme.name));
                DemoData.Notify();
                SetStatus(DemoMode.StatusPrefix + Loc.T("Схема применена к демо-мониторам."));
                return;
            }

            // Full mirror dispatch. Pre-validate BEFORE MonitorService.Disable, MonitorService.Enable,
            // MonitorService.SetMonitors, MonitorService.SetPrimary, MonitorService.Extend, DisplaySwitch,
            // ChangeDisplaySettingsEx, SetDisplayConfig. No fallback to mode=extend/mode=off.
            if (MonitorService.HasMirror(snapshot))
            {
                BtnApplyMirrorScheme(snapshot);   // BtnApplyScheme + SchemeSnapshot + mode=mirror + mirrorSource
                return;
            }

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
                UndoCapture undoCapture = null;
                try
                {
                    undoCapture = UndoStore.Capture(undoLabel, true, false, false);
                    List<MonitorInfo> snap;
                    for (int attempt = 0; attempt < 1 && !applied; attempt++)
                    {
                        try
                        {
                            // Windows 11 24H2 can silently ignore all display changes
                            // /extend resets that state.
                            if (attempt > 0)
                            {
                                Log.Write("apply scheme: повтор после retry");
                                // no DisplaySwitch retry; avoid resetting other monitor resolution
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
                    if (undoCapture != null) UndoStore.Push(undoCapture);
                    App.EndApply();
                    EventManager.SetApplying(false);
                }
                bool ok = applied;
                Dispatcher.Invoke(delegate
                {
                    BtnApplyScheme.IsEnabled = true;
                    _applyingScheme = false;
                    if (ok && !string.IsNullOrEmpty(currentName) && currentName != "-")
                        AppliedState.SetScheme(currentName);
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
