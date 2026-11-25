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
        bool loading;

        public EventDialog(EventBinding binding)
        {
            InitializeComponent();

            presetNames = new List<string>();
            foreach (Scheme sc in SchemeStore.LoadAll()) presetNames.Add(sc.name);
            iconNames = IconLayoutStore.List();
            windowNames = WindowLayoutStore.List();

            loading = true;
            foreach (string type in EventStore.Types)
            {
                var item = new ComboBoxItem { Content = EventStore.TypeName(type), Tag = type };
                TypeCombo.Items.Add(item);
            }

            AddChoice(PresetCombo, EventStore.None, EventStore.None, true);
            foreach (string name in presetNames)
                AddChoice(PresetCombo, NameMarks.SchemeName(name), name, false);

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

            // Голосовая команда: кодовая фраза (wake) или постоянное прослушивание.
            AddChoice(VoiceModeCombo, Loc.T("С кодовой фразой"), "wake", false);
            AddChoice(VoiceModeCombo, Loc.T("Без кодовой фразы"), "continuous", false);
            SelectByTag(VoiceModeCombo, "wake");
            VoiceModeCombo.SelectionChanged += VoiceModeCombo_SelectionChanged;
            UpdateWakeHint();

            SelectByTag(TypeCombo, binding == null ? EventStore.None : binding.type);
            if (binding != null)
            {
                ModeCombo.SelectedIndex = binding.profileMode ? 1 : 0;
                SelectByTag(ProfileCombo, binding.profile);
                ProfileSchemeCheck.IsChecked = binding.profileScheme;
                ProfileIconsCheck.IsChecked = binding.profileIcons;
                ProfileWindowsCheck.IsChecked = binding.profileWindows;
            }
            SelectByTag(PresetCombo, EventStore.PresetOf(binding));
            SelectByTag(IconCombo, EventStore.IconOf(binding));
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
                    case "voice":
                    {
                        CommandBox.Text = param;
                        WakeWordBox.Text = binding.wakeWord ?? "";
                        SelectByTag(VoiceModeCombo, string.IsNullOrEmpty(binding.voiceMode) ? "wake" : binding.voiceMode);
                        break;
                    }
                }
                DelayBox.Text = binding.delay.ToString();
            }

            loading = false;
            UpdateEditorVisibility();
            Localizer.Apply(this);
            VoiceTriggerService.Instance.DictationFinished += VoiceDictationFinished;
            Closing += delegate { VoiceTriggerService.Instance.DictationFinished -= VoiceDictationFinished; };
        }

        static void AddChoice(ComboBox combo, string text, string tag, bool dim)
        {
            var item = new ComboBoxItem { Content = text, Tag = tag };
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
            VoicePanel.Visibility = type == "voice" ? Visibility.Visible : Visibility.Collapsed;
            WakeWordPanel.Visibility = type == "voice" && SelectedTag(VoiceModeCombo) == "wake"
                ? Visibility.Visible : Visibility.Collapsed;
            WakeWordMicButton.Visibility = WakeWordPanel.Visibility;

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
                case "voice":
                    return CommandBox.Text.Trim();
            }
            return "";
        }

        void TypeCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateEditorVisibility();
            SetError("");
        }

        void VoiceModeCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateEditorVisibility();
        }

        // Серый watermark виден, пока поле кодовой фразы пусто. При фокусе он скрывается,
        // чтобы не мешать вводу. Сам текст в WakeWordBox не пишется — в данные попадает
        // только введённое значение.
        void UpdateWakeHint()
        {
            WakeWordHint.Visibility = string.IsNullOrEmpty(WakeWordBox.Text)
                ? Visibility.Visible : Visibility.Collapsed;
        }

        void WakeWordBox_TextChanged(object sender, TextChangedEventArgs e) { UpdateWakeHint(); }
        void WakeWordBox_GotFocus(object sender, RoutedEventArgs e) { WakeWordHint.Visibility = Visibility.Collapsed; }
        void WakeWordBox_LostFocus(object sender, RoutedEventArgs e) { UpdateWakeHint(); }

        // Голосовой ввод в текстовые поля: повторное нажатие отменяет запись.
        void WakeWordMicButton_Click(object sender, RoutedEventArgs e)
        {
            ToggleDictation(WakeWordBox, WakeWordMicButton);
        }

        void CommandMicButton_Click(object sender, RoutedEventArgs e)
        {
            ToggleDictation(CommandBox, CommandMicButton);
        }

        void ToggleDictation(TextBox target, Button button)
        {
            VoiceTriggerService voice = VoiceTriggerService.Instance;
            if (voice.IsDictating)
            {
                voice.CancelDictation();
                ResetMicButtons();
                return;
            }
            SetMicRecording(button);
            if (!voice.CapturePhrase(delegate(string phrase)
            {
                Dispatcher.BeginInvoke(new Action(delegate
                {
                    target.Text = phrase;
                    UpdateWakeHint();
                    ResetMicButtons();
                }));
            }))
                ResetMicButtons();
        }

        // Векторный значок микрофона — не зависит от системного шрифта (emoji 🎤
        // отрисовывался мелким и обрезанным).
        object MicIcon()
        {
            Path icon = new Path();
            icon.Stretch = Stretch.Uniform;
            icon.Width = 14;
            icon.Height = 14;
            icon.Fill = (Brush)FindResource("Fg");
            icon.Data = Geometry.Parse("M12,14a3,3 0 0,0 3,-3V5a3,3 0 0,0 -6,0v6a3,3 0 0,0 3,3z M18,11a6,6 0 0,1 -12,0h2a4,4 0 0,0 8,0h2z M11,18h2v3h-2z");
            return icon;
        }

        void SetMicRecording(Button active)
        {
            WakeWordMicButton.Content = active == WakeWordMicButton ? (object)"⏹" : MicIcon();
            CommandMicButton.Content = active == CommandMicButton ? (object)"⏹" : MicIcon();
            WakeWordMicButton.ToolTip = active == WakeWordMicButton ? "Остановить запись" : "Записать голосом";
            CommandMicButton.ToolTip = active == CommandMicButton ? "Остановить запись" : "Записать голосом";
            WakeWordMicButton.IsEnabled = active == WakeWordMicButton;
            CommandMicButton.IsEnabled = active == CommandMicButton;
        }

        void ResetMicButtons()
        {
            WakeWordMicButton.Content = MicIcon();
            CommandMicButton.Content = MicIcon();
            WakeWordMicButton.ToolTip = "Записать голосом";
            CommandMicButton.ToolTip = "Записать голосом";
            WakeWordMicButton.IsEnabled = true;
            CommandMicButton.IsEnabled = true;
        }

        void VoiceDictationFinished()
        {
            Dispatcher.BeginInvoke(new Action(ResetMicButtons));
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
        }

        void PresetCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (loading) return;
            string preset = SelectedTag(PresetCombo);
            string icons = SelectedTag(IconCombo);
            // При выборе пресета «Из пресета» становится значением по умолчанию;
            // явно выбранную раскладку не перезаписываем.
            if (preset != EventStore.None && icons == EventStore.None)
                SelectByTag(IconCombo, EventStore.FromPreset);
            else if (preset == EventStore.None && icons == EventStore.FromPreset)
                SelectByTag(IconCombo, EventStore.None);
        }

        void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            string type = SelectedTag(TypeCombo);
            bool profileMode = ModeCombo.SelectedIndex == 1;
            var b = new EventBinding
            {
                type = type,
                profileMode = profileMode,
                profile = SelectedTag(ProfileCombo),
                profileScheme = ProfileSchemeCheck.IsChecked == true,
                profileIcons = ProfileIconsCheck.IsChecked == true,
                profileWindows = ProfileWindowsCheck.IsChecked == true,
                scheme = SelectedTag(PresetCombo),
                icons = SelectedTag(IconCombo),
                windows = SelectedTag(WindowCombo),
                enabled = EnabledCheck.IsChecked == true
            };
            b.voiceMode = SelectedTag(VoiceModeCombo);
            b.wakeWord = WakeWordBox.Text.Trim();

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

            string error;
            if (profileMode)
            {
                string profileError;
                bool profileOk = BindingProfiles.Validate(b.profile, b.profileScheme, b.profileIcons,
                    b.profileWindows, out profileError);
                error = profileOk ? null : profileError;
            }
            else
            {
                error = EventStore.Validate(b, presetNames, iconNames, windowNames);
            }
            if (error != null) { SetError(error); return; }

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
            ErrorText.Visibility = string.IsNullOrEmpty(ErrorText.Text)
                ? Visibility.Collapsed : Visibility.Visible;
        }
    }
}
