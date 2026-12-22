using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;
using System.Windows.Input;

namespace MonitorPresets
{
    // Одна привязка: сочетание клавиш и имя пресета, которое оно применяет.
    public class HotkeyBinding
    {
        public string combo { get; set; }
        public string scheme { get; set; }
        // "-" — значки не менять, "fromPreset" — значки из выбранного пресета,
        // любое другое значение — имя раскладки из библиотеки значков.
        public string icons { get; set; }
        // Имя раскладки окон из вкладки «Окна»; "-" — окна не трогать.
        public string windows { get; set; }
        // Отключённая привязка остаётся в списке, но не регистрируется и не срабатывает.
        public bool enabled { get; set; }
        public bool profileMode { get; set; }
        public string profile { get; set; }
        public bool profileScheme { get; set; }
        public bool profileIcons { get; set; }
        public bool profileWindows { get; set; }

        public HotkeyBinding()
        {
            // Старые записи сохранялись без поля enabled — они должны быть активными.
            enabled = true;
            windows = "-";
            profileMode = false;
            profile = "-";
            profileScheme = true;
            profileIcons = true;
            profileWindows = true;
        }

        // Только для отображения в списке: символы различают пресет и значки,
        // даже когда у них совпадают имена (например, «Основной»).
        [ScriptIgnore]
        public string Description
        {
            get
            {
                if (profileMode)
                    return BindingProfiles.Description(profile, profileScheme, profileIcons, profileWindows);
                var parts = new List<string>();
                string preset = HotkeyStore.PresetOf(this);
                string icons = HotkeyStore.IconOf(this);
                if (preset != HotkeyStore.None) parts.Add(NameMarks.SchemeName(preset));
                if (icons != HotkeyStore.None)
                    parts.Add(NameMarks.IconName(icons == HotkeyStore.FromPreset ? Loc.T("Значки") : icons));
                string windows = HotkeyStore.WindowOf(this);
                if (windows != HotkeyStore.None) parts.Add(NameMarks.WindowName(windows));
                string result = combo ?? "";
                if (parts.Count > 0) result += "  ·  " + string.Join("  ·  ", parts.ToArray());
                return result;
            }
        }

        // Текст карточки без имён: комбинация. Метки типов рисуются отдельно.
        [ScriptIgnore]
        public string CardText { get { return combo ?? ""; } }

        // Метки типов для карточки списка: схема (с цветом данных), значки, окна
        // или профиль. В JSON не пишутся.
        [ScriptIgnore]
        public List<MarkedName> Marks
        {
            get
            {
                var parts = new List<MarkedName>();
                if (profileMode)
                {
                    if (!string.IsNullOrEmpty(profile) && profile != HotkeyStore.None)
                        parts.Add(NameMarks.ProfileName(profile));
                    return parts;
                }
                string preset = HotkeyStore.PresetOf(this);
                if (preset != HotkeyStore.None)
                {
                    Scheme sc = SchemeStore.FindScheme(preset);
                    parts.Add(NameMarks.SchemeName(preset, sc != null && sc.HasBrightnessData, sc != null && sc.HasDimmingData));
                }
                string icons = HotkeyStore.IconOf(this);
                if (icons != HotkeyStore.None)
                    parts.Add(NameMarks.IconName(icons == HotkeyStore.FromPreset ? Loc.T("Значки") : icons));
                string windows = HotkeyStore.WindowOf(this);
                if (windows != HotkeyStore.None) parts.Add(NameMarks.WindowName(windows));
                return parts;
            }
        }
    }

    // Хранение, разбор и проверка привязок. Формат совпадает с файлом импорта
    // (*.hotkeys.json) — это тот же JSON-массив объектов {combo, preset, icons}.
    public static class HotkeyStore
    {
        public const string None = "-";
        // устаревшее значение: значки из схемы. Оставлено для совместимости
        // со старыми привязками; формат JSON не меняется.
        public const string FromPreset = "fromPreset";

        // Старые привязки сохранялись без поля icons — это «значки не трогать».
        public static string PresetOf(HotkeyBinding b)
        {
            if (b == null || string.IsNullOrEmpty(b.scheme)) return None;
            return b.scheme;
        }

        public static string IconOf(HotkeyBinding b)
        {
            if (b == null || string.IsNullOrEmpty(b.icons)) return None;
            return b.icons;
        }

        public static string WindowOf(HotkeyBinding b)
        {
            if (b == null || string.IsNullOrEmpty(b.windows)) return None;
            return b.windows;
        }

        public static bool IsEnabled(HotkeyBinding b)
        {
            return b == null || b.enabled;
        }

        // Одна привязка — один файл hk-0001.json и т.д. Старый ключ в app.settings.json
        // читается только при первой миграции и остаётся на диске как резерв.
        const string FilePrefix = "hk-";
        const string MarkerName = ".migrated";

        static string Marker { get { return Path.Combine(Tools.HotkeysDir, MarkerName); } }
        static string FilePath(int index)
        {
            return Path.Combine(Tools.HotkeysDir, FilePrefix + index.ToString("0000") + ".json");
        }

        public static List<HotkeyBinding> Load()
        {
            var result = new List<HotkeyBinding>();
            try
            {
                Directory.CreateDirectory(Tools.HotkeysDir);
                string[] files = Directory.GetFiles(Tools.HotkeysDir, FilePrefix + "*.json");
                Array.Sort(files, StringComparer.OrdinalIgnoreCase);
                var js = new JavaScriptSerializer();
                if (files.Length == 0 && !File.Exists(Marker))
                {
                    string legacy = AppSettings.Hotkeys;
                    if (!string.IsNullOrEmpty(legacy))
                    {
                        var old = js.Deserialize<List<HotkeyBinding>>(Tools.NormalizeBindingJson(legacy));
                        if (old != null) result.AddRange(old);
                    }
                    Save(result);
                    File.WriteAllText(Marker, "1", new UTF8Encoding(false));
                    return result;
                }
                foreach (string file in files)
                {
                    try
                    {
                        string json = File.ReadAllText(file).TrimStart('\uFEFF');
                        var b = js.Deserialize<HotkeyBinding>(Tools.NormalizeBindingJson(json));
                        if (b != null) result.Add(b);
                    }
                    catch (Exception ex) { Log.Write("hotkeys file " + file + ": " + ex.Message); }
                }
                if (!File.Exists(Marker)) File.WriteAllText(Marker, "1", new UTF8Encoding(false));
            }
            catch (Exception ex) { Log.Write("hotkeys load: " + ex.Message); }
            return result;
        }

        public static void Save(List<HotkeyBinding> items)
        {
            if (DemoMode.Enabled) { Log.Write("DEMO HotkeyStore.Save blocked"); return; }
            try
            {
                Directory.CreateDirectory(Tools.HotkeysDir);
                var list = items ?? new List<HotkeyBinding>();
                var js = new JavaScriptSerializer();
                var keep = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                for (int i = 0; i < list.Count; i++)
                {
                    string file = FilePath(i + 1);
                    Tools.WriteTextAtomic(file, js.Serialize(list[i]), new UTF8Encoding(false));
                    keep.Add(Path.GetFileName(file));
                }
                foreach (string file in Directory.GetFiles(Tools.HotkeysDir, FilePrefix + "*.json"))
                    if (!keep.Contains(Path.GetFileName(file))) File.Delete(file);
                if (!File.Exists(Marker)) File.WriteAllText(Marker, "1", new UTF8Encoding(false));
            }
            catch (Exception ex) { Log.Write("hotkeys save: " + ex.Message); }
        }

        // Канонический вид: Ctrl+Alt+1, Alt+F2, Ctrl+Shift+NumPad4.
        // Биты модификаторов совпадают с MOD_ALT/CONTROL/SHIFT/WIN из user32.
        public static bool TryParse(string combo, out int mods, out Key key)
        {
            mods = 0;
            key = Key.None;
            if (string.IsNullOrEmpty(combo)) return false;
            string[] parts = combo.Split('+');
            if (parts.Length < 2) return false;
            for (int i = 0; i < parts.Length; i++)
            {
                string part = parts[i].Trim();
                if (part.Length == 0) return false;
                if (i < parts.Length - 1)
                {
                    switch (part)
                    {
                        case "Ctrl": mods |= 2; break;
                        case "Alt": mods |= 1; break;
                        case "Shift": mods |= 4; break;
                        case "Win": mods |= 8; break;
                        default: return false;
                    }
                }
                else
                {
                    if (!TryKey(part, out key)) return false;
                }
            }
            return mods != 0 && key != Key.None;
        }

        static bool TryKey(string name, out Key key)
        {
            key = Key.None;
            if (string.IsNullOrEmpty(name)) return false;
            string fixedName = char.IsDigit(name[0]) ? "D" + name : name;
            try
            {
                key = (Key)Enum.Parse(typeof(Key), fixedName, true);
                return key != Key.None;
            }
            catch { return false; }
        }

        public static string Format(ModifierKeys mods, Key key)
        {
            if (key == Key.None) return "";
            var parts = new List<string>();
            if ((mods & ModifierKeys.Control) != ModifierKeys.None) parts.Add("Ctrl");
            if ((mods & ModifierKeys.Alt) != ModifierKeys.None) parts.Add("Alt");
            if ((mods & ModifierKeys.Shift) != ModifierKeys.None) parts.Add("Shift");
            if ((mods & ModifierKeys.Windows) != ModifierKeys.None) parts.Add("Win");
            if (parts.Count == 0) return "";
            parts.Add(KeyName(key));
            return string.Join("+", parts.ToArray());
        }

        static string KeyName(Key key)
        {
            string s = key.ToString();
            if (s.Length == 2 && s[0] == 'D' && char.IsDigit(s[1])) return s.Substring(1);
            return s;
        }

        // null = ошибок нет; иначе готовый текст для пользователя.
        public static string Validate(HotkeyBinding b, ICollection<string> usedCombos, ICollection<string> presetNames)
        {
            return Validate(b, usedCombos, presetNames, null, null);
        }

        public static string Validate(HotkeyBinding b, ICollection<string> usedCombos,
                                      ICollection<string> presetNames, ICollection<string> iconNames)
        {
            return Validate(b, usedCombos, presetNames, iconNames, null);
        }

        public static string Validate(HotkeyBinding b, ICollection<string> usedCombos,
                                      ICollection<string> presetNames, ICollection<string> iconNames,
                                      ICollection<string> windowNames)
        {
            if (b == null) return Loc.T("Неизвестная клавиша");
            int mods;
            Key key;
            if (!TryParse(b.combo, out mods, out key))
            {
                if (!HasModifier(b.combo)) return Loc.T("Нужен хотя бы один модификатор");
                return Loc.T("Неизвестная клавиша");
            }
            if (usedCombos != null && usedCombos.Contains(b.combo)) return Loc.T("Такая комбинация уже есть");
            if (b.profileMode)
            {
                string error;
                if (!BindingProfiles.Validate(b.profile, b.profileScheme, b.profileIcons,
                                               b.profileWindows, out error)) return error;
                return null;
            }

            string preset = PresetOf(b);
            string icons = IconOf(b);
            string windows = WindowOf(b);
            if (preset == None && icons == None && windows == None)
                return Loc.T("Выберите схему, значки или окна");
            if (icons != None && icons != FromPreset && iconNames != null && !iconNames.Contains(icons))
                return Loc.T("Раскладка значков не найдена");
            if (windows != None && windowNames != null && !windowNames.Contains(windows))
                return Loc.T("Окна не найдена");
            return null;
        }

        static bool HasModifier(string combo)
        {
            if (string.IsNullOrEmpty(combo)) return false;
            string[] parts = combo.Split('+');
            for (int i = 0; i < parts.Length; i++)
            {
                string p = parts[i].Trim();
                if (p == "Ctrl" || p == "Alt" || p == "Shift" || p == "Win") return true;
            }
            return false;
        }

        public static List<HotkeyBinding> ReadFile(string path)
        {
            try
            {
                string text = File.ReadAllText(path);
                var js = new JavaScriptSerializer();
                var arr = js.Deserialize<List<HotkeyBinding>>(Tools.NormalizeBindingJson(text));
                if (arr == null) throw new InvalidOperationException(Loc.T("Файл привязок пуст"));
                return arr;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(Loc.T("Не удалось прочитать файл привязок: ") + ex.Message, ex);
            }
        }
    }
}
