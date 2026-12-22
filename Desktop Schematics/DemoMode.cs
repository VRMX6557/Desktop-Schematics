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
                    DemoData.ResetToDefaults();
                    _clickCount = 0;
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
                    _clickCount = 0;
                    changed = true;
                }
            }
            if (changed) RaiseChanged();
        }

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
                Enabled = this.Enabled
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

        public static void ResetToDefaults()
        {
            Monitors.Clear();
            Monitors.Add(new DemoMonitor
            {
                Name = "FullHD",
                MonitorId = "DEMO-1",
                X = 0,
                Y = 0,
                Width = 1920,
                Height = 1080,
                Hz = 60,
                Primary = true,
                Enabled = true
            });

            Schemes.Clear();
            Schemes.Add(MakeScheme("Демо: Работа"));
            Schemes.Add(MakeScheme("Демо: Кино"));

            WindowLayouts.Clear();
            WindowLayouts.Add(MakeWindowLayout("Демо: Работа", 3));
            WindowLayouts.Add(MakeWindowLayout("Демо: Общение", 2));

            Profiles.Clear();
            Profiles.Add(new ProfileBinding { name = "Демо: Утро", scheme = "Демо: Работа", icons = "Демо: Рабочий", windows = "Демо: Работа", applyScheme = true, applyIcons = true, applyWindows = true, applyBrightness = true, applyDimming = true, applyLayout = true });
            Profiles.Add(new ProfileBinding { name = "Демо: Вечер", scheme = "Демо: Кино", icons = "Демо: Чистый", windows = "Демо: Общение", applyScheme = true, applyIcons = true, applyWindows = true, applyBrightness = true, applyDimming = true, applyLayout = true });

            IconLayouts.Clear();
            IconLayouts.Add("Демо: Рабочий");
            IconLayouts.Add("Демо: Чистый");

            Events.Clear();
            Events.Add(new EventBinding { type = "process", scheme = "Демо: Работа", enabled = false, param = "notepad.exe" });
            Events.Add(new EventBinding { type = "monitor", scheme = "Демо: Кино", enabled = false, param = "", monitorMode = "connect" });

            Hotkeys.Clear();
            Hotkeys.Add(new HotkeyBinding { combo = "Ctrl+Alt+1", scheme = "Демо: Работа", icons = "-", windows = "-", enabled = false, profileMode = true, profile = "Демо: Утро", profileScheme = true, profileIcons = true, profileWindows = true });
            Hotkeys.Add(new HotkeyBinding { combo = "Ctrl+Alt+2", scheme = "Демо: Кино", icons = "-", windows = "-", enabled = false, profileMode = true, profile = "Демо: Вечер", profileScheme = true, profileIcons = true, profileWindows = true });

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

        static Scheme MakeScheme(string name)
        {
            var s = new Scheme();
            s.name = name;
            s.created = "2026-12-18 10:00";
            s.order = 0;
            s.monitors = new List<MonitorRef>();
            s.monitors.Add(new MonitorRef
            {
                name = "FullHD",
                shortId = "DEMO-1",
                monitorId = "DEMO-1",
                summary = "FullHD  1920×1080 @60 Hz  0, 0",
                enabled = true,
                primary = true,
                brightness = 100,
                dimming = 100,
                mode = "extend",
                mirrorSource = null
            });
            s.applyBrightness = true;
            s.applyDimming = true;
            return s;
        }

        static WindowLayout MakeWindowLayout(string name, int count)
        {
            var l = new WindowLayout();
            l.Name = name;
            l.SavedAt = "2026-12-18 10:00";
            l.Mode = "MoveOnly";
            l.RememberMinimized = true;
            l.Windows = new List<WindowEntry>();
            if (count >= 1) l.Windows.Add(new WindowEntry { Proc = "Code", Title = "Visual Studio Code", Path = "", Monitor = "FullHD", X = 40, Y = 40, Width = 1200, Height = 800, Minimized = false, Maximized = false, Desktop = 0 });
            if (count >= 2) l.Windows.Add(new WindowEntry { Proc = "chrome", Title = "Браузер", Path = "", Monitor = "FullHD", X = 200, Y = 120, Width = 1100, Height = 760, Minimized = false, Maximized = false, Desktop = 0 });
            if (count >= 3) l.Windows.Add(new WindowEntry { Proc = "WindowsTerminal", Title = "Терминал", Path = "", Monitor = "FullHD", X = 120, Y = 220, Width = 900, Height = 500, Minimized = false, Maximized = false, Desktop = 0 });
            return l;
        }
    }
}
