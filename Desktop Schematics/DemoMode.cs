using System;
using System.Collections.Generic;

namespace MonitorPresets
{
    public static class DemoMode
    {
        public static event Action Changed;

        static readonly object Sync = new object();
        static int _clickCount;
        static DateTime _lastClickUtc;
        static readonly TimeSpan ClickTimeout = TimeSpan.FromSeconds(5);

        public static bool Enabled { get; private set; }
        // Вкладку «Тест» открываем только при входе в демо-режим, не при каждом
        // обновлении демо-данных (например, после «Применить» на вкладке «Схемы»).
        public static bool SelectDemoTabOnChange;

        public static string TitleSuffix
        {
            get { return Enabled ? " testing" : ""; }
        }

        public static string StatusPrefix
        {
            get { return "[DEMO] "; }
        }

        public static bool RegisterVersionClick()
        {
            lock (Sync)
            {
                DateTime now = DateTime.UtcNow;
                if (_clickCount == 0 || (now - _lastClickUtc) > ClickTimeout)
                    _clickCount = 0;
                _clickCount++;
                _lastClickUtc = now;
                if (_clickCount >= 7)
                {
                    _clickCount = 0;
                    Toggle();
                    return true;
                }
                return false;
            }
        }

        public static void Enable()
        {
            bool changed = false;
            lock (Sync)
            {
                if (!Enabled)
                {
                    Enabled = true;
                    SchemeStore.InvalidateCache();
                    EventStore.InvalidateCache();
                    DemoData.ResetToDefaults();
                    _clickCount = 0;
                    SelectDemoTabOnChange = true;
                    changed = true;
                }
            }
            if (changed) RaiseChanged();
        }

        public static void Disable()
        {
            bool changed = false;
            lock (Sync)
            {
                if (Enabled)
                {
                    Enabled = false;
                    SchemeStore.InvalidateCache();
                    EventStore.InvalidateCache();
                    _clickCount = 0;
                    SelectDemoTabOnChange = false;
                    changed = true;
                }
            }
            if (changed) RaiseChanged();
        }

        // Сигнал всем вкладкам: демо-данные изменились, нужно перерисовать списки и канвас,
        // но активную вкладку не трогаем.
        public static void NotifyChanged() { SelectDemoTabOnChange = false; RaiseChanged(); }

        public static void Toggle()
        {
            if (Enabled) Disable();
            else Enable();
        }

        static void RaiseChanged()
        {
            Action handler = Changed;
            if (handler != null)
            {
                try { handler(); }
                catch (Exception ex) { Log.Write("DemoMode.Changed error: " + ex.Message); }
            }
        }
    }

    public class DemoMonitor
    {
        public string Name { get; set; }
        public string MonitorId { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public int Hz { get; set; }
        public bool Primary { get; set; }
        public bool Enabled { get; set; }
        public int Brightness { get; set; }
        public int Dimming { get; set; }
        public bool BrightnessOn { get; set; }
        public int OrientIndex { get; set; }
        public string Mode { get; set; }

        public DemoMonitor()
        {
            Name = "FullHD";
            MonitorId = "DEMO-1";
            Width = 1920;
            Height = 1080;
            Hz = 60;
            X = 0;
            Y = 0;
            Primary = true;
            Enabled = true;
            Brightness = 100;
            Dimming = 100;
            BrightnessOn = true;
            OrientIndex = 0;
            Mode = "extend";
        }

        public DemoMonitor Clone()
        {
            return new DemoMonitor
            {
                Name = this.Name,
                MonitorId = this.MonitorId,
                X = this.X,
                Y = this.Y,
                Width = this.Width,
                Height = this.Height,
                Hz = this.Hz,
                Primary = this.Primary,
                Enabled = this.Enabled,
                Brightness = this.Brightness,
                Dimming = this.Dimming,
                BrightnessOn = this.BrightnessOn,
                OrientIndex = this.OrientIndex,
                Mode = this.Mode
            };
        }
    }

    public static class DemoData
    {
        public static readonly List<DemoMonitor> Monitors = new List<DemoMonitor>();
        public static readonly List<Scheme> Schemes = new List<Scheme>();
        public static readonly List<WindowLayout> WindowLayouts = new List<WindowLayout>();
        public static readonly List<ProfileBinding> Profiles = new List<ProfileBinding>();
        public static readonly List<string> IconLayouts = new List<string>();
        public static readonly List<EventBinding> Events = new List<EventBinding>();
        public static readonly List<HotkeyBinding> Hotkeys = new List<HotkeyBinding>();
        public static readonly List<string> LogLines = new List<string>();
        // Геометрия демо-схем в памяти: формат Scheme не меняется.
        public static readonly Dictionary<string, List<DemoMonitor>> SchemeMonitors =
            new Dictionary<string, List<DemoMonitor>>(StringComparer.OrdinalIgnoreCase);

        public static void Notify() { DemoMode.NotifyChanged(); }

        public static List<DemoMonitor> CloneMonitors(IEnumerable<DemoMonitor> source)
        {
            var res = new List<DemoMonitor>();
            if (source == null) return res;
            foreach (DemoMonitor m in source) if (m != null) res.Add(m.Clone());
            return res;
        }

        public static void SetSchemeMonitors(string name, IEnumerable<DemoMonitor> mons)
        {
            if (string.IsNullOrEmpty(name)) return;
            SchemeMonitors[name] = CloneMonitors(mons);
        }

        public static void ResetToDefaults()
        {
            Monitors.Clear();
            Monitors.Add(new DemoMonitor { Name = "FullHD", MonitorId = "DEMO-1", X = 0, Y = 0, Width = 1920, Height = 1080, Hz = 60, Primary = true, Enabled = true, Brightness = 80, Dimming = 100 });
            Monitors.Add(new DemoMonitor { Name = "DEMO-2", MonitorId = "DEMO-2", X = 1920, Y = 0, Width = 1920, Height = 1080, Hz = 60, Primary = false, Enabled = true, Brightness = 70, Dimming = 100 });

            SchemeMonitors.Clear();
            Schemes.Clear();
            List<DemoMonitor> work = CloneMonitors(Monitors);
            Schemes.Add(MakeScheme("Демо: Работа", work.ToArray()));
            SetSchemeMonitors("Демо: Работа", work);

            var cinema = new List<DemoMonitor>();
            cinema.Add(new DemoMonitor { Name = "FullHD", MonitorId = "DEMO-1", X = 0, Y = 0, Width = 2560, Height = 1080, Hz = 120, Primary = true, Enabled = true, Brightness = 30, Dimming = 60 });
            cinema.Add(new DemoMonitor { Name = "DEMO-2", MonitorId = "DEMO-2", X = 2560, Y = 0, Width = 1920, Height = 1080, Hz = 60, Primary = false, Enabled = false, Brightness = 30, Dimming = 60 });
            Schemes.Add(MakeScheme("Демо: Кино", cinema.ToArray()));
            SetSchemeMonitors("Демо: Кино", cinema);

            var stream = new List<DemoMonitor>();
            stream.Add(new DemoMonitor { Name = "FullHD", MonitorId = "DEMO-1", X = -1920, Y = 0, Width = 1920, Height = 1080, Hz = 60, Primary = false, Enabled = true, Brightness = 100, Dimming = 100 });
            stream.Add(new DemoMonitor { Name = "DEMO-2", MonitorId = "DEMO-2", X = 0, Y = 0, Width = 2560, Height = 1080, Hz = 120, Primary = true, Enabled = true, Brightness = 50, Dimming = 80 });
            stream.Add(new DemoMonitor { Name = "DEMO-3", MonitorId = "DEMO-3", X = 2560, Y = 0, Width = 1920, Height = 1080, Hz = 144, Primary = false, Enabled = true, Brightness = 40, Dimming = 80 });
            Schemes.Add(MakeScheme("Демо: Стриминг", stream.ToArray()));
            SetSchemeMonitors("Демо: Стриминг", stream);

            WindowLayouts.Clear();
            WindowLayouts.Add(MakeWindowLayout("Демо: Работа", 3, "MoveOnly", true));
            WindowLayouts.Add(MakeWindowLayout("Демо: Общение", 2, "OpenAndMove", false));
            WindowLayouts.Add(MakeWindowLayout("Демо: Стриминг", 4, "MoveOnly", true));

            Profiles.Clear();
            Profiles.Add(new ProfileBinding { name = "Демо: Утро", scheme = "Демо: Работа", icons = "Демо: Рабочий", windows = "Демо: Работа", applyScheme = true, applyIcons = true, applyWindows = true, applyBrightness = true, applyDimming = true, applyLayout = true });
            Profiles.Add(new ProfileBinding { name = "Демо: Вечер", scheme = "Демо: Кино", icons = "Демо: Чистый", windows = "Демо: Общение", applyScheme = true, applyIcons = true, applyWindows = true, applyBrightness = true, applyDimming = true, applyLayout = false });
            Profiles.Add(new ProfileBinding { name = "Демо: Стриминг", scheme = "Демо: Стриминг", icons = "Демо: Стриминг", windows = "Демо: Стриминг", applyScheme = true, applyIcons = true, applyWindows = true, applyBrightness = false, applyDimming = true, applyLayout = true });

            IconLayouts.Clear();
            IconLayouts.Add("Демо: Рабочий");
            IconLayouts.Add("Демо: Чистый");
            IconLayouts.Add("Демо: Стриминг");

            Events.Clear();
            Events.Add(new EventBinding { type = "process", scheme = "Демо: Работа", enabled = false, param = "notepad.exe" });
            Events.Add(new EventBinding { type = "monitor", scheme = "Демо: Кино", enabled = false, param = "", monitorMode = "connect" });
            Events.Add(new EventBinding { type = "process", scheme = "Демо: Стриминг", enabled = false, param = "obs64.exe" });

            Hotkeys.Clear();
            Hotkeys.Add(new HotkeyBinding { combo = "Ctrl+Alt+1", scheme = "Демо: Работа", icons = "-", windows = "-", enabled = false, profileMode = true, profile = "Демо: Утро", profileScheme = true, profileIcons = true, profileWindows = true });
            Hotkeys.Add(new HotkeyBinding { combo = "Ctrl+Alt+2", scheme = "Демо: Кино", icons = "-", windows = "-", enabled = false, profileMode = true, profile = "Демо: Вечер", profileScheme = true, profileIcons = true, profileWindows = true });
            Hotkeys.Add(new HotkeyBinding { combo = "Ctrl+Alt+3", scheme = "Демо: Стриминг", icons = "-", windows = "-", enabled = false, profileMode = true, profile = "Демо: Стриминг", profileScheme = true, profileIcons = true, profileWindows = true });

            LogLines.Clear();
            AddLog("Демо-режим включён (данные в памяти).");
        }

        public static void FillSample()
        {
            Monitors.Clear();
            Monitors.Add(new DemoMonitor { Name = "HKM2570", MonitorId = "DEMO-1", X = 0, Y = 0, Width = 2560, Height = 1080, Hz = 120, Primary = true, Enabled = true });
            Monitors.Add(new DemoMonitor { Name = "LGD061E", MonitorId = "DEMO-2", X = 2560, Y = 0, Width = 1920, Height = 1080, Hz = 144, Primary = false, Enabled = true });
            Monitors.Add(new DemoMonitor { Name = "RTK0012", MonitorId = "DEMO-3", X = 4480, Y = 0, Width = 1920, Height = 1080, Hz = 60, Primary = false, Enabled = true });
            AddLog("Заполнен пример: 3 монитора.");
            Notify();
        }

        // Демо-мониторы в том же типе, что и реальный снимок MonitorService.GetMonitors.
        public static List<MonitorInfo> ToMonitorInfos(bool includeDisabled)
        {
            var res = new List<MonitorInfo>();
            foreach (DemoMonitor m in Monitors)
            {
                if (m == null) continue;
                if (!includeDisabled && !m.Enabled) continue;
                var mi = new MonitorInfo
                {
                    Name = m.Name ?? "",
                    MonitorId = m.MonitorId ?? "",
                    ShortId = m.MonitorId ?? "",
                    MonitorName = m.Name ?? "",
                    PosX = m.X,
                    PosY = m.Y,
                    Width = m.Width,
                    Height = m.Height,
                    Freq = m.Hz,
                    Primary = m.Primary,
                    Active = m.Enabled,
                    Disconnected = false,
                    DpiScale = 100,
                    HasMode = true,
                    HasPosition = true,
                    ResolutionText = m.Width + "x" + m.Height,
                    PositionText = m.X + ", " + m.Y,
                    FrequencyText = m.Hz.ToString() + " Гц",
                    OrientationText = m.OrientIndex == 1 ? "90 Degrees" :
                                      m.OrientIndex == 2 ? "180 Degrees" :
                                      m.OrientIndex == 3 ? "270 Degrees" : "Default"
                };
                res.Add(mi);
            }
            return res;
        }

        static bool SameMonitor(DemoMonitor m, MonitorRef r)
        {
            if (m == null || r == null) return false;
            if (!string.IsNullOrEmpty(r.monitorId) && string.Equals(m.MonitorId, r.monitorId, StringComparison.OrdinalIgnoreCase)) return true;
            if (!string.IsNullOrEmpty(r.shortId) && string.Equals(m.MonitorId, r.shortId, StringComparison.OrdinalIgnoreCase)) return true;
            return string.Equals(m.Name, r.name, StringComparison.OrdinalIgnoreCase);
        }

        static int Clamp(int v) { return v < 0 ? 0 : (v > 100 ? 100 : v); }

        // Применение демо-схемы: меняет геометрию мониторов и яркость/затемнение.
        public static void ApplyScheme(Scheme s, bool applyBrightness, bool applyDimming, bool applyLayout)
        {
            if (s == null) return;
            if (applyLayout && SchemeMonitors.ContainsKey(s.name))
            {
                Monitors.Clear();
                Monitors.AddRange(CloneMonitors(SchemeMonitors[s.name]));
            }
            foreach (DemoMonitor mon in Monitors)
            {
                foreach (MonitorRef r in s.monitors)
                {
                    if (!SameMonitor(mon, r)) continue;
                    if (applyBrightness && r.brightness.HasValue) mon.Brightness = Clamp(r.brightness.Value);
                    if (applyDimming && r.dimming.HasValue) mon.Dimming = Clamp(r.dimming.Value);
                    if (!r.enabled) mon.Enabled = false;
                    if (r.primary)
                    {
                        foreach (DemoMonitor other in Monitors) other.Primary = false;
                        mon.Primary = true;
                        mon.Enabled = true;
                    }
                    break;
                }
            }
            AddLog("Применена схема: «" + s.name + "» (демо-мониторы обновлены).");
            Notify();
        }

        public static void AddLog(string message)
        {
            string line = DateTime.Now.ToString("HH:mm:ss") + " " + DemoMode.StatusPrefix + message;
            LogLines.Add(line);
            if (LogLines.Count > 100) LogLines.RemoveAt(0);
        }

        public static string LogText()
        {
            return string.Join(Environment.NewLine, LogLines.ToArray());
        }

        static Scheme MakeScheme(string name, params DemoMonitor[] mons)
        {
            var s = new Scheme();
            s.name = name;
            s.created = "2026-12-18 10:00";
            s.order = 0;
            s.monitors = new List<MonitorRef>();
            for (int i = 0; i < mons.Length; i++)
            {
                DemoMonitor m = mons[i];
                s.monitors.Add(new MonitorRef
                {
                    name = m.Name,
                    shortId = m.MonitorId,
                    monitorId = m.MonitorId,
                    summary = m.Name + "  " + m.Width + "×" + m.Height + " @" + m.Hz + " Hz  " + m.X + ", " + m.Y,
                    enabled = m.Enabled,
                    primary = m.Primary,
                    brightness = m.Brightness,
                    dimming = m.Dimming,
                    mode = "extend",
                    mirrorSource = null
                });
            }
            s.applyBrightness = true;
            s.applyDimming = true;
            return s;
        }

        static WindowLayout MakeWindowLayout(string name, int count, string mode, bool rememberMinimized)
        {
            var l = new WindowLayout();
            l.Name = name;
            l.SavedAt = "2026-12-18 10:00";
            l.Mode = mode;
            l.RememberMinimized = rememberMinimized;
            l.Windows = new List<WindowEntry>();
            if (count >= 1) l.Windows.Add(new WindowEntry { Proc = "Code", Title = "Visual Studio Code", Path = "", Monitor = "FullHD", X = 40, Y = 40, Width = 1200, Height = 800, Minimized = false, Maximized = false, Desktop = 0 });
            if (count >= 2) l.Windows.Add(new WindowEntry { Proc = "chrome", Title = "Браузер", Path = "", Monitor = "FullHD", X = 200, Y = 120, Width = 1100, Height = 760, Minimized = false, Maximized = false, Desktop = 0 });
            if (count >= 3) l.Windows.Add(new WindowEntry { Proc = "WindowsTerminal", Title = "Терминал", Path = "", Monitor = "FullHD", X = 120, Y = 220, Width = 900, Height = 500, Minimized = false, Maximized = false, Desktop = 0 });
            if (count >= 4) l.Windows.Add(new WindowEntry { Proc = "obs64", Title = "OBS Studio", Path = "", Monitor = "DEMO-2", X = 1960, Y = 60, Width = 1280, Height = 720, Minimized = true, Maximized = false, Desktop = 0 });
            return l;
        }
    }
}
