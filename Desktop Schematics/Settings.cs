using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Text;
using Microsoft.Win32;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Media;

namespace MonitorPresets
{
    // Простые пользовательские настройки приложения (тема и язык интерфейса).
    // Файл лежит рядом с пресетами и не ломает их формат.
    public static class AppSettings
    {
        static readonly string Path = System.IO.Path.Combine(Tools.Root, "app.settings.json");
        static Dictionary<string, object> data = new Dictionary<string, object>();
        static bool loaded;

        static void Ensure()
        {
            if (loaded) return;
            loaded = true;
            try
            {
                if (File.Exists(Path))
                {
                    var js = new System.Web.Script.Serialization.JavaScriptSerializer();
                    var d = js.Deserialize<Dictionary<string, object>>(File.ReadAllText(Path));
                    if (d != null) data = d;
                }
            }
            catch (Exception ex) { Log.Write("settings load: " + ex.Message); }
        }

        static string Get(string key, string def)
        {
            Ensure();
            object v;
            return data.TryGetValue(key, out v) && v != null ? v.ToString() : def;
        }

        static void Set(string key, string value)
        {
            Ensure();
            data[key] = value;
            try
            {
                var js = new System.Web.Script.Serialization.JavaScriptSerializer();
                Tools.WriteTextAtomic(Path, js.Serialize(data), new UTF8Encoding(false));
            }
            catch (Exception ex) { Log.Write("settings save: " + ex.Message); }
        }

        // Сброс кэша после импорта настроек из бэкапа: следующий Ensure() перечитает файл.
        public static void ResetCache()
        {
            loaded = false;
            data = new Dictionary<string, object>();
        }

        public static string Theme
        {
            get
            {
                string raw = Get("theme", "system");
                if (string.Equals(raw, "system", StringComparison.OrdinalIgnoreCase)) return "system";
                return string.Equals(raw, "light", StringComparison.OrdinalIgnoreCase) ? "light" : "dark";
            }
            set { Set("theme", value == "system" ? "system" : value == "light" ? "light" : "dark"); }
        }

        public static string Lang
        {
            get
            {
                string raw = Get("lang", "system");
                if (string.Equals(raw, "system", StringComparison.OrdinalIgnoreCase)) return "system";
                return string.Equals(raw, "en", StringComparison.OrdinalIgnoreCase) ? "en" : "ru";
            }
            set { Set("lang", value == "system" ? "system" : value == "en" ? "en" : "ru"); }
        }
        // Этап 58: акцентный цвет и плотность списков.
        public static string Accent
        {
            get { return NormalizeAccent(Get("accent", "blue")); }
            set { Set("accent", NormalizeAccent(value)); }
        }
        public static string ListDensity
        {
            get { return NormalizeDensity(Get("listDensity", "spacious")); }
            set { Set("listDensity", NormalizeDensity(value)); }
        }
        // Этап 57: показывать информационные чипы строки состояния.
        public static bool ShowStatusBar
        {
            get { return !string.Equals(Get("statusBar", "true"), "false", StringComparison.OrdinalIgnoreCase); }
            set { Set("statusBar", value ? "true" : "false"); }
        }
        public static string NormalizeAccent(string raw)
        {
            if (raw == null) return "blue";
            switch (raw.Trim().ToLowerInvariant())
            {
                case "teal": return "teal";
                case "green": return "green";
                case "amber": return "amber";
                case "red": return "red";
                case "graphite": return "graphite";
                default: return "blue";
            }
        }
        public static string NormalizeDensity(string raw)
        {
            if (raw == null) return "spacious";
            return raw.Trim().ToLowerInvariant() == "compact" ? "compact" : "spacious";
        }
        // Шесть цифр цвета без # и альфы; тема light/dark.
        public static string AccentColor(string accent, bool light)
        {
            switch (NormalizeAccent(accent))
            {
                case "teal": return light ? "0B7F7F" : "0FA3A3";
                case "green": return light ? "1E7B40" : "2E9E56";
                case "amber": return light ? "A86B0E" : "C9891A";
                case "red": return light ? "A83232" : "C64545";
                case "graphite": return light ? "4E525A" : "6A6A75";
                default: return light ? "0E75BC" : "0E8CD5";
            }
        }
        public static string ListSelColor(string accent, bool light)
        {
            switch (NormalizeAccent(accent))
            {
                case "teal": return light ? "C7E9E9" : "0D5555";
                case "green": return light ? "CDEBD6" : "1F5B34";
                case "amber": return light ? "F4E4C7" : "5D3F0E";
                case "red": return light ? "F1D1D1" : "5A1E1E";
                case "graphite": return light ? "DCDCE0" : "3A3A40";
                default: return light ? "CDE6F7" : "0E4D77";
            }
        }

        // Тема Windows: HKCU\...\Themes\Personalize\AppsUseLightTheme (1 = светлая).
        public static string EffectiveTheme
        {
            get
            {
                if (Theme != "system") return Theme;
                try
                {
                    using (RegistryKey k = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"))
                    {
                        object v = k == null ? null : k.GetValue("AppsUseLightTheme");
                        return v != null && v.ToString() == "1" ? "light" : "dark";
                    }
                }
                catch { return "dark"; }
            }
        }

        // Язык Windows: поддерживаем только русский, остальные → английский.
        public static string EffectiveLang
        {
            get
            {
                if (Lang != "system") return Lang;
                string two = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
                return string.Equals(two, "ru", StringComparison.OrdinalIgnoreCase) ? "ru" : "en";
            }
        }

        public static bool English { get { return EffectiveLang == "en"; } }

        public static string Hotkeys
        {
            get { return Get("hotkeys", "[]"); }
            set { Set("hotkeys", value); }
        }
    }

    // Настройки интерфейса в отдельном файле: метки ▣/▤/◆/◧ и отображение журнала.
    // Отдельный файл не ломает формат пресетов и не зависит от языковых настроек.
    public static class AppUiSettings
    {
        static readonly string Path = System.IO.Path.Combine(Tools.Root, "app.ui.settings.json");
        static Dictionary<string, object> data = new Dictionary<string, object>();
        static bool loaded;

        static void Ensure()
        {
            if (loaded) return;
            loaded = true;
            try
            {
                if (File.Exists(Path))
                {
                    var js = new System.Web.Script.Serialization.JavaScriptSerializer();
                    var d = js.Deserialize<Dictionary<string, object>>(File.ReadAllText(Path));
                    if (d != null) data = d;
                }
            }
            catch (Exception ex) { Log.Write("ui settings load: " + ex.Message); }
        }

        static string Get(string key, string def)
        {
            Ensure();
            object v;
            return data.TryGetValue(key, out v) && v != null ? v.ToString() : def;
        }

        static void Set(string key, string value)
        {
            Ensure();
            data[key] = value;
            try
            {
                var js = new System.Web.Script.Serialization.JavaScriptSerializer();
                Tools.WriteTextAtomic(Path, js.Serialize(data), new UTF8Encoding(false));
            }
            catch (Exception ex) { Log.Write("ui settings save: " + ex.Message); }
        }

        // Сброс кэша после импорта настроек интерфейса из бэкапа.
        public static void ResetCache()
        {
            loaded = false;
            data = new Dictionary<string, object>();
        }

        // Старый ключ продолжаем читать для обратной совместимости, но метки
        // в интерфейсе показываются всегда и отключению не подлежат.
        public static bool Marks
        {
            get
            {
                Get("marks", "true");
                return true;
            }
        }

        public static bool ShowLog
        {
            get { return Get("showLog", "true") == "true"; }
            set { Set("showLog", value ? "true" : "false"); }
        }

        // Фоновый режим: трей, горячие клавиши и события при закрытом окне.
        // По умолчанию включён — старые конфиги без ключа работают как раньше.
        public static bool RunInBackground
        {
            get { return Get("background", "true") == "true"; }
            set { Set("background", value ? "true" : "false"); }
        }

        // Запрет создания новых снимков. По умолчанию выключен: старые конфиги
        // продолжают сохранять снимки, как и раньше.
        public static bool ForbidScreenshots
        {
            get { return Get("forbidScreenshots", "false") == "true"; }
            set { Set("forbidScreenshots", value ? "true" : "false"); }
        }

        // Этап 41: режим «только чтение». В демо-режиме переключается только в
        // памяти и не пишет реальный app.ui.settings.json.
        static bool? demoReadOnly;
        public static bool ReadOnly
        {
            get
            {
                if (DemoMode.Enabled && demoReadOnly.HasValue) return demoReadOnly.Value;
                return Get("readOnly", "false") == "true";
            }
            set
            {
                if (DemoMode.Enabled) { demoReadOnly = value; return; }
                Set("readOnly", value ? "true" : "false");
            }
        }
    }

    // Этап 41: единая точка блокировки изменяющих операций в режиме «только чтение».
    public static class ReadOnlyGuard
    {
        public static bool Blocked(string action)
        {
            if (!AppUiSettings.ReadOnly) return false;
            Log.Write("read-only blocked: " + (action ?? ""));
            try
            {
                if (Application.Current != null)
                {
                    MainWindow w = Application.Current.MainWindow as MainWindow;
                    if (w != null) w.SetStatusExternal(Loc.T("Режим только чтение: изменение запрещено"));
                }
            }
            catch (Exception ex) { Log.Write("read-only notify error: " + ex.Message); }
            return true;
        }
    }

    // Минимальный словарь интерфейса. Логи и имена файлов остаются на русском —
    // это диагностика и совместимость с уже сохранёнными пресетами.
    // Метки в интерфейсе: профиль, схема мониторов, значки и окна могут
    // называться одинаково, поэтому имена показываются разными значками.
    // В файлы метки не пишутся: ToString() возвращает чистое имя.
    public enum NameKind
    {
        None,
        Profile,
        Scheme,
        Icon,
        Window,
        // Служебные пункты пикера схем: пустой слот и создание схемы.
        NoScheme,
        CreateScheme
    }

    public sealed class MarkedName : INotifyPropertyChanged
    {
        public NameKind Kind { get; private set; }
        public string Name { get; private set; }
        public string Text { get { return Name ?? ""; } }
        public bool HasBrightness { get; private set; }
        public bool HasDimming { get; private set; }
        // Этап 67: метка результата пакетной проверки схемы (✓ / ⚠ / ✕) и причина.
        public string Badge { get; set; }
        public string BadgeReason { get; set; }
        // Этап 43: рантайм-метка «применено сейчас» (в данные не пишется).
        bool applied;
        public bool Applied
        {
            get { return applied; }
            set
            {
                if (applied == value) return;
                applied = value;
                PropertyChangedEventHandler handler = PropertyChanged;
                if (handler != null) handler(this, new PropertyChangedEventArgs("Applied"));
            }
        }
        public event PropertyChangedEventHandler PropertyChanged;

        public MarkedName(NameKind kind, string name) : this(kind, name, false, false) { }

        public MarkedName(NameKind kind, string name, bool hasBrightness, bool hasDimming)
        {
            Kind = kind;
            Name = name ?? "";
            HasBrightness = hasBrightness;
            HasDimming = hasDimming;
            Badge = "";
            BadgeReason = "";
        }

        public override string ToString() { return Text; }

        public static implicit operator string(MarkedName value)
        {
            return value == null ? null : value.Text;
        }

        public override bool Equals(object obj)
        {
            MarkedName other = obj as MarkedName;
            return other != null && other.Kind == Kind &&
                   string.Equals(other.Name, Name, StringComparison.Ordinal);
        }

        public override int GetHashCode()
        {
            return ((int)Kind * 397) ^ (Name == null ? 0 : Name.GetHashCode());
        }
    }

    public static class NameMarks
    {
        // Старые символьные константы оставлены для совместимости диалогов
        // переименования и существующих харнесов. В UI они больше не пишутся.
        public const string Profile = "\u25A3 ";
        public const string Scheme = "\u25A4 ";
        public const string Icon = "\u25C6 ";
        public const string Window = "\u25E7 ";

        public static string With(string mark, string name)
        {
            if (string.IsNullOrEmpty(name)) return mark;
            return name.StartsWith(mark, StringComparison.Ordinal) ? name : mark + name;
        }

        public static string Strip(string mark, string text)
        {
            if (string.IsNullOrEmpty(text)) return "";
            return text.StartsWith(mark, StringComparison.Ordinal) ? text.Substring(mark.Length) : text;
        }

        public static MarkedName ProfileName(string name) { return new MarkedName(NameKind.Profile, name); }
        public static MarkedName SchemeName(string name) { return new MarkedName(NameKind.Scheme, name); }
        public static MarkedName SchemeName(string name, bool hasBrightness, bool hasDimming)
        {
            return new MarkedName(NameKind.Scheme, name, hasBrightness, hasDimming);
        }
        public static MarkedName PresetName(string name) { return SchemeName(name); }
        public static MarkedName IconName(string name) { return new MarkedName(NameKind.Icon, name); }
        public static MarkedName WindowName(string name) { return new MarkedName(NameKind.Window, name); }
    }

    public static class Loc
    {
        static readonly Dictionary<string, string> En = new Dictionary<string, string>
        {
            { "Desktop Schematics", "Desktop Schematics" },
            { "Схемы", "Schemes" },
            { "Рабочий стол", "Desktop" },
            { "Стол", "Desktop" },
            { "Не менять", "Do not change" },
            { "(нет схем)", "(no schemes)" },
            { "Профили", "Profiles" },
            { "Повтор", "Repeat" },
            { "Пн", "Mon" }, { "Вт", "Tue" }, { "Ср", "Wed" },
            { "Чт", "Thu" }, { "Пт", "Fri" }, { "Сб", "Sat" }, { "Вс", "Sun" },
            { "повтор", "repeat" }, { "один раз", "once" },
            { "Неизвестный режим повтора", "Unknown repeat mode" },
            { "Укажите дни недели", "Select weekdays" },
            { "Укажите дату в формате ГГГГ-ММ-ДД", "Enter a date in YYYY-MM-DD format" },
            { "(нет профилей)", "(no profiles)" },
            { "Схема", "Layout" },
            { "Значки", "Icons" },
            { "Расположение", "Layout" },
            { "Управление темами значков появится позже.", "Icon theme management will be available later." },
            { "Окна", "Windows" },
            { "Применить профиль", "Apply profile" },
            { "Применено сейчас", "Applied now" },
            { "Сохранить профиль", "Save profile" },
            { "Применить раскладку", "Apply layout" },
            { "Сохранить раскладку", "Save layout" },
            { "Изменить яркость", "Change brightness" },
            { "Поддерживаются", "Supported" },

            { "Действие:", "Action:" },
            { "Выберите действие при срабатывании события.", "Choose the action for this event." },
            { "Такое событие уже есть", "This event already exists" },
            { "Выберите хотя бы одну категорию", "Select at least one category" },
            { "Укажите шаблон имени", "Enter a name template" },
            { "Некорректное значение изменения", "Invalid change value" },
            { "Выберите профиль", "Select a profile" },
            { "Профиль не найден", "Profile not found" },
            { "Выберите раскладку", "Select a layout" },

            { "Выберите монитор", "Select a monitor" },
            { "Яркость", "Brightness" },
            { "Затемнение", "Dimming" },
            { "Мониторы", "Monitors" },
            { "(нет мониторов)", "(no monitors)" },
            { "Выбрать все", "Select all" },
            { "Свёрнутые", "Remember minimized" },
            { "Восстанавливать свёрнутые окна свёрнутыми", "Restore minimized windows as minimized" },
            { "Выбрать окна", "Choose windows" },
            { "Перемещено", "Moved" },
            { "Раскладка окон", "Window layout" },
            { "Снимок раскладки не найден", "Layout shot not found" },
            { "Окон в раскладке: ", "Windows in layout: " },
            { "Снимок: ", "Screenshot: " },
            { "Имя раскладки", "Layout name" },
            { "Имя раскладки окон", "Window layout name" },
            { "Новое имя раскладки окон:", "New window layout name:" },
            { "Введите имя раскладки окон.", "Enter a window layout name." },
            { "Открытых окон не найдено.", "No open windows found." },
            { "Не выбрано ни одного окна. Снимок не создан.", "No windows selected. Screenshot not created." },
            { "Сохраняю раскладку окон и снимок...", "Saving window layout and screenshot..." },
            { "Ошибка сохранения раскладки окон: ", "Window layout save error: " },
            { "Раскладка окон сохранена: ", "Window layout saved: " },
            { "Раскладка окон и снимок сохранены: ", "Window layout and screenshot saved: " },
            { "Раскладка сохранена, снимок не удался: ", "Layout saved, screenshot failed: " },
            { "Не удалось сохранить раскладку окон: ", "Could not save window layout: " },
            { "Выберите раскладку окон.", "Select a window layout." },
            { "Раскладка окон не найдена.", "Window layout not found." },
            { "из", "of" },
            { "Раскладка окон загружена: ", "Window layout loaded: " },
            { "Ошибка загрузки окон: ", "Window load error: " },
            { "Переименовать раскладку окон", "Rename window layout" },
            { "Раскладка окон переименована: ", "Window layout renamed: " },
            { "Раскладка окон изменена: ", "Window layout updated: " },
            { "Удалить раскладку окон «", "Delete window layout «" },
            { "Раскладка окон удалена: ", "Window layout deleted: " },
            { "Сценарии", "Scenarios" },
            { "Горячие клавиши", "Hotkeys" },
            { "События", "Events" },
            { "Добавить", "Add" },
            { "Создать", "Create" },
            { "Создать ярлык", "Create shortcut" },
            { "Ошибка", "Error" },
            { "Не удалось создать ярлык: ", "Failed to create shortcut: " },
            { "Текущее", "Current" },
            { "Имя схемы", "Scheme name" },
            { "Новое имя схемы:", "New scheme name:" },
            { "Введите имя схемы.", "Enter a scheme name." },
            { "Схема с таким именем уже существует.", "A scheme with this name already exists." },
            { "Горячая клавиша", "Hotkey" },
            { "Горячая клавиша активна", "Hotkey enabled" },
            { "Горячая клавиша неактивна", "Hotkey disabled" },
            { "Горячая клавиша включена", "Hotkey enabled" },
            { "Горячая клавиша отключена", "Hotkey disabled" },
            { "Значки:", "Icons:" },
            { "Схема не найдена", "Scheme not found" },
            { "Выберите схему, значки или окна", "Select a scheme, icons or windows" },
            { "Раскладка значков не найдена", "Icon layout not found" },
            { "(нет раскладок)", "(no layouts)" },
            { "Комбинация", "Shortcut" },
            { "Комбинация:", "Shortcut:" },
            { "Нажмите сочетание, например Ctrl+Alt+1", "Press a combination, e.g. Ctrl+Alt+1" },
            { "Такая комбинация уже есть", "This shortcut is already used" },
            { "Нужен хотя бы один модификатор", "At least one modifier is required" },
            { "Неизвестная клавиша", "Unknown key" },
            { "Файл привязок пуст", "The binding file is empty" },
            { "Не удалось прочитать файл привязок: ", "Could not read the binding file: " },
            { "Импорт", "Import" },
            { "Изменить", "Edit" },
            { "Удалить", "Delete" },
            { "Дублировать", "Duplicate" },
            { "Подтверждение", "Confirmation" },
            { "Выберите горячую клавишу.", "Select a hotkey." },
            { "Удалить привязку «", "Delete binding «" },
            { "Удалена привязка: ", "Binding deleted: " },
            { "Импорт привязок", "Import bindings" },
            { "Не удалось зарегистрировать: ", "Could not register: " },
            { "Горячие клавиши сохранены", "Hotkeys saved" },
            { "Переименовать", "Rename" },
            { "Импорт…", "Import…" },
            { "Экспорт…", "Export…" },
            { "Применить значки", "Apply icons" },
            { "Сохранить значки", "Save icons" },
            { "Загрузить значки", "Load icons" },
            { "Применить", "Apply" },
            { "Открыть в редакторе", "Open in editor" },
            { "Подписи", "Labels" },
            { "Схема расположения:", "Monitor layout:" },
            { "Журнал:", "Log:" },
            { "Готово.", "Ready." },
            { "Автозапуск с Windows", "Start with Windows" },
            { "Обновить", "Refresh" },
            { "Сохранить", "Save" },
            { "Прилипание", "Snap" },
            { "Закрыть", "Close" },
            { "Отмена", "Cancel" },
            { "Раскладки", "Layouts" },
            { "Действие", "Action" },
            { "Объект", "Target" },
            { "Новый", "New" },
            { "значки из схемы", "icons from scheme" },
            { "Новый профиль", "New profile" },
            { "Новая схема", "New scheme" },
            { "Новые значки", "New icon layout" },
            { "Новые окна", "New window layout" },
            { "новая", "new" },
            { "Перезапишет «", "Overwrites «" },
            { "применит ", "applies " },
            { "применит профиль «", "applies profile «" },
            { "схему «", "scheme «" },
            { "значки «", "icon layout «" },
            { "окна «", "window layout «" },
            { "сохранит профиль «", "saves profile «" },
            { "сохранит схему «", "saves scheme «" },
            { "Сохранено", "Saved" },
            { "Не выбрано ни одной цели", "No target selected" },
            { "Ошибка сохранения: ", "Save error: " },
            { "Токены:", "Tokens:" },
            { "Имя нового профиля", "New profile name" },
            { "Имя новой схемы", "New scheme name" },
            { "Имя новых значков", "New icon layout name" },
            { "Имя новых окон", "New window layout name" },
            { "Поддерживает яркость", "Supports brightness" },
            { "Позиция X", "Position X" },
            { "Позиция Y", "Position Y" },
            { "Своё имя монитора (пусто = DEMO-1)", "Custom monitor name (empty = DEMO-1)" },
            { "Сохранить (демо)", "Save (demo)" },
            { "Только демо-данные", "Demo data only" },
            { "Частота (Гц)", "Frequency (Hz)" },
            { "ОК", "OK" },
            { "да", "yes" },
            { "нет", "no" },
            { "Мониторы (отметьте включаемые):", "Monitors (select enabled):" },
            { "Сначала включить расширенный режим (DisplaySwitch /extend)", "Enable extended mode first (DisplaySwitch /extend)" },
            { "Восстанавливать расположение значков (DesktopOK)", "Restore icon positions (DesktopOK)" },
            { "Снимок рабочего стола на момент сохранения значков • ", "Desktop screenshot taken when icons were saved • " },
            { "Снимок рабочего стола — ", "Desktop screenshot — " },
            { "Границы", "Bounds" },
            { "Копировать", "Copy" },
            { "Сравнить…", "Compare…" },
            { "Выбрать снимок раскладки значков или окон для сравнения", "Choose an icon or window layout screenshot to compare" },
            { "Нет сохранённых снимков", "No saved screenshots" },
            { "Второй снимок загружен: ", "Second screenshot loaded: " },
            { "Сравнение: ", "Comparison: " },
            { "Снимок", "Shot" },
            { "Не удалось загрузить второй снимок: ", "Failed to load second screenshot: " },
            { "Разница", "Difference" },
            { "Прозрачность", "Opacity" },
            { "перетащите • Shift — свободно • Ctrl+стрелки — 1px • стрелки — 10px", "drag • Shift — free move • Ctrl+arrows — 1px • arrows — 10px" },
            { "Обновите схему, чтобы загрузить мониторы", "Press Refresh to load monitors" },
            { "создан: ", "created: " },
            { "Мониторы:", "Monitors:" },
            { "Сначала расширенный режим: ", "Extended mode first: " },
            { "Восстанавливать значки: ", "Restore icons: " },
            { "Значки сохранены: ", "Icons saved: " },
            { "Тема: тёмная", "Theme: dark" },
            { "Тема: светлая", "Theme: light" },
            { "Язык: русский", "Language: Russian" },
            { "Язык: English", "Language: English" },
            { "Открыть", "Open" },
            { "Выход", "Exit" },
            { "Импорт пакета", "Import package" },
            { "Импортировать", "Import" },
            { "Перед импортом создаётся резервная копия.", "A backup is created before importing." },
            { "Текущие значки", "Current icons" },
            { "Сохранить текущие", "Save current" },
            { "Загрузить", "Load" },
            { "Расположение значков", "Icon layout" },
            { "Расположение окон", "Window layout" },
            { "Схема значков", "Icon layout" },
            { "Сохранить в библиотеку", "Save to library" },
            { "Сохранить копию", "Save a copy" },
            { "Снимок скопирован в буфер обмена", "Screenshot copied to clipboard" },
            { "Выберите раскладку слева.", "Select a layout on the left." },
            { "Сохранена: ", "Saved: " },
            { "Имя раскладки значков", "Icon layout name" },
            { "Переименовать раскладку значков", "Rename icon layout" },
            { "Из схемы", "From scheme" },
            { "Выберите раскладку значков.", "Select an icon layout." },
            { "Снимок рабочего стола", "Desktop screenshot" },
            { "Новое имя раскладки значков:", "New icon layout name:" },
            { "Введите имя раскладки значков.", "Enter an icon layout name." },
            { "Раскладка с таким именем уже существует.", "A layout with this name already exists." },
            { "Раскладка значков", "Icon layout" },
            { "Раскладка значков сохранена: ", "Icon layout saved: " },
            { "Снимок рабочего стола: ", "Desktop screenshot: " },
            { "есть", "yes" },
            { "Сохраняю значки и снимок рабочего стола...", "Saving icons and desktop screenshot..." },
            { "Ошибка сохранения значков: ", "Error saving icons: " },
            { "Снимок рабочего стола (все мониторы) сохранён: ", "Desktop screenshot (all monitors) saved: " },
            { "Значки и снимок рабочего стола сохранены: ", "Icons and desktop screenshot saved: " },
            { "Раскладка значков сохранена, снимок стола не удался: ", "Icon layout saved, screenshot failed: " },
            { "Не удалось сохранить раскладку значков: ", "Failed to save icon layout: " },
            { "{0} из {1} мониторов", "{0} of {1} monitors" },
            { "мониторов, включено:", "monitors, enabled:" },
            { "Приложение запущено.", "Application started." },
            { "Автозапуск", "Autostart" },
            { "Тема", "Theme" },
            { "Язык", "Language" },
            { "Посмотреть...", "Open folder..." },
            // Сообщения журнала и строки состояния, которые раньше были хардкодом.
            { "Не удалось загрузить снимок стола: ", "Failed to load desktop screenshot: " },
            { "Не удалось открыть снимок стола: ", "Failed to open desktop screenshot: " },
            { "Не удалось получить список мониторов (MultiMonitorTool не найден?).", "Could not get monitor list (MultiMonitorTool not found?)." },
            { "Не удалось перенести ", "Failed to move " },
            { "Не удалось получить текущее состояние мониторов.", "Could not get current monitor state." },
            { "» из текущего состояния мониторов.", "» from current monitor state." },
            { "Применение уже выполняется, подождите.", "An apply is already running, please wait." },
            { "Готово: ", "Done: " },
            { "Экспортировано: ", "Exported: " },
            { "Ошибка экспорта: ", "Export error: " },
            { "Импортировано: ", "Imported: " },
            { "Ошибка импорта: ", "Import error: " },
            { "Значки сохранены в: ", "Icons saved to: " },
            { "Значки загружены из: ", "Icons loaded from: " },
            { "Ошибка загрузки значков: ", "Icon load error: " },
            { "У выбранной раскладки нет сохранённых значков.", "The selected layout has no saved icons." },
            { "Значки импортированы из раскладки «", "Icons imported from layout «" },
            { "» (без применения)", "» (not applied)" },
            { " (снимок раскладки отсутствует)", " (layout screenshot missing)" },
            { "Ошибка импорта значков: ", "Icon import error: " },
            { "Снимок стола не удался", "Screenshot failed" },
            { "Снимок стола не удался (значки сохранены)", "Screenshot failed (icons saved)" },
            { "Значки сохранены, создание снимка запрещено", "Icons saved, screenshot creation forbidden" },
            { "Запретить создание скриншотов", "Forbid screenshot creation" },
            { "Удалить скриншоты", "Delete screenshots" },
            { "Удалить все сохранённые скриншоты?", "Delete all saved screenshots?" },
            { "Удалено снимков: ", "Screenshots deleted: " },
            { "Раскладка сохранена: ", "Layout saved: " },
            { "Ошибка копирования значков: ", "Icon copy error: " },
            { "Раскладка значков загружена: ", "Icon layout loaded: " },
            { "Раскладка значков переименована: ", "Icon layout renamed: " },
            { "Ошибка переименования: ", "Rename error: " },
            { "Ошибка изменения раскладки окон: ", "Window layout edit error: " },
            { "Раскладка «", "Layout «" },
            { "Раскладка значков привязана: ", "Icon layout bound: " },
            { "Ошибка привязки: ", "Bind error: " },
            { "Раскладка значков удалена: ", "Icon layout deleted: " },
            { "Ошибка удаления: ", "Delete error: " },
            { "Автозапуск включён.", "Autostart enabled." },
            { "Автозапуск отключён.", "Autostart disabled." },
            { "Ошибка открытия папки: ", "Folder open error: " },
            { "Ошибка открытия снимка: ", "Screenshot open error: " },
            { "Не удалось получить список мониторов.", "Could not get monitor list." },
            { "Схема обновлена (", "Layout updated (" },
            { "Имя монитора ", "Monitor name " },
            { "Разрешение ", "Resolution " },
            { "Масштаб ", "Scale " },
            { "Позиция ", "Position " },
            { "» переименован в «", "» renamed to «" },
            { "Не удалось сохранить схему: ", "Failed to save layout: " },
            { "» перезаписан схемой редактора.", "» overwritten by editor layout." },
            { "Сначала нажмите «Обновить», чтобы загрузить схему.", "Press Refresh first to load the layout." },
            { "». Мониторы не изменены.", "». Monitors were not changed." },
            { "Применение схемы уже выполняется, подождите.", "A layout apply is already running, please wait." },
            { "Сначала нажмите «Обновить», чтобы захватить мониторы.", "Press Refresh first to capture monitors." },
            { "Применяю схему...", "Applying layout..." },
            { "Схема применена и проверена по текущему состоянию мониторов.", "Layout applied and verified against current monitor state." },
            { "Схема применена (проверено).", "Layout applied (verified)." },
            { "НЕ УДАЛОСЬ применить схему: Windows отклонил изменение. Попробуйте ещё раз или отключите/включите монитор в настройках Windows.", "FAILED to apply layout: Windows rejected the change. Try again or disable/enable the monitor in Windows settings." },
            { "ОШИБКА: схема не применилась", "ERROR: layout was not applied" },
            { "Притянуто для касания: ", "Pulled into contact: " },
            { "». Текущие мониторы не изменены.", "». Current monitors were not changed." },
            { " (не применена)", " (not applied)" },
            { "Выберите раскладку значков для просмотра и загрузки", "Select an icon layout to view and load" },
            // Вкладка «Настройки» (Task 2).
            { "Настройки", "Settings" },
            { "Программа", "Program" },
            { "Разработчик", "Developer" },
            { "Метки", "Marks" },
            { "Открыть папку", "Open folder" },
            { "Открыть журнал", "Open log" },
            { "Показать журнал", "Show log" },
            { "Скрыть журнал", "Hide log" },
            { "Очистить журнал", "Clear log" },
            { "О программе", "About" },
            { "Внешний вид", "Appearance" },
            { "Система", "System" },
            { "Журнал", "Log" },
            { "Тёмная", "Dark" },
            { "Светлая", "Light" },
            { "Версия", "Version" },
            { "Дата сборки", "Build date" },
            { "Дата", "Date" },
            { "Дни недели", "Weekdays" },
            { "Каждый день", "Every day" },
            { "Путь программы", "Program path" },
            { "Путь журнала", "Log path" },
            // Этап 58: акцентный цвет и плотность списков.
            // Этап 57: строка состояния.
            { "Показывать строку состояния", "Show status bar" },
            { "Сегодня", "Today" },
            { "Акцентный цвет:", "Accent color:" },
            { "Плотность списков:", "List density:" },
            { "Синий", "Blue" },
            { "Бирюзовый", "Teal" },
            { "Зелёный", "Green" },
            { "Янтарный", "Amber" },
            { "Красный", "Red" },
            { "Графит", "Graphite" },
            { "Компактно", "Compact" },
            { "Просторно", "Spacious" },
            { "Предпросмотр", "Preview" },
            { "Список и главная кнопка", "List and primary button" },
            { "Офис", "Office" },
            { "Дом", "Home" },
            { "Учёба", "Study" },
            { "Схема · Значки · Окна", "Layout · Icons · Windows" },
            { "Схема · Значки", "Layout · Icons" },
            // ToolTip-строки MainWindow.xaml и хардкоды диалогов/просмотра снимков.
            { "Отключите, чтобы снимок стола был виден без подписей", "Turn off to show the desktop screenshot without labels" },
            { "Нажмите, чтобы открыть снимок рабочего стола полностью", "Click to open the desktop screenshot full size" },
            { "Сбросить масштаб схемы на автоматический (вмещение всех мониторов)", "Reset layout zoom to automatic (fit all monitors)" },
            { "При отпускании монитор точно выравнивает края и центры по соседям; зазоры и наложения недопустимы всегда", "On release, a monitor snaps its edges and centers to neighbours; gaps and overlaps are always disallowed" },
            { "Выберите раскладку окон для просмотра и загрузки", "Select a window layout to view and load" },
            { "Показать историю событий", "Show event history" },
            { "Очистить историю событий", "Clear event history" },
            { "перетащите — переместить монитор", "drag to move a monitor" },
            { "перетащите поле — сдвинуть схему", "drag the field to move the layout" },
            { "колёсико — масштаб", "mouse wheel to zoom" },
            { "Shift — без точного выравнивания", "Shift — no snapping" },
            { "Ctrl+стрелки — 1px", "Ctrl+arrows — 1px" },
            { "стрелки — 10px", "arrows — 10px" },
            { "Двойной щелчок удаляет время", "Double-click removes the time" },
            { "Режим питания:", "Power mode:" },
            { "Монитор:", "Monitor:" },
            { "Процесс:", "Process:" },
            { "Заголовок", "Title" },
            { "Открыть и переместить", "Open and move" },
            { "Только переместить", "Move only" },
            { "Отметьте окна, которые нужно сохранить:", "Select the windows to save:" },
            { "Сохранить выбранные", "Save selected" },
            { "Основной", "Primary" },
            { "Название содержит недопустимые для имени файла символы.", "The name contains characters invalid in a file name." },
            { "Выберите основной монитор среди включённых.", "Select a primary monitor among the enabled ones." },
            { "Имя содержит недопустимые для файла символы.", "The name contains characters invalid in a file name." },
            { "уже существует — будет создана копия", "already exists — a copy will be created" },
            { "Не удалось загрузить снимок: ", "Failed to load screenshot: " },
            { "Показать границы мониторов поверх снимка", "Show monitor bounds over the screenshot" },
            { "Для этой схемы нет данных о мониторах (.cfg)", "No monitor data for this scheme (.cfg)" },
            { "Показать пиксели, отличающиеся от второго снимка", "Show pixels differing from the second screenshot" },
            { "Прозрачность второго снимка", "Opacity of the second screenshot" },
            { "Скопировать снимок в буфер обмена (Ctrl+C)", "Copy screenshot to clipboard (Ctrl+C)" },
            { "Не удалось скопировать снимок: ", "Failed to copy screenshot: " },
            // Ключи, добавленные другими потоками после начала работы (App, Backup).
            { "Не удалось включить фоновый режим в этой сессии. Перезапустите программу.", "Could not enable background mode in this session. Restart the application." },
            { "Архив уже существует. Заменить его?", "The archive already exists. Replace it?" },
            { "Импортировать данные из архива?\nПеред импортом текущие данные будут сохранены в отдельную папку.\nПо умолчанию существующие файлы не перезаписываются.", "Import data from the archive?\nCurrent data will be saved to a separate folder first.\nExisting files are not overwritten by default." },
            { "Заменить настройки из архива?\nСуществующие файлы будут заменены, включая горячие клавиши и события.\nПри ошибке импорт будет откачен.", "Replace settings from the archive?\nExisting files will be replaced, including hotkeys and events.\nA failed import will be rolled back." },
            // Предпросмотр профиля: предупреждение и результат снимка (UX-пакет 30.11.2026).
            { "Сделать скриншот", "Take screenshot" },
            { "Для корректного отображения предпросмотра лучше сначала применить профиль", "To display the preview correctly, apply the profile first" },
            { "Продолжить", "Continue" },
            { "Выберите категорию для снимка.", "Select a category for the screenshot." },
            { "Создание скриншотов запрещено в настройках.", "Screenshot creation is disabled in the settings." },
            { "Снимаю предпросмотр...", "Capturing preview..." },
            { "Снимок предпросмотра сохранён: ", "Preview screenshot saved: " },
            { "Не удалось сохранить снимок предпросмотра.", "Could not save the preview screenshot." },
            // Вкладка «Подключение» и демо-режим (0.3.0.0b).
            { "Код для телефона", "Code for phone" },
            { "Копировать код", "Copy code" },
            { "Нажмите «Показать код»", "Click \"Show code\"" },
            { "Нажмите «Показать код», затем отсканируйте QR или вставьте код в приложении на телефоне. IP и порт вводить не нужно.", "Click \"Show code\", then scan the QR or paste the code in the phone app. No IP or port entry is needed." },
            { "Нет активного подключения", "No active connection" },
            { "Нет данных", "No data" },
            { "Обновить список", "Refresh list" },
            { "Отсканируйте QR-код камерой телефона или скопируйте код и вставьте в Android-приложении.", "Scan the QR code with your phone camera or copy the code and paste it into the Android app." },
            { "Показать код", "Show code" },
            { "Тест (ПК)", "Test (PC)" },
            { "Устройство не выбрано", "No device selected" }
        };

        // Ключи вкладки «Настройки» с отложенным применением. Индексатор (не Add)
        // выбран намеренно: «Применить» уже есть в словаре, повторная запись
        // тем же значением безопасна и не выбросит исключение о дубликате ключа.
        static Loc()
        {
            En["Тема:"] = "Theme:";
            En["Язык:"] = "Language:";
            En["Русский"] = "Russian";
            En["English"] = "English";
            En["Системная"] = "System (theme)";
            En["Системный"] = "System (language)";
            En["Применить"] = "Apply";
            En["Повторить"] = "Repeat";
            En["Повтор"] = "Repeat";
            En["Применение отменено"] = "Apply cancelled";
            En["Ничего не изменено. Исправьте и повторите:"] = "Nothing was changed. Fix and try again:";
            En["Понятно"] = "OK";
            En["Мониторы"] = "Monitors";
            En["Значки"] = "Icons";
            En["Окна"] = "Windows";
            En["Монитор не подключён: "] = "Monitor not connected: ";
            En["Раскладка значков не найдена: "] = "Icon layout not found: ";
            En["Файл раскладки значков не найден: "] = "Icon layout file not found: ";
            En["Раскладка значков повреждена: "] = "Icon layout is corrupted: ";
            En["Раскладка окон не найдена: "] = "Window layout not found: ";
            En["Значки пропущены: мониторы не применились"] = "Icons skipped: monitors were not applied";
            En["Окна пропущены: мониторы не применились"] = "Windows skipped: monitors were not applied";
            En["Изменений не требуется."] = "No changes required.";
            En["Показать план"] = "Show plan";
            En["Проверить все схемы"] = "Check all schemes";
            En["Проверено схем: "] = "Schemes checked: ";
            En["готово"] = "ready";
            En["замечаний"] = "warnings";
            En["ошибок"] = "errors";
            En["Схема"] = "Scheme";
            En["Файл схемы не найден: "] = "Scheme file not found: ";
            En["Файл схемы не читается: "] = "Scheme file is unreadable: ";
            En["Порт: "] = "Port: ";
            En[" Гц"] = " Hz";
            En["Применяю…"] = "Applying…";
            En["Применяю: "] = "Applying: ";
            En["занято"] = "busy";
            En["Только чтение"] = "Read-only";
            En["Режим только чтение: изменение запрещено"] = "Read-only mode: changes are disabled";
            En["Режим только чтение переключён (демо)."] = "Read-only mode toggled (demo).";
            En["Пауза автоматизации"] = "Automation pause";
            En["15 минут"] = "15 minutes";
            En["30 минут"] = "30 minutes";
            En["15 минут (осталось "] = "15 minutes (left ";
            En["30 минут (осталось "] = "30 minutes (left ";
            En[" мин)"] = " min)";
            En["До снятия вручную"] = "Until resumed";
            En["Снять паузу"] = "Resume automation";
            En["Автоматизация на паузе"] = "Automation paused";
            En["до"] = "until";
            En["до снятия"] = "until resumed";
            En["Гостевой режим"] = "Guest mode";
            En["Гостевой режим: "] = "Guest mode: ";
            En["1 час"] = "1 hour";
            En["2 часа"] = "2 hours";
            En["До выхода из системы"] = "Until sign-out";
            En["до выхода из системы"] = "until sign-out";
            En["Вернуть сейчас"] = "Return now";
            En["Вернуть гостевой режим"] = "End guest mode";
            En["Гостевой режим завершён."] = "Guest mode ended.";
            En["Только чтение"] = "Read-only";
            En["Запретить создание, изменение, дублирование, удаление и импорт записей"] = "Forbid creating, modifying, duplicating, deleting and importing records";
            En["План применения"] = "Apply plan";
            En["Ничего не изменяется, пока вы не нажмёте «Применить»."] = "Nothing changes until you press Apply.";
            En["План применения — профиль «"] = "Apply plan — profile “";
            En["План применения — схема «"] = "Apply plan — scheme “";
            En["План применения — значки «"] = "Apply plan — icons “";
            En["План применения — окна «"] = "Apply plan — windows “";
            En["Схема «"] = "Scheme “";
            En["Расположение: "] = "Layout: ";
            En["Яркость: применить значения схемы"] = "Brightness: apply scheme values";
            En["Затемнение: применить значения схемы"] = "Dimming: apply scheme values";
            En["уже совпадают"] = "already match";
            En["восстановить"] = "restore";
            En["позиций"] = "positions";
            En["уже на месте"] = "already placed";
            En["переместить"] = "move";
            En["переместить окон: "] = "move windows: ";
            En["окон"] = "windows";
            En["Нет действий для применения."] = "No actions to apply.";
            En["Предпроверка: применение будет отменено:"] = "Precheck: apply will be cancelled:";
            En["Позиций"] = "Positions";
            En["Повтор применения: "] = "Repeat apply: ";
            En["Повтор применения запущен: "] = "Repeat apply started: ";
            En["Повтор не выполнен."] = "Repeat not performed.";
            En["Отменить: "] = "Undo: ";
            En["Отменено: "] = "Undone: ";
            En["профиль"] = "profile";
            En["схема"] = "scheme";
            En["значки"] = "icons";
            En["окна"] = "windows";
            En["раскладка"] = "layout";
            En["Настройки применены."] = "Settings applied.";
            En["Изменения не применены."] = "Changes were not applied.";
            En["Экспорт данных…"] = "Export data…";
            En["Импорт данных…"] = "Import data…";
            En["Открывать приложения"] = "Open apps";

            // Вкладка «Сценарии» / колонка «События» (Task 5). Ключи «Создать»,
            // «Изменить», «Дублировать», «Удалить», «Из пресета», сообщения
            // Validate, «Применение уже выполняется...» и «Горячая клавиша»
            // уже переведены выше и здесь не повторяются.
            En["Правила"] = "Rules";
            En["Повтор"] = "Repeat";
            En["Выберите дату — без неё событие не сохранится"] = "Choose a date — the event will not be saved without it";
            En["Событие сработает один раз "] = "The event will run once on ";
            En["История"] = "History";
            En["Очистить историю"] = "Clear history";
            En["Нет доступных триггеров"] = "No triggers available";
            En["Неизвестное событие"] = "Unknown event";
            En["Событие"] = "Event";
            En["Применено"] = "Applied";
            En["Не удалось"] = "Failed";
            En["Тип события:"] = "Event type:";
            // В XAML написано «применён» (ё); оставляем и вариант из ТЗ без ё.
            En["При выбранном событии будет применён пресет и/или значки."] = "The selected event will apply a preset and/or icons.";
            En["При выбранном событии будет применен пресет и/или значки."] = "The selected event will apply a preset and/or icons.";
            En["Включено"] = "Enabled";
            En["Удалено правило события: "] = "Event rule deleted: ";
            En["Выберите правило события."] = "Select an event rule.";
            En["Удалить правило «"] = "Delete rule «";
            En["Правило события создано"] = "Event rule created";
            En["Правило события изменено"] = "Event rule changed";
            En["Правила событий сохранены"] = "Event rules saved";
            En["Очистить"] = "Clear";
            En["Очистить историю событий?"] = "Clear event history?";
            En["История событий очищена"] = "Event history cleared";
            // Плитки предпросмотра (проверка GUI 26.11.2026).
            En["Основной"] = "Primary";
            En["ВЫКЛЮЧЕН"] = "OFF";
            En["Нажмите «Добавить», чтобы добавить время"] = "Click \"Add\" to add a time";
            En["Правило события включено"] = "Event rule enabled";
            En["Правило события отключено"] = "Event rule disabled";

            // Новые типы триггеров (задача 1) и подписи их редакторов (задачи 4-13).
            // Ключи пяти удалённых старых типов не возвращаются: «Устройство» здесь —
            // новый тип верхнего уровня из задачи 1, а не прежний тип «Устройство».
            En["Расписание"] = "Schedule";
            En["Простой"] = "Idle";
            En["Бездействие"] = "Idle";
            En["Питание"] = "Power";
            En["Монитор"] = "Monitor";
            En["Запуск приложения"] = "Application launch";
            En["По расписанию"] = "By schedule";
            En["Подключение монитора"] = "Monitor connection";
            En["Подключение телефона"] = "Phone connection";
            En["Подключение"] = "Connect";
            En["Отключение"] = "Disconnect";
            En["Оба"] = "Both";
            En["Подключить"] = "Connect";
            En["Отключить"] = "Disconnect";
            En["Состояние подключения"] = "Connection status";
            En["Не подключено"] = "Not connected";
            En["Подключено"] = "Connected";
            En["Адрес телефона (IP)"] = "Phone address (IP)";
            En["Порт"] = "Port";
            En["Обновить"] = "Refresh";
            En["Устройства"] = "Devices";
            En["Параметры подключения"] = "Connection settings";
            En["Имя устройства"] = "Device name";
            En["Состояние"] = "Status";
            En["Последний сеанс"] = "Last session";
            En["Режим"] = "Mode";
            En["Локальная сеть (LAN)"] = "Local network (LAN)";
            En["QR-подключение (MVP)"] = "QR pairing (MVP)";
            En["Показать QR-код"] = "Show QR code";
            En["Копировать данные"] = "Copy data";
            En["Данные скопированы"] = "Data copied";
            En["Некорректный порт"] = "Invalid port";
            En["Устройство подключено"] = "Device connected";
            En["Устройство отключено"] = "Device disconnected";
            En["Ошибка подключения"] = "Connection error";
            En["Ошибка отключения"] = "Disconnect error";
            En["Статус подключения обновлён"] = "Connection status refreshed";
            En["Ошибка обновления"] = "Refresh error";
            En["Ошибка выбора устройства"] = "Device selection error";
            En["Ошибка подготовки QR"] = "QR preparation error";
            En["Не удалось скопировать"] = "Copy failed";
            En["Ошибка вкладки подключения"] = "Connection tab error";
            En["QR payload готов (MVP)"] = "QR payload ready (MVP)";
            En["Тест-клиент (ПК)"] = "Test client (PC)";
            En["Для быстрого подключения телефон сканирует QR-код с адресом ПК и токеном pairing. Полная реализация QR/сканирования — в срезе 129.3 (Android MVP)."] = "For quick pairing, the phone scans a QR code with the PC address and pairing token. Full QR/scanning implementation is planned for slice 129.3 (Android MVP).";
            En["Состояние:"] = "State:";
            En["Запуск"] = "Start";
            En["Закрытие"] = "Stop";

            En["Время"] = "Time";
            En["Добавить время"] = "Add time";
            En["Минут"] = "Minutes";
            // Единицы простоя из селектора EventDialog: «Секунд:»/«Минут:».
            // Старые ключи «Минут», «Секунды», «Минуты» выше/ниже оставлены для обратной совместимости.
            En["Секунды"] = "Seconds";
            En["Минуты"] = "Minutes";
            En["Секунд:"] = "Seconds";
            En["Минут:"] = "Minutes";
            En["Режим питания"] = "Power mode";
            En["От сети"] = "On AC power";
            En["От батареи"] = "On battery";
            En["Меньше"] = "Below";
            En["Больше"] = "Above";
            En["Условие заряда"] = "Charge condition";
            En["Процент заряда"] = "Charge percentage";
            En["Введите процент 0–100"] = "Enter percent 0-100";
            En["Процесс"] = "Process";
            En["Задержка, сек."] = "Delay, sec.";
            En[" сек"] = " sec";
            En[" мин"] = " min";

            // Сообщения валидации из задачи 1. Остальные уже переведены выше.
            En["Задержка не может быть отрицательной"] = "Delay cannot be negative";
            En["Укажите время в формате ЧЧ:ММ"] = "Specify time in HH:MM format";
            En["Время ЧЧ:ММ: час 0–23, минуты 0–59"] = "Time HH:MM: hour 0-23, minute 0-59";
            En["Недопустимый формат времени"] = "Invalid time format";
            En["Другое окно приложения уже закрывается. Повторите запуск."] = "Another application window is closing. Try again.";
            En["Укажите простой от 1 до 1440 минут"] = "Specify idle time from 1 to 1440 minutes";
            En["Некорректные настройки питания"] = "Invalid power settings";
            En["Выберите монитор"] = "Select a monitor";
            En["не подключён"] = "not connected";
            En["Укажите имя процесса"] = "Specify a process name";
            En["Режим:"] = "Mode:";
            En["Выберите пресет, значки или окна"] = "Select a preset, icons or windows";
            En["Окна не найдена"] = "Window layout not found";
            En["Открытие"] = "Start";
            En["Закрытие"] = "Stop";
            En["Произошла непредвиденная ошибка. Подробности записаны в лог:\n"] = "An unexpected error occurred. Details are written to the log:\n";
            En["Ошибка Desktop Schematics"] = "Desktop Schematics error";

            // Пункт 8: недостающие точные ключи диалогов, трея и частых статусов.
            // Имена пользовательских данных («Все три», «Для стриминга» и т.п.)
            // намеренно отсутствуют: Loc.T должен возвращать их как есть.
            En["Профиль"] = "Profile";
            En["Повтор:"] = "Repeat:";
            En["Время:"] = "Time:";
            En["Условие заряда:"] = "Charge condition:";
            En["Задержка:"] = "Delay:";
            En["сек."] = "sec.";
            En["Отдельно"] = "Separately";
            En["Выбрать дни"] = "Choose days";
            En["Один раз"] = "Once";
            En["Показать:"] = "Show:";
            En["Показать"] = "Show";
            En["Сбросить"] = "Reset";
            En["Масштаб:"] = "Zoom:";
            En["Работать в фоне"] = "Run in background";
            En["Имя профиля:"] = "Profile name:";
            En["Выберите раскладку"] = "Select a layout";
            En["Яркость"] = "Brightness";
            En["Затемнение"] = "Dimming";
            En["Поддерживает яркость"] = "Supports brightness";
            En["Раскладки"] = "Layouts";
            En["Действие"] = "Action";
            En["Объект"] = "Target";
            En["Новый"] = "New";
            En["значки из схемы"] = "icons from scheme";
            En["Новый профиль"] = "New profile";
            En["Новая схема"] = "New scheme";
            En["Новые значки"] = "New icon layout";
            En["Новые окна"] = "New window layout";
            En["новая"] = "new";
            En["Перезапишет «"] = "Overwrites «";
            En["применит "] = "applies ";
            En["применит профиль «"] = "applies profile «";
            En["схему «"] = "scheme «";
            En["значки «"] = "icon layout «";
            En["окна «"] = "window layout «";
            En["сохранит профиль «"] = "saves profile «";
            En["сохранит схему «"] = "saves scheme «";
            En["Сохранено"] = "Saved";
            En["Не выбрано ни одной цели"] = "No target selected";
            En["Ошибка сохранения: "] = "Save error: ";
            En["Токены:"] = "Tokens:";
            En["Имя нового профиля"] = "New profile name";
            En["Имя новой схемы"] = "New scheme name";
            En["Имя новых значков"] = "New icon layout name";
            En["Имя новых окон"] = "New window layout name";
            En["Позиция X"] = "Position X";
            En["Позиция Y"] = "Position Y";
            En["Сохранить (демо)"] = "Save (demo)";
            En["Только демо-данные"] = "Demo data only";
            En["Частота (Гц)"] = "Frequency (Hz)";
            En["Выбор окон"] = "Choose windows";
            En["Выберите профиль."] = "Select a profile.";
            En["Выберите профиль"] = "Select a profile";
            En["Выберите, что применять при срабатывании события."] = "Select what to apply when the event fires.";
            En["Да"] = "Yes";
            En["Нет"] = "No";

            // Фрагменты составных сообщений статуса (см. MsgFragments).
            En["Схема обновлена ("] = "Layout updated (";
            En[" мониторов"] = " monitors";
            En[", выключено: "] = ", disabled: ";
            En[" (выключено: "] = " (disabled: ";
            En[")."] = ").";
            En["Захвачено мониторов: "] = "Captured monitors: ";
            En["В схеме нет сохранённых мониторов."] = "The scheme has no saved monitors.";

            // Частые статусы схем, профилей и раскладок.
            En["Схема не найдена: "] = "Scheme not found: ";
            En["Схема загружена: "] = "Scheme loaded: ";
            En["Схема сохранена: "] = "Scheme saved: ";
            En["Схема создана: "] = "Scheme created: ";
            En["Схема скопирована: "] = "Scheme duplicated: ";
            En["Схема переименована: "] = "Scheme renamed: ";
            En["Схема удалена: "] = "Scheme deleted: ";
            En["Не удалось дублировать схему: "] = "Could not duplicate scheme: ";
            En["Не удалось удалить схему: "] = "Could not delete scheme: ";
            En["Сначала выберите схему в списке."] = "Select a scheme from the list first.";
            En["Сохранение схемы"] = "Saving scheme";
            En["Удаление схемы"] = "Deleting scheme";
            En["Схема «"] = "Scheme «";
            En["Схема применена, но яркость выставить не удалось — проверьте поддержку DDC/CI или WMI."] = "Scheme applied, but brightness could not be set - check DDC/CI or WMI support.";
            En["Применить схему расположения? Позиции, ориентация и частота будут выставлены как в редакторе."] = "Apply the layout? Position, orientation and frequency will be set as in the editor.";
            En["Основной монитор"] = "Primary monitor";
            En["Ориентация:"] = "Orientation:";
            En["Частота (Гц):"] = "Frequency (Hz):";
            En["Разрешение:"] = "Resolution:";
            En["Режим"] = "Mode";
            En["Режим:"] = "Mode:";
            En["Расширение"] = "Extend";
            En["Зеркалирование другого монитора"] = "Mirror another monitor";
            En["Зеркало"] = "Mirror";
            En["Недопустимый источник зеркала"] = "Invalid mirror source";
            En["Состояние"] = "State";
            En["Позиция X:"] = "Position X:";
            En["Позиция Y:"] = "Position Y:";
            En["Тип: "] = "Type: ";
            En["Яркость ⓘ"] = "Brightness ⓘ";
            En["100 = скрыт"] = "100 = hidden";
            En["Вкл"] = "On";
            En["Выкл"] = "Off";
            En["Своё имя монитора (пусто = "] = "Custom monitor name (empty = ";
            En["(после «Применить»)"] = "(after Apply)";
            En["(притянуто к соседу)"] = "(snapped to neighbour)";
            En["% (после «Применить»)"] = "% (after Apply)";
            En["% (записано в настройки)"] = "% (saved to settings)";
            En["сброшено"] = "reset";
            En["яркость не применялась"] = "brightness was not applied";
            En["затемнение не применялось"] = "dimming was not applied";
            En["яркость и затемнение не применялись"] = "brightness and dimming were not applied";

            En["Расположение мониторов не совпадает: "] = "Monitor arrangement does not match: ";
            En["Расположение мониторов совпадает"] = "Monitor arrangement matches";
            En["Совместимость профиля"] = "Profile compatibility";
            En["Применить всё равно?"] = "Apply anyway?";
            En["Профиль не найден"] = "Profile not found";
            En["Профиль применён: "] = "Profile applied: ";
            En["Профиль: "] = "Profile: ";
            En["Выберите хотя бы одну категорию профиля"] = "Select at least one profile category";
            En["В профиле нет категорий для применения."] = "The profile has no categories to apply.";
            En["Нет применённых категорий"] = "No applied categories";
            En["Применение уже выполняется."] = "An apply is already running.";
            En["Удалить профиль «"] = "Delete profile «";
            En["Введите имя профиля"] = "Enter a profile name";
            En["Введите имя."] = "Enter a name.";
            En["Новое имя:"] = "New name:";
            En["Такое имя уже существует."] = "Such a name already exists.";

            En["Раскладка значков не найдена."] = "Icon layout not found.";
            En["Удалить раскладку значков «"] = "Delete icon layout «";
            En["Ошибка DesktopOK: "] = "DesktopOK error: ";
            En["Ошибка снимка: "] = "Screenshot error: ";
            En["Раскладка значков скопирована: "] = "Icon layout copied: ";
            En["Раскладка окон скопирована: "] = "Window layout copied: ";
            En["Ошибка копирования окон: "] = "Window copy error: ";
            En["Ошибка обновления меток: "] = "Label update error: ";
            En["Ошибка открытия журнала: "] = "Log open error: ";
            En["Ошибка очистки журнала: "] = "Log clear error: ";
            En["Показать правила событий"] = "Show event rules";
            En["Нет ни схем, ни значков, ни профилей"] = "No schemes, icons or profiles";
            En["Ошибка: "] = "Error: ";
            En["ОШИБКА: "] = "ERROR: ";
            En["Профиль (трей): "] = "Profile (tray): ";
            En["DesktopOK icons: "] = "DesktopOK icons: ";
            En["Windows: "] = "Windows: ";
            En["Снимок конфигурации схемы отсутствует"] = "No scheme configuration screenshot";
            En["нет снимка конфигурации (.cfg)"] = "no configuration screenshot (.cfg)";
            En["ID монитора"] = "Monitor ID";
            En["Короткий ID монитора"] = "Short monitor ID";
            En["Название монитора"] = "Monitor name";
            En["Серийный номер монитора"] = "Monitor serial number";
            En["Монитор"] = "Monitor";
            En["Позиция"] = "Position";
            En["Разрешение"] = "Resolution";
            En["Ориентация"] = "Orientation";
            En["Частота"] = "Frequency";
            En["Активен"] = "Active";
            En["Отключён"] = "Disabled";
            En["Отключен"] = "Disabled";
            En["Имя"] = "Name";
            En["значки"] = "icons";
            En["окна"] = "windows";
            En["Применить профиль"] = "Apply profile";
            En["Сохранить профиль"] = "Save profile";
            En["Применить раскладку"] = "Apply layout";
            En["Сохранить раскладку"] = "Save layout";
            En["Изменить яркость"] = "Change brightness";
            En["Поддерживаются"] = "Supported";

            En["Действие:"] = "Action:";
            En["Выберите действие при срабатывании события."] = "Choose the action for this event.";
            En["Такое событие уже есть"] = "This event already exists";
            En["Выберите хотя бы одну категорию"] = "Select at least one category";
            En["Укажите шаблон имени"] = "Enter a name template";
            En["Некорректное значение изменения"] = "Invalid change value";
            En["Выберите профиль"] = "Select a profile";
            En["Профиль не найден"] = "Profile not found";
            En["Выберите раскладку"] = "Select a layout";

            En["Выберите монитор"] = "Select a monitor";
            En["Яркость"] = "Brightness";
            En["Затемнение"] = "Dimming";
            En["Добавить"] = "Add";
            En["Мониторы"] = "Monitors";
            En["(нет мониторов)"] = "(no monitors)";
            En["схема"] = "scheme";
            En["ВНИМАНИЕ: состояние не совпало со схемой"] = "WARNING: state does not match the scheme";

            // Поток F: точные ключи для MainWindow.xaml и MainWindow.*.cs.
            En["Выберите профиль для просмотра и применения"] = "Select a profile to view and apply";
            En["Выберите раскладку и нажмите «Применить», чтобы применить значки к рабочему столу."] = "Select a layout and click Apply to apply icons to the desktop";
            En["Загрузить выбранную схему в редактор, не применяя её к мониторам"] = "Load the selected layout into the editor without applying it to the monitors";
            En["Яркость — применять яркость из схемы профиля"] = "Brightness — apply brightness from the profile layout";
            En["Затемнение — применять затемнение из схемы профиля"] = "Dimming — apply dimming from the profile layout";
            En["Схема — применять схему из профиля"] = "Layout — apply the layout from the profile";
            En["Яркость — применять яркость из выбранной схемы профиля"] = "Brightness - apply brightness from the selected profile scheme";
            En["Затемнение — применять затемнение из выбранной схемы профиля"] = "Dimming - apply dimming from the selected profile scheme";
            En["Раскладка — применять расположение мониторов из схемы профиля"] = "Layout - apply monitor arrangement from the profile scheme";
            En["Значки — применять значки из профиля"] = "Icons — apply icons from the profile";
            En["Окна — применять окна из профиля"] = "Windows — apply windows from the profile";
            En["Применять яркость из схемы"] = "Apply brightness from the layout";
            En["Применять затемнение из схемы"] = "Apply dimming from the layout";
            En["Применить схему из редактора к мониторам"] = "Apply the layout from the editor to the monitors";
            En["Сохранить схему, не меняя расположение мониторов"] = "Save the layout without changing monitor positions";
            En["Масштаб: 100%"] = "Zoom: 100%";
            En["Снимок делается с отмеченными окнами; остальные окна на время съёмки сворачиваются."] = "The shot includes selected windows; other windows are minimized while capturing";
            En["\n\nПрименить всё равно?"] = "\n\nApply anyway?";
            En["  (выключено: "] = "  (disabled: ";
            En["  + выключение: "] = "  + disabled: ";
            En[" (копия)"] = " (copy)";
            En[" (после «Применить»)"] = " (after Apply)";
            En[" (притянуто к соседу)"] = " (snapped to neighbour)";
            En[". Мониторы не изменены."] = ". Monitors were not changed.";
            En["0°"] = "0°";
            En[": включена"] = ": enabled";
            En[": включено"] = ": enabled";
            En[": выключена"] = ": disabled";
            En[": выключено"] = ": disabled";
            En["» загружена в редактор. Мониторы не изменены."] = "» loaded into the editor. Monitors were not changed.";
            En["» перезаписана схемой редактора."] = "» overwritten by the editor layout.";
            En["»?\nРасположение мониторов не будет изменено."] = "»?\nMonitor positions will not change.";
            En["»? Файлы схемы будут удалены."] = "»? Its files will be deleted.";
            En["Архив данных (*.zip)|*.zip"] = "Data archive (*.zip)|*.zip";
            En["Затемнение "] = "Dimming ";
            En["Масштаб: "] = "Zoom: ";
            En["Не удалось импортировать данные: "] = "Could not import data: ";
            En["Не удалось применить профиль"] = "Could not apply the profile";
            En["Не удалось экспортировать данные: "] = "Could not export data: ";
            En["Сохранить схему «"] = "Save layout «";
            En["Схема применена; "] = "Layout applied; ";
            En["Схема применена; яркость не выставлена."] = "Layout applied; brightness not set.";
            En["Удалить схему «"] = "Delete layout «";
            En["Яркость "] = "Brightness ";
            En["не поддерживается"] = "not supported";
            En["Нет данных о мониторах: "] = "No monitor data: ";

            // «Добавить» любой локальный файл (окно «Выбор окон»).
            // Точечно добавлены; существующие блоки (в т.ч. этапы 116/119) не трогаем;
            // дефолты lang/theme = system сохранены. «Добавить»/«Отмена» уже есть выше.
            En["Путь к файлу:"] = "File path:";
            En["Обзор…"] = "Browse…";
            En["Или перетащите сюда"] = "Or drag it here";
            En["Добавить любой локальный файл"] = "Add any local file";
            En["Добавить файл по пути"] = "Add file by path";
            En["Исполняемые и сценарии (*.exe;*.bat;*.cmd;*.ps1;*.lnk)|*.exe;*.bat;*.cmd;*.ps1;*.lnk"] = "Executables and scripts (*.exe;*.bat;*.cmd;*.ps1;*.lnk)|*.exe;*.bat;*.cmd;*.ps1;*.lnk";
            En["Открыть выбор файла"] = "Choose a file";
            En["—"] = "—";
        }

        public static string T(string ru)
        {
            if (ru == null) return null;
            if (!AppSettings.English) return ru;
            string en;
            return En.TryGetValue(ru, out en) ? en : ru;
        }

        // Явно перечисленные фрагменты составных сообщений. Раньше перевод шёл
        // подстрочным поиском по ВСЕМ ключам En: короткие «Вс», «да», «из»
        // портили обычные русские слова («Sunе tri», «уyesлены», «реyesктор»).
        // Теперь подстрочно переводятся только эти безопасные куски, каждый из
        // которых содержит пробел/пунктуацию и не является словом пользователя.
        static readonly string[] MsgFragments = new string[]
        {
            "Схема обновлена (",
            "Захвачено мониторов: ",
            ", выключено: ",
            " (выключено: ",
            " мониторов",
            ")."
        };

        // Переводит сообщения лога/статуса. Сначала ищет целую строку; составные
        // сообщения собираются только из явно разрешённых фрагментов выше.
        public static string Msg(string s)
        {
            if (s == null) return null;
            if (!AppSettings.English) return s;
            string en;
            if (En.TryGetValue(s, out en)) return en;
            string result = s;
            for (int i = 0; i < MsgFragments.Length; i++)
            {
                string fragment = MsgFragments[i];
                if (En.TryGetValue(fragment, out en))
                    result = result.Replace(fragment, en);
            }
            return result;
        }
    }

    // Применяет словарь ко всем текстовым элементам дерева. Используется один раз
    // после InitializeComponent и при смене языка — править каждый XAML- текст не нужно.
    public static class Localizer
    {
        public static void Apply(DependencyObject root)
        {
            if (root == null) return;
            var visited = new HashSet<DependencyObject>();
            if (!visited.Add(root)) return;
            Walk(root, visited);
        }

        // Обход с visited-set: повторный Apply не должен снимать привязки, а
        // ToolTip.Content может ссылаться на владельца (цикл) — такой узел пропускаем.
        static void Walk(DependencyObject node, HashSet<DependencyObject> visited)
        {
            Translate(node);
            var count = VisualTreeHelper.GetChildrenCount(node);
            for (int i = 0; i < count; i++)
            {
                var child = VisualTreeHelper.GetChild(node, i);
                if (visited.Add(child)) Walk(child, visited);
            }
            // Закрытые ComboBox/Menu не открывают свои элементы в visual tree:
            // обходим Items явно, иначе подписи выпадающих списков остаются RU.
            var itemsControl = node as ItemsControl;
            if (itemsControl != null)
            {
                foreach (object item in itemsControl.Items)
                {
                    var child = item as DependencyObject;
                    if (child != null && visited.Add(child)) Walk(child, visited);
                }
            }
            // Логические дети (ContextMenu, ToolTip и т.п. не всегда в visual tree).
            var fe = node as FrameworkElement;
            if (fe != null)
            {
                if (fe.ContextMenu != null && visited.Add(fe.ContextMenu)) Walk(fe.ContextMenu, visited);
                var tip = fe.ToolTip as ToolTip;
                if (tip != null)
                {
                    if (visited.Add(tip)) Walk(tip, visited);
                    if (tip.Content is DependencyObject)
                    {
                        var tipContent = (DependencyObject)tip.Content;
                        if (visited.Add(tipContent)) Walk(tipContent, visited);
                    }
                }
            }
        }

        // Привязанное значение принадлежит источнику данных, а не локализатору:
        // запись Loc.T поверх него снимает Binding и портит пользовательские данные.
        static bool HasBinding(DependencyObject obj, DependencyProperty prop)
        {
            return obj != null && System.Windows.Data.BindingOperations.GetBindingExpression(obj, prop) != null;
        }

        static void Translate(DependencyObject o)
        {
            // ToolTip может быть обычной строкой (ToolTipService/FrameworkElement.ToolTip),
            // а не элементом ToolTip — такой объект в visual tree не попадается.
            if (ToolTipService.GetToolTip(o) is string && !HasBinding(o, ToolTipService.ToolTipProperty))
                ToolTipService.SetToolTip(o, Loc.T((string)ToolTipService.GetToolTip(o)));

            var tb = o as TextBlock;
            if (tb != null)
            {
                // Многострочные подсказки собраны из Run; привязанные Run не трогаем.
                if (tb.Inlines.Count > 1)
                {
                    List<Inline> inlines = new List<Inline>(tb.Inlines);
                    foreach (Inline inline in inlines)
                    {
                        var run = inline as Run;
                        if (run == null || string.IsNullOrEmpty(run.Text)) continue;
                        if (HasBinding(run, Run.TextProperty)) continue;
                        run.Text = Loc.T(run.Text);
                    }
                }
                else if (!string.IsNullOrEmpty(tb.Text) && !HasBinding(tb, TextBlock.TextProperty))
                { tb.Text = Loc.T(tb.Text); return; }
            }
            var label = o as Label;
            if (label != null && label.Content is string && !HasBinding(label, Label.ContentProperty))
            { label.Content = Loc.T((string)label.Content); return; }
            var btn = o as Button;
            if (btn != null && btn.Content is string && !HasBinding(btn, Button.ContentProperty))
            { btn.Content = Loc.T((string)btn.Content); return; }
            var cb = o as CheckBox;
            if (cb != null && cb.Content is string && !HasBinding(cb, CheckBox.ContentProperty))
            { cb.Content = Loc.T((string)cb.Content); return; }
            var ci = o as ComboBoxItem;
            if (ci != null && ci.Content is string && !HasBinding(ci, ComboBoxItem.ContentProperty))
            { ci.Content = Loc.T((string)ci.Content); return; }
            var mi = o as MenuItem;
            if (mi != null && mi.Header is string && !HasBinding(mi, MenuItem.HeaderProperty))
            { mi.Header = Loc.T((string)mi.Header); return; }
            var ti = o as TabItem;
            if (ti != null && ti.Header is string && !HasBinding(ti, TabItem.HeaderProperty))
            { ti.Header = Loc.T((string)ti.Header); return; }
            var win = o as Window;
            if (win != null && !string.IsNullOrEmpty(win.Title) && !HasBinding(win, Window.TitleProperty))
            { win.Title = Loc.T(win.Title); return; }
            var tt = o as ToolTip;
            if (tt != null && tt.Content is string && !HasBinding(tt, ToolTip.ContentProperty))
            { tt.Content = Loc.T((string)tt.Content); return; }
            var sp = o as Separator;
            if (sp != null) return;
            var cp = o as ContentPresenter;
            if (cp != null && cp.Content is string && !HasBinding(cp, ContentPresenter.ContentProperty))
                cp.Content = Loc.T((string)cp.Content);
        }
    }
}
