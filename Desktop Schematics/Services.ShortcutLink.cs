using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;

namespace MonitorPresets
{
    // COM-обёртка IShellLinkW/IPersistFile без добавления COM-ссылки в проект.
    [ComImport, Guid("000214F9-0000-0000-C000-000000000046"),
     InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IShellLinkW
    {
        void GetPath([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder pszFile,
                     int cchMaxPath, IntPtr pfd, int fFlags);
        void GetIDList(out IntPtr ppidl);
        void SetIDList(IntPtr pidl);
        void GetDescription([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder pszName,
                            int cchMaxName);
        void SetDescription([MarshalAs(UnmanagedType.LPWStr)] string pszName);
        void GetWorkingDirectory([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder pszDir,
                                 int cchMaxPath);
        void SetWorkingDirectory([MarshalAs(UnmanagedType.LPWStr)] string pszDir);
        void GetArguments([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder pszArgs,
                          int cchMaxPath);
        void SetArguments([MarshalAs(UnmanagedType.LPWStr)] string pszArgs);
        void GetHotkey(out short pwHotkey);
        void SetHotkey(short wHotkey);
        void GetShowCmd(out int piShowCmd);
        void SetShowCmd(int iShowCmd);
        void GetIconLocation([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder pszIconPath,
                             int cchIconPath, out int piIcon);
        void SetIconLocation([MarshalAs(UnmanagedType.LPWStr)] string pszIconPath, int iIcon);
        void SetRelativePath([MarshalAs(UnmanagedType.LPWStr)] string pszPathRel, int dwReserved);
        void Resolve(IntPtr hwnd, int fFlags);
        void SetPath([MarshalAs(UnmanagedType.LPWStr)] string pszFile);
    }

    [ComImport, Guid("0000010B-0000-0000-C000-000000000046"),
     InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IPersistFile
    {
        void GetClassID(out Guid pClassID);
        void IsDirty();
        void Load([MarshalAs(UnmanagedType.LPWStr)] string pszFileName, uint dwMode);
        void Save([MarshalAs(UnmanagedType.LPWStr)] string pszFileName,
                  [MarshalAs(UnmanagedType.Bool)] bool fRemember);
        void SaveCompleted([MarshalAs(UnmanagedType.LPWStr)] string pszFileName);
        void GetCurFile([MarshalAs(UnmanagedType.LPWStr)] out string ppszFileName);
    }

    // Явный AppUserModelID: без него Windows связывает окно процесса с ярлыком,
    // через который он запущен, и показывает иконку этого ярлыка в панели задач
    // и Alt+Tab — в том числе при последующих запусках самого приложения.
    [ComImport, Guid("886D8EEB-8CF2-4446-8D02-CDBA1DBDCF99"),
     InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IPropertyStore
    {
        int GetCount(out uint count);
        int GetAt(uint index, out PropertyKey key);
        int GetValue(ref PropertyKey key, out PropVariant value);
        int SetValue(ref PropertyKey key, ref PropVariant value);
        int Commit();
    }

    [StructLayout(LayoutKind.Sequential)]
    struct PropertyKey
    {
        public Guid fmtid;
        public int pid;
        public PropertyKey(Guid fmtid, int pid) { this.fmtid = fmtid; this.pid = pid; }
    }

    [StructLayout(LayoutKind.Sequential)]
    struct PropVariant
    {
        public short vt;
        public short reserved1;
        public short reserved2;
        public short reserved3;
        public IntPtr ptr;
        public long dummy;
    }

    public static class ShortcutLink
    {
        public const string AppId = "DesktopSchematics.App";

        // PKEY_AppUserModel_ID = {F29F85E0-4FF9-1068-AB91-08002B27B3D9}, 6
        static readonly PropertyKey AppIdKey = new PropertyKey(
            new Guid("F29F85E0-4FF9-1068-AB91-08002B27B3D9"), 6);
        // PKEY_AppUserModel_Relaunch* — единый fmtid, разные pid.
        static readonly Guid RelaunchFmtid =
            new Guid("9F4C2855-9F79-4B39-A8D0-E1D42DE1D5F3");
        static readonly PropertyKey RelaunchCommandKey = new PropertyKey(RelaunchFmtid, 2);
        static readonly PropertyKey RelaunchIconKey = new PropertyKey(RelaunchFmtid, 3);
        static readonly PropertyKey RelaunchDisplayNameKey = new PropertyKey(RelaunchFmtid, 4);
        static readonly Guid ShellLinkClsid =
            new Guid("00021401-0000-0000-C000-000000000046");

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        static extern int SetCurrentProcessExplicitAppUserModelID([MarshalAs(UnmanagedType.LPWStr)] string appid);

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        static extern int SHGetPropertyStoreForWindow(IntPtr hwnd, ref Guid riid, out IntPtr ppv);

        // Вызывается при каждом запуске, до создания главного окна.
        public static void SetProcessAppId()
        {
            try
            {
                int hr = SetCurrentProcessExplicitAppUserModelID(AppId);
                if (hr < 0) Log.Write("AppUserModelID set error: 0x" + hr.ToString("X8"));
            }
            catch (Exception ex) { Log.Write("AppUserModelID set exception: " + ex.Message); }
        }

        static void SetStringProperty(IPropertyStore store, ref PropertyKey key, string text)
        {
            IntPtr valuePtr = Marshal.StringToCoTaskMemUni(text);
            PropVariant value = new PropVariant();
            value.vt = 31; // VT_LPWSTR
            value.ptr = valuePtr;
            try
            {
                int hr = store.SetValue(ref key, ref value);
                if (hr < 0) Log.Write("window AppUserModel property error: 0x" + hr.ToString("X8"));
            }
            finally { Marshal.FreeCoTaskMem(valuePtr); }
        }

        // Иконка группы панели задач берётся из явного window-level AppID и его
        // relaunch-свойств. Без RelaunchIconResource Windows ищет ярлык с тем же
        // AppID и берёт иконку быстрого действия — даже при process-level AppID.
        public static void SetWindowAppIdentity(IntPtr hwnd)
        {
            if (hwnd == IntPtr.Zero) return;
            IntPtr storePtr = IntPtr.Zero;
            IPropertyStore store = null;
            try
            {
                Guid iid = typeof(IPropertyStore).GUID;
                int hr = SHGetPropertyStoreForWindow(hwnd, ref iid, out storePtr);
                if (hr < 0 || storePtr == IntPtr.Zero)
                {
                    Log.Write("window property store error: 0x" + hr.ToString("X8"));
                    return;
                }
                store = (IPropertyStore)Marshal.GetObjectForIUnknown(storePtr);
                string exe = Assembly.GetExecutingAssembly().Location;
                // Порядок важен: relaunch-свойства пишутся до System.AppUserModel.ID.
                // Локальные копии: readonly-поля нельзя передавать по ref (C# 5).
                PropertyKey commandKey = RelaunchCommandKey;
                PropertyKey displayNameKey = RelaunchDisplayNameKey;
                PropertyKey iconKey = RelaunchIconKey;
                PropertyKey idKey = AppIdKey;
                SetStringProperty(store, ref commandKey, "\"" + exe + "\"");
                SetStringProperty(store, ref displayNameKey, "Desktop Schematics");
                // ApplicationIcon встроен в exe, индекс ресурса 0 — это appicon.ico.
                SetStringProperty(store, ref iconKey, exe + ",0");
                SetStringProperty(store, ref idKey, AppId);
                int commit = store.Commit();
                if (commit < 0) Log.Write("window property store commit error: 0x" + commit.ToString("X8"));
            }
            catch (Exception ex) { Log.Write("window AppUserModelID exception: " + ex.Message); }
            finally
            {
                if (store != null)
                {
                    try { Marshal.ReleaseComObject(store); }
                    catch (Exception ex) { Log.Write("window store release error: " + ex.Message); }
                }
                if (storePtr != IntPtr.Zero) Marshal.Release(storePtr);
            }
        }

        public static string DesktopDirectory
        {
            get { return Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory); }
        }

        public static string FileName(ShortcutEntry entry, List<ShortcutEntry> all)
        {
            string baseName = Tools.SafeName(entry.Name ?? "");
            if (string.IsNullOrEmpty(baseName)) baseName = "Shortcut";
            bool conflict = all != null && all.Any(x =>
                x != null && x != entry && x.Name == entry.Name &&
                x.Category != entry.Category);
            if (conflict) baseName += "_" + Tools.SafeName(entry.Category ?? "");
            return baseName + ".lnk";
        }

        public static void Create(ShortcutEntry entry, List<ShortcutEntry> all, string iconPath)
        {
            string path = Path.Combine(DesktopDirectory, FileName(entry, all));
            object obj = null;
            try
            {
                Type type = Type.GetTypeFromCLSID(ShellLinkClsid);
                obj = Activator.CreateInstance(type);
                IShellLinkW link = (IShellLinkW)obj;
                string exe = Assembly.GetExecutingAssembly().Location;
                link.SetPath(exe);
                link.SetArguments("--shortcut " + entry.Id);
                link.SetWorkingDirectory(Path.GetDirectoryName(exe));
                if (!string.IsNullOrEmpty(iconPath)) link.SetIconLocation(iconPath, 0);
                link.SetDescription(entry.Name ?? "");
                IPersistFile file = (IPersistFile)obj;
                file.Save(path, true);
            }
            catch
            {
                try { if (File.Exists(path)) File.Delete(path); }
                catch (Exception ex) { Log.Write("shortcut rollback delete error: " + ex.Message); }
                throw;
            }
            finally
            {
                if (obj != null) Marshal.ReleaseComObject(obj);
            }
        }

        public static void Rename(ShortcutEntry entry, string newName, List<ShortcutEntry> all, string iconPath)
        {
            if (entry == null || string.IsNullOrEmpty(newName)) return;
            var before = all ?? new List<ShortcutEntry>();
            string oldPath = Path.Combine(DesktopDirectory, FileName(entry, before));

            var renamed = new ShortcutEntry
            {
                Id = entry.Id,
                Category = entry.Category,
                Name = newName
            };
            var after = new List<ShortcutEntry>();
            foreach (ShortcutEntry e in before)
                after.Add(e != null && e.Id == entry.Id ? renamed : e);

            try
            {
                if (File.Exists(oldPath)) File.Delete(oldPath);
                Create(renamed, after, iconPath);
            }
            catch
            {
                try { Create(entry, before, iconPath); }
                catch (Exception ex) { Log.Write("shortcut restore error: " + ex.Message); }
                throw;
            }
        }

        public static void Remove(ShortcutEntry entry, List<ShortcutEntry> all)
        {
            if (entry == null) return;
            string path = Path.Combine(DesktopDirectory, FileName(entry, all));
            if (File.Exists(path)) File.Delete(path);
        }
    }
}
