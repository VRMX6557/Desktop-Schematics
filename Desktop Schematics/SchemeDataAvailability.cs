using System.Windows.Controls.Primitives;

namespace MonitorPresets
{
    // Переключатели данных доступны только тогда, когда в схеме есть соответствующие значения.
    static class SchemeDataAvailability
    {
        public static void Apply(ToggleButton toggle, bool hasData, bool savedFlag)
        {
            Apply(toggle, hasData, savedFlag, true);
        }

        public static void Apply(ToggleButton toggle, bool hasData, bool savedFlag, bool schemeEnabled)
        {
            if (toggle == null) return;
            toggle.IsEnabled = hasData && schemeEnabled;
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
