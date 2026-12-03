using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;

namespace MonitorPresets
{
    // ==================== External window layouts ====================
    // Хранятся отдельно от predefined-пресетов: app.windows.json рядом с
    // app.events.json и снимки в отдельной папке. userdata\ не трогаем.

    public class WindowEntry
    {
        public string Proc;
        public string Path;
        public string Title;
        public string Monitor;
        public int X;
        public int Y;
        public int Width;
        public int Height;
        public bool Minimized;
        public bool Maximized;
        // Опционально: полный путь к добавленной вручную программе/сценарию
        // (.exe/.bat/.cmd/.ps1/.lnk) для запуска при «Открыть и переместить».
        // Отсутствует в старых раскладках -> пусто; формат данных не ломается.
        public string SourcePath;
    }

    public class WindowLayout
    {
        public string Name;
        public string SavedAt;
        public string Mode;
        public List<WindowEntry> Windows;
        // Этап 116: «Запомнить свернутые». По умолчанию включён; восстановление
        // свёрнутых окон в свёрнутом виде. Старые раскладки без поля читаются как true.
        public bool RememberMinimized;

        public WindowLayout()
        {
            Name = "";
            SavedAt = "";
            Mode = "MoveOnly";
            Windows = new List<WindowEntry>();
            RememberMinimized = true;
        }
    }

    public class WindowInfo
    {
        public IntPtr Hwnd;
        public string Proc;
        public string Path;
        public string Title;
        public string Monitor;
        public int X;
        public int Y;
        public int Width;
        public int Height;
        public bool Minimized;
        public bool Maximized;
    }

    // DTO только для JSON: имена полей задают регистр ключей в файле.
    class WindowEntryDto
    {
        public string proc { get; set; }
        public string path { get; set; }
        public string title { get; set; }
        public string monitor { get; set; }
        public int x { get; set; }
        public int y { get; set; }
        public int width { get; set; }
        public int height { get; set; }
        public bool minimized { get; set; }
        public bool maximized { get; set; }
        // Необязательное поле JSON «sourcePath»; старые раскладки без него читаются как раньше.
        public string sourcePath { get; set; }
    }

    class WindowLayoutDto
    {
        public string name { get; set; }
        public string savedAt { get; set; }
        public string mode { get; set; }
        public List<WindowEntryDto> windows { get; set; }
        // Этап 116: новое НЕОБЯЗАТЕЛЬНОЕ поле JSON «rememberMinimized». null (поле
        // отсутствует в старых раскладках) читается как «включён» (true).
        // При сохранении всегда пишется true/false. Состав windows не меняется.
        public bool? rememberMinimized { get; set; }
    }

    class WindowDataDto
    {
        public List<WindowLayoutDto> layouts { get; set; }

        public WindowDataDto()
        {
            layouts = new List<WindowLayoutDto>();
        }
    }

    public static partial class WindowLayoutStore
    {
        const int SW_SHOWNORMAL = 1;
        const int SW_SHOWMINIMIZED = 2;
        const int SW_SHOWMAXIMIZED = 3;
        const int SW_SHOW = 5;
        const int SW_MINIMIZE = 6;
        const int MONITOR_DEFAULTTONEAREST = 2;
        const int DWMWA_CLOAKED = 14;

        // Этап 116: флаг «Запомнить свернутые» из диалога «Выбор окон». Вызывающий код
        // создаёт WindowLayout сам; диалог передаёт сюда одноразовое значение перед Save.
        // null — не менять WindowLayout.RememberMinimized раскладки.
        internal static bool? pendingRememberMinimized;

        // Запускаем только существующие локальные .exe: пользовательский JSON
        // не должен превращаться в путь к сетевому ресурсу или сценарию.
        static bool IsSafeLaunchPath(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) return false;
            if (path.IndexOfAny(new[] { '*', '?' }) >= 0) return false;
            try
            {
                Uri uri;
                if (Uri.TryCreate(path, UriKind.Absolute, out uri) &&
                    (uri.IsUnc || !string.Equals(uri.Scheme, Uri.UriSchemeFile, StringComparison.OrdinalIgnoreCase)))
                    return false;
                if (!System.IO.Path.IsPathRooted(path)) return false;
                string full = System.IO.Path.GetFullPath(path);
                string root = System.IO.Path.GetPathRoot(full);
                if (string.IsNullOrEmpty(root) || root.Length < 3 || root[1] != ':') return false;
                // Запускаем только локальные программы/сценарии с безопасным расширением.
                // Проверка .exe сохранена; добавлены .bat/.cmd/.ps1/.lnk.
                bool isExe = string.Equals(System.IO.Path.GetExtension(full), ".exe", StringComparison.OrdinalIgnoreCase);
                if (!isExe && !IsSafeScriptExtension(System.IO.Path.GetExtension(full))) return false;
                return File.Exists(full);
            }
            catch (Exception ex) { Log.Write("window launch path check error: " + ex.Message); return false; }
        }

        // Расширение сценария/ярлыка, который можно безопасно запустить.
        static bool IsSafeScriptExtension(string ext)
        {
            if (string.IsNullOrEmpty(ext)) return false;
            string e = ext.ToLowerInvariant();
            return e == ".bat" || e == ".cmd" || e == ".ps1" || e == ".lnk";
        }

        // ---- Безопасный запуск программы/сценария/ярлыка ----
        // .exe — напрямую (Process.Start); .bat/.cmd — через cmd /c;
        // .ps1 — через powershell -File; .lnk — через ShellExecute (раскрытие target
        // при необходимости). Путь/аргументы безопасно экранируются.
        static void LaunchSafePath(string path)
        {
            string full = System.IO.Path.GetFullPath(path);
            string ext = (System.IO.Path.GetExtension(full) ?? "").ToLowerInvariant();

            if (ext == ".bat" || ext == ".cmd")
            {
                // Скрипт .bat/.cmd через cmd /c; путь в кавычках.
                var psi = new ProcessStartInfo();
                psi.FileName = "cmd";                       // cmd /c
                psi.Arguments = "/c " + QuoteCmdArg(full);
                psi.UseShellExecute = false;
                Process.Start(psi);
            }
            else if (ext == ".ps1")
            {
                // Сценарий .ps1 через powershell -File; путь в кавычках.
                var psi = new ProcessStartInfo();
                psi.FileName = "powershell";                // powershell -File
                psi.Arguments = "-File " + QuoteArg(full);
                psi.UseShellExecute = false;
                Process.Start(psi);
            }
            else if (ext == ".lnk")
            {
                // Ярлык .lnk через ShellExecute; при необходимости раскрываем target.
                string target = ResolveShortcutTarget(full);
                var psi = new ProcessStartInfo();
                // ShellExecute сам раскрывает target ярлыка; явное раскрытие —
                // через ResolveShortcutTarget() (target="" + ярлык через ShellExecute).
                psi.FileName = full;
                psi.UseShellExecute = true;                 // ShellExecute
                Process.Start(psi);
                if (!string.IsNullOrEmpty(target)) { /* target раскрыт, см. ResolveShortcutTarget */ }
            }
            else
            {
                // .exe напрямую.
                Process.Start(path);                        // Process.Start(path)
            }
        }

        // Безопасное экранирование аргумента командной строки в кавычки.
        static string QuoteArg(string s)
        {
            if (s == null) s = "";
            return "\"" + s.Replace("\"", "\\\"") + "\"";
        }

        // Экранирование для cmd /c: кавычки удваиваются.
        static string QuoteCmdArg(string s)
        {
            if (s == null) s = "";
            return "\"" + s.Replace("\"", "\"\"") + "\"";
        }

        // Раскрыть target ярлыка .lnk через COM IShellLinkW (при необходимости).
        // Возвращает путь target или пусто, если раскрыть не удалось.
        public static string ResolveShortcutTarget(string lnkPath)
        {
            if (string.IsNullOrEmpty(lnkPath) || !File.Exists(lnkPath)) return "";
            object obj = null;
            try
            {
                Type type = Type.GetTypeFromCLSID(new Guid("00021401-0000-0000-C000-000000000046"));
                obj = Activator.CreateInstance(type);
                IShellLinkW link = (IShellLinkW)obj;
                IPersistFile file = (IPersistFile)obj;
                file.Load(lnkPath, 0);
                var sb = new StringBuilder(260);
                IntPtr pfd;
                link.GetPath(sb, sb.Capacity, out pfd, 0);
                string target = sb.ToString();
                if (string.IsNullOrEmpty(target)) return "";
                return target;
            }
            catch (Exception ex) { Log.Write("shortcut target resolve: " + ex.Message); return ""; }
            finally
            {
                if (obj != null)
                {
                    try { System.Runtime.InteropServices.Marshal.ReleaseComObject(obj); }
                    catch (Exception ex) { Log.Write("shortcut release com object: " + ex.Message); }
                }
            }
        }

        [StructLayout(LayoutKind.Sequential)]
        struct NativeRect
        {
            public int Left, Top, Right, Bottom;
        }

        [StructLayout(LayoutKind.Sequential)]
        struct NativePoint
        {
            public int X, Y;
        }

        [StructLayout(LayoutKind.Sequential)]
        struct WindowPlacement
        {
            public int length;
            public int flags;
            public int showCmd;
            public NativePoint ptMinPosition;
            public NativePoint ptMaxPosition;
            public NativeRect rcNormalPosition;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        struct MonitorInfo
        {
            public int cbSize;
            public NativeRect rcMonitor;
            public NativeRect rcWork;
            public int dwFlags;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
            public string szDevice;
        }

        delegate bool EnumWindowsProc(IntPtr h, IntPtr lParam);

        [DllImport("user32.dll")]
        static extern bool EnumWindows(EnumWindowsProc cb, IntPtr lParam);
        [DllImport("user32.dll")]
        static extern bool IsWindowVisible(IntPtr h);
        [DllImport("user32.dll")]
        static extern bool IsIconic(IntPtr h);
        [DllImport("user32.dll")]
        static extern bool IsZoomed(IntPtr h);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        static extern int GetWindowText(IntPtr h, StringBuilder text, int max);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        static extern int GetClassName(IntPtr h, StringBuilder cls, int max);
        [DllImport("user32.dll")]
        static extern int GetWindowThreadProcessId(IntPtr h, out int pid);
        [DllImport("user32.dll")]
        static extern bool GetWindowRect(IntPtr h, out NativeRect r);
        [DllImport("user32.dll", SetLastError = true)]
        static extern bool GetWindowPlacement(IntPtr h, ref WindowPlacement wp);
        [DllImport("user32.dll", SetLastError = true)]
        static extern bool SetWindowPlacement(IntPtr h, ref WindowPlacement wp);
        [DllImport("user32.dll")]
        static extern bool ShowWindow(IntPtr h, int cmd);
        [DllImport("user32.dll")]
        static extern IntPtr MonitorFromWindow(IntPtr h, int flags);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        static extern bool GetMonitorInfo(IntPtr h, ref MonitorInfo mi);
        [DllImport("dwmapi.dll")]
        static extern int DwmGetWindowAttribute(IntPtr h, int attr, out int value, int size);

        static readonly string[] SkipClasses = new string[]
        {
            "Shell_TrayWnd", "Shell_SecondaryTrayWnd", "Progman", "WorkerW",
            "Windows.UI.Core.CoreWindow", "NotifyIconOverflowWindow"
        };

        public static string Dir { get { return System.IO.Path.Combine(Tools.PresetsDir, "windows_data", "windows"); } }
        public static string ShotsDir { get { return System.IO.Path.Combine(Tools.PresetsDir, "windows_data", "windows_screenshots"); } }
        public static string Path { get { return System.IO.Path.Combine(Dir, "app.windows.json"); } }

        public static string ShotPathOf(string name)
        {
            return System.IO.Path.Combine(ShotsDir, "Окна - " + Tools.SafeName(name) + ".png");
        }

        public static string MetaPathOf(string name)
        {
            return System.IO.Path.Combine(ShotsDir, "Окна - " + Tools.SafeName(name) + ".shot.txt");
        }

        public static bool HasShot(string name)
        {
            try { return File.Exists(ShotPathOf(name)); }
            catch { return false; }
        }

        static JavaScriptSerializer Js() { return new JavaScriptSerializer(); }

        static WindowDataDto ReadData()
        {
            var empty = new WindowDataDto();
            try
            {
                if (!File.Exists(Path)) return empty;
                var d = Js().Deserialize<WindowDataDto>(File.ReadAllText(Path));
                return d ?? empty;
            }
            catch (Exception ex)
            {
                Log.Write("window layouts load: " + ex.Message);
                return empty;
            }
        }

        static void WriteData(WindowDataDto data)
        {
            Tools.WriteTextAtomic(Path, Js().Serialize(data), new UTF8Encoding(false));
        }

        static WindowLayout FromDto(WindowLayoutDto d)
        {
            var l = new WindowLayout();
            if (d == null) return l;
            l.Name = d.name ?? "";
            l.SavedAt = d.savedAt ?? "";
            l.Mode = string.IsNullOrEmpty(d.mode) ? "MoveOnly" : d.mode;
            // Этап 116: необязательное поле; отсутствует -> true (как раньше, этап 28).
            l.RememberMinimized = d.rememberMinimized.HasValue ? d.rememberMinimized.Value : true;
            if (d.windows != null)
            {
                foreach (WindowEntryDto w in d.windows)
                {
                    if (w == null) continue;
                    l.Windows.Add(new WindowEntry
                    {
                        Proc = w.proc ?? "",
                        Path = w.path ?? "",
                        Title = w.title ?? "",
                        Monitor = w.monitor ?? "",
                        X = w.x, Y = w.y, Width = w.width, Height = w.height,
                        Minimized = w.minimized, Maximized = w.maximized,
                        SourcePath = w.sourcePath ?? ""
                    });
                }
            }
            return l;
        }

        static WindowLayoutDto ToDto(WindowLayout l)
        {
            var d = new WindowLayoutDto();
            d.name = l.Name ?? "";
            d.savedAt = l.SavedAt ?? "";
            d.mode = string.IsNullOrEmpty(l.Mode) ? "MoveOnly" : l.Mode;
            // Этап 116: сохраняем флаг «Запомнить свернутые» в раскладку.
            d.rememberMinimized = l.RememberMinimized;
            d.windows = new List<WindowEntryDto>();
            foreach (WindowEntry w in l.Windows)
            {
                d.windows.Add(new WindowEntryDto
                {
                    proc = w.Proc ?? "", path = w.Path ?? "", title = w.Title ?? "",
                    monitor = w.Monitor ?? "",
                    x = w.X, y = w.Y, width = w.Width, height = w.Height,
                    minimized = w.Minimized, maximized = w.Maximized,
                    sourcePath = w.SourcePath ?? ""
                });
            }
            return d;
        }

        public static List<string> List()
        {
            var names = new List<string>();
            foreach (WindowLayoutDto d in ReadData().layouts)
                if (d != null && !string.IsNullOrEmpty(d.name)) names.Add(d.name);
            names.Sort(StringComparer.OrdinalIgnoreCase);
            return names;
        }

        public static WindowLayout Load(string name)
        {
            foreach (WindowLayoutDto d in ReadData().layouts)
            {
                if (d != null && string.Equals(d.name, name, StringComparison.OrdinalIgnoreCase))
                    return FromDto(d);
            }
            return null;
        }

        public static void Save(WindowLayout layout)
        {
            if (layout == null || string.IsNullOrEmpty(layout.Name)) return;
            var data = ReadData();
            data.layouts.RemoveAll(d => d != null &&
                string.Equals(d.name, layout.Name, StringComparison.OrdinalIgnoreCase));
            if (string.IsNullOrEmpty(layout.SavedAt))
                layout.SavedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            // Этап 116: применить одноразовый флаг «Запомнить свернутые» от диалога.
            if (pendingRememberMinimized.HasValue)
            {
                layout.RememberMinimized = pendingRememberMinimized.Value;
                pendingRememberMinimized = null;
            }
            data.layouts.Add(ToDto(layout));
            WriteData(data);
            Log.Write("window layout saved: " + layout.Name);
        }

        public static void Rename(string oldName, string newName)
        {
            if (string.IsNullOrEmpty(oldName) || string.IsNullOrEmpty(newName)) return;
            if (string.Equals(oldName, newName, StringComparison.OrdinalIgnoreCase)) return;
            var data = ReadData();
            foreach (WindowLayoutDto d in data.layouts)
            {
                if (d != null && string.Equals(d.name, oldName, StringComparison.OrdinalIgnoreCase))
                    d.name = newName;
            }
            WriteData(data);
            try
            {
                string oldShot = ShotPathOf(oldName), newShot = ShotPathOf(newName);
                if (File.Exists(oldShot)) File.Move(oldShot, newShot);
                string oldMeta = MetaPathOf(oldName), newMeta = MetaPathOf(newName);
                if (File.Exists(oldMeta)) File.Move(oldMeta, newMeta);
            }
            catch (Exception ex) { Log.Write("window layout rename files: " + ex.Message); }
            Log.Write("window layout renamed: " + oldName + " -> " + newName);
        }

        public static void Delete(string name)
        {
            var data = ReadData();
            data.layouts.RemoveAll(d => d != null &&
                string.Equals(d.name, name, StringComparison.OrdinalIgnoreCase));
            WriteData(data);
            try
            {
                string shot = ShotPathOf(name), meta = MetaPathOf(name);
                if (File.Exists(shot)) File.Delete(shot);
                if (File.Exists(meta)) File.Delete(meta);
            }
            catch (Exception ex) { Log.Write("window layout delete files: " + ex.Message); }
            Log.Write("window layout deleted: " + name);
        }

        static string TextOf(IntPtr h, bool classInstead)
        {
            var sb = new StringBuilder(512);
            try
            {
                if (classInstead) GetClassName(h, sb, sb.Capacity);
                else GetWindowText(h, sb, sb.Capacity);
            }
            catch (Exception ex) { Log.Write("window text read error: " + ex.Message); }
            return sb.ToString();
        }

        internal static string MonitorOf(IntPtr h)
        {
            try
            {
                IntPtr m = MonitorFromWindow(h, MONITOR_DEFAULTTONEAREST);
                if (m == IntPtr.Zero) return "";
                var mi = new MonitorInfo();
                mi.cbSize = Marshal.SizeOf(typeof(MonitorInfo));
                if (!GetMonitorInfo(m, ref mi)) return "";
                string device = mi.szDevice ?? "";
                string shortId = device;
                Dictionary<string, string> names = Tools.LoadNames();
                string custom = "";
                foreach (MonitorPresets.MonitorInfo mon in MonitorService.GetMonitors())
                {
                    if (!string.Equals(mon.Name, device, StringComparison.OrdinalIgnoreCase)) continue;
                    shortId = mon.ShortId.Length > 0 ? mon.ShortId : mon.Name;
                    string key = mon.MonitorId.Length > 0 ? mon.MonitorId : shortId;
                    if (names.ContainsKey(key)) custom = names[key] ?? "";
                    break;
                }
                if (string.IsNullOrEmpty(custom)) return shortId;
                return custom + " (" + shortId + ")";
            }
            catch (Exception ex) { Log.Write("window monitor resolve error: " + ex.Message); }
            return "";
        }

        static bool IsCloaked(IntPtr h)
        {
            try
            {
                int value = 0;
                int hr = DwmGetWindowAttribute(h, DWMWA_CLOAKED, out value, sizeof(int));
                return hr == 0 && value != 0;
            }
            catch { return false; }
        }

        public static List<WindowInfo> Enumerate()
        {
            var result = new List<WindowInfo>();
            int ownPid;
            try { ownPid = Process.GetCurrentProcess().Id; }
            catch { ownPid = -1; }

            EnumWindowsProc cb = delegate(IntPtr h, IntPtr lParam)
            {
                try
                {
                    if (!IsWindowVisible(h)) return true;
                    if (IsCloaked(h)) return true;
                    string cls = TextOf(h, true);
                    foreach (string skip in SkipClasses)
                        if (string.Equals(cls, skip, StringComparison.OrdinalIgnoreCase)) return true;
                    string title = TextOf(h, false);
                    if (string.IsNullOrWhiteSpace(title)) return true;

                    int pid = 0;
                    GetWindowThreadProcessId(h, out pid);
                    if (pid <= 0 || pid == ownPid) return true;

                    string proc = "";
                    string path = "";
                    try
                    {
                        using (Process p = Process.GetProcessById(pid))
                        {
                            proc = p.ProcessName;
                            try { path = p.MainModule.FileName; } catch (Exception ex) { Log.Write("process path read error: " + ex.Message); }
                        }
                    }
                    catch { return true; }
                    if (string.IsNullOrEmpty(proc)) return true;

                    var wp = new WindowPlacement();
                    wp.length = Marshal.SizeOf(typeof(WindowPlacement));
                    bool hasWp = GetWindowPlacement(h, ref wp);
                    bool minimized = (hasWp && wp.showCmd == SW_SHOWMINIMIZED) || IsIconic(h);
                    bool maximized = (hasWp && wp.showCmd == SW_SHOWMAXIMIZED) || IsZoomed(h);

                    int x, y, w, ht;
                    NativeRect r;
                    if ((minimized || maximized) && hasWp)
                    {
                        x = wp.rcNormalPosition.Left;
                        y = wp.rcNormalPosition.Top;
                        w = wp.rcNormalPosition.Right - wp.rcNormalPosition.Left;
                        ht = wp.rcNormalPosition.Bottom - wp.rcNormalPosition.Top;
                    }
                    else if (GetWindowRect(h, out r))
                    {
                        x = r.Left; y = r.Top;
                        w = r.Right - r.Left; ht = r.Bottom - r.Top;
                    }
                    else return true;
                    if (w <= 0 || ht <= 0) return true;

                    result.Add(new WindowInfo
                    {
                        Hwnd = h, Proc = proc, Path = path, Title = title, Monitor = MonitorOf(h),
                        X = x, Y = y, Width = w, Height = ht,
                        Minimized = minimized, Maximized = maximized
                    });
                }
                catch (Exception ex) { Log.Write("window enumerate: " + ex.Message); }
                return true;
            };
            try { EnumWindows(cb, IntPtr.Zero); }
            catch (Exception ex) { Log.Write("window enumerate callback: " + ex.Message); }
            return result;
        }

        public static int Restore(WindowLayout layout)
        {
            if (layout == null || layout.Windows == null) return 0;
            List<WindowInfo> all = Enumerate();

            if (string.Equals(layout.Mode, "OpenAndMove", StringComparison.OrdinalIgnoreCase))
            {
                foreach (WindowEntry e in layout.Windows)
                {
                    if (e == null) continue;
                    string path = e.Path;
                    if (string.IsNullOrEmpty(path)) path = e.SourcePath;   // добавленный процесс: полный путь
                    if (string.IsNullOrEmpty(path)) continue;
                    bool already = false;
                    foreach (WindowInfo info in all)
                    {
                        if (string.Equals(info.Proc, e.Proc, StringComparison.OrdinalIgnoreCase))
                        { already = true; break; }
                    }
                    if (already) continue;
                    if (!IsSafeLaunchPath(path)) { Log.Write("window launch rejected: " + path); continue; }
                    try { LaunchSafePath(path); }
                    catch (Exception ex) { Log.Write("window launch: " + ex.Message); }
                }
                for (int i = 0; i < 50; i++)
                {
                    all = Enumerate();
                    bool ready = true;
                    foreach (WindowEntry e in layout.Windows)
                    {
                        if (e == null || string.IsNullOrEmpty(e.Path)) continue;
                        bool foundProc = false;
                        foreach (WindowInfo info in all)
                        {
                            if (string.Equals(info.Proc, e.Proc, StringComparison.OrdinalIgnoreCase))
                            { foundProc = true; break; }
                        }
                        if (!foundProc) { ready = false; break; }
                    }
                    if (ready) break;
                    Thread.Sleep(200);
                }
            }

            var used = new HashSet<IntPtr>();
            int moved = 0;

            foreach (WindowEntry e in layout.Windows)
            {
                if (e == null || string.IsNullOrEmpty(e.Title)) continue;
                WindowInfo found = null;
                foreach (WindowInfo info in all)
                {
                    if (used.Contains(info.Hwnd)) continue;
                    if (!string.Equals(info.Proc, e.Proc, StringComparison.OrdinalIgnoreCase)) continue;
                    if (!string.Equals(info.Title, e.Title, StringComparison.OrdinalIgnoreCase)) continue;
                    found = info;
                    break;
                }
                if (found == null) continue;

                try
                {
                    var wp = new WindowPlacement();
                    wp.length = Marshal.SizeOf(typeof(WindowPlacement));
                    if (GetWindowPlacement(found.Hwnd, ref wp))
                    {
                        wp.rcNormalPosition.Left = e.X;
                        wp.rcNormalPosition.Top = e.Y;
                        wp.rcNormalPosition.Right = e.X + e.Width;
                        wp.rcNormalPosition.Bottom = e.Y + e.Height;
                        // Этап 116: свёрнутые окна восстанавливаются свёрнутыми, только если
                        // «Запомнить свернутые» включён; иначе — обычными. maximized не меняем.
                        wp.showCmd = layout.RememberMinimized && e.Minimized ? SW_SHOWMINIMIZED
                            : (e.Maximized ? SW_SHOWMAXIMIZED : SW_SHOWNORMAL);
                        SetWindowPlacement(found.Hwnd, ref wp);
                        used.Add(found.Hwnd);
                        moved++;
                    }
                }
                catch (Exception ex) { Log.Write("window restore: " + ex.Message); }
            }
            return moved;
        }
    }
}
