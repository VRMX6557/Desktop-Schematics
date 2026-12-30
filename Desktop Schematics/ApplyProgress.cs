using System;

namespace MonitorPresets
{
    // Этап 31: видимый индикатор «Применяю…» на время операции Apply.
    public static class ApplyProgress
    {
        public static event Action Changed;
        static bool active;
        static string label = "";

        public static bool IsActive { get { return active; } }
        public static string Label { get { return label ?? ""; } }

        public static void Begin(string text)
        {
            active = true;
            label = text ?? "";
            Raise();
        }

        public static void SetLabel(string text)
        {
            if (!active) return;
            string next = text ?? "";
            if (label == next) return;
            label = next;
            Raise();
        }

        public static void End()
        {
            if (!active && string.IsNullOrEmpty(label)) return;
            active = false;
            label = "";
            Raise();
        }

        static void Raise()
        {
            Action h = Changed;
            if (h == null) return;
            try { h(); }
            catch (Exception ex) { Log.Write("apply progress Changed error: " + ex.Message); }
        }
    }
}
