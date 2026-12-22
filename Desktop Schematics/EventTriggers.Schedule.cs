using System;
using System.Text.RegularExpressions;

namespace MonitorPresets
{
    // Schedule detector: true when the current clock time matches one of the
    // configured HH:MM values in b.param. The caller handles transitions.
    public static class ScheduleTrigger
    {
        public static bool IsTrue(EventBinding b)
        {
            if (b == null || string.IsNullOrEmpty(b.param)) return false;

            DateTime now = DateTime.Now;
            string mode = string.IsNullOrEmpty(b.scheduleMode) ? "daily" : b.scheduleMode;
            if (mode == "weekly")
            {
                int today = (int)now.DayOfWeek;
                if (today == 0) today = 7;
                bool allowed = false;
                foreach (string part in (b.scheduleDays ?? "").Split(','))
                {
                    int day;
                    if (int.TryParse(part.Trim(), out day) && day == today) { allowed = true; break; }
                }
                if (!allowed) return false;
            }
            else if (mode == "once")
            {
                DateTime onceDate;
                if (!DateTime.TryParseExact(b.scheduleDate, "yyyy-MM-dd",
                        System.Globalization.CultureInfo.InvariantCulture,
                        System.Globalization.DateTimeStyles.None, out onceDate)) return false;
                if (onceDate.Date != now.Date) return false;
            }
            int currentHour = now.Hour;
            int currentMinute = now.Minute;
            foreach (string part in b.param.Split(','))
            {
                string s = part.Trim();
                Match m = Regex.Match(s, @"^(\d{1,2}):(\d{2})$");
                if (!m.Success) continue;
                int hour = int.Parse(m.Groups[1].Value);
                int minute = int.Parse(m.Groups[2].Value);
                if (hour > 23 || minute > 59) continue;
                if (hour == currentHour && minute == currentMinute) return true;
            }
            return false;
        }
    }
}
