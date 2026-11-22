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
    // ============================ PresetStore ============================
    public static partial class PresetStore
    {
        static JavaScriptSerializer Js() { return new JavaScriptSerializer(); }
        public static string PathOf(string name) { return Tools.PresetFile(name, ".preset.json"); }

        public static List<Preset> LoadAll()
        {
            var res = new List<Preset>();
            Tools.MigrateLegacyLayout();
            if (!Directory.Exists(Tools.PresetFilesDir)) return res;
            foreach (string f in Directory.GetFiles(Tools.PresetFilesDir, "*.preset.json"))
            {
                try { res.Add(FromJson(File.ReadAllText(f))); }
                catch (Exception ex) { Log.Write("bad preset " + f + ": " + ex.Message); }
            }
            // Presets without an explicit order go to the END, after the highest existing
            // index, so an imported preset never collides with an existing order.
            int next = 0;
            foreach (Preset p in res) if (p.order >= next) next = p.order + 1;
            foreach (Preset p in res) if (p.order < 0) p.order = next++;
            res.Sort((a, b) => a.order != b.order ? a.order.CompareTo(b.order)
                                                    : string.Compare(a.name, b.name, StringComparison.OrdinalIgnoreCase));
            return res;
        }

        public static void SaveOrder(IEnumerable<Preset> list)
        {
            int i = 0;
            foreach (Preset pr in list) { pr.order = i++; Save(pr); }
            Log.Write("preset order saved");
        }

        public static void Save(Preset pr)
        {
            if (!Directory.Exists(Tools.PresetFilesDir)) Directory.CreateDirectory(Tools.PresetFilesDir);
            var d = new Dictionary<string, object>();
            d["name"] = pr.name;
            d["created"] = pr.created;
            d["extendFirst"] = pr.extendFirst;
            d["desktopok"] = pr.desktopok;
            d["order"] = pr.order;
            d["iconLayout"] = pr.iconLayout ?? "";
            d["iconsSaved"] = pr.iconsSaved ?? "";
            var ms = new List<object>();
            foreach (MonitorRef m in pr.monitors)
            {
                var md = new Dictionary<string, object>();
                md["name"] = m.name; md["shortId"] = m.shortId; md["monitorId"] = m.monitorId;
                md["enabled"] = m.enabled; md["primary"] = m.primary; md["summary"] = m.summary;
                ms.Add(md);
            }
            d["monitors"] = ms;
            Tools.WriteTextAtomic(PathOf(pr.name), Js().Serialize(d), new UTF8Encoding(true));
            Log.Write("preset saved: " + pr.name);
        }

        public static void Rename(Preset pr, string newName)
        {
            string oldName = pr.name;
            if (string.Equals(oldName, newName, StringComparison.Ordinal)) return;
            string safeOld = Tools.SafeName(oldName), safeNew = Tools.SafeName(newName);
            string[] exts = { ".preset.json", ".cfg", ".dok", ".png", ".shot.txt" };
            bool caseOnly = string.Equals(safeOld, safeNew, StringComparison.OrdinalIgnoreCase);
            string tag = Guid.NewGuid().ToString("N");

            if (!caseOnly)
                foreach (string ext in exts)
                    if (File.Exists(Path.Combine(Tools.DirForExt(ext), safeNew + ext)))
                        throw new IOException("Пресет с таким именем уже существует.");

            // Сначала всё в уникальные временные имена — это позволяет переименовывать
            // только регистр и даёт возможность откатить при partial failure.
            var moves = new List<string[]>(); // { source, staged, final, ext }
            foreach (string ext in exts)
            {
                string dir = Tools.DirForExt(ext);
                string src = Path.Combine(dir, safeOld + ext);
                if (!File.Exists(src)) continue;
                moves.Add(new[] { src,
                    Path.Combine(dir, safeNew + ".ren." + tag + ext),
                    Path.Combine(dir, safeNew + ext), ext });
            }

            try
            {
                foreach (string[] m in moves) File.Move(m[0], m[1]);
                foreach (string[] m in moves)
                {
                    if (File.Exists(m[2])) File.Delete(m[2]);
                    File.Move(m[1], m[2]);
                }
                pr.name = safeNew;
                Save(pr);
            }
            catch
            {
                foreach (string[] m in moves)
                {
                    try
                    {
                        if (File.Exists(m[1])) File.Move(m[1], m[0]);
                        else if (File.Exists(m[2])) File.Move(m[2], m[0]);
                    }
                    catch (Exception ex) { Log.Write("preset rename rollback error: " + ex.Message); }
                }
                throw;
            }
            Log.Write("preset renamed: " + oldName + " -> " + safeNew);
        }

        // Полная копия пресета вместе со всеми сайдкарами (.cfg, .dok, .png, .shot.txt).
        public static string Duplicate(string name)
        {
            Preset src = LoadAll().FirstOrDefault(p => string.Equals(p.name, name, StringComparison.OrdinalIgnoreCase));
            if (src == null) throw new FileNotFoundException("Пресет не найден: " + name);
            string baseName = Tools.SafeName(name) + " - копия";
            string candidate = baseName;
            int n = 1;
            while (NameTaken(candidate)) candidate = baseName + " " + n++;
            string json = new JavaScriptSerializer().Serialize(src);
            Preset copy = FromJson(json);
            copy.name = candidate;
            copy.created = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
            copy.order = src.order + 1;
            Save(copy);
            foreach (string ext in PackExts)
            {
                if (string.Equals(ext, ".preset.json", StringComparison.OrdinalIgnoreCase)) continue;
                string from = Path.Combine(Tools.DirForExt(ext), Tools.SafeName(name) + ext);
                if (!File.Exists(from)) continue;
                File.Copy(from, Path.Combine(Tools.DirForExt(ext), Tools.SafeName(candidate) + ext), true);
            }
            Log.Write("preset duplicated: " + name + " -> " + candidate);
            return candidate;
        }

        public static void Delete(string name)
        {
            string p = PathOf(name);
            if (File.Exists(p)) File.Delete(p);
            string cfg = Tools.PresetFile(name, ".cfg");
            if (File.Exists(cfg)) File.Delete(cfg);
            string dok = Tools.PresetFile(name, ".dok");
            if (File.Exists(dok)) File.Delete(dok);
            string png = Tools.ShotFile(name, ".png");
            if (File.Exists(png)) File.Delete(png);
            string meta = DesktopCapture.MetaPathOf(name);
            if (File.Exists(meta)) File.Delete(meta);
            Log.Write("preset deleted: " + name);
        }

        static bool ToBool(object v, bool def)
        {
            if (v is bool) return (bool)v;
            if (v is string) return string.Equals((string)v, "true", StringComparison.OrdinalIgnoreCase);
            return def;
        }
        static string ToStr(object v) { return v == null ? "" : v.ToString(); }
        static int ToInt(object v, int def)
        {
            if (v == null) return def;
            int i;
            return int.TryParse(v.ToString(), System.Globalization.NumberStyles.Integer,
                System.Globalization.CultureInfo.InvariantCulture, out i) ? i : def;
        }

        public static Preset FromJson(string json)
        {
            var d = Js().Deserialize<Dictionary<string, object>>(json);
            if (d == null) throw new InvalidDataException("Пустой JSON пресета.");
            var pr = new Preset();
            object v;
            if (d.TryGetValue("name", out v)) pr.name = ToStr(v);
            if (d.TryGetValue("created", out v)) pr.created = ToStr(v);
            if (d.TryGetValue("extendFirst", out v)) pr.extendFirst = ToBool(v, true);
            if (d.TryGetValue("desktopok", out v)) pr.desktopok = ToBool(v, true);
            if (d.TryGetValue("order", out v)) pr.order = ToInt(v, -1);
            if (d.TryGetValue("iconLayout", out v)) pr.iconLayout = ToStr(v);
            if (d.TryGetValue("iconsSaved", out v)) pr.iconsSaved = ToStr(v);
            if (d.TryGetValue("monitors", out v) && v is IEnumerable)
            {
                foreach (object mm in (IEnumerable)v)
                {
                    var md = mm as Dictionary<string, object>;
                    if (md == null) continue;
                    var mr = new MonitorRef();
                    object x;
                    if (md.TryGetValue("name", out x)) mr.name = ToStr(x);
                    if (md.TryGetValue("shortId", out x)) mr.shortId = ToStr(x);
                    if (md.TryGetValue("monitorId", out x)) mr.monitorId = ToStr(x);
                    if (md.TryGetValue("summary", out x)) mr.summary = ToStr(x);
                    if (md.TryGetValue("enabled", out x)) mr.enabled = ToBool(x, true);
                    if (md.TryGetValue("primary", out x)) mr.primary = ToBool(x, false);
                    pr.monitors.Add(mr);
                }
            }
            return pr;
        }

        // -------- package export/import (.mppack) --------
        static readonly string[] PackExts = { ".preset.json", ".cfg", ".dok", ".png", ".shot.txt" };
        const string PackMagic = "MMPACK1";

        public static void ExportAll(string path)
        {
            var files = new List<string>();
            foreach (Preset pr in LoadAll())
                foreach (string ext in PackExts)
                {
                    string f = Path.Combine(Tools.DirForExt(ext), Tools.SafeName(pr.name) + ext);
                    if (File.Exists(f)) files.Add(f);
                }
            using (var fs = new FileStream(path, FileMode.Create, FileAccess.Write))
            using (var gz = new GZipStream(fs, CompressionMode.Compress))
            using (var bw = new BinaryWriter(gz, Encoding.UTF8))
            {
                bw.Write(PackMagic);
                bw.Write(files.Count);
                foreach (string f in files)
                {
                    byte[] data = File.ReadAllBytes(f);
                    bw.Write(Path.GetFileName(f));
                    bw.Write(data.Length);
                    bw.Write(data);
                }
            }
            Log.Write("presets exported: " + path + " (" + files.Count + " files)");
        }

        // Читает пакет, но ничего не записывает — используется предпросмотром импорта.
        public static Dictionary<string, Dictionary<string, byte[]>> ReadPackage(string path)
        {
            var groups = new Dictionary<string, Dictionary<string, byte[]>>(StringComparer.OrdinalIgnoreCase);
            using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read))
            using (var gz = new GZipStream(fs, CompressionMode.Decompress))
            using (var br = new BinaryReader(gz, Encoding.UTF8))
            {
                string magic = br.ReadString();
                if (magic != PackMagic) throw new InvalidDataException("Неизвестный формат пакета пресетов.");
                int count = br.ReadInt32();
                if (count < 0 || count > 2000) throw new InvalidDataException("Некорректное число файлов в пакете.");
                const int maxFileLen = 32 * 1024 * 1024;
                for (int i = 0; i < count; i++)
                {
                    string name = Path.GetFileName(br.ReadString() ?? "");
                    int len = br.ReadInt32();
                    if (len < 0 || len > maxFileLen)
                        throw new InvalidDataException("Некорректный размер файла в пакете.");
                    byte[] data = br.ReadBytes(len);
                    if (data.Length != len) throw new InvalidDataException("Пакет пресетов обрезан.");
                    string ext = PackExts.FirstOrDefault(e => name.EndsWith(e, StringComparison.OrdinalIgnoreCase));
                    if (ext == null) continue;
                    string baseName = Tools.SafeName(name.Substring(0, name.Length - ext.Length));
                    Dictionary<string, byte[]> group;
                    if (!groups.TryGetValue(baseName, out group))
                    {
                        group = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);
                        groups[baseName] = group;
                    }
                    group[ext] = data;
                }
            }
            return groups;
        }

        // Импортирует только отмеченные группы (если selected == null — все).
        public static List<string> ImportGroups(Dictionary<string, Dictionary<string, byte[]>> groups, HashSet<string> selected)
        {
            var imported = new List<string>();
            foreach (var kv in groups)
            {
                if (selected != null && !selected.Contains(kv.Key)) continue;
                ImportGroup(kv.Key, kv.Value, imported);
            }
            return imported;
        }

        // Полный бэкап каталога пресетов (включая библиотеку значков) перед импортом.
        public static string BackupPresets()
        {
            string dir = Path.Combine(Tools.Root, "Backup");
            Directory.CreateDirectory(dir);
            string dest = Path.Combine(dir, "presets_" + DateTime.Now.ToString("yyyyMMdd_HHmmss"));
            Directory.CreateDirectory(dest);
            string root = Tools.PresetsDir;
            foreach (string f in Directory.GetFiles(root, "*", SearchOption.AllDirectories))
            {
                string rel = f.Substring(root.Length).TrimStart('\\', '/');
                string target = Path.Combine(dest, rel);
                Directory.CreateDirectory(Path.GetDirectoryName(target));
                File.Copy(f, target, true);
            }
            Log.Write("presets backup: " + dest);
            return dest;
        }

        public static List<string> ImportSingleJson(string path)
        {
            string baseName = Path.GetFileNameWithoutExtension(path);
            var group = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);
            group[".preset.json"] = File.ReadAllBytes(path);
            foreach (string ext in PackExts)
            {
                if (ext == ".preset.json") continue;
                string sibling = Path.Combine(Path.GetDirectoryName(path) ?? "", baseName + ext);
                if (!File.Exists(sibling))
                    sibling = Path.Combine(Tools.DirForExt(ext), Tools.SafeName(baseName) + ext);
                if (File.Exists(sibling)) group[ext] = File.ReadAllBytes(sibling);
            }
            var imported = new List<string>();
            ImportGroup(baseName, group, imported);
            return imported;
        }

        static bool NameTaken(string name)
        {
            foreach (string ext in PackExts)
                if (File.Exists(Path.Combine(Tools.DirForExt(ext), Tools.SafeName(name) + ext))) return true;
            return false;
        }

        static void ImportGroup(string baseName, Dictionary<string, byte[]> group, List<string> imported)
        {
            byte[] json;
            if (!group.TryGetValue(".preset.json", out json)) return;
            string text = Encoding.UTF8.GetString(json).TrimStart('\uFEFF');
            Preset pr = FromJson(text);
            // Ни имя из пакета, ни имя из JSON не должны влиять на путь записи.
            string orig = Tools.SafeName(string.IsNullOrEmpty(pr.name) ? baseName : pr.name);
            pr.name = orig;
            int n = 1;
            while (NameTaken(pr.name)) pr.name = Tools.SafeName(orig + " (импорт " + n++ + ")");
            int maxOrder = 0;
            foreach (Preset p in LoadAll()) if (p.order >= maxOrder) maxOrder = p.order + 1;
            pr.order = maxOrder;
            Save(pr);
            foreach (var kv in group)
            {
                if (kv.Key == ".preset.json" || !PackExts.Contains(kv.Key)) continue;
                string dir = Tools.DirForExt(kv.Key);
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                File.WriteAllBytes(Path.Combine(dir, Tools.SafeName(pr.name) + kv.Key), kv.Value);
            }
            imported.Add(pr.name);
            Log.Write("preset imported: " + orig + " -> " + pr.name);
        }
    }

    // ==================== Icon layout library ====================
    // Раскладки значков хранятся отдельно от predefined-пресетов, чтобы можно было
    // комбинировать схему мониторов и значки независимо.
    public static partial class IconLayoutStore
    {
        public static string Dir { get { return Path.Combine(Tools.PresetsDir, "icons"); } }

        static void Ensure()
        {
            if (!Directory.Exists(Dir)) Directory.CreateDirectory(Dir);
        }

        public static string PathOf(string name)
        {
            return Path.Combine(Dir, Tools.SafeName(name) + ".dok");
        }

        public static string ShotPathOf(string name)
        {
            return Path.Combine(Dir, Tools.SafeName(name) + ".png");
        }

        public static string MetaPathOf(string name)
        {
            return Path.Combine(Dir, Tools.SafeName(name) + ".shot.txt");
        }

        public static bool HasShot(string name)
        {
            return File.Exists(ShotPathOf(name));
        }

        public static List<string> List()
        {
            Ensure();
            var res = new List<string>();
            foreach (string f in Directory.GetFiles(Dir, "*.dok"))
                res.Add(Path.GetFileNameWithoutExtension(f));
            res.Sort(StringComparer.OrdinalIgnoreCase);
            return res;
        }

        public static string SavedAt(string name)
        {
            string p = PathOf(name);
            return File.Exists(p) ? File.GetLastWriteTime(p).ToString("yyyy-MM-dd HH:mm") : "";
        }

        // Сохраняем раскладку значков и снимок рабочего стола (все мониторы),
        // как это делает «Сохранить значки» во вкладке «Пресеты».
        // Снимок и метаданные лежат рядом с .dok в папке icons, чтобы не
        // перезаписывать одноимённые файлы predefined-пресетов.
        public static bool SaveCurrentWithShot(string name, IntPtr hideWindow)
        {
            Ensure();
            bool shotOk = false;
            bool shotSkipped = AppUiSettings.ForbidScreenshots;
            if (!shotSkipped)
            {
                try { shotOk = DesktopCapture.Save(ShotPathOf(name), hideWindow, MetaPathOf(name)); }
                catch (Exception ex) { Log.Write("icon layout screenshot error: " + ex.Message); }
            }
            // DesktopOK вызываем ПОСЛЕ снимка: пока идёт захват, окна свёрнуты,
            // поэтому положение значков фиксируется в стабильном состоянии.
            MonitorService.DesktopOkSave(PathOf(name));
            Log.Write("icon layout saved with screenshot: " + name + " (shot=" + shotOk + ", skipped=" + shotSkipped + ")");
            return shotOk;
        }

        public static void SaveFromPreset(string name, Preset pr)
        {
            if (pr == null) throw new ArgumentNullException("pr");
            string src = Tools.PresetFile(pr.name, ".dok");
            if (!File.Exists(src)) throw new FileNotFoundException("У пресета нет сохранённых значков.", src);
            Ensure();
            File.Copy(src, PathOf(name), true);
            Log.Write("icon layout copied from preset: " + pr.name + " -> " + name);
        }

        public static void Load(string name)
        {
            string p = PathOf(name);
            if (!File.Exists(p)) throw new FileNotFoundException("Раскладка значков не найдена.", p);
            MonitorService.DesktopOkLoad(p);
            Log.Write("icon layout loaded: " + name);
        }

        public static void Rename(string oldName, string newName)
        {
            string a = PathOf(oldName), b = PathOf(newName);
            if (!File.Exists(a)) throw new FileNotFoundException("Раскладка значков не найдена.", a);
            if (File.Exists(b)) throw new IOException("Раскладка с таким именем уже существует.");
            Ensure();
            File.Move(a, b);
            foreach (string suffix in new[] { ".png", ".shot.txt" })
            {
                string from = Path.Combine(Dir, Tools.SafeName(oldName) + suffix);
                string to = Path.Combine(Dir, Tools.SafeName(newName) + suffix);
                if (File.Exists(from) && !File.Exists(to)) File.Move(from, to);
            }
            // Переносим ссылки во всех пресетах.
            foreach (Preset pr in PresetStore.LoadAll())
            {
                if (!string.Equals(pr.iconLayout, oldName, StringComparison.OrdinalIgnoreCase)) continue;
                pr.iconLayout = newName;
                PresetStore.Save(pr);
            }
            Log.Write("icon layout renamed: " + oldName + " -> " + newName);
        }

        public static void Delete(string name)
        {
            string p = PathOf(name);
            if (File.Exists(p)) File.Delete(p);
            foreach (string suffix in new[] { ".png", ".shot.txt" })
            {
                string sidecar = Path.Combine(Dir, Tools.SafeName(name) + suffix);
                if (File.Exists(sidecar)) File.Delete(sidecar);
            }
            foreach (Preset pr in PresetStore.LoadAll())
            {
                if (!string.Equals(pr.iconLayout, name, StringComparison.OrdinalIgnoreCase)) continue;
                pr.iconLayout = "";
                PresetStore.Save(pr);
            }
            Log.Write("icon layout deleted: " + name);
        }
    }

    // ==================== Preset layout preview (from .cfg) ====================
    public class CfgMonitor
    {
        public string Name = "";
        public string MonitorId = "";
        public string ShortId = "";
        public string Label = "";
        public int Width = 0, Height = 0, Freq = 0, OrientIndex = 0, PosX = 0, PosY = 0;
        public bool Primary = false, Enabled = true;
    }

    public static partial class PresetLayout
    {
        public static List<CfgMonitor> Load(Preset pr)
        {
            var res = new List<CfgMonitor>();
            if (pr == null) return res;
            string cfg = Tools.PresetFile(pr.name, ".cfg");
            if (!File.Exists(cfg)) return res;

            ParseCfgFile(cfg, res);

            var names = Tools.LoadNames();
            foreach (CfgMonitor cm in res)
            {
                if (cm.ShortId.Length == 0 && cm.MonitorId.Length > 0)
                {
                    string[] parts = cm.MonitorId.Split('\\');
                    if (parts.Length > 1) cm.ShortId = parts[1];
                }
                MonitorRef mr = pr.monitors.FirstOrDefault(r => r.monitorId.Length > 0 &&
                        string.Equals(r.monitorId, cm.MonitorId, StringComparison.OrdinalIgnoreCase))
                    ?? pr.monitors.FirstOrDefault(r => string.Equals(r.name, cm.Name, StringComparison.OrdinalIgnoreCase))
                    ?? pr.monitors.FirstOrDefault(r => r.shortId.Length > 0 &&
                        string.Equals(r.shortId, cm.ShortId, StringComparison.OrdinalIgnoreCase));
                if (mr != null)
                {
                    cm.Enabled = mr.enabled;
                    cm.Primary = mr.primary;
                    if (cm.ShortId.Length == 0) cm.ShortId = mr.shortId;
                    // MMT /SaveConfig writes 0x0 for switched-off monitors — take the
                    // real geometry from the preset metadata instead.
                    if (cm.Width <= 0 || cm.Height <= 0 || cm.Freq <= 0) ParseSummary(mr.summary, cm);
                    if (cm.Freq <= 0) cm.Freq = 60;
                }
                else if (pr.monitors.Count == 0)
                {
                    // preset metadata lists nobody → everybody from the snapshot is off
                    cm.Enabled = false;
                }
            }

            // Monitors present in the preset (e.g. switched off) but missing from the
            // .cfg snapshot are still shown on the preview, using the saved summary.
            foreach (MonitorRef mr in pr.monitors)
            {
                if (res.Any(c => (!string.IsNullOrEmpty(mr.monitorId) &&
                        string.Equals(c.MonitorId, mr.monitorId, StringComparison.OrdinalIgnoreCase)) ||
                    string.Equals(c.Name, mr.name, StringComparison.OrdinalIgnoreCase) ||
                    (!string.IsNullOrEmpty(mr.shortId) &&
                     string.Equals(c.ShortId, mr.shortId, StringComparison.OrdinalIgnoreCase))))
                    continue;
                var cm2 = new CfgMonitor
                {
                    Name = mr.name, MonitorId = mr.monitorId, ShortId = mr.shortId,
                    Enabled = mr.enabled, Primary = mr.primary, Label = mr.shortId
                };
                ParseSummary(mr.summary, cm2);
                res.Add(cm2);
            }

            // A preview must always show which monitor is primary. If the saved
            // metadata does not mark one, fall back to the first enabled monitor.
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
                    // В .cfg бывают и другие секции ([General] и т.п.) — они не мониторы.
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

        // Geometry of monitors known from saved configs — used to show disabled
        // monitors that /stab does not report at all.
        public static List<CfgMonitor> KnownMonitors(string preferredPresetName = null)
        {
            var all = new List<CfgMonitor>();
            var files = new List<string>();
            string preferred = string.IsNullOrEmpty(preferredPresetName) ? null :
                Tools.PresetFile(preferredPresetName, ".cfg");
            if (preferred != null && File.Exists(preferred)) files.Add(preferred);
            if (Directory.Exists(Tools.PresetFilesDir))
                foreach (string f in Directory.GetFiles(Tools.PresetFilesDir, "*.cfg")
                        .OrderByDescending(f => File.GetLastWriteTimeUtc(f)))
                    if (!files.Contains(f)) files.Add(f);
            string rootCfg = Path.Combine(Tools.Root, "monitors.cfg");
            if (File.Exists(rootCfg)) files.Add(rootCfg);
            foreach (string f in files) ParseCfgFile(f, all);

            var res = new List<CfgMonitor>();
            foreach (CfgMonitor cm in all)
            {
                if (cm.Name.Length == 0) continue;
                if (res.Any(c => string.Equals(c.Name, cm.Name, StringComparison.OrdinalIgnoreCase))) continue;
                if (cm.ShortId.Length == 0 && cm.MonitorId.Length > 0)
                {
                    string[] parts = cm.MonitorId.Split('\\');
                    if (parts.Length > 1) cm.ShortId = parts[1];
                }
                res.Add(cm);
            }
            return res;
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

        // Rewrite the preset's sidecar .cfg from the scheme editor state.
        public static void SaveConfig(Preset pr, IEnumerable<EditableMonitor> mons)
        {
            if (pr == null) return;
            string cfg = Tools.PresetFile(pr.name, ".cfg");
            var sb = new StringBuilder();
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
            Tools.WriteTextAtomic(cfg, sb.ToString(), new UTF8Encoding(false));
            Log.Write("preset cfg rewritten: " + cfg);
        }
    }

    // ============================ Autostart ============================
    public static partial class AutoStart
    {
        const string Key = @"Software\Microsoft\Windows\CurrentVersion\Run";
        const string Val = "MonitorPresetsApp";

        public static bool IsEnabled()
        {
            try
            {
                using (var k = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(Key, false))
                    return k != null && k.GetValue(Val) != null;
            }
            catch { return false; }
        }

        public static void Set(bool on)
        {
            try
            {
                using (var k = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(Key, true)
                               ?? Microsoft.Win32.Registry.CurrentUser.CreateSubKey(Key))
                {
                    if (k == null) return;
                    if (on) k.SetValue(Val, "\"" + System.Reflection.Assembly.GetExecutingAssembly().Location + "\"");
                    else k.DeleteValue(Val, false);
                }
                Log.Write("autostart = " + on);
            }
            catch (Exception ex) { Log.Write("autostart error: " + ex.Message); }
        }
    }
}
