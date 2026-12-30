using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace MonitorPresets
{
    // Диалог создания и редактирования правила события.
    public partial class EventDialog : Window
    {
        // Готовое правило; null, если диалог закрыт отменой.
        public EventBinding Binding { get; private set; }

        readonly List<string> presetNames;
        readonly List<string> iconNames;
        readonly List<string> windowNames;
        readonly List<MonitorInfo> brightnessMonitors = new List<MonitorInfo>();
        readonly List<MonitorInfo> dimmingMonitors = new List<MonitorInfo>();
        Dictionary<string, string> actionMonitorNames = new Dictionary<string, string>();
        readonly List<MonitorChangeRow> brightnessRows = new List<MonitorChangeRow>();
        bool loading;
        // «Значки из схемы» (fromPreset) храним флагом: в поле показываем «-».
        bool iconsFromPreset;
        bool brightnessUiUpdating;
        // Ключ исходного условия при редактировании: сам себя не считается дубликатом.
        public string originalConditionKey;

        sealed class MonitorChangeRow
        {
            public EventMonitorChange Change;
            public ComboBox MonitorCombo;
            public TextBox BrightnessBox;
            public TextBox DimmingBox;
            public Grid Row;
        }

        public EventDialog(EventBinding binding)
        {
            InitializeComponent();
            DialogFocus.Remember(this);
            DialogFocus.Init(this, TypeCombo);

            presetNames = new List<string>();
            foreach (Scheme sc in SchemeStore.LoadAll()) presetNames.Add(sc.name);
            iconNames = IconLayoutStore.List();
            windowNames = WindowLayoutStore.List();

            loading = true;
            IconCombo.SelectionChanged += delegate
            {
                if (loading) return;
                if (SelectedTag(IconCombo) != EventStore.FromPreset) iconsFromPreset = false;
            };
            foreach (string type in EventStore.Types)
            {
                var item = new ComboBoxItem { Content = EventStore.TypeName(type), Tag = type };
                TypeCombo.Items.Add(item);
            }

            AddChoice(PresetCombo, EventStore.None, EventStore.None, true);
            foreach (string name in presetNames)
            {
                Scheme sc = SchemeStore.FindScheme(name);
                bool hasBrightness = sc != null && sc.HasBrightnessData;
                bool hasDimming = sc != null && sc.HasDimmingData;
                AddChoice(PresetCombo, NameMarks.SchemeName(name, hasBrightness, hasDimming), name, false);
            }

            AddChoice(IconCombo, EventStore.None, EventStore.None, true);
            // Пункт "Значки" (fromPreset) дублировал заголовок столбца — убираем из списка,
            // но оставляем в Items скрытым, чтобы старые события с fromPreset открывались.
            AddHiddenChoice(IconCombo, Loc.T("Значки"), EventStore.FromPreset);
            foreach (string name in iconNames)
                AddChoice(IconCombo, NameMarks.IconName(name), name, false);

            AddChoice(WindowCombo, EventStore.None, EventStore.None, true);
            foreach (string name in windowNames)
                AddChoice(WindowCombo, NameMarks.WindowName(name), name, false);

            AddChoice(ProfileCombo, ProfileStore.None, ProfileStore.None, true);
            foreach (ProfileBinding profile in ProfileStore.Load())
                AddChoice(ProfileCombo, NameMarks.ProfileName(profile.name), profile.name, false);

            // Расписание: текстовые поля часов и минут по две цифры; диапазоны проверяются при добавлении.
            HourCombo.Text = "00";
            MinuteCombo.Text = "00";
            HourCombo.TextChanged += HourCombo_TextChanged;
            MinuteCombo.TextChanged += MinuteCombo_TextChanged;

            // Бездействие: единицы выбираются селектором, количество вводится текстом.
            UnitCombo.SelectedIndex = 1;

            // Питание: три режима; процент показываем только для порогов.
            AddChoice(PowerModeCombo, Loc.T("От сети"), "ac", false);
            AddChoice(PowerModeCombo, Loc.T("От батареи"), "battery", false);
            AddChoice(PowerConditionCombo, Loc.T("Меньше"), "below", false);
            AddChoice(PowerConditionCombo, Loc.T("Больше"), "above", false);
            PowerModeCombo.SelectedIndex = 0;
            PowerConditionCombo.SelectedIndex = 0;

            // Мониторы: подпись как во вкладке «Схема» — своё имя + краткий ID.
            try
            {
                Dictionary<string, string> names = Tools.LoadNames();
                foreach (MonitorInfo m in MonitorService.GetMonitors())
                {
                    if (!m.Active || m.Disconnected) continue;

                    string key = m.MonitorId.Length > 0 ? m.MonitorId :
                                 (m.ShortId.Length > 0 ? m.ShortId : m.Name);
                    string custom = "";
                    string value;
                    if (names.TryGetValue(key, out value)) custom = value ?? "";

                    string shortId = m.ShortId.Length > 0 ? m.ShortId : m.Name;
                    string label = custom.Length > 0 &&
                                   !string.Equals(custom, shortId, StringComparison.OrdinalIgnoreCase)
                                   ? custom + " (" + shortId + ")" : shortId;
                    AddChoice(MonitorCombo, label, m.ShortId, false);
                }
            }
            catch (Exception ex) { Log.Write("event dialog monitors: " + ex.Message); }
            if (MonitorCombo.Items.Count > 0) MonitorCombo.SelectedIndex = 0;

            // Событие «Подключение монитора»: направление — подключение / отключение / оба.
            AddChoice(MonitorModeCombo, Loc.T("Подключение"), EventStore.MonitorModeConnect, false);
            AddChoice(MonitorModeCombo, Loc.T("Отключение"), EventStore.MonitorModeDisconnect, false);
            AddChoice(MonitorModeCombo, Loc.T("Оба"), EventStore.MonitorModeBoth, false);
            SelectByTag(MonitorModeCombo, EventStore.MonitorModeConnect);

            // Приложения для триггера запуска/закрытия: имена процессов с расширением .exe.
            try
            {
                foreach (Process process in Process.GetProcesses())
                {
                    try
                    {
                        string name = process.ProcessName;
                        if (string.IsNullOrEmpty(name)) continue;
                        if (!name.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)) name += ".exe";
                        AddChoice(ForegroundCombo, name, name, false);
                        AddChoice(ProcessCombo, name, name, false);
                    }
                    catch (Exception ex) { Log.Write("event dialog process choice error: " + ex.Message); }
                }
            }
            catch (Exception ex) { Log.Write("event dialog processes: " + ex.Message); }
            ForegroundCombo.IsEditable = true;
            AddChoice(ForegroundModeCombo, Loc.T("Запуск"), "start", false);
            AddChoice(ForegroundModeCombo, Loc.T("Закрытие"), "stop", false);
            SelectByTag(ForegroundModeCombo, "start");

            // Новый тип "Процесс": открыто/закрыто вместо запуск/закрытие.
            AddChoice(ProcessModeCombo, Loc.T("Открытие"), "open", false);
            AddChoice(ProcessModeCombo, Loc.T("Закрытие"), "close", false);
            SelectByTag(ProcessModeCombo, "open");

            // Этап 131: список действий; ContentTemplate — чтобы выбор корректно отображался в поле.
            for (int ai = 0; ai < ActionKeys.Length; ai++)
                ActionCombo.Items.Add(new ComboBoxItem
                {
                    Content = new MarkedName(NameKind.None, Loc.T(EventStore.ActionName(ActionKeys[ai]))),
                    ContentTemplate = ActionCombo.FindResource("MarkedNameTemplate") as DataTemplate
                });

            // Сохранение профиля/раскладки по событию (образец — этап 130).
            AddChoice(SaveProfileCombo, EventStore.None, EventStore.None, true);
            foreach (ProfileBinding profile in ProfileStore.Load())
                AddChoice(SaveProfileCombo, NameMarks.ProfileName(profile.name), profile.name, false);
            AddChoice(SaveProfileCombo, Loc.T("Новый"), "@new", false);
            SaveProfileName.Text = Loc.T("Профиль") + " [N] [date]";

            AddChoice(SaveSchemeCombo, EventStore.None, EventStore.None, true);
            foreach (string name in presetNames)
                AddChoice(SaveSchemeCombo, NameMarks.SchemeName(name), name, false);
            AddChoice(SaveSchemeCombo, Loc.T("Новая"), "@new", false);
            SaveSchemeName.Text = Loc.T("Схема") + " [N] [date]";

            AddChoice(SaveIconsCombo, EventStore.None, EventStore.None, true);
            foreach (string name in iconNames)
                AddChoice(SaveIconsCombo, NameMarks.IconName(name), name, false);
            AddChoice(SaveIconsCombo, Loc.T("Новая"), "@new", false);
            SaveIconsName.Text = Loc.T("Значки") + " [N] [date]";

            AddChoice(SaveWindowsCombo, EventStore.None, EventStore.None, true);
            foreach (string name in windowNames)
                AddChoice(SaveWindowsCombo, NameMarks.WindowName(name), name, false);
            AddChoice(SaveWindowsCombo, Loc.T("Новая"), "@new", false);
            SaveWindowsName.Text = Loc.T("Окна") + " [N] [date]";

            // Мониторы для действия «Яркость»: затемнение поддерживают все включённые,
            // яркость — только с DDC/CI или WMI (для них поле яркости остаётся активным).
            try
            {
                actionMonitorNames = Tools.LoadNames();
                foreach (MonitorInfo m in MonitorService.GetMonitors())
                {
                    if (m == null || !m.Active || m.Disconnected) continue;
                    dimmingMonitors.Add(m);
                    bool supported = DemoMode.Enabled || DisplayService.GetBrightnessKind(m) != BrightnessKind.None;
                    if (supported) brightnessMonitors.Add(m);
                }
            }
            catch (Exception ex) { Log.Write("event dialog action monitors: " + ex.Message); }

            SelectByTag(TypeCombo, binding == null ? EventStore.None : binding.type);
            if (binding != null)
            {
                string initialAction = EventStore.ActionOf(binding);
                SelectAction(initialAction);
                ModeCombo.SelectedIndex = (binding.profileMode || initialAction == EventStore.ActionSaveProfile) ? 1 : 0;
                SelectByTag(ProfileCombo, binding.profile);
                ProfileSchemeCheck.IsChecked = binding.profileScheme;
                ProfileIconsCheck.IsChecked = binding.profileIcons;
                ProfileWindowsCheck.IsChecked = binding.profileWindows;
                SaveProfileSchemeCheck.IsChecked = binding.profileScheme;
                SaveProfileIconsCheck.IsChecked = binding.profileIcons;
                SaveProfileWindowsCheck.IsChecked = binding.profileWindows;
                SelectSaveTag(SaveProfileCombo, binding.saveProfile, NameKind.Profile);
                SelectSaveTag(SaveSchemeCombo, binding.saveScheme, NameKind.Scheme);
                SelectSaveTag(SaveIconsCombo, binding.saveIcons, NameKind.Icon);
                SelectSaveTag(SaveWindowsCombo, binding.saveWindows, NameKind.Window);
                SaveProfileName.Text = string.IsNullOrEmpty(binding.saveProfileTemplate) ? Loc.T("Профиль") + " [N] [date]" : binding.saveProfileTemplate;
                SaveSchemeName.Text = string.IsNullOrEmpty(binding.saveSchemeTemplate) ? Loc.T("Схема") + " [N] [date]" : binding.saveSchemeTemplate;
                SaveIconsName.Text = string.IsNullOrEmpty(binding.saveIconsTemplate) ? Loc.T("Значки") + " [N] [date]" : binding.saveIconsTemplate;
                SaveWindowsName.Text = string.IsNullOrEmpty(binding.saveWindowsTemplate) ? Loc.T("Окна") + " [N] [date]" : binding.saveWindowsTemplate;
                LoadBrightnessRows(binding.brightness, binding.dimming);
            }
            else
            {
                SelectAction(EventStore.ActionApplyProfile);
                // Пустой профиль должен выглядеть как «-», а не как пустое поле.
                SelectByTag(ProfileCombo, ProfileStore.None);
                SelectByTag(SaveProfileCombo, EventStore.None);
                SelectByTag(SaveSchemeCombo, EventStore.None);
                SelectByTag(SaveIconsCombo, EventStore.None);
                SelectByTag(SaveWindowsCombo, EventStore.None);
            }
            SelectByTag(PresetCombo, EventStore.PresetOf(binding));
            string existingIcons = EventStore.IconOf(binding);
            iconsFromPreset = existingIcons == EventStore.FromPreset;
            SelectByTag(IconCombo, iconsFromPreset ? EventStore.None : existingIcons);
            SelectByTag(WindowCombo, EventStore.WindowOf(binding));
            EnabledCheck.IsChecked = binding == null || binding.enabled;

            // Восстановить параметр и задержку существующего правила.
            if (binding != null)
            {
                string param = binding.param ?? "";
                switch (binding.type)
                {
                    case "schedule":
                        foreach (string part in param.Split(','))
                        {
                            string time = part.Trim();
                            if (time.Length > 0) TimeList.Items.Add(time);
                        }
                        string repeatMode = string.IsNullOrEmpty(binding.scheduleMode) ? "daily" : binding.scheduleMode;
                        for (int i = 0; i < RepeatCombo.Items.Count; i++)
                        {
                            ComboBoxItem item = RepeatCombo.Items[i] as ComboBoxItem;
                            if (item != null && item.Tag != null && item.Tag.ToString() == repeatMode)
                            {
                                RepeatCombo.SelectedIndex = i;
                                break;
                            }
                        }
                        string days = binding.scheduleDays ?? "";
                        CheckBox[] dayChecks = new CheckBox[] { Day1Check, Day2Check, Day3Check, Day4Check, Day5Check, Day6Check, Day7Check };
                        for (int d = 1; d <= 7; d++) dayChecks[d - 1].IsChecked = days.IndexOf(d.ToString()) >= 0;
                        DateTime onceDate;
                        if (DateTime.TryParseExact(binding.scheduleDate, "yyyy-MM-dd",
                                System.Globalization.CultureInfo.InvariantCulture,
                                System.Globalization.DateTimeStyles.None, out onceDate))
                            OnceDatePicker.SelectedDate = onceDate;
                        UpdateRepeatVisibility();
                        break;
                    case "idle":
                        UnitCombo.SelectedIndex = 1;
                        IdleTextBox.Text = param;
                        break;
                    case "power":
                        if (param.StartsWith("below:", StringComparison.Ordinal) && param.Length > 6)
                        {
                            SelectByTag(PowerModeCombo, "battery");
                            SelectByTag(PowerConditionCombo, "below");
                            PowerPercentBox.Text = param.Substring(6);
                        }
                        else if (param.StartsWith("above:", StringComparison.Ordinal) && param.Length > 6)
                        {
                            SelectByTag(PowerModeCombo, "battery");
                            SelectByTag(PowerConditionCombo, "above");
                            PowerPercentBox.Text = param.Substring(6);
                        }
                        else SelectByTag(PowerModeCombo, "ac");
                        break;
                    case "monitor":
                        // Монитор из правила может быть отключён и потому отсутствовать
                        // в списке активных. Добавляем синтетическую запись с исходным
                        // param, иначе SelectByTag выберет первый активный монитор и правка
                        // пресета/задержки молча подменит условие правила.
                        if (!string.IsNullOrEmpty(param) && !ContainsTag(MonitorCombo, param))
                            AddChoice(MonitorCombo, param + " (" + Loc.T("не подключён") + ")", param, false);
                        SelectByTag(MonitorCombo, param);
                        // Направление из правила; старые записи без поля — «Подключение».
                        SelectByTag(MonitorModeCombo, EventStore.MonitorModeOf(binding));
                        break;
                    case "foreground":
                    {
                        string proc;
                        string mode;
                        ForegroundTrigger.ParseParam(param, out proc, out mode);
                        ForegroundCombo.Text = proc;
                        SelectByTag(ForegroundModeCombo, mode);
                        break;
                    }
                    case "process":
                    {
                        string proc;
                        string mode;
                        ProcessTrigger.ParseParam(param, out proc, out mode);
                        ProcessCombo.Text = proc;
                        SelectByTag(ProcessModeCombo, mode);
                        break;
                    }
                }
                DelayBox.Text = binding.delay.ToString();
            }

            EnsureInitialBrightnessRow();
            loading = false;
            UpdateEditorVisibility();
            UpdateActionVisibility();
            UpdateSaveUi();
            Localizer.Apply(this);
            Loaded += delegate { Localizer.Apply(this); };
        }

        static void AddChoice(ComboBox combo, MarkedName name, string tag, bool dim)
        {
            var item = new ComboBoxItem
            {
                Content = name,
                ContentTemplate = combo.FindResource("MarkedNameTemplate") as DataTemplate,
                Tag = tag
            };
            if (dim) item.Foreground = (Brush)combo.FindResource("FgDim");
            combo.Items.Add(item);
        }

        static void AddChoice(ComboBox combo, string text, string tag, bool dim)
        {
            // Все пункты (включая «-») используют один MarkedNameTemplate:
            // иначе при смене выбранного пункта SelectionBoxItemTemplate
            // переключается между null и DataTemplate и поле может остаться пустым.
            var item = new ComboBoxItem
            {
                Content = new MarkedName(NameKind.None, text),
                ContentTemplate = combo.FindResource("MarkedNameTemplate") as DataTemplate,
                Tag = tag
            };
            if (dim) item.Foreground = (Brush)combo.FindResource("FgDim");
            combo.Items.Add(item);
        }

        static void AddHiddenChoice(ComboBox combo, string text, string tag)
        {
            var item = new ComboBoxItem { Content = text, Tag = tag, Visibility = Visibility.Collapsed };
            combo.Items.Add(item);
        }

        static void SelectByTag(ComboBox combo, string tag)
        {
            foreach (object obj in combo.Items)
            {
                var item = obj as ComboBoxItem;
                if (item != null && string.Equals(item.Tag as string, tag, StringComparison.Ordinal))
                {
                    combo.SelectedItem = item;
                    return;
                }
            }
            if (combo.Items.Count > 0) combo.SelectedIndex = 0;
        }

        // Есть ли в комбо элемент с таким значением (используется при редактировании).
        static bool ContainsTag(ComboBox combo, string tag)
        {
            foreach (object obj in combo.Items)
            {
                var item = obj as ComboBoxItem;
                if (item != null && string.Equals(item.Tag as string, tag, StringComparison.Ordinal))
                    return true;
            }
            return false;
        }

        static string SelectedTag(ComboBox combo)
        {
            var item = combo.SelectedItem as ComboBoxItem;
            return item == null ? EventStore.None : (item.Tag as string ?? EventStore.None);
        }

        static void SelectSaveTag(ComboBox combo, string value, NameKind kind)
        {
            string tag = string.IsNullOrEmpty(value) ? EventStore.None : value;
            if (!ContainsTag(combo, tag))
            {
                string text = tag == EventStore.None ? EventStore.None : tag;
                AddChoice(combo, new MarkedName(kind, text), tag, false);
            }
            SelectByTag(combo, tag);
        }

        string MonitorKey(MonitorInfo m)
        {
            if (m == null) return "";
            if (!string.IsNullOrEmpty(m.MonitorId)) return m.MonitorId;
            if (!string.IsNullOrEmpty(m.ShortId)) return m.ShortId;
            return m.Name ?? "";
        }

        string MonitorLabel(MonitorInfo m)
        {
            if (m == null) return "";
            string key = MonitorKey(m);
            string custom = "";
            string value;
            if (actionMonitorNames != null && actionMonitorNames.TryGetValue(key, out value)) custom = value ?? "";
            string shortId = !string.IsNullOrEmpty(m.ShortId) ? m.ShortId : (m.Name ?? "");
            return custom.Length > 0 && !string.Equals(custom, shortId, StringComparison.OrdinalIgnoreCase)
                ? custom + " (" + shortId + ")" : shortId;
        }

        static readonly string[] ActionKeys = new string[]
        {
            EventStore.ActionApplyProfile,
            EventStore.ActionSaveProfile,
            EventStore.ActionApplyLayout,
            EventStore.ActionSaveLayout,
            EventStore.ActionBrightness
        };

        void SelectAction(string action)
        {
            for (int i = 0; i < ActionKeys.Length; i++)
            {
                if (string.Equals(ActionKeys[i], action, StringComparison.Ordinal))
                {
                    ActionCombo.SelectedIndex = i;
                    return;
                }
            }
            ActionCombo.SelectedIndex = 0;
        }

        string SelectedAction()
        {
            if (ActionCombo == null) return EventStore.ActionApplyProfile;
            int i = ActionCombo.SelectedIndex;
            return i >= 0 && i < ActionKeys.Length ? ActionKeys[i] : EventStore.ActionApplyProfile;
        }

        void ActionCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (loading) return;
            ClearTimeError();
            UpdateActionVisibility();
        }

        void SaveCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (loading) return;
            UpdateSaveUi();
            SetError("");
        }

        static string TokenHintText()
        {
            return Loc.T("Поддерживаются") + ": [N], [date], [time], [datetime], [scheme], [mon]";
        }

        void UpdateSaveUi()
        {
            if (SaveProfileCombo == null || SaveProfileNameBox == null) return;
            string tokenHint = TokenHintText();
            if (SaveProfileTokenHint != null) SaveProfileTokenHint.Text = tokenHint;
            if (SaveLayoutTokenHint != null) SaveLayoutTokenHint.Text = tokenHint;
            string profileTarget = SelectedTag(SaveProfileCombo);
            bool profileNew = profileTarget == "@new";
            bool profileExisting = profileTarget != EventStore.None && !profileNew;
            SaveProfileNameBox.Visibility = profileNew ? Visibility.Visible : Visibility.Collapsed;
            SaveProfileOverwriteHint.Visibility = profileExisting ? Visibility.Visible : Visibility.Collapsed;
            SaveProfileOverwriteHint.Text = profileExisting ? Loc.T("Перезапишет «") + profileTarget + "»" : "";

            string schemeTarget = SelectedTag(SaveSchemeCombo);
            string iconsTarget = SelectedTag(SaveIconsCombo);
            string windowsTarget = SelectedTag(SaveWindowsCombo);
            bool schemeNew = schemeTarget == "@new";
            bool iconsNew = iconsTarget == "@new";
            bool windowsNew = windowsTarget == "@new";
            SaveSchemeNameBox.Visibility = schemeNew ? Visibility.Visible : Visibility.Collapsed;
            SaveIconsNameBox.Visibility = iconsNew ? Visibility.Visible : Visibility.Collapsed;
            SaveWindowsNameBox.Visibility = windowsNew ? Visibility.Visible : Visibility.Collapsed;

            bool schemeExisting = schemeTarget != EventStore.None && !schemeNew;
            bool iconsExisting = iconsTarget != EventStore.None && !iconsNew;
            bool windowsExisting = windowsTarget != EventStore.None && !windowsNew;
            SaveSchemeHint.Visibility = schemeExisting ? Visibility.Visible : Visibility.Collapsed;
            SaveIconsHint.Visibility = iconsExisting ? Visibility.Visible : Visibility.Collapsed;
            SaveWindowsHint.Visibility = windowsExisting ? Visibility.Visible : Visibility.Collapsed;
            SaveSchemeHint.Text = schemeExisting ? Loc.T("Перезапишет «") + schemeTarget + "»" : "";
            SaveIconsHint.Text = iconsExisting ? Loc.T("Перезапишет «") + iconsTarget + "»" : "";
            SaveWindowsHint.Text = windowsExisting ? Loc.T("Перезапишет «") + windowsTarget + "»" : "";

            SaveLayoutTokenHint.Visibility = (schemeNew || iconsNew || windowsNew) ? Visibility.Visible : Visibility.Collapsed;
        }

        void UpdateActionVisibility()
        {
            if (ActionCombo == null || ModeRow == null) return;
            string action = SelectedAction();
            bool applyProfile = action == EventStore.ActionApplyProfile;
            bool applyLayout = action == EventStore.ActionApplyLayout;
            bool saveProfile = action == EventStore.ActionSaveProfile;
            bool saveLayout = action == EventStore.ActionSaveLayout;
            bool brightness = action == EventStore.ActionBrightness;
            ModeRow.Visibility = (applyProfile || applyLayout) ? Visibility.Visible : Visibility.Collapsed;
            SaveProfilePanel.Visibility = saveProfile ? Visibility.Visible : Visibility.Collapsed;
            SaveLayoutPanel.Visibility = saveLayout ? Visibility.Visible : Visibility.Collapsed;
            BrightnessPanel.Visibility = brightness ? Visibility.Visible : Visibility.Collapsed;
            int desiredMode = (applyProfile || saveProfile) ? 1 : 0;
            if (ModeCombo.SelectedIndex != desiredMode) ModeCombo.SelectedIndex = desiredMode;
            UpdateModeRowLayout(applyProfile);
            UpdateSaveUi();
        }

        // Старая строка «Профиль/Отдельно» хранит 120-пиксельную колонку скрытого
        // держателя режима; в новом списке действий она не нужна — растягиваем поля.
        void UpdateModeRowLayout(bool profileMode)
        {
            if (ModeRow == null || ModeRow.ColumnDefinitions.Count < 7) return;
            ModeRow.ColumnDefinitions[0].Width = new GridLength(0);
            ModeRow.ColumnDefinitions[1].Width = new GridLength(0);
            ModeRow.ColumnDefinitions[2].Width = new GridLength(1, GridUnitType.Star);
            ModeRow.ColumnDefinitions[3].Width = new GridLength(8);
            ModeRow.ColumnDefinitions[4].Width = new GridLength(1, GridUnitType.Star);
            ModeRow.ColumnDefinitions[5].Width = new GridLength(8);
            ModeRow.ColumnDefinitions[6].Width = profileMode
                ? GridLength.Auto : new GridLength(1, GridUnitType.Star);
            PresetCombo.HorizontalAlignment = HorizontalAlignment.Stretch;
            IconCombo.HorizontalAlignment = HorizontalAlignment.Stretch;
            WindowCombo.HorizontalAlignment = HorizontalAlignment.Stretch;
            PresetCombo.Width = double.NaN;
            IconCombo.Width = double.NaN;
            WindowCombo.Width = double.NaN;
            ProfileCombo.HorizontalAlignment = HorizontalAlignment.Stretch;
            ProfileCombo.Width = double.NaN;
            if (ProfilePanel != null) ProfilePanel.Margin = new Thickness(0);
            Grid.SetColumnSpan(ProfileCombo, profileMode ? 3 : 5);
            Visibility captions = profileMode ? Visibility.Collapsed : Visibility.Visible;
            if (PresetCaption != null) PresetCaption.Visibility = captions;
            if (IconCaption != null) IconCaption.Visibility = captions;
            if (WindowCaption != null) WindowCaption.Visibility = captions;
            if (ProfileCaption != null) ProfileCaption.Visibility = profileMode ? Visibility.Visible : Visibility.Collapsed;
        }

        static string ChangeKey(EventMonitorChange c)
        {
            if (c == null) return "";
            if (!string.IsNullOrEmpty(c.monitorId)) return c.monitorId;
            if (!string.IsNullOrEmpty(c.shortId)) return c.shortId;
            return c.name ?? "";
        }

        static bool SameMonitor(EventMonitorChange a, EventMonitorChange b)
        {
            if (a == null || b == null) return false;
            if (!string.IsNullOrEmpty(a.monitorId) && !string.IsNullOrEmpty(b.monitorId) &&
                string.Equals(a.monitorId, b.monitorId, StringComparison.OrdinalIgnoreCase)) return true;
            if (!string.IsNullOrEmpty(a.shortId) && !string.IsNullOrEmpty(b.shortId) &&
                string.Equals(a.shortId, b.shortId, StringComparison.OrdinalIgnoreCase)) return true;
            if (!string.IsNullOrEmpty(a.name) && !string.IsNullOrEmpty(b.name) &&
                string.Equals(a.name, b.name, StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }

        static EventMonitorChange MakeChange(MonitorInfo m)
        {
            return new EventMonitorChange
            {
                monitorId = m == null ? "" : (m.MonitorId ?? ""),
                shortId = m == null ? "" : (m.ShortId ?? ""),
                name = m == null ? "" : (m.Name ?? "")
            };
        }

        MonitorInfo FindMonitorByKey(string key)
        {
            if (string.IsNullOrEmpty(key)) return null;
            foreach (MonitorInfo m in dimmingMonitors)
                if (m != null && string.Equals(MonitorKey(m), key, StringComparison.OrdinalIgnoreCase)) return m;
            return null;
        }

        MonitorInfo FindMonitorForChange(EventMonitorChange c)
        {
            if (c == null) return null;
            foreach (MonitorInfo m in dimmingMonitors)
            {
                if (m == null) continue;
                if (!string.IsNullOrEmpty(c.monitorId) && string.Equals(m.MonitorId, c.monitorId, StringComparison.OrdinalIgnoreCase)) return m;
                if (!string.IsNullOrEmpty(c.shortId) && string.Equals(m.ShortId, c.shortId, StringComparison.OrdinalIgnoreCase)) return m;
                if (!string.IsNullOrEmpty(c.name) && string.Equals(m.Name, c.name, StringComparison.OrdinalIgnoreCase)) return m;
            }
            return null;
        }

        string MonitorLabelForChange(EventMonitorChange c)
        {
            MonitorInfo m = FindMonitorForChange(c);
            if (m != null) return MonitorLabel(m);
            if (c == null) return "";
            return !string.IsNullOrEmpty(c.shortId) ? c.shortId : (string.IsNullOrEmpty(c.name) ? (c.monitorId ?? "") : c.name);
        }

        void LoadBrightnessRows(List<EventMonitorChange> brightness, List<EventMonitorChange> dimming)
        {
            if (brightness != null)
            {
                foreach (EventMonitorChange item in brightness)
                {
                    if (item == null) continue;
                    MonitorInfo m = FindMonitorForChange(item);
                    EventMonitorChange identity = m != null ? MakeChange(m) : new EventMonitorChange
                    {
                        monitorId = item.monitorId ?? "",
                        shortId = item.shortId ?? "",
                        name = item.name ?? ""
                    };
                    AddBrightnessRow(identity, item.value ?? "", "");
                }
            }
            if (dimming != null)
            {
                foreach (EventMonitorChange item in dimming)
                {
                    if (item == null) continue;
                    MonitorInfo m = FindMonitorForChange(item);
                    EventMonitorChange identity = m != null ? MakeChange(m) : new EventMonitorChange
                    {
                        monitorId = item.monitorId ?? "",
                        shortId = item.shortId ?? "",
                        name = item.name ?? ""
                    };
                    MonitorChangeRow row = null;
                    foreach (MonitorChangeRow existing in brightnessRows)
                    {
                        if (existing != null && SameMonitor(existing.Change, identity)) { row = existing; break; }
                    }
                    if (row != null)
                    {
                        if (row.DimmingBox != null && string.IsNullOrEmpty(row.DimmingBox.Text))
                            row.DimmingBox.Text = item.value ?? "";
                    }
                    else
                    {
                        AddBrightnessRow(identity, "", item.value ?? "");
                    }
                }
            }
            RebuildBrightnessRowCombos();
        }

        MonitorInfo FindFreeMonitor()
        {
            foreach (MonitorInfo m in dimmingMonitors)
            {
                if (m == null) continue;
                string key = MonitorKey(m);
                bool used = false;
                foreach (MonitorChangeRow row in brightnessRows)
                    if (row != null && string.Equals(ChangeKey(row.Change), key, StringComparison.OrdinalIgnoreCase)) { used = true; break; }
                if (!used) return m;
            }
            return null;
        }

        void EnsureInitialBrightnessRow()
        {
            if (brightnessRows.Count > 0) return;
            if (dimmingMonitors.Count == 0) { RebuildBrightnessRowCombos(); return; }
            AddBrightnessRow(MakeChange(dimmingMonitors[0]), "", "");
        }

        void AddBrightnessRow(EventMonitorChange change, string brightnessValue, string dimmingValue)
        {
            if (change == null) return;
            var grid = new Grid { Margin = new Thickness(0, 0, 0, 8) };
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(8) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(64) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(8) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(64) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(8) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(22) });
            var combo = new ComboBox { Height = 28, HorizontalAlignment = HorizontalAlignment.Stretch };
            var brightnessBox = new TextBox
            {
                Text = brightnessValue ?? "",
                Height = 28,
                HorizontalContentAlignment = HorizontalAlignment.Center,
                VerticalContentAlignment = VerticalAlignment.Center
            };
            var dimmingBox = new TextBox
            {
                Text = dimmingValue ?? "",
                Height = 28,
                HorizontalContentAlignment = HorizontalAlignment.Center,
                VerticalContentAlignment = VerticalAlignment.Center
            };
            var remove = new Button
            {
                Content = "×",
                Width = 22,
                Height = 28,
                Padding = new Thickness(0)
            };
            Grid.SetColumn(combo, 0);
            Grid.SetColumn(brightnessBox, 2);
            Grid.SetColumn(dimmingBox, 4);
            Grid.SetColumn(remove, 6);
            grid.Children.Add(combo);
            grid.Children.Add(brightnessBox);
            grid.Children.Add(dimmingBox);
            grid.Children.Add(remove);
            var row = new MonitorChangeRow
            {
                Change = change,
                MonitorCombo = combo,
                BrightnessBox = brightnessBox,
                DimmingBox = dimmingBox,
                Row = grid
            };
            combo.SelectionChanged += delegate
            {
                if (brightnessUiUpdating) return;
                MonitorInfo selected = FindMonitorByKey(SelectedTag(combo));
                if (selected != null) row.Change = MakeChange(selected);
                RebuildBrightnessRowCombos();
                SetError("");
            };
            remove.Click += delegate
            {
                brightnessRows.Remove(row);
                BrightnessListPanel.Children.Remove(grid);
                RebuildBrightnessRowCombos();
                SetError("");
            };
            brightnessRows.Add(row);
            BrightnessListPanel.Children.Add(grid);
            RebuildBrightnessRowCombos();
        }

        void RebuildBrightnessRowCombos()
        {
            if (BrightnessListPanel == null) return;
            bool previous = brightnessUiUpdating;
            brightnessUiUpdating = true;
            try
            {
                foreach (MonitorChangeRow row in brightnessRows)
                {
                    if (row == null || row.MonitorCombo == null) continue;
                    string currentKey = ChangeKey(row.Change);
                    row.MonitorCombo.Items.Clear();
                    foreach (MonitorInfo m in dimmingMonitors)
                    {
                        if (m == null) continue;
                        string key = MonitorKey(m);
                        bool usedByOther = false;
                        foreach (MonitorChangeRow other in brightnessRows)
                        {
                            if (other == null || other == row) continue;
                            if (string.Equals(ChangeKey(other.Change), key, StringComparison.OrdinalIgnoreCase)) { usedByOther = true; break; }
                        }
                        if (usedByOther) continue;
                        AddChoice(row.MonitorCombo, MonitorLabel(m), key, false);
                    }
                    if (!string.IsNullOrEmpty(currentKey) && !ContainsTag(row.MonitorCombo, currentKey))
                        AddChoice(row.MonitorCombo, MonitorLabelForChange(row.Change), currentKey, false);
                    SelectByTag(row.MonitorCombo, currentKey);
                    if (row.BrightnessBox != null)
                    {
                        MonitorInfo current = FindMonitorByKey(currentKey);
                        bool brightnessSupported = current == null || brightnessMonitors.Contains(current);
                        row.BrightnessBox.IsEnabled = brightnessSupported;
                    }
                }
            }
            finally { brightnessUiUpdating = previous; }
            if (AddBrightnessRowButton != null) AddBrightnessRowButton.IsEnabled = FindFreeMonitor() != null;
        }

        void AddBrightnessRow_Click(object sender, RoutedEventArgs e)
        {
            MonitorInfo m = FindFreeMonitor();
            if (m == null) return;
            AddBrightnessRow(MakeChange(m), "", "");
        }

        void ReadBrightnessChanges(out List<EventMonitorChange> brightness, out List<EventMonitorChange> dimming)
        {
            brightness = new List<EventMonitorChange>();
            dimming = new List<EventMonitorChange>();
            foreach (MonitorChangeRow row in brightnessRows)
            {
                if (row == null || row.Change == null) continue;
                string bValue = row.BrightnessBox == null ? "" : (row.BrightnessBox.Text ?? "").Trim();
                string dValue = row.DimmingBox == null ? "" : (row.DimmingBox.Text ?? "").Trim();
                if (row.BrightnessBox != null && row.BrightnessBox.IsEnabled && bValue.Length > 0)
                {
                    brightness.Add(new EventMonitorChange
                    {
                        monitorId = row.Change.monitorId ?? "",
                        shortId = row.Change.shortId ?? "",
                        name = row.Change.name ?? "",
                        value = bValue
                    });
                }
                if (dValue.Length > 0)
                {
                    dimming.Add(new EventMonitorChange
                    {
                        monitorId = row.Change.monitorId ?? "",
                        shortId = row.Change.shortId ?? "",
                        name = row.Change.name ?? "",
                        value = dValue
                    });
                }
            }
        }

        // Показать редактор, соответствующий выбранному типу события.
        void UpdateEditorVisibility()
        {
            string type = SelectedTag(TypeCombo);
            SchedulePanel.Visibility = type == "schedule" ? Visibility.Visible : Visibility.Collapsed;
            IdlePanel.Visibility = type == "idle" ? Visibility.Visible : Visibility.Collapsed;
            PowerPanel.Visibility = type == "power" ? Visibility.Visible : Visibility.Collapsed;
            MonitorPanel.Visibility = type == "monitor" ? Visibility.Visible : Visibility.Collapsed;
            ForegroundPanel.Visibility = type == "foreground" ? Visibility.Visible : Visibility.Collapsed;
            ProcessPanel.Visibility = type == "process" ? Visibility.Visible : Visibility.Collapsed;
            // Для расписания и бездействия задержка не используется.
            bool noDelay = type == "schedule" || type == "idle";
            DelayPanel.Visibility = noDelay ? Visibility.Collapsed : Visibility.Visible;

            string mode = SelectedTag(PowerModeCombo);
            bool percent = type == "power" && mode == "battery";
            PowerPercentPanel.Visibility = percent ? Visibility.Visible : Visibility.Collapsed;
            PowerPercentBox.Visibility = percent ? Visibility.Visible : Visibility.Collapsed;
        }

        // Собрать param выбранного типа в формате, ожидаемом детекторами.
        void UpdateRepeatVisibility()
        {
            ComboBoxItem selected = RepeatCombo.SelectedItem as ComboBoxItem;
            string mode = selected == null || selected.Tag == null ? "daily" : selected.Tag.ToString();
            WeekdaysPanel.Visibility = mode == "weekly" ? Visibility.Visible : Visibility.Collapsed;
            OnceDatePicker.Visibility = mode == "once" ? Visibility.Visible : Visibility.Collapsed;
            UpdateOnceHint(mode);
        }

        void UpdateOnceHint(string mode)
        {
            if (OnceHint == null) return;
            if (mode != "once")
            {
                OnceHint.Visibility = Visibility.Collapsed;
                return;
            }
            OnceHint.Visibility = Visibility.Visible;
            if (OnceDatePicker.SelectedDate.HasValue)
                OnceHint.Text = Loc.T("Событие сработает один раз ") +
                                OnceDatePicker.SelectedDate.Value.ToString("dd.MM.yyyy");
            else
                OnceHint.Text = Loc.T("Выберите дату — без неё событие не сохранится");
        }

        void OnceDatePicker_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            if (OnceHint == null || OnceDatePicker == null) return;
            ClearTimeError();
            ComboBoxItem selected = RepeatCombo.SelectedItem as ComboBoxItem;
            string mode = selected == null || selected.Tag == null ? "daily" : selected.Tag.ToString();
            UpdateOnceHint(mode);
        }

        void RepeatCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (WeekdaysPanel == null || OnceDatePicker == null || RepeatCombo == null || OnceHint == null) return;
            ClearTimeError();
            UpdateRepeatVisibility();
        }

        string BuildParam()
        {
            string type = SelectedTag(TypeCombo);
            switch (type)
            {
                case "schedule":
                    var times = new List<string>();
                    foreach (object item in TimeList.Items) times.Add(Convert.ToString(item));
                    return string.Join(",", times.ToArray());
                case "idle":
                    string raw = IdleTextBox.Text.Trim();
                    int value;
                    if (!int.TryParse(raw, out value)) return raw;
                    if (UnitCombo.SelectedIndex == 0)
                    {
                        // 30 с -> 1 мин, 60 с -> 1 мин, 90 с -> 2 мин.
                        value = value < 0 ? value : Math.Max(1, (value + 59) / 60);
                    }
                    return value.ToString(CultureInfo.InvariantCulture);
                case "power":
                {
                    string mode = SelectedTag(PowerModeCombo);
                    if (mode == "battery")
                    {
                        string cond = SelectedTag(PowerConditionCombo);
                        return cond + ":" + PowerPercentBox.Text.Trim();
                    }
                    return "ac";
                }
                case "monitor":
                    string shortId = SelectedTag(MonitorCombo);
                    return shortId == EventStore.None ? "" : shortId;
                case "foreground":
                {
                    string proc = ForegroundCombo.Text.Trim();
                    string mode = SelectedTag(ForegroundModeCombo);
                    if (mode != "start" && mode != "stop") mode = "start";
                    if (string.IsNullOrEmpty(proc)) return "";
                    return proc + "|" + mode;
                }
                case "process":
                {
                    string proc = ProcessCombo.Text.Trim();
                    string mode = SelectedTag(ProcessModeCombo);
                    if (mode != "open" && mode != "close") mode = "open";
                    if (string.IsNullOrEmpty(proc)) return "";
                    return proc + "|" + mode;
                }
            }
            return "";
        }

        void TypeCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateEditorVisibility();
            SetError("");
        }

        void PowerModeCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateEditorVisibility();
        }

        // В поля времени можно вводить только цифры.
        void DigitOnly_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            foreach (char c in e.Text)
            {
                if (!char.IsDigit(c)) { e.Handled = true; break; }
            }
        }

        // Уточнённая подсказка о допустимых часах и минутах. Старый ключ локализации
        // оставлен как запасной на случай, если новый перевод отсутствует.
        string TimeErrorHint()
        {
            string hint = Loc.T("Время ЧЧ:ММ: час 0–23, минуты 0–59");
            string legacy = Loc.T("Недопустимый формат времени");
            return string.IsNullOrEmpty(hint) ? legacy : hint;
        }

        // Любое изменение ввода времени, удаление записи или смена режима снимает
        // предыдущую ошибку валидации — она не должна «залипать» после исправления.
        void ClearTimeError()
        {
            TimeErrorText.Text = "";
            TimeErrorText.Visibility = Visibility.Collapsed;
            SetError("");
        }

        void HourCombo_TextChanged(object sender, TextChangedEventArgs e) { ClearTimeError(); }
        void MinuteCombo_TextChanged(object sender, TextChangedEventArgs e) { ClearTimeError(); }

        void AddTimeButton_Click(object sender, RoutedEventArgs e)
        {
            int hour, minute;
            if (!int.TryParse(HourCombo.Text, out hour) || hour < 0 || hour > 23)
            {
                TimeErrorText.Text = TimeErrorHint();
                TimeErrorText.Visibility = Visibility.Visible;
                return;
            }
            if (!int.TryParse(MinuteCombo.Text, out minute) || minute < 0 || minute > 59)
            {
                TimeErrorText.Text = TimeErrorHint();
                TimeErrorText.Visibility = Visibility.Visible;
                return;
            }
            string value = hour.ToString("00") + ":" + minute.ToString("00");
            foreach (object item in TimeList.Items)
            {
                if (string.Equals(Convert.ToString(item), value, StringComparison.Ordinal)) return;
            }
            TimeList.Items.Add(value);
            TimeErrorText.Visibility = Visibility.Collapsed;
            TimeErrorText.Text = "";
            SetError("");
        }

        void TimeList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            ClearTimeError();
            if (TimeList.SelectedItem != null) TimeList.Items.Remove(TimeList.SelectedItem);
        }

        void ModeCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ModeCombo == null || ProfilePanel == null) return;
            ClearTimeError();
            bool profileMode = ModeCombo.SelectedIndex == 1;
            Visibility separateVisibility = profileMode ? Visibility.Collapsed : Visibility.Visible;
            PresetCombo.Visibility = separateVisibility;
            IconCombo.Visibility = separateVisibility;
            WindowCombo.Visibility = separateVisibility;
            ProfileCombo.Visibility = profileMode ? Visibility.Visible : Visibility.Collapsed;
            ProfilePanel.Visibility = profileMode ? Visibility.Visible : Visibility.Collapsed;
            if (ModeSeparateButton != null) ModeSeparateButton.IsChecked = ModeCombo.SelectedIndex == 0;
            if (ModeProfileButton != null) ModeProfileButton.IsChecked = ModeCombo.SelectedIndex == 1;
        }

        // Сегментированный переключатель только задаёт состояние скрытому ModeCombo.
        void ModeSegment_Checked(object sender, RoutedEventArgs e)
        {
            if (ModeCombo == null) return;
            ModeCombo.SelectedIndex = sender == ModeProfileButton ? 1 : 0;
        }

        void PresetCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (loading) return;
            // При выборе схемы «Значки из схемы» становится значением по умолчанию;
            // явно выбранную раскладку не перезаписываем. В поле остаётся «-».
            string preset = SelectedTag(PresetCombo);
            string icons = SelectedTag(IconCombo);
            if (preset != EventStore.None && icons == EventStore.None)
                iconsFromPreset = true;
            else if (icons != EventStore.None || preset == EventStore.None)
                iconsFromPreset = false;
        }

        string IconTag()
        {
            string icons = SelectedTag(IconCombo);
            return icons == EventStore.None && iconsFromPreset ? EventStore.FromPreset : icons;
        }

        void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            string type = SelectedTag(TypeCombo);
            string action = SelectedAction();
            bool applyProfile = action == EventStore.ActionApplyProfile;
            bool saveProfile = action == EventStore.ActionSaveProfile;
            bool saveLayout = action == EventStore.ActionSaveLayout;
            bool brightnessAction = action == EventStore.ActionBrightness;
            bool profileMode = applyProfile || saveProfile;
            bool saveProfileCategories = saveProfile;
            List<EventMonitorChange> brightnessChanges = new List<EventMonitorChange>();
            List<EventMonitorChange> dimmingChanges = new List<EventMonitorChange>();
            if (brightnessAction) ReadBrightnessChanges(out brightnessChanges, out dimmingChanges);
            var b = new EventBinding
            {
                type = type,
                action = action,
                profileMode = profileMode,
                profile = SelectedTag(ProfileCombo),
                profileScheme = saveProfileCategories ? SaveProfileSchemeCheck.IsChecked == true : ProfileSchemeCheck.IsChecked == true,
                profileIcons = saveProfileCategories ? SaveProfileIconsCheck.IsChecked == true : ProfileIconsCheck.IsChecked == true,
                profileWindows = saveProfileCategories ? SaveProfileWindowsCheck.IsChecked == true : ProfileWindowsCheck.IsChecked == true,
                scheme = SelectedTag(PresetCombo),
                icons = IconTag(),
                windows = SelectedTag(WindowCombo),
                saveProfile = saveProfile ? SelectedTag(SaveProfileCombo) : EventStore.None,
                saveScheme = saveLayout ? SelectedTag(SaveSchemeCombo) : EventStore.None,
                saveIcons = saveLayout ? SelectedTag(SaveIconsCombo) : EventStore.None,
                saveWindows = saveLayout ? SelectedTag(SaveWindowsCombo) : EventStore.None,
                saveProfileTemplate = SaveProfileName.Text ?? "",
                saveSchemeTemplate = SaveSchemeName.Text ?? "",
                saveIconsTemplate = SaveIconsName.Text ?? "",
                saveWindowsTemplate = SaveWindowsName.Text ?? "",
                brightness = brightnessChanges,
                dimming = dimmingChanges,
                enabled = EnabledCheck.IsChecked == true
            };

            b.monitorMode = EventStore.MonitorModeOf(SelectedTag(MonitorModeCombo));
            b.param = BuildParam();
            ComboBoxItem repeatItem = RepeatCombo.SelectedItem as ComboBoxItem;
            b.scheduleMode = repeatItem == null || repeatItem.Tag == null ? "daily" : repeatItem.Tag.ToString();
            CheckBox[] saveDayChecks = new CheckBox[] { Day1Check, Day2Check, Day3Check, Day4Check, Day5Check, Day6Check, Day7Check };
            List<string> dayList = new List<string>();
            for (int dayIndex = 1; dayIndex <= 7; dayIndex++) if (saveDayChecks[dayIndex - 1].IsChecked == true) dayList.Add(dayIndex.ToString());
            b.scheduleDays = b.scheduleMode == "weekly" ? string.Join(",", dayList.ToArray()) : "";
            b.scheduleDate = (b.scheduleMode == "once" && OnceDatePicker.SelectedDate.HasValue)
                ? OnceDatePicker.SelectedDate.Value.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture) : "";
            int d;
            b.delay = type == "schedule" || type == "idle" ? 0 : (int.TryParse(DelayBox.Text, out d) ? d : -1);

            if (type == "power" && SelectedTag(PowerModeCombo) == "battery")
            {
                int pct;
                if (!int.TryParse(PowerPercentBox.Text.Trim(), out pct) || pct < 0 || pct > 100)
                {
                    SetError(Loc.T("Введите процент 0–100"));
                    return;
                }
            }

            if (brightnessAction)
            {
                var checks = new List<EventMonitorChange>();
                if (b.brightness != null) checks.AddRange(b.brightness);
                if (b.dimming != null) checks.AddRange(b.dimming);
                foreach (EventMonitorChange c in checks)
                {
                    int changeKind, changeAmount;
                    if (c == null || !EventStore.TryParseMonitorChange(c.value, out changeKind, out changeAmount))
                    {
                        SetError(Loc.T("Некорректное значение изменения"));
                        return;
                    }
                }
            }

            string error;
            if (applyProfile)
            {
                string profileError;
                bool profileOk = BindingProfiles.Validate(b.profile, b.profileScheme, b.profileIcons,
                    b.profileWindows, out profileError);
                error = profileOk ? null : profileError;
                if (error == null) error = EventStore.Validate(b, presetNames, iconNames, windowNames);
            }
            else
            {
                error = EventStore.Validate(b, presetNames, iconNames, windowNames);
            }
            if (error != null) { SetError(error); return; }

            // Запрет второго правила с тем же типом события и условием.
            string condition = EventStore.ConditionKey(b);
            int conflicts = 0;
            bool skippedOriginal = false;
            foreach (EventBinding rule in EventStore.Load().rules)
            {
                if (rule == null) continue;
                if (!string.Equals(EventStore.ConditionKey(rule), condition, StringComparison.Ordinal)) continue;
                if (!string.IsNullOrEmpty(originalConditionKey) && !skippedOriginal &&
                    string.Equals(originalConditionKey, condition, StringComparison.Ordinal))
                {
                    skippedOriginal = true;
                    continue;
                }
                conflicts++;
            }
            if (conflicts > 0) { SetError(Loc.T("Такое событие уже есть")); return; }

            Binding = b;
            DialogResult = true;
            Close();
        }

        void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        void SetError(string text)
        {
            ErrorText.Text = text ?? "";
            ErrorBadge.Visibility = string.IsNullOrEmpty(ErrorText.Text)
                ? Visibility.Collapsed : Visibility.Visible;
        }
    }
}
