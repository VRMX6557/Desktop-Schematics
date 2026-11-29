namespace MonitorPresets
{
    // Общее правило записи значений яркости и затемнения схемы:
    // глобальный gate разрешает запись, локальный переключатель выбирает монитор.
    public static class SchemeDisplayToggles
    {
        public static bool CanWrite(bool globalGate, bool localToggle)
        {
            return globalGate && localToggle;
        }

        public static int? WriteValue(bool globalGate, bool localToggle, int clampedValue)
        {
            if (!CanWrite(globalGate, localToggle)) return null;
            return clampedValue;
        }

        public static bool LocalFromSaved(int? savedValue)
        {
            return savedValue.HasValue;
        }
    }
}
