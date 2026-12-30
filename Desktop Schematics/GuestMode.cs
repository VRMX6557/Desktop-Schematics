using System;
using System.Windows.Threading;

namespace MonitorPresets
{
    // Этап 68: гостевой режим с автооткатом.
    // Перед применением профиля/схемы сохраняется снимок Undo, который
    // восстанавливается по таймеру, при выходе из системы или вручную.
    public static class GuestMode
    {
        public static event Action Changed;
        static readonly object Sync = new object();
        static bool active;
        static string guestName = "";
        static string guestKind = "";
        static DateTime? until;
        static UndoCapture capture;
        static DispatcherTimer timer;
        static bool sessionHooked;

        public static bool IsActive
        {
            get
            {
                bool expired = false;
                lock (Sync)
                {
                    if (active && until.HasValue && DateTime.Now >= until.Value)
                        expired = true;
                }
                if (expired)
                {
                    Log.Write("guest mode expired");
                    ReturnNow();
                }
                lock (Sync) return active;
            }
        }

        public static string Name
        {
            get { lock (Sync) return active ? guestName : ""; }
        }

        public static string Kind
        {
            get { lock (Sync) return active ? guestKind : ""; }
        }

        public static DateTime? Until
        {
            get { lock (Sync) return active ? until : null; }
        }

        public static bool StartProfile(string name, int minutes, Func<bool> apply)
        {
            return Start("profile", name, minutes, true, true, true, apply);
        }

        public static bool StartScheme(string name, int minutes, Func<bool> apply)
        {
            return Start("scheme", name, minutes, true, false, false, apply);
        }

        static bool Start(string kind, string name, int minutes,
                          bool captureMonitors, bool captureIcons, bool captureWindows,
                          Func<bool> apply)
        {
            if (string.IsNullOrEmpty(name) || apply == null) return false;
            if (IsActive) ReturnNow();
            UndoCapture cap = UndoStore.Capture(Loc.T("Гостевой режим") + ": " + name,
                captureMonitors, captureIcons, captureWindows);
            bool applied = false;
            try { applied = apply(); }
            catch (Exception ex) { Log.Write("guest apply error: " + ex); }
            if (!applied)
            {
                Log.Write("guest mode not started: apply failed for " + name);
                return false;
            }
            lock (Sync)
            {
                active = true;
                guestName = name;
                guestKind = kind;
                until = minutes > 0 ? (DateTime?)DateTime.Now.AddMinutes(minutes) : null;
                capture = cap;
            }
            HookSession();
            EnsureTimer();
            Log.Write("guest mode started: " + kind + " '" + name + "' " +
                (minutes > 0 ? minutes + " min" : "until sign-out"));
            Raise();
            return true;
        }

        public static string StatusText()
        {
            string name;
            DateTime? u;
            lock (Sync)
            {
                if (!active) return "";
                name = guestName;
                u = until;
            }
            string when;
            if (u.HasValue)
            {
                TimeSpan left = u.Value - DateTime.Now;
                if (left.TotalSeconds < 0) left = TimeSpan.Zero;
                int totalMinutes = (int)left.TotalMinutes;
                when = totalMinutes.ToString("00") + ":" + left.Seconds.ToString("00");
            }
            else when = Loc.T("до выхода из системы");
            return Loc.T("Гостевой режим: ") + name + " · " + when;
        }

        public static void ReturnNow()
        {
            UndoCapture cap;
            string name;
            lock (Sync)
            {
                if (!active) return;
                cap = capture;
                name = guestName;
                active = false;
                guestName = "";
                guestKind = "";
                until = null;
                capture = null;
            }
            StopTimer();
            UnhookSession();
            Log.Write("guest mode ended: " + name);
            bool locked = false;
            try
            {
                locked = App.TryBeginApply("guest");
                if (!locked) Log.Write("guest restore proceeding while apply busy");
                UndoStore.RestoreCapture(cap);
                Log.Write("guest restore done: " + name);
            }
            catch (Exception ex) { Log.Write("guest restore error: " + ex); }
            finally
            {
                if (locked)
                {
                    try { App.EndApply(); }
                    catch (Exception ex) { Log.Write("guest EndApply error: " + ex.Message); }
                }
            }
            Raise();
        }

        static void Tick()
        {
            bool expired = false;
            bool timed = false;
            lock (Sync)
            {
                if (active && until.HasValue)
                {
                    timed = true;
                    if (DateTime.Now >= until.Value) expired = true;
                }
            }
            if (expired)
            {
                Log.Write("guest mode expired");
                ReturnNow();
            }
            else if (timed) Raise();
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
                timer.Tick += delegate { Tick(); };
                timer.Start();
            }
            catch (Exception ex) { Log.Write("guest timer error: " + ex.Message); }
        }

        static void StopTimer()
        {
            if (timer == null) return;
            try { timer.Stop(); }
            catch (Exception ex) { Log.Write("guest timer stop: " + ex.Message); }
        }

        static void HookSession()
        {
            if (sessionHooked) return;
            try
            {
                Microsoft.Win32.SystemEvents.SessionEnding += SessionEnding;
                sessionHooked = true;
            }
            catch (Exception ex) { Log.Write("guest session hook error: " + ex.Message); }
        }

        static void UnhookSession()
        {
            if (!sessionHooked) return;
            sessionHooked = false;
            try { Microsoft.Win32.SystemEvents.SessionEnding -= SessionEnding; }
            catch (Exception ex) { Log.Write("guest session unhook error: " + ex.Message); }
        }

        static void SessionEnding(object sender, Microsoft.Win32.SessionEndingEventArgs e)
        {
            Log.Write("guest mode: session ending");
            ReturnNow();
        }

        static void Raise()
        {
            Action h = Changed;
            if (h == null) return;
            try { h(); }
            catch (Exception ex) { Log.Write("guest Changed error: " + ex.Message); }
        }
    }
}
