using System;
using System.Collections.Generic;
using System.Globalization;
using System.Management;
using System.Runtime.InteropServices;

namespace MonitorPresets
{
    // Как приложение управляет яркостью конкретного монитора.
    public enum BrightnessKind
    {
        None,
        DdcCi,
        Wmi
    }

    public class BrightnessInfo
    {
        public BrightnessKind Kind = BrightnessKind.None;
        public int Current = -1;
    }

    // Реальная яркость монитора: DDC/CI через dxva2.dll, затем WMI.
    // Все внешние вызовы защищены: при отсутствии поддержки приложение продолжает работать.
    public static class DisplayService
    {
        [StructLayout(LayoutKind.Sequential)]
        struct Rect
        {
            public int Left, Top, Right, Bottom;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        struct MonitorInfoEx
        {
            public int cbSize;
            public Rect rcMonitor;
            public Rect rcWork;
            public int dwFlags;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
            public string DeviceName;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        struct PhysicalMonitor
        {
            public IntPtr hPhysicalMonitor;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
            public string szPhysicalMonitorDescription;
        }

        delegate bool MonitorEnumProc(IntPtr hMonitor, IntPtr hdcMonitor, ref Rect rect, IntPtr data);

        [DllImport("user32.dll")]
        static extern bool EnumDisplayMonitors(IntPtr hdc, IntPtr clip, MonitorEnumProc callback, IntPtr data);

        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        static extern bool GetMonitorInfo(IntPtr hMonitor, ref MonitorInfoEx info);

        [DllImport("dxva2.dll", SetLastError = true)]
        static extern bool GetNumberOfPhysicalMonitorsFromHMONITOR(IntPtr hMonitor, out uint count);

        [DllImport("dxva2.dll", SetLastError = true)]
        static extern bool GetPhysicalMonitorsFromHMONITOR(IntPtr hMonitor, uint count, [Out] PhysicalMonitor[] monitors);

        [DllImport("dxva2.dll", SetLastError = true)]
        static extern bool DestroyPhysicalMonitors(uint count, PhysicalMonitor[] monitors);

        [DllImport("dxva2.dll", SetLastError = true)]
        static extern bool GetMonitorCapabilities(IntPtr hMonitor, out uint capabilities, out uint colorTemperatures);

        [DllImport("dxva2.dll", SetLastError = true)]
        static extern bool GetMonitorBrightness(IntPtr hMonitor, out uint minimum, out uint current, out uint maximum);

        [DllImport("dxva2.dll", SetLastError = true)]
        static extern bool SetMonitorBrightness(IntPtr hMonitor, uint brightness);

        const uint MC_CAPS_BRIGHTNESS = 0x00000002;

        static readonly object sync = new object();
        static readonly Dictionary<string, BrightnessKind> kindCache = new Dictionary<string, BrightnessKind>();
        static readonly MonitorEnumProc enumProc = CollectMonitor;

        static IntPtr foundMonitor;
        static string wantedDevice;

        static bool CollectMonitor(IntPtr hMonitor, IntPtr hdcMonitor, ref Rect rect, IntPtr data)
        {
            try
            {
                var info = new MonitorInfoEx();
                info.cbSize = Marshal.SizeOf(typeof(MonitorInfoEx));
                if (!GetMonitorInfo(hMonitor, ref info)) return true;
                string device = Normalize(info.DeviceName);
                if (device.Length > 0 && string.Equals(device, wantedDevice, StringComparison.OrdinalIgnoreCase))
                {
                    foundMonitor = hMonitor;
                    return false;
                }
                return true;
            }
            catch { return true; }
        }

        static string Normalize(string value)
        {
            if (string.IsNullOrEmpty(value)) return "";
            string s = value.Trim().Replace("/", "\\");
            int slash = s.LastIndexOf('\\');
            if (slash >= 0 && slash < s.Length - 1) s = s.Substring(slash + 1);
            return s.Trim();
        }

        static string KeyOf(MonitorInfo info)
        {
            if (info == null) return "";
            if (!string.IsNullOrEmpty(info.MonitorId)) return info.MonitorId;
            if (!string.IsNullOrEmpty(info.Name)) return info.Name;
            return Normalize(info.ShortId);
        }

        static IntPtr FindPhysicalHandle(MonitorInfo info)
        {
            if (info == null) return IntPtr.Zero;
            foundMonitor = IntPtr.Zero;
            wantedDevice = Normalize(info.Name);
            if (wantedDevice.Length == 0) wantedDevice = Normalize(info.ShortId);
            try { EnumDisplayMonitors(IntPtr.Zero, IntPtr.Zero, enumProc, IntPtr.Zero); }
            catch { return IntPtr.Zero; }
            return foundMonitor;
        }

        // Дескриптор физического монитора живёт только внутри action:
        // DestroyPhysicalMonitors делает его недействительным, поэтому нельзя
        // закрывать его до вызова DDC/CI-функций.
        static T WithPhysicalMonitor<T>(MonitorInfo info, Func<IntPtr, T> action)
        {
            IntPtr hMonitor = FindPhysicalHandle(info);
            if (hMonitor == IntPtr.Zero) return default(T);
            uint count;
            if (!GetNumberOfPhysicalMonitorsFromHMONITOR(hMonitor, out count) || count == 0) return default(T);
            var items = new PhysicalMonitor[count];
            try
            {
                if (!GetPhysicalMonitorsFromHMONITOR(hMonitor, count, items)) return default(T);
                return action(items[0].hPhysicalMonitor);
            }
            catch
            {
                return default(T);
            }
            finally
            {
                try { DestroyPhysicalMonitors(count, items); }
                catch
                {
                    // Утечка дескриптора не влияет на работу приложения.
                }
            }
        }

        static bool DdcAvailable(IntPtr physical)
        {
            // Некоторые мониторы не сообщают MC_CAPS_BRIGHTNESS, но успешно
            // отвечают на запрос яркости — ориентируемся на сам запрос.
            uint min, current, max;
            return GetMonitorBrightness(physical, out min, out current, out max);
        }

        static int DdcGet(IntPtr physical)
        {
            uint min, cur, max;
            if (!GetMonitorBrightness(physical, out min, out cur, out max)) return -1;
            return (int)cur;
        }

        static bool DdcSet(IntPtr physical, int value)
        {
            return SetMonitorBrightness(physical, (uint)value);
        }

        // WMI называет встроенный экран по PNP-идентификатору, а Win32 —
        // по \\.\DISPLAYx. Поэтому сверяем и короткий ID (LGD061E), и имя устройства.
        static bool WmiNameMatches(string instanceName, MonitorInfo info)
        {
            string raw = instanceName ?? "";
            string shortId = info == null ? "" : Normalize(info.ShortId);
            string name = info == null ? "" : Normalize(info.Name);
            if (shortId.Length > 0 && raw.IndexOf(shortId, StringComparison.OrdinalIgnoreCase) >= 0) return true;
            if (name.Length > 0 && string.Equals(Normalize(raw), name, StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }

        static ManagementObject FindWmiInstance(string className, MonitorInfo info)
        {
            using (var searcher = new ManagementObjectSearcher("root\\wmi", "SELECT * FROM " + className))
            {
                foreach (ManagementObject obj in searcher.Get())
                {
                    try
                    {
                        string name = obj["InstanceName"] == null ? "" : obj["InstanceName"].ToString();
                        if (WmiNameMatches(name, info)) return obj;
                    }
                    catch
                    {
                        // Битый экземпляр WMI пропускаем.
                    }
                }
            }
            return null;
        }

        static int WmiGet(MonitorInfo info)
        {
            using (ManagementObject obj = FindWmiInstance("WmiMonitorBrightness", info))
            {
                if (obj == null) return -1;
                try
                {
                    object raw = obj["CurrentBrightness"];
                    return raw == null ? -1 : Convert.ToInt32(raw, CultureInfo.InvariantCulture);
                }
                catch { return -1; }
            }
        }

        static bool WmiSet(MonitorInfo info, int value)
        {
            using (ManagementObject obj = FindWmiInstance("WmiMonitorBrightnessMethods", info))
            {
                if (obj == null) return false;
                try
                {
                    object result = obj.InvokeMethod("WmiSetBrightness", new object[] { (uint)0, (byte)value });
                    return result == null || Convert.ToUInt32(result, CultureInfo.InvariantCulture) == 0;
                }
                catch { return false; }
            }
        }

        static BrightnessKind Detect(MonitorInfo info)
        {
            string key = KeyOf(info);
            lock (sync)
            {
                BrightnessKind cached;
                if (kindCache.TryGetValue(key, out cached)) return cached;

                BrightnessKind kind = BrightnessKind.None;
                if (WithPhysicalMonitor(info, delegate(IntPtr physical) { return DdcAvailable(physical); }))
                    kind = BrightnessKind.DdcCi;
                if (kind == BrightnessKind.None && WmiGet(info) >= 0) kind = BrightnessKind.Wmi;
                kindCache[key] = kind;
                return kind;
            }
        }

        // Для отрисовки достаточно типа поддержки; текущую яркость не запрашиваем.
        public static BrightnessKind GetBrightnessKind(MonitorInfo info)
        {
            if (info == null) return BrightnessKind.None;
            try { return Detect(info); }
            catch (Exception ex)
            {
                Log.Write("brightness kind read error: " + ex.Message);
                return BrightnessKind.None;
            }
        }

        public static BrightnessInfo GetBrightnessInfo(MonitorInfo info)
        {
            var result = new BrightnessInfo();
            if (info == null) return result;
            try
            {
                result.Kind = Detect(info);
                if (result.Kind == BrightnessKind.DdcCi)
                {
                    result.Current = WithPhysicalMonitor(info, delegate(IntPtr physical) { return DdcGet(physical); });
                    if (result.Current < 0) result.Kind = BrightnessKind.None;
                }
                if (result.Kind == BrightnessKind.Wmi) result.Current = WmiGet(info);
                if (result.Current < 0) result.Kind = BrightnessKind.None;
            }
            catch (Exception ex)
            {
                Log.Write("brightness read error: " + ex.Message);
                result.Kind = BrightnessKind.None;
                result.Current = -1;
            }
            return result;
        }

        public static int GetBrightness(MonitorInfo info)
        {
            return GetBrightnessInfo(info).Current;
        }

        public static bool SetBrightness(MonitorInfo info, int value)
        {
            if (info == null) return false;
            int clamped = Math.Max(0, Math.Min(100, value));
            try
            {
                BrightnessKind kind = Detect(info);
                if (kind == BrightnessKind.DdcCi)
                {
                    if (WithPhysicalMonitor(info, delegate(IntPtr physical) { return DdcSet(physical, clamped); })) return true;
                }
                if (kind == BrightnessKind.Wmi && WmiSet(info, clamped)) return true;
                Log.Write("brightness not applied: " + info.ShortId);
                return false;
            }
            catch (Exception ex)
            {
                Log.Write("brightness set error: " + ex.Message);
                return false;
            }
        }

        public static string KindText(BrightnessKind kind)
        {
            if (kind == BrightnessKind.DdcCi) return "DDC/CI";
            if (kind == BrightnessKind.Wmi) return "WMI";
            return "не поддерживается";
        }
    }
}
