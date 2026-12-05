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

        public static string CaptureStab()
        {
            string dir = Path.Combine(Path.GetTempPath(), "DesktopSchematics");
            string tmp = Path.Combine(dir, "stab_" + Guid.NewGuid().ToString("N") + ".txt");
            try
            {
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                Run(Tools.Mmt, "/stab \"" + tmp + "\"", false);
                if (!File.Exists(tmp)) { Log.Write("stab file not created"); return null; }
                return DecodeStab(File.ReadAllBytes(tmp));
            }
            catch (Exception ex) { Log.Write("stab error: " + ex); return null; }
            finally { try { if (File.Exists(tmp)) File.Delete(tmp); } catch (Exception ex) { Log.Write("stab temp cleanup error: " + ex.Message); } }
        }

        // MMT обычно пишет UTF-16LE, но в разных версиях/локальях встречается и UTF-8/ANSI.
        static string DecodeStab(byte[] raw)
        {
            if (raw.Length >= 2 && raw[0] == 0xFF && raw[1] == 0xFE)
                return Encoding.Unicode.GetString(raw, 2, raw.Length - 2);
            if (raw.Length >= 3 && raw[0] == 0xEF && raw[1] == 0xBB && raw[2] == 0xBF)
                return new UTF8Encoding(false).GetString(raw, 3, raw.Length - 3);
            int pairs = raw.Length / 2, nul = 0;
            for (int i = 1; i < raw.Length; i += 2) if (raw[i] == 0) nul++;
            if (pairs > 0 && nul * 2 >= pairs) return Encoding.Unicode.GetString(raw);
            return Encoding.Default.GetString(raw);
        }

        static int[] ParsePair(string s)
        {
            int[] r = new int[2];
            if (string.IsNullOrEmpty(s)) return r;
            MatchCollection m = Regex.Matches(s, "-?\\d+");
            if (m.Count > 0) int.TryParse(m[0].Value, out r[0]);
            if (m.Count > 1) int.TryParse(m[1].Value, out r[1]);
            return r;
        }

        static int ColOf(string[] headers, string h)
        {
            for (int i = 0; i < headers.Length; i++)
                if (string.Equals(headers[i].Trim(), h, StringComparison.OrdinalIgnoreCase)) return i;
            return -1;
        }

        static int ColOfAny(string[] headers, params string[] names)
        {
            foreach (string n in names)
            {
                int i = ColOf(headers, n);
                if (i >= 0) return i;
            }
            return -1;
        }

        static bool IsYes(string s)
        {
            string v = (s ?? "").Trim();
            return v.Equals("Yes", StringComparison.OrdinalIgnoreCase) ||
                   v.Equals("Да", StringComparison.OrdinalIgnoreCase) ||
                   v.Equals("True", StringComparison.OrdinalIgnoreCase) || v == "1";
        }

        public static List<MonitorInfo> GetMonitors()
        {
            var list = new List<MonitorInfo>();
            string text = CaptureStab();
            if (text == null) return list;
            string[] lines = text.Replace("\r\n", "\n").Split('\n');
            if (lines.Length < 2)
            {
                Log.Write("WARNING: /stab output has " + lines.Length + " line(s); expected a header plus monitor rows. MMT format may have changed.");
                return list;
            }
            string[] headers = lines[0].Split('\t');
            int cRes = ColOfAny(headers, "Resolution", "Разрешение");
            int cPos = ColOfAny(headers, "Left-Top", "Положение", "Позиция");
            int cAct = ColOfAny(headers, "Active", "Активен");
            int cDis = ColOfAny(headers, "Disconnected", "Отключён", "Отключен");
            int cPri = ColOfAny(headers, "Primary", "Основной");
            int cFreq = ColOfAny(headers, "Frequency", "Частота");
            int cOri = ColOfAny(headers, "Orientation", "Ориентация");
            int cName = ColOfAny(headers, "Name", "Имя");
            int cMonId = ColOfAny(headers, "Monitor ID", "ID монитора");
            int cShort = ColOfAny(headers, "Short Monitor ID", "Короткий ID монитора");
            int cMonName = ColOfAny(headers, "Monitor Name", "Название монитора");
            int cSerial = ColOfAny(headers, "Monitor Serial Number", "Серийный номер монитора");
            if (cRes < 0 && cPos < 0 && cName < 0 && cMonId < 0)
                Log.Write("WARNING: /stab header has no recognizable columns (resolution/position/name/id). MMT format may have changed; header: " + lines[0]);

            for (int i = 1; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0) continue;
                string[] c = lines[i].Split('\t');
                var mi = new MonitorInfo();
                Func<int, string> get = delegate(int idx) { return (idx >= 0 && idx < c.Length) ? c[idx].Trim() : ""; };
                mi.Name = get(cName);
                mi.MonitorId = get(cMonId);
                mi.ShortId = get(cShort);
                mi.MonitorName = get(cMonName);
                mi.Serial = get(cSerial);
                mi.ResolutionText = get(cRes);
                mi.PositionText = get(cPos);
                mi.FrequencyText = get(cFreq);
                mi.OrientationText = get(cOri);
                mi.Active = IsYes(get(cAct));
                mi.Disconnected = IsYes(get(cDis));
                // Отсоединённый кабель (/stab: Disconnected=Yes) и устройства,
                // у которых нет физического подключения, не берём в редактор.
                if (mi.Disconnected || (mi.Name.Length > 0 && !DisplayDevices.IsConnected(mi.Name)))
                {
                    Log.Write("пропущен отсоединённый монитор: " + mi.Name);
                    continue;
                }
                mi.Primary = IsYes(get(cPri));
                int[] wh = ParsePair(mi.ResolutionText);
                mi.Width = wh[0]; mi.Height = wh[1];
                int[] pos = ParsePair(mi.PositionText);
                mi.PosX = pos[0]; mi.PosY = pos[1];
                double f;
                if (double.TryParse(Regex.Match(mi.FrequencyText, "\\d+(\\.\\d+)?").Value,
                    System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out f))
                    mi.Freq = (int)Math.Round(f);
                list.Add(mi);
            }
            if (list.Count == 0)
                Log.Write("WARNING: /stab reported no monitors. Display state may be unsupported by this MultiMonitorTool version.");
            Log.Write("captured " + list.Count + " monitors");
            return list;
        }

        // -------- commands --------
        static void RunIds(string option, string ids)
        {
            string clean = string.Join(" ", (ids ?? "").Split(new[] { ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries));
            if (clean.Length == 0) { Log.Write("skip " + option + ": пустой идентификатор"); return; }
            Run(Tools.Mmt, option + " " + clean);
        }
        public static void Enable(string ids) { RunIds("/enable", ids); }
        public static void Disable(string ids) { RunIds("/disable", ids); }
        public static void LoadConfig(string path) { Run(Tools.Mmt, "/LoadConfig \"" + path + "\""); }
        public static void SaveConfig(string path) { Run(Tools.Mmt, "/SaveConfig \"" + path + "\""); }
        public static void SetMonitors(string args) { Run(Tools.Mmt, "/SetMonitors " + args); }
        public static void SetPrimary(string id) { RunIds("/SetPrimary", id); }
        public static void Extend() { Run(Environment.SystemDirectory + "\\DisplaySwitch.exe", "/extend"); }
        public static void DesktopOkSave(string path) { Run(Tools.Dok, "/save /silent \"" + path + "\""); }
        public static void DesktopOkLoad(string path) { Run(Tools.Dok, "/load /silent \"" + path + "\""); }

        // -------- apply preset (blocking; call from background thread) --------
        // Вместо слепых пауз после каждой команды опрашиваем реальное состояние
        // мониторов (/stab) и переходим дальше, как только цель достигнута.
        // Шаги, для которых состояние уже нужное, полностью пропускаются.
        public static string ApplyScheme(Scheme s)
        {
            var steps = new List<string>();
            try
            {
                List<CfgMonitor> target = SchemeLayout.Load(s);
                List<MonitorInfo> snap = GetMonitors();

                // Старые схемы могут хранить отсоединённый монитор. Пропускаем его
                // и предупреждаем: /enable не должен пытаться включить дисплей,
                // которого физически нет.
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
                // /enable. Если все нужные мониторы уже активны — сброс не нужен.
                // При расхождении результата всё равно повторяем с /extend.
                if (!EnabledOk(snap, target, false))
                {
                    Extend();
                    WaitStable(out snap);
                    steps.Add("DisplaySwitch /extend");
                }

                bool ok = false;
                int attempts = 1;
                for (int attempt = 0; attempt < attempts && !ok; attempt++)
                {
                    if (attempt == 1)
                    {
                        Log.Write("apply: повтор после DisplaySwitch /extend");
                        Extend();
                        WaitStable(out snap);
                        steps.Add("повтор: DisplaySwitch /extend");
                    }
                    ok = ApplyConfig(target, s, steps, ref snap, skipped.Count == 0);
                }
                if (!ok) steps.Add("ВНИМАНИЕ: состояние не совпало со схемой");

            }
            catch (Exception ex)
            {
                Log.Write("ApplyScheme error: " + ex);
                steps.Add("ОШИБКА: " + ex.Message);
            }
            return string.Join(" → ", steps.ToArray());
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
            MonitorInfo cur = actual.FirstOrDefault(x => x.Active && x.Primary);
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
        // Монитор, исчезнувший из /stab, уже выключен.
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
                    { Log.Write("apply: /enable не возымел действия"); return false; }
                    steps.Add("enable: " + ids);
                }
            }
            else steps.Add("enable: пропущено");

            // Старый .cfg может содержать отсоединённый монитор. Если хоть одна
            // запись пропущена, /LoadConfig не запускаем: он может снова включить
            // дисплей, которого физически нет.
            if (safeLoadConfig && !EnabledOk(snap, target, true))
            {
                string cfg = Path.Combine(SchemeStore.Dir(), s.name + ".cfg");
                if (File.Exists(cfg))
                {
                    LoadConfig(cfg);
                    if (!WaitForState(delegate(List<MonitorInfo> a) { return EnabledOk(a, target, true); }, out snap))
                    { Log.Write("apply: /LoadConfig не возымел действия"); return false; }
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
                    { Log.Write("apply: /disable не возымел действия"); return false; }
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
                    { Log.Write("apply: /SetPrimary не возымел действия"); return false; }
                    steps.Add("primary: " + id);
                }
            }
            else steps.Add("primary: пропущено");

            return EnabledOk(snap, target, true) && DisabledOk(snap, target) && PrimaryOk(snap, primary);
        }

        // -------- build /SetMonitors args from editable monitors --------
        // Format verified against MultiMonitorTool 2.25: each monitor group must be
        // fully quoted, Name accepts the Short Monitor ID (works in all commands).
        public static string BuildSetMonitorsArgs(IEnumerable<EditableMonitor> mons)
        {
            var groups = new List<string>();
            foreach (EditableMonitor em in mons)
            {
                MonitorInfo mi = em.Info;
                if (mi == null) continue;
                string id = mi.ShortId.Length > 0 ? mi.ShortId : (mi.Name.Length > 0 ? mi.Name : mi.MonitorId);
                if (id.Length == 0) continue;
                int freq = em.Freq > 0 ? em.Freq : (mi.Freq > 0 ? mi.Freq : 60);
                int orient = Math.Max(0, Math.Min(3, em.OrientIndex));
                int width = mi.Width > 0 ? mi.Width : 1920;
                int height = mi.Height > 0 ? mi.Height : 1080;
                // Windows describes a rotated mode by its visible surface size:
                // 90/270 degrees need the axes swapped in /SetMonitors as well.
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
        // заново запускать MultiMonitorTool.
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
                        // A disabled monitor may disappear from /stab entirely —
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
    }

    // ============================ Display modes ============================
    public static partial class DisplayModes
    {
        public static List<string> GetResolutions(string deviceName)
        {
            var res = new List<string>();
            try
            {
                for (int i = 0; i < 1000; i++)
                {
                    var dm = new NativeDisplay.DEVMODE();
                    dm.dmSize = (short)Marshal.SizeOf(typeof(NativeDisplay.DEVMODE));
                    if (!NativeDisplay.EnumDisplaySettingsEx(deviceName, i, ref dm, 0)) break;
                    if (dm.dmPelsWidth < 100 || dm.dmPelsHeight < 100) continue;
                    string s = dm.dmPelsWidth + "×" + dm.dmPelsHeight;
                    if (!res.Contains(s)) res.Add(s);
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
            try
            {
                for (int i = 0; i < 2000; i++)
                {
                    var dm = new NativeDisplay.DEVMODE();
                    dm.dmSize = (short)Marshal.SizeOf(typeof(NativeDisplay.DEVMODE));
                    if (!NativeDisplay.EnumDisplaySettingsEx(deviceName, i, ref dm, 0)) break;
                    if (dm.dmPelsWidth != width || dm.dmPelsHeight != height) continue;
                    if (dm.dmDisplayFrequency <= 0) continue;
                    if (!freqs.Contains(dm.dmDisplayFrequency)) freqs.Add(dm.dmDisplayFrequency);
                }
            }
            catch (Exception ex) { Log.Write("GetFrequencies error: " + ex.Message); }
            freqs.Sort();
            return freqs;
        }

        static int[] Parse(string s)
        {
            MatchCollection m = Regex.Matches(s, "\\d+");
            int[] r = { 0, 0 };
            if (m.Count > 0) int.TryParse(m[0].Value, out r[0]);
            if (m.Count > 1) int.TryParse(m[1].Value, out r[1]);
            return r;
        }
    }

    // ============================ Physical display names ============================
    // EnumDisplayDevices lists all displays known to Windows, including disabled ones
    // (MultiMonitorTool's /stab omits some of them completely).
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
                if ((d.StateFlags & NativeDisplay.DISPLAY_DEVICE_ACTIVE) != 0) return true;
                var monitor = new NativeDisplay.DISPLAY_DEVICE();
                monitor.cb = Marshal.SizeOf(typeof(NativeDisplay.DISPLAY_DEVICE));
                return NativeDisplay.EnumDisplayDevices(deviceName, 0, ref monitor, 0) &&
                       !string.IsNullOrEmpty(monitor.DeviceID);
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
