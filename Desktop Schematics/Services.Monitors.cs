using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web.Script.Serialization;

namespace MonitorPresets
{
    // ============================ MonitorService ============================
    // Мониторы и значки — нативно через Win32 (DisplayNative + SysListView32).
    // Без сторонних утилит native Win32.
    public static partial class MonitorService
    {
        public static void Run(string exe, string args) { Run(exe, args, true); }

        public static void Run(string exe, string args, bool log)
        {
            if (string.IsNullOrEmpty(exe) || !File.Exists(exe))
                throw new FileNotFoundException("Не найден исполняемый файл: " + exe);
            if (log) Log.Write("RUN: " + exe + " " + args);
            var psi = new ProcessStartInfo(exe, args);
            psi.UseShellExecute = true;
            psi.WorkingDirectory = Path.GetDirectoryName(exe) ?? "";
            using (var p = Process.Start(psi))
            {
                if (p == null) throw new InvalidOperationException("Не удалось запустить: " + exe);
                if (!p.WaitForExit(60000))
                {
                    try { p.Kill(); } catch (Exception ex) { Log.Write("process kill after timeout error: " + ex.Message); }
                    Log.Write("TIMEOUT: " + exe);
                }
            }
        }

        // -------- native monitor snapshot --------
        public static List<MonitorInfo> GetMonitors()
        {
            return GetMonitors(false);
        }

        public static List<MonitorInfo> GetMonitors(bool includeDisabled)
        {
            if (DemoMode.Enabled) return DemoData.ToMonitorInfos(includeDisabled);
            var list = new List<MonitorInfo>();
            List<MonitorInfo> captured;
            try { captured = NativeDisplayCapture.CaptureMonitors(); }
            catch (Exception ex) { Log.Write("native capture error: " + ex); captured = new List<MonitorInfo>(); }

            foreach (MonitorInfo mi in captured)
            {
                if (mi == null) continue;
                // Отсоединённый кабель и устройства без физического подключения
                // не берём в редактор и не применяем.
                if (mi.Disconnected || (mi.Name.Length > 0 && !DisplayDevices.IsConnected(mi.Name)))
                {
                    Log.Write("пропущен отсоединённый монитор: " + mi.Name);
                    continue;
                }
                if (!includeDisabled && !mi.Active) continue;
                list.Add(mi);
            }
            // CH-01: one MonitorInfo per physical monitor after all filters.
            List<MonitorInfo> result = DedupMonitorInfos(list);
            if (list.Count == 0)
                Log.Write("WARNING: native capture reported no monitors. Display state may be unsupported.");
            Log.Write("captured " + result.Count + " monitors");
            return result;
        }

        // CH-01: dedup to one MonitorInfo per physical monitor.
        // Key OrdinalIgnoreCase: MonitorId if non-empty; else ShortId; else Name.
        // Prefer active + valid mode + connected; keep disabled-but-connected;
        // filter Disconnected. No invented identity/mode/position.
        public static List<MonitorInfo> DedupMonitorInfos(IEnumerable<MonitorInfo> input)
        {
            var result = new List<MonitorInfo>();
            if (input == null) return result;
            var seen = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (MonitorInfo mi in input)
            {
                if (mi == null) continue;
                if (mi.Disconnected) continue;   // filter disconnected
                string key = NativeDisplayCapture.MonitorKey(mi.MonitorId, mi.ShortId, mi.Name);
                int idx;
                if (seen.TryGetValue(key, out idx))
                    result[idx] = NativeDisplayCapture.PreferMonitor(result[idx], mi);
                else
                {
                    seen[key] = result.Count;
                    result.Add(mi);
                }
            }
            // CH-01: Primary only when active and not disconnected.
            for (int i = 0; i < result.Count; i++)
            {
                MonitorInfo m = result[i];
                bool primary = m.Primary;
                bool active = m.Active;
                m.Primary = primary && active;            // Primary && active
                m.Primary = m.Primary && !m.Disconnected; // Primary && !disconnected
            }
            return result;
        }

        // CH-01 key exposed for SchemeLayout / editor; OrdinalIgnoreCase applied by caller.
        public static string MonitorKey(string monitorId, string shortId, string name)
        {
            return NativeDisplayCapture.MonitorKey(monitorId, shortId, name);
        }

        // -------- native commands (ChangeDisplaySettingsEx; no third-party tools) --------
        public static void Enable(string ids)
        {
            if (DemoMode.Enabled) { Log.Write("DEMO Enable blocked: " + ids); return; }
            List<string> devices = ResolveIds(ids);
            if (devices.Count == 0) { Log.Write("skip enable: пустой идентификатор"); return; }
            foreach (string device in devices) EnableDevice(device);
            DisplayNative.ResetDisplays(null);
        }

        public static void Disable(string ids)
        {
            if (DemoMode.Enabled) { Log.Write("DEMO Disable blocked: " + ids); return; }
            List<string> devices = ResolveIds(ids);
            if (devices.Count == 0) { Log.Write("skip disable: пустой идентификатор"); return; }
            foreach (string device in devices) DisableDevice(device);
            DisplayNative.ResetDisplays(null);
        }

        public static void SetPrimary(string id)
        {
            if (DemoMode.Enabled) { Log.Write("DEMO SetPrimary blocked: " + id); return; }
            string target = FindDeviceName(id);
            if (string.IsNullOrEmpty(target)) { Log.Write("SetPrimary: неизвестный монитор: " + id); return; }
            try
            {
                List<MonitorInfo> raw = NativeDisplayCapture.CaptureMonitors();
                int tx = 0, ty = 0;
                MonitorInfo tm = raw.FirstOrDefault(m => m != null && m.Active && !m.Disconnected && string.Equals(m.Name, target, StringComparison.OrdinalIgnoreCase));
                if (tm != null) { tx = tm.PosX; ty = tm.PosY; }

                // Главный монитор должен стоять в (0,0); остальные сдвигаем,
                // сохраняя взаимное расположение.
                NativeDisplay.DEVMODE tdm = DisplayNative.ReadDevMode(target);
                tdm.dmPositionX = 0; tdm.dmPositionY = 0;
                tdm.dmFields |= DisplayNative.DM_POSITION;
                DisplayNative.ChangeDisplay(target, ref tdm,
                    DisplayNative.CDS_UPDATEREGISTRY | DisplayNative.CDS_NORESET | DisplayNative.CDS_SET_PRIMARY);

                foreach (MonitorInfo m in raw)
                {
                    if (m == null || string.IsNullOrEmpty(m.Name)) continue;
                    if (!m.Active || m.Disconnected) continue;
                    if (string.Equals(m.Name, target, StringComparison.OrdinalIgnoreCase)) continue;
                    NativeDisplay.DEVMODE dm = DisplayNative.ReadDevMode(m.Name);
                    dm.dmPositionX -= tx; dm.dmPositionY -= ty;
                    dm.dmFields |= DisplayNative.DM_POSITION;
                    DisplayNative.ChangeDisplay(m.Name, ref dm, DisplayNative.CDS_UPDATEREGISTRY | DisplayNative.CDS_NORESET);
                }
                DisplayNative.ResetDisplays(null);
            }
            catch (Exception ex) { Log.Write("SetPrimary error: " + ex); }
        }

        public static void SetMonitors(string args)
        {
            try
            {
                List<MonitorSetting> settings = ParseSetMonitorsArgs(args);
                ApplySettings(settings, true);
            }
            catch (Exception ex) { Log.Write("SetMonitors error: " + ex); }
        }

        public static void LoadConfig(string path)
        {
            try
            {
                List<MonitorSetting> settings = ParseCfgSettings(path);
                ApplySettings(settings, false);
            }
            catch (Exception ex) { Log.Write("LoadConfig error: " + ex); }
        }

        public static void SaveConfig(string path)
        {
            try { WriteCfg(path, GetMonitors()); }
            catch (Exception ex) { Log.Write("SaveConfig error: " + ex); }
        }

        // Системный DisplaySwitch /extend сохраняется (костыль Windows 11 24H2):
        // без сброса Windows игнорирует смену дисплеев. DisplaySwitch.exe, не .
        public static void Extend()
        {
            if (DemoMode.Enabled) { Log.Write("DEMO Extend blocked"); return; }
            Run(Environment.SystemDirectory + "\\DisplaySwitch.exe", "/extend");
        }

        // -------- apply preset (blocking; call from background thread) --------
        // Вместо слепых пауз после каждой команды опрашиваем реальное состояние
        // мониторов и переходим дальше, как только цель достигнута.
        // Шаги, для которых состояние уже нужное, полностью пропускаются.

        public const string MirrorAppliedMessage = "mode=mirror applied; native verification re-query";

        public static bool HasMirror(IEnumerable<EditableMonitor> mons)
        {
            if (mons == null) return false;
            foreach (EditableMonitor em in mons)
                if (em != null && MirrorSchemePlanner.IsMirror(em.Mode)) return true;
            return false;
        }

        public static bool HasMirror(IEnumerable<CfgMonitor> mons)
        {
            if (mons == null) return false;
            foreach (CfgMonitor cm in mons)
                if (cm != null && MirrorSchemePlanner.IsMirror(cm.Mode)) return true;
            return false;
        }

        public static bool HasMirror(Scheme s)
        {
            if (s == null || s.monitors == null) return false;
            foreach (MonitorRef mr in s.monitors)
                if (mr != null && MirrorSchemePlanner.IsMirror(mr.mode)) return true;
            return false;
        }

        public static string BuildMirrorNodeMode(string mode)
        {
            string normalized = MirrorSchemePlanner.NormalizeMode(mode);
            if (normalized == MirrorSchemePlanner.MirrorMode) return MirrorSchemePlanner.MirrorMode;
            if (normalized == MirrorSchemePlanner.ExtendMode || normalized == MirrorSchemePlanner.OffMode)
                return MirrorSchemePlanner.ExtendMode;
            return normalized;   // invalid mode stays invalid; no silent conversion
        }

        public static List<MirrorNode> BuildMirrorNodes(IEnumerable<EditableMonitor> mons)
        {
            var nodes = new List<MirrorNode>();
            if (mons == null) return nodes;
            foreach (EditableMonitor em in mons)
            {
                if (em == null) continue;   // duplicates are not silently filtered; only null placeholders skipped
                MonitorInfo info = em.Info;
                bool connected = info != null && !info.Disconnected;
                if (connected && !string.IsNullOrEmpty(info.Name) && !DisplayDevices.IsConnected(info.Name))
                    connected = false;
                nodes.Add(new MirrorNode
                {
                    Key = MirrorSchemePlanner.KeyOf(info),
                    Mode = BuildMirrorNodeMode(em.Mode),
                    Enabled = em.Enabled,
                    Connected = connected,
                    Removed = info == null || info.Disconnected,
                    TargetAvailable = connected,   // native preflight rechecks DISPLAYCONFIG_PATH_TARGET_INFO.targetAvailable
                    MirrorSource = em.MirrorSource,
                    Primary = em.Primary && em.Enabled
                });
            }
            return nodes;
        }

        public static List<string> ValidateMirrorSnapshot(IEnumerable<EditableMonitor> mons)
        {
            return MirrorSchemePlanner.ValidateScheme(mons, IsConnectedInfo);
        }

        static bool IsConnectedInfo(MonitorInfo info)
        {
            if (info == null || info.Disconnected) return false;
            if (!string.IsNullOrEmpty(info.Name) && !DisplayDevices.IsConnected(info.Name)) return false;
            return true;
        }

        public static bool ApplyMirrorScheme(IEnumerable<EditableMonitor> snapshot, out string error)
        {
            if (DemoMode.Enabled)
            {
                error = DemoMode.StatusPrefix + "Mirror не применялся (демо-режим)";
                Log.Write("DEMO ApplyMirrorScheme blocked");
                return false;
            }
            var list = new List<EditableMonitor>();
            if (snapshot != null)
                foreach (EditableMonitor em in snapshot)
                    if (em != null) list.Add(em);   // no DedupEditable; duplicates rejected

            List<string> errors = ValidateMirrorSnapshot(list);
            if (errors.Count > 0)
            {
                error = "mode=mirror invalid; user choose; no silent conversion; " +
                    string.Join("; ", errors.ToArray());
                return false;
            }
            return DisplayConfigMirror.ApplyMirrorScheme(list, out error);
        }

        public static string ApplyScheme(Scheme s)
        {
            if (DemoMode.Enabled)
            {
                Log.Write("DEMO ApplyScheme blocked: " + (s == null ? "(null)" : s.name));
                return DemoMode.StatusPrefix + "Схема не применялась к реальному ПК";
            }
            var steps = new List<string>();
            try
            {
                List<CfgMonitor> target = SchemeLayout.Load(s);

                // Full mirror: any mode=mirror uses DisplayConfigMirror native topology only.
                // Pre-validate complete scheme BEFORE MonitorService.Disable, MonitorService.Enable,
                // MonitorService.SetMonitors, MonitorService.SetPrimary, MonitorService.Extend,
                // DisplaySwitch, ChangeDisplaySettingsEx. No fallback, no silent conversion.
                if (HasMirror(target))
                {
                    var mirrorSnapshot = new List<EditableMonitor>();
                    foreach (CfgMonitor cm in target) mirrorSnapshot.Add(ConvertCfgToEditable(cm));
                    string mirrorError;
                    bool mirrorOk = ApplyMirrorScheme(mirrorSnapshot, out mirrorError);
                    steps.Add(mirrorOk ? MirrorAppliedMessage : mirrorError);
                    return string.Join(" → ", steps.ToArray());
                }

                // mode=extend-only schemes retain current ChangeDisplaySettingsEx path.
                List<MonitorInfo> snap = GetMonitors();

                // Старые схемы могут хранить отсоединённый монитор. Пропускаем его
                // и предупреждаем: не пытаемся включить дисплей, которого физически нет.
                List<CfgMonitor> skipped = new List<CfgMonitor>();
                List<CfgMonitor> kept = new List<CfgMonitor>();
                foreach (CfgMonitor cm in target)
                {
                    MonitorInfo present = FindMonitor(snap, cm);
                    bool connected = (present != null && !present.Disconnected) ||
                                     DisplayDevices.IsConnected(cm.Name) ||
                                     DisplayDevices.IsConnected(cm.ShortId) ||
                                     DisplayDevices.IsConnected(cm.MonitorId);
                    if (connected) { kept.Add(cm); continue; }
                    skipped.Add(cm);
                    Log.Write("apply: монитор не подключён — пропущен: " + IdOf(cm));
                }
                if (skipped.Count > 0)
                {
                    foreach (CfgMonitor cm in skipped)
                    {
                        string warnName = !string.IsNullOrEmpty(cm.Label) ? cm.Label : IdOf(cm);
                        steps.Add("Монитор " + warnName + " не подключён — пропущен");
                    }
                    target = kept;
                }

                // DisplaySwitch /extend нужен, чтобы вывести мониторы из
                // выключенного состояния: без него Windows 11 24H2 игнорирует
                // смену дисплеев. Если все нужные мониторы уже активны — сброс не нужен.
                // Если нужные мониторы ещё не активны — сброс через DisplaySwitch.
                if (!EnabledOk(snap, target, false))
                {
                    Extend();
                    WaitStable(out snap);
                    steps.Add("DisplaySwitch /extend");
                }

                bool ok = ApplyConfig(target, s, steps, ref snap, skipped.Count == 0);
                if (!ok) steps.Add("ВНИМАНИЕ: состояние не совпало со схемой");

            }
            catch (Exception ex)
            {
                Log.Write("ApplyScheme error: " + ex);
                steps.Add("ОШИБКА: " + ex.Message);
            }
            return string.Join(" → ", steps.ToArray());
        }

        static EditableMonitor ConvertCfgToEditable(CfgMonitor cm)
        {
            var em = new EditableMonitor();
            if (cm == null) return em;
            em.Info = new MonitorInfo
            {
                Name = cm.Name ?? "",
                MonitorId = cm.MonitorId ?? "",
                ShortId = cm.ShortId ?? "",
                MonitorName = cm.Label ?? "",
                Width = cm.Width, Height = cm.Height, Freq = cm.Freq,
                PosX = cm.PosX, PosY = cm.PosY,
                OrientationText = cm.OrientIndex == 1 ? "90 Degrees" :
                    cm.OrientIndex == 2 ? "180 Degrees" :
                    cm.OrientIndex == 3 ? "270 Degrees" : "Default",
                Active = cm.Enabled, Disconnected = false, Primary = cm.Primary && cm.Enabled,
                HasMode = cm.Width > 0 && cm.Height > 0, HasPosition = cm.HasPosition
            };
            em.X = cm.PosX; em.Y = cm.PosY; em.Freq = cm.Freq; em.OrientIndex = cm.OrientIndex;
            em.Primary = cm.Primary && cm.Enabled; em.Enabled = cm.Enabled;
            em.HasPosition = cm.HasPosition;
            em.Mode = MirrorSchemePlanner.NormalizeMode(cm.Mode);
            em.MirrorSource = cm.MirrorSource ?? "";
            return em;
        }

        static string IdOf(CfgMonitor cm)
        {
            if (cm == null) return "";
            return cm.ShortId.Length > 0 ? cm.ShortId : (cm.Name.Length > 0 ? cm.Name : cm.MonitorId);
        }

        static MonitorInfo FindMonitor(List<MonitorInfo> actual, CfgMonitor target)
        {
            if (actual == null || target == null) return null;
            // Имя \\.\DISPLAYx стабильно даже для выключенного монитора.
            if (target.Name.Length > 0)
            {
                MonitorInfo m = actual.FirstOrDefault(x => string.Equals(x.Name, target.Name, StringComparison.OrdinalIgnoreCase));
                if (m != null) return m;
            }
            if (target.ShortId.Length > 0)
            {
                MonitorInfo m = actual.FirstOrDefault(x => string.Equals(x.ShortId, target.ShortId, StringComparison.OrdinalIgnoreCase));
                if (m != null) return m;
            }
            if (target.MonitorId.Length > 0)
                return actual.FirstOrDefault(x => string.Equals(x.MonitorId, target.MonitorId, StringComparison.OrdinalIgnoreCase));
            return null;
        }

        // Включённые мониторы присутствуют и активны; при needGeometry ещё и
        // геометрия, частота и ориентация совпадают с .cfg.
        static bool EnabledOk(List<MonitorInfo> actual, List<CfgMonitor> target, bool needGeometry)
        {
            foreach (CfgMonitor cm in target)
            {
                if (!cm.Enabled) continue;
                MonitorInfo mi = FindMonitor(actual, cm);
                if (mi == null || !mi.Active) return false;
                if (!needGeometry) continue;
                if (cm.Width > 0 && Math.Abs(mi.Width - cm.Width) > 2) return false;
                if (cm.Height > 0 && Math.Abs(mi.Height - cm.Height) > 2) return false;
                if (Math.Abs(mi.PosX - cm.PosX) > 2 || Math.Abs(mi.PosY - cm.PosY) > 2) return false;
                if (cm.Freq > 0 && Math.Abs(mi.Freq - cm.Freq) > 1) return false;
                int oi;
                if (!int.TryParse(mi.OrientIndex, out oi)) oi = 0;
                if (oi != cm.OrientIndex) return false;
            }
            return true;
        }

        static bool DisabledOk(List<MonitorInfo> actual, List<CfgMonitor> target)
        {
            foreach (CfgMonitor cm in target)
            {
                if (cm.Enabled) continue;
                MonitorInfo mi = FindMonitor(actual, cm);
                if (mi != null && mi.Active) return false;
            }
            return true;
        }

        static bool PrimaryOk(List<MonitorInfo> actual, CfgMonitor primary)
        {
            if (primary == null) return true;
            // CH-01: Primary only when active and not disconnected.
            MonitorInfo cur = actual.FirstOrDefault(x => x.Primary && x.Active && !x.Disconnected);
            if (cur == null) return false;
            if (primary.Name.Length > 0 && string.Equals(cur.Name, primary.Name, StringComparison.OrdinalIgnoreCase)) return true;
            if (primary.ShortId.Length > 0 && string.Equals(cur.ShortId, primary.ShortId, StringComparison.OrdinalIgnoreCase)) return true;
            if (primary.MonitorId.Length > 0 && string.Equals(cur.MonitorId, primary.MonitorId, StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }

        delegate bool StateCheck(List<MonitorInfo> actual);

        static bool WaitForState(StateCheck check, out List<MonitorInfo> last)
        {
            Stopwatch sw = Stopwatch.StartNew();
            List<MonitorInfo> snap = GetMonitors();
            last = snap;
            if (check(snap)) { sw.Stop(); return true; }
            while (sw.ElapsedMilliseconds < D.PollTimeoutMs)
            {
                Thread.Sleep(D.PollIntervalMs);
                snap = GetMonitors();
                last = snap;
                if (check(snap)) { sw.Stop(); return true; }
            }
            sw.Stop();
            return false;
        }

        // Ждём, пока список мониторов перестанет меняться после /extend.
        public static void WaitStable(out List<MonitorInfo> last)
        {
            Stopwatch sw = Stopwatch.StartNew();
            List<MonitorInfo> prev = GetMonitors();
            last = prev;
            Thread.Sleep(D.ExtendSettleMs);
            while (sw.ElapsedMilliseconds < D.PollTimeoutMs)
            {
                List<MonitorInfo> cur = GetMonitors();
                last = cur;
                if (SameState(prev, cur)) break;
                prev = cur;
                Thread.Sleep(D.PollIntervalMs);
            }
            sw.Stop();
        }

        static bool SameState(List<MonitorInfo> a, List<MonitorInfo> b)
        {
            if (a.Count != b.Count) return false;
            foreach (MonitorInfo x in a)
            {
                MonitorInfo y = b.FirstOrDefault(z => string.Equals(z.Name, x.Name, StringComparison.OrdinalIgnoreCase));
                if (y == null || x.Active != y.Active || x.Primary != y.Primary ||
                    x.Width != y.Width || x.Height != y.Height || x.PosX != y.PosX || x.PosY != y.PosY)
                    return false;
            }
            return true;
        }

        // Редактор схемы: ждём, пока все перечисленные мониторы станут неактивны.
        // Монитор, исчезнувший из снимка, уже выключен.
        public static bool WaitForDisabled(IEnumerable<string> ids, out List<MonitorInfo> last)
        {
            return WaitForState(delegate(List<MonitorInfo> a)
            {
                foreach (string id in ids)
                {
                    MonitorInfo mi = a.FirstOrDefault(x =>
                        (x.ShortId.Length > 0 && string.Equals(x.ShortId, id, StringComparison.OrdinalIgnoreCase)) ||
                        (x.Name.Length > 0 && string.Equals(x.Name, id, StringComparison.OrdinalIgnoreCase)) ||
                        (x.MonitorId.Length > 0 && string.Equals(x.MonitorId, id, StringComparison.OrdinalIgnoreCase)));
                    if (mi != null && mi.Active) return false;
                }
                return true;
            }, out last);
        }

        // Редактор схемы: опрос до совпадения реального состояния с запрошенной геометрией.
        public static bool WaitForLayout(IEnumerable<EditableMonitor> mons, out List<MonitorInfo> last)
        {
            return WaitForState(delegate(List<MonitorInfo> a) { return LayoutOk(a, mons); }, out last);
        }

        // Возвращает true, если итоговое состояние совпало с целевым.
        static bool ApplyConfig(List<CfgMonitor> target, Scheme s, List<string> steps, ref List<MonitorInfo> snap, bool safeLoadConfig)
        {
            CfgMonitor primary = target.FirstOrDefault(c => c.Enabled && c.Primary)
                                 ?? target.FirstOrDefault(c => c.Enabled);

            if (!EnabledOk(snap, target, false))
            {
                string ids = string.Join(" ", target.Where(c => c.Enabled).Select(IdOf)
                    .Where(id => id.Length > 0).ToArray());
                if (ids.Length > 0)
                {
                    Enable(ids);
                    if (!WaitForState(delegate(List<MonitorInfo> a) { return EnabledOk(a, target, false); }, out snap))
                    { Log.Write("apply: enable не возымел действия"); return false; }
                    steps.Add("enable: " + ids);
                }
            }
            else steps.Add("enable: пропущено");

            // Старый .cfg может содержать отсоединённый монитор. Если хоть одна
            // запись пропущена, LoadConfig не запускаем: он может снова включить
            // дисплей, которого физически нет.
            if (safeLoadConfig && !EnabledOk(snap, target, true))
            {
                string cfg = SchemeLayout.CfgPath(s);
                if (File.Exists(cfg))
                {
                    LoadConfig(cfg);
                    if (!WaitForState(delegate(List<MonitorInfo> a) { return EnabledOk(a, target, true); }, out snap))
                    { Log.Write("apply: LoadConfig не возымел действия"); return false; }
                    steps.Add("LoadConfig");
                }
            }
            else if (safeLoadConfig) steps.Add("LoadConfig: пропущено");
            else steps.Add("LoadConfig: пропущено — отсоединённый монитор");

            if (!DisabledOk(snap, target))
            {
                string ids = string.Join(" ", target.Where(c => !c.Enabled).Select(IdOf)
                    .Where(id => id.Length > 0).ToArray());
                if (ids.Length > 0)
                {
                    Disable(ids);
                    if (!WaitForState(delegate(List<MonitorInfo> a) { return DisabledOk(a, target); }, out snap))
                    { Log.Write("apply: disable не возымел действия"); return false; }
                    steps.Add("disable: " + ids);
                }
            }
            else steps.Add("disable: пропущено");

            if (!PrimaryOk(snap, primary))
            {
                string id = IdOf(primary);
                if (id.Length > 0)
                {
                    SetPrimary(id);
                    if (!WaitForState(delegate(List<MonitorInfo> a) { return PrimaryOk(a, primary); }, out snap))
                    { Log.Write("apply: SetPrimary не возымел действия"); return false; }
                    steps.Add("primary: " + id);
                }
            }
            else steps.Add("primary: пропущено");

            return EnabledOk(snap, target, true) && DisabledOk(snap, target) && PrimaryOk(snap, primary);
        }

        // -------- build /SetMonitors args from editable monitors --------
        // Format: each monitor group fully quoted; Name accepts the Short Monitor ID.
        // (Kept for contract; native SetMonitors parses this same format.)
        public static string BuildSetMonitorsArgs(IEnumerable<EditableMonitor> mons)
        {
            var groups = new List<string>();
            foreach (EditableMonitor em in mons)
            {
                MonitorInfo mi = em.Info;
                if (mi == null) continue;
                string id = mi.ShortId.Length > 0 ? mi.ShortId : (mi.Name.Length > 0 ? mi.Name : mi.MonitorId);
                if (id.Length == 0) continue;
                // CH-08/CH-02/CH-03 no invented 60 / 1920x1080 / 0x0.
                // Real last-known em.Freq/mi.Freq and WxH are preserved; unknown stays 0,
                // and ApplySettings falls back to current DEVMODE instead of inventing.
                int freq = em.Freq > 0 ? em.Freq : (mi.Freq > 0 ? mi.Freq : 0);
                int orient = Math.Max(0, Math.Min(3, em.OrientIndex));
                int width = mi.Width > 0 ? mi.Width : 0;
                int height = mi.Height > 0 ? mi.Height : 0;
                // Windows describes a rotated mode by its visible surface size:
                // 90/270 degrees need the axes swapped as well.
                // The saved monitor data stays untouched.
                if (orient == 1 || orient == 3)
                {
                    int t = width; width = height; height = t;
                }
                var g = new StringBuilder();
                g.Append("\"Name=").Append(id);
                g.Append(" Primary=").Append(em.Primary ? "1" : "0");
                g.Append(" BitsPerPixel=32");
                g.Append(" Width=").Append(width);
                g.Append(" Height=").Append(height);
                g.Append(" DisplayFlags=0");
                g.Append(" DisplayFrequency=").Append(freq);
                g.Append(" DisplayOrientation=").Append(orient);
                g.Append(" PositionX=").Append(em.X);
                g.Append(" PositionY=").Append(em.Y);
                g.Append("\"");
                groups.Add(g.ToString());
            }
            return string.Join(" ", groups.ToArray());
        }

        // Та же проверка по уже захваченному снимку: опрос не должен каждый раз
        // заново захватывать мониторы.
        static bool LayoutOk(List<MonitorInfo> actual, IEnumerable<EditableMonitor> mons)
        {
            try
            {
                foreach (EditableMonitor em in mons)
                {
                    if (em.Info == null) continue;
                    string[] keys = { em.Info.ShortId, em.Info.Name, em.Info.MonitorId };
                    MonitorInfo mi = null;
                    foreach (string key in keys)
                    {
                        if (string.IsNullOrEmpty(key)) continue;
                        mi = actual.FirstOrDefault(m =>
                            (m.ShortId.Length > 0 && m.ShortId == key) ||
                            (m.Name.Length > 0 && m.Name == key) ||
                            (m.MonitorId.Length > 0 && m.MonitorId == key));
                        if (mi != null) break;
                    }
                    if (mi == null)
                    {
                        // A disabled monitor may disappear entirely —
                        // that is exactly the state we asked for.
                        if (!em.Enabled) continue;
                        Log.Write("verify: monitor not found: " + em.Info.ShortId + "/" + em.Info.Name);
                        return false;
                    }
                    if (em.Enabled)
                    {
                        if (!mi.Active || Math.Abs(mi.PosX - em.X) > 2 || Math.Abs(mi.PosY - em.Y) > 2)
                        {
                            Log.Write("verify mismatch " + em.Info.ShortId + "/" + em.Info.Name + ": want " + em.X + "," + em.Y +
                                      " got " + mi.PosX + "," + mi.PosY + " active=" + mi.Active);
                            return false;
                        }
                        int wantFreq = em.Freq > 0 ? em.Freq : em.Info.Freq;
                        if (wantFreq > 0 && mi.Freq > 0 && Math.Abs(mi.Freq - wantFreq) > 1)
                        {
                            Log.Write("verify mismatch " + em.Info.ShortId + "/" + em.Info.Name + ": want " + wantFreq + " Hz got " + mi.Freq + " Hz");
                            return false;
                        }
                        int wantOrient = Math.Max(0, Math.Min(3, em.OrientIndex));
                        int gotOrient;
                        if (!int.TryParse(mi.OrientIndex, out gotOrient) || gotOrient != wantOrient)
                        {
                            Log.Write("verify mismatch " + em.Info.ShortId + "/" + em.Info.Name + ": want orientation " + wantOrient + " got " + mi.OrientIndex);
                            return false;
                        }
                    }
                    else if (mi.Active)
                    {
                        Log.Write("verify mismatch " + em.Info.ShortId + "/" + em.Info.Name + ": should be disabled");
                        return false;
                    }
                }
                return true;
            }
            catch (Exception ex) { Log.Write("verify error: " + ex.Message); return false; }
        }

        // ============================ native apply internals ============================

        static List<string> ResolveIds(string ids)
        {
            var result = new List<string>();
            foreach (string raw in (ids ?? "").Split(new[] { ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
            {
                string device = FindDeviceName(raw.Trim());
                if (string.IsNullOrEmpty(device)) { Log.Write("skip: неизвестный монитор " + raw); continue; }
                bool seen = false;
                foreach (string d in result) if (string.Equals(d, device, StringComparison.OrdinalIgnoreCase)) { seen = true; break; }
                if (!seen) result.Add(device);
            }
            return result;
        }

        // Resolve Short Monitor ID / \\.\DISPLAYx / full Monitor ID -> device name \\.\DISPLAYx.
        public static string FindDeviceName(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            if (id.StartsWith(@"\\.\", StringComparison.OrdinalIgnoreCase)) return id;
            List<MonitorInfo> snap;
            try { snap = NativeDisplayCapture.CaptureMonitors(); }
            catch (Exception ex) { Log.Write("FindDeviceName capture error: " + ex.Message); snap = new List<MonitorInfo>(); }
            foreach (MonitorInfo m in snap)
            {
                if (m == null) continue;
                if (string.Equals(m.Name, id, StringComparison.OrdinalIgnoreCase)) return m.Name;
                if (m.ShortId.Length > 0 && string.Equals(m.ShortId, id, StringComparison.OrdinalIgnoreCase)) return m.Name;
                if (m.MonitorId.Length > 0 && string.Equals(m.MonitorId, id, StringComparison.OrdinalIgnoreCase)) return m.Name;
            }
            foreach (string name in DisplayDevices.AllNames())
                if (string.Equals(name, id, StringComparison.OrdinalIgnoreCase)) return name;
            return null;
        }

        static string ResolveDeviceName(MonitorSetting s)
        {
            if (s == null) return null;
            string byName = FindDeviceName(s.Name);
            if (!string.IsNullOrEmpty(byName)) return byName;
            string byShort = FindDeviceName(s.ShortId);
            if (!string.IsNullOrEmpty(byShort)) return byShort;
            string byMon = FindDeviceName(s.MonitorId);
            if (!string.IsNullOrEmpty(byMon)) return byMon;
            return null;
        }

        // Enable a detached display from its last-known registry mode. Returns DISP_CHANGE success.
        static bool EnableDevice(string device)
        {
            try
            {
                NativeDisplay.DEVMODE dm;
                if (!DisplayNative.ReadRegistryDevMode(device, out dm)) dm = DisplayNative.ReadDevMode(device);
                // CH-02/CH-03/CH-08: no invented 1920x1080 / 60. Keep last-known mode;
                // only assert fields we actually have; unknown width/height/freq is not set.
                if (dm.dmBitsPerPel <= 0) dm.dmBitsPerPel = 32;
                int modeFields = 0;
                if (dm.dmPelsWidth > 0 && dm.dmPelsHeight > 0)
                    modeFields |= DisplayNative.DM_PELSWIDTH | DisplayNative.DM_PELSHEIGHT;
                if (dm.dmDisplayFrequency > 0)
                    modeFields |= DisplayNative.DM_DISPLAYFREQUENCY;
                dm.dmFields |= DisplayNative.DM_POSITION | DisplayNative.DM_BITSPERPEL |
                               DisplayNative.DM_DISPLAYORIENTATION | modeFields;
                int r = DisplayNative.ChangeDisplay(device, ref dm, DisplayNative.CDS_UPDATEREGISTRY | DisplayNative.CDS_NORESET);
                return DisplayNative.IsSuccess(r);
            }
            catch (Exception ex) { Log.Write("EnableDevice error: " + ex.Message); return false; }
        }

        // Detach a display: zero size with DM_PELSWIDTH|DM_PELSHEIGHT. Returns success.
        static bool DisableDevice(string device)
        {
            try
            {
                NativeDisplay.DEVMODE dm = DisplayNative.ReadDevMode(device);
                dm.dmPelsWidth = 0; dm.dmPelsHeight = 0;
                dm.dmFields |= DisplayNative.DM_PELSWIDTH | DisplayNative.DM_PELSHEIGHT;
                int r = DisplayNative.ChangeDisplay(device, ref dm, DisplayNative.CDS_UPDATEREGISTRY | DisplayNative.CDS_NORESET);
                return DisplayNative.IsSuccess(r);
            }
            catch (Exception ex) { Log.Write("DisableDevice error: " + ex.Message); return false; }
        }

        // Apply a batch of desired settings atomically-ish via CDS_NORESET + CDS_RESET.
        static bool ApplySettings(List<MonitorSetting> settings, bool setPrimary)
        {
            if (DemoMode.Enabled)
            {
                Log.Write("DEMO ApplySettings blocked");
                return false;
            }
            if (settings == null || settings.Count == 0) { DisplayNative.ResetDisplays(null); return true; }
            bool ok = true;
            string primaryDevice = null;
            // Apply primary target first so Windows can normalize layout.
            var ordered = settings.Where(s => s != null)
                .OrderByDescending(s => setPrimary && s.Primary).ToList();
            foreach (MonitorSetting s in ordered)
            {
                string device = ResolveDeviceName(s);
                if (string.IsNullOrEmpty(device)) { Log.Write("apply: неизвестный монитор " + (s.Name ?? "")); ok = false; continue; }
                NativeDisplay.DEVMODE dm = DisplayNative.ReadDevMode(device);
                dm.dmPositionX = s.PositionX;
                dm.dmPositionY = s.PositionY;
                // CH-02/CH-03/CH-08: don't assert zero/unknown mode; keep last-known;
                // only set DM_PELSWIDTH/HEIGHT if a real WxH exists, DM_DISPLAYFREQUENCY if freq>0.
                int effW = s.Width > 0 ? s.Width : dm.dmPelsWidth;
                int effH = s.Height > 0 ? s.Height : dm.dmPelsHeight;
                bool haveMode = effW > 0 && effH > 0;
                if (haveMode) { dm.dmPelsWidth = effW; dm.dmPelsHeight = effH; }
                dm.dmBitsPerPel = s.BitsPerPixel > 0 ? s.BitsPerPixel : (dm.dmBitsPerPel > 0 ? dm.dmBitsPerPel : 32);
                bool haveFreq = s.Freq > 0 || dm.dmDisplayFrequency > 0;
                dm.dmDisplayFrequency = s.Freq > 0 ? s.Freq : dm.dmDisplayFrequency;
                dm.dmDisplayOrientation = s.OrientIndex;
                int extraFields = 0;
                if (haveMode) extraFields |= DisplayNative.DM_PELSWIDTH | DisplayNative.DM_PELSHEIGHT;
                if (haveFreq) extraFields |= DisplayNative.DM_DISPLAYFREQUENCY;
                dm.dmFields |= DisplayNative.DM_POSITION | DisplayNative.DM_BITSPERPEL |
                               DisplayNative.DM_DISPLAYORIENTATION | extraFields;
                uint flags = DisplayNative.CDS_UPDATEREGISTRY | DisplayNative.CDS_NORESET;
                bool primary = setPrimary && s.Primary;
                if (primary) { flags |= DisplayNative.CDS_SET_PRIMARY; primaryDevice = device; }
                // Validate first (CDS_TEST); ignore result and still attempt apply.
                DisplayNative.TestDisplay(device, ref dm,
                    flags & ~DisplayNative.CDS_UPDATEREGISTRY & ~DisplayNative.CDS_NORESET);
                int r = DisplayNative.ChangeDisplay(device, ref dm, flags);
                if (!DisplayNative.IsSuccess(r)) { ok = false; Log.Write("apply failed (" + r + "): " + device); }
            }
            DisplayNative.ResetDisplays(null);
            return ok;
        }

        // -------- /SetMonitors format parsing (keeps BuildSetMonitorsArgs contract) --------
        static List<MonitorSetting> ParseSetMonitorsArgs(string args)
        {
            var result = new List<MonitorSetting>();
            if (string.IsNullOrEmpty(args)) return result;
            var groups = new List<string>();
            // groups are double-quoted; fall back to a single group.
            var rx = new Regex("\"([^\"]*)\"");
            MatchCollection mc = rx.Matches(args);
            if (mc.Count > 0)
            {
                foreach (Match m in mc) groups.Add(m.Groups[1].Value);
            }
            else groups.Add(args);

            foreach (string group in groups)
            {
                var s = new MonitorSetting();
                foreach (string token in group.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    int eq = token.IndexOf('=');
                    if (eq <= 0) continue;
                    string key = token.Substring(0, eq).Trim();
                    string val = token.Substring(eq + 1).Trim();
                    int n;
                    switch (key.ToLowerInvariant())
                    {
                        case "name": s.Name = val; break;
                        case "monitorid": s.MonitorId = val; break;
                        case "shortid": s.ShortId = val; break;
                        case "primary": s.Primary = val == "1" || val.Equals("true", StringComparison.OrdinalIgnoreCase); break;
                        case "enabled": s.Enabled = !(val == "0" || val.Equals("false", StringComparison.OrdinalIgnoreCase)); break;
                        case "bitsperpixel": if (int.TryParse(val, out n)) s.BitsPerPixel = n; break;
                        case "width": if (int.TryParse(val, out n)) s.Width = n; break;
                        case "height": if (int.TryParse(val, out n)) s.Height = n; break;
                        case "displayflags": if (int.TryParse(val, out n)) s.DisplayFlags = n; break;
                        case "displayfrequency": if (int.TryParse(val, out n)) s.Freq = n; break;
                        case "displayorientation": if (int.TryParse(val, out n)) s.OrientIndex = Math.Max(0, Math.Min(3, n)); break;
                        case "positionx": if (int.TryParse(val, out n)) s.PositionX = n; break;
                        case "positiony": if (int.TryParse(val, out n)) s.PositionY = n; break;
                    }
                }
                if (string.IsNullOrEmpty(s.Name) && string.IsNullOrEmpty(s.MonitorId) && string.IsNullOrEmpty(s.ShortId)) continue;
                result.Add(s);
            }
            return result;
        }

        // -------- .cfg parsing (old NirSoft format + own; no Primary=/Enabled added) --------
        static List<MonitorSetting> ParseCfgSettings(string path)
        {
            var result = new List<MonitorSetting>();
            if (string.IsNullOrEmpty(path) || !File.Exists(path)) return result;
            var mons = new List<CfgMonitor>();
            SchemeLayout.ParseCfgFile(path, mons);
            foreach (CfgMonitor cm in mons)
            {
                MonitorSetting s = MonitorSetting.FromCfg(cm);
                if (s == null) continue;
                if (string.IsNullOrEmpty(s.Name) && string.IsNullOrEmpty(s.MonitorId)) continue;
                result.Add(s);
            }
            return result;
        }

        // Own NirSoft-compatible .cfg writer (no Primary= / Enabled keys).
        static void WriteCfg(string path, List<MonitorInfo> mons)
        {
            var sb = new StringBuilder();
            int i = 0;
            foreach (MonitorInfo mi in mons)
            {
                if (mi == null) continue;
                sb.AppendLine("[Monitor" + (i++) + "]");
                sb.AppendLine("Name=" + mi.Name);
                sb.AppendLine("MonitorID=" + (mi.MonitorId ?? ""));
                sb.AppendLine("SerialNumber=" + (mi.Serial ?? ""));
                sb.AppendLine("BitsPerPixel=32");
                sb.AppendLine("Width=" + (mi.Width > 0 ? mi.Width : 0));
                sb.AppendLine("Height=" + (mi.Height > 0 ? mi.Height : 0));
                sb.AppendLine("DisplayFlags=0");
                sb.AppendLine("DisplayFrequency=" + (mi.Freq > 0 ? mi.Freq : 0));
                int orient;
                if (!int.TryParse(mi.OrientIndex, out orient)) orient = 0;
                sb.AppendLine("DisplayOrientation=" + orient);
                sb.AppendLine("PositionX=" + mi.PosX);
                sb.AppendLine("PositionY=" + mi.PosY);
            }
            Tools.WriteTextAtomic(path, sb.ToString(), new UTF8Encoding(false));
        }
    }

    // ============================ Display modes ============================
    public static partial class DisplayModes
    {
        static readonly string[] ResolutionSeparators = { "×", "x", "X" };

        public static List<string> GetResolutions(string deviceName)
        {
            var res = new List<string>();
            var seen = new HashSet<string>(StringComparer.Ordinal);
            try
            {
                for (int i = 0; i < 1000; i++)
                {
                    var dm = new NativeDisplay.DEVMODE();
                    dm.dmSize = (short)Marshal.SizeOf(typeof(NativeDisplay.DEVMODE));
                    if (!NativeDisplay.EnumDisplaySettingsEx(deviceName, i, ref dm, 0)) break;
                    if (dm.dmPelsWidth < 100 || dm.dmPelsHeight < 100) continue;
                    string s = dm.dmPelsWidth + "×" + dm.dmPelsHeight;
                    if (seen.Add(s)) res.Add(s);
                }
            }
            catch (Exception ex) { Log.Write("GetResolutions error: " + ex.Message); }
            res.Sort(delegate(string a, string b)
            {
                int[] x = Parse(a), y = Parse(b);
                int c = y[0].CompareTo(x[0]);
                return c != 0 ? c : y[1].CompareTo(x[1]);
            });
            return res;
        }

        public static List<int> GetFrequencies(string deviceName, int width, int height)
        {
            var freqs = new List<int>();
            var seen = new HashSet<int>();
            try
            {
                for (int i = 0; i < 2000; i++)
                {
                    var dm = new NativeDisplay.DEVMODE();
                    dm.dmSize = (short)Marshal.SizeOf(typeof(NativeDisplay.DEVMODE));
                    if (!NativeDisplay.EnumDisplaySettingsEx(deviceName, i, ref dm, 0)) break;
                    if (dm.dmPelsWidth != width || dm.dmPelsHeight != height) continue;
                    if (dm.dmDisplayFrequency <= 0) continue;
                    if (seen.Add(dm.dmDisplayFrequency)) freqs.Add(dm.dmDisplayFrequency);
                }
            }
            catch (Exception ex) { Log.Write("GetFrequencies error: " + ex.Message); }
            freqs.Sort();
            return freqs;
        }

        static int[] Parse(string s)
        {
            int[] r = { 0, 0 };
            if (string.IsNullOrEmpty(s)) return r;
            string[] parts = s.Split(ResolutionSeparators, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length > 0) int.TryParse(parts[0].Trim(), out r[0]);
            if (parts.Length > 1) int.TryParse(parts[1].Trim(), out r[1]);
            return r;
        }
    }

    // ============================ Physical display names ============================
    // EnumDisplayDevices lists all displays known to Windows, including disabled ones.
    public static partial class DisplayDevices
    {
        public static HashSet<string> AllNames()
        {
            var result = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < 16; i++)
            {
                var d = new NativeDisplay.DISPLAY_DEVICE();
                d.cb = Marshal.SizeOf(typeof(NativeDisplay.DISPLAY_DEVICE));
                if (!NativeDisplay.EnumDisplayDevices(null, i, ref d, 0)) break;
                if (!string.IsNullOrEmpty(d.DeviceName)) result.Add(d.DeviceName);
            }
            return result;
        }

        // Физически подключённый монитор: выставлен DISPLAY_DEVICE_ACTIVE либо
        // Windows видит дочернее устройство с EDID (DeviceID). DeviceString не
        // используется: Windows кэширует имя и для отсоединённого кабеля.
        public static bool IsConnected(string deviceName)
        {
            if (string.IsNullOrEmpty(deviceName)) return false;
            var d = new NativeDisplay.DISPLAY_DEVICE();
            d.cb = Marshal.SizeOf(typeof(NativeDisplay.DISPLAY_DEVICE));
            for (int i = 0; i < 16; i++)
            {
                if (!NativeDisplay.EnumDisplayDevices(null, i, ref d, 0)) break;
                if (!string.Equals(d.DeviceName, deviceName, StringComparison.OrdinalIgnoreCase)) continue;
                if ((d.StateFlags & DisplayNative.DISPLAY_DEVICE_DISCONNECT) != 0) return false;
                if ((d.StateFlags & NativeDisplay.DISPLAY_DEVICE_ACTIVE) != 0) return true;
                var monitor = new NativeDisplay.DISPLAY_DEVICE();
                monitor.cb = Marshal.SizeOf(typeof(NativeDisplay.DISPLAY_DEVICE));
                return NativeDisplay.EnumDisplayDevices(deviceName, 0, ref monitor, 0) &&
                       !string.IsNullOrEmpty(monitor.DeviceID) &&
                       ((monitor.StateFlags & DisplayNative.DISPLAY_DEVICE_DISCONNECT) == 0);
            }
            return false;
        }
    }
    // ============================ Shared Win32 display interop ============================
    // One declaration per API for the whole project (screenshot, resolutions, device names).
    internal static class NativeDisplay
    {
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        internal struct DEVMODE
        {
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string dmDeviceName;
            public short dmSpecVersion, dmDriverVersion, dmSize, dmDriverExtra;
            public int dmFields;
            public int dmPositionX, dmPositionY;
            public int dmDisplayOrientation, dmDisplayFixedOutput;
            public short dmColor, dmDuplex, dmYResolution, dmTTOption, dmCollate;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string dmFormName;
            public short dmLogPixels;
            public int dmBitsPerPel, dmPelsWidth, dmPelsHeight, dmDisplayFlags, dmDisplayFrequency;
            public int dmICMMethod, dmICMIntent, dmMediaType, dmDitherType, dmReserved1, dmReserved2, dmPanningWidth, dmPanningHeight;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        internal struct DISPLAY_DEVICE
        {
            public int cb;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string DeviceName;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string DeviceString;
            public int StateFlags;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string DeviceID;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string DeviceKey;
        }

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        internal static extern bool EnumDisplayDevices(string device, int index, ref DISPLAY_DEVICE info, int flags);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        internal static extern bool EnumDisplaySettingsEx(string device, int mode, ref DEVMODE dm, int flags);

        internal const int DISPLAY_DEVICE_ACTIVE = 0x1;
        internal const int ENUM_CURRENT_SETTINGS = -1;
    }
}
