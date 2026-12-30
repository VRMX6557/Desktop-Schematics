using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;

namespace MonitorPresets
{
    // Профиль объединяет три сущности: схему мониторов, раскладку значков и
    // раскладку окон. Имена хранятся без меток: метки добавляются только в UI.
    public class ProfileBinding
    {
        public string name { get; set; }
        public string scheme { get; set; }
        public string icons { get; set; }
        public string windows { get; set; }
        public bool applyScheme { get; set; }
        public bool applyIcons { get; set; }
        public bool applyWindows { get; set; }
        // null означает совместимость со старыми профилями: применять оба значения.
        // Поля, а не свойства: JavaScriptSerializer ищет свойства без учёта регистра,
        // и пары applyBrightness/ApplyBrightness давали AmbiguousMatchException.
        public bool? applyBrightness;
        public bool? applyDimming;
        // null = старый профиль: раскладка следовала applyScheme (как раньше).
        public bool? applyLayout;

        [System.Web.Script.Serialization.ScriptIgnore]
        public bool ApplyBrightness { get { return !applyBrightness.HasValue || applyBrightness.Value; } }

        [System.Web.Script.Serialization.ScriptIgnore]
        public bool ApplyDimming { get { return !applyDimming.HasValue || applyDimming.Value; } }

        [System.Web.Script.Serialization.ScriptIgnore]
        public bool ApplyLayout { get { return applyLayout.HasValue ? applyLayout.Value : applyScheme; } }

        public ProfileBinding()
        {
            name = "";
            scheme = "-";
            icons = "-";
            windows = "-";
            applyScheme = true;
            applyIcons = true;
            applyWindows = true;
        }

        [ScriptIgnore]
        public string Description
        {
            get
            {
                var parts = new List<string>();
                string s = ProfileStore.SchemeOf(this);
                string i = ProfileStore.IconsOf(this);
                string w = ProfileStore.WindowsOf(this);
                if (s != ProfileStore.None) parts.Add(NameMarks.SchemeName(s));
                if (i != ProfileStore.None) parts.Add(NameMarks.IconName(i));
                if (w != ProfileStore.None) parts.Add(NameMarks.WindowName(w));
                if (parts.Count == 0) return Loc.T("Нет применённых категорий");
                return string.Join(", ", parts.ToArray());
            }
        }
    }

    public static class ProfileStore
    {
        public const string None = "-";

        static string Path { get { return System.IO.Path.Combine(Tools.Root, "app.profiles.json"); } }

        public static List<ProfileBinding> Load()
        {
            if (DemoMode.Enabled) return new List<ProfileBinding>(DemoData.Profiles);
            string path = Path;
            if (!File.Exists(path)) return new List<ProfileBinding>();
            try
            {
                var js = new JavaScriptSerializer();
                var list = js.Deserialize<List<ProfileBinding>>(File.ReadAllText(path, Encoding.UTF8));
                return list ?? new List<ProfileBinding>();
            }
            catch (Exception ex)
            {
                Log.Write("profiles load error: " + ex.Message);
                return new List<ProfileBinding>();
            }
        }

        public static void Save(List<ProfileBinding> list)
        {
            if (DemoMode.Enabled)
            {
                if (ReadOnlyGuard.Blocked("profile save")) return;
                DemoData.Profiles.Clear();
                if (list != null) DemoData.Profiles.AddRange(list);
                DemoData.AddLog("Профили сохранены (демо): " + DemoData.Profiles.Count);
                DemoData.Notify();
                return;
            }
            if (ReadOnlyGuard.Blocked("profile save")) return;
            var js = new JavaScriptSerializer();
            Tools.WriteTextAtomic(Path, js.Serialize(list ?? new List<ProfileBinding>()), new UTF8Encoding(true));
        }

        public static string SchemeOf(ProfileBinding p)
        {
            if (p == null || !p.applyScheme || string.IsNullOrEmpty(p.scheme)) return "-";
            return p.scheme;
        }

        // Схема-источник выбрана (для яркости/затемнения), даже если раскладка выключена.
        public static string SchemeSourceOf(ProfileBinding p)
        {
            if (p == null || string.IsNullOrEmpty(p.scheme)) return "-";
            return p.scheme;
        }

        // Схема для применения раскладки мониторов.
        public static string LayoutSchemeOf(ProfileBinding p)
        {
            if (p == null || !p.applyScheme || !p.ApplyLayout || string.IsNullOrEmpty(p.scheme)) return "-";
            return p.scheme;
        }

        public static string IconsOf(ProfileBinding p)
        {
            if (p == null || !p.applyIcons || string.IsNullOrEmpty(p.icons)) return "-";
            return p.icons;
        }

        public static string WindowsOf(ProfileBinding p)
        {
            if (p == null || !p.applyWindows || string.IsNullOrEmpty(p.windows)) return "-";
            return p.windows;
        }

        public static string Validate(ProfileBinding p)
        {
            if (p == null || string.IsNullOrEmpty(p.name)) return Loc.T("Введите имя профиля");
            if (p.name.Trim().Length == 0) return Loc.T("Введите имя профиля");
            if (p.name == None) return Loc.T("Недопустимое имя профиля");
            return "";
        }
    }
}
