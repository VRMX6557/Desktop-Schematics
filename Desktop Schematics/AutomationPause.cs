using System;
using System.Windows.Threading;

namespace MonitorPresets
{
    // Этап 30: временная пауза автоматизации (события и горячие клавиши).
    // Ручное применение из окна и трея не блокируется. Пауза не сохраняется на диск.
    public static class AutomationPause
    {
        public static event Action Changed;
        static readonly object Sync = new object();
        static bool paused;
        static DateTime? until;
        static DispatcherTimer timer;

        public static bool IsPaused
        {
            get
            {
                CheckExpired();
                lock (Sync) return paused;
            }
        }

        public static DateTime? PausedUntil
        {
            get { CheckExpired(); lock (Sync) return paused ? until : null; }
        }

        public static void Pause(int minutes)
        {
            lock (Sync)
            {
                paused = true;
                until = minutes > 0 ? DateTime.Now.AddMinutes(minutes) : (DateTime?)null;
            }
            EnsureTimer();
            Log.Write("automation paused: " + (minutes > 0 ? minutes + " min" : "until resumed"));
            Raise();
        }

        public static void Resume()
        {
            bool was;
            lock (Sync) { was = paused; paused = false; until = null; }
            if (timer != null) { try { timer.Stop(); } catch (Exception ex) { Log.Write("pause timer stop: " + ex.Message); } }
            if (was) Log.Write("automation resumed");
            if (was) Raise();
        }

        public static string StatusText()
        {
            DateTime? u = PausedUntil;
            if (!IsPaused) return "";
            if (u.HasValue)
                return Loc.T("Автоматизация на паузе") + " · " + Loc.T("до") + " " + u.Value.ToString("HH:mm");
            return Loc.T("Автоматизация на паузе") + " · " + Loc.T("до снятия");
        }

        static void CheckExpired()
        {
            bool expired = false;
            lock (Sync)
            {
                if (paused && until.HasValue && DateTime.Now >= until.Value)
                {
                    paused = false;
                    until = null;
                    expired = true;
                }
            }
            if (expired)
            {
                Log.Write("automation pause expired");
                if (timer != null) { try { timer.Stop(); } catch (Exception ex) { Log.Write("pause timer stop: " + ex.Message); } }
                Raise();
            }
        }

        static void EnsureTimer()
        {
            if (timer != null)
            {
                timer.Start();
                return;
            }
            try
            {
                timer = new DispatcherTimer();
                timer.Interval = TimeSpan.FromSeconds(1);
                timer.Tick += delegate { CheckExpired(); };
                timer.Start();
            }
            catch (Exception ex) { Log.Write("pause timer error: " + ex.Message); }
        }

        static void Raise()
        {
            Action h = Changed;
            if (h == null) return;
            try { h(); }
            catch (Exception ex) { Log.Write("pause Changed error: " + ex.Message); }
        }
    }
}
