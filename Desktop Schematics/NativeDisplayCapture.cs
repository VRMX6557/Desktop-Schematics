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
            // One physical monitor must yield one card. EnumDisplayDevices can expose the
            // same MonitorId on several \\.\DISPLAYx adapters, so dedup while enumerating.
            var index = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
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
                    // DeviceID is the hardware identity; DeviceString is only a friendly
                    // display name, never EDID/identity data.
                    monitorId = child.DeviceID ?? "";
                    monitorName = child.DeviceString ?? "";
                    monitorPresent = !string.IsNullOrEmpty(monitorId) &&
                        ((child.StateFlags & DisplayNative.DISPLAY_DEVICE_DISCONNECT) == 0);
                }

                // Keep disabled-but-connected adapters; drop only non-connected ones.
                if (!attached && !monitorPresent) continue;
                if ((dd.StateFlags & DisplayNative.DISPLAY_DEVICE_DISCONNECT) != 0) continue;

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
                mi.Primary = primary && active;

                // Factual per-monitor Windows scale (GetDpiForMonitor, MDT_EFFECTIVE_DPI);
                // hMonitor from EnumDisplayMonitors above; fallback 100 on any error. Read-only.
                IntPtr hMonitor;
                if (!hMonitors.TryGetValue(deviceName, out hMonitor)) hMonitor = IntPtr.Zero;
                mi.DpiScale = DisplayNative.ReadDpiScalePercent(hMonitor);

                int width = dm.dmPelsWidth;
                int height = dm.dmPelsHeight;
                int orient = dm.dmDisplayOrientation;
                // CH-02/CH-04: no fake 0x0 / no fake 0,0. Real current or registry
                // positive mode => HasMode; real DM_POSITION => HasPosition (zero
                // coordinates alone are not treated as unknown nor invented).
                bool haveMode = (haveCurrent || width > 0) && width > 0 && height > 0;
                mi.HasMode = haveMode;
                if (haveCurrent || width > 0)
                {
                    mi.Width = width;
                    mi.Height = height;
                    mi.PosX = dm.dmPositionX;
                    mi.PosY = dm.dmPositionY;
                    mi.Freq = dm.dmDisplayFrequency;
                    mi.OrientationText = OrientationText(orient);
                }
                // real DM_POSITION bit => position known; no invented 0,0.
                bool havePos = (dm.dmFields & DisplayNative.DM_POSITION) != 0;
                mi.HasPosition = havePos;
                // Facts only: no fake 0x0 text, no invented frequency 60.
                mi.ResolutionText = haveMode ? (width + " X " + height) : "\u2014";
                mi.PositionText = havePos ? (dm.dmPositionX + ", " + dm.dmPositionY) : "\u2014";
                mi.FrequencyText = mi.Freq > 0 ? mi.Freq.ToString() : "\u2014";
                // CH-01: one MonitorInfo per physical monitor; prefer active + valid
                // mode + connected; keep disabled-but-connected; drop disconnected.
                AddMonitor(list, mi);
            }
            return DedupMonitor(list);
        }

        // CH-01 native final dedup: one MonitorInfo per physical monitor.
        // Key OrdinalIgnoreCase MonitorId->ShortId->Name; prefer active+valid+connected;
        // keep disabled-but-connected; drop disconnected.
        public static List<MonitorInfo> DedupMonitor(IEnumerable<MonitorInfo> input)
        {
            var result = new List<MonitorInfo>();
            if (input == null) return result;
            var seen = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (MonitorInfo mi in input)
            {
                if (mi == null) continue;
                if (mi.Disconnected) continue;
                string key = MonitorKey(mi);
                int idx;
                if (seen.TryGetValue(key, out idx)) result[idx] = PreferMonitor(result[idx], mi);
                else { seen[key] = result.Count; result.Add(mi); }
            }
            return result;
        }

        // CH-01: physical-monitor key. OrdinalIgnoreCase. MonitorId if non-empty;
        // else ShortId; else Name. No invented identity; empty allowed (never
        // match a real monitor against another empty key silently... empty keys
        // still dedup identical blank entries, never against a non-empty key).
        public static string MonitorKey(string monitorId, string shortId, string name)
        {
            if (!string.IsNullOrEmpty(monitorId)) return monitorId;
            if (!string.IsNullOrEmpty(shortId)) return shortId;
            return name ?? "";
        }

        public static string MonitorKey(MonitorInfo mi)
        {
            if (mi == null) return "";
            return MonitorKey(mi.MonitorId, mi.ShortId, mi.Name);
        }

        // CH-01: add with dedup. Same key (OrdinalIgnoreCase) => keep PreferMonitor.
        // Disconnected entries are never added.
        public static void AddMonitor(List<MonitorInfo> list, MonitorInfo mi)
        {
            if (list == null || mi == null) return;
            if (mi.Disconnected) return;
            string key = MonitorKey(mi);
            for (int i = 0; i < list.Count; i++)
            {
                if (string.Equals(MonitorKey(list[i]), key, StringComparison.OrdinalIgnoreCase))
                {
                    list[i] = PreferMonitor(list[i], mi);
                    return;
                }
            }
            list.Add(mi);
        }

        // CH-01: choose which duplicate to keep. Prefer connected, active,
        // valid real mode, real position; disabled-but-connected is kept; never
        // prefer disconnected. No invented identity/mode/position.
        public static MonitorInfo PreferMonitor(MonitorInfo a, MonitorInfo b)
        {
            if (a == null) return b;
            if (b == null) return a;
            // never prefer disconnected
            if (a.Disconnected && !b.Disconnected) return b;
            if (b.Disconnected && !a.Disconnected) return a;
            // prefer active
            if (a.Active != b.Active) return a.Active ? a : b;
            // prefer valid real mode
            bool am = a.HasMode && a.Width > 0 && a.Height > 0;
            bool bm = b.HasMode && b.Width > 0 && b.Height > 0;
            if (am != bm) return am ? a : b;
            // prefer real position
            if (a.HasPosition != b.HasPosition) return a.HasPosition ? a : b;
            // prefer a known frequency
            if ((a.Freq > 0) != (b.Freq > 0)) return a.Freq > 0 ? a : b;
            return a;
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
