using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace MonitorPresets
{
    // Этап 127: виртуальные рабочие столы Windows.
    // Список столов читается из реестра (порядок = номера 1..N), перенос окна
    // выполняет документированный IVirtualDesktopManager.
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

        // Варианты для выпадающего списка: 0 = «Не менять», затем 1..N.
        public static List<DesktopChoice> Choices()
        {
            var list = new List<DesktopChoice>();
            list.Add(new DesktopChoice { Number = 0, Label = Loc.T("Не менять") });
            List<Guid> ids = Ids();
            for (int i = 0; i < ids.Count; i++)
                list.Add(new DesktopChoice { Number = i + 1, Label = Loc.T("Стол") + " " + (i + 1) });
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
                Guid clsid = ClsidVirtualDesktopManager;
                Guid iid = IidVirtualDesktopManager;
                int hr = CoCreateInstance(ref clsid, IntPtr.Zero, CLSCTX_ALL, ref iid, out ptr);
                if (hr != 0 || ptr == IntPtr.Zero) { Log.Write("virtual desktop manager unavailable: " + hr); return false; }
                manager = Marshal.GetObjectForIUnknown(ptr);
                var vdm = (IVirtualDesktopManager)manager;
                Guid guid = id.Value;
                hr = vdm.MoveWindowToDesktop(hwnd, ref guid);
                if (hr != 0) { Log.Write("virtual desktop move failed: " + hr); return false; }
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
