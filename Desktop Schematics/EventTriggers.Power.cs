using System;
using System.Windows.Forms;

namespace MonitorPresets
{
    public static class PowerTrigger
    {
        public static bool IsTrue(EventBinding b)
        {
            if (b == null || string.IsNullOrEmpty(b.param)) return false;

            PowerStatus ps = SystemInformation.PowerStatus;
            string p = b.param;

            if (p == "ac")
                return ps.PowerLineStatus == PowerLineStatus.Online;

            bool below;
            if (p.StartsWith("below:"))
            {
                below = true;
                p = p.Substring("below:".Length);
            }
            else if (p.StartsWith("above:"))
            {
                below = false;
                p = p.Substring("above:".Length);
            }
            else
                return false;

            int threshold;
            if (!int.TryParse(p, out threshold)) return false;
            if (threshold < 0 || threshold > 100) return false;

            // Below/above only make sense while running on battery.
            if (ps.PowerLineStatus != PowerLineStatus.Offline) return false;

            // BatteryLifePercent is a fraction in 0.0..1.0; 255 means unknown/no battery.
            float battery = ps.BatteryLifePercent;
            if (battery < 0f || battery > 1f) return false;

            float percent = battery * 100;
            return below ? percent < threshold : percent > threshold;
        }
    }
}
