using System;
using System.Runtime.InteropServices;

namespace MonitorPresets
{
    // ============================ Native display layer ============================
    // Win32 display API. P/Invoke lives only here and in MonitorService; no third-party
    // tools (No third-party tools). Reference:
    //   user32.dll ChangeDisplaySettingsExW / EnumDisplaySettingsExW / EnumDisplayDevicesW
    // C# 5, .NET Framework 4.8.
    internal static class DisplayNative
    {
        // ---- DEVMODE dmFields (DM_*) ----
        public const int DM_POSITION = 0x00000020;
        public const int DM_DISPLAYORIENTATION = 0x00000080;
        public const int DM_BITSPERPEL = 0x00040000;
        public const int DM_PELSWIDTH = 0x00080000;
        public const int DM_PELSHEIGHT = 0x00100000;
        public const int DM_DISPLAYFLAGS = 0x00200000;
        public const int DM_DISPLAYFREQUENCY = 0x00400000;
        public const int DM_DISPLAYFIXEDOUTPUT = 0x20000000;

        // ---- EnumDisplaySettingsEx modes ----
        public const int ENUM_CURRENT_SETTINGS = -1;
        public const int ENUM_REGISTRY_SETTINGS = -2;

        // ---- ChangeDisplaySettingsEx flags (CDS_*) ----
        public const uint CDS_UPDATEREGISTRY = 0x00000001;
        public const uint CDS_TEST = 0x00000002;
        public const uint CDS_FULLSCREEN = 0x00000004;
        public const uint CDS_GLOBAL = 0x00000008;
        public const uint CDS_SET_PRIMARY = 0x00000010;
        public const uint CDS_VIDEOPARAMETERS = 0x00000020;
        public const uint CDS_NORESET = 0x10000000;
        public const uint CDS_RESET_EX = 0x20000000;
        public const uint CDS_RESET = 0x40000000;

        // ---- ChangeDisplaySettingsEx result codes (DISP_CHANGE_*) ----
        public const int DISP_CHANGE_SUCCESSFUL = 0;
        public const int DISP_CHANGE_RESTART = 1;
        public const int DISP_CHANGE_FAILED = -1;
        public const int DISP_CHANGE_BADMODE = -2;
        public const int DISP_CHANGE_NOTUPDATED = -3;
        public const int DISP_CHANGE_BADFLAGS = -4;
        public const int DISP_CHANGE_BADPARAM = -5;
        public const int DISP_CHANGE_BADDUALVIEW = -6;

        // ---- DISPLAY_DEVICE StateFlags ----
        public const int DISPLAY_DEVICE_ACTIVE = 0x00000001;
        public const int DISPLAY_DEVICE_ATTACHED_TO_DESKTOP = 0x00000001;
        public const int DISPLAY_DEVICE_MULTI_DRIVER = 0x00000002;
        public const int DISPLAY_DEVICE_PRIMARY_DEVICE = 0x00000004;
        public const int DISPLAY_DEVICE_MIRRORING_DRIVER = 0x00000008;
        public const int DISPLAY_DEVICE_VGA_COMPATIBLE = 0x00000010;
        public const int DISPLAY_DEVICE_REMOVABLE = 0x00000020;
        public const int DISPLAY_DEVICE_DISCONNECT = 0x02000000;
        public const int DISPLAY_DEVICE_REMOTE = 0x04000000;
        public const int DISPLAY_DEVICE_MODESPRUNED = 0x08000000;

        // ---- DMDO_* orientation ----
        public const int DMDO_DEFAULT = 0;
        public const int DMDO_90 = 1;
        public const int DMDO_180 = 2;
        public const int DMDO_270 = 3;

        // ---- GetDpiForMonitor (shcore.dll, MONITOR_DPI_TYPE); read-only, never writes scale ----
        // Factual per-monitor Windows scaling. MDT_EFFECTIVE_DPI = 0: actual DPI including
        // applied resolution changes (ChangeDisplaySettingsEx) and user scaling.
        public const int MDT_EFFECTIVE_DPI = 0;
        public const int DPI_BASE = 96;             // 96 dpi == 100%
        public const int DPI_SCALE_FALLBACK = 100;  // error / missing shcore.dll / no hMonitor -> 100
        public const int S_OK = 0;

        // ---- monitor enumeration (hMonitor) ----
        public const uint MONITORINFOF_PRIMARY = 0x00000001;

        [StructLayout(LayoutKind.Sequential)]
        public struct RECT
        {
            public int Left, Top, Right, Bottom;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        public struct MONITORINFOEX
        {
            public int cbSize;
            public RECT rcMonitor;
            public RECT rcWork;
            public uint dwFlags;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string szDevice;
        }

        public delegate bool MonitorEnumProc(IntPtr hMonitor, IntPtr hdcMonitor, ref RECT lprcMonitor, IntPtr dwData);

        [DllImport("user32.dll")]
        internal static extern bool EnumDisplayMonitors(IntPtr hdc, IntPtr lprcClip, MonitorEnumProc lpfnEnum, IntPtr dwData);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        internal static extern bool GetMonitorInfo(IntPtr hMonitor, ref MONITORINFOEX lpmi);

        [DllImport("shcore.dll")]
        internal static extern int GetDpiForMonitor(IntPtr hMonitor, int dpiType, out uint dpiX, out uint dpiY);

        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        internal static extern bool EnumDisplayDevices(string device, int index, ref NativeDisplay.DISPLAY_DEVICE info, int flags);

        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        internal static extern bool EnumDisplaySettingsEx(string device, int mode, ref NativeDisplay.DEVMODE dm, int flags);

        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true, EntryPoint = "ChangeDisplaySettingsExW")]
        internal static extern int ChangeDisplaySettingsEx(string lpszDeviceName, ref NativeDisplay.DEVMODE lpDevMode, IntPtr hwnd, uint dwflags, IntPtr lParam);

        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true, EntryPoint = "ChangeDisplaySettingsExW")]
        internal static extern int ChangeDisplaySettingsEx(string lpszDeviceName, IntPtr lpDevMode, IntPtr hwnd, uint dwflags, IntPtr lParam);

        // ============================ helpers ============================

        public static int DevModeSize { get { return Marshal.SizeOf(typeof(NativeDisplay.DEVMODE)); } }
        public static int DisplayDeviceSize { get { return Marshal.SizeOf(typeof(NativeDisplay.DISPLAY_DEVICE)); } }

        // Read current settings; fall back to registry; then sane defaults. Never throws.
        public static NativeDisplay.DEVMODE ReadDevMode(string deviceName)
        {
            var dm = new NativeDisplay.DEVMODE();
            dm.dmSize = (short)DevModeSize;
            try
            {
                if (!EnumDisplaySettingsEx(deviceName, ENUM_CURRENT_SETTINGS, ref dm, 0))
                {
                    dm.dmSize = (short)DevModeSize;
                    if (!EnumDisplaySettingsEx(deviceName, ENUM_REGISTRY_SETTINGS, ref dm, 0))
                    {
                        dm = new NativeDisplay.DEVMODE();
                        dm.dmSize = (short)DevModeSize;
                    }
                }
            }
            catch (Exception ex) { Log.Write("ReadDevMode error: " + ex.Message); }
            return dm;
        }

        // Read last-known registry mode (used when enabling a detached display). Never throws.
        public static bool ReadRegistryDevMode(string deviceName, out NativeDisplay.DEVMODE dm)
        {
            dm = new NativeDisplay.DEVMODE();
            dm.dmSize = (short)DevModeSize;
            try { return EnumDisplaySettingsEx(deviceName, ENUM_REGISTRY_SETTINGS, ref dm, 0); }
            catch (Exception ex) { Log.Write("ReadRegistryDevMode error: " + ex.Message); return false; }
        }

        // Apply a change with CDS_NORESET accumulation semantics. Returns DISP_CHANGE_*.
        public static int ChangeDisplay(string deviceName, ref NativeDisplay.DEVMODE dm, uint flags)
        {
            try { return ChangeDisplaySettingsEx(deviceName, ref dm, IntPtr.Zero, flags, IntPtr.Zero); }
            catch (Exception ex) { Log.Write("ChangeDisplaySettingsEx error: " + ex.Message); return DISP_CHANGE_FAILED; }
        }

        // Validate without applying (CDS_TEST). Returns true if the mode would be accepted.
        public static bool TestDisplay(string deviceName, ref NativeDisplay.DEVMODE dm, uint flags)
        {
            try { return ChangeDisplaySettingsEx(deviceName, ref dm, IntPtr.Zero, flags | CDS_TEST, IntPtr.Zero) == DISP_CHANGE_SUCCESSFUL; }
            catch (Exception ex) { Log.Write("CDS_TEST error: " + ex.Message); return false; }
        }


        // ---- idle input (event triggers; P/Invoke only in native layer) ----
        [StructLayout(LayoutKind.Sequential)]
        public struct LASTINPUTINFO
        {
            public uint cbSize;
            public uint dwTime;
        }

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GetLastInputInfo(ref LASTINPUTINFO plii);

        // Commit all accumulated CDS_NORESET changes. deviceName == null -> all adapters.
        public static int ResetDisplays(string deviceName)
        {
            try { return ChangeDisplaySettingsEx(deviceName, IntPtr.Zero, IntPtr.Zero, CDS_RESET, IntPtr.Zero); }
            catch (Exception ex) { Log.Write("CDS_RESET error: " + ex.Message); return DISP_CHANGE_FAILED; }
        }

        public static bool IsSuccess(int dispChangeResult)
        {
            return dispChangeResult == DISP_CHANGE_SUCCESSFUL || dispChangeResult == DISP_CHANGE_RESTART;
        }

        // Factual per-monitor Windows scaling percent for hMonitor.
        // GetDpiForMonitor(shcore.dll, MDT_EFFECTIVE_DPI); percent = round(dpiX * 100 / 96).
        // Read-only. Any error / missing shcore.dll / null handle -> DPI_SCALE_FALLBACK (100). Never throws.
        public static int ReadDpiScalePercent(IntPtr hMonitor)
        {
            try
            {
                if (hMonitor == IntPtr.Zero) return DPI_SCALE_FALLBACK;
                uint dpiX, dpiY;
                int hr = GetDpiForMonitor(hMonitor, MDT_EFFECTIVE_DPI, out dpiX, out dpiY);
                if (hr != S_OK || dpiX == 0) return DPI_SCALE_FALLBACK;
                return (int)Math.Round(dpiX * 100.0 / DPI_BASE);
            }
            catch (DllNotFoundException) { return DPI_SCALE_FALLBACK; }      // shcore.dll недоступна
            catch (EntryPointNotFoundException) { return DPI_SCALE_FALLBACK; } // нет GetDpiForMonitor
            catch (Exception ex) { Log.Write("GetDpiForMonitor error: " + ex.Message); return DPI_SCALE_FALLBACK; }
        }

        // hMonitor for a device name (\\.\DISPLAYx); IntPtr.Zero if not found. Never throws.
        public static IntPtr FindMonitorHandle(string deviceName)
        {
            IntPtr found = IntPtr.Zero;
            try
            {
                if (string.IsNullOrEmpty(deviceName)) return found;
                DisplayNative.EnumDisplayMonitors(IntPtr.Zero, IntPtr.Zero,
                    delegate(IntPtr hMonitor, IntPtr hdcMonitor, ref RECT lprcMonitor, IntPtr dwData)
                    {
                        try
                        {
                            var info = new MONITORINFOEX();
                            info.cbSize = Marshal.SizeOf(typeof(MONITORINFOEX));
                            if (DisplayNative.GetMonitorInfo(hMonitor, ref info) &&
                                string.Equals(info.szDevice, deviceName, StringComparison.OrdinalIgnoreCase))
                            {
                                found = hMonitor;
                                return false; // stop enumeration
                            }
                        }
                        catch (Exception ex) { Log.Write("GetMonitorInfo error: " + ex.Message); }
                        return true;
                    }, IntPtr.Zero);
            }
            catch (Exception ex) { Log.Write("EnumDisplayMonitors error: " + ex.Message); }
            return found;
        }
    }
}
