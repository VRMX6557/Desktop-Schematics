using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace MonitorPresets
{
    // Этап 127: виртуальные рабочие столы Windows.
    // Список столов читается из реестра (порядок = номера 1..N), перенос окна
    // на Windows 11 — через `IVirtualDesktopManagerInternal.MoveViewToDesktop`,
    // с fallback на документированный `IVirtualDesktopManager`.
    public static class VirtualDesktopService
    {
        const string DesktopsKey = @"Software\Microsoft\Windows\CurrentVersion\Explorer\VirtualDesktops";
        const string DesktopsValue = "VirtualDesktopIDs";

        // CLSID VirtualDesktopManager / IID IVirtualDesktopManager (Windows 10+).
        static readonly Guid ClsidVirtualDesktopManager = new Guid("AA509086-5CA9-4C25-8F95-589D3C07B48A");
        static readonly Guid IidVirtualDesktopManager = new Guid("A5CD92FF-29BE-454C-8D04-D82879FB3F1B");

        [ComImport, Guid("A5CD92FF-29BE-454C-8D04-D82879FB3F1B"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface IVirtualDesktopManager
        {
            [PreserveSig] int IsWindowOnCurrentVirtualDesktop(IntPtr topLevelWindow, out int onCurrentDesktop);
            [PreserveSig] int GetWindowDesktopId(IntPtr topLevelWindow, out Guid desktopId);
            [PreserveSig] int MoveWindowToDesktop(IntPtr topLevelWindow, ref Guid desktopId);
        }

        // ---- Windows 11 undocumented `IVirtualDesktopManagerInternal` path ----
        // Confirmed on current Windows 11 build 26300 (26H2): shell `C5E0...`,
        // `IID 53F5...`, `IApplicationViewCollection::GetViewForHwnd`,
        // `MoveViewToDesktop(view, desktop)`, `FindDesktop`. Fallback to public API below.
        static readonly Guid ClsidImmersiveShell = new Guid("C2F03A33-21F5-47FA-B4BB-156362A2F239");
        static readonly Guid SidVirtualDesktopManagerInternal = new Guid("C5E0CDCA-7B6E-41B2-9FC4-D93975CC467B");
        static readonly Guid IidVirtualDesktopManagerInternal = new Guid("53F5CA0B-158F-4124-900C-057158060B27");
        static readonly Guid IidServiceProvider = new Guid("6D5140C1-7436-11CE-8034-00AA006009FA");
        static readonly Guid IidApplicationViewCollection = new Guid("1841C6D7-4F9D-42C0-AF41-8747538F10E5");
        const uint CLSCTX_LOCAL_SERVER = 0x4;

        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        delegate int QueryServiceDelegate(IntPtr self, ref Guid service, ref Guid riid, out IntPtr ppv);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        delegate int GetViewForHwndDelegate(IntPtr self, IntPtr hwnd, out IntPtr view);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        delegate int CanViewMoveDesktopsDelegate(IntPtr self, IntPtr view, out int canMove);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        delegate int MoveViewToDesktopDelegate(IntPtr self, IntPtr view, IntPtr desktop);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        delegate int FindDesktopDelegate(IntPtr self, ref Guid id, out IntPtr desktop);

        static IntPtr VtableSlot(IntPtr comObject, int slot)
        {
            IntPtr vtable = Marshal.ReadIntPtr(comObject);
            return Marshal.ReadIntPtr(vtable, slot * IntPtr.Size);
        }

        static T ComDelegate<T>(IntPtr comObject, int slot) where T : class
        {
            return (T)(object)Marshal.GetDelegateForFunctionPointer(VtableSlot(comObject, slot), typeof(T));
        }

        static int QueryService(IntPtr provider, ref Guid service, ref Guid riid, out IntPtr ppv)
        {
            var fn = ComDelegate<QueryServiceDelegate>(provider, 3);
            return fn(provider, ref service, ref riid, out ppv);
        }

        static int GetViewForHwnd(IntPtr collection, IntPtr hwnd, out IntPtr view)
        {
            var fn = ComDelegate<GetViewForHwndDelegate>(collection, 6);
            return fn(collection, hwnd, out view);
        }

        static int CanViewMoveDesktops(IntPtr manager, IntPtr view, out int canMove)
        {
            var fn = ComDelegate<CanViewMoveDesktopsDelegate>(manager, 5);
            return fn(manager, view, out canMove);
        }

        static int MoveViewToDesktop(IntPtr manager, IntPtr view, IntPtr desktop)
        {
            var fn = ComDelegate<MoveViewToDesktopDelegate>(manager, 4);
            return fn(manager, view, desktop);
        }

        static int FindDesktop(IntPtr manager, ref Guid id, out IntPtr desktop)
        {
            var fn = ComDelegate<FindDesktopDelegate>(manager, 14);
            return fn(manager, ref id, out desktop);
        }

        static void ReleaseComPointer(IntPtr p)
        {
            if (p != IntPtr.Zero) Marshal.Release(p);
        }

        static string HResult(int hr)
        {
            return hr + " (0x" + unchecked((uint)hr).ToString("X8") + ")";
        }

        static bool IsWindowsBuildAtLeast(int minBuild)
        {
            try
            {
                using (RegistryKey key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion"))
                {
                    if (key == null) return false;
                    object raw = key.GetValue("CurrentBuildNumber");
                    if (raw == null) return false;
                    int build;
                    if (!int.TryParse(raw.ToString(), out build)) return false;
                    return build >= minBuild;
                }
            }
            catch { return false; }
        }

        static bool MoveToDesktopInternal(IntPtr hwnd, Guid id)
        {
            if (!IsWindowsBuildAtLeast(26100)) return false;

            IntPtr shell = IntPtr.Zero;
            IntPtr manager = IntPtr.Zero;
            IntPtr views = IntPtr.Zero;
            IntPtr view = IntPtr.Zero;
            IntPtr targetDesktop = IntPtr.Zero;
            try
            {
                Guid clsidShell = ClsidImmersiveShell;
                Guid iidProvider = IidServiceProvider;
                int hr = CoCreateInstance(ref clsidShell, IntPtr.Zero, CLSCTX_LOCAL_SERVER, ref iidProvider, out shell);
                if (hr != 0 || shell == IntPtr.Zero)
                {
                    Log.Write("virtual desktop internal shell unavailable: " + HResult(hr));
                    return false;
                }

                Guid sidManager = SidVirtualDesktopManagerInternal;
                Guid iidManager = IidVirtualDesktopManagerInternal;
                hr = QueryService(shell, ref sidManager, ref iidManager, out manager);
                if (hr != 0 || manager == IntPtr.Zero)
                {
                    Log.Write("virtual desktop internal manager unavailable: " + HResult(hr));
                    return false;
                }

                Guid serviceViews = IidApplicationViewCollection;
                Guid iidViews = IidApplicationViewCollection;
                hr = QueryService(shell, ref serviceViews, ref iidViews, out views);
                if (hr != 0 || views == IntPtr.Zero)
                {
                    Log.Write("virtual desktop internal views unavailable: " + HResult(hr));
                    return false;
                }

                hr = GetViewForHwnd(views, hwnd, out view);
                if (hr != 0 || view == IntPtr.Zero)
                {
                    Log.Write("virtual desktop internal view unavailable: hwnd=" + hwnd + " " + HResult(hr));
                    return false;
                }

                int canMove = 1;
                int hrCanMove = CanViewMoveDesktops(manager, view, out canMove);
                if (hrCanMove == 0 && canMove == 0)
                {
                    Log.Write("virtual desktop internal move refused by Windows: hwnd=" + hwnd + " id=" + id);
                    return false;
                }

                Guid targetId = id;
                hr = FindDesktop(manager, ref targetId, out targetDesktop);
                if (hr != 0 || targetDesktop == IntPtr.Zero)
                {
                    Log.Write("virtual desktop internal FindDesktop failed: id=" + id + " " + HResult(hr));
                    return false;
                }

                hr = MoveViewToDesktop(manager, view, targetDesktop);
                if (hr != 0)
                {
                    Log.Write("virtual desktop internal move failed: id=" + id + " hwnd=" + hwnd + " " + HResult(hr));
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                Log.Write("virtual desktop internal move: " + ex.Message);
                return false;
            }
            finally
            {
                ReleaseComPointer(targetDesktop);
                ReleaseComPointer(view);
                ReleaseComPointer(views);
                ReleaseComPointer(manager);
                ReleaseComPointer(shell);
            }
        }

        [DllImport("ole32.dll")]
        static extern int CoCreateInstance(ref Guid rclsid, IntPtr pUnkOuter, uint dwClsContext, ref Guid riid, out IntPtr ppv);

        const uint CLSCTX_ALL = 0x17;

        public class DesktopChoice
        {
            public int Number { get; set; }
            public string Label { get; set; }
            // ComboBox в карточке показывает Content через ToString(): без этого
            // в поле было бы имя класса, а не «Не менять / Стол N».
            public override string ToString() { return Label ?? ""; }
        }

        // Названия столов из реестра Windows в порядке VirtualDesktopIDs (1..N).
        // Пустая строка, если имени нет; по устаревшим подключам вне Ids() не ходим.
        public static List<string> Names()
        {
            var result = new List<string>();
            List<Guid> ids = Ids();
            for (int i = 0; i < ids.Count; i++) result.Add("");
            if (ids.Count == 0) return result;
            try
            {
                using (RegistryKey root = Registry.CurrentUser.OpenSubKey(DesktopsKey + @"\Desktops"))
                {
                    if (root == null) return result;
                    for (int i = 0; i < ids.Count; i++)
                    {
                        using (RegistryKey sub = root.OpenSubKey(ids[i].ToString("B")))
                        {
                            if (sub == null) continue;
                            string name = sub.GetValue("Name") as string;
                            if (name != null) result[i] = name.Trim();
                        }
                    }
                }
            }
            catch (Exception ex) { Log.Write("virtual desktops names: " + ex.Message); }
            return result;
        }

        // Варианты для выпадающего списка: 0 = «Не менять», затем 1..N с именами из Windows.
        public static List<DesktopChoice> Choices()
        {
            var list = new List<DesktopChoice>();
            list.Add(new DesktopChoice { Number = 0, Label = Loc.T("Не менять") });
            List<Guid> ids = Ids();
            List<string> names = Names();
            for (int i = 0; i < ids.Count; i++)
            {
                string label = i < names.Count && !string.IsNullOrWhiteSpace(names[i])
                    ? names[i]
                    : Loc.T("Стол") + " " + (i + 1);
                list.Add(new DesktopChoice { Number = i + 1, Label = label });
            }
            return list;
        }

        // GUID столов в порядке Windows (1..N). Пусто, если ключа нет.
        public static List<Guid> Ids()
        {
            var result = new List<Guid>();
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(DesktopsKey))
                {
                    if (key == null) return result;
                    byte[] raw = key.GetValue(DesktopsValue) as byte[];
                    if (raw == null) return result;
                    for (int i = 0; i + 16 <= raw.Length; i += 16)
                    {
                        byte[] part = new byte[16];
                        Array.Copy(raw, i, part, 0, 16);
                        result.Add(new Guid(part));
                    }
                }
            }
            catch (Exception ex) { Log.Write("virtual desktops read: " + ex.Message); }
            return result;
        }

        public static Guid? IdOf(int number)
        {
            if (number <= 0) return null;
            List<Guid> ids = Ids();
            if (number > ids.Count) return null;
            return ids[number - 1];
        }

        // Окно принадлежит другому виртуальному столу (не текущему) и имеет
        // реальный GUID стола. Отсекает скрытые служебные окна с нулевым GUID.
        public static bool IsOnAnotherVirtualDesktop(IntPtr hwnd)
        {
            if (hwnd == IntPtr.Zero) return false;
            IntPtr ptr = IntPtr.Zero;
            object manager = null;
            try
            {
                Guid clsid = ClsidVirtualDesktopManager;
                Guid iid = IidVirtualDesktopManager;
                int hr = CoCreateInstance(ref clsid, IntPtr.Zero, CLSCTX_ALL, ref iid, out ptr);
                if (hr != 0 || ptr == IntPtr.Zero) return false;
                manager = Marshal.GetObjectForIUnknown(ptr);
                var vdm = (IVirtualDesktopManager)manager;
                int onCurrent = 1;
                hr = vdm.IsWindowOnCurrentVirtualDesktop(hwnd, out onCurrent);
                if (hr != 0 || onCurrent != 0) return false;
                Guid id;
                hr = vdm.GetWindowDesktopId(hwnd, out id);
                return hr == 0 && id != Guid.Empty;
            }
            catch (Exception ex) { Log.Write("virtual desktop check: " + ex.Message); return false; }
            finally
            {
                if (manager != null && Marshal.IsComObject(manager)) Marshal.ReleaseComObject(manager);
                if (ptr != IntPtr.Zero) Marshal.Release(ptr);
            }
        }

        // Перенос окна на стол number. 0 = не менять (true). false = стол не найден
        // или Windows не дала перенести окно.
        public static bool MoveToDesktop(IntPtr hwnd, int number)
        {
            if (number <= 0) return true;
            if (hwnd == IntPtr.Zero) return false;
            Guid? id = IdOf(number);
            if (!id.HasValue) { Log.Write("virtual desktop not found: " + number); return false; }

            IntPtr ptr = IntPtr.Zero;
            object manager = null;
            try
            {
                Guid guid = id.Value;
                if (MoveToDesktopInternal(hwnd, guid)) return true;

                Guid clsid = ClsidVirtualDesktopManager;
                Guid iid = IidVirtualDesktopManager;
                int hr = CoCreateInstance(ref clsid, IntPtr.Zero, CLSCTX_ALL, ref iid, out ptr);
                if (hr != 0 || ptr == IntPtr.Zero) { Log.Write("virtual desktop manager unavailable: " + hr); return false; }
                manager = Marshal.GetObjectForIUnknown(ptr);
                var vdm = (IVirtualDesktopManager)manager;
                hr = vdm.MoveWindowToDesktop(hwnd, ref guid);
                if (hr != 0)
                {
                    string hresult = "0x" + unchecked((uint)hr).ToString("X8");
                    string accessDenied = hr == unchecked((int)0x80070005) ? " E_ACCESSDENIED" : "";
                    Log.Write("virtual desktop move failed: number=" + number +
                        " id=" + guid + " hwnd=" + hwnd +
                        " hresult=" + hr + " (" + hresult + accessDenied + ")");
                    return false;
                }
                return true;
            }
            catch (Exception ex) { Log.Write("virtual desktop move: " + ex.Message); return false; }
            finally
            {
                if (manager != null && Marshal.IsComObject(manager)) Marshal.ReleaseComObject(manager);
                if (ptr != IntPtr.Zero) Marshal.Release(ptr);
            }
        }
    }
}
