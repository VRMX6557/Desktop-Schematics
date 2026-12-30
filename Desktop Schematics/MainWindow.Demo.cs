using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace MonitorPresets
{
    public partial class MainWindow
    {
        DemoMonitor _demoSelectedMonitor;
        string _demoSelectedScheme;
        bool _demoPopupPrimary;
        bool _demoPopupEnabled;

        public void RefreshDemoUi()
        {
            try
            {
                if (DemoTab == null) return;
                DemoTab.Visibility = DemoMode.Enabled ? Visibility.Visible : Visibility.Collapsed;
                if (!DemoMode.Enabled)
                {
                    if (DemoMonitorPopup != null) DemoMonitorPopup.IsOpen = false;
                    return;
                }
                if (DemoMonitorCanvas != null)
                {
                    DemoMonitorCanvas.SizeChanged -= DemoMonitorCanvas_SizeChanged;
                    DemoMonitorCanvas.SizeChanged += DemoMonitorCanvas_SizeChanged;
                }
                RenderDemoMonitors();
                RefreshDemoLists();
                RefreshDemoLog();
            }
            catch (Exception ex)
            {
                Log.Write("RefreshDemoUi error: " + ex.Message);
            }
        }

        void DemoMonitorCanvas_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (DemoMode.Enabled) RenderDemoMonitors();
        }

        void RefreshDemoLists()
        {
            if (DemoSchemesList != null)
            {
                DemoSchemesList.ItemsSource = DemoData.Schemes.Select(s => s.name).ToList();
                DemoSchemesCountText.Text = DemoData.Schemes.Count + Loc.T(" шт.");
            }
            if (DemoData.Schemes.Count > 0 && string.IsNullOrEmpty(_demoSelectedScheme))
                _demoSelectedScheme = DemoData.Schemes[0].name;
            if (DemoWindowsList != null)
            {
                DemoWindowsList.ItemsSource = DemoData.WindowLayouts.Select(w => w.Name + " (" + (w.Windows == null ? 0 : w.Windows.Count) + ")").ToList();
                DemoWindowsCountText.Text = DemoData.WindowLayouts.Count + Loc.T(" шт.");
            }
            if (DemoProfilesList != null)
            {
                DemoProfilesList.ItemsSource = DemoData.Profiles.Select(p => p.name).ToList();
                DemoProfilesCountText.Text = DemoData.Profiles.Count + Loc.T(" шт.");
            }
            if (DemoIconsList != null)
            {
                DemoIconsList.ItemsSource = DemoData.IconLayouts.ToList();
                DemoIconsCountText.Text = DemoData.IconLayouts.Count + Loc.T(" шт.");
            }
            if (DemoHotkeysList != null)
            {
                var items = new List<string>();
                foreach (HotkeyBinding h in DemoData.Hotkeys)
                    items.Add((h.combo ?? "") + "  ->  " + (h.profileMode ? (h.profile ?? "-") : (h.scheme ?? "-")) + Loc.T(" (демо)"));
                foreach (EventBinding ev in DemoData.Events)
                    items.Add(EventStore.TypeName(ev.type) + "  ->  " + (ev.profileMode ? (ev.profile ?? "-") : (ev.scheme ?? "-")) + (ev.enabled ? "" : Loc.T(" (выкл.)")));
                DemoHotkeysList.ItemsSource = items;
                DemoHotkeysCountText.Text = DemoData.Hotkeys.Count + " + " + DemoData.Events.Count;
            }
        }

        void RefreshDemoLog()
        {
            if (DemoLogBox == null) return;
            DemoLogBox.Text = DemoData.LogText();
            DemoLogBox.ScrollToEnd();
        }

        static EditableMonitor DemoEditableOf(DemoMonitor mon)
        {
            return new EditableMonitor
            {
                Info = new MonitorInfo
                {
                    Name = mon.Name ?? "",
                    MonitorId = mon.MonitorId ?? "",
                    ShortId = mon.MonitorId ?? "",
                    MonitorName = mon.Name ?? "",
                    Width = mon.Width,
                    Height = mon.Height,
                    Freq = mon.Hz,
                    ResolutionText = mon.Width + "x" + mon.Height,
                    PositionText = mon.X + ", " + mon.Y,
                    FrequencyText = mon.Hz + " Гц",
                    OrientationText = mon.OrientIndex == 1 ? "90 Degrees" :
                                      mon.OrientIndex == 2 ? "180 Degrees" :
                                      mon.OrientIndex == 3 ? "270 Degrees" : "Default",
                    HasMode = true,
                    HasPosition = true,
                    Active = mon.Enabled,
                    Primary = mon.Primary
                },
                CustomName = mon.Name ?? "",
                X = mon.X, Y = mon.Y, Freq = mon.Hz,
                OrientIndex = mon.OrientIndex, Primary = mon.Primary,
                Enabled = mon.Enabled, HasPosition = true,
                Brightness = mon.Brightness, Dimming = mon.Dimming,
                BrightnessOn = mon.BrightnessOn, DimmingOn = true,
                Mode = string.IsNullOrEmpty(mon.Mode) ? "extend" : mon.Mode
            };
        }

        void RenderDemoMonitors()
        {
            if (DemoMonitorCanvas == null) return;
            DemoMonitorCanvas.Children.Clear();

            List<DemoMonitor> mons = DemoData.Monitors;
            if (mons.Count == 0)
            {
                DemoDeleteMonitorHint.Text = Loc.T("Нельзя удалить последний монитор");
                BtnDemoDeleteMonitor.IsEnabled = false;
                return;
            }

            var editable = mons.Select(DemoEditableOf).ToList();
            double minX = editable.Min(m => m.X), minY = editable.Min(m => m.Y);
            double maxX = editable.Max(m => m.X + SchemeSizeOf(m).Width);
            double maxY = editable.Max(m => m.Y + SchemeSizeOf(m).Height);
            double totalW = Math.Max(1, maxX - minX);
            double totalH = Math.Max(1, maxY - minY);
            double pad = 20;
            double availW = Math.Max(200, DemoMonitorCanvas.ActualWidth > 0 ? DemoMonitorCanvas.ActualWidth : 900);
            double availH = Math.Max(120, DemoMonitorCanvas.ActualHeight - 20);
            double scale = Math.Min((availW - pad * 2) / totalW, (availH - pad * 2) / totalH);
            if (scale > 0.18) scale = 0.18;
            if (scale < 0.05) scale = 0.05;

            var origin = new TextBlock { Text = "X: 0, Y: 0", Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#8EA3B8")), FontSize = 10, FontFamily = new FontFamily("Consolas") };
            Canvas.SetLeft(origin, 8);
            Canvas.SetTop(origin, 6);
            DemoMonitorCanvas.Children.Add(origin);

            for (int i = 0; i < mons.Count; i++)
            {
                DemoMonitor mon = mons[i];
                EditableMonitor em = editable[i];
                bool selected = mon == _demoSelectedMonitor;
                int? pillBrightness = mon.Enabled && mon.BrightnessOn ? (int?)mon.Brightness : null;
                int? pillDimming = mon.Enabled ? (int?)mon.Dimming : null;
                var border = BuildSchemeCard(em, selected, scale,
                    pillBrightness, pillDimming,
                    mon.BrightnessOn, true,
                    Cursors.SizeAll, name => FindResource(name) as Brush);
                border.Tag = mon;

                Point dragStart = new Point();
                int startX = mon.X, startY = mon.Y;
                bool dragging = false;
                border.MouseLeftButtonDown += delegate(object sender, MouseButtonEventArgs e)
                {
                    _demoSelectedMonitor = mon;
                    dragStart = e.GetPosition(DemoMonitorCanvas);
                    startX = mon.X; startY = mon.Y;
                    dragging = true;
                    border.CaptureMouse();
                    e.Handled = true;
                };
                border.MouseMove += delegate(object sender, MouseEventArgs e)
                {
                    if (!dragging) return;
                    Point p = e.GetPosition(DemoMonitorCanvas);
                    if (scale <= 0) return;
                    mon.X = startX + (int)Math.Round((p.X - dragStart.X) / scale);
                    mon.Y = startY + (int)Math.Round((p.Y - dragStart.Y) / scale);
                    em.X = mon.X; em.Y = mon.Y;
                    Canvas.SetLeft(border, pad + (mon.X - minX) * scale);
                    Canvas.SetTop(border, pad + 18 + (mon.Y - minY) * scale);
                    var card = border.Child as Grid;
                    var sp = card == null || card.Children.Count == 0 ? null : card.Children[0] as StackPanel;
                    if (sp != null && sp.Children.Count > 2)
                        ((TextBlock)sp.Children[2]).Text = mon.X + ", " + mon.Y;
                };
                border.MouseLeftButtonUp += delegate(object sender, MouseButtonEventArgs e)
                {
                    if (!dragging) return;
                    dragging = false;
                    border.ReleaseMouseCapture();
                    // Та же логика прилипания и запрета наложений, что и в «Схемы».
                    int[] fin = ResolveToContact(mon.X, mon.Y, em, editable, scale);
                    mon.X = fin[0]; mon.Y = fin[1]; em.X = fin[0]; em.Y = fin[1];
                    EnsureAllMonitorsTouch(editable);
                    for (int k = 0; k < mons.Count; k++)
                    {
                        mons[k].X = editable[k].X;
                        mons[k].Y = editable[k].Y;
                    }
                    DemoData.AddLog("Перемещён демо-монитор: " + mon.Name + " (" + mon.X + ", " + mon.Y + ").");
                    DemoData.Notify();
                };
                border.MouseRightButtonUp += delegate(object sender, MouseButtonEventArgs e)
                {
                    try
                    {
                        _demoSelectedMonitor = mon;
                        ShowDemoMonitorPopup(mon, e.GetPosition(DemoMonitorCanvas));
                        e.Handled = true;
                    }
                    catch (Exception ex) { Log.Write("Demo monitor context open error: " + ex.Message); }
                };

                Canvas.SetLeft(border, pad + (mon.X - minX) * scale);
                Canvas.SetTop(border, pad + 18 + (mon.Y - minY) * scale);
                DemoMonitorCanvas.Children.Add(border);
            }

            BtnDemoDeleteMonitor.IsEnabled = mons.Count > 1;
            DemoDeleteMonitorHint.Text = mons.Count > 1 ? Loc.T("Можно удалить выбранный/последний добавленный монитор.") : Loc.T("Нельзя удалить последний монитор");
        }

        static int ClampDemoValue(int v) { return v < 0 ? 0 : (v > 100 ? 100 : v); }

        void ShowDemoMonitorPopup(DemoMonitor mon, Point pos)
        {
            if (mon == null || DemoMonitorPopup == null) return;
            _demoPopupPrimary = mon.Primary;
            _demoPopupEnabled = mon.Enabled;
            DemoPopupTitle.Text = (mon.Name ?? Loc.T("Монитор")) + " — " + (mon.MonitorId ?? "");
            DemoMonNameHint.Text = Loc.T("Своё имя монитора (пусто = ") + (mon.MonitorId ?? "") + ")";
            DemoMonNameBox.Text = mon.Name ?? "";
            DemoMonResCombo.Text = mon.Width + "x" + mon.Height;
            DemoMonHzCombo.Text = mon.Hz.ToString(CultureInfo.InvariantCulture);
            DemoMonOrientCombo.SelectedIndex = Math.Max(0, Math.Min(3, mon.OrientIndex));
            DemoMonModeCombo.SelectedIndex = mon.Mode == "mirror" ? 1 : (!mon.Enabled ? 2 : 0);
            DemoMonXBox.Text = mon.X.ToString(CultureInfo.InvariantCulture);
            DemoMonYBox.Text = mon.Y.ToString(CultureInfo.InvariantCulture);
            DemoMonBrightnessOnToggle.IsChecked = mon.BrightnessOn;
            DemoMonBrightnessSlider.Value = ClampDemoValue(mon.Brightness);
            DemoMonDimmingSlider.Value = ClampDemoValue(mon.Dimming);
            DemoMonBrightnessSlider.IsEnabled = mon.Enabled && mon.BrightnessOn;
            DemoMonBrightnessValue.Text = mon.Enabled && mon.BrightnessOn ? ClampDemoValue(mon.Brightness).ToString() : "—";
            DemoMonDimmingSlider.IsEnabled = mon.Enabled;
            DemoMonDimmingValue.Text = mon.Enabled ? ClampDemoValue(mon.Dimming).ToString() : "—";
            BtnDemoPrimary.Content = mon.Primary ? "★" : "☆";
            BtnDemoMonEnabled.Content = mon.Enabled ? Loc.T("Вкл") : Loc.T("Выкл");

            DemoMonitorPopup.Placement = PlacementMode.Relative;
            DemoMonitorPopup.PlacementTarget = DemoMonitorCanvas;
            DemoMonitorPopup.HorizontalOffset = Math.Max(10, Math.Min(pos.X + 10, Math.Max(10, DemoMonitorCanvas.ActualWidth - 400)));
            DemoMonitorPopup.VerticalOffset = Math.Max(10, Math.Min(pos.Y + 10, 40));
            DemoMonitorPopup.IsOpen = true;
        }

        void BtnDemoPrimary_Click(object sender, RoutedEventArgs e)
        {
            _demoPopupPrimary = !_demoPopupPrimary;
            BtnDemoPrimary.Content = _demoPopupPrimary ? "★" : "☆";
            if (_demoPopupPrimary) _demoPopupEnabled = true;
            BtnDemoMonEnabled.Content = _demoPopupEnabled ? Loc.T("Вкл") : Loc.T("Выкл");
        }

        void BtnDemoMonEnabled_Click(object sender, RoutedEventArgs e)
        {
            _demoPopupEnabled = !_demoPopupEnabled;
            BtnDemoMonEnabled.Content = _demoPopupEnabled ? Loc.T("Вкл") : Loc.T("Выкл");
            DemoMonBrightnessSlider.IsEnabled = _demoPopupEnabled && DemoMonBrightnessOnToggle.IsChecked == true;
            DemoMonBrightnessValue.Text = DemoMonBrightnessSlider.IsEnabled ? ((int)DemoMonBrightnessSlider.Value).ToString() : "—";
            DemoMonDimmingSlider.IsEnabled = _demoPopupEnabled;
            DemoMonDimmingValue.Text = _demoPopupEnabled ? ((int)DemoMonDimmingSlider.Value).ToString() : "—";
        }

        void DemoBrightnessToggle_Click(object sender, RoutedEventArgs e)
        {
            bool on = DemoMonBrightnessOnToggle.IsChecked == true && _demoPopupEnabled;
            DemoMonBrightnessSlider.IsEnabled = on;
            DemoMonBrightnessValue.Text = on ? ((int)DemoMonBrightnessSlider.Value).ToString() : "—";
        }

        void DemoBrightnessSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (DemoMonBrightnessValue != null && DemoMonBrightnessSlider != null && DemoMonBrightnessSlider.IsEnabled)
                DemoMonBrightnessValue.Text = ((int)e.NewValue).ToString(CultureInfo.InvariantCulture);
        }

        void DemoDimmingSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (DemoMonDimmingValue != null && DemoMonDimmingSlider != null && DemoMonDimmingSlider.IsEnabled)
                DemoMonDimmingValue.Text = ((int)e.NewValue).ToString(CultureInfo.InvariantCulture);
        }

        void BtnDemoPopupClose_Click(object sender, RoutedEventArgs e)
        {
            if (DemoMonitorPopup != null) DemoMonitorPopup.IsOpen = false;
        }

        int ParseIntOr(TextBox box, int fallback)
        {
            if (box == null) return fallback;
            int v;
            if (int.TryParse((box.Text ?? "").Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out v)) return v;
            if (int.TryParse((box.Text ?? "").Trim(), NumberStyles.Integer, CultureInfo.CurrentCulture, out v)) return v;
            return fallback;
        }

        void BtnDemoSaveMonitor_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                DemoMonitor mon = _demoSelectedMonitor;
                if (mon == null) return;
                mon.Name = (DemoMonNameBox.Text ?? "").Trim();
                if (string.IsNullOrEmpty(mon.Name)) mon.Name = Loc.T("Монитор");
                string res = (DemoMonResCombo.Text ?? "").Trim();
                var rm = System.Text.RegularExpressions.Regex.Match(res, @"(\d+)\s*[xX×]\s*(\d+)");
                if (rm.Success)
                {
                    mon.Width = Math.Max(640, int.Parse(rm.Groups[1].Value, CultureInfo.InvariantCulture));
                    mon.Height = Math.Max(480, int.Parse(rm.Groups[2].Value, CultureInfo.InvariantCulture));
                }
                int hz;
                if (!int.TryParse((DemoMonHzCombo.Text ?? "").Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out hz))
                    hz = mon.Hz;
                mon.Hz = Math.Max(30, Math.Min(360, hz));
                mon.X = ParseIntOr(DemoMonXBox, mon.X);
                mon.Y = ParseIntOr(DemoMonYBox, mon.Y);
                mon.OrientIndex = Math.Max(0, Math.Min(3, DemoMonOrientCombo.SelectedIndex));
                mon.Mode = DemoMonModeCombo.SelectedIndex == 1 ? "mirror"
                    : (DemoMonModeCombo.SelectedIndex == 2 ? "off" : "extend");
                mon.BrightnessOn = DemoMonBrightnessOnToggle.IsChecked == true;
                mon.Brightness = ClampDemoValue((int)DemoMonBrightnessSlider.Value);
                mon.Dimming = ClampDemoValue((int)DemoMonDimmingSlider.Value);
                mon.Enabled = _demoPopupEnabled && mon.Mode != "off";
                bool makePrimary = _demoPopupPrimary;
                if (makePrimary)
                {
                    foreach (DemoMonitor m in DemoData.Monitors) m.Primary = false;
                    mon.Primary = true;
                    mon.Enabled = true;
                }
                else
                {
                    mon.Primary = false;
                    if (!DemoData.Monitors.Any(m => m.Primary))
                    {
                        DemoMonitor first = DemoData.Monitors.FirstOrDefault();
                        if (first != null) { first.Primary = true; first.Enabled = true; }
                    }
                }
                if (DemoMonitorPopup != null) DemoMonitorPopup.IsOpen = false;
                DemoData.AddLog(Loc.T("Изменён монитор: ") + mon.Name + " (" + mon.Width + "×" + mon.Height + " @ " + mon.Hz + Loc.T(" Гц)."));
            DemoData.Notify();
                RenderDemoMonitors();
                RefreshDemoLog();
                SetStatus(DemoMode.StatusPrefix + Loc.T("Монитор обновлён (имитация, реальный ПК не изменён)"));
            }
            catch (Exception ex)
            {
                Log.Write("Demo save monitor error: " + ex.Message);
                SetStatus(DemoMode.StatusPrefix + Loc.T("Ошибка демо-редактора: ") + ex.Message);
            }
        }

        void BtnDemoAddMonitor_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int n = DemoData.Monitors.Count + 1;
                int maxRight = DemoData.Monitors.Count == 0 ? 0 : DemoData.Monitors.Max(m => m.X + m.Width);
                DemoMonitor mon = new DemoMonitor
                {
                    Name = "DEMO-" + n,
                    MonitorId = "DEMO-" + n,
                    X = maxRight,
                    Y = 0,
                    Width = 1920,
                    Height = 1080,
                    Hz = 60,
                    Primary = DemoData.Monitors.Count == 0,
                    Enabled = true
                };
                DemoData.Monitors.Add(mon);
                _demoSelectedMonitor = mon;
                DemoData.AddLog(Loc.T("Добавлен монитор: ") + mon.MonitorId + Loc.T(" (1920×1080 @ 60 Гц)."));
            DemoData.Notify();
                RenderDemoMonitors();
                RefreshDemoLog();
                SetStatus(DemoMode.StatusPrefix + Loc.T("Добавлен монитор (имитация)"));
            }
            catch (Exception ex)
            {
                Log.Write("Demo add monitor error: " + ex.Message);
            }
        }

        void BtnDemoDeleteMonitor_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (DemoData.Monitors.Count <= 1)
                {
                    SetStatus(DemoMode.StatusPrefix + Loc.T("Нельзя удалить последний монитор"));
                    return;
                }
                DemoMonitor target = _demoSelectedMonitor;
                if (target == null || !DemoData.Monitors.Contains(target)) target = DemoData.Monitors[DemoData.Monitors.Count - 1];
                bool wasPrimary = target.Primary;
                DemoData.Monitors.Remove(target);
                if (wasPrimary && DemoData.Monitors.Count > 0)
                {
                    DemoData.Monitors[0].Primary = true;
                    DemoData.Monitors[0].Enabled = true;
                }
                _demoSelectedMonitor = DemoData.Monitors.LastOrDefault();
                if (DemoMonitorPopup != null) DemoMonitorPopup.IsOpen = false;
                DemoData.AddLog(Loc.T("Удалён монитор: ") + (target.Name ?? target.MonitorId) + ".");
            DemoData.Notify();
                RenderDemoMonitors();
                RefreshDemoLog();
                SetStatus(DemoMode.StatusPrefix + Loc.T("Монитор удалён (имитация)"));
            }
            catch (Exception ex)
            {
                Log.Write("Demo delete monitor error: " + ex.Message);
            }
        }

        Scheme SelectedDemoScheme()
        {
            foreach (Scheme s in DemoData.Schemes)
                if (string.Equals(s.name, _demoSelectedScheme, StringComparison.OrdinalIgnoreCase)) return s;
            return DemoData.Schemes.Count > 0 ? DemoData.Schemes[0] : null;
        }

        void BtnDemoApplyScheme_Click(object sender, RoutedEventArgs e)
        {
            Scheme s = SelectedDemoScheme();
            if (s == null) return;
            DemoData.ApplyScheme(s, true, true, true);
            SetStatus(DemoMode.StatusPrefix + Loc.T("Применена схема: ") + "«" + s.name + "»");
        }

        void BtnDemoResetLayout_Click(object sender, RoutedEventArgs e)
        {
            Scheme s = SelectedDemoScheme();
            if (s != null && DemoData.SchemeMonitors.ContainsKey(s.name))
            {
                DemoData.Monitors.Clear();
                DemoData.Monitors.AddRange(DemoData.CloneMonitors(DemoData.SchemeMonitors[s.name]));
                DemoData.AddLog(Loc.T("Схема мониторов сброшена к демо-положению: ") + s.name);
            }
            else DemoData.ResetToDefaults();
            DemoData.Notify();
            SetStatus(DemoMode.StatusPrefix + Loc.T("Схема сброшена (имитация)"));
        }

        void BtnDemoCurrentLayout_Click(object sender, RoutedEventArgs e)
        {
            Scheme s = SelectedDemoScheme();
            if (s != null) DemoData.SetSchemeMonitors(s.name, DemoData.Monitors);
            DemoData.AddLog(Loc.T("Получено текущее расположение (демо, без чтения реального ПК)."));
            DemoData.Notify();
            SetStatus(DemoMode.StatusPrefix + Loc.T("Текущее расположение (демо)"));
        }

        void BtnDemoAddScheme_Click(object sender, RoutedEventArgs e)
        {
            string name = Loc.T("Демо: Схема ") + (DemoData.Schemes.Count + 1);
            var s = new Scheme();
            s.name = name;
            s.created = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
            s.monitors = new List<MonitorRef>();
            DemoData.Schemes.Add(s);
            DemoData.AddLog(Loc.T("Добавлена схема: ") + name + Loc.T(" (только в памяти)."));
            RefreshDemoLists();
            RefreshDemoLog();
            SetStatus(DemoMode.StatusPrefix + Loc.T("Схема добавлена (имитация)"));
        }

        void BtnDemoAddWindowLayout_Click(object sender, RoutedEventArgs e)
        {
            var l = new WindowLayout();
            l.Name = Loc.T("Демо: Окна ") + (DemoData.WindowLayouts.Count + 1);
            l.SavedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            l.Mode = "MoveOnly";
            l.RememberMinimized = true;
            l.Windows = new List<WindowEntry>();
            l.Windows.Add(new WindowEntry { Proc = "notepad", Title = Loc.T("Демо окно"), Path = "", Monitor = "FullHD", X = 100, Y = 100, Width = 800, Height = 600 });
            DemoData.WindowLayouts.Add(l);
            DemoData.AddLog(Loc.T("Сохранение раскладки окон: «") + l.Name + Loc.T("» (только в памяти)."));
            RefreshDemoLists();
            RefreshDemoLog();
            SetStatus(DemoMode.StatusPrefix + Loc.T("Раскладка окон сохранена (имитация)"));
        }

        void BtnDemoAddProfile_Click(object sender, RoutedEventArgs e)
        {
            var p = new ProfileBinding();
            p.name = Loc.T("Демо: Профиль ") + (DemoData.Profiles.Count + 1);
            p.scheme = DemoData.Schemes.Count > 0 ? DemoData.Schemes[0].name : "-";
            p.icons = DemoData.IconLayouts.Count > 0 ? DemoData.IconLayouts[0] : "-";
            p.windows = DemoData.WindowLayouts.Count > 0 ? DemoData.WindowLayouts[0].Name : "-";
            p.applyScheme = true; p.applyIcons = true; p.applyWindows = true; p.applyBrightness = true; p.applyDimming = true; p.applyLayout = true;
            DemoData.Profiles.Add(p);
            DemoData.AddLog(Loc.T("Добавлен профиль: ") + p.name + Loc.T(" (только в памяти)."));
            RefreshDemoLists();
            RefreshDemoLog();
            SetStatus(DemoMode.StatusPrefix + Loc.T("Профиль добавлен (имитация)"));
        }

        void BtnDemoAddIconLayout_Click(object sender, RoutedEventArgs e)
        {
            string name = Loc.T("Демо: Значки ") + (DemoData.IconLayouts.Count + 1);
            DemoData.IconLayouts.Add(name);
            DemoData.AddLog(Loc.T("Сохранён профиль значков: «") + name + Loc.T("» (только в памяти)."));
            RefreshDemoLists();
            RefreshDemoLog();
            SetStatus(DemoMode.StatusPrefix + Loc.T("Значки сохранены (имитация)"));
        }

        void BtnDemoReset_Click(object sender, RoutedEventArgs e)
        {
            DemoData.ResetToDefaults();
            _demoSelectedMonitor = DemoData.Monitors.FirstOrDefault();
            RenderDemoMonitors();
            RefreshDemoLists();
            RefreshDemoLog();
            DemoData.Notify();
            SetStatus(DemoMode.StatusPrefix + Loc.T("Демо-данные сброшены (2 монитора: FullHD + DEMO-2)"));
        }

        void BtnDemoFillSample_Click(object sender, RoutedEventArgs e)
        {
            DemoData.FillSample();
            _demoSelectedMonitor = DemoData.Monitors.FirstOrDefault();
            RenderDemoMonitors();
            RefreshDemoLog();
            SetStatus(DemoMode.StatusPrefix + Loc.T("Заполнен пример из нескольких мониторов (имитация)"));
        }

        void BtnDemoExit_Click(object sender, RoutedEventArgs e)
        {
            DemoMode.Disable();
        }
    }
}
