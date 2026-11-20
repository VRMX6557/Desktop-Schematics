using System;
using System.Runtime.InteropServices;

namespace MonitorPresets
{
    // Простой: время без ввода пользователя >= порога (минуты).
    public static class IdleTrigger
    {
        [StructLayout(LayoutKind.Sequential)]
        private struct LASTINPUTINFO
        {
            public uint cbSize;
            public uint dwTime;
        }

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetLastInputInfo(ref LASTINPUTINFO plii);

        public static bool IsTrue(EventBinding b)
        {
            if (b == null) return false;

            int minutes;
            if (!int.TryParse(b.param, out minutes)) return false;
            if (minutes < 1 || minutes > 1440) return false;

            LASTINPUTINFO info = new LASTINPUTINFO();
            info.cbSize = (uint)Marshal.SizeOf(typeof(LASTINPUTINFO));
            if (!GetLastInputInfo(ref info)) return false;

            // Разность в unchecked: оба счётчика 32-битные и переполняются через ~49.7 суток.
            int idleMs = unchecked(Environment.TickCount - (int)info.dwTime);
            return idleMs >= minutes * 60000;
        }
    }
}
