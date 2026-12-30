using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;
using System.Windows.Threading;
using System.Windows.Interop;

namespace MonitorPresets
{
    // Целевое изменение яркости/затемнения одного монитора в правиле события.
    // value: "N" — выставить, "+N" — прибавить, "-N" — отнять (0..100).
    public class EventMonitorChange
    {
        public string monitorId { get; set; }
        public string shortId { get; set; }
        public string name { get; set; }
        public string value { get; set; }
        public EventMonitorChange()
        {
            monitorId = "";
            shortId = "";
            name = "";
            value = "";
        }
    }

    // ============================ EventBinding ============================
    // Одна привязка: системное событие и пресет (с опциональными значками),
    // который применяется при срабатывании этого события.
    public class EventBinding
    {
        public string type { get; set; }
        public string scheme { get; set; }
        public string icons { get; set; }
        // Имя раскладки окон из вкладки «Окна»; "-" — окна не трогать.
        public string windows { get; set; }
        // Параметр триггера: время, минуты, режим питания, имя процесса и т.п.
        public string param { get; set; }
        // Задержка в секундах; для расписания не используется, но сохраняется в модели.
        public int delay { get; set; }
        // Отключённое правило остаётся в списке, но не регистрируется и не срабатывает.
        public bool enabled { get; set; }
        public bool profileMode { get; set; }
        public string profile { get; set; }
        public bool profileScheme { get; set; }
        public bool profileIcons { get; set; }
        public bool profileWindows { get; set; }
        // Умное расписание: daily (старое поведение), weekly, once.
        // Пустое значение в старых записях трактуется как daily.
        public string scheduleMode { get; set; }
        // Дни недели 1..7 через запятую (1 = понедельник) для режима weekly.
        public string scheduleDays { get; set; }
        // Дата в формате yyyy-MM-dd для режима once.
        public string scheduleDate { get; set; }
        // Событие «Подключение монитора»: на что реагировать.
        // connect (по умолчанию, «Подключение») / disconnect («Отключение») / both («Оба»).
        // Пустое значение в старых записях трактуется как connect.
        public string monitorMode { get; set; }

        // Этап 131: действие события. Пустое значение у старых записей —
        // поведение по profileMode (профиль или раскладка).
        public string action { get; set; }
        // Сохранение по событию (как этап 130): "-" = не сохранять, имя или "@new".
        public string saveProfile { get; set; }
        public string saveScheme { get; set; }
        public string saveIcons { get; set; }
        public string saveWindows { get; set; }
        public string saveProfileTemplate { get; set; }
        public string saveSchemeTemplate { get; set; }
        public string saveIconsTemplate { get; set; }
        public string saveWindowsTemplate { get; set; }
        // Изменение яркости/затемнения выбранных мониторов.
        public List<EventMonitorChange> brightness { get; set; }
        public List<EventMonitorChange> dimming { get; set; }

        public EventBinding()
        {
            // Старые записи сохранялись без поля enabled — они должны быть активными.
            enabled = true;
            param = "";
            delay = 0;
            windows = "-";
            profileMode = false;
            profile = "-";
            profileScheme = true;
            profileIcons = true;
            profileWindows = true;
            scheduleMode = "daily";
            scheduleDays = "";
            scheduleDate = "";
            monitorMode = "connect";
            action = "";
            saveProfile = "-";
            saveScheme = "-";
            saveIcons = "-";
            saveWindows = "-";
            saveProfileTemplate = "Профиль [N] [date]";
            saveSchemeTemplate = "Схема [N] [date]";
            saveIconsTemplate = "Значки [N] [date]";
            saveWindowsTemplate = "Окна [N] [date]";
            brightness = new List<EventMonitorChange>();
            dimming = new List<EventMonitorChange>();
        }

        // Только для отображения в карточке: локальное имя типа события,
        // затем пресет и значки с теми же метками, что и у горячих клавиш.
        [ScriptIgnore]
        public string Description
        {
            get
            {
                string action = EventStore.ActionOf(this);
                if (action == EventStore.ActionSaveProfile || action == EventStore.ActionSaveLayout ||
                    action == EventStore.ActionBrightness)
                {
                    string title = EventStore.ActionName(action);
                    var extra = new List<string>();
                    if (!string.IsNullOrEmpty(param)) extra.Add(ConditionText(type, param));
                    if (type == "schedule")
                    {
                        string repeatDetail = ScheduleDetail(this);
                        if (!string.IsNullOrEmpty(repeatDetail)) extra.Add(repeatDetail);
                    }
                    if (type != "schedule" && delay > 0) extra.Add(delay + Loc.T(" сек"));
                    if (action == EventStore.ActionSaveProfile)
                    {
                        if (EventStore.HasSaveTarget(saveProfile))
                            extra.Add(saveProfile == "@new" ? Loc.T("Новый профиль") : saveProfile);
                    }
                    else if (action == EventStore.ActionSaveLayout)
                    {
                        if (EventStore.HasSaveTarget(saveScheme))
                            extra.Add(NameMarks.SchemeName(saveScheme == "@new" ? Loc.T("Новая схема") : saveScheme));
                        if (EventStore.HasSaveTarget(saveIcons))
                            extra.Add(NameMarks.IconName(saveIcons == "@new" ? Loc.T("Новые значки") : saveIcons));
                        if (EventStore.HasSaveTarget(saveWindows))
                            extra.Add(NameMarks.WindowName(saveWindows == "@new" ? Loc.T("Новые окна") : saveWindows));
                    }
                    return extra.Count > 0
                        ? title + " · " + string.Join(" · ", extra.ToArray())
                        : title;
                }
                if (profileMode)
                {
                    string profileText = BindingProfiles.Description(profile, profileScheme,
                                                                     profileIcons, profileWindows);
                    string profileResult = EventStore.TypeName(type);
                    if (!string.IsNullOrEmpty(param)) profileResult += " · " + ConditionText(type, param);
                    return profileResult + "  ·  " + profileText;
                }
                string result = EventStore.TypeName(type);
                var parts = new List<string>();
                if (!string.IsNullOrEmpty(param)) parts.Add(ConditionText(type, param));
                if (type == "schedule")
                {
                    string repeatDetail = ScheduleDetail(this);
                    if (!string.IsNullOrEmpty(repeatDetail)) parts.Add(repeatDetail);
                }
                if (type != "schedule" && delay > 0) parts.Add(delay + Loc.T(" сек"));
                string preset = EventStore.PresetOf(this);
                string icons = EventStore.IconOf(this);
                if (preset != EventStore.None) parts.Add(NameMarks.SchemeName(preset));
                if (icons != EventStore.None)
                    parts.Add(NameMarks.IconName(icons == EventStore.FromPreset ? Loc.T("Значки") : icons));
                string windows = EventStore.WindowOf(this);
                if (windows != EventStore.None) parts.Add(NameMarks.WindowName(windows));
                if (parts.Count > 0) result += " · " + string.Join(" · ", parts.ToArray());
                return result;
            }
        }

        // Текст карточки без имён схемы/значков/окон: тип, условие, повтор, задержка.
        [ScriptIgnore]
        public string CardText
        {
            get
            {
                string result = EventStore.TypeName(type);
                var parts = new List<string>();
                if (!string.IsNullOrEmpty(param)) parts.Add(ConditionText(type, param));
                if (type == "schedule")
                {
                    string repeatDetail = ScheduleDetail(this);
                    if (!string.IsNullOrEmpty(repeatDetail)) parts.Add(repeatDetail);
                }
                if (type != "schedule" && delay > 0) parts.Add(delay + Loc.T(" сек"));
                if (parts.Count > 0) result += " · " + string.Join(" · ", parts.ToArray());
                return result;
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
                string action = EventStore.ActionOf(this);
                if (action == EventStore.ActionSaveProfile)
                {
                    if (EventStore.HasSaveTarget(saveProfile))
                        parts.Add(NameMarks.ProfileName(saveProfile == "@new" ? Loc.T("Новый профиль") : saveProfile));
                    return parts;
                }
                if (action == EventStore.ActionSaveLayout)
                {
                    if (EventStore.HasSaveTarget(saveScheme))
                        parts.Add(NameMarks.SchemeName(saveScheme == "@new" ? Loc.T("Новая схема") : saveScheme));
                    if (EventStore.HasSaveTarget(saveIcons))
                        parts.Add(NameMarks.IconName(saveIcons == "@new" ? Loc.T("Новые значки") : saveIcons));
                    if (EventStore.HasSaveTarget(saveWindows))
                        parts.Add(NameMarks.WindowName(saveWindows == "@new" ? Loc.T("Новые окна") : saveWindows));
                    return parts;
                }
                if (action == EventStore.ActionBrightness) return parts;
                if (profileMode)
                {
                    if (!string.IsNullOrEmpty(profile) && profile != ProfileStore.None)
                        parts.Add(NameMarks.ProfileName(profile));
                    return parts;
                }
                string preset = EventStore.PresetOf(this);
                if (preset != EventStore.None)
                {
                    Scheme sc = SchemeStore.FindScheme(preset);
                    parts.Add(NameMarks.SchemeName(preset, sc != null && sc.HasBrightnessData, sc != null && sc.HasDimmingData));
                }
                string icons = EventStore.IconOf(this);
                if (icons != EventStore.None)
                    parts.Add(NameMarks.IconName(icons == EventStore.FromPreset ? Loc.T("Значки") : icons));
                string windows = EventStore.WindowOf(this);
                if (windows != EventStore.None) parts.Add(NameMarks.WindowName(windows));
                return parts;
            }
        }

        // Читаемая деталь умного расписания для карточки события и истории.
        // Для старых правил и режима "каждый день" показывает "повтор: каждый день".
        public static string ScheduleDetail(EventBinding b)
        {
            if (b == null || b.type != "schedule") return "";
            if (b.scheduleMode == "weekly")
            {
                if (string.IsNullOrEmpty(b.scheduleDays)) return "";
                string[] names = { Loc.T("Пн"), Loc.T("Вт"), Loc.T("Ср"), Loc.T("Чт"),
                                   Loc.T("Пт"), Loc.T("Сб"), Loc.T("Вс") };
                var chosen = new List<string>();
                string[] days = b.scheduleDays.Split(',');
                for (int i = 0; i < days.Length; i++)
                {
                    int d;
                    if (int.TryParse(days[i], out d) && d >= 1 && d <= 7) chosen.Add(names[d - 1]);
                }
                if (chosen.Count == 0) return "";
                return Loc.T("повтор") + ": " + string.Join(", ", chosen.ToArray());
            }
            if (b.scheduleMode == "once")
            {
                if (string.IsNullOrEmpty(b.scheduleDate)) return "";
                DateTime date;
                if (!DateTime.TryParseExact(b.scheduleDate, "yyyy-MM-dd",
                        System.Globalization.CultureInfo.InvariantCulture,
                        System.Globalization.DateTimeStyles.None, out date)) return "";
                return Loc.T("один раз") + ": " + date.ToString("dd.MM.yyyy");
            }
            return Loc.T("повтор") + ": " + Loc.T("каждый день");
        }

        // Читаемый режим повтора для журнала срабатываний: дата, дни недели
        // или каждый день. Формат history.json не меняется.
        public static string JournalDetail(EventBinding b)
        {
            if (b == null || b.type != "schedule") return "";
            if (b.scheduleMode == "weekly")
            {
                if (string.IsNullOrEmpty(b.scheduleDays)) return "";
                string[] names = { Loc.T("Пн"), Loc.T("Вт"), Loc.T("Ср"), Loc.T("Чт"),
                                   Loc.T("Пт"), Loc.T("Сб"), Loc.T("Вс") };
                var chosen = new List<string>();
                string[] days = b.scheduleDays.Split(',');
                for (int i = 0; i < days.Length; i++)
                {
                    int d;
                    if (int.TryParse(days[i], out d) && d >= 1 && d <= 7) chosen.Add(names[d - 1]);
                }
                if (chosen.Count == 0) return "";
                return Loc.T("Дни недели") + ": " + string.Join(", ", chosen.ToArray());
            }
            if (b.scheduleMode == "once")
            {
                if (string.IsNullOrEmpty(b.scheduleDate)) return "";
                DateTime date;
                if (!DateTime.TryParseExact(b.scheduleDate, "yyyy-MM-dd",
                        System.Globalization.CultureInfo.InvariantCulture,
                        System.Globalization.DateTimeStyles.None, out date)) return "";
                return Loc.T("Дата") + ": " + date.ToString("dd.MM.yyyy");
            }
            return Loc.T("Каждый день");
        }

        // Только для отображения: расшифровываем сырой param в читаемое условие.
        // Формат данных и триггеры остаются прежними (ac / below:N / above:N).
        static string ConditionText(string type, string raw)
        {
            if (string.IsNullOrEmpty(raw)) return raw;
            if (type == "power")
            {
                if (raw == "ac") return Loc.T("От сети");
                if (raw.StartsWith("below:", StringComparison.Ordinal) && raw.Length > 6)
                    return Loc.T("От батареи") + " - " + Loc.T("Меньше") + " " + raw.Substring(6) + "%";
                if (raw.StartsWith("above:", StringComparison.Ordinal) && raw.Length > 6)
                    return Loc.T("От батареи") + " - " + Loc.T("Больше") + " " + raw.Substring(6) + "%";
                return raw;
            }
            if (type == "idle")
            {
                int minutes;
                if (int.TryParse(raw, out minutes))
                    return minutes + Loc.T(" мин");
            }
            return raw;
        }
    }

    // ============================ EventRecord ============================
    // Одна строка истории срабатывания правила.
    public class EventRecord
    {
        public string Time { get; set; }
        public string Type { get; set; }
        public string Preset { get; set; }
        public string Param { get; set; }
        public string Result { get; set; }
        // Этап 6: необязательные поля для кнопки «Повторить» (старые записи без них читаются как раньше).
        public string Scheme { get; set; }
        public string Icons { get; set; }
        public string Windows { get; set; }
        public bool? ApplyBrightness { get; set; }
        public bool? ApplyDimming { get; set; }
        public bool? ApplyLayout { get; set; }

        [ScriptIgnore]
        public bool CanRepeat
        {
            get
            {
                return (!string.IsNullOrEmpty(Scheme) && Scheme != "-") ||
                       (!string.IsNullOrEmpty(Icons) && Icons != "-") ||
                       (!string.IsNullOrEmpty(Windows) && Windows != "-");
            }
        }
    }

    // ============================= EventStore =============================
    // Хранилище правил и истории событий. Файл отдельный от пользовательских
    // настроек и пресетов, поэтому чтение и тесты не затрагивают их.
    public static class EventStore
    {
        public const string None = "-";
        // устаревшее значение: значки из схемы. Оставлено для совместимости
        // со старыми привязками; формат JSON не меняется.
        public const string FromPreset = "fromPreset";

        // Шесть типов правил. Голосовые правила больше не поддерживаются:
        // старые записи игнорируются при загрузке, но остаются на диске.
        public static readonly string[] Types = new string[] { "schedule", "idle", "power", "monitor", "foreground", "process" };

        // Направление события «Подключение монитора» (EventBinding.monitorMode).
        // Токены данных — английские, как у остальных режимов; по умолчанию connect.
        public const string MonitorModeConnect = "connect";
        public const string MonitorModeDisconnect = "disconnect";
        public const string MonitorModeBoth = "both";

        // Этап 131: действия правила события.
        public const string ActionApplyProfile = "applyProfile";
        public const string ActionSaveProfile = "saveProfile";
        public const string ActionApplyLayout = "applyLayout";
        public const string ActionSaveLayout = "saveLayout";
        public const string ActionBrightness = "brightness";

        // Старый файл остаётся на диске как резерв; новые правила лежат по одному
        // в events\ev-*.json, история — в одном events\history.json.
        static readonly string LegacyPath = Tools.Root + "\\app.events.json";
        const string FilePrefix = "ev-";
        const string HistoryName = "history.json";
        const string MarkerName = ".migrated";
        const int MaxHistory = 20;

        static string HistoryPath { get { return Path.Combine(Tools.EventsDir, HistoryName); } }
        static string Marker { get { return Path.Combine(Tools.EventsDir, MarkerName); } }
        static string RulePath(int index)
        {
            return Path.Combine(Tools.EventsDir, FilePrefix + index.ToString("0000") + ".json");
        }

        // Внутренний DTO для JavaScriptSerializer: имена совпадают с ключами JSON.
        class EventFile
        {
            public List<EventBinding> rules { get; set; }
            public List<EventRecord> history { get; set; }
            public EventFile()
            {
                rules = new List<EventBinding>();
                history = new List<EventRecord>();
            }
        }

        // Кэш правил и истории: тик EventManager читает их из памяти, а не с диска.
        // Наружу отдаются только копии, поэтому правка списков вызывающим не портит кэш.
        static readonly object StoreSync = new object();
        static EventStoreData cache;
        static bool cacheValid;
        static bool dirReady;

        // Папка events\ создаётся один раз: при первом чтении, сохранении или миграции.
        static void EnsureEventsDir()
        {
            if (dirReady) return;
            Directory.CreateDirectory(Tools.EventsDir);
            dirReady = true;
        }

        // Отметка миграции старого app.events.json пишется только при её отсутствии.
        static void WriteMarker()
        {
            if (File.Exists(Marker)) return;
            File.WriteAllText(Marker, "1", new UTF8Encoding(false));
        }

        static EventBinding CopyBinding(EventBinding source)
        {
            var copy = new EventBinding();
            if (source == null) return copy;
            copy.type = source.type;
            copy.scheme = source.scheme;
            copy.icons = source.icons;
            copy.windows = source.windows;
            copy.param = source.param;
            copy.delay = source.delay;
            copy.enabled = source.enabled;
            copy.profileMode = source.profileMode;
            copy.profile = source.profile;
            copy.profileScheme = source.profileScheme;
            copy.profileIcons = source.profileIcons;
            copy.profileWindows = source.profileWindows;
            copy.scheduleMode = source.scheduleMode;
            copy.scheduleDays = source.scheduleDays;
            copy.scheduleDate = source.scheduleDate;
            copy.monitorMode = source.monitorMode;
            copy.action = source.action;
            copy.saveProfile = source.saveProfile;
            copy.saveScheme = source.saveScheme;
            copy.saveIcons = source.saveIcons;
            copy.saveWindows = source.saveWindows;
            copy.saveProfileTemplate = source.saveProfileTemplate;
            copy.saveSchemeTemplate = source.saveSchemeTemplate;
            copy.saveIconsTemplate = source.saveIconsTemplate;
            copy.saveWindowsTemplate = source.saveWindowsTemplate;
            copy.brightness = CopyChanges(source.brightness);
            copy.dimming = CopyChanges(source.dimming);
            return copy;
        }

        static List<EventMonitorChange> CopyChanges(List<EventMonitorChange> source)
        {
            var list = new List<EventMonitorChange>();
            if (source == null) return list;
            foreach (EventMonitorChange c in source)
            {
                if (c == null) continue;
                list.Add(new EventMonitorChange
                {
                    monitorId = c.monitorId ?? "",
                    shortId = c.shortId ?? "",
                    name = c.name ?? "",
                    value = c.value ?? ""
                });
            }
            return list;
        }

        static EventStoreData CopyData(EventStoreData source)
        {
            var result = new EventStoreData();
            if (source == null) return result;
            if (source.rules != null)
            {
                foreach (EventBinding b in source.rules)
                {
                    if (b == null) continue;
                    result.rules.Add(CopyBinding(b));
                }
            }
            if (source.history != null)
            {
                foreach (EventRecord r in source.history)
                {
                    if (r == null) continue;
                    result.history.Add(new EventRecord
                    {
                        Time = r.Time,
                        Type = r.Type,
                        Preset = r.Preset,
                        Param = r.Param,
                        Result = r.Result,
                        Scheme = r.Scheme,
                        Icons = r.Icons,
                        Windows = r.Windows,
                        ApplyBrightness = r.ApplyBrightness,
                        ApplyDimming = r.ApplyDimming,
                        ApplyLayout = r.ApplyLayout
                    });
                }
            }
            return result;
        }

        // Пустые списки при отсутствии файла, повреждённом JSON или любой ошибке чтения.
        // Диск читается только при первом обращении и после сброса кэша.
        public static EventStoreData Load()
        {
            if (DemoMode.Enabled)
                return new EventStoreData { rules = new List<EventBinding>(DemoData.Events), history = new List<EventRecord>() };
            lock (StoreSync)
            {
                if (cacheValid && cache != null) return CopyData(cache);
                EventStoreData data = LoadFromDisk();
                cache = data;
                cacheValid = true;
                return CopyData(cache);
            }
        }

        static EventStoreData LoadFromDisk()
        {
            var result = new EventStoreData();
            try
            {
                EnsureEventsDir();
                string[] files = Directory.GetFiles(Tools.EventsDir, FilePrefix + "*.json");
                Array.Sort(files, StringComparer.OrdinalIgnoreCase);
                bool hasHistory = File.Exists(HistoryPath);
                bool hasMarker = File.Exists(Marker);
                var js = new JavaScriptSerializer();
                if (files.Length == 0 && !hasHistory && !hasMarker)
                {
                    EventFile old = ReadFile();
                    if (old != null)
                    {
                        if (old.rules != null)
                        {
                            foreach (EventBinding b in old.rules)
                            {
                                if (b == null) continue;
                                if (b.type == "voice") { Log.Write("events legacy voice rule ignored"); continue; }
                                result.rules.Add(b);
                            }
                        }
                        if (old.history != null) result.history = old.history;
                    }
                    Save(result.rules, result.history);
                    WriteMarker();
                    return result;
                }
                foreach (string file in files)
                {
                    try
                    {
                        string json = File.ReadAllText(file).TrimStart('\uFEFF');
                        var rule = js.Deserialize<EventBinding>(Tools.NormalizeBindingJson(json));
                        if (rule != null)
                        {
                            if (rule.type == "voice") { Log.Write("events legacy voice rule ignored"); continue; }
                            result.rules.Add(rule);
                        }
                    }
                    catch (Exception ex) { Log.Write("events rule " + file + ": " + ex.Message); }
                }
                if (hasHistory)
                {
                    try
                    {
                        string json = File.ReadAllText(HistoryPath).TrimStart('\uFEFF');
                        var arr = js.Deserialize<List<EventRecord>>(json);
                        if (arr != null) result.history = arr;
                    }
                    catch (Exception ex) { Log.Write("events history: " + ex.Message); }
                }
                if (!hasMarker) WriteMarker();
            }
            catch (Exception ex) { Log.Write("events load: " + ex.Message); }
            return result;
        }

        // Удобная форма для вызывающих, которым нужны оба списка сразу.
        public static void Load(out List<EventBinding> rules, out List<EventRecord> history)
        {
            EventStoreData data = Load();
            rules = data.rules;
            history = data.history;
        }

        // Сброс после сохранения и перед чтением файлов, изменённых вне приложения.
        public static void InvalidateCache()
        {
            lock (StoreSync)
            {
                cache = null;
                cacheValid = false;
            }
        }

        // Принудительное чтение с диска после внешней правки правил или истории.
        public static void Reload()
        {
            lock (StoreSync)
            {
                InvalidateCache();
                Load();
            }
        }

        static EventFile ReadFile()
        {
            try
            {
                if (!File.Exists(LegacyPath)) return null;
                string json = File.ReadAllText(LegacyPath).TrimStart('\uFEFF');
                var result = new JavaScriptSerializer().Deserialize<EventFile>(Tools.NormalizeBindingJson(json));
                return result;
            }
            catch (Exception ex) { Log.Write("events legacy load: " + ex.Message); return null; }
        }

        public static void Save(List<EventBinding> rules, List<EventRecord> history)
        {
            if (ReadOnlyGuard.Blocked("event save")) return;
            if (DemoMode.Enabled)
            {
                DemoData.Events.Clear();
                if (rules != null) DemoData.Events.AddRange(rules);
                DemoData.AddLog("События сохранены (демо): " + DemoData.Events.Count);
                DemoData.Notify();
                return;
            }
            try
            {
                EnsureEventsDir();
                var list = rules ?? new List<EventBinding>();
                var js = new JavaScriptSerializer();
                var keep = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                for (int i = 0; i < list.Count; i++)
                {
                    string file = RulePath(i + 1);
                    Tools.WriteTextAtomic(file, js.Serialize(list[i]), new UTF8Encoding(false));
                    keep.Add(Path.GetFileName(file));
                }
                foreach (string file in Directory.GetFiles(Tools.EventsDir, FilePrefix + "*.json"))
                    if (!keep.Contains(Path.GetFileName(file))) File.Delete(file);

                List<EventRecord> h = history ?? new List<EventRecord>();
                if (h.Count > MaxHistory) h = h.GetRange(h.Count - MaxHistory, MaxHistory);
                Tools.WriteTextAtomic(HistoryPath, js.Serialize(h), new UTF8Encoding(false));
                WriteMarker();
            }
            catch (Exception ex) { Log.Write("events save: " + ex.Message); }
            finally { InvalidateCache(); }
        }

        // Старые записи без preset/icons — «ничего не выбирать»; "" тоже считается пустым.
        public static string PresetOf(EventBinding b)
        {
            if (b == null || string.IsNullOrEmpty(b.scheme)) return None;
            return b.scheme;
        }

        public static string IconOf(EventBinding b)
        {
            if (b == null || string.IsNullOrEmpty(b.icons)) return None;
            return b.icons;
        }

        public static string WindowOf(EventBinding b)
        {
            if (b == null || string.IsNullOrEmpty(b.windows)) return None;
            return b.windows;
        }

        // Направление события «Подключение монитора». Старые записи без поля,
        // пустое и неизвестное значение трактуются как connect («Подключение»).
        public static string MonitorModeOf(EventBinding b)
        {
            if (b == null) return MonitorModeConnect;
            return MonitorModeOf(b.monitorMode);
        }

        // Нормализация сырого значения: регистронезависимые английские токены
        // (connect/disconnect/both) и русские слова (подключение/отключение/оба);
        // пустое/неизвестное → connect.
        public static string MonitorModeOf(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return MonitorModeConnect;
            string mode = raw.Trim().ToLowerInvariant();
            if (mode.Length == 0) return MonitorModeConnect;
            switch (mode)
            {
                case MonitorModeDisconnect:
                case "отключение":
                case "off":
                    return MonitorModeDisconnect;
                case MonitorModeBoth:
                case "оба":
                case "обе":
                case "подключение и отключение":
                case "all":
                    return MonitorModeBoth;
                case MonitorModeConnect:
                case "подключение":
                case "on":
                    return MonitorModeConnect;
                default:
                    return MonitorModeConnect;
            }
        }

        // Для событий действует fail-closed: правила нет или оно выключено — не стреляем.
        public static bool IsEnabled(EventBinding b)
        {
            return b != null && b.enabled;
        }

        // Локализованное имя типа для карточки и диалога. Старые правила из файла
        // отображаются своим сырым типом.
        public static string TypeName(string type)
        {
            switch (type)
            {
                case "schedule": return Loc.T("По расписанию");
                case "idle": return Loc.T("Бездействие");
                case "power": return Loc.T("Питание");
                case "monitor": return Loc.T("Подключение монитора");
                case "foreground": return Loc.T("Запуск приложения");
                case "process": return Loc.T("Процесс");
                default: return type ?? "";
            }
        }

        public static bool HasSaveTarget(string value)
        {
            return !string.IsNullOrEmpty(value) && value != None;
        }

        // Действие правила с обратной совместимостью: пустое поле у старых
        // записей означает «профиль» при profileMode=true, иначе «раскладка».
        public static string ActionOf(EventBinding b)
        {
            if (b == null) return ActionApplyLayout;
            string raw = (b.action ?? "").Trim();
            switch (raw)
            {
                case ActionApplyProfile:
                case ActionSaveProfile:
                case ActionApplyLayout:
                case ActionSaveLayout:
                case ActionBrightness:
                    return raw;
                default:
                    if (b.profileMode) return ActionApplyProfile;
                    return ActionApplyLayout;
            }
        }

        public static string ActionName(string action)
        {
            switch (action)
            {
                case ActionApplyProfile: return Loc.T("Применить профиль");
                case ActionSaveProfile: return Loc.T("Сохранить профиль");
                case ActionApplyLayout: return Loc.T("Применить раскладку");
                case ActionSaveLayout: return Loc.T("Сохранить раскладку");
                case ActionBrightness: return Loc.T("Яркость");
                default: return action ?? "";
            }
        }

        // Условие срабатывания без действия: запрет дубликатов правил.
        public static string ConditionKey(EventBinding b)
        {
            if (b == null) return "";
            string type = (b.type ?? "").Trim().ToLowerInvariant();
            string param = (b.param ?? "").Trim().ToLowerInvariant();
            if (type == "schedule")
            {
                var parts = new List<string>();
                foreach (string p in param.Split(','))
                {
                    string s = p.Trim();
                    if (s.Length > 0) parts.Add(s);
                }
                parts.Sort(StringComparer.Ordinal);
                param = string.Join(",", parts.ToArray());
                string mode = string.IsNullOrEmpty(b.scheduleMode) ? "daily" : b.scheduleMode.Trim().ToLowerInvariant();
                string days = (b.scheduleDays ?? "").Trim().ToLowerInvariant();
                if (mode == "weekly" && days.Length > 0)
                {
                    var dp = new List<string>();
                    foreach (string d in days.Split(',')) if (d.Trim().Length > 0) dp.Add(d.Trim());
                    dp.Sort(StringComparer.Ordinal);
                    days = string.Join(",", dp.ToArray());
                }
                string date = (b.scheduleDate ?? "").Trim();
                return type + "|" + param + "|" + mode + "|" + days + "|" + date;
            }
            if (type == "monitor") return type + "|" + param + "|" + MonitorModeOf(b);
            return type + "|" + param;
        }

        // N — выставить, +N — прибавить, -N — отнять. kind: 0 / 1 / -1.
        public static bool TryParseMonitorChange(string raw, out int kind, out int amount)
        {
            kind = 0;
            amount = 0;
            if (string.IsNullOrEmpty(raw)) return false;
            string s = raw.Trim();
            Match m = Regex.Match(s, @"^([+-])?(\d{1,3})$");
            if (!m.Success) return false;
            int v;
            if (!int.TryParse(m.Groups[2].Value, out v) || v < 0 || v > 100) return false;
            string sign = m.Groups[1].Value;
            kind = sign == "+" ? 1 : (sign == "-" ? -1 : 0);
            amount = v;
            return true;
        }

        public static int ApplyMonitorChange(int current, string raw)
        {
            int kind, amount;
            if (!TryParseMonitorChange(raw, out kind, out amount)) return current;
            int result = kind == 0 ? amount : (kind > 0 ? current + amount : current - amount);
            return result < 0 ? 0 : (result > 100 ? 100 : result);
        }

        // null = ошибок нет; иначе готовый текст для пользователя.
        public static string Validate(EventBinding b, ICollection<string> presetNames)
        {
            return Validate(b, presetNames, null, null);
        }

        public static string Validate(EventBinding b, ICollection<string> presetNames,
                                      ICollection<string> iconNames)
        {
            return Validate(b, presetNames, iconNames, null);
        }

        public static string Validate(EventBinding b, ICollection<string> presetNames,
                                      ICollection<string> iconNames, ICollection<string> windowNames)
        {
            if (b == null) return Loc.T("Неизвестное событие");
            if (Array.IndexOf(Types, b.type) < 0) return Loc.T("Неизвестное событие");

            string action = ActionOf(b);
            if (action == ActionApplyProfile)
            {
                string profileError;
                if (!BindingProfiles.Validate(b.profile, b.profileScheme, b.profileIcons,
                                               b.profileWindows, out profileError)) return profileError;
            }
            else if (action == ActionSaveProfile)
            {
                if (!HasSaveTarget(b.saveProfile)) return Loc.T("Выберите профиль");
                if (b.saveProfile != "@new")
                {
                    bool foundProfile = false;
                    foreach (var p in ProfileStore.Load())
                        if (p != null && string.Equals(p.name, b.saveProfile, StringComparison.Ordinal)) { foundProfile = true; break; }
                    if (!foundProfile) return Loc.T("Профиль не найден");
                }
                else if (string.IsNullOrWhiteSpace(b.saveProfileTemplate)) return Loc.T("Укажите шаблон имени");
                if (!b.profileScheme && !b.profileIcons && !b.profileWindows)
                    return Loc.T("Выберите хотя бы одну категорию");
            }
            else if (action == ActionSaveLayout)
            {
                bool anySave = HasSaveTarget(b.saveScheme) || HasSaveTarget(b.saveIcons) || HasSaveTarget(b.saveWindows);
                if (!anySave) return Loc.T("Выберите раскладку");
                if (HasSaveTarget(b.saveScheme) && b.saveScheme != "@new" && presetNames != null && !presetNames.Contains(b.saveScheme))
                    return Loc.T("Схема не найдена");
                if (HasSaveTarget(b.saveIcons) && b.saveIcons != "@new" && iconNames != null && !iconNames.Contains(b.saveIcons))
                    return Loc.T("Раскладка значков не найдена");
                if (HasSaveTarget(b.saveWindows) && b.saveWindows != "@new" && windowNames != null && !windowNames.Contains(b.saveWindows))
                    return Loc.T("Окна не найдена");
                if (b.saveScheme == "@new" && string.IsNullOrWhiteSpace(b.saveSchemeTemplate)) return Loc.T("Укажите шаблон имени");
                if (b.saveIcons == "@new" && string.IsNullOrWhiteSpace(b.saveIconsTemplate)) return Loc.T("Укажите шаблон имени");
                if (b.saveWindows == "@new" && string.IsNullOrWhiteSpace(b.saveWindowsTemplate)) return Loc.T("Укажите шаблон имени");
            }
            else if (action == ActionBrightness)
            {
                int brightCount = b.brightness == null ? 0 : b.brightness.Count;
                int dimCount = b.dimming == null ? 0 : b.dimming.Count;
                if (brightCount == 0 && dimCount == 0) return Loc.T("Выберите монитор");
                if (b.brightness != null)
                {
                    foreach (EventMonitorChange c in b.brightness)
                    {
                        if (c == null) return Loc.T("Некорректное значение изменения");
                        if (string.IsNullOrEmpty(c.monitorId) && string.IsNullOrEmpty(c.shortId) && string.IsNullOrEmpty(c.name))
                            return Loc.T("Выберите монитор");
                        int kind, amount;
                        if (!TryParseMonitorChange(c.value, out kind, out amount))
                            return Loc.T("Некорректное значение изменения");
                    }
                }
                if (b.dimming != null)
                {
                    foreach (EventMonitorChange c in b.dimming)
                    {
                        if (c == null) return Loc.T("Некорректное значение изменения");
                        if (string.IsNullOrEmpty(c.monitorId) && string.IsNullOrEmpty(c.shortId) && string.IsNullOrEmpty(c.name))
                            return Loc.T("Выберите монитор");
                        int kind, amount;
                        if (!TryParseMonitorChange(c.value, out kind, out amount))
                            return Loc.T("Некорректное значение изменения");
                    }
                }
            }
            else
            {
                string preset = PresetOf(b);
                string icons = IconOf(b);
                string windows = WindowOf(b);
                if (preset == None && icons == None && windows == None)
                    return Loc.T("Выберите схему, значки или окна");
                if (icons != None && icons != FromPreset && iconNames != null && !iconNames.Contains(icons))
                    return Loc.T("Раскладка значков не найдена");
                if (windows != None && windowNames != null && !windowNames.Contains(windows))
                    return Loc.T("Окна не найдена");
            }
            if (b.delay < 0) return Loc.T("Задержка не может быть отрицательной");
            switch (b.type)
            {
                case "schedule":
                    // Один или несколько ЧЧ:ММ через запятую; достаточно одного корректного.
                    if (string.IsNullOrEmpty(b.param)) return Loc.T("Укажите время в формате ЧЧ:ММ");
                    bool anyTime = false;
                    foreach (string part in b.param.Split(','))
                    {
                        string s = part.Trim();
                        Match m = Regex.Match(s, @"^(\d{1,2}):(\d{2})$");
                        if (!m.Success) continue;
                        int hour = int.Parse(m.Groups[1].Value);
                        int minute = int.Parse(m.Groups[2].Value);
                        if (hour > 23 || minute > 59) continue;
                        anyTime = true;
                    }
                    if (!anyTime) return Loc.T("Укажите время в формате ЧЧ:ММ");
                    string repeatMode = string.IsNullOrEmpty(b.scheduleMode) ? "daily" : b.scheduleMode;
                    if (repeatMode != "daily" && repeatMode != "weekly" && repeatMode != "once")
                        return Loc.T("Неизвестный режим повтора");
                    if (repeatMode == "weekly")
                    {
                        bool anyDay = false;
                        foreach (string part in (b.scheduleDays ?? "").Split(','))
                        {
                            int day;
                            if (int.TryParse(part.Trim(), out day) && day >= 1 && day <= 7) anyDay = true;
                        }
                        if (!anyDay) return Loc.T("Укажите дни недели");
                    }
                    if (repeatMode == "once")
                    {
                        DateTime onceDate;
                        if (!DateTime.TryParseExact(b.scheduleDate, "yyyy-MM-dd",
                                System.Globalization.CultureInfo.InvariantCulture,
                                System.Globalization.DateTimeStyles.None, out onceDate))
                            return Loc.T("Укажите дату в формате ГГГГ-ММ-ДД");
                    }
                    break;
                case "idle":
                    int idle;
                    if (!int.TryParse(b.param, out idle) || idle < 1 || idle > 1440)
                        return Loc.T("Укажите простой от 1 до 1440 минут");
                    break;
                case "power":
                    string p = b.param ?? "";
                    if (p == "ac") break;
                    string num = null;
                    if (p.StartsWith("below:", StringComparison.Ordinal) && p.Length > 6)
                        num = p.Substring(6);
                    else if (p.StartsWith("above:", StringComparison.Ordinal) && p.Length > 6)
                        num = p.Substring(6);
                    int percent;
                    if (num == null || !Regex.IsMatch(num, @"^\d{1,3}$") ||
                        !int.TryParse(num, out percent) || percent < 0 || percent > 100)
                        return Loc.T("Некорректные настройки питания");
                    break;
                case "monitor":
                    if (string.IsNullOrEmpty(b.param)) return Loc.T("Выберите монитор");
                    break;
                case "foreground":
                    {
                        string proc;
                        string mode;
                        ForegroundTrigger.ParseParam(b.param ?? "", out proc, out mode);
                        if (string.IsNullOrEmpty(proc)) return Loc.T("Укажите имя процесса");
                        break;
                    }
                case "process":
                    {
                        string proc;
                        string mode;
                        ProcessTrigger.ParseParam(b.param ?? "", out proc, out mode);
                        if (string.IsNullOrEmpty(proc)) return Loc.T("Укажите имя процесса");
                        break;
                    }
            }
            return null;
        }
    }

    // Результат чтения хранилища: правила и история всегда не null.
    public class EventStoreData
    {
        public List<EventBinding> rules { get; set; }
        public List<EventRecord> history { get; set; }
        public EventStoreData()
        {
            rules = new List<EventBinding>();
            history = new List<EventRecord>();
        }
    }

    // ============================= EventManager =============================
    // Раз в секунду опрашивает включённые правила, отслеживает переходы
    // false -> true, выдерживает задержку и дёргает колбэк. Тяжёлые детекторы
    // (мониторы, устройства) опрашиваются только после системного уведомления.
    public static class EventManager
    {
        static Action<EventBinding> onFired;
        static DispatcherTimer timer;
        static Dictionary<string, bool> lastState;
        static Dictionary<string, DateTime> pending;
        // Направление отложенного выстрела: true — сработало при появлении
        // условия (false->true), false — при исчезновении (true->false).
        static Dictionary<string, bool> pendingOnRise;
        static HwndSource notifyWindow;
        // Сброс флага происходит в фоновой задаче, чтение — на UI-потоке таймера.
        // volatile гарантирует, что false будет сразу виден всем потокам.
        static volatile bool applying;
        static int heavyDirty = 1;
        // Страховка от потерянного WM-уведомления: раз в N тиков принудительно
        // опрашиваем тяжёлые правила. N = 30 тиков по 1 с = 30 с.
        const int PeriodicHeavyTicks = 30;
        static int tickCount;

        // Гашение во время применения пресета: поглощаем и переход, и истёкшую задержку.
        public static void SetApplying(bool value) { applying = value; }

        // Ключ правила: тип + параметр + пресет + значки + направление монитора.
        // Сдвиг настроек правилом меняет ключ, поэтому состояние переснимается
        // без ложного выстрела; два правила с разным monitorMode не делят состояние.
        static string KeyOf(EventBinding b)
        {
            return (b.type ?? "") + "|" + (b.param ?? "") + "|" + (b.scheme ?? "") + "|" + (b.icons ?? "")
                   + "|" + EventStore.MonitorModeOf(b);
        }

        // Опрос мониторов и устройств дорог, поэтому он привязан к WM-уведомлениям.
        static bool Heavy(EventBinding b)
        {
            return b.type == "monitor";
        }

        public static void Init(Action<EventBinding> callback)
        {
            onFired = callback;
            lastState = new Dictionary<string, bool>();
            pending = new Dictionary<string, DateTime>();
            pendingOnRise = new Dictionary<string, bool>();
            applying = false;
            heavyDirty = 1;
            tickCount = 0;

            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Tick;
            timer.Start();

            // Скрытое top-level окно для WM_DISPLAYCHANGE / WM_DEVICECHANGE.
            // Message-only окна не получают broadcast-сообщения, поэтому
            // ParentWindow не задаётся. Стиль 0 (WS_OVERLAPPED) сохраняет нулевой
            // размер и отсутствие заголовка, WS_EX_TOOLWINDOW убирает окно из панели задач.
            var parameters = new HwndSourceParameters("DesktopSchematicsEvents", 0, 0);
            parameters.WindowStyle = 0;
            parameters.ExtendedWindowStyle = 0x80;
            notifyWindow = new HwndSource(parameters);
            notifyWindow.AddHook(WndProc);

            Log.Write("events manager init (callback=" + (onFired != null) + ")");
        }

        static IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == 0x007E || msg == 0x0219) heavyDirty = 1;
            return IntPtr.Zero;
        }

        static void Tick(object sender, EventArgs e)
        {
            if (lastState == null || pending == null) return;
            tickCount++;
            if (tickCount >= PeriodicHeavyTicks)
            {
                tickCount = 0;
                heavyDirty = 1;
            }
            List<EventBinding> rules = EventStore.Load().rules;
            var seen = new Dictionary<string, bool>();

            foreach (EventBinding b in rules)
            {
                if (!EventStore.IsEnabled(b)) continue;
                string key = KeyOf(b);
                seen[key] = true;
                if (Heavy(b) && heavyDirty != 1) continue;

                bool now = EventTriggers.IsTrue(b);
                bool previous;
                if (!lastState.TryGetValue(key, out previous))
                {
                    // Первое наблюдение: только запоминаем состояние.
                    lastState[key] = now;
                    continue;
                }
                // Обычные события срабатывают на переходе false -> true.
                // Событие «Подключение монитора» — по выбранному направлению:
                // при появлении монитора (connect/both) и/или при исчезновении (disconnect/both).
                bool fireOnRise = true;
                bool fireOnFall = false;
                if (b.type == "monitor")
                {
                    string monitorMode = EventStore.MonitorModeOf(b);
                    fireOnRise = monitorMode == EventStore.MonitorModeConnect || monitorMode == EventStore.MonitorModeBoth;
                    fireOnFall = monitorMode == EventStore.MonitorModeDisconnect || monitorMode == EventStore.MonitorModeBoth;
                }

                if (!previous && now)
                {
                    if (applying) { lastState[key] = now; continue; }
                    // Применение пресета само вызвало событие — полное поглощение.
                    if (fireOnRise) ScheduleOrFire(b, key, true);
                    lastState[key] = now;
                }
                else if (previous && !now)
                {
                    // Условие отпало — отложенный выстрел отменяется.
                    pending.Remove(key);
                    pendingOnRise.Remove(key);
                    // Событие «Подключение монитора» может срабатывать и при исчезновении монитора.
                    if (!applying && fireOnFall) ScheduleOrFire(b, key, false);
                    lastState[key] = now;
                }
            }
            heavyDirty = 0;

            // Удалить ключи правил, которых больше нет (или которые отключили).
            var stale = new List<string>();
            foreach (string key in lastState.Keys) if (!seen.ContainsKey(key)) stale.Add(key);
            foreach (string key in stale) { lastState.Remove(key); pending.Remove(key); pendingOnRise.Remove(key); }
            var stalePending = new List<string>();
            foreach (string key in pending.Keys) if (!seen.ContainsKey(key)) stalePending.Add(key);
            foreach (string key in stalePending) { pending.Remove(key); pendingOnRise.Remove(key); }

            // Снимок: по истёкшим задержкам перепроверяем условие свежим опросом,
            // минуя гейт тяжёлых детекторов (событие уже произошло).
            var due = new List<KeyValuePair<string, DateTime>>(pending);
            foreach (var item in due)
            {
                if (item.Value > DateTime.Now) continue;
                pending.Remove(item.Key);
                bool pendingRising;
                if (!pendingOnRise.TryGetValue(item.Key, out pendingRising)) pendingRising = true;
                pendingOnRise.Remove(item.Key);
                EventBinding b = null;
                foreach (EventBinding candidate in rules)
                {
                    if (!EventStore.IsEnabled(candidate)) continue;
                    if (KeyOf(candidate) == item.Key) { b = candidate; break; }
                }
                if (b == null) continue;
                // Перепроверяем свежим опросом именно то состояние, которое запустило задержку.
                bool stillTriggered;
                if (b.type == "monitor")
                {
                    bool presentNow = EventTriggers.IsTrue(b);
                    stillTriggered = pendingRising ? presentNow : !presentNow;
                }
                else stillTriggered = EventTriggers.IsTrue(b);
                if (stillTriggered) Fire(b);
            }
        }

        // Сработать сразу или, если задана задержка, запланировать выстрел.
        // rising — направление перехода для перепроверки по истечении задержки.
        static void ScheduleOrFire(EventBinding b, string key, bool rising)
        {
            if (b.type == "schedule" || b.delay <= 0) Fire(b);
            else
            {
                pending[key] = DateTime.Now.AddSeconds(b.delay);
                pendingOnRise[key] = rising;
            }
        }

        static void Fire(EventBinding b)
        {
            if (applying) return;
            if (onFired != null) onFired(b);
        }

        // После правки правила состояние переснимается без выстрела.
        public static void Reload()
        {
            if (lastState != null) lastState.Clear();
            if (pending != null) pending.Clear();
            if (pendingOnRise != null) pendingOnRise.Clear();
            heavyDirty = 1;
        }

        public static void Dispose()
        {
            if (timer != null) { timer.Stop(); timer.Tick -= Tick; timer = null; }
            if (notifyWindow != null)
            {
                notifyWindow.RemoveHook(WndProc);
                notifyWindow.Dispose();
                notifyWindow = null;
            }
            if (lastState != null) lastState.Clear();
            if (pending != null) pending.Clear();
            if (pendingOnRise != null) pendingOnRise.Clear();
            onFired = null;
        }
    }
}
