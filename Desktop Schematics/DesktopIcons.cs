using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace MonitorPresets
{
    // ============================ DesktopIcons ============================
    // Native desktop icon capture/restore via the shell list-view
    // (SysListView32). No third-party tools.
    // C# 5, .NET Framework 4.8. Never throws; logs and returns false.
    internal static class DesktopIcons
    {
        // ---- shell window classes ----
        const string Progman = "Progman";
        const string WorkerW = "WorkerW";
        const string ShellDefView = "SHELLDLL_DefView";
        const string SysListView32 = "SysListView32";

        // ---- list-view messages ----
        const int LVM_FIRST = 0x1000;
        const int LVM_GETITEMCOUNT = LVM_FIRST + 4;        // 0x1004
        const int LVM_GETITEMPOSITION = LVM_FIRST + 16;    // 0x1010
        const int LVM_SETITEMPOSITION = LVM_FIRST + 15;    // 0x100F
        const int LVM_GETITEMTEXTW = LVM_FIRST + 115;      // 0x1073
        const int LVIF_TEXT = 0x0001;
        const int LVCF_TEXT = 0x0004;

        // ---- SendMessageTimeout ----
        const int SMTO_ABORTIFHUNG = 0x0002;
        const uint SEND_TIMEOUT_MS = 2000;

        // ---- cross-process memory ----
        const int PROCESS_VM_OPERATION = 0x0008;
        const int PROCESS_VM_READ = 0x0010;
        const int PROCESS_VM_WRITE = 0x0020;
        const int PROCESS_QUERY_INFORMATION = 0x0400;
        const int MEM_COMMIT = 0x1000;
        const int MEM_RESERVE = 0x2000;
        const int MEM_RELEASE = 0x8000;
        const int PAGE_READWRITE = 0x04;

        // ---- shell notify ----
        const int SHCNE_UPDATEITEM = 0x00002000;
        const int SHCNE_ASSOCCHANGED = 0x08000000;
        const int SHCNF_FLUSH = 0x1000;

        // Проверка и ограниченный повтор расстановки: Explorer может переложить
        // иконки асинхронно (обновление вида / привязка к сетке).
        const int RestorePasses = 3;
        const int RestoreSettleMs = 200;

        [StructLayout(LayoutKind.Sequential)]
        struct POINT { public int X; public int Y; }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        struct LVITEMW
        {
            public int mask;
            public int iItem;
            public int iSubItem;
            public int state;
            public int stateMask;
            public IntPtr pszText;
            public int cchTextMax;
            public int iImage;
            public IntPtr lParam;
            public int iIndent;
            public int iGroupId;
            public int cColumns;
            public IntPtr puColumns;
            public IntPtr piColFmt;
            public int iGroup;
        }

        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        static extern IntPtr FindWindowEx(IntPtr hwndParent, IntPtr hwndChildAfter, string lpszClass, string lpszWindow);

        [DllImport("user32.dll", SetLastError = true)]
        static extern int GetWindowThreadProcessId(IntPtr hWnd, out int lpdwProcessId);

        [DllImport("user32.dll", SetLastError = true)]
        static extern IntPtr SendMessage(IntPtr hWnd, int Msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll", SetLastError = true)]
        static extern IntPtr SendMessageTimeout(IntPtr hWnd, int Msg, IntPtr wParam, IntPtr lParam, int fuFlags, uint uTimeout, out IntPtr lpdwResult);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern IntPtr OpenProcess(int dwDesiredAccess, bool bInheritHandle, int dwProcessId);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern IntPtr VirtualAllocEx(IntPtr hProcess, IntPtr lpAddress, uint dwSize, int flAllocationType, int flProtect);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool VirtualFreeEx(IntPtr hProcess, IntPtr lpAddress, uint dwSize, int dwFreeType);

        // SIZE_T is pointer-sized: out UIntPtr on x86 and x64 alike.
        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool WriteProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, uint nSize, out UIntPtr lpNumberOfBytesWritten);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool ReadProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, uint nSize, out UIntPtr lpNumberOfBytesRead);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool CloseHandle(IntPtr hObject);

        [DllImport("shell32.dll")]
        static extern void SHChangeNotify(int wEventId, uint uFlags, IntPtr dwItem1, IntPtr dwItem2);

        // ---- public API ----

        public static bool IconsSave(string path)
        {
            if (DemoMode.Enabled)
            {
                Log.Write("DEMO IconsSave blocked: " + path);
                return false;
            }
            try
            {
                List<DokEntry> entries = CaptureIcons();
                DokLayout.Save(path, entries);
                Log.Write("icons saved natively: " + path + " (" + entries.Count + ")");
                return true;
            }
            catch (Exception ex)
            {
                Log.Write("IconsSave error: " + ex);
                return false;
            }
        }

        public static bool IconsLoad(string path)
        {
            bool changed;
            return IconsLoad(path, out changed);
        }

        public static bool IconsLoad(string path, out bool changed)
        {
            changed = false;
            if (DemoMode.Enabled)
            {
                Log.Write("DEMO IconsLoad blocked: " + path);
                return false;
            }
            try
            {
                if (string.IsNullOrEmpty(path) || !System.IO.File.Exists(path))
                {
                    Log.Write("IconsLoad: layout not found: " + path);
                    return false;
                }
                // Reading never modifies the .dok file.
                List<DokEntry> entries = DokLayout.Load(path);
                // Этап 73: если все известные значки уже на местах — не тревожим оболочку.
                List<DokEntry> current = CaptureIcons();
                var wanted = new Dictionary<string, DokEntry>(StringComparer.OrdinalIgnoreCase);
                foreach (DokEntry e in entries) { if (!string.IsNullOrEmpty(e.Name)) wanted[e.Name] = e; }
                if (PositionsMatch(current, wanted))
                {
                    Log.Write("icons already match, skipped: " + path + " (0 written)");
                    return true;
                }
                // Обновляем ассоциации ДО расстановки: иначе асинхронный refresh
                // Explorer переложит только что выставленные иконки.
                SHChangeNotify(SHCNE_ASSOCCHANGED, SHCNF_FLUSH, IntPtr.Zero, IntPtr.Zero);
                bool ok = RestoreIcons(entries);
                SHChangeNotify(SHCNE_UPDATEITEM, SHCNF_FLUSH, IntPtr.Zero, IntPtr.Zero);
                changed = true;
                Log.Write("icons loaded natively: " + path + " (" + entries.Count + ")");
                return ok;
            }
            catch (Exception ex)
            {
                Log.Write("IconsLoad error: " + ex);
                return false;
            }
        }

        // Этап 5: восстановление позиций значков из массива снимка (undo).
        public static bool RestoreEntries(List<DokEntry> entries)
        {
            if (DemoMode.Enabled)
            {
                Log.Write("DEMO RestoreEntries blocked");
                return false;
            }
            if (entries == null || entries.Count == 0) return false;
            try
            {
                SHChangeNotify(SHCNE_ASSOCCHANGED, SHCNF_FLUSH, IntPtr.Zero, IntPtr.Zero);
                bool ok = RestoreIcons(entries);
                SHChangeNotify(SHCNE_UPDATEITEM, SHCNF_FLUSH, IntPtr.Zero, IntPtr.Zero);
                Log.Write("icons restored from undo snapshot (" + entries.Count + ")");
                return ok;
            }
            catch (Exception ex)
            {
                Log.Write("RestoreEntries error: " + ex);
                return false;
            }
        }

        // ---- capture ----

        public static List<DokEntry> CaptureIcons()
        {
            var result = new List<DokEntry>();
            IntPtr list = FindSysListView32();
            if (list == IntPtr.Zero) { Log.Write("SysListView32 not found"); return result; }

            int count = SendMessage(list, LVM_GETITEMCOUNT, IntPtr.Zero, IntPtr.Zero).ToInt32();
            int pid;
            GetWindowThreadProcessId(list, out pid);
            IntPtr proc = OpenProcess(PROCESS_VM_OPERATION | PROCESS_VM_READ | PROCESS_VM_WRITE | PROCESS_QUERY_INFORMATION, false, pid);
            try
            {
                int pointSize = Marshal.SizeOf(typeof(POINT));
                int itemSize = Marshal.SizeOf(typeof(LVITEMW));
                int textBytes = 1024 * 2;
                IntPtr remotePoint = IntPtr.Zero;
                IntPtr remoteItem = IntPtr.Zero;
                IntPtr remoteText = IntPtr.Zero;
                if (proc != IntPtr.Zero)
                {
                    remotePoint = VirtualAllocEx(proc, IntPtr.Zero, (uint)pointSize, MEM_COMMIT | MEM_RESERVE, PAGE_READWRITE);
                    remoteItem = VirtualAllocEx(proc, IntPtr.Zero, (uint)itemSize, MEM_COMMIT | MEM_RESERVE, PAGE_READWRITE);
                    remoteText = VirtualAllocEx(proc, IntPtr.Zero, (uint)textBytes, MEM_COMMIT | MEM_RESERVE, PAGE_READWRITE);
                }

                for (int i = 0; i < count; i++)
                {
                    try
                    {
                        int x = 0, y = 0;
                        if (proc != IntPtr.Zero && remotePoint != IntPtr.Zero)
                        {
                            IntPtr msgResult;
                            SendMessageTimeout(list, LVM_GETITEMPOSITION, (IntPtr)i, remotePoint, SMTO_ABORTIFHUNG, SEND_TIMEOUT_MS, out msgResult);
                            byte[] pbuf = new byte[pointSize];
                            UIntPtr read;
                            if (ReadProcessMemory(proc, remotePoint, pbuf, (uint)pointSize, out read) && read.ToUInt32() >= (uint)pointSize)
                            {
                                POINT p = BytesToStruct<POINT>(pbuf);
                                x = p.X; y = p.Y;
                            }
                        }
                        else
                        {
                            // Fallback: in-process pointer (same-process shell).
                            int pointSize2 = Marshal.SizeOf(typeof(POINT));
                            IntPtr local = Marshal.AllocHGlobal(pointSize2);
                            try
                            {
                                SendMessage(list, LVM_GETITEMPOSITION, (IntPtr)i, local);
                                POINT p = (POINT)Marshal.PtrToStructure(local, typeof(POINT));
                                x = p.X; y = p.Y;
                            }
                            finally { Marshal.FreeHGlobal(local); }
                        }

                        string name = GetItemText(list, proc, remoteItem, remoteText, i, textBytes, itemSize);
                        if (name == null) name = "";
                        result.Add(new DokEntry { Name = name, X = x, Y = y });
                    }
                    catch (Exception ex) { Log.Write("capture icon error: " + ex.Message); }
                }

                if (proc != IntPtr.Zero)
                {
                    if (remotePoint != IntPtr.Zero) VirtualFreeEx(proc, remotePoint, 0, MEM_RELEASE);
                    if (remoteItem != IntPtr.Zero) VirtualFreeEx(proc, remoteItem, 0, MEM_RELEASE);
                    if (remoteText != IntPtr.Zero) VirtualFreeEx(proc, remoteText, 0, MEM_RELEASE);
                }
            }
            finally
            {
                if (proc != IntPtr.Zero) CloseHandle(proc);
            }
            return result;
        }

        static string GetItemText(IntPtr list, IntPtr proc, IntPtr remoteItem, IntPtr remoteText, int index, int textBytes, int itemSize)
        {
            try
            {
                if (proc != IntPtr.Zero && remoteItem != IntPtr.Zero && remoteText != IntPtr.Zero)
                {
                    LVITEMW item = new LVITEMW();
                    item.mask = LVIF_TEXT;
                    item.iItem = index;
                    item.iSubItem = 0;
                    item.pszText = remoteText;
                    item.cchTextMax = textBytes / 2;

                    byte[] ibuf = StructToBytes(item);
                    UIntPtr written;
                    WriteProcessMemory(proc, remoteItem, ibuf, (uint)ibuf.Length, out written);

                    IntPtr msgResult;
                    SendMessageTimeout(list, LVM_GETITEMTEXTW, (IntPtr)index, remoteItem, SMTO_ABORTIFHUNG, SEND_TIMEOUT_MS, out msgResult);

                    byte[] tbuf = new byte[textBytes];
                    UIntPtr read;
                    if (ReadProcessMemory(proc, remoteText, tbuf, (uint)textBytes, out read))
                    {
                        uint readCount = read.ToUInt32();
                        int bytes = readCount > 0 && readCount <= (uint)textBytes ? (int)readCount : textBytes;
                        // strip at first NUL wchar
                        int len = 0;
                        while (len + 1 < bytes && !(tbuf[len] == 0 && tbuf[len + 1] == 0)) len += 2;
                        string s = System.Text.Encoding.Unicode.GetString(tbuf, 0, len);
                        return s;
                    }
                    return "";
                }
                else
                {
                    // Fallback: in-process buffer.
                    int cap = 1024;
                    IntPtr buf = Marshal.AllocHGlobal(cap * 2);
                    try
                    {
                        Marshal.WriteInt16(buf, 0, 0);
                        SendMessage(list, LVM_GETITEMTEXTW, (IntPtr)index, buf);
                        return Marshal.PtrToStringUni(buf) ?? "";
                    }
                    finally { Marshal.FreeHGlobal(buf); }
                }
            }
            catch (Exception ex) { Log.Write("get item text error: " + ex.Message); return ""; }
        }

        // ---- restore ----

        public static bool RestoreIcons(List<DokEntry> entries)
        {
            if (entries == null) return false;
            IntPtr list = FindSysListView32();
            if (list == IntPtr.Zero) { Log.Write("SysListView32 not found"); return false; }

            int count = SendMessage(list, LVM_GETITEMCOUNT, IntPtr.Zero, IntPtr.Zero).ToInt32();
            var wanted = new Dictionary<string, DokEntry>(StringComparer.OrdinalIgnoreCase);
            foreach (DokEntry e in entries) { if (!string.IsNullOrEmpty(e.Name)) wanted[e.Name] = e; }

            bool ok = true;
            int applied = 0;
            for (int pass = 0; pass < RestorePasses; pass++)
            {
                List<DokEntry> current = CaptureIcons();
                bool passOk = ApplyPositions(list, current, wanted, out applied);
                ok = passOk;
                if (pass + 1 >= RestorePasses) break;
                System.Threading.Thread.Sleep(RestoreSettleMs);
                if (PositionsMatch(CaptureIcons(), wanted)) break;
            }
            Log.Write("restore icon positions applied=" + applied + " of " + count);
            if (applied == 0 && wanted.Count > 0) ok = false;
            return ok;
        }

        // Один проход LVM_SETITEMPOSITION по актуальному соответствию индекс -> имя.
        static bool ApplyPositions(IntPtr list, List<DokEntry> current, Dictionary<string, DokEntry> wanted, out int applied)
        {
            int count = SendMessage(list, LVM_GETITEMCOUNT, IntPtr.Zero, IntPtr.Zero).ToInt32();
            bool ok = true;
            applied = 0;
            for (int i = 0; i < count; i++)
            {
                string name = null;
                // map index -> current name (OrdinalIgnoreCase matching below)
                if (current != null && i < current.Count) name = current[i].Name;
                if (string.IsNullOrEmpty(name)) continue;
                DokEntry target;
                if (!wanted.TryGetValue(name, out target)) continue;
                try
                {
                    // LVM_SETITEMPOSITION returns TRUE on success, FALSE otherwise.
                    IntPtr res = SendMessage(list, LVM_SETITEMPOSITION, (IntPtr)i, MAKELPARAM(target.X, target.Y));
                    if (res == IntPtr.Zero)
                    {
                        ok = false;
                        Log.Write("set icon pos rejected: " + name);
                    }
                    else applied++;
                }
                catch (Exception ex) { ok = false; Log.Write("set icon pos error: " + ex.Message); }
            }
            return ok;
        }

        // Фактические координаты всех известных иконок совпадают с раскладкой.
        static bool PositionsMatch(List<DokEntry> actual, Dictionary<string, DokEntry> wanted)
        {
            if (actual == null || actual.Count == 0) return false;
            int checkedCount = 0;
            foreach (DokEntry cur in actual)
            {
                if (cur == null || string.IsNullOrEmpty(cur.Name)) return false;
                DokEntry target;
                if (!wanted.TryGetValue(cur.Name, out target)) continue;
                checkedCount++;
                if (cur.X != target.X || cur.Y != target.Y) return false;
            }
            return checkedCount > 0;
        }

        // ---- MAKELPARAM ----
        internal static IntPtr MAKELPARAM(int lo, int hi)
        {
            uint u = (((uint)(ushort)hi) << 16) | ((uint)(ushort)lo);
            return new IntPtr(unchecked((int)u));
        }

        // ---- SysListView32 discovery ----
        static IntPtr FindSysListView32()
        {
            try
            {
                IntPtr progman = FindWindow(Progman, null);
                IntPtr defView = FindWindowEx(progman, IntPtr.Zero, ShellDefView, null);
                IntPtr list = defView != IntPtr.Zero ? FindWindowEx(defView, IntPtr.Zero, SysListView32, null) : IntPtr.Zero;
                if (list != IntPtr.Zero) return list;

                // WorkerW-hosted desktop (Windows 8+)
                IntPtr worker = IntPtr.Zero;
                while (true)
                {
                    worker = FindWindowEx(IntPtr.Zero, worker, WorkerW, null);
                    if (worker == IntPtr.Zero) break;
                    defView = FindWindowEx(worker, IntPtr.Zero, ShellDefView, null);
                    if (defView != IntPtr.Zero)
                    {
                        list = FindWindowEx(defView, IntPtr.Zero, SysListView32, null);
                        if (list != IntPtr.Zero) return list;
                    }
                }
                // Last resort: SysListView32 anywhere under Progman/WorkerW
                if (progman != IntPtr.Zero)
                {
                    list = FindWindowEx(progman, IntPtr.Zero, SysListView32, null);
                    if (list != IntPtr.Zero) return list;
                }
            }
            catch (Exception ex) { Log.Write("FindSysListView32 error: " + ex); }
            return IntPtr.Zero;
        }

        // ---- marshaling helpers ----
        static byte[] StructToBytes(object o)
        {
            int size = Marshal.SizeOf(o);
            byte[] b = new byte[size];
            IntPtr p = Marshal.AllocHGlobal(size);
            try { Marshal.StructureToPtr(o, p, false); Marshal.Copy(p, b, 0, size); }
            finally { Marshal.FreeHGlobal(p); }
            return b;
        }

        static T BytesToStruct<T>(byte[] b)
        {
            int size = Marshal.SizeOf(typeof(T));
            IntPtr p = Marshal.AllocHGlobal(size);
            try { Marshal.Copy(b, 0, p, Math.Min(size, b.Length)); return (T)Marshal.PtrToStructure(p, typeof(T)); }
            finally { Marshal.FreeHGlobal(p); }
        }

    }
}
