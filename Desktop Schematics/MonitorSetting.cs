using System;

namespace MonitorPresets
{
    // ============================ MonitorSetting ============================
    // One desired monitor mode, translated to a native DEVMODE for
    // ChangeDisplaySettingsEx. Replaces a single external /SetMonitors call
    // group. C# 5, .NET Framework 4.8.
    public class MonitorSetting
    {
        public string Name = "";        // adapter name \\.\DISPLAYx
        public string MonitorId = "";   // MONITOR\XXXX\{...}\NNNN
        public string ShortId = "";     // XXXX
        public int PositionX, PositionY;
        public int Width, Height;
        public int Freq = 60;           // Hz; 0 = keep current
        public int OrientIndex;         // 0..3 (DMDO_*)
        public int BitsPerPixel = 32;   // 32bpp
        public int DisplayFlags;        // dmDisplayFlags
        public bool Primary;
        public bool Enabled = true;

        // Build a native-ready setting; orientation 1/3 swap W/H (rotation swap).
        public static MonitorSetting FromCfg(CfgMonitor cm)
        {
            if (cm == null) return null;
            var s = new MonitorSetting();
            s.Name = cm.Name ?? "";
            s.MonitorId = cm.MonitorId ?? "";
            s.ShortId = cm.ShortId ?? "";
            s.PositionX = cm.PosX;
            s.PositionY = cm.PosY;
            s.Width = cm.Width;
            s.Height = cm.Height;
            s.Freq = cm.Freq;
            s.OrientIndex = Math.Max(0, Math.Min(3, cm.OrientIndex));
            s.BitsPerPixel = 32;   // .cfg own/NirSoft 32bpp; default
            s.DisplayFlags = 0;    // .cfg DisplayFlags=0
            s.Primary = cm.Primary;
            s.Enabled = cm.Enabled;
            return s;
        }
    }
}
