using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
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
        // Опционально: полный путь к добавленному вручную локальному файлу
        // (.exe/.bat/.cmd/.ps1/.lnk) для запуска при «Открыть и переместить».
        // Отсутствует в старых раскладках -> пусто; формат данных не ломается.
        public string SourcePath;
        // Этап 127: номер виртуального рабочего стола (1..N) или 0 = «Не менять».
        // Старые раскладки без поля читаются как 0; формат данных не ломается.
        public int Desktop;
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
        // Класс окна (для отсева splash); не влияет на формат JSON-раскладок.
        public string Class;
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
        // Этап 127: необязательное поле «desktop» (0 или отсутствует = «Не менять»).
        public int desktop { get; set; }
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

        // Этап 123: ожидание полного открытия окна перед переносом.
        const int ReadyTimeoutMs = 15000;
        const int ReadyPollMs = 200;
        const int ReadyStablePolls = 3;
        // Этап 123: повтор SetWindowPlacement для приложений с долгим стартом.
        const int SetPlacementRetries = 3;
        const int SetPlacementRetryMs = 150;
        // Окно с назначенным столом может появиться позже остальных (дочерний процесс запускателя).
        const int DesktopCatchupMs = 12000;
        const int DWMWA_CLOAKED = 14;

        // Этап 116: флаг «Запомнить свернутые» из диалога «Выбор окон». Вызывающий код
        // создаёт WindowLayout сам; диалог передаёт сюда одноразовое значение перед Save.
        // null — не менять WindowLayout.RememberMinimized раскладки.
        internal static bool? pendingRememberMinimized;

        // Запускаем только существующие локальные программы/сценарии с безопасным расширением:
        // пользовательский JSON не должен превращаться в путь к сетевому ресурсу или произвольному скрипту.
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

        // Этап 123: исполняемые/скриптовые типы запускаем ТОЛЬКО из безопасного списка.
        static bool IsSafeLaunchableExtension(string ext)
        {
            if (string.IsNullOrEmpty(ext)) return false;
            string e = ext.ToLowerInvariant();
            if (e == ".exe") return true;
            return IsSafeScriptExtension(e);
        }

        // Этап 123: открытие ЛЮБОГО файла-данные в ассоциированном приложении
        // (как ярлыки/ShellExecute). Не исполнять произвольные скрипты.
        static bool IsSafeOpenPath(string path)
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
                if (!File.Exists(full)) return false;                 // файл, не каталог
                string ext = (System.IO.Path.GetExtension(full) ?? "").ToLowerInvariant();
                if (IsSafeLaunchableExtension(ext)) return false;     // это исполняемое -> LaunchSafePath
                if (IsDangerousOpenExtension(ext)) return false;      // опасные скрипты/исполняемые
                return true;                                          // any file data
            }
            catch (Exception ex) { Log.Write("window open path check error: " + ex.Message); return false; }
        }

        // Опасные расширения, которые нельзя открывать как данные через ShellExecute.
        static bool IsDangerousOpenExtension(string ext)
        {
            if (string.IsNullOrEmpty(ext)) return false;
            string e = ext.ToLowerInvariant();
            string[] dangerous = new string[]
            {
                ".exe", ".bat", ".cmd", ".ps1", ".lnk",
                ".vbs", ".vbe", ".js", ".jse", ".wsf", ".wsh",
                ".msi", ".msp", ".com", ".pif", ".scr", ".cpl", ".msc",
                ".reg", ".dll", ".hta", ".url", ".appref-ms", ".application",
                ".appx", ".msix", ".jar", ".py", ".pyw", ".pyc", ".pyo", ".psm1", ".psd1", ".ps1xml",
                ".sct", ".wsc", ".wsh", ".cpl", ".inf", ".ins", ".isp"
            };
            for (int i = 0; i < dangerous.Length; i++)
                if (e == dangerous[i]) return true;
            return false;
        }

        // Не дать локальному .lnk вести на опасный скрипт/исполняемый target.
        // Пустой target не блокирует сам .lnk; безопасные data/.exe/.bat/.cmd/.ps1/.lnk разрешены.
        static bool IsSafeShortcutTargetPath(string target)
        {
            if (string.IsNullOrWhiteSpace(target)) return true; // пустой target не блокирует сам .lnk
            if (target.IndexOfAny(new[] { '*', '?' }) >= 0) return false;
            try
            {
                Uri uri;
                if (Uri.TryCreate(target, UriKind.Absolute, out uri) &&
                    (uri.IsUnc || !string.Equals(uri.Scheme, Uri.UriSchemeFile, StringComparison.OrdinalIgnoreCase)))
                    return false;
                if (!System.IO.Path.IsPathRooted(target)) return false;
                string full = System.IO.Path.GetFullPath(target);
                string root = System.IO.Path.GetPathRoot(full);
                if (string.IsNullOrEmpty(root) || root.Length < 3 || root[1] != ':') return false;
                string ext = (System.IO.Path.GetExtension(full) ?? "").ToLowerInvariant();
                if (IsSafeLaunchableExtension(ext)) return true;
                if (IsDangerousOpenExtension(ext)) return false;
                return true;                                      // data target
            }
            catch { return false; }
        }

        // Открыть файл-данные в приложении по умолчанию (как ярлык/ShellExecute).
        static void OpenFilePath(string path)
        {
            string full = System.IO.Path.GetFullPath(path);
            var psi = new ProcessStartInfo();
            psi.FileName = full;
            psi.UseShellExecute = true;          // ShellExecute: открыть, не исполнять скрипт
            psi.Verb = "open";
            Process.Start(psi);                  // Process.Start(psi)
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
                // Этап 123: рабочая папка = папка скрипта, чтобы он находил свои файлы.
                var psi = new ProcessStartInfo();
                psi.FileName = "cmd.exe";                   // cmd.exe /c
                psi.Arguments = "/c " + QuoteCmdArg(full);
                psi.UseShellExecute = false;                // UseShellExecute = false
                string wd = System.IO.Path.GetDirectoryName(full);
                if (!string.IsNullOrEmpty(wd)) psi.WorkingDirectory = wd;   // WorkingDirectory
                Process.Start(psi);
            }
            else if (ext == ".ps1")
            {
                // Сценарий .ps1 через powershell -File; путь в кавычках.
                var psi = new ProcessStartInfo();
                psi.FileName = "powershell";                // powershell -File
                psi.Arguments = "-File " + QuoteArg(full);
                psi.UseShellExecute = false;
                string wd = System.IO.Path.GetDirectoryName(full);
                if (!string.IsNullOrEmpty(wd)) psi.WorkingDirectory = wd;   // WorkingDirectory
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
                if (!string.IsNullOrEmpty(target))
                {
                    if (!IsSafeShortcutTargetPath(target))
                    {
                        Log.Write("window launch rejected: unsafe shortcut target: " + target);
                        return;
                    }
                    string wd = System.IO.Path.GetDirectoryName(target);
                    if (!string.IsNullOrEmpty(wd)) psi.WorkingDirectory = wd;   // WorkingDirectory
                }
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
                // WIN32_FIND_DATA не нужен; передаём NULL, а не IntPtr-sized buffer:
                // native ShellLink иначе записывает WIN32_FIND_DATA в слишком маленький участок.
                link.GetPath(sb, sb.Capacity, IntPtr.Zero, 0);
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
            if (DemoMode.Enabled) return false;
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
                        SourcePath = w.sourcePath ?? "",
                        Desktop = w.desktop < 0 ? 0 : w.desktop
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
                    sourcePath = w.SourcePath ?? "",
                    desktop = w.Desktop
                });
            }
            return d;
        }

        public static List<string> List()
        {
            if (DemoMode.Enabled)
            {
                var demo = new List<string>();
                foreach (WindowLayout l in DemoData.WindowLayouts)
                    if (l != null && !string.IsNullOrEmpty(l.Name)) demo.Add(l.Name);
                demo.Sort(StringComparer.OrdinalIgnoreCase);
                return demo;
            }
            var names = new List<string>();
            foreach (WindowLayoutDto d in ReadData().layouts)
                if (d != null && !string.IsNullOrEmpty(d.name)) names.Add(d.name);
            names.Sort(StringComparer.OrdinalIgnoreCase);
            return names;
        }

        public static WindowLayout Load(string name)
        {
            if (DemoMode.Enabled)
            {
                foreach (WindowLayout l in DemoData.WindowLayouts)
                    if (l != null && string.Equals(l.Name, name, StringComparison.OrdinalIgnoreCase)) return l;
                return null;
            }
            foreach (WindowLayoutDto d in ReadData().layouts)
            {
                if (d != null && string.Equals(d.name, name, StringComparison.OrdinalIgnoreCase))
                    return FromDto(d);
            }
            return null;
        }

        public static void Save(WindowLayout layout)
        {
            if (ReadOnlyGuard.Blocked("windows save")) return;
            if (DemoMode.Enabled)
            {
                if (layout != null && !string.IsNullOrEmpty(layout.Name))
                {
                    int idx = DemoData.WindowLayouts.FindIndex(x => x != null && string.Equals(x.Name, layout.Name, StringComparison.OrdinalIgnoreCase));
                    if (idx >= 0) DemoData.WindowLayouts[idx] = layout;
                    else DemoData.WindowLayouts.Add(layout);
                    DemoData.AddLog("Раскладка окон сохранена (демо): " + layout.Name);
                    DemoData.Notify();
                }
                return;
            }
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

        // Фиксация текущих открытых окон в новую или существующую раскладку (этап 130).
        public static WindowLayout CaptureCurrent(string name)
        {
            var l = new WindowLayout
            {
                Name = name ?? "",
                Mode = "MoveOnly",
                RememberMinimized = true,
                SavedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                Windows = new List<WindowEntry>()
            };
            if (DemoMode.Enabled)
            {
                if (!string.IsNullOrEmpty(l.Name))
                {
                    l.Windows.Add(new WindowEntry { Proc = "Code", Title = "Visual Studio Code", Monitor = "FullHD", X = 40, Y = 40, Width = 1200, Height = 800 });
                    int idx = DemoData.WindowLayouts.FindIndex(x => x != null && string.Equals(x.Name, l.Name, StringComparison.OrdinalIgnoreCase));
                    if (idx >= 0) DemoData.WindowLayouts[idx] = l;
                    else DemoData.WindowLayouts.Add(l);
                    DemoData.AddLog("Раскладка окон сохранена (демо): " + l.Name);
                    DemoData.Notify();
                }
                return l;
            }
            foreach (WindowInfo info in Enumerate(true, true))
            {
                l.Windows.Add(new WindowEntry
                {
                    Proc = info.Proc, Path = info.Path, Title = info.Title, Monitor = info.Monitor,
                    X = info.X, Y = info.Y, Width = info.Width, Height = info.Height,
                    Minimized = info.Minimized, Maximized = info.Maximized, Desktop = 0
                });
            }
            Save(l);
            return l;
        }

        // Этап 5: снимок текущих окон в памяти без записи в библиотеку.
        public static WindowLayout CaptureSnapshot()
        {
            var l = new WindowLayout
            {
                Name = "",
                Mode = "MoveOnly",
                RememberMinimized = true,
                SavedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                Windows = new List<WindowEntry>()
            };
            if (DemoMode.Enabled) return l;
            foreach (WindowInfo info in Enumerate(true, true))
            {
                l.Windows.Add(new WindowEntry
                {
                    Proc = info.Proc, Path = info.Path, Title = info.Title, Monitor = info.Monitor,
                    X = info.X, Y = info.Y, Width = info.Width, Height = info.Height,
                    Minimized = info.Minimized, Maximized = info.Maximized, Desktop = 0
                });
            }
            return l;
        }

        public static void Rename(string oldName, string newName)
        {
            if (ReadOnlyGuard.Blocked("windows rename")) return;
            if (DemoMode.Enabled)
            {
                foreach (WindowLayout l in DemoData.WindowLayouts)
                    if (l != null && string.Equals(l.Name, oldName, StringComparison.OrdinalIgnoreCase)) { l.Name = newName; break; }
                DemoData.AddLog("Раскладка окон переименована (демо): " + oldName + " -> " + newName);
                DemoData.Notify();
                return;
            }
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
            if (ReadOnlyGuard.Blocked("windows delete")) return;
            if (DemoMode.Enabled)
            {
                DemoData.WindowLayouts.RemoveAll(x => x != null && string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase));
                DemoData.AddLog("Раскладка окон удалена (демо): " + name);
                DemoData.Notify();
                return;
            }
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
            return Enumerate(true, true);
        }

        public static List<WindowInfo> Enumerate(bool includePaths, bool includeMonitor)
        {
            return Enumerate(includePaths, includeMonitor, false);
        }

        public static List<WindowInfo> Enumerate(bool includePaths, bool includeMonitor, bool includeCloaked)
        {
            return EnumerateCore(includePaths, includeMonitor, includeCloaked, false);
        }

        // Для «Выбор окон» и снимка: добавляем только реальные окна с других
        // виртуальных столов, не показывая скрытые служебные окна приложений.
        public static List<WindowInfo> EnumerateForPicker(bool includePaths, bool includeMonitor)
        {
            return EnumerateCore(includePaths, includeMonitor, false, true);
        }

        static List<WindowInfo> EnumerateCore(bool includePaths, bool includeMonitor, bool includeCloaked, bool includeOtherDesktops)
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
                    bool onOtherDesktop = includeOtherDesktops && VirtualDesktopService.IsOnAnotherVirtualDesktop(h);
                    if (!onOtherDesktop && !includeCloaked && IsCloaked(h)) return true;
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
                            if (includePaths)
                            {
                                try { path = p.MainModule.FileName; }
                                catch (Exception ex) { Log.Write("process path read error: " + ex.Message); }
                            }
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

                    string monitor = "";
                    if (includeMonitor) monitor = MonitorOf(h);
                    result.Add(new WindowInfo
                    {
                        Hwnd = h, Proc = proc, Path = path, Title = title, Monitor = monitor,
                        X = x, Y = y, Width = w, Height = ht,
                        Minimized = minimized, Maximized = maximized, Class = cls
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
            bool changed;
            return Restore(layout, out changed);
        }

        public static int Restore(WindowLayout layout, out bool changed)
        {
            changed = false;
            if (DemoMode.Enabled)
            {
                Log.Write("DEMO WindowLayoutStore.Restore blocked: " + (layout == null ? "(null)" : layout.Name));
                return 0;
            }
            if (layout == null || layout.Windows == null) return 0;
            bool openAndMove = string.Equals(layout.Mode, "OpenAndMove", StringComparison.OrdinalIgnoreCase);
            List<WindowInfo> all = Enumerate(false, false, true);

            if (openAndMove)
            {
                foreach (WindowEntry e in layout.Windows)
                {
                    if (e == null) continue;
                    string path = e.Path;
                    if (string.IsNullOrEmpty(path)) path = e.SourcePath;   // добавленный процесс/файл: полный путь
                    if (string.IsNullOrEmpty(path)) continue;
                    // Не пропускать запуск по одному Proc (этап 123, .bat -> cmd/...):
                    // считать уже открытым только реально найденное целевое окно.
                    bool already = FindMatchingWindow(all, e, null) != null;
                    if (already) continue;
                    string ext = (System.IO.Path.GetExtension(path) ?? "").ToLowerInvariant();
                    if (IsSafeLaunchableExtension(ext))
                    {
                        if (!IsSafeLaunchPath(path)) { Log.Write("window launch rejected: " + path); continue; }
                        try { LaunchSafePath(path); changed = true; Log.Write("window launch: " + path); }
                        catch (Exception ex) { Log.Write("window launch: " + ex.Message); }
                    }
                    else
                    {
                        // Этап 123: любой файл-данные открываем в ассоциированном приложении
                        // (как ярлык/ShellExecute), не исполняем произвольные скрипты.
                        if (!IsSafeOpenPath(path)) { Log.Write("window launch rejected: " + path); continue; }
                        try { OpenFilePath(path); changed = true; Log.Write("window launch: " + path); }
                        catch (Exception ex) { Log.Write("window launch: " + ex.Message); }
                    }
                }
            }

            var used = new HashSet<IntPtr>();
            var pendingDesktop = new List<WindowEntry>();
            int moved = 0;
            int waited = 0;

            foreach (WindowEntry e in layout.Windows)
            {
                if (e == null || string.IsNullOrEmpty(e.Title)) continue;
                WindowInfo found;
                if (openAndMove && IsMoveableWindowEntry(e))
                {
                    // Каждое окно ждём отдельно в пределах общего бюджета ReadyTimeoutMs:
                    // одно неоткрывшееся окно не блокирует перенос остальных.
                    found = WaitForReadyWindow(e, used, Math.Max(0, ReadyTimeoutMs - waited), ref waited);
                }
                else
                {
                    if (openAndMove) all = Enumerate(false, false, true);
                    found = FindMatchingWindow(all, e, used);
                }
                if (found == null)
                {
                    if (e.Desktop > 0 && IsMoveableWindowEntry(e))
                    {
                        Log.Write("virtual desktop target not found: number=" + e.Desktop +
                            " proc=" + (e.Proc ?? "") + " title=" + (e.Title ?? ""));
                        pendingDesktop.Add(e);
                    }
                    continue;
                }
                PlaceAndMoveDesktop(found, e, layout, used, ref moved, ref changed);
            }

            // Повторный проход для окон с назначенным виртуальным столом: они часто
            // появляются с задержкой (например, winws2 от TgWsProxy_windows.exe),
            // когда общий бюджет готовности уже потрачен на другие окна раскладки.
            if (pendingDesktop.Count > 0)
            {
                int waitedCatchup = 0;
                foreach (WindowEntry e in pendingDesktop)
                {
                    int budget = Math.Max(0, DesktopCatchupMs - waitedCatchup);
                    WindowInfo found = WaitForReadyWindow(e, used, budget, ref waitedCatchup);
                    if (found != null) PlaceAndMoveDesktop(found, e, layout, used, ref moved, ref changed);
                    if (waitedCatchup >= DesktopCatchupMs) break;
                }
            }
            return moved;
        }

        // Перенос на назначенный виртуальный стол выполняется даже если первая
        // установка позиции не удалась; после переноса позиция применяется повторно.
        // Этап 73: окно уже стоит ровно там и в том состоянии, как в раскладке.
        static bool IsWindowAlreadyPlaced(WindowInfo found, WindowEntry e, WindowLayout layout)
        {
            if (found == null || e == null) return false;
            if (e.Desktop > 0) return false;
            if (found.X != e.X || found.Y != e.Y || found.Width != e.Width || found.Height != e.Height) return false;
            bool wantMin = layout.RememberMinimized && e.Minimized;
            bool wantMax = !wantMin && e.Maximized;
            if (found.Minimized != wantMin) return false;
            if (found.Maximized != wantMax) return false;
            return true;
        }

        // Этап 73: вся раскладка уже совпадает с текущим состоянием (без запуска/перемещения).
        public static bool IsAlreadyApplied(WindowLayout layout)
        {
            if (DemoMode.Enabled || layout == null || layout.Windows == null) return false;
            if (string.Equals(layout.Mode, "OpenAndMove", StringComparison.OrdinalIgnoreCase)) return false;
            List<WindowInfo> all = Enumerate(false, false, true);
            var used = new HashSet<IntPtr>();
            int matched = 0;
            foreach (WindowEntry e in layout.Windows)
            {
                if (e == null || string.IsNullOrEmpty(e.Title)) continue;
                WindowInfo found = FindMatchingWindow(all, e, used);
                if (found == null) return false;
                used.Add(found.Hwnd);
                if (!IsWindowAlreadyPlaced(found, e, layout)) return false;
                matched++;
            }
            return matched > 0;
        }

        static void PlaceAndMoveDesktop(WindowInfo found, WindowEntry e, WindowLayout layout, HashSet<IntPtr> used, ref int moved, ref bool changed)
        {
            if (found == null || e == null) return;
            try
            {
                if (IsWindowAlreadyPlaced(found, e, layout))
                {
                    used.Add(found.Hwnd);
                    Log.Write("window already placed, skipped: " + (e.Title ?? ""));
                    return;
                }
                bool placed = ApplyPlacement(found.Hwnd, e, layout);
                if (placed)
                {
                    used.Add(found.Hwnd);
                    moved++;
                    changed = true;
                }
                // Этап 127: перенос на выбранный виртуальный рабочий стол.
                // Недоступный стол не срывает применение раскладки.
                if (e.Desktop > 0)
                {
                    if (!VirtualDesktopService.MoveToDesktop(found.Hwnd, e.Desktop))
                        Log.Write("virtual desktop move skipped: number=" + e.Desktop +
                            " hwnd=" + found.Hwnd + " proc=" + (found.Proc ?? "") +
                            " title=" + (found.Title ?? ""));
                    else
                    {
                        changed = true;
                        Log.Write("virtual desktop moved: number=" + e.Desktop +
                            " hwnd=" + found.Hwnd + " proc=" + (found.Proc ?? "") +
                            " title=" + (found.Title ?? ""));
                        if (placed) ApplyPlacement(found.Hwnd, e, layout);
                    }
                }
            }
            catch (Exception ex) { Log.Write("window restore: " + ex.Message); }
        }

        // Этап 123: повтор SetWindowPlacement для приложений с долгим стартом,
        // и повтор после смены виртуального стола (Windows может сбросить позицию).
        static bool ApplyPlacement(IntPtr hwnd, WindowEntry e, WindowLayout layout)
        {
            for (int attempt = 0; attempt < SetPlacementRetries; attempt++)
            {
                var wp = new WindowPlacement();
                wp.length = Marshal.SizeOf(typeof(WindowPlacement));
                if (GetWindowPlacement(hwnd, ref wp))
                {
                    wp.rcNormalPosition.Left = e.X;
                    wp.rcNormalPosition.Top = e.Y;
                    wp.rcNormalPosition.Right = e.X + e.Width;
                    wp.rcNormalPosition.Bottom = e.Y + e.Height;
                    // Этап 116: свёрнутые окна восстанавливаются свёрнутыми, только если
                    // «Запомнить свёрнутые» включён; иначе — обычными. maximized не меняем.
                    wp.showCmd = layout.RememberMinimized && e.Minimized ? SW_SHOWMINIMIZED
                        : (e.Maximized ? SW_SHOWMAXIMIZED : SW_SHOWNORMAL);
                    if (SetWindowPlacement(hwnd, ref wp)) return true;
                }
                if (attempt + 1 < SetPlacementRetries) Thread.Sleep(SetPlacementRetryMs);
            }
            return false;
        }

        public static Task<int> RestoreAsync(WindowLayout layout)
        {
            if (DemoMode.Enabled)
            {
                Log.Write("DEMO WindowLayoutStore.RestoreAsync blocked: " + (layout == null ? "(null)" : layout.Name));
                return Task.FromResult(0);
            }
            return Task.Run(() => Restore(layout));
        }

        // Найти окно по Proc+Title (без used); matching не ослабляем.
        static WindowInfo FindMatchingWindow(List<WindowInfo> all, WindowEntry e, HashSet<IntPtr> used)
        {
            if (all == null || e == null) return null;
            if (string.IsNullOrEmpty(e.Title)) return null;
            foreach (WindowInfo info in all)
            {
                if (info == null) continue;
                if (used != null && used.Contains(info.Hwnd)) continue;
                if (!string.Equals(info.Proc, e.Proc, StringComparison.OrdinalIgnoreCase)) continue;
                if (!string.Equals(info.Title, e.Title, StringComparison.OrdinalIgnoreCase)) continue;
                return info;
            }
            return null;
        }

        // Скрипт/ярлык/файл-данные не считаем перемещаемым окном (.bat e.Proc != процесс).
        static bool IsScriptOrDataEntry(WindowEntry e)
        {
            if (e == null) return true;
            string path = e.Path;
            if (string.IsNullOrEmpty(path)) path = e.SourcePath;
            if (string.IsNullOrEmpty(path)) return false;   // окно процесса без пути к файлу
            string ext = (System.IO.Path.GetExtension(path) ?? "").ToLowerInvariant();
            if (string.IsNullOrEmpty(ext)) return false;
            // перемещаемые приложения — .exe; скрипты/ярлыки/данные — не перемещаемые окна
            return !string.Equals(ext, ".exe", StringComparison.OrdinalIgnoreCase);
        }

        static bool IsMoveableWindowEntry(WindowEntry e)
        {
            if (e == null) return false;
            if (string.IsNullOrEmpty(e.Proc)) return false;
            if (string.IsNullOrEmpty(e.Title)) return false;
            if (IsScriptOrDataEntry(e)) return false;       // IsScriptOrData / .bat не блокирует
            return true;
        }

        static bool IsReadyWindow(WindowInfo w)
        {
            if (w == null) return false;
            if (string.IsNullOrWhiteSpace(w.Title)) return false;   // непустой title
            if (w.Width <= 0 || w.Height <= 0) return false;        // ненулевой размер
            if (IsSplashWindow(w)) return false;                    // не splash
            return true;
        }

        static bool IsSplashWindow(WindowInfo w)
        {
            if (w == null) return true;
            string title = w.Title ?? "";
            string cls = w.Class ?? "";
            if (title.IndexOf("splash", StringComparison.OrdinalIgnoreCase) >= 0) return true;
            if (cls.IndexOf("splash", StringComparison.OrdinalIgnoreCase) >= 0) return true;
            return false;
        }

        static string RectKey(WindowInfo w)
        {
            return w.X + "," + w.Y + "," + w.Width + "," + w.Height;
        }

        // Этап 123 + фикс 2026-12-24: ждём готовность одного окна, не блокируя
        // остальные записи раскладки. При таймауте возвращаем лучшего кандидата.
        static WindowInfo WaitForReadyWindow(WindowEntry e, HashSet<IntPtr> used, int timeoutMs, ref int waited)
        {
            var lastRect = new Dictionary<IntPtr, string>();
            var stable = new Dictionary<IntPtr, int>();
            int elapsed = 0;
            WindowInfo best = null;

            while (true)
            {
                WindowInfo w = FindMatchingWindow(Enumerate(false, false, true), e, used);
                if (w != null) best = w;
                if (IsReadyWindow(w))
                {
                    string key = RectKey(w);
                    string old;
                    int count;
                    if (lastRect.TryGetValue(w.Hwnd, out old) && old == key)
                    {
                        stable.TryGetValue(w.Hwnd, out count);
                        count++;
                    }
                    else count = 1;
                    lastRect[w.Hwnd] = key;
                    stable[w.Hwnd] = count;
                    if (count >= ReadyStablePolls) { waited += elapsed; return w; }
                }

                if (elapsed >= timeoutMs)
                {
                    // мягкий fallback: не падать; перенести лучшего кандидата; логировать
                    waited += elapsed;
                    if (best != null) Log.Write("window ready fallback: timeout, moving best match");
                    return best;
                }

                Thread.Sleep(ReadyPollMs);   // Thread.Sleep(200)
                elapsed += ReadyPollMs;
            }
        }
    }
}
