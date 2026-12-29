using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace MonitorPresets
{
    public class PrecheckProblem
    {
        public string Category = "";
        public string Text = "";
    }

    // Этап 74: единая предпроверка готовности перед Apply (до шлагбаума и изменений).
    public static class Precheck
    {
        public static List<PrecheckProblem> Check(Scheme scheme, string iconLayout, string windowLayout)
        {
            var problems = new List<PrecheckProblem>();
            if (DemoMode.Enabled) return problems;

            if (scheme != null)
            {
                List<MonitorInfo> actual;
                try { actual = MonitorService.GetMonitors(); }
                catch (Exception ex) { Log.Write("precheck monitors error: " + ex.Message); actual = new List<MonitorInfo>(); }
                List<CfgMonitor> target = SchemeLayout.Load(scheme);
                foreach (CfgMonitor cm in target)
                {
                    if (cm == null || !cm.Enabled) continue;
                    bool connected = false;
                    foreach (MonitorInfo mi in actual)
                    {
                        if (mi == null || mi.Disconnected) continue;
                        if (!string.IsNullOrEmpty(cm.Name) && string.Equals(mi.Name, cm.Name, StringComparison.OrdinalIgnoreCase)) connected = true;
                        else if (!string.IsNullOrEmpty(cm.MonitorId) && string.Equals(mi.MonitorId, cm.MonitorId, StringComparison.OrdinalIgnoreCase)) connected = true;
                        else if (!string.IsNullOrEmpty(cm.ShortId) && string.Equals(mi.ShortId, cm.ShortId, StringComparison.OrdinalIgnoreCase)) connected = true;
                    }
                    if (!connected && !string.IsNullOrEmpty(cm.Name) && DisplayDevices.IsConnected(cm.Name)) connected = true;
                    if (!connected && !string.IsNullOrEmpty(cm.ShortId) && DisplayDevices.IsConnected(cm.ShortId)) connected = true;
                    if (!connected && !string.IsNullOrEmpty(cm.MonitorId) && DisplayDevices.IsConnected(cm.MonitorId)) connected = true;
                    if (!connected)
                    {
                        string name = !string.IsNullOrEmpty(cm.Label) ? cm.Label : (!string.IsNullOrEmpty(cm.Name) ? cm.Name : cm.ShortId);
                        problems.Add(new PrecheckProblem
                        {
                            Category = Loc.T("Мониторы"),
                            Text = Loc.T("Монитор не подключён: ") + name
                        });
                    }
                }
            }

            if (!string.IsNullOrEmpty(iconLayout) && iconLayout != "-" && iconLayout != "fromPreset")
            {
                if (!IconLayoutStore.List().Contains(iconLayout))
                {
                    problems.Add(new PrecheckProblem
                    {
                        Category = Loc.T("Значки"),
                        Text = Loc.T("Раскладка значков не найдена: ") + iconLayout
                    });
                }
                else
                {
                    try
                    {
                        string path = IconLayoutStore.PathOf(iconLayout);
                        if (!System.IO.File.Exists(path))
                        {
                            problems.Add(new PrecheckProblem
                            {
                                Category = Loc.T("Значки"),
                                Text = Loc.T("Файл раскладки значков не найден: ") + iconLayout
                            });
                        }
                        else
                        {
                            List<DokEntry> entries = DokLayout.Load(path);
                            if (entries == null || entries.Count == 0)
                            {
                                problems.Add(new PrecheckProblem
                                {
                                    Category = Loc.T("Значки"),
                                    Text = Loc.T("Раскладка значков повреждена: ") + iconLayout
                                });
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Log.Write("precheck icons error: " + ex.Message);
                        problems.Add(new PrecheckProblem
                        {
                            Category = Loc.T("Значки"),
                            Text = Loc.T("Раскладка значков повреждена: ") + iconLayout
                        });
                    }
                }
            }

            if (!string.IsNullOrEmpty(windowLayout) && windowLayout != "-")
            {
                WindowLayout wl;
                try { wl = WindowLayoutStore.Load(windowLayout); }
                catch (Exception ex) { Log.Write("precheck windows error: " + ex.Message); wl = null; }
                if (wl == null)
                {
                    problems.Add(new PrecheckProblem
                    {
                        Category = Loc.T("Окна"),
                        Text = Loc.T("Раскладка окон не найдена: ") + windowLayout
                    });
                }
            }
            return problems;
        }

        public static bool EnsureReady(Scheme scheme, string iconLayout, string windowLayout)
        {
            List<PrecheckProblem> problems = Check(scheme, iconLayout, windowLayout);
            if (problems.Count == 0) return true;
            Log.Write("apply precheck failed: problems=" + problems.Count);
            foreach (PrecheckProblem p in problems)
                Log.Write("precheck: " + p.Category + ": " + p.Text);
            ShowProblems(problems);
            return false;
        }

        public static void ShowProblems(List<PrecheckProblem> problems)
        {
            if (problems == null || problems.Count == 0) return;
            Action show = delegate
            {
                try
                {
                    Window owner = Application.Current != null ? Application.Current.MainWindow : null;
                    Window dlg = BuildDialog(problems);
                    if (owner != null && owner.IsLoaded) dlg.Owner = owner;
                    dlg.ShowDialog();
                }
                catch (Exception ex) { Log.Write("precheck dialog error: " + ex.Message); }
            };
            if (Application.Current == null) return;
            if (Application.Current.Dispatcher.CheckAccess()) show();
            else Application.Current.Dispatcher.Invoke(show);
        }

        static Brush Res(string key, Color fallback)
        {
            try
            {
                if (Application.Current != null)
                {
                    object r = Application.Current.TryFindResource(key);
                    Brush b = r as Brush;
                    if (b != null) return b;
                }
            }
            catch (Exception ex) { Log.Write("precheck resource error: " + ex.Message); }
            return new SolidColorBrush(fallback);
        }

        static Window BuildDialog(List<PrecheckProblem> problems)
        {
            Window w = new Window
            {
                Title = "Desktop Schematics",
                Width = 460,
                SizeToContent = SizeToContent.Height,
                ResizeMode = ResizeMode.NoResize,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                ShowInTaskbar = false,
                Background = Res((AppSettings.EffectiveTheme == "light") ? "PanelBg" : "PanelBg", Color.FromRgb(0x25, 0x25, 0x28))
            };
            StackPanel root = new StackPanel();
            Border head = new Border
            {
                Background = Res("WindowBg", Color.FromRgb(0x1E, 0x1E, 0x20)),
                BorderBrush = Res("BorderCol", Color.FromRgb(0x5F, 0x5F, 0x64)),
                BorderThickness = new Thickness(0, 0, 0, 1),
                Padding = new Thickness(12, 9, 12, 9)
            };
            head.Child = new TextBlock
            {
                Text = Loc.T("Применение отменено"),
                FontWeight = FontWeights.SemiBold,
                Foreground = Res("Fg", Colors.White)
            };
            root.Children.Add(head);

            StackPanel body = new StackPanel { Margin = new Thickness(14, 12, 14, 12) };
            body.Children.Add(new TextBlock
            {
                Text = Loc.T("Ничего не изменено. Исправьте и повторите:"),
                Foreground = Res("Fg", Colors.White),
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 0, 0, 8)
            });
            Border listBd = new Border
            {
                Background = Res("WindowBg", Color.FromRgb(0x1E, 0x1E, 0x20)),
                BorderBrush = Res("BorderCol", Color.FromRgb(0x5F, 0x5F, 0x64)),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(3),
                Padding = new Thickness(8, 6, 8, 6)
            };
            StackPanel list = new StackPanel();
            foreach (PrecheckProblem p in problems)
            {
                StackPanel row = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 3, 0, 3) };
                TextBlock cat = new TextBlock
                {
                    Text = p.Category + ": ",
                    Width = 78,
                    Foreground = Res("FgDim", Colors.Gray),
                    TextWrapping = TextWrapping.Wrap
                };
                TextBlock txt = new TextBlock
                {
                    Text = p.Text,
                    Foreground = Res("Fg", Colors.White),
                    TextWrapping = TextWrapping.Wrap,
                    MaxWidth = 320
                };
                row.Children.Add(cat);
                row.Children.Add(txt);
                list.Children.Add(row);
            }
            listBd.Child = list;
            body.Children.Add(listBd);
            root.Children.Add(body);

            Border foot = new Border
            {
                BorderBrush = Res("BorderCol", Color.FromRgb(0x5F, 0x5F, 0x64)),
                BorderThickness = new Thickness(0, 1, 0, 0),
                Padding = new Thickness(12, 9, 12, 9)
            };
            Button ok = new Button { Content = Loc.T("Понятно"), Padding = new Thickness(14, 4, 14, 4), HorizontalAlignment = HorizontalAlignment.Right };
            ok.Click += delegate { w.Close(); };
            foot.Child = ok;
            root.Children.Add(foot);
            w.Content = root;
            return w;
        }
    }
}
