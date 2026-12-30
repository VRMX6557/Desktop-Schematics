using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;

namespace MonitorPresets
{
    // Хранилище схем: schemes\*.scheme.json. Не читает старые preset-файлы.
    public static class SchemeStore
    {
        private static List<Scheme> cache;
        private static bool cacheValid;

        public static string Dir()
        {
            return Path.Combine(Tools.Root, "schemes");
        }

        public static string PathOf(string name)
        {
            return Path.Combine(Dir(), Tools.SafeName(name) + ".scheme.json");
        }

        private static JavaScriptSerializer Js()
        {
            return new JavaScriptSerializer();
        }

        public static List<Scheme> LoadAll()
        {
            if (DemoMode.Enabled) return CopySchemes(DemoData.Schemes);
            if (!cacheValid)
            {
                cache = ReadAllFromDisk();
                cacheValid = true;
            }
            // Кэш не отдаётся наружу: вызывающий получает независимые копии.
            return CopySchemes(cache);
        }

        public static void Reload()
        {
            InvalidateCache();
            LoadAll();
        }

        public static void InvalidateCache()
        {
            cacheValid = false;
        }

        private static List<Scheme> ReadAllFromDisk()
        {
            List<Scheme> res = new List<Scheme>();
            if (!Directory.Exists(Dir())) return res;
            foreach (string f in Directory.GetFiles(Dir(), "*.scheme.json"))
            {
                try { res.Add(FromJson(File.ReadAllText(f))); }
                catch (Exception ex) { Log.Write("bad scheme " + f + ": " + ex.Message); }
            }
            int next = 0;
            foreach (Scheme s in res) if (s.order < 0) s.order = next++;
            res.Sort(delegate(Scheme a, Scheme b)
            {
                if (a.order != b.order) return a.order.CompareTo(b.order);
                return string.Compare(a.name, b.name, StringComparison.OrdinalIgnoreCase);
            });
            return res;
        }

        public static Scheme FindScheme(string name)
        {
            foreach (Scheme s in LoadAll())
            {
                if (string.Equals(s.name, name, StringComparison.OrdinalIgnoreCase))
                    return CopyScheme(s);
            }
            return null;
        }

        private static List<Scheme> CopySchemes(List<Scheme> src)
        {
            List<Scheme> res = new List<Scheme>();
            if (src == null) return res;
            foreach (Scheme s in src) res.Add(CopyScheme(s));
            return res;
        }

        private static Scheme CopyScheme(Scheme s)
        {
            if (s == null) return null;
            Scheme c = new Scheme();
            c.name = s.name;
            c.created = s.created;
            c.order = s.order;
            c.applyBrightness = s.applyBrightness;
            c.applyDimming = s.applyDimming;
            c.monitors = CopyMonitors(s.monitors);
            return c;
        }

        private static List<MonitorRef> CopyMonitors(List<MonitorRef> src)
        {
            List<MonitorRef> res = new List<MonitorRef>();
            if (src == null) return res;
            foreach (MonitorRef m in src)
            {
                if (m == null) continue;
                MonitorRef cm = new MonitorRef();
                cm.name = m.name;
                cm.shortId = m.shortId;
                cm.monitorId = m.monitorId;
                cm.summary = m.summary;
                cm.enabled = m.enabled;
                cm.primary = m.primary;
                cm.brightness = m.brightness;
                cm.dimming = m.dimming;
                res.Add(cm);
            }
            return res;
        }

        public static void Save(Scheme s)
        {
            if (DemoMode.Enabled)
            {
                if (ReadOnlyGuard.Blocked("scheme save")) return;
                if (s != null)
                {
                    int idx = DemoData.Schemes.FindIndex(x => string.Equals(x.name, s.name, StringComparison.OrdinalIgnoreCase));
                    if (idx >= 0) DemoData.Schemes[idx] = CopyScheme(s);
                    else DemoData.Schemes.Add(CopyScheme(s));
                    DemoData.SetSchemeMonitors(s.name, DemoData.Monitors);
                    DemoData.AddLog("Схема сохранена (демо): " + s.name);
                    DemoData.Notify();
                }
                return;
            }
            if (ReadOnlyGuard.Blocked("scheme save")) return;
            if (s == null) return;
            if (!Directory.Exists(Dir())) Directory.CreateDirectory(Dir());
            SaveCore(s, true);
            InvalidateCache();
        }

        private static void SaveCore(Scheme s, bool log)
        {
            if (!Directory.Exists(Dir())) Directory.CreateDirectory(Dir());
            Dictionary<string, object> d = new Dictionary<string, object>();
            d["name"] = s.name;
            d["created"] = s.created;
            d["order"] = s.order;
            if (s.applyBrightness.HasValue) d["applyBrightness"] = s.applyBrightness.Value;
            if (s.applyDimming.HasValue) d["applyDimming"] = s.applyDimming.Value;
            List<object> monitors = new List<object>();
            foreach (MonitorRef m in s.monitors)
            {
                Dictionary<string, object> md = new Dictionary<string, object>();
                md["name"] = m.name;
                md["shortId"] = m.shortId;
                md["monitorId"] = m.monitorId;
                md["summary"] = m.summary;
                md["enabled"] = m.enabled;
                md["primary"] = m.primary;
                if (m.brightness.HasValue) md["brightness"] = m.brightness.Value;
                if (m.dimming.HasValue) md["dimming"] = m.dimming.Value;
                string mode = MirrorSchemePlanner.NormalizeMode(m.mode);
                if (mode == MirrorSchemePlanner.OffMode) mode = MirrorSchemePlanner.ExtendMode;   // mode=off shorthand disabled; not serialized
                if (mode != MirrorSchemePlanner.MirrorMode && mode != MirrorSchemePlanner.ExtendMode)
                {
                    // Unknown invalid values are preserved verbatim, never silently mapped to extend.
                    mode = (m.mode ?? "").Trim().ToLowerInvariant();
                    if (mode.Length == 0) mode = MirrorSchemePlanner.ExtendMode;
                }
                md["mode"] = mode;
                md["mirrorSource"] = m.mirrorSource ?? "";
                monitors.Add(md);
            }
            d["monitors"] = monitors;
            Tools.WriteTextAtomic(PathOf(s.name), Js().Serialize(d), new UTF8Encoding(true));
            InvalidateCache();
            if (log) Log.Write("scheme saved: " + s.name);
        }

        public static void SaveOrder(IEnumerable<Scheme> list)
        {
            if (DemoMode.Enabled)
            {
                var ordered = new List<Scheme>();
                int n = 0;
                foreach (Scheme s in list ?? new List<Scheme>()) { if (s == null) continue; s.order = n++; ordered.Add(CopyScheme(s)); }
                DemoData.Schemes.Clear();
                DemoData.Schemes.AddRange(ordered);
                DemoData.Notify();
                return;
            }
            int i = 0;
            foreach (Scheme s in list) { s.order = i++; SaveCore(s, false); }
            InvalidateCache();
            Log.Write("scheme order saved");
        }

        public static void Rename(Scheme s, string newName)
        {
            if (ReadOnlyGuard.Blocked("scheme rename")) return;
            if (DemoMode.Enabled)
            {
                if (s != null && !string.IsNullOrEmpty(newName))
                {
                    string old = s.name;
                    s.name = newName;
                    if (DemoData.SchemeMonitors.ContainsKey(old))
                    {
                        List<DemoMonitor> mons = DemoData.SchemeMonitors[old];
                        DemoData.SchemeMonitors.Remove(old);
                        DemoData.SchemeMonitors[newName] = mons;
                    }
                    DemoData.AddLog("Схема переименована (демо): " + old + " -> " + newName);
                    DemoData.Notify();
                }
                return;
            }
            InvalidateCache();
            string oldSafe = Tools.SafeName(s.name);
            string safeNew = Tools.SafeName(newName);
            bool caseOnly = string.Equals(oldSafe, safeNew, StringComparison.OrdinalIgnoreCase);
            string tag = Guid.NewGuid().ToString("N");
            string[] exts = new string[] { ".scheme.json", ".cfg", ".png", ".shot.txt" };
            List<object[]> moves = new List<object[]>();
            foreach (string ext in exts)
            {
                string src = Path.Combine(Dir(), oldSafe + ext);
                string staged = Path.Combine(Dir(), safeNew + ".ren." + tag + ext);
                string final = Path.Combine(Dir(), safeNew + ext);
                if (!caseOnly && File.Exists(final))
                    throw new IOException("Схема с таким именем уже существует");
                if (File.Exists(src)) moves.Add(new object[] { src, staged, final, ext });
            }
            try
            {
                foreach (object[] m in moves) File.Move((string)m[0], (string)m[1]);
                foreach (object[] m in moves)
                {
                    string final = (string)m[2];
                    if (File.Exists(final)) File.Delete(final);
                    File.Move((string)m[1], final);
                }
                s.name = safeNew;
                Save(s);
            }
            catch
            {
                foreach (object[] m in moves)
                {
                    if (File.Exists((string)m[1]) && !File.Exists((string)m[0]))
                        File.Move((string)m[1], (string)m[0]);
                }
                throw;
            }
        }

        public static void Delete(string name)
        {
            if (ReadOnlyGuard.Blocked("scheme delete")) return;
            if (DemoMode.Enabled)
            {
                DemoData.Schemes.RemoveAll(x => string.Equals(x.name, name, StringComparison.OrdinalIgnoreCase));
                DemoData.SchemeMonitors.Remove(name);
                DemoData.AddLog("Схема удалена (демо): " + name);
                DemoData.Notify();
                return;
            }
            InvalidateCache();
            string safe = Tools.SafeName(name);
            string[] exts = new string[] { ".scheme.json", ".cfg", ".png", ".shot.txt" };
            foreach (string ext in exts)
            {
                string path = Path.Combine(Dir(), safe + ext);
                if (File.Exists(path)) File.Delete(path);
            }
            Log.Write("scheme deleted: " + name);
        }

        public static Scheme FromJson(string json)
        {
            Dictionary<string, object> d = Js().Deserialize<Dictionary<string, object> >(json);
            Scheme s = new Scheme();
            object v;
            if (d.TryGetValue("name", out v) && v != null) s.name = v.ToString();
            if (d.TryGetValue("created", out v) && v != null) s.created = v.ToString();
            if (d.TryGetValue("order", out v) && v != null)
            {
                int o; if (int.TryParse(v.ToString(), out o)) s.order = o;
            }
            if (d.TryGetValue("applyBrightness", out v) && v != null) s.applyBrightness = Convert.ToBoolean(v);
            if (d.TryGetValue("applyDimming", out v) && v != null) s.applyDimming = Convert.ToBoolean(v);
            object ms;
            if (d.TryGetValue("monitors", out ms) && ms != null)
            {
                System.Collections.ArrayList arr = ms as System.Collections.ArrayList;
                if (arr != null)
                {
                    foreach (object item in arr)
                    {
                        Dictionary<string, object> md = item as Dictionary<string, object>;
                        if (md == null) continue;
                        MonitorRef m = new MonitorRef();
                        object mv;
                        if (md.TryGetValue("name", out mv) && mv != null) m.name = mv.ToString();
                        if (md.TryGetValue("shortId", out mv) && mv != null) m.shortId = mv.ToString();
                        if (md.TryGetValue("monitorId", out mv) && mv != null) m.monitorId = mv.ToString();
                        if (md.TryGetValue("summary", out mv) && mv != null) m.summary = mv.ToString();
                        if (md.TryGetValue("enabled", out mv) && mv != null) m.enabled = Convert.ToBoolean(mv);
                        if (md.TryGetValue("primary", out mv) && mv != null) m.primary = Convert.ToBoolean(mv);
                        if (md.TryGetValue("brightness", out mv) && mv != null) m.brightness = Convert.ToInt32(mv);
                        if (md.TryGetValue("dimming", out mv) && mv != null) m.dimming = Convert.ToInt32(mv);
                        // Full mirror: optional backward-compatible fields only.
                        // Legacy absent mode=extend; legacy mirrorSource=null.
                        if (md.TryGetValue("mirrorSource", out mv) && mv != null) m.mirrorSource = mv.ToString();
                        string rawMode = null;
                        if (md.TryGetValue("mode", out mv) && mv != null) rawMode = mv.ToString();
                        if (rawMode == null || rawMode.Trim().Length == 0)
                            m.mode = MirrorSchemePlanner.ExtendMode;
                        else
                        {
                            string normalized = MirrorSchemePlanner.NormalizeMode(rawMode);
                            if (normalized == MirrorSchemePlanner.OffMode)
                            {
                                m.enabled = false;                 // mode=off shorthand disabled; not serialized back
                                m.mode = MirrorSchemePlanner.ExtendMode;
                            }
                            else if (normalized == MirrorSchemePlanner.MirrorMode)
                                m.mode = MirrorSchemePlanner.MirrorMode;
                            else if (normalized == MirrorSchemePlanner.ExtendMode)
                                m.mode = MirrorSchemePlanner.ExtendMode;
                            else
                                m.mode = rawMode.Trim();            // invalid mode stays invalid; no silent extend
                        }
                        // Any supplied mirrorSource on disabled output is preserved; absent stays null; no remap.
                        s.monitors.Add(m);
                    }
                }
            }
            return s;
        }
    }
}
