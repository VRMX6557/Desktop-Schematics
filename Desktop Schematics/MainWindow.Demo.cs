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
                RenderDemoMonitors();
                RefreshDemoLists();
                RefreshDemoLog();
            }
            catch (Exception ex)
            {
                Log.Write("RefreshDemoUi error: " + ex.Message);
            }
        }

        void RefreshDemoLists()
        {
            if (DemoSchemesList != null)
            {
                DemoSchemesList.ItemsSource = DemoData.Schemes.Select(s => s.name).ToList();
                DemoSchemesCountText.Text = DemoData.Schemes.Count + Loc.T(" шт.");
            }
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

        void RenderDemoMonitors()
        {
            if (DemoMonitorCanvas == null) return;
            DemoMonitorCanvas.Children.Clear();

            List<DemoMonitor> mons = DemoData.Monitors;
            if (mons.Count == 0)
            {
                DemoMonitorSummaryText.Text = Loc.T("0 мониторов");
                DemoDeleteMonitorHint.Text = Loc.T("Нельзя удалить последний монитор");
                BtnDemoDeleteMonitor.IsEnabled = false;
                return;
            }

            int minX = mons.Min(m => m.X);
            int minY = mons.Min(m => m.Y);
            int maxX = mons.Max(m => m.X + Math.Max(640, m.Width));
            int maxY = mons.Max(m => m.Y + Math.Max(480, m.Height));
            double totalW = Math.Max(1, maxX - minX);
            double totalH = Math.Max(1, maxY - minY);
            double pad = 20;
            double availW = Math.Max(200, DemoMonitorCanvas.ActualWidth > 0 ? DemoMonitorCanvas.ActualWidth : 900);
            double availH = Math.Max(120, DemoMonitorCanvas.Height - 20);
            double scale = Math.Min((availW - pad * 2) / totalW, (availH - pad * 2) / totalH);
            if (scale > 0.18) scale = 0.18;
            if (scale < 0.05) scale = 0.05;

            // origin label
            var origin = new TextBlock { Text = "X: 0, Y: 0", Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#8EA3B8")), FontSize = 10, FontFamily = new FontFamily("Consolas") };
            Canvas.SetLeft(origin, 8);
            Canvas.SetTop(origin, 6);
            DemoMonitorCanvas.Children.Add(origin);

            foreach (DemoMonitor mon in mons)
            {
                DemoMonitor local = mon;
                double left = pad + (mon.X - minX) * scale;
                double top = pad + 18 + (mon.Y - minY) * scale;
                double w = Math.Max(140, mon.Width * scale);
                double h = Math.Max(90, mon.Height * scale);

                var border = new Border
                {
                    Width = w,
                    Height = h,
                    Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2B2C31")),
                    BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(mon.Primary ? "#4FA3DE" : "#7A7A82")),
                    BorderThickness = new Thickness(2),
                    CornerRadius = new CornerRadius(5),
                    Tag = mon,
                    Cursor = Cursors.Hand
                };
                var grid = new Grid();
                if (mon.Primary)
                {
                    grid.Children.Add(new TextBlock { Text = "★", Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFD27A")), Margin = new Thickness(8, 4, 0, 0), HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top });
                }
                var sp = new StackPanel { VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Center };
                sp.Children.Add(new TextBlock { Text = mon.Name ?? "Monitor", Foreground = Brushes.WhiteSmoke, FontWeight = FontWeights.SemiBold, HorizontalAlignment = HorizontalAlignment.Center });
                sp.Children.Add(new TextBlock { Text = mon.Width + " x " + mon.Height + " @ " + mon.Hz + Loc.T(" Гц"), Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#9FA6AE")), FontSize = 11, HorizontalAlignment = HorizontalAlignment.Center });
                sp.Children.Add(new TextBlock { Text = mon.X + ", " + mon.Y, Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#7FC4F2")), FontSize = 11, FontFamily = new FontFamily("Consolas"), HorizontalAlignment = HorizontalAlignment.Center });
                if (mon.Primary)
                {
                    var badge = new Border { Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1A6AA1")), BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#6DB8EA")), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(9), Padding = new Thickness(8, 1, 8, 1), Margin = new Thickness(0, 4, 0, 0), HorizontalAlignment = HorizontalAlignment.Center };
                    badge.Child = new TextBlock { Text = Loc.T("Основной"), Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#EAF6FF")), FontSize = 10 };
                    sp.Children.Add(badge);
                }
                grid.Children.Add(sp);
                border.Child = grid;
                border.MouseRightButtonUp += delegate(object sender, MouseButtonEventArgs e)
                {
                    try
                    {
                        _demoSelectedMonitor = local;
                        ShowDemoMonitorPopup(local, e.GetPosition(DemoMonitorCanvas));
                        e.Handled = true;
                    }
                    catch (Exception ex)
                    {
                        Log.Write("Demo monitor context open error: " + ex.Message);
                    }
                };
                border.MouseLeftButtonUp += delegate(object sender, MouseButtonEventArgs e)
                {
                    _demoSelectedMonitor = local;
                };

                Canvas.SetLeft(border, left);
                Canvas.SetTop(border, top);
                DemoMonitorCanvas.Children.Add(border);
            }

            DemoMonitor primary = mons.FirstOrDefault(m => m.Primary) ?? mons[0];
            DemoMonitorSummaryText.Text = mons.Count + Loc.T(" монитор(ов): ") + primary.Name + " " + primary.Width + " x " + primary.Height + " @ " + primary.Hz + Loc.T(" Гц, X=") + primary.X + " Y=" + primary.Y + (primary.Primary ? Loc.T(", основной") : "");
            BtnDemoDeleteMonitor.IsEnabled = mons.Count > 1;
            DemoDeleteMonitorHint.Text = mons.Count > 1 ? Loc.T("Можно удалить выбранный/последний добавленный монитор.") : Loc.T("Нельзя удалить последний монитор");
        }

        void ShowDemoMonitorPopup(DemoMonitor mon, Point pos)
        {
            if (mon == null || DemoMonitorPopup == null) return;
            DemoPopupTitle.Text = (mon.Primary ? "★ " : "") + mon.Name + " (" + mon.MonitorId + ")";
            DemoMonNameBox.Text = mon.Name ?? "";
            DemoMonIdText.Text = Loc.T("ID монитора: ") + (mon.MonitorId ?? "");
            DemoMonWidthBox.Text = mon.Width.ToString(CultureInfo.InvariantCulture);
            DemoMonHeightBox.Text = mon.Height.ToString(CultureInfo.InvariantCulture);
            DemoMonHzBox.Text = mon.Hz.ToString(CultureInfo.InvariantCulture);
            DemoMonXBox.Text = mon.X.ToString(CultureInfo.InvariantCulture);
            DemoMonYBox.Text = mon.Y.ToString(CultureInfo.InvariantCulture);
            DemoMonPrimaryCheck.IsChecked = mon.Primary;
            DemoMonEnabledCheck.IsChecked = mon.Enabled;

            DemoMonitorPopup.Placement = PlacementMode.Relative;
            DemoMonitorPopup.PlacementTarget = DemoMonitorCanvas;
            DemoMonitorPopup.HorizontalOffset = Math.Max(10, Math.Min(pos.X + 10, Math.Max(10, DemoMonitorCanvas.ActualWidth - 390)));
            DemoMonitorPopup.VerticalOffset = Math.Max(10, Math.Min(pos.Y + 10, 40));
            DemoMonitorPopup.IsOpen = true;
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
                if (string.IsNullOrEmpty(mon.Name)) mon.Name = "Monitor";
                mon.Width = Math.Max(640, ParseIntOr(DemoMonWidthBox, mon.Width));
                mon.Height = Math.Max(480, ParseIntOr(DemoMonHeightBox, mon.Height));
                mon.Hz = Math.Max(30, ParseIntOr(DemoMonHzBox, mon.Hz));
                mon.X = ParseIntOr(DemoMonXBox, mon.X);
                mon.Y = ParseIntOr(DemoMonYBox, mon.Y);
                mon.Enabled = DemoMonEnabledCheck.IsChecked == true;
                bool makePrimary = DemoMonPrimaryCheck.IsChecked == true;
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
                RenderDemoMonitors();
                RefreshDemoLog();
                SetStatus(DemoMode.StatusPrefix + Loc.T("Монитор удалён (имитация)"));
            }
            catch (Exception ex)
            {
                Log.Write("Demo delete monitor error: " + ex.Message);
            }
        }

        void BtnDemoApplyScheme_Click(object sender, RoutedEventArgs e)
        {
            DemoData.AddLog(Loc.T("Применена схема: «Демо: Рабочий» (имитация, реальный ПК не изменён)."));
            RefreshDemoLog();
            SetStatus(DemoMode.StatusPrefix + Loc.T("Применена схема: «Демо: Рабочий» (имитация, реальный ПК не изменён)"));
        }

        void BtnDemoResetLayout_Click(object sender, RoutedEventArgs e)
        {
            DemoData.AddLog(Loc.T("Схема мониторов сброшена к демо-положению (имитация)."));
            RenderDemoMonitors();
            RefreshDemoLog();
            SetStatus(DemoMode.StatusPrefix + Loc.T("Схема сброшена (имитация)"));
        }

        void BtnDemoCurrentLayout_Click(object sender, RoutedEventArgs e)
        {
            DemoData.AddLog(Loc.T("Получено текущее расположение (демо, без чтения реального ПК)."));
            RefreshDemoLog();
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
            SetStatus(DemoMode.StatusPrefix + Loc.T("Демо-данные сброшены (1 монитор FullHD 60 Гц)"));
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
