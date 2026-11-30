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
                     int cchMaxPath, out IntPtr pfd, int fFlags);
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

    public static class ShortcutLink
    {
        static readonly Guid ShellLinkClsid =
            new Guid("00021401-0000-0000-C000-000000000046");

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

        public static void GetIconLocation(string linkPath, out string path, out int index)
        {
            path = "";
            index = 0;
            if (string.IsNullOrEmpty(linkPath) || !File.Exists(linkPath)) return;
            object obj = null;
            try
            {
                obj = Activator.CreateInstance(Type.GetTypeFromCLSID(ShellLinkClsid));
                IPersistFile file = (IPersistFile)obj;
                file.Load(linkPath, 0);
                StringBuilder buffer = new StringBuilder(1024);
                ((IShellLinkW)obj).GetIconLocation(buffer, buffer.Capacity, out index);
                path = buffer.ToString();
            }
            finally
            {
                if (obj != null) Marshal.ReleaseComObject(obj);
            }
        }

        public static void SetIconLocation(string linkPath, string path, int index)
        {
            if (string.IsNullOrEmpty(linkPath) || !File.Exists(linkPath)) return;
            object obj = null;
            try
            {
                obj = Activator.CreateInstance(Type.GetTypeFromCLSID(ShellLinkClsid));
                IPersistFile file = (IPersistFile)obj;
                file.Load(linkPath, 0);
                ((IShellLinkW)obj).SetIconLocation(path ?? "", index);
                file.Save(linkPath, true);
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
