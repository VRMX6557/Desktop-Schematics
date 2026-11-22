using System;
using System.Collections.Generic;

namespace MonitorPresets
{
    // Общая логика привязки горячих клавиш и событий к профилю.
    // Старые записи работают в режиме «Отдельно» без изменений.
    public static class BindingProfiles
    {
        public static int CountProfiles()
        {
            return ProfileStore.Load().Count;
        }

        public static void Resolve(string profile, bool profileScheme, bool profileIcons, bool profileWindows,
                                   out string schemeName, out string iconsName, out string windowsName)
        {
            schemeName = ProfileStore.None;
            iconsName = ProfileStore.None;
            windowsName = ProfileStore.None;
            if (string.IsNullOrEmpty(profile) || profile == ProfileStore.None) return;
            ProfileBinding found = null;
            List<ProfileBinding> all = ProfileStore.Load();
            for (int i = 0; i < all.Count; i++)
                if (all[i].name == profile) { found = all[i]; break; }
            if (found == null) return;
            if (profileScheme) schemeName = ProfileStore.SchemeOf(found);
            if (profileIcons) iconsName = ProfileStore.IconsOf(found);
            if (profileWindows) windowsName = ProfileStore.WindowsOf(found);
            if (!profileScheme) schemeName = ProfileStore.None;
            if (!profileIcons) iconsName = ProfileStore.None;
            if (!profileWindows) windowsName = ProfileStore.None;
        }

        public static bool Validate(string profile, bool profileScheme, bool profileIcons, bool profileWindows,
                                    out string error)
        {
            if (string.IsNullOrEmpty(profile) || profile == ProfileStore.None)
            {
                error = Loc.T("Выберите профиль");
                return false;
            }
            bool scheme = profileScheme, icons = profileIcons, windows = profileWindows;
            if (!scheme && !icons && !windows)
            {
                error = Loc.T("Выберите хотя бы одну категорию профиля");
                return false;
            }
            List<ProfileBinding> all = ProfileStore.Load();
            bool exists = false;
            for (int i = 0; i < all.Count; i++)
                if (all[i].name == profile) { exists = true; break; }
            if (!exists)
            {
                error = Loc.T("Профиль не найден");
                return false;
            }
            string s, ic, w;
            Resolve(profile, profileScheme, profileIcons, profileWindows, out s, out ic, out w);
            if (s == ProfileStore.None && ic == ProfileStore.None && w == ProfileStore.None)
            {
                error = Loc.T("В профиле нет применённых категорий");
                return false;
            }
            error = null;
            return true;
        }

        public static string Description(string profile, bool profileScheme, bool profileIcons, bool profileWindows)
        {
            string s, ic, w;
            Resolve(profile, profileScheme, profileIcons, profileWindows, out s, out ic, out w);
            var parts = new List<string>();
            if (s != ProfileStore.None) parts.Add(NameMarks.SchemeName(s));
            if (ic != ProfileStore.None) parts.Add(NameMarks.IconName(ic));
            if (w != ProfileStore.None) parts.Add(NameMarks.WindowName(w));
            string result = NameMarks.ProfileName(profile);
            if (parts.Count > 0) result += "  ·  " + string.Join("  ·  ", parts.ToArray());
            return result;
        }
    }
}
