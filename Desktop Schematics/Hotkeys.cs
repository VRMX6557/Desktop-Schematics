using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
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

        // Этап 130: сохранение текущего состояния по горячей клавише.
        // saveMode=false (значение по умолчанию для старых записей) — «Применить».
        public bool saveMode { get; set; }
        // "-" = не сохранять; имя существующей раскладки/профиля; "@new" = создать новую.
        public string saveProfile { get; set; }
        public string saveScheme { get; set; }
        public string saveIcons { get; set; }
        public string saveWindows { get; set; }
        // Шаблоны имени для "@new": [N], [date], [time], [datetime], [scheme], [mon].
        public string saveProfileTemplate { get; set; }
        public string saveSchemeTemplate { get; set; }
        public string saveIconsTemplate { get; set; }
        public string saveWindowsTemplate { get; set; }
        // Этап 131: единое действие и изменение яркости/затемнения.
        public string action { get; set; }
        public List<EventMonitorChange> brightness { get; set; }
        public List<EventMonitorChange> dimming { get; set; }

        // Этап 34: видимая метка конфликта в списке горячих клавиш.
        [ScriptIgnore]
        public bool Conflict { get { return HotkeyManager.IsConflict(combo); } }

        [ScriptIgnore]
        public string ConflictText { get { return Conflict ? Loc.T("занято") : ""; } }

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
            saveMode = false;
            saveProfile = "-";
            saveScheme = "-";
            saveIcons = "-";
            saveWindows = "-";
            saveProfileTemplate = "Профиль [N] [date]";
            saveSchemeTemplate = "Схема [N] [date]";
            saveIconsTemplate = "Значки [N] [date]";
            saveWindowsTemplate = "Окна [N] [date]";
            action = "";
            brightness = new List<EventMonitorChange>();
            dimming = new List<EventMonitorChange>();
        }

        // Только для отображения в списке: символы различают пресет и значки,
        // даже когда у них совпадают имена (например, «Основной»).
        [ScriptIgnore]
        public string Description
        {
            get
            {
                string action = HotkeyStore.ActionOf(this);
                if (action == EventStore.ActionBrightness)
                    return (combo ?? "") + "  ·  " + Loc.T("Яркость");
                if (saveMode)
                {
                    var targets = new List<string>();
                    if (profileMode && HasSaveValue(saveProfile)) targets.Add(saveProfile == "@new" ? Loc.T("Новый профиль") : saveProfile);
                    if (!profileMode)
                    {
                        if (HasSaveValue(saveScheme)) targets.Add(saveScheme == "@new" ? Loc.T("Новая схема") : saveScheme);
                        if (HasSaveValue(saveIcons)) targets.Add(saveIcons == "@new" ? Loc.T("Новые значки") : saveIcons);
                        if (HasSaveValue(saveWindows)) targets.Add(saveWindows == "@new" ? Loc.T("Новые окна") : saveWindows);
                    }
                    return (combo ?? "") + "  ·  " + Loc.T("Сохранить") + (targets.Count > 0 ? ": " + string.Join(", ", targets.ToArray()) : "");
                }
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

        static bool HasSaveValue(string value)
        {
            return !string.IsNullOrEmpty(value) && value != "-";
        }

        // Текст карточки без имён: комбинация. Метки типов рисуются отдельно.
        // Для режима сохранения показываем «Сохранить», чтобы карточка отличалась от применения.
        [ScriptIgnore]
        public string CardText
        {
            get
            {
                if (saveMode) return (combo ?? "") + "  ·  " + Loc.T("Сохранить");
                return combo ?? "";
            }
        }

        // Метки типов для карточки списка: схема (с цветом данных), значки, окна
        // или профиль. В JSON не пишутся.
        [ScriptIgnore]
        public List<MarkedName> Marks
        {
            get
            {
                var parts = new List<MarkedName>();
                if (HotkeyStore.ActionOf(this) == EventStore.ActionBrightness) return parts;
                if (saveMode)
                {
                    if (profileMode)
                    {
                        if (HasSaveValue(saveProfile))
                            parts.Add(NameMarks.ProfileName(saveProfile == "@new" ? Loc.T("Новый профиль") : saveProfile));
                    }
                    else
                    {
                        if (HasSaveValue(saveScheme))
                            parts.Add(NameMarks.SchemeName(saveScheme == "@new" ? Loc.T("Новая схема") : saveScheme));
                        if (HasSaveValue(saveIcons))
                            parts.Add(NameMarks.IconName(saveIcons == "@new" ? Loc.T("Новые значки") : saveIcons));
                        if (HasSaveValue(saveWindows))
                            parts.Add(NameMarks.WindowName(saveWindows == "@new" ? Loc.T("Новые окна") : saveWindows));
                    }
                    return parts;
                }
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

        // Раскрытие токенов шаблона имени новой раскладки/профиля.
        public static string ExpandNameTemplate(string template, string kind)
        {
            string s = string.IsNullOrWhiteSpace(template) ? kind + " [N] [date]" : template;
            if (s.Contains("[N]")) s = s.Replace("[N]", NextNumber(kind).ToString(CultureInfo.InvariantCulture));
            DateTime now = DateTime.Now;
            s = s.Replace("[datetime]", now.ToString("yyyy-MM-dd HH-mm", CultureInfo.InvariantCulture))
                 .Replace("[date]", now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture))
                 .Replace("[time]", now.ToString("HH-mm", CultureInfo.InvariantCulture));
            if (s.Contains("[scheme]"))
            {
                string active = "-";
                try { Scheme cur = SchemeStore.LoadAll().FirstOrDefault(); if (cur != null) active = cur.name; }
                catch (Exception ex) { Log.Write("token [scheme]: " + ex.Message); }
                s = s.Replace("[scheme]", active ?? "-");
            }
            if (s.Contains("[mon]"))
            {
                int count = 0;
                try { count = DemoMode.Enabled ? DemoData.Monitors.Count(m => m.Enabled) : MonitorService.GetMonitors().Count; }
                catch (Exception ex) { Log.Write("token [mon]: " + ex.Message); }
                s = s.Replace("[mon]", count.ToString(CultureInfo.InvariantCulture));
            }
            return Tools.SafeName(s);
        }

        static int NextNumber(string kind)
        {
            string k = (kind ?? "").ToLowerInvariant();
            var names = new List<string>();
            try
            {
                if (k == "profile" || k.IndexOf("проф") >= 0) names = ProfileStore.Load().Select(p => p.name ?? "").ToList();
                else if (k == "scheme" || k.IndexOf("схем") >= 0) names = SchemeStore.LoadAll().Select(s => s.name ?? "").ToList();
                else if (k == "icons" || k.IndexOf("знач") >= 0) names = IconLayoutStore.List();
                else if (k == "windows" || k.IndexOf("окн") >= 0) names = WindowLayoutStore.List();
            }
            catch (Exception ex) { Log.Write("token [N]: " + ex.Message); }
            int max = 0;
            foreach (string n in names)
            {
                Match m = Regex.Match(n ?? "", @"(\d+)\s*\z");
                if (!m.Success) continue;
                int v;
                if (int.TryParse(m.Groups[1].Value, out v) && v > max) max = v;
            }
            return max + 1;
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

        // Действие привязки с совместимостью старых записей (saveMode/profileMode).
        public static string ActionOf(HotkeyBinding b)
        {
            if (b == null) return EventStore.ActionApplyLayout;
            string raw = (b.action ?? "").Trim();
            switch (raw)
            {
                case EventStore.ActionApplyProfile:
                case EventStore.ActionSaveProfile:
                case EventStore.ActionApplyLayout:
                case EventStore.ActionSaveLayout:
                case EventStore.ActionBrightness:
                    return raw;
                default:
                    if (b.saveMode) return b.profileMode ? EventStore.ActionSaveProfile : EventStore.ActionSaveLayout;
                    return b.profileMode ? EventStore.ActionApplyProfile : EventStore.ActionApplyLayout;
            }
        }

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
            if (DemoMode.Enabled) return new List<HotkeyBinding>(DemoData.Hotkeys);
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
            if (ReadOnlyGuard.Blocked("hotkey save")) return;
            if (DemoMode.Enabled)
            {
                DemoData.Hotkeys.Clear();
                if (items != null) DemoData.Hotkeys.AddRange(items);
                DemoData.AddLog("Горячие клавиши сохранены (демо): " + DemoData.Hotkeys.Count);
                DemoData.Notify();
                return;
            }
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

        // Проверка только сочетания клавиш (используется и режимом «Сохранить»).
        public static string ValidateCombo(string combo, ICollection<string> usedCombos)
        {
            int mods;
            Key key;
            if (!TryParse(combo, out mods, out key))
            {
                if (!HasModifier(combo)) return Loc.T("Нужен хотя бы один модификатор");
                return Loc.T("Неизвестная клавиша");
            }
            if (usedCombos != null && usedCombos.Contains(combo)) return Loc.T("Такая комбинация уже есть");
            return null;
        }

        public static string Validate(HotkeyBinding b, ICollection<string> usedCombos,
                                      ICollection<string> presetNames, ICollection<string> iconNames,
                                      ICollection<string> windowNames)
        {
            if (b == null) return Loc.T("Неизвестная клавиша");
            string comboError = ValidateCombo(b.combo, usedCombos);
            if (comboError != null) return comboError;
            if (ActionOf(b) == EventStore.ActionBrightness)
            {
                int count = (b.brightness == null ? 0 : b.brightness.Count) + (b.dimming == null ? 0 : b.dimming.Count);
                if (count == 0) return Loc.T("Выберите монитор");
                if (b.brightness != null)
                {
                    foreach (EventMonitorChange c in b.brightness)
                    {
                        int kind, amount;
                        if (c == null || !EventStore.TryParseMonitorChange(c.value, out kind, out amount))
                            return Loc.T("Некорректное значение изменения");
                    }
                }
                if (b.dimming != null)
                {
                    foreach (EventMonitorChange c in b.dimming)
                    {
                        int kind, amount;
                        if (c == null || !EventStore.TryParseMonitorChange(c.value, out kind, out amount))
                            return Loc.T("Некорректное значение изменения");
                    }
                }
                return null;
            }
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
