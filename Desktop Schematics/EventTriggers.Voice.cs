using System;

namespace MonitorPresets
{
    // Голосовые команды приходят событийно через VoiceTriggerService,
    // поэтому опросный детектор всегда возвращает false.
    public static class VoiceTrigger
    {
        public static bool IsTrue(EventBinding b)
        {
            return false;
        }
    }
}
