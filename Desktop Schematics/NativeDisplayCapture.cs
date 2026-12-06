using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace MonitorPresets
{
    // ============================ NativeDisplayCapture ============================
    // Native monitor enumeration via EnumDisplayDevices + EnumDisplaySettingsEx.
    // Replaces external stab capture. Keeps the MonitorInfo contract. No third-party
    // tools. C# 5, .NET Framework 4.8.
    internal static class NativeDisplayCapture
    {
        // Snapshot all adapters known to Windows, including disabled-but-connected
        // ones, as MonitorInfo. Disconnected filtering is applied by the caller.
        public static List<MonitorInfo> CaptureMonitors()
        {
            var list = new List<MonitorInfo>();
            int ddSize = Marshal.SizeOf(typeof(NativeDisplay.DISPLAY_DEVICE));
            int dmSize = (short)Marshal.SizeOf(typeof(NativeDisplay.DEVMODE));

            // hMonitor per device name (\\.\DISPLAYx) for GetDpiForMonitor; hMonitor is read
            // only and used to query factual per-monitor Windows scale, never to change it.
            var hMonitors = new Dictionary<string, IntPtr>(StringComparer.OrdinalIgnoreCase);
            try
            {
                DisplayNative.EnumDisplayMonitors(IntPtr.Zero, IntPtr.Zero,
                    delegate(IntPtr hMonitor, IntPtr hdcMonitor, ref DisplayNative.RECT lprcMonitor, IntPtr dwData)
                    {
                        try
                        {
                            var info = new DisplayNative.MONITORINFOEX();
                            info.cbSize = Marshal.SizeOf(typeof(DisplayNative.MONITORINFOEX));
                            if (DisplayNative.GetMonitorInfo(hMonitor, ref info) &&
                                !string.IsNullOrEmpty(info.szDevice))
                                hMonitors[info.szDevice] = hMonitor;
                        }
                        catch (Exception ex) { Log.Write("GetMonitorInfo error: " + ex.Message); }
                        return true;
                    }, IntPtr.Zero);
            }
            catch (Exception ex) { Log.Write("EnumDisplayMonitors error: " + ex.Message); }

            for (int i = 0; i < 16; i++)
            {
                NativeDisplay.DISPLAY_DEVICE dd = new NativeDisplay.DISPLAY_DEVICE();
                dd.cb = ddSize;
                if (!DisplayNative.EnumDisplayDevices(null, i, ref dd, 0)) break;
                string deviceName = dd.DeviceName ?? "";
                if (deviceName.Length == 0) continue;

                bool attached = (dd.StateFlags & DisplayNative.DISPLAY_DEVICE_ATTACHED_TO_DESKTOP) != 0;
                bool active = (dd.StateFlags & DisplayNative.DISPLAY_DEVICE_ACTIVE) != 0;
                bool primary = (dd.StateFlags & DisplayNative.DISPLAY_DEVICE_PRIMARY_DEVICE) != 0;

                // Child monitor device: hardware id, friendly name.
                string monitorId = "";
                string monitorName = "";
                bool monitorPresent = false;
                NativeDisplay.DISPLAY_DEVICE child = new NativeDisplay.DISPLAY_DEVICE();
                child.cb = ddSize;
                if (DisplayNative.EnumDisplayDevices(deviceName, 0, ref child, 0))
                {
                    monitorId = child.DeviceID ?? "";
                    monitorName = child.DeviceString ?? "";
                    monitorPresent = !string.IsNullOrEmpty(monitorId);
                    if (string.IsNullOrEmpty(monitorName)) monitorName = child.DeviceString ?? "";
                }

                // Only adapters attached to the desktop produce displays.
                if (!attached) continue;

                NativeDisplay.DEVMODE dm = new NativeDisplay.DEVMODE();
                dm.dmSize = (short)dmSize;
                bool haveCurrent = DisplayNative.EnumDisplaySettingsEx(deviceName, DisplayNative.ENUM_CURRENT_SETTINGS, ref dm, 0);
                if (!haveCurrent)
                {
                    // Disabled-but-connected: fall back to last known registry mode.
                    NativeDisplay.DEVMODE reg = new NativeDisplay.DEVMODE();
                    reg.dmSize = (short)dmSize;
                    if (DisplayNative.EnumDisplaySettingsEx(deviceName, DisplayNative.ENUM_REGISTRY_SETTINGS, ref reg, 0))
                        dm = reg;
                }

                var mi = new MonitorInfo();
                mi.Name = deviceName;
                mi.MonitorId = monitorId;
                mi.ShortId = ShortIdOf(monitorId);
                mi.MonitorName = monitorName;
                mi.Serial = SerialOf(deviceName, monitorId);
                mi.Active = active && haveCurrent;
                mi.Disconnected = !monitorPresent && !active;
                mi.Primary = primary;

                // Factual per-monitor Windows scale (GetDpiForMonitor, MDT_EFFECTIVE_DPI);
                // hMonitor from EnumDisplayMonitors above; fallback 100 on any error. Read-only.
                IntPtr hMonitor;
                if (!hMonitors.TryGetValue(deviceName, out hMonitor)) hMonitor = IntPtr.Zero;
                mi.DpiScale = DisplayNative.ReadDpiScalePercent(hMonitor);

                int width = dm.dmPelsWidth;
                int height = dm.dmPelsHeight;
                int orient = dm.dmDisplayOrientation;
                if (haveCurrent || width > 0)
                {
                    mi.Width = width;
                    mi.Height = height;
                    mi.PosX = dm.dmPositionX;
                    mi.PosY = dm.dmPositionY;
                    mi.Freq = dm.dmDisplayFrequency;
                    mi.OrientationText = OrientationText(orient);
                    mi.ResolutionText = width + " X " + height;
                    mi.PositionText = dm.dmPositionX + ", " + dm.dmPositionY;
                    mi.FrequencyText = dm.dmDisplayFrequency.ToString();
                }
                list.Add(mi);
            }
            return list;
        }

        // Factual per-monitor Windows scale percent for a device name (\\.\DISPLAYx).
        // hMonitor via EnumDisplayMonitors + GetMonitorInfo; GetDpiForMonitor read-only;
        // fallback 100 on error / not found. Used to re-read scale on re-render. Never throws.
        public static int DpiScaleForDevice(string deviceName)
        {
            return DisplayNative.ReadDpiScalePercent(DisplayNative.FindMonitorHandle(deviceName));
        }

        internal static string ShortIdOf(string monitorId)
        {
            if (string.IsNullOrEmpty(monitorId)) return "";
            string[] parts = monitorId.Split('\\');
            if (parts.Length >= 2 && parts[1].Length > 0) return parts[1];
            return "";
        }

        internal static string OrientationText(int orient)
        {
            if (orient == DisplayNative.DMDO_90) return "90 Degrees";
            if (orient == DisplayNative.DMDO_180) return "180 Degrees";
            if (orient == DisplayNative.DMDO_270) return "270 Degrees";
            return "Default";
        }

        // Best-effort EDID serial from registry; not used for matching. Never throws.
        static string SerialOf(string deviceName, string monitorId)
        {
            try
            {
                if (string.IsNullOrEmpty(monitorId)) return "";
                string[] parts = monitorId.Split('\\');
                if (parts.Length < 3) return "";
                string root = "SYSTEM\\CurrentControlSet\\Enum\\" + parts[0] + "\\" + parts[1];
                using (Microsoft.Win32.RegistryKey k = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(root))
                {
                    if (k == null) return "";
                    foreach (string sub in k.GetSubKeyNames())
                    {
                        using (Microsoft.Win32.RegistryKey pk = k.OpenSubKey(sub + "\\Device Parameters"))
                        {
                            if (pk == null) continue;
                            byte[] edid = pk.GetValue("EDID") as byte[];
                            string serial = EdidSerial(edid);
                            if (!string.IsNullOrEmpty(serial)) return serial;
                        }
                    }
                }
            }
            catch (Exception ex) { Log.Write("serial read error: " + ex.Message); }
            return "";
        }

        // EDID serial number string descriptor (0xFF) if present.
        static string EdidSerial(byte[] edid)
        {
            try
            {
                if (edid == null || edid.Length < 128) return "";
                for (int block = 54; block <= 108; block += 18)
                {
                    if (edid[block] == 0 && edid[block + 1] == 0 && edid[block + 2] == 0 && edid[block + 3] == 0xFF)
                    {
                        int start = block + 5;
                        int end = start;
                        while (end < block + 18 && edid[end] != 0x0A && edid[end] != 0x00) end++;
                        byte[] raw = new byte[end - start];
                        Array.Copy(edid, start, raw, 0, raw.Length);
                        string s = System.Text.Encoding.ASCII.GetString(raw).Trim();
                        if (s.Length > 0) return s;
                    }
                }
            }
            catch (Exception ex) { Log.Write("edid parse error: " + ex.Message); }
            return "";
        }
    }
}
