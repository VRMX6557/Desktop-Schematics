using System.Windows.Controls.Primitives;

namespace MonitorPresets
{
    // Переключатели данных доступны только тогда, когда в схеме есть соответствующие значения.
    static class SchemeDataAvailability
    {
        public static void Apply(ToggleButton toggle, bool hasData, bool savedFlag)
        {
            if (toggle == null) return;
            toggle.IsEnabled = hasData;
            toggle.IsChecked = hasData && savedFlag;
        }

        public static void ApplyForScheme(Scheme s, ToggleButton brightness, ToggleButton dimming)
        {
            if (s == null)
            {
                Apply(brightness, false, true);
                Apply(dimming, false, true);
                return;
            }
            Apply(brightness, s.HasBrightnessData, s.ApplyBrightness);
            Apply(dimming, s.HasDimmingData, s.ApplyDimming);
        }
    }
}
