using System;
namespace MonitorPresets
{
    public static class MonitorTrigger
    {
        public static bool IsTrue(EventBinding b)
        {
            if (b == null) return false;
            if (string.IsNullOrEmpty(b.param)) return false;
            try
            {
                foreach (MonitorInfo m in MonitorService.GetMonitors())
                {
                    if (m.Active && !m.Disconnected &&
                        string.Equals(m.ShortId, b.param, StringComparison.OrdinalIgnoreCase))
                        return true;
                }
            }
            catch (Exception ex) { Log.Write("monitor trigger probe error: " + ex.Message); }
            return false;
        }
    }
}
