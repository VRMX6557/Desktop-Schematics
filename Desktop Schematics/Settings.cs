using System;
using System.Collections.Generic;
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
                string raw = Get("theme", "dark");
                if (string.Equals(raw, "system", StringComparison.OrdinalIgnoreCase)) return "system";
                return string.Equals(raw, "light", StringComparison.OrdinalIgnoreCase) ? "light" : "dark";
            }
            set { Set("theme", value == "system" ? "system" : value == "light" ? "light" : "dark"); }
        }

        public static string Lang
        {
            get
            {
                string raw = Get("lang", "ru");
                if (string.Equals(raw, "system", StringComparison.OrdinalIgnoreCase)) return "system";
                return string.Equals(raw, "en", StringComparison.OrdinalIgnoreCase) ? "en" : "ru";
            }
            set { Set("lang", value == "system" ? "system" : value == "en" ? "en" : "ru"); }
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

    // Настройки интерфейса в отдельном файле: метки ▣/◆/◧ и отображение журнала.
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

        public static bool Marks
        {
            get { return Get("marks", "true") == "true"; }
            set { Set("marks", value ? "true" : "false"); }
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
    }

    // Минимальный словарь интерфейса. Логи и имена файлов остаются на русском —
    // это диагностика и совместимость с уже сохранёнными пресетами.
    // Метки в интерфейсе: профиль, схема мониторов, значки и окна могут
    // называться одинаково, поэтому имена показываются разными символами.
    // В файлы метки не пишутся.
    public static class NameMarks
    {
        public const string Profile = "\u25A3 ";
        public const string Scheme = "\u25A4 ";
        public const string Icon = "\u25C6 ";
        public const string Window = "\u25E7 ";

        public static string With(string mark, string name)
        {
            if (!AppUiSettings.Marks) return name ?? "";
            if (string.IsNullOrEmpty(name)) return mark;
            return name.StartsWith(mark, StringComparison.Ordinal) ? name : mark + name;
        }

        public static string Strip(string mark, string text)
        {
            if (string.IsNullOrEmpty(text)) return "";
            return text.StartsWith(mark, StringComparison.Ordinal) ? text.Substring(mark.Length) : text;
        }

        public static string ProfileName(string name) { return With(Profile, name); }
        public static string SchemeName(string name) { return With(Scheme, name); }
        public static string PresetName(string name) { return SchemeName(name); }
        public static string IconName(string name) { return With(Icon, name); }

        public static string WindowName(string name)
        {
            return With(Window, name);
        }
    }

    public static class Loc
    {
        static readonly Dictionary<string, string> En = new Dictionary<string, string>
        {
            { "Desktop Schematics", "Desktop Schematics" },
            { "Схемы", "Schemes" },
            { "(нет схем)", "(no schemes)" },
            { "Схема", "Layout" },
            { "Значки", "Icons" },
            { "Окна", "Windows" },
            { "Выбрать все", "Select all" },
            { "Выбрать окна", "Choose windows" },
            { "Перемещено", "Moved" },
            { "Раскладка окон", "Window layout" },
            { "Снимок раскладки не найден", "Layout shot not found" },
            { "Окон в раскладке: ", "Windows in layout: " },
            { "Снимок: ", "Screenshot: " },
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
            { "Удалить раскладку окон «", "Delete window layout «" },
            { "Раскладка окон удалена: ", "Window layout deleted: " },
            { "Сценарии", "Scenarios" },
            { "Горячие клавиши", "Hotkeys" },
            { "События", "Events" },
            { "Добавить", "Add" },
            { "Создать", "Create" },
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
            { "Пресет", "Preset" },
            { "Пресеты:", "Presets:" },
            { "Значки:", "Icons:" },
            { "Выберите пресет или значки", "Select a preset or icons" },
            { "Сначала выберите пресет", "Select a preset first" },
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
            { "Пресет не найден", "Preset not found" },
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
            { "Схема пресета:", "Preset layout:" },
            { "Схема расположения:", "Monitor layout:" },
            { "Журнал:", "Log:" },
            { "Готово.", "Ready." },
            { "Автозапуск с Windows", "Start with Windows" },
            { "Обновить", "Refresh" },
            { "Сохранить", "Save" },
            { "Прилипание", "Snap" },
            { "Закрыть", "Close" },
            { "Отмена", "Cancel" },
            { "ОК", "OK" },
            { "да", "yes" },
            { "нет", "no" },
            { "Переименовать пресет", "Rename preset" },
            { "Пресет мониторов", "Monitor preset" },
            { "Название пресета:", "Preset name:" },
            { "Мониторы (отметьте включаемые):", "Monitors (select enabled):" },
            { "Сначала включить расширенный режим (DisplaySwitch /extend)", "Enable extended mode first (DisplaySwitch /extend)" },
            { "Восстанавливать расположение значков (DesktopOK)", "Restore icon positions (DesktopOK)" },
            { "Снимок рабочего стола на момент сохранения значков • ", "Desktop screenshot taken when icons were saved • " },
            { "Снимок рабочего стола — ", "Desktop screenshot — " },
            { "Границы", "Bounds" },
            { "Копировать", "Copy" },
            { "Сравнить…", "Compare…" },
            { "Выбрать снимок пресета, раскладки значков или окон для сравнения", "Choose a preset, icon or window layout screenshot to compare" },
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
            { "Выберите пресет слева или создайте новый.", "Select a preset on the left or create a new one." },
            { "Схема сброшена при смене пресета — нажмите «Обновить»", "Layout reset after preset change — press Refresh" },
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
            { "Отмеченные пресеты будут добавлены (существующие не заменяются).", "Selected presets will be added (existing ones are not replaced)." },
            { "Перед импортом создаётся резервная копия.", "A backup is created before importing." },
            { "Новое имя пресета:", "New preset name:" },
            { "Введите имя пресета.", "Enter a preset name." },
            { "Пресет с таким именем уже существует.", "A preset with this name already exists." },
            { "Текущие значки", "Current icons" },
            { "Сохранить текущие", "Save current" },
            { "Загрузить", "Load" },
            { "Привязать к пресету", "Bind to preset" },
            { "Библиотека значков", "Icon library" },
            { "Схема значков", "Icon layout" },
            { "Сохранить в библиотеку", "Save to library" },
            { "Выберите пресет.", "Select a preset." },
            { "Нет сохранённых значков для этого пресета.", "No saved icons for this preset." },
            { "Сохранить копию", "Save a copy" },
            { "Пресет скопирован: ", "Preset duplicated: " },
            { "Снимок скопирован в буфер обмена", "Screenshot copied to clipboard" },
            { "Выберите раскладку слева.", "Select a layout on the left." },
            { "Пресет:", "Preset:" },
            { "Раскладку можно привязать к пресету: при применении пресета будут восстановлены значки из библиотеки, а не из файла пресета.", "A layout can be bound to a preset: applying the preset restores icons from the library instead of the preset file." },
            { "Сохранена: ", "Saved: " },
            { "Привязана к пресетам: ", "Bound to presets: " },
            { "Имя раскладки значков", "Icon layout name" },
            { "Переименовать раскладку значков", "Rename icon layout" },
            { "Из пресета", "From preset" },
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
            { "Порядок пресетов изменён: ", "Preset order changed: " },
            { "Порядок пресетов сохранён: ", "Preset order saved: " },
            { "Не удалось загрузить снимок стола: ", "Failed to load desktop screenshot: " },
            { "Не удалось открыть снимок стола: ", "Failed to open desktop screenshot: " },
            { "У пресета нет снимка конфигурации (.cfg).", "This preset has no configuration snapshot (.cfg)." },
            { "Пресет переименован: ", "Preset renamed: " },
            { "Не удалось переименовать пресет: ", "Failed to rename preset: " },
            { "Не удалось скопировать пресет: ", "Failed to duplicate preset: " },
            { "Не удалось получить список мониторов (MultiMonitorTool не найден?).", "Could not get monitor list (MultiMonitorTool not found?)." },
            { "Не удалось перенести ", "Failed to move " },
            { "Создан пресет: ", "Created preset: " },
            { "Изменён пресет: ", "Updated preset: " },
            { "Пресет сохранён: ", "Preset saved: " },
            { "Не удалось сохранить пресет: ", "Failed to save preset: " },
            { "Не удалось получить текущее состояние мониторов.", "Could not get current monitor state." },
            { "Создан пресет «", "Created preset «" },
            { "» из текущего состояния мониторов.", "» from current monitor state." },
            { "Не удалось создать пресет: ", "Failed to create preset: " },
            { "Удалён пресет: ", "Deleted preset: " },
            { "Не удалось удалить пресет: ", "Failed to delete preset: " },
            { "Применение уже выполняется, подождите.", "An apply is already running, please wait." },
            { "Применяю пресет: ", "Applying preset: " },
            { "Готово: ", "Done: " },
            { "Пресет применён: ", "Preset applied: " },
            { "Экспортированы пресеты: ", "Exported presets: " },
            { "Экспортировано: ", "Exported: " },
            { "Ошибка экспорта: ", "Export error: " },
            { "Импортировано пресетов: ", "Imported presets: " },
            { "Импортировано: ", "Imported: " },
            { "Ошибка импорта: ", "Import error: " },
            { "Сначала сохраните значки для этого пресета.", "Save icons for this preset first." },
            { "Значки сохранены в: ", "Icons saved to: " },
            { "Значки загружены из: ", "Icons loaded from: " },
            { "Ошибка загрузки значков: ", "Icon load error: " },
            { "У выбранной раскладки нет сохранённых значков.", "The selected layout has no saved icons." },
            { "Значки импортированы из раскладки «", "Icons imported from layout «" },
            { "» в пресет «", "» into preset «" },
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
            { "Раскладка значков скопирована из пресета: ", "Icon layout copied from preset: " },
            { "Ошибка копирования значков: ", "Icon copy error: " },
            { "Раскладка значков загружена: ", "Icon layout loaded: " },
            { "Раскладка значков переименована: ", "Icon layout renamed: " },
            { "Ошибка переименования: ", "Rename error: " },
            { "Раскладка «", "Layout «" },
            { "» привязана к пресету «", "» bound to preset «" },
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
            { "Пресет «", "Preset «" },
            { "»: «Сохранить» — в файл пресета, «Применить» — на мониторы без сохранения", "»: Save writes the preset file; Apply affects monitors only" },
            { "» переименован в «", "» renamed to «" },
            { "Не удалось сохранить схему: ", "Failed to save layout: " },
            { "» перезаписан схемой редактора.", "» overwritten by editor layout." },
            { "Сначала нажмите «Обновить», чтобы загрузить схему.", "Press Refresh first to load the layout." },
            { "Выберите пресет в списке, в который нужно сохранить схему.", "Select a preset in the list to save the layout to." },
            { "Схема сохранена в пресет «", "Layout saved to preset «" },
            { "». Мониторы не изменены.", "». Monitors were not changed." },
            { "Применение схемы уже выполняется, подождите.", "A layout apply is already running, please wait." },
            { "Сначала нажмите «Обновить», чтобы захватить мониторы.", "Press Refresh first to capture monitors." },
            { "Применяю схему...", "Applying layout..." },
            { "Схема применена и проверена по текущему состоянию мониторов. Пресет не изменён.", "Layout applied and verified against current monitor state. Preset not changed." },
            { "Схема применена (проверено); пресет не изменён.", "Layout applied (verified); preset not changed." },
            { "Схема применена и проверена по текущему состоянию мониторов.", "Layout applied and verified against current monitor state." },
            { "Схема применена (проверено).", "Layout applied (verified)." },
            { "НЕ УДАЛОСЬ применить схему: Windows отклонил изменение. Попробуйте ещё раз или отключите/включите монитор в настройках Windows.", "FAILED to apply layout: Windows rejected the change. Try again or disable/enable the monitor in Windows settings." },
            { "ОШИБКА: схема не применилась", "ERROR: layout was not applied" },
            { "Притянуто для касания: ", "Pulled into contact: " },
            { "Редактируется пресет «", "Editing preset «" },
            { "». «Сохранить» меняет файл пресета; «Применить» — только мониторы.", "». Save changes the preset file; Apply affects monitors only." },
            { "Просмотр схемы пресета «", "Viewing preset layout «" },
            { "». Текущие мониторы не изменены.", "». Current monitors were not changed." },
            { "Схема пресета «", "Preset layout «" },
            { " (не применена)", " (not applied)" },
            { "Выберите раскладку значков для просмотра и загрузки", "Select an icon layout to view and load" },
            // Вкладка «Настройки» (Task 2).
            { "Настройки", "Settings" },
            { "Программа", "Program" },
            { "Разработчик", "Developer" },
            { "Метки ▣/◆/◧", "Marks ▣/◆/◧" },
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
            { "Путь программы", "Program path" },
            { "Путь журнала", "Log path" },
            // ToolTip-строки MainWindow.xaml и хардкоды диалогов/просмотра снимков.
            { "Перетащите пресет, чтобы изменить порядок", "Drag a preset to change the order" },
            { "Создать копию пресета вместе со снимком и значками", "Duplicate the preset with its screenshot and icons" },
            { "Загружать значки рабочего стола из .dok при применении пресета", "Load desktop icons from .dok when applying a preset" },
            { "Применить выбранный пресет к мониторам", "Apply the selected preset to monitors" },
            { "Загрузить схему пресета в редактор, не применяя её к мониторам", "Load the preset layout into the editor without applying it to monitors" },
            { "Отключите, чтобы снимок стола был виден без подписей", "Turn off to show the desktop screenshot without labels" },
            { "Нажмите, чтобы открыть снимок рабочего стола полностью", "Click to open the desktop screenshot full size" },
            { "Сбросить масштаб схемы на автоматический (вмещение всех мониторов)", "Reset layout zoom to automatic (fit all monitors)" },
            { "Загрузить схему выбранного пресета в редактор (не применяя к мониторам)", "Load the selected preset layout into the editor (without applying to monitors)" },
            { "Переименовать выбранный пресет (вместе с его файлами .cfg и .dok)", "Rename the selected preset (including its .cfg and .dok files)" },
            { "Применить схему из редактора к мониторам, не сохраняя её в пресет", "Apply the editor layout to monitors without saving it to the preset" },
            { "Сохранить схему в текущий пресет, не меняя расположение мониторов", "Save the layout to the current preset without moving monitors" },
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
            { "Изменить пресет: ", "Edit preset: " },
            { "Основной", "Primary" },
            { "Введите название пресета.", "Enter a preset name." },
            { "Название содержит недопустимые для имени файла символы.", "The name contains characters invalid in a file name." },
            { "Пресет с таким названием уже существует.", "A preset with this name already exists." },
            { "Выберите основной монитор среди включённых.", "Select a primary monitor among the enabled ones." },
            { "Имя содержит недопустимые для файла символы.", "The name contains characters invalid in a file name." },
            { "уже существует — будет создана копия", "already exists — a copy will be created" },
            { "Не удалось загрузить снимок: ", "Failed to load screenshot: " },
            { "Показать границы мониторов поверх снимка", "Show monitor bounds over the screenshot" },
            { "Для этого пресета нет данных о мониторах (.cfg)", "No monitor data for this preset (.cfg)" },
            { "Для этой схемы нет данных о мониторах (.cfg)", "No monitor data for this scheme (.cfg)" },
            { "Показать пиксели, отличающиеся от второго снимка", "Show pixels differing from the second screenshot" },
            { "Прозрачность второго снимка", "Opacity of the second screenshot" },
            { "Скопировать снимок в буфер обмена (Ctrl+C)", "Copy screenshot to clipboard (Ctrl+C)" },
            { "Не удалось скопировать снимок: ", "Failed to copy screenshot: " },
            // Ключи, добавленные другими потоками после начала работы (App, Backup).
            { "Не удалось включить фоновый режим в этой сессии. Перезапустите программу.", "Could not enable background mode in this session. Restart the application." },
            { "Архив уже существует. Заменить его?", "The archive already exists. Replace it?" },
            { "Импортировать данные из архива?\nПеред импортом текущие данные будут сохранены в отдельную папку.\nПо умолчанию существующие файлы не перезаписываются.", "Import data from the archive?\nCurrent data will be saved to a separate folder first.\nExisting files are not overwritten by default." },
            { "Заменить настройки из архива?\nСуществующие файлы будут заменены, включая горячие клавиши и события.\nПри ошибке импорт будет откачен.", "Replace settings from the archive?\nExisting files will be replaced, including hotkeys and events.\nA failed import will be rolled back." }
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
            En["Настройки применены."] = "Settings applied.";
            En["Изменения не применены."] = "Changes were not applied.";
            En["Экспорт данных…"] = "Export data…";
            En["Импорт данных…"] = "Import data…";

            // Вкладка «Сценарии» / колонка «События» (Task 5). Ключи «Создать»,
            // «Изменить», «Дублировать», «Удалить», «Из пресета», сообщения
            // Validate, «Применение уже выполняется...» и «Горячая клавиша»
            // уже переведены выше и здесь не повторяются.
            En["Правила"] = "Rules";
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
            En["Недопустимый формат времени"] = "Invalid time format";
            En["Укажите простой от 1 до 1440 минут"] = "Specify idle time from 1 to 1440 minutes";
            En["Некорректные настройки питания"] = "Invalid power settings";
            En["Выберите монитор"] = "Select a monitor";
            En["не подключён"] = "not connected";
            En["Укажите имя процесса"] = "Specify a process name";
            En["Голосовая команда"] = "Voice command";
            En["Укажите голосовую команду"] = "Specify a voice command";
            En["Укажите кодовую фразу"] = "Specify a wake word";
            En["С кодовой фразой"] = "With a wake word";
            En["Без кодовой фразы"] = "Without a wake word";
            En["Кодовая фраза:"] = "Wake word:";
            En["Команда:"] = "Command:";
            En["Режим:"] = "Mode:";
            En["Разрешить записывать голос"] = "Allow voice recording";
            En["Устройство по умолчанию"] = "Default device";
            En["Устройство:"] = "Device:";
            En["Выберите пресет, значки или окна"] = "Select a preset, icons or windows";
            En["Окна не найдена"] = "Window layout not found";
            En["Открытие"] = "Start";
            En["Закрытие"] = "Stop";
            En["Произошла непредвиденная ошибка. Подробности записаны в лог:\n"] = "An unexpected error occurred. Details are written to the log:\n";
            En["Ошибка Desktop Schematics"] = "Desktop Schematics error";
        }

        public static string T(string ru)
        {
            if (ru == null) return null;
            if (!AppSettings.English) return ru;
            string en;
            return En.TryGetValue(ru, out en) ? en : ru;
        }

        // Переводит сообщения лога/статуса. В отличие от T, поддерживает составные
        // строки вида «литерал + имя файла/исключение»: заменяет все найденные
        // фрагменты-ключи (сначала длинные, чтобы не перетирать короткие части).
        public static string Msg(string s)
        {
            if (s == null) return null;
            if (!AppSettings.English) return s;
            string en;
            if (En.TryGetValue(s, out en)) return en;
            List<string> keys = new List<string>(En.Keys);
            keys.Sort(delegate(string a, string b) { return b.Length.CompareTo(a.Length); });
            string result = s;
            for (int i = 0; i < keys.Count; i++)
            {
                string key = keys[i];
                if (key.Length == 0) continue;
                if (result.IndexOf(key, StringComparison.Ordinal) >= 0)
                    result = result.Replace(key, En[key]);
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
            Translate(root);
            var count = VisualTreeHelper.GetChildrenCount(root);
            for (int i = 0; i < count; i++)
                Apply(VisualTreeHelper.GetChild(root, i));
            // Логические дети (ContextMenu, ToolTip и т.п. не всегда в visual tree).
            var fe = root as FrameworkElement;
            if (fe != null)
            {
                if (fe.ContextMenu != null) Apply(fe.ContextMenu);
                var tip = fe.ToolTip as ToolTip;
                if (tip != null && tip.Content is DependencyObject)
                    Apply((DependencyObject)tip.Content);
            }
        }

        static void Translate(DependencyObject o)
        {
            // ToolTip может быть обычной строкой (ToolTipService/FrameworkElement.ToolTip),
            // а не элементом ToolTip — такой объект в visual tree не попадается.
            if (ToolTipService.GetToolTip(o) is string)
                ToolTipService.SetToolTip(o, Loc.T((string)ToolTipService.GetToolTip(o)));

            var tb = o as TextBlock;
            if (tb != null)
            {
                // Многострочные подсказки собраны из Run; привязанные Run не трогаем.
                if (tb.Inlines.Count > 1)
                {
                    foreach (Inline inline in tb.Inlines)
                    {
                        var run = inline as Run;
                        if (run == null || string.IsNullOrEmpty(run.Text)) continue;
                        if (System.Windows.Data.BindingOperations.GetBindingExpression(run, Run.TextProperty) != null) continue;
                        run.Text = Loc.T(run.Text);
                    }
                }
                else if (!string.IsNullOrEmpty(tb.Text)) { tb.Text = Loc.T(tb.Text); return; }
            }
            var label = o as Label;
            if (label != null && label.Content is string) { label.Content = Loc.T((string)label.Content); return; }
            var btn = o as Button;
            if (btn != null && btn.Content is string) { btn.Content = Loc.T((string)btn.Content); return; }
            var cb = o as CheckBox;
            if (cb != null && cb.Content is string) { cb.Content = Loc.T((string)cb.Content); return; }
            var mi = o as MenuItem;
            if (mi != null && mi.Header is string) { mi.Header = Loc.T((string)mi.Header); return; }
            var ti = o as TabItem;
            if (ti != null && ti.Header is string) { ti.Header = Loc.T((string)ti.Header); return; }
            var win = o as Window;
            if (win != null && !string.IsNullOrEmpty(win.Title)) { win.Title = Loc.T(win.Title); return; }
            var tt = o as ToolTip;
            if (tt != null && tt.Content is string) { tt.Content = Loc.T((string)tt.Content); return; }
            var sp = o as Separator;
            if (sp != null) return;
            var cp = o as ContentPresenter;
            if (cp != null && cp.Content is string) cp.Content = Loc.T((string)cp.Content);
        }
    }
}
