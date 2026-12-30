using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace MonitorPresets
{
    // Снимок мониторов схемы: schemes\*.cfg + метаданные из Scheme.monitors.
    public static class SchemeLayout
    {
        public static string CfgPath(Scheme s)
        {
            if (s == null) return null;
            return Path.Combine(SchemeStore.Dir(), Tools.SafeName(s.name) + ".cfg");
        }

        public static List<CfgMonitor> Load(Scheme s)
        {
            List<CfgMonitor> res = new List<CfgMonitor>();
            if (s == null) return res;
            bool rawHasMirror = false;
            if (s.monitors != null)
                foreach (MonitorRef raw in s.monitors)
                    if (raw != null && MirrorSchemePlanner.IsMirror(raw.mode)) { rawHasMirror = true; break; }
            string cfg = CfgPath(s);
            if (!File.Exists(cfg)) return res;

            ParseCfgFile(cfg, res);

            Dictionary<string, string> names = Tools.LoadNames();
            foreach (CfgMonitor cm in res)
            {
                if (cm.ShortId.Length == 0 && cm.MonitorId.Length > 0)
                {
                    string[] parts = cm.MonitorId.Split('\\');
                    if (parts.Length > 1) cm.ShortId = parts[1];
                }
                MonitorRef mr = s.monitors.FirstOrDefault(r => r.monitorId.Length > 0 &&
                        string.Equals(r.monitorId, cm.MonitorId, StringComparison.OrdinalIgnoreCase))
                    ?? s.monitors.FirstOrDefault(r => string.Equals(r.name, cm.Name, StringComparison.OrdinalIgnoreCase))
                    ?? s.monitors.FirstOrDefault(r => r.shortId.Length > 0 &&
                        string.Equals(r.shortId, cm.ShortId, StringComparison.OrdinalIgnoreCase));
                if (mr != null)
                {
                    cm.Enabled = mr.enabled;
                    cm.Mode = MirrorSchemePlanner.NormalizeMode(mr.mode);
                    if (cm.Mode == MirrorSchemePlanner.OffMode) { cm.Enabled = false; cm.Mode = MirrorSchemePlanner.ExtendMode; }
                    if (cm.Mode.Length == 0) cm.Mode = MirrorSchemePlanner.ExtendMode;
                    cm.MirrorSource = mr.mirrorSource ?? "";
                    cm.Primary = mr.primary && cm.Enabled && (rawHasMirror || cm.Mode == MirrorSchemePlanner.ExtendMode);
                    cm.Brightness = mr.brightness;
                    cm.Dimming = mr.dimming;
                    if (cm.ShortId.Length == 0) cm.ShortId = mr.shortId;
                    if (cm.Width <= 0 || cm.Height <= 0 || cm.Freq <= 0)
                        ParseSummary(mr.summary, cm);
                    // CH-03: no invented 60 Hz; Freq=0 stays unknown.
                }
                else if (s.monitors.Count == 0)
                {
                    cm.Enabled = false;
                }
            }

            foreach (MonitorRef mr in s.monitors)
            {
                if (res.Any(c => (!string.IsNullOrEmpty(mr.monitorId) &&
                        string.Equals(c.MonitorId, mr.monitorId, StringComparison.OrdinalIgnoreCase)) ||
                    string.Equals(c.Name, mr.name, StringComparison.OrdinalIgnoreCase) ||
                    (!string.IsNullOrEmpty(mr.shortId) &&
                     string.Equals(c.ShortId, mr.shortId, StringComparison.OrdinalIgnoreCase))))
                    continue;
                CfgMonitor cm2 = new CfgMonitor
                {
                    Name = mr.name, MonitorId = mr.monitorId, ShortId = mr.shortId,
                    Enabled = mr.enabled, Primary = mr.primary && mr.enabled, Label = mr.shortId,
                    Brightness = mr.brightness, Dimming = mr.dimming,
                    Mode = MirrorSchemePlanner.NormalizeMode(mr.mode),
                    MirrorSource = mr.mirrorSource ?? ""
                };
                if (cm2.Mode == MirrorSchemePlanner.OffMode) { cm2.Enabled = false; cm2.Mode = MirrorSchemePlanner.ExtendMode; }
                if (cm2.Mode.Length == 0) cm2.Mode = MirrorSchemePlanner.ExtendMode;
                cm2.Primary = cm2.Primary && cm2.Enabled && (rawHasMirror || cm2.Mode == MirrorSchemePlanner.ExtendMode);
                ParseSummary(mr.summary, cm2);
                res.Add(cm2);
            }

            if (rawHasMirror)
            {
                // Full mirror validation must see conflicts/cycles/chains/source/Primary invalids;
                // repair only Primary when no invalid Primary conflict exists; never remap mirrorSource.
                int primaryCount = 0;
                bool anyPrimaryOnWrongOutput = false;
                foreach (CfgMonitor c in res)
                {
                    if (c == null) continue;
                    if (c.Primary) primaryCount++;
                    if (c.Primary && !CanBePrimary(c)) anyPrimaryOnWrongOutput = true;
                    // Keep invalid Primary on disabled/mirror outputs for MirrorSchemePlanner rejection;
                    // valid schemes already have disabled output Primary=false.
                }
                if (primaryCount <= 1 && !anyPrimaryOnWrongOutput) EnsurePrimaryPolicy(res);
            }
            else EnsurePrimaryPolicy(res);

            foreach (CfgMonitor cm in res)
            {
                string key = cm.MonitorId.Length > 0 ? cm.MonitorId : cm.Name;
                string custom;
                cm.Label = names.TryGetValue(key, out custom) && custom.Length > 0
                    ? custom : (cm.ShortId.Length > 0 ? cm.ShortId : cm.Name);
            }
            return res;
        }

        private static bool CanBePrimary(CfgMonitor c)
        {
            if (c == null || !c.Enabled || c.Mode != MirrorSchemePlanner.ExtendMode) return false;
            if (string.IsNullOrEmpty(c.Name)) return true;
            return DisplayDevices.IsConnected(c.Name);   // Primary only enabled connected mode=extend
        }

        public static void EnsurePrimaryPolicy(List<CfgMonitor> res)
        {
            if (res == null) return;
            bool hasExtendSource = res.Any(c => CanBePrimary(c));
            foreach (CfgMonitor c in res)
            {
                if (c == null) continue;
                bool canBePrimary = CanBePrimary(c);
                c.Primary = canBePrimary && c.Primary;
                if (!hasExtendSource) c.Primary = false;
            }
            if (!hasExtendSource) return;
            bool anyPrimary = res.Any(c => c.Primary);
            if (!anyPrimary)
            {
                CfgMonitor firstEnabledExtend = res.FirstOrDefault(c => CanBePrimary(c));
                if (firstEnabledExtend != null) firstEnabledExtend.Primary = true;
            }
            // exactly one Primary; disabled and mode=mirror outputs Primary=false
            bool seenPrimary = false;
            foreach (CfgMonitor c in res)
            {
                if (c == null) continue;
                if (c.Primary && !seenPrimary) seenPrimary = true;
                else c.Primary = false;
            }
        }

        // Геометрия мониторов из сохранённых config-файлов схем — чтобы показывать
        // отключённые мониторы, которые /stab не сообщает вовсе.
        public static List<CfgMonitor> KnownMonitors(string preferredSchemeName = null)
        {
            var all = new List<CfgMonitor>();
            var files = new List<string>();
            HashSet<string> seenFiles = new HashSet<string>(StringComparer.Ordinal);
            string preferred = string.IsNullOrEmpty(preferredSchemeName) ? null :
                Path.Combine(SchemeStore.Dir(), Tools.SafeName(preferredSchemeName) + ".cfg");
            if (preferred != null && File.Exists(preferred) && seenFiles.Add(preferred)) files.Add(preferred);
            if (Directory.Exists(SchemeStore.Dir()))
                foreach (string f in Directory.GetFiles(SchemeStore.Dir(), "*.cfg")
                        .OrderByDescending(f => File.GetLastWriteTimeUtc(f)))
                    if (seenFiles.Add(f)) files.Add(f);
            string rootCfg = Path.Combine(Tools.Root, "monitors.cfg");
            if (File.Exists(rootCfg) && seenFiles.Add(rootCfg)) files.Add(rootCfg);
            foreach (string f in files) ParseCfgFile(f, all);

            var res = new List<CfgMonitor>();
            HashSet<string> seenMonitors = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (CfgMonitor cm in all)
            {
                if (cm.Name.Length == 0) continue;
                // Поднимаем только физически подключённые записи: отсоединённый
                // монитор после «Обновить» в редактор не возвращается.
                if (!DisplayDevices.IsConnected(cm.Name)) continue;
                // CH-01: dedup key OrdinalIgnoreCase MonitorId -> ShortId -> Name,
                // not Name-only.
                string monKey = MonitorService.MonitorKey(cm.MonitorId, cm.ShortId, cm.Name);
                if (!seenMonitors.Add(monKey)) continue;
                if (cm.ShortId.Length == 0 && cm.MonitorId.Length > 0)
                {
                    string[] parts = cm.MonitorId.Split('\\');
                    if (parts.Length > 1) cm.ShortId = parts[1];
                }
                res.Add(cm);
            }
            return res;
        }

        public static void SaveConfig(Scheme s, IEnumerable<EditableMonitor> mons)
        {
            if (s == null) return;
            if (!Directory.Exists(SchemeStore.Dir())) Directory.CreateDirectory(SchemeStore.Dir());
            StringBuilder sb = new StringBuilder();
            int i = 0;
            foreach (EditableMonitor em in mons)
            {
                if (em.Info == null) continue;
                sb.AppendLine("[Monitor" + (i++) + "]");
                sb.AppendLine("Name=" + em.Info.Name);
                sb.AppendLine("MonitorID=" + em.Info.MonitorId);
                sb.AppendLine("SerialNumber=" + (em.Info.Serial ?? ""));
                sb.AppendLine("BitsPerPixel=32");
                sb.AppendLine("Width=" + (em.Info.Width > 0 ? em.Info.Width : 0));
                sb.AppendLine("Height=" + (em.Info.Height > 0 ? em.Info.Height : 0));
                sb.AppendLine("DisplayFlags=0");
                // CH-02/CH-03: no invented 1920/1080, no invented 60; DisplayFrequency=0 if unknown.
                sb.AppendLine("DisplayFrequency=" + (em.Freq > 0 ? em.Freq : 0));
                sb.AppendLine("DisplayOrientation=" + Math.Max(0, Math.Min(3, em.OrientIndex)));
                // CH-04 no invented 0,0: blank means unknown; numeric 0,0 is real DM_POSITION.
                sb.AppendLine("PositionX=" + (em.HasPosition ? em.X.ToString() : ""));
                sb.AppendLine("PositionY=" + (em.HasPosition ? em.Y.ToString() : ""));
            }
            Tools.WriteTextAtomic(CfgPath(s), sb.ToString(), new UTF8Encoding(false));
            Log.Write("scheme cfg rewritten: " + CfgPath(s));
        }
 
        internal static void ParseCfgFile(string cfg, List<CfgMonitor> res)
        {
            if (!File.Exists(cfg)) return;
            CfgMonitor cur = null;
            int before = res.Count;
            foreach (string raw in File.ReadAllLines(cfg))
            {
                string line = raw.Trim();
                if (line.Length == 0 || line.StartsWith(";")) continue;
                if (line.StartsWith("[") && line.EndsWith("]"))
                {
                    if (!line.StartsWith("[Monitor", StringComparison.OrdinalIgnoreCase)) { cur = null; continue; }
                    cur = new CfgMonitor();
                    res.Add(cur);
                    continue;
                }
                if (cur == null) continue;
                int p = line.IndexOf('=');
                if (p < 0) continue;
                string k = line.Substring(0, p).Trim().ToLowerInvariant();
                string v = line.Substring(p + 1).Trim();
                int n;
                switch (k)
                {
                    case "name": cur.Name = v; break;
                    case "monitorid": cur.MonitorId = v; break;
                    case "width": if (int.TryParse(v, out n)) cur.Width = n; break;
                    case "height": if (int.TryParse(v, out n)) cur.Height = n; break;
                    case "displayfrequency": if (int.TryParse(v, out n)) cur.Freq = n; break;
                    case "displayorientation": if (int.TryParse(v, out n)) cur.OrientIndex = Math.Max(0, Math.Min(3, n)); break;
                    case "positionx": if (int.TryParse(v, out n)) { cur.PosX = n; cur.HasPositionX = true; cur.HasPosition = cur.HasPositionX && cur.HasPositionY; } break;
                    case "positiony": if (int.TryParse(v, out n)) { cur.PosY = n; cur.HasPositionY = true; cur.HasPosition = cur.HasPositionX && cur.HasPositionY; } break;
                }
            }
            if (res.Count == before)
                Log.Write("WARNING: cfg file has no [Monitor*] sections: " + cfg);
        }

        internal static void ParseSummary(string summary, CfgMonitor cm)
        {
            if (string.IsNullOrEmpty(summary)) return;
            Match res = Regex.Match(summary, @"(\d+)\s*(?:x|×|X)\s*(\d+)");
            if (res.Success)
            {
                int w, h;
                if (int.TryParse(res.Groups[1].Value, out w)) cm.Width = w;
                if (int.TryParse(res.Groups[2].Value, out h)) cm.Height = h;
            }
            Match pos = Regex.Match(summary, @"(-?\d+)\s*,\s*(-?\d+)");
            if (pos.Success)
            {
                int x, y;
                bool hasX = int.TryParse(pos.Groups[1].Value, out x);
                bool hasY = int.TryParse(pos.Groups[2].Value, out y);
                if (hasX && hasY)
                {
                    cm.PosX = x;
                    cm.PosY = y;
                    cm.HasPositionX = true;
                    cm.HasPositionY = true;
                    cm.HasPosition = true;
                }
            }
            Match freq = Regex.Match(summary, @"@\s*(\d+)");
            if (freq.Success)
            {
                int f;
                if (int.TryParse(freq.Groups[1].Value, out f)) cm.Freq = f;
            }
            Match ori = Regex.Match(summary, @"(\d+)\s+Degrees", RegexOptions.IgnoreCase);
            if (ori.Success)
            {
                int o;
                if (int.TryParse(ori.Groups[1].Value, out o))
                    cm.OrientIndex = o == 90 ? 1 : o == 180 ? 2 : o == 270 ? 3 : 0;
            }
            if (summary.IndexOf("[основной]", StringComparison.OrdinalIgnoreCase) >= 0)
                cm.Primary = cm.Enabled;   // CH-01 Primary active-only
        }
    }
}
