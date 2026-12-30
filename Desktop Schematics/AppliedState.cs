using System;
using System.Windows;

namespace MonitorPresets
{
    // Applied state of the current process: what was applied last (no disk writes).
    public static class AppliedState
    {
        static readonly object sync = new object();
        static string profile;
        static string scheme;
        static string icons;
        static string windows;
        static string lastKind;
        static string lastTargetName;
        static DateTime? lastAppliedAt;

        public static event Action Changed;

        public static string Profile { get { lock (sync) { return profile; } } }
        public static string Scheme { get { lock (sync) { return scheme; } } }
        public static string Icons { get { lock (sync) { return icons; } } }
        public static string Windows { get { lock (sync) { return windows; } } }
        public static string LastKind { get { lock (sync) { return lastKind; } } }
        public static string LastTargetName { get { lock (sync) { return lastTargetName; } } }
        public static DateTime? LastAppliedAt { get { lock (sync) { return lastAppliedAt; } } }

        static string Normalize(string name)
        {
            if (name == null) return null;
            string t = name.Trim();
            return t.Length == 0 ? null : t;
        }

        public static void SetProfile(string name)
        {
            lock (sync)
            {
                profile = Normalize(name);
                lastKind = "profile";
                lastTargetName = profile;
                lastAppliedAt = DateTime.Now;
            }
            RaiseChanged();
        }

        public static void SetScheme(string name)
        {
            lock (sync)
            {
                scheme = Normalize(name);
                lastKind = "scheme";
                lastTargetName = scheme;
                lastAppliedAt = DateTime.Now;
            }
            RaiseChanged();
        }

        public static void SetIcons(string name)
        {
            lock (sync)
            {
                icons = Normalize(name);
                lastAppliedAt = DateTime.Now;
            }
            RaiseChanged();
        }

        public static void SetWindows(string name)
        {
            lock (sync)
            {
                windows = Normalize(name);
                lastAppliedAt = DateTime.Now;
            }
            RaiseChanged();
        }

        // Обновляет только время последнего применения (без смены слотов и LastKind).
        public static void Touch()
        {
            lock (sync)
            {
                lastAppliedAt = DateTime.Now;
            }
            RaiseChanged();
        }

        // Атомарно фиксирует результат одного применения: одна блокировка, одно событие.
        public static void RecordApply(string profileName, string schemeName, string iconName, string windowName,
                                       bool hasProfile, bool hasScheme, bool hasIcons, bool hasWindows)
        {
            if (!hasProfile && !hasScheme && !hasIcons && !hasWindows) return;
            string pn = Normalize(profileName);
            string sn = Normalize(schemeName);
            string iname = Normalize(iconName);
            string wname = Normalize(windowName);
            lock (sync)
            {
                if (hasProfile) profile = pn;
                if (hasScheme) scheme = sn;
                if (hasIcons) icons = iname;
                if (hasWindows) windows = wname;
                lastAppliedAt = DateTime.Now;
                if (hasProfile && pn != null)
                {
                    lastKind = "profile";
                    lastTargetName = pn;
                }
                else if (hasScheme && sn != null)
                {
                    lastKind = "scheme";
                    lastTargetName = sn;
                }
            }
            RaiseChanged();
        }

        public static void Clear()
        {
            lock (sync)
            {
                profile = null;
                scheme = null;
                icons = null;
                windows = null;
                lastKind = null;
                lastTargetName = null;
                lastAppliedAt = null;
            }
            RaiseChanged();
        }

        public static bool IsApplied(string kind, string name)
        {
            string n = Normalize(name);
            if (n == null || string.IsNullOrEmpty(kind)) return false;
            string cur;
            lock (sync)
            {
                switch (kind)
                {
                    case "profile": cur = profile; break;
                    case "scheme": cur = scheme; break;
                    case "icons": cur = icons; break;
                    case "windows": cur = windows; break;
                    default: return false;
                }
            }
            if (cur == null) return false;
            return string.Equals(cur, n, StringComparison.OrdinalIgnoreCase);
        }

        static void RaiseChanged()
        {
            Action handler = Changed;
            if (handler == null) return;
            try
            {
                Application app = Application.Current;
                if (app != null && app.Dispatcher != null)
                {
                    if (app.Dispatcher.CheckAccess())
                    {
                        InvokeSafe(handler);
                    }
                    else
                    {
                        app.Dispatcher.BeginInvoke(new Action(delegate { InvokeSafe(handler); }));
                    }
                }
                else
                {
                    InvokeSafe(handler);
                }
            }
            catch (Exception ex) { Log.Write("applied state changed: " + ex.Message); }
        }

        static void InvokeSafe(Action handler)
        {
            if (handler == null) return;
            Delegate[] list = handler.GetInvocationList();
            for (int i = 0; i < list.Length; i++)
            {
                try
                {
                    ((Action)list[i])();
                }
                catch (Exception ex) { Log.Write("applied state handler: " + ex.Message); }
            }
        }
    }
}
