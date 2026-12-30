using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows;

namespace MonitorPresets
{
    // Этап 5: снимок состояния рабочего стола до применения (мониторы, значки, окна).
    public class UndoCapture
    {
        public string label = "";
        public string savedAt = "";
        public List<MonitorRef> monitors;
        public string iconsText;
        public WindowLayout windows;
        public bool demo;
        public List<DemoMonitor> demoMonitors;
    }

    public class UndoStackFile
    {
        public int version = 1;
        public List<UndoCapture> entries = new List<UndoCapture>();
    }

    // Стек последних применений на диске: app.undo.json (до 5 записей).
    public static class UndoStore
    {
        public const int MaxEntries = 5;
        const string UndoFileName = "app.undo.json";

        static readonly object Sync = new object();
        static readonly JavaScriptSerializer Js = new JavaScriptSerializer();
        static List<UndoCapture> entries;
        static bool loaded;

        public static event Action Changed;

        public static string FilePath
        {
            get { return Path.Combine(Tools.Root, UndoFileName); }
        }

        static void EnsureLoaded()
        {
            if (loaded) return;
            loaded = true;
            entries = new List<UndoCapture>();
            try
            {
                if (!File.Exists(FilePath)) return;
                UndoStackFile data = Js.Deserialize<UndoStackFile>(File.ReadAllText(FilePath));
                if (data != null && data.entries != null)
                {
                    foreach (UndoCapture e in data.entries)
                        if (e != null) entries.Add(e);
                    while (entries.Count > MaxEntries) entries.RemoveAt(0);
                }
            }
            catch (Exception ex)
            {
                Log.Write("undo load error: " + ex.Message);
                entries = new List<UndoCapture>();
            }
        }

        static void SaveLocked()
        {
            try
            {
                UndoStackFile data = new UndoStackFile();
                data.entries.AddRange(entries);
                Tools.WriteTextAtomic(FilePath, Js.Serialize(data), new UTF8Encoding(false));
            }
            catch (Exception ex) { Log.Write("undo save error: " + ex.Message); }
        }

        static void RaiseChanged()
        {
            Action h = Changed;
            if (h == null) return;
            try { h(); }
            catch (Exception ex) { Log.Write("undo Changed error: " + ex.Message); }
        }

        public static bool CanUndo
        {
            get { lock (Sync) { EnsureLoaded(); return entries.Count > 0; } }
        }

        public static string TopLabel
        {
            get
            {
                lock (Sync)
                {
                    EnsureLoaded();
                    return entries.Count == 0 ? "" : (entries[entries.Count - 1].label ?? "");
                }
            }
        }

        public static int Count
        {
            get { lock (Sync) { EnsureLoaded(); return entries.Count; } }
        }

        // Сброс кеша (для тестов/смены режима).
        public static void Reload()
        {
            lock (Sync) { loaded = false; entries = null; }
            RaiseChanged();
        }

        public static void Clear()
        {
            lock (Sync) { EnsureLoaded(); entries.Clear(); SaveLocked(); }
            RaiseChanged();
        }

        // Короткое имя действия для пилюли «Отменить: <label>».
        public static string LabelFor(string source, string schemeName, string iconLayout, string windowLayout)
        {
            string s = (source ?? "").Trim();
            if (s.StartsWith("Профиль", StringComparison.OrdinalIgnoreCase))
            {
                int c = s.IndexOf(':');
                if (c >= 0)
                {
                    string name = s.Substring(c + 1).Trim();
                    if (name.Length > 0) return Loc.T("профиль") + " «" + name + "»";
                }
            }
            if (s.Length > 0 && s != "tray" && s != "tray icons" && s != "phone" && s != "scheme")
                return s;
            if (!string.IsNullOrEmpty(schemeName)) return Loc.T("схема") + " «" + schemeName + "»";
            if (!string.IsNullOrEmpty(iconLayout)) return Loc.T("значки") + " «" + iconLayout + "»";
            if (!string.IsNullOrEmpty(windowLayout) && windowLayout != "-") return Loc.T("окна") + " «" + windowLayout + "»";
            return Loc.T("раскладка");
        }

        public static UndoCapture Capture(string label, bool captureMonitors, bool captureIcons, bool captureWindows)
        {
            UndoCapture cap = new UndoCapture
            {
                label = label ?? "",
                savedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                demo = DemoMode.Enabled
            };
            try
            {
                if (DemoMode.Enabled)
                {
                    if (captureMonitors) cap.demoMonitors = DemoData.CloneMonitors(DemoData.Monitors);
                    return cap;
                }
                if (captureMonitors) cap.monitors = CaptureMonitors();
                if (captureIcons)
                {
                    List<DokEntry> icons = DesktopIcons.CaptureIcons();
                    if (icons != null && icons.Count > 0) cap.iconsText = DokLayout.Write(icons);
                }
                if (captureWindows)
                {
                    WindowLayout wl = WindowLayoutStore.CaptureSnapshot();
                    if (wl != null && wl.Windows != null && wl.Windows.Count > 0) cap.windows = wl;
                }
            }
            catch (Exception ex)
            {
                Log.Write("undo capture error: " + ex.Message);
            }
            return cap;
        }

        static List<MonitorRef> CaptureMonitors()
        {
            var res = new List<MonitorRef>();
            List<MonitorInfo> mons = MonitorService.GetMonitors();
            foreach (MonitorInfo m in mons)
            {
                if (m == null || string.IsNullOrEmpty(m.Name)) continue;
                var r = new MonitorRef
                {
                    name = m.Name,
                    shortId = m.ShortId ?? "",
                    monitorId = m.MonitorId ?? "",
                    summary = m.Summary,
                    enabled = m.Active,
                    primary = m.Primary,
                    mode = MirrorSchemePlanner.ExtendMode
                };
                try
                {
                    if (DisplayService.GetBrightnessKind(m) != BrightnessKind.None)
                        r.brightness = DisplayService.GetBrightness(m);
                }
                catch (Exception ex) { Log.Write("undo capture brightness error: " + ex.Message); }
                try { r.dimming = DimOverlayManager.GetDimming(m); }
                catch (Exception ex) { Log.Write("undo capture dimming error: " + ex.Message); }
                res.Add(r);
            }
            return res;
        }

        static bool HasPayload(UndoCapture c)
        {
            if (c == null) return false;
            if (c.monitors != null && c.monitors.Count > 0) return true;
            if (!string.IsNullOrEmpty(c.iconsText)) return true;
            if (c.windows != null && c.windows.Windows != null && c.windows.Windows.Count > 0) return true;
            if (c.demoMonitors != null && c.demoMonitors.Count > 0) return true;
            return false;
        }

        public static void Push(UndoCapture capture)
        {
            if (!HasPayload(capture)) return;
            lock (Sync)
            {
                EnsureLoaded();
                entries.Add(capture);
                while (entries.Count > MaxEntries) entries.RemoveAt(0);
                SaveLocked();
            }
            Log.Write("undo push: " + capture.label + " (" + Count + "/" + MaxEntries + ")");
            RaiseChanged();
        }

        static int Clamp(int v) { return v < 0 ? 0 : (v > 100 ? 100 : v); }

        static List<MonitorRef> CloneMonitors(List<MonitorRef> src)
        {
            var res = new List<MonitorRef>();
            if (src == null) return res;
            foreach (MonitorRef m in src)
            {
                if (m == null) continue;
                res.Add(new MonitorRef
                {
                    name = m.name, shortId = m.shortId, monitorId = m.monitorId, summary = m.summary,
                    enabled = m.enabled, primary = m.primary, brightness = m.brightness,
                    dimming = m.dimming, mode = m.mode, mirrorSource = m.mirrorSource
                });
            }
            return res;
        }

        static void ApplyMonitorValues(List<MonitorRef> mons)
        {
            List<MonitorInfo> current = MonitorService.GetMonitors();
            foreach (MonitorRef m in mons)
            {
                MonitorInfo mi = null;
                if (!string.IsNullOrEmpty(m.monitorId))
                    foreach (MonitorInfo info in current)
                        if (string.Equals(info.MonitorId, m.monitorId, StringComparison.Ordinal)) { mi = info; break; }
                if (mi == null && !string.IsNullOrEmpty(m.name))
                    foreach (MonitorInfo info in current)
                        if (string.Equals(info.Name, m.name, StringComparison.Ordinal)) { mi = info; break; }
                if (mi == null && !string.IsNullOrEmpty(m.shortId))
                    foreach (MonitorInfo info in current)
                        if (string.Equals(info.ShortId, m.shortId, StringComparison.Ordinal)) { mi = info; break; }
                if (mi == null || !m.enabled) continue;
                if (m.brightness.HasValue)
                {
                    try { DisplayService.SetBrightness(mi, Clamp(m.brightness.Value)); }
                    catch (Exception ex) { Log.Write("undo brightness error: " + ex.Message); }
                }
                if (m.dimming.HasValue)
                {
                    int dim = Clamp(m.dimming.Value);
                    if (Application.Current != null)
                        Application.Current.Dispatcher.Invoke(delegate { DimOverlayManager.Show(mi, dim); });
                }
            }
            if (Application.Current != null)
                Application.Current.Dispatcher.Invoke(delegate { DimOverlayManager.UpdateFocused(); });
        }

        static void Restore(UndoCapture e)
        {
            if (e.demo)
            {
                if (e.demoMonitors != null)
                {
                    DemoData.Monitors.Clear();
                    DemoData.Monitors.AddRange(DemoData.CloneMonitors(e.demoMonitors));
                    DemoData.AddLog("Отмена последнего применения (демо).");
                    DemoData.Notify();
                }
                return;
            }
            if (e.monitors != null && e.monitors.Count > 0)
            {
                var s = new Scheme
                {
                    name = "__undo__",
                    created = "",
                    monitors = CloneMonitors(e.monitors),
                    applyBrightness = true,
                    applyDimming = true
                };
                MonitorService.ApplyScheme(s);
                ApplyMonitorValues(s.monitors);
            }
            if (!string.IsNullOrEmpty(e.iconsText))
            {
                List<DokEntry> icons = DokLayout.Parse(e.iconsText);
                if (icons.Count > 0) DesktopIcons.RestoreEntries(icons);
            }
            if (e.windows != null && e.windows.Windows != null && e.windows.Windows.Count > 0)
                WindowLayoutStore.Restore(e.windows);
        }

        // Восстановление сохранённого снимка без изменения стека Undo (гостевой режим).
        public static void RestoreCapture(UndoCapture cap)
        {
            if (cap == null) return;
            Restore(cap);
        }

        public static bool TryUndo(Action<string> onFinished)
        {
            UndoCapture top = null;
            lock (Sync)
            {
                EnsureLoaded();
                if (entries.Count > 0) top = entries[entries.Count - 1];
            }
            if (top == null) return false;
            if (!App.TryBeginApply("undo"))
            {
                Log.Write("undo skipped (busy)");
                if (onFinished != null) onFinished(Loc.T("Применение уже выполняется, подождите."));
                return false;
            }
            Task.Run(delegate
            {
                string result = "";
                bool ok = false;
                try
                {
                    Restore(top);
                    ok = true;
                }
                catch (Exception ex)
                {
                    Log.Write("undo error: " + ex);
                    result = Loc.T("ОШИБКА: ") + ex.Message;
                }
                finally
                {
                    App.EndApply();
                }
                if (ok)
                {
                    lock (Sync)
                    {
                        EnsureLoaded();
                        if (entries.Count > 0) entries.RemoveAt(entries.Count - 1);
                        SaveLocked();
                    }
                    result = Loc.T("Отменено: ") + top.label;
                    Log.Write("undo applied: " + top.label);
                    RaiseChanged();
                }
                if (onFinished != null)
                {
                    try
                    {
                        if (Application.Current != null)
                            Application.Current.Dispatcher.Invoke(delegate { onFinished(result); });
                    }
                    catch (Exception ex) { Log.Write("undo callback error: " + ex.Message); }
                }
            });
            return true;
        }
    }
}
