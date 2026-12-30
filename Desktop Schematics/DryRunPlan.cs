using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace MonitorPresets
{
    public class SchemeCheckResult
    {
        public string name = "";
        public string badge = "";
        public string reason = "";
        public bool warn;
        public bool error;
    }

    // Этап 10: Dry-run Apply — показать план действий без реального применения.
    public static class DryRunPlan
    {
        public static List<string> Build(Scheme scheme, string schemeName, string iconLayout, string windowLayout,
            bool applyBrightness, bool applyDimming, bool applyLayout)
        {
            var lines = new List<string>();
            if (scheme != null && (applyLayout || applyBrightness || applyDimming))
            {
                string displayName = !string.IsNullOrEmpty(scheme.name) ? scheme.name : (schemeName ?? "");
                List<CfgMonitor> target = SchemeLayout.Load(scheme);
                int enabled = 0, total = 0;
                string primary = "";
                if (target.Count == 0 && scheme.monitors != null && scheme.monitors.Count > 0)
                {
                    // Демо-схемы и схемы без .cfg: берём данные прямо из MonitorRef.
                    foreach (MonitorRef mr in scheme.monitors)
                    {
                        if (mr == null) continue;
                        total++;
                        if (mr.enabled)
                        {
                            enabled++;
                            if (mr.primary) primary = !string.IsNullOrEmpty(mr.shortId) ? mr.shortId : mr.name;
                        }
                    }
                }
                else
                {
                    foreach (CfgMonitor cm in target)
                    {
                        if (cm == null) continue;
                        total++;
                        if (cm.Enabled)
                        {
                            enabled++;
                            if (cm.Primary) primary = !string.IsNullOrEmpty(cm.Label) ? cm.Label : cm.ShortId;
                        }
                    }
                }
                lines.Add(Loc.T("Схема «") + displayName + "»:");
                if (applyLayout)
                {
                    string line = "  • " + Loc.T("Расположение: ") + enabled + " " + Loc.T("из") + " " + total + " " + Loc.T("мониторов");
                    if (!string.IsNullOrEmpty(primary)) line += ", " + Loc.T("основной") + ": «" + primary + "»";
                    lines.Add(line);
                }
                if (applyBrightness) lines.Add("  • " + Loc.T("Яркость: применить значения схемы"));
                if (applyDimming) lines.Add("  • " + Loc.T("Затемнение: применить значения схемы"));
            }
            if (!string.IsNullOrEmpty(iconLayout) && iconLayout != "-" && iconLayout != "fromPreset")
            {
                if (!IconLayoutStore.List().Contains(iconLayout))
                    lines.Add(Loc.T("Значки: «") + iconLayout + Loc.T("» — раскладка не найдена"));
                else if (DemoMode.Enabled)
                    lines.Add(Loc.T("Значки: «") + iconLayout + Loc.T("» — демо-режим"));
                else
                {
                    try
                    {
                        List<DokEntry> entries = DokLayout.Load(IconLayoutStore.PathOf(iconLayout));
                        bool match = IconsAlreadyMatch(entries);
                        lines.Add(Loc.T("Значки: «") + iconLayout + Loc.T("» → ") +
                            (match ? Loc.T("уже совпадают") : Loc.T("восстановить") + " " + entries.Count + " " + Loc.T("позиций")));
                    }
                    catch (Exception ex)
                    {
                        Log.Write("dry-run icons error: " + ex.Message);
                        lines.Add(Loc.T("Значки: «") + iconLayout + Loc.T("» — ошибка чтения"));
                    }
                }
            }
            if (!string.IsNullOrEmpty(windowLayout) && windowLayout != "-")
            {
                WindowLayout wl = WindowLayoutStore.Load(windowLayout);
                if (wl == null)
                    lines.Add(Loc.T("Окна: «") + windowLayout + Loc.T("» — раскладка не найдена"));
                else
                {
                    bool already = WindowLayoutStore.IsAlreadyApplied(wl);
                    int cnt = wl.Windows == null ? 0 : wl.Windows.Count;
                    lines.Add(Loc.T("Окна: «") + windowLayout + Loc.T("» → ") +
                        (already ? Loc.T("уже на месте") : Loc.T("переместить окон: ") + cnt));
                }
            }
            string wlForCheck = string.IsNullOrEmpty(windowLayout) ? "" : windowLayout;
            List<PrecheckProblem> problems = Precheck.Check(scheme, iconLayout, wlForCheck);
            if (problems.Count > 0)
            {
                lines.Add("");
                lines.Add(Loc.T("Предпроверка: применение будет отменено:"));
                foreach (PrecheckProblem p in problems)
                    lines.Add("  ✕ " + p.Category + ": " + p.Text);
            }
            if (lines.Count == 0) lines.Add(Loc.T("Нет действий для применения."));
            return lines;
        }

        // Этап 67: пакетная проверка всех сохранённых схем (dry-run, ничего не применяет).
        public static List<SchemeCheckResult> CheckAllSchemes()
        {
            var list = new List<SchemeCheckResult>();
            foreach (Scheme s in SchemeStore.LoadAll())
            {
                var r = new SchemeCheckResult();
                r.name = s.name ?? "";
                var problems = new List<PrecheckProblem>();
                if (!DemoMode.Enabled)
                {
                    string cfg = SchemeLayout.CfgPath(s);
                    if (!System.IO.File.Exists(cfg))
                        problems.Add(new PrecheckProblem { Category = Loc.T("Схема"), Text = Loc.T("Файл схемы не найден: ") + r.name });
                    else if (SchemeLayout.Load(s).Count == 0)
                        problems.Add(new PrecheckProblem { Category = Loc.T("Схема"), Text = Loc.T("Файл схемы не читается: ") + r.name });
                }
                List<PrecheckProblem> monitorProblems = Precheck.Check(s, null, null);
                bool hard = problems.Count > 0;
                if (monitorProblems.Count > 0) problems.AddRange(monitorProblems);
                if (hard)
                {
                    r.error = true;
                    r.badge = "✕";
                }
                else if (problems.Count > 0)
                {
                    r.warn = true;
                    r.badge = "⚠";
                }
                else
                {
                    r.badge = "✓";
                }
                if (problems.Count == 0) r.reason = Loc.T("готово");
                else
                {
                    var parts = new List<string>();
                    foreach (PrecheckProblem p in problems) parts.Add(p.Text);
                    r.reason = string.Join("; ", parts.ToArray());
                }
                list.Add(r);
            }
            return list;
        }

        static bool IconsAlreadyMatch(List<DokEntry> entries)
        {
            try
            {
                if (entries == null || entries.Count == 0) return false;
                var wanted = new Dictionary<string, DokEntry>(StringComparer.OrdinalIgnoreCase);
                foreach (DokEntry e in entries)
                    if (e != null && !string.IsNullOrEmpty(e.Name)) wanted[e.Name] = e;
                List<DokEntry> cur = DesktopIcons.CaptureIcons();
                if (cur == null || cur.Count == 0) return false;
                int matched = 0;
                foreach (DokEntry c in cur)
                {
                    if (c == null || string.IsNullOrEmpty(c.Name)) continue;
                    DokEntry t;
                    if (!wanted.TryGetValue(c.Name, out t)) continue;
                    matched++;
                    if (c.X != t.X || c.Y != t.Y) return false;
                }
                return matched > 0;
            }
            catch { return false; }
        }

        public static void Show(string title, List<string> lines)
        {
            if (lines == null) lines = new List<string>();
            Action show = delegate
            {
                try
                {
                    Window owner = Application.Current != null ? Application.Current.MainWindow : null;
                    Window dlg = BuildDialog(title ?? Loc.T("План применения"), lines);
                    if (owner != null && owner.IsLoaded) dlg.Owner = owner;
                    dlg.ShowDialog();
                }
                catch (Exception ex) { Log.Write("dry-run dialog error: " + ex.Message); }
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
                    Brush b = Application.Current.TryFindResource(key) as Brush;
                    if (b != null) return b;
                }
            }
            catch (Exception ex) { Log.Write("dry-run resource error: " + ex.Message); }
            return new SolidColorBrush(fallback);
        }

        static Window BuildDialog(string title, List<string> lines)
        {
            Window w = new Window
            {
                Title = "Desktop Schematics",
                Width = 520,
                SizeToContent = SizeToContent.Height,
                ResizeMode = ResizeMode.NoResize,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                ShowInTaskbar = false,
                Background = Res("PanelBg", Color.FromRgb(0x25, 0x25, 0x28))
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
                Text = title,
                FontWeight = FontWeights.SemiBold,
                Foreground = Res("Fg", Colors.White)
            };
            root.Children.Add(head);

            StackPanel body = new StackPanel { Margin = new Thickness(14, 12, 14, 12) };
            body.Children.Add(new TextBlock
            {
                Text = Loc.T("Ничего не изменяется, пока вы не нажмёте «Применить»."),
                Foreground = Res("Fg", Colors.White),
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 0, 0, 8)
            });
            Border planBd = new Border
            {
                Background = Res("WindowBg", Color.FromRgb(0x1E, 0x1E, 0x20)),
                BorderBrush = Res("BorderCol", Color.FromRgb(0x5F, 0x5F, 0x64)),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(3),
                Padding = new Thickness(9, 8, 9, 8)
            };
            planBd.Child = new TextBlock
            {
                Text = string.Join(Environment.NewLine, lines.ToArray()),
                Foreground = Res("Fg", Colors.White),
                FontFamily = new FontFamily("Consolas"),
                FontSize = 11,
                TextWrapping = TextWrapping.Wrap
            };
            body.Children.Add(planBd);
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
