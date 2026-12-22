using System.Windows.Controls.Primitives;

namespace MonitorPresets
{
    // Глобальные ☀/☾ — разрешение записи, а не мастер-выключатель.
    // Они всегда доступны и синхронизируются с флагами сохранённой схемы.
    public static class SchemeGateSync
    {
        public static void Apply(Scheme s, ToggleButton brightness, ToggleButton dimming)
        {
            if (brightness != null)
            {
                brightness.IsEnabled = true;
                brightness.IsChecked = s == null || s.ApplyBrightness;
            }
            if (dimming != null)
            {
                dimming.IsEnabled = true;
                dimming.IsChecked = s == null || s.ApplyDimming;
            }
        }
    }
}
