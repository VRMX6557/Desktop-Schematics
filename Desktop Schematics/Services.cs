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
    // ============================ Logging ============================
    public static class Log
    {
        static readonly string LogPath = Path.Combine(Path.GetTempPath(), "DesktopSchematics.log");
        static readonly object Sync = new object();
        public static void Write(string s)
        {
            try
            {
                lock (Sync)
                {
                    try
                    {
                        if (File.Exists(LogPath) && new FileInfo(LogPath).Length > 1048576)
                        {
                            string old = LogPath + ".old";
                            if (File.Exists(old)) File.Delete(old);
                            File.Move(LogPath, old);
                        }
                    }
                    catch { } // intentional-logger-swallow: запись в лог внутри Log.Write вызвала бы рекурсию.
                    File.AppendAllText(LogPath, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "  " + s + Environment.NewLine);
                }
            }
            catch { } // intentional-logger-swallow: последняя точка отказа логгера, запись здесь рекурсивна.
        }
    }

    // ============================ Delays ============================
    public static class D
    {
        // Опрос состояния вместо слепых пауз при применении пресета/схемы.
        public const int PollIntervalMs = 300;
        public const int PollTimeoutMs = 7000;
        public const int ExtendSettleMs = 1200;

        public delegate bool WaitCondition();

        // Ждёт выполнения условия с общим таймаутом вместо фиксированной паузы.
        // Возвращает true, если условие выполнено (в том числе на последней проверке).
        public static bool WaitUntil(WaitCondition condition, int timeoutMs, int intervalMs)
        {
            if (condition == null) return false;
            if (intervalMs <= 0) intervalMs = 50;
            Stopwatch sw = Stopwatch.StartNew();
            while (sw.ElapsedMilliseconds < timeoutMs)
            {
                if (condition()) { sw.Stop(); return true; }
                Thread.Sleep(intervalMs);
            }
            sw.Stop();
            return condition();
        }
    }

    // ============================ Tools paths ============================
    public static class Tools
    {
        // exe может лежать как в корне Tools, так и в подпапке Desktop Schematics —
        // ищем каталог с инструментами/пресетами вверх по дереву.
        public static readonly string Root = DetectRoot();

        static string DetectRoot()
        {
            string start = AppDomain.CurrentDomain.BaseDirectory;
            string dir = start;
            for (int i = 0; i < 5 && !string.IsNullOrEmpty(dir); i++)
            {
                if (File.Exists(Path.Combine(dir, "MultiMonitorTool.exe")) ||
                    File.Exists(Path.Combine(dir, "DesktopOK.exe")) ||
                    Directory.Exists(Path.Combine(dir, "presets")))
                    return dir;
                dir = Path.GetDirectoryName(dir.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
            }
            return start;
        }

        // Старые привязки хранили имя схемы под ключом "preset". Перед каждой
        // десериализацией приводим JSON к новому ключу "scheme"; вызов идемпотентен.
        public static string NormalizeBindingJson(string json)
        {
            if (string.IsNullOrEmpty(json)) return json;
            if (json.Contains("\"scheme\"")) return json;
            return Regex.Replace(json, "(?<!\\\\)\"preset\"\\s*:", "\"scheme\":");
        }

        static readonly Dictionary<string, string> ToolCache = new Dictionary<string, string>();

        public static string Mmt { get { return Find("MultiMonitorTool.exe", "mmt"); } }
        public static string Dok { get { return Find("DesktopOK.exe", "dok"); } }
        public static string PresetsDir { get { return Path.Combine(Root, "presets"); } }
        // Сценарии хранятся по одному файлу на объект — как пресеты и значки.
        public static string HotkeysDir { get { return Path.Combine(Root, "hotkeys"); } }
        public static string EventsDir { get { return Path.Combine(Root, "events"); } }

        // Описания пресетов и скриншоты лежат в разных подпапках.
        public static string PresetFilesDir { get { return Path.Combine(PresetsDir, "presets"); } }
        public static string ShotsDir { get { return Path.Combine(PresetsDir, "screenshots"); } }

        // Снимок и его геометрия (.png / .shot.txt) идут в screenshots,
        // всё остальное (.preset.json / .cfg / .dok) — в presets.
        public static string DirForExt(string ext)
        {
            return (string.Equals(ext, ".png", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(ext, ".shot.txt", StringComparison.OrdinalIgnoreCase))
                ? ShotsDir : PresetFilesDir;
        }

        // Удаляет только файлы снимков в трёх хранилищах. Описания,текстовые
        // метаданные раскладок и прочие пользовательские файлы не трогаются.
        public static int DeleteScreenshots()
        {
            int count = 0;
            string[] dirs = { ShotsDir, IconLayoutStore.Dir, WindowLayoutStore.Dir };
            foreach (string dir in dirs)
            {
                if (!Directory.Exists(dir)) continue;
                string[] files;
                try
                {
                    var found = new List<string>();
                    found.AddRange(Directory.GetFiles(dir, "*.png"));
                    found.AddRange(Directory.GetFiles(dir, "*.shot.txt"));
                    files = found.ToArray();
                }
                catch (Exception ex)
                {
                    Log.Write("screenshot list error: " + ex.Message);
                    continue;
                }
                foreach (string file in files)
                {
                    try { File.Delete(file); count++; }
                    catch (Exception ex) { Log.Write("screenshot delete error: " + ex.Message); }
                }
            }
            return count;
        }

        public static string PresetFile(string name, string ext)
        {
            return Path.Combine(PresetFilesDir, SafeName(name) + ext);
        }

        public static string ShotFile(string name, string ext)
        {
            return Path.Combine(ShotsDir, SafeName(name) + ext);
        }

        static Tools()
        {
            MigrateLegacyLayout();
        }

        // Однократная миграция старой «плоской» структуры: файлы из корня presets
        // переезжают в presets\presets и presets\screenshots. Ничего не удаляем:
        // если файл с таким именем уже есть в целевой папке, оригинал остаётся на месте.
        public static void MigrateLegacyLayout()
        {
            try
            {
                string root = PresetsDir;
                if (!Directory.Exists(root)) return;
                Directory.CreateDirectory(PresetFilesDir);
                Directory.CreateDirectory(ShotsDir);
                foreach (string f in Directory.GetFiles(root))
                {
                    string name = Path.GetFileName(f);
                    string ext = null;
                    if (name.EndsWith(".preset.json", StringComparison.OrdinalIgnoreCase)) ext = ".preset.json";
                    else if (name.EndsWith(".shot.txt", StringComparison.OrdinalIgnoreCase)) ext = ".shot.txt";
                    else if (name.EndsWith(".cfg", StringComparison.OrdinalIgnoreCase)) ext = ".cfg";
                    else if (name.EndsWith(".dok", StringComparison.OrdinalIgnoreCase)) ext = ".dok";
                    else if (name.EndsWith(".png", StringComparison.OrdinalIgnoreCase)) ext = ".png";
                    if (ext == null) continue;
                    string dest = Path.Combine(DirForExt(ext), name);
                    if (string.Equals(f, dest, StringComparison.OrdinalIgnoreCase)) continue;
                    if (File.Exists(dest)) { Log.Write("migration: target exists, kept original " + f); continue; }
                    File.Move(f, dest);
                    Log.Write("migration: " + f + " -> " + dest);
                }
            }
            catch (Exception ex) { Log.Write("migration error: " + ex.Message); }
        }

        // Имя пресета используется как имя файла: вырезаем разделители путей и прочие
        // недопустимые символы, чтобы импорт не мог выйти за пределы папки presets.
        public static string SafeName(string name)
        {
            string s = Path.GetFileName(name ?? "");
            foreach (char c in Path.GetInvalidFileNameChars()) s = s.Replace(c, '_');
            s = s.Trim();
            if (s.Length == 0 || s == "." || s == "..") s = "preset";
            if (s.Length > 120) s = s.Substring(0, 120);
            return s;
        }

        // Запись через временный файл: сбой в середине не оставляет битый пресет.
        public static void WriteTextAtomic(string path, string text, Encoding encoding)
        {
            string dir = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);
            string tmp = path + ".tmp." + Guid.NewGuid().ToString("N");
            try
            {
                File.WriteAllText(tmp, text, encoding);
                if (File.Exists(path))
                {
                    try { File.Replace(tmp, path, null); }
                    catch
                    {
                        File.Delete(path);
                        File.Move(tmp, path);
                    }
                }
                else File.Move(tmp, path);
            }
            finally { try { if (File.Exists(tmp)) File.Delete(tmp); } catch (Exception ex) { Log.Write("atomic write temp cleanup error: " + ex.Message); } }
        }

        // -------- user-defined monitor names (key = full Monitor ID) --------
        static string SettingsPath { get { return Path.Combine(Root, "presets.settings.json"); } }

        public static Dictionary<string, string> LoadNames()
        {
            var res = new Dictionary<string, string>();
            try
            {
                if (File.Exists(SettingsPath))
                {
                    var js = new JavaScriptSerializer();
                    var d = js.Deserialize<Dictionary<string, object>>(System.IO.File.ReadAllText(SettingsPath));
                    object v;
                    if (d != null && d.TryGetValue("names", out v))
                    {
                        var nd = v as Dictionary<string, object>;
                        if (nd != null)
                            foreach (var kv in nd) res[kv.Key] = kv.Value == null ? "" : kv.Value.ToString();
                    }
                }
            }
            catch (Exception ex) { Log.Write("LoadNames error: " + ex.Message); }
            return res;
        }

        public static void SaveName(string key, string value)
        {
            try
            {
                var js = new JavaScriptSerializer();
                var d = new Dictionary<string, object>();
                if (File.Exists(SettingsPath))
                    d = js.Deserialize<Dictionary<string, object>>(System.IO.File.ReadAllText(SettingsPath)) ?? new Dictionary<string, object>();
                Dictionary<string, object> names;
                object v;
                if (d.TryGetValue("names", out v))
                {
                    names = v as Dictionary<string, object>;
                    if (names == null) { names = new Dictionary<string, object>(); d["names"] = names; }
                }
                else { names = new Dictionary<string, object>(); d["names"] = names; }
                if (string.IsNullOrEmpty(value)) names.Remove(key); else names[key] = value;
                WriteTextAtomic(SettingsPath, js.Serialize(d), new UTF8Encoding(true));
            }
            catch (Exception ex) { Log.Write("SaveName error: " + ex.Message); }
        }

        // -------- per-monitor Windows display scale (percent), key = full Monitor ID --------
        public static Dictionary<string, int> LoadScales()
        {
            var res = new Dictionary<string, int>();
            try
            {
                if (File.Exists(SettingsPath))
                {
                    var js = new JavaScriptSerializer();
                    var d = js.Deserialize<Dictionary<string, object>>(System.IO.File.ReadAllText(SettingsPath));
                    object v;
                    if (d != null && d.TryGetValue("scales", out v))
                    {
                        var sd = v as Dictionary<string, object>;
                        if (sd != null)
                            foreach (var kv in sd)
                            {
                                int n;
                                if (int.TryParse(kv.Value == null ? "" : kv.Value.ToString(), out n) && n >= 100)
                                    res[kv.Key] = n;
                            }
                    }
                }
            }
            catch (Exception ex) { Log.Write("LoadScales error: " + ex.Message); }
            return res;
        }

        public static void SaveScale(string key, int percent)
        {
            try
            {
                var js = new JavaScriptSerializer();
                var d = new Dictionary<string, object>();
                if (File.Exists(SettingsPath))
                    d = js.Deserialize<Dictionary<string, object>>(System.IO.File.ReadAllText(SettingsPath)) ?? new Dictionary<string, object>();
                Dictionary<string, object> scales;
                object v;
                if (d.TryGetValue("scales", out v))
                {
                    scales = v as Dictionary<string, object>;
                    if (scales == null) { scales = new Dictionary<string, object>(); d["scales"] = scales; }
                }
                else { scales = new Dictionary<string, object>(); d["scales"] = scales; }
                if (percent <= 100) scales.Remove(key); else scales[key] = percent;
                WriteTextAtomic(SettingsPath, js.Serialize(d), new UTF8Encoding(true));
            }
            catch (Exception ex) { Log.Write("SaveScale error: " + ex.Message); }
        }

        static string Find(string file, string settingsKey)
        {
            string key = file + "|" + settingsKey;
            lock (ToolCache)
            {
                string cached;
                if (ToolCache.TryGetValue(key, out cached)) return cached;
            }
            string result = Path.Combine(Root, file);
            if (!File.Exists(result))
            {
                try
                {
                    string sp = Path.Combine(Root, "presets.settings.json");
                    if (File.Exists(sp))
                    {
                        var js = new JavaScriptSerializer();
                        var d = js.Deserialize<Dictionary<string, object>>(System.IO.File.ReadAllText(sp));
                        object v;
                        if (d != null && d.TryGetValue(settingsKey, out v) && v != null)
                        {
                            string s = v.ToString();
                            if (File.Exists(s)) result = s;
                            else
                            {
                                string s2 = Path.Combine(Root, s);
                                if (File.Exists(s2)) result = s2;
                            }
                        }
                    }
                }
                catch (Exception ex) { Log.Write("settings.json error: " + ex.Message); }
            }
            lock (ToolCache) ToolCache[key] = result;
            return result;
        }
    }

    // ============================ Editable monitor (scheme editor) ============================
    public class EditableMonitor
    {
        public MonitorInfo Info;
        public string CustomName = "";   // user-defined name ("" = show ShortId)
        public int X, Y;             // virtual position
        public int Freq;             // Hz
        public int OrientIndex;      // 0..3
        public bool Primary;
        public bool Enabled = true;
        public int DpiScale = 100;   // per-monitor Windows scaling (percent), stored in presets.settings.json
    }

}
