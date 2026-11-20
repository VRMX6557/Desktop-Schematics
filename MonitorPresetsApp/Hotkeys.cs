using System;
using System.Collections.Generic;
using System.IO;
using System.Web.Script.Serialization;
using System.Windows.Input;

namespace MonitorPresets
{
    // Одна привязка: сочетание клавиш и имя пресета, которое оно применяет.
    public class HotkeyBinding
    {
        public string combo { get; set; }
        public string preset { get; set; }
        // "-" — значки не менять, "fromPreset" — значки из выбранного пресета,
        // любое другое значение — имя раскладки из библиотеки значков.
        public string icons { get; set; }
        // Отключённая привязка остаётся в списке, но не регистрируется и не срабатывает.
        public bool enabled { get; set; }

        public HotkeyBinding()
        {
            // Старые записи сохранялись без поля enabled — они должны быть активными.
            enabled = true;
        }

        // Только для отображения в списке: символы различают пресет и значки,
        // даже когда у них совпадают имена (например, «Основной»).
        [ScriptIgnore]
        public string Description
        {
            get
            {
                var parts = new List<string>();
                string preset = HotkeyStore.PresetOf(this);
                string icons = HotkeyStore.IconOf(this);
                if (preset != HotkeyStore.None) parts.Add(NameMarks.PresetName(preset));
                if (icons != HotkeyStore.None)
                    parts.Add(NameMarks.IconName(icons == HotkeyStore.FromPreset ? Loc.T("Из пресета") : icons));
                string result = combo ?? "";
                if (parts.Count > 0) result += "  ·  " + string.Join("  ·  ", parts.ToArray());
                return result;
            }
        }
    }

    // Хранение, разбор и проверка привязок. Формат совпадает с файлом импорта
    // (*.hotkeys.json) — это тот же JSON-массив объектов {combo, preset, icons}.
    public static class HotkeyStore
    {
        public const string None = "-";
        public const string FromPreset = "fromPreset";

        // Старые привязки сохранялись без поля icons — это «значки не трогать».
        public static string PresetOf(HotkeyBinding b)
        {
            if (b == null || string.IsNullOrEmpty(b.preset)) return None;
            return b.preset;
        }

        public static string IconOf(HotkeyBinding b)
        {
            if (b == null || string.IsNullOrEmpty(b.icons)) return None;
            return b.icons;
        }

        public static bool IsEnabled(HotkeyBinding b)
        {
            return b == null || b.enabled;
        }

        public static List<HotkeyBinding> Load()
        {
            var result = new List<HotkeyBinding>();
            try
            {
                string json = AppSettings.Hotkeys;
                if (string.IsNullOrEmpty(json)) return result;
                var js = new JavaScriptSerializer();
                var arr = js.Deserialize<List<HotkeyBinding>>(json);
                if (arr != null) result.AddRange(arr);
            }
            catch (Exception ex) { Log.Write("hotkeys load: " + ex.Message); }
            return result;
        }

        public static void Save(List<HotkeyBinding> items)
        {
            try
            {
                var js = new JavaScriptSerializer();
                AppSettings.Hotkeys = js.Serialize(items ?? new List<HotkeyBinding>());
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
            return Validate(b, usedCombos, presetNames, null);
        }

        public static string Validate(HotkeyBinding b, ICollection<string> usedCombos,
                                      ICollection<string> presetNames, ICollection<string> iconNames)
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

            string preset = PresetOf(b);
            string icons = IconOf(b);
            if (preset == None && icons == None) return Loc.T("Выберите пресет или значки");
            if (preset != None && presetNames != null && !presetNames.Contains(preset))
                return Loc.T("Пресет не найден");
            if (icons == FromPreset && preset == None) return Loc.T("Сначала выберите пресет");
            if (icons != None && icons != FromPreset && iconNames != null && !iconNames.Contains(icons))
                return Loc.T("Раскладка значков не найдена");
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
                var arr = js.Deserialize<List<HotkeyBinding>>(text);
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
