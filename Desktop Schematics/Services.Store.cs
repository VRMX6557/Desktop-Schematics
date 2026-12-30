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
    // ==================== Icon layout library ====================
    // Раскладки значков хранятся отдельно от predefined-пресетов, чтобы можно было
    // комбинировать схему мониторов и значки независимо.
    public static partial class IconLayoutStore
    {
        public static string Dir { get { return Path.Combine(Tools.PresetsDir, "icons_data", "icons"); } }
        public static string ShotsDir { get { return Path.Combine(Tools.PresetsDir, "icons_data", "icons_screenshots"); } }

        static void Ensure()
        {
            if (!Directory.Exists(Dir)) Directory.CreateDirectory(Dir);
            if (!Directory.Exists(ShotsDir)) Directory.CreateDirectory(ShotsDir);
        }

        public static string PathOf(string name)
        {
            return Path.Combine(Dir, Tools.SafeName(name) + ".dok");
        }

        public static string ShotPathOf(string name)
        {
            return Path.Combine(ShotsDir, "Значки - " + Tools.SafeName(name) + ".png");
        }

        public static string MetaPathOf(string name)
        {
            return Path.Combine(ShotsDir, "Значки - " + Tools.SafeName(name) + ".shot.txt");
        }

        static string ShotFileOf(string name, string suffix)
        {
            return Path.Combine(ShotsDir, "Значки - " + Tools.SafeName(name) + suffix);
        }

        public static bool HasShot(string name)
        {
            return !DemoMode.Enabled && File.Exists(ShotPathOf(name));
        }

        public static List<string> List()
        {
            if (DemoMode.Enabled)
            {
                var demo = new List<string>(DemoData.IconLayouts);
                demo.Sort(StringComparer.OrdinalIgnoreCase);
                return demo;
            }
            Ensure();
            var res = new List<string>();
            foreach (string f in Directory.GetFiles(Dir, "*.dok"))
                res.Add(Path.GetFileNameWithoutExtension(f));
            res.Sort(StringComparer.OrdinalIgnoreCase);
            return res;
        }

        public static string SavedAt(string name)
        {
            if (DemoMode.Enabled) return "";
            string p = PathOf(name);
            return File.Exists(p) ? File.GetLastWriteTime(p).ToString("yyyy-MM-dd HH:mm") : "";
        }

        // Сохраняем раскладку значков и снимок рабочего стола (все мониторы).
        // Описание лежит в icons_data\icons, снимок и метаданные — в icons_data\icons_screenshots.
        public static bool SaveCurrentWithShot(string name, IntPtr hideWindow)
        {
            if (ReadOnlyGuard.Blocked("icons save")) return false;
            if (DemoMode.Enabled)
            {
                if (!string.IsNullOrEmpty(name) && !DemoData.IconLayouts.Contains(name))
                {
                    DemoData.IconLayouts.Add(name);
                    DemoData.AddLog("Раскладка значков сохранена (демо): " + name);
                    DemoData.Notify();
                }
                return !AppUiSettings.ForbidScreenshots;
            }
            Ensure();
            bool shotOk = false;
            bool shotSkipped = AppUiSettings.ForbidScreenshots;
            if (!shotSkipped)
            {
                try { shotOk = DesktopCapture.Save(ShotPathOf(name), hideWindow, MetaPathOf(name)); }
                catch (Exception ex) { Log.Write("icon layout screenshot error: " + ex.Message); }
            }
            // Значки сохраняем ПОСЛЕ снимка: пока идёт захват, окна свёрнуты,
            // поэтому положение значков фиксируется в стабильном состоянии.
            // Нативно через SysListView32 (.dok), без сторонней утилиты.
            DesktopIcons.IconsSave(PathOf(name));
            Log.Write("icon layout saved with screenshot: " + name + " (shot=" + shotOk + ", skipped=" + shotSkipped + ")");
            return shotOk;
        }

        // Создать раскладку из уже существующего .dok-файла (дублирование, импорт).
        public static void Save(string name, string sourceDok)
        {
            if (ReadOnlyGuard.Blocked("icons save")) return;
            if (DemoMode.Enabled)
            {
                if (!string.IsNullOrEmpty(name) && !DemoData.IconLayouts.Contains(name)) DemoData.IconLayouts.Add(name);
                DemoData.AddLog("Раскладка значков скопирована (демо): " + name);
                DemoData.Notify();
                return;
            }
            if (string.IsNullOrEmpty(sourceDok)) throw new ArgumentNullException("sourceDok");
            if (!File.Exists(sourceDok)) throw new FileNotFoundException("Источник значков не найден.", sourceDok);
            Ensure();
            File.Copy(sourceDok, PathOf(name), true);
            Log.Write("icon layout saved: " + sourceDok + " -> " + name);
        }

        public static bool Load(string name)
        {
            bool changed;
            return Load(name, out changed);
        }

        public static bool Load(string name, out bool changed)
        {
            changed = false;
            if (DemoMode.Enabled)
            {
                DemoData.AddLog("Раскладка значков загружена (демо): " + name);
                changed = true;
                return true;
            }
            string p = PathOf(name);
            if (!File.Exists(p)) throw new FileNotFoundException("Раскладка значков не найдена.", p);
            // Нативно через SysListView32, без сторонней утилиты.
            DesktopIcons.IconsLoad(p, out changed);
            Log.Write("icon layout loaded: " + name);
            return true;
        }

        public static void Rename(string oldName, string newName)
        {
            if (ReadOnlyGuard.Blocked("icons rename")) return;
            if (DemoMode.Enabled)
            {
                int idx = DemoData.IconLayouts.FindIndex(x => string.Equals(x, oldName, StringComparison.OrdinalIgnoreCase));
                if (idx >= 0) DemoData.IconLayouts[idx] = newName;
                DemoData.AddLog("Раскладка значков переименована (демо): " + oldName + " -> " + newName);
                DemoData.Notify();
                return;
            }
            string a = PathOf(oldName), b = PathOf(newName);
            if (!File.Exists(a)) throw new FileNotFoundException("Раскладка значков не найдена.", a);
            if (File.Exists(b)) throw new IOException("Раскладка с таким именем уже существует.");
            Ensure();
            File.Move(a, b);
            foreach (string suffix in new[] { ".png", ".shot.txt" })
            {
                string from = ShotFileOf(oldName, suffix);
                string to = ShotFileOf(newName, suffix);
                if (File.Exists(from) && !File.Exists(to)) File.Move(from, to);
            }
            Log.Write("icon layout renamed: " + oldName + " -> " + newName);
        }

        public static void Delete(string name)
        {
            if (ReadOnlyGuard.Blocked("icons delete")) return;
            if (DemoMode.Enabled)
            {
                DemoData.IconLayouts.RemoveAll(x => string.Equals(x, name, StringComparison.OrdinalIgnoreCase));
                DemoData.AddLog("Раскладка значков удалена (демо): " + name);
                DemoData.Notify();
                return;
            }
            string p = PathOf(name);
            if (File.Exists(p)) File.Delete(p);
            foreach (string suffix in new[] { ".png", ".shot.txt" })
            {
                string sidecar = ShotFileOf(name, suffix);
                if (File.Exists(sidecar)) File.Delete(sidecar);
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
        public int? Brightness;
        public int? Dimming;
        public string Mode = "extend";      // in-memory mode; canonical persistence in .scheme.json
        public string MirrorSource = "";    // in-memory source key
        // In-memory only; serialized .cfg fields stay unchanged. Blank PositionX/Y
        // or a summary without `@x,y` means unknown; real numeric 0,0 means known.
        public bool HasPosition = false;
        public bool HasPositionX = false;
        public bool HasPositionY = false;
    }

    // ============================ Autostart ============================
    public static partial class AutoStart
    {
        const string Key = @"Software\Microsoft\Windows\CurrentVersion\Run";
        const string Val = "MonitorPresetsApp";
        public const string TrayArg = "--tray";
        public const string ShortcutArg = "--shortcut";

        public static bool IsEnabled()
        {
            try
            {
                using (var k = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(Key, false))
                    return k != null && k.GetValue(Val) != null;
            }
            catch { return false; }
        }

        static string Command()
        {
            try
            {
                using (var k = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(Key, false))
                    return k == null ? null : k.GetValue(Val) as string;
            }
            catch (Exception ex) { Log.Write("autostart command error: " + ex.Message); return null; }
        }

        public static bool IsTrayLaunch(string[] args)
        {
            if (args == null) return false;
            for (int i = 0; i < args.Length; i++)
                if (string.Equals(args[i], TrayArg, StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }

        public static bool IsShortcutLaunch(string[] args, out string id)
        {
            id = null;
            if (args == null) return false;
            for (int i = 0; i < args.Length; i++)
            {
                if (string.Equals(args[i], ShortcutArg, StringComparison.OrdinalIgnoreCase))
                {
                    if (i + 1 < args.Length) id = args[i + 1];
                    return !string.IsNullOrEmpty(id);
                }
            }
            return false;
        }

        public static void UpgradeLegacyCommand()
        {
            try
            {
                string cmd = Command();
                if (string.IsNullOrEmpty(cmd) ||
                    cmd.IndexOf(TrayArg, StringComparison.OrdinalIgnoreCase) >= 0) return;
                string exe = System.Reflection.Assembly.GetExecutingAssembly().Location;
                string quoted = "\"" + exe + "\"";
                if (!string.Equals(cmd, exe, StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(cmd, quoted, StringComparison.OrdinalIgnoreCase)) return;
                Log.Write("autostart legacy command upgraded");
                Set(true);
            }
            catch (Exception ex) { Log.Write("autostart upgrade error: " + ex.Message); }
        }

        public static void Set(bool on)
        {
            if (DemoMode.Enabled) { Log.Write("DEMO AutoStart.Set blocked: " + on); return; }
            try
            {
                using (var k = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(Key, true)
                               ?? Microsoft.Win32.Registry.CurrentUser.CreateSubKey(Key))
                {
                    if (k == null) return;
                    if (on) k.SetValue(Val, "\"" + System.Reflection.Assembly.GetExecutingAssembly().Location + "\" " + TrayArg);
                    else k.DeleteValue(Val, false);
                }
                Log.Write("autostart = " + on);
            }
            catch (Exception ex) { Log.Write("autostart error: " + ex.Message); }
        }
    }
}
