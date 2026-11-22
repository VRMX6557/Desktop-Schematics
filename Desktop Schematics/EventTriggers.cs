using System;
namespace MonitorPresets
{
    public static class EventTriggers
    {
        public static bool IsTrue(EventBinding b)
        {
            if (b == null) return false;
            switch (b.type)
            {
                case "schedule": return ScheduleTrigger.IsTrue(b);
                case "idle": return IdleTrigger.IsTrue(b);
                case "power": return PowerTrigger.IsTrue(b);
                case "monitor": return MonitorTrigger.IsTrue(b);
                case "foreground": return ForegroundTrigger.IsTrue(b);
                case "process": return ProcessTrigger.IsTrue(b);
                case "voice": return VoiceTrigger.IsTrue(b);
                default: return false;
            }
        }
    }
}
