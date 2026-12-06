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
                    cm.Primary = mr.primary;
                    cm.Brightness = mr.brightness;
                    cm.Dimming = mr.dimming;
                    if (cm.ShortId.Length == 0) cm.ShortId = mr.shortId;
                    if (cm.Width <= 0 || cm.Height <= 0 || cm.Freq <= 0)
                        ParseSummary(mr.summary, cm);
                    if (cm.Freq <= 0) cm.Freq = 60;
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
                    Enabled = mr.enabled, Primary = mr.primary, Label = mr.shortId,
                    Brightness = mr.brightness, Dimming = mr.dimming
                };
                ParseSummary(mr.summary, cm2);
                res.Add(cm2);
            }

            if (!res.Any(c => c.Primary && c.Enabled))
            {
                CfgMonitor firstEnabled = res.FirstOrDefault(c => c.Enabled);
                if (firstEnabled != null) firstEnabled.Primary = true;
            }

            foreach (CfgMonitor cm in res)
            {
                string key = cm.MonitorId.Length > 0 ? cm.MonitorId : cm.Name;
                string custom;
                cm.Label = names.TryGetValue(key, out custom) && custom.Length > 0
                    ? custom : (cm.ShortId.Length > 0 ? cm.ShortId : cm.Name);
            }
            return res;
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
                if (!seenMonitors.Add(cm.Name)) continue;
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
                sb.AppendLine("Width=" + (em.Info.Width > 0 ? em.Info.Width : 1920));
                sb.AppendLine("Height=" + (em.Info.Height > 0 ? em.Info.Height : 1080));
                sb.AppendLine("DisplayFlags=0");
                sb.AppendLine("DisplayFrequency=" + (em.Freq > 0 ? em.Freq : 60));
                sb.AppendLine("DisplayOrientation=" + Math.Max(0, Math.Min(3, em.OrientIndex)));
                sb.AppendLine("PositionX=" + em.X);
                sb.AppendLine("PositionY=" + em.Y);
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
                    case "positionx": if (int.TryParse(v, out n)) cur.PosX = n; break;
                    case "positiony": if (int.TryParse(v, out n)) cur.PosY = n; break;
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
                if (int.TryParse(pos.Groups[1].Value, out x)) cm.PosX = x;
                if (int.TryParse(pos.Groups[2].Value, out y)) cm.PosY = y;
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
                cm.Primary = true;
        }
    }
}
