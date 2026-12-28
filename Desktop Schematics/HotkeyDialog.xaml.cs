using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace MonitorPresets
{
    // Диалог захвата сочетания клавиш и выбора пресета и/или раскладки значков.
    public partial class HotkeyDialog : Window
    {
        public HotkeyBinding Result { get; private set; }

        readonly List<string> presetNames;
        readonly List<string> iconNames;
        readonly List<string> windowNames;
        readonly string existingCombo;
        readonly bool duplicateMode;
        bool loading;
        // «Значки из схемы» (fromPreset) храним флагом: в поле показываем «-».
        bool iconsFromPreset;
        // Этап 130: состояние «Применить/Сохранить» × «Профиль/Раскладки».
        bool actionSave;
        bool brightnessUiUpdating;
        readonly List<MonitorInfo> brightnessMonitors = new List<MonitorInfo>();
        readonly List<MonitorInfo> dimmingMonitors = new List<MonitorInfo>();
        readonly List<HotkeyMonitorChangeRow> brightnessRows = new List<HotkeyMonitorChangeRow>();
        Dictionary<string, string> actionMonitorNames = new Dictionary<string, string>();
        sealed class HotkeyMonitorChangeRow
        {
            public EventMonitorChange Change;
            public ComboBox MonitorCombo;
            public TextBox BrightnessBox;
            public TextBox DimmingBox;
            public Grid Row;
        }
        // WPF не передаёт клавишу Win в Keyboard.Modifiers, а оболочка Windows
        // перехватывает Win+клавишу раньше окна. Поэтому комбинации с Win ловим
        // низкоуровневым хуком клавиатуры, пока открыт диалог.
        bool winHeld;
        bool ctrlHeld;
        bool altHeld;
        bool shiftHeld;
        IntPtr hookHandle;
        LowLevelKeyboardProc hookProc;

        delegate IntPtr LowLevelKeyboardProc(int nCode, IntPtr wParam, IntPtr lParam);

        [StructLayout(LayoutKind.Sequential)]
        struct KBDLLHOOKSTRUCT
        {
            public uint vkCode;
            public uint scanCode;
            public uint flags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        const int WH_KEYBOARD_LL = 13;
        const int WM_KEYDOWN = 0x0100;
        const int WM_KEYUP = 0x0101;
        const int WM_SYSKEYDOWN = 0x0104;
        const int WM_SYSKEYUP = 0x0105;
        const uint VK_LWIN = 0x5B;
        const uint VK_RWIN = 0x5C;
        const uint VK_SHIFT = 0x10;
        const uint VK_CONTROL = 0x11;
        const uint VK_MENU = 0x12;
        const uint VK_LSHIFT = 0xA0;
        const uint VK_RSHIFT = 0xA1;
        const uint VK_LCONTROL = 0xA2;
        const uint VK_RCONTROL = 0xA3;
        const uint VK_LMENU = 0xA4;
        const uint VK_RMENU = 0xA5;

        [DllImport("user32.dll", SetLastError = true)]
        static extern IntPtr SetWindowsHookEx(int idHook, LowLevelKeyboardProc lpfn, IntPtr hMod, uint dwThreadId);

        [DllImport("user32.dll", SetLastError = true)]
        static extern bool UnhookWindowsHookEx(IntPtr hhk);

        [DllImport("user32.dll")]
        static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

        [DllImport("kernel32.dll", CharSet = CharSet.Auto)]
        static extern IntPtr GetModuleHandle(string lpModuleName);

        [DllImport("user32.dll")]
        static extern short GetKeyState(int nVirtKey);

        // GetKeyState читает состояние из очереди сообщений потока и в хуке
        // может быть устаревшим (Alt, нажатый после Win, не отражался).
        // GetAsyncKeyState даёт реальное состояние клавиши на момент вызова.
        [DllImport("user32.dll")]
        static extern short GetAsyncKeyState(int vKey);

        static bool AsyncKeyDown(uint vk)
        {
            return (GetAsyncKeyState((int)vk) & 0x8000) != 0;
        }

        public HotkeyDialog(HotkeyBinding existing, IList<string> presetNamesList,
                            IList<string> iconNamesList, bool duplicate = false)
        {
            InitializeComponent();
            DialogFocus.Remember(this);
            DialogFocus.Init(this, ComboText);

            duplicateMode = duplicate;
            existingCombo = existing == null ? null : existing.combo;
            presetNames = new List<string>();
            if (presetNamesList != null) presetNames.AddRange(presetNamesList);
            iconNames = new List<string>();
            if (iconNamesList != null) iconNames.AddRange(iconNamesList);
            windowNames = WindowLayoutStore.List();

            loading = true;
            IconCombo.SelectionChanged += delegate
            {
                if (loading) return;
                if (SelectedTag(IconCombo) != HotkeyStore.FromPreset) iconsFromPreset = false;
            };
            AddChoice(PresetCombo, HotkeyStore.None, HotkeyStore.None, true, false);
            foreach (string name in presetNames)
            {
                Scheme sc = SchemeStore.FindScheme(name);
                bool hasBrightness = sc != null && sc.HasBrightnessData;
                bool hasDimming = sc != null && sc.HasDimmingData;
                AddChoice(PresetCombo, NameMarks.SchemeName(name, hasBrightness, hasDimming), name, false, false);
            }

            AddChoice(IconCombo, HotkeyStore.None, HotkeyStore.None, true, false);
            // Пункт "Значки" (fromPreset) дублировал заголовок столбца — убираем из списка,
            // но оставляем в Items скрытым, чтобы старые клавиши с fromPreset открывались.
            AddHiddenChoice(IconCombo, Loc.T("Значки"), HotkeyStore.FromPreset);
            foreach (string name in iconNames)
                AddChoice(IconCombo, NameMarks.IconName(name), name, false, false);

            AddChoice(WindowCombo, HotkeyStore.None, HotkeyStore.None, true, false);
            foreach (string name in windowNames)
                AddChoice(WindowCombo, NameMarks.WindowName(name), name, false, false);

            AddChoice(ProfileCombo, ProfileStore.None, ProfileStore.None, true, false);
            foreach (ProfileBinding profile in ProfileStore.Load())
                AddChoice(ProfileCombo, NameMarks.ProfileName(profile.name), profile.name, false, false);

            if (existing != null)
            {
                ComboText.Text = existing.combo;
                SelectByTag(PresetCombo, HotkeyStore.PresetOf(existing));
                string existingIcons = HotkeyStore.IconOf(existing);
                iconsFromPreset = existingIcons == HotkeyStore.FromPreset;
                SelectByTag(IconCombo, iconsFromPreset ? HotkeyStore.None : existingIcons);
                SelectByTag(WindowCombo, HotkeyStore.WindowOf(existing));
                ModeCombo.SelectedIndex = existing.profileMode ? 1 : 0;
                SelectByTag(ProfileCombo, existing.profile);
                ProfileSchemeCheck.IsChecked = existing.profileScheme;
                ProfileIconsCheck.IsChecked = existing.profileIcons;
                ProfileWindowsCheck.IsChecked = existing.profileWindows;
            }
            else
            {
                SelectByTag(PresetCombo, HotkeyStore.None);
                iconsFromPreset = false;
                SelectByTag(IconCombo, HotkeyStore.None);
                SelectByTag(WindowCombo, HotkeyStore.None);
                // Пустой профиль должен выглядеть как «-», а не как пустое поле.
                SelectByTag(ProfileCombo, ProfileStore.None);
            }

            // Этап 130: цели сохранения (существующие + «Новый/Новая»).
            PopulateSaveCombo(SaveProfileCombo, ProfileStore.Load().Select(p => p.name), "@new", NameKind.Profile);
            PopulateSaveCombo(SaveSchemeCombo, presetNames, "@new", NameKind.Scheme);
            PopulateSaveCombo(SaveIconsCombo, iconNames, "@new", NameKind.Icon);
            PopulateSaveCombo(SaveWindowsCombo, windowNames, "@new", NameKind.Window);

            // Этап 131: единый список действий; ContentTemplate — чтобы выбор корректно отображался в поле.
            for (int ai = 0; ai < ActionKeys.Length; ai++)
                ActionCombo.Items.Add(new ComboBoxItem
                {
                    Content = new MarkedName(NameKind.None, Loc.T(EventStore.ActionName(ActionKeys[ai]))),
                    ContentTemplate = ActionCombo.FindResource("MarkedNameTemplate") as DataTemplate
                });

            // Мониторы для действия «Яркость»: затемнение поддерживают все включённые,
            // яркость — только с DDC/CI или WMI.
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
            catch (Exception ex) { Log.Write("hotkey dialog action monitors: " + ex.Message); }

            string initialAction = existing != null ? HotkeyStore.ActionOf(existing) : EventStore.ActionApplyLayout;
            if (existing != null)
            {
                actionSave = existing.saveMode;
                ModeCombo.SelectedIndex = existing.profileMode ? 1 : 0;
                SelectByTag(SaveProfileCombo, string.IsNullOrEmpty(existing.saveProfile) ? "-" : existing.saveProfile);
                SelectByTag(SaveSchemeCombo, string.IsNullOrEmpty(existing.saveScheme) ? "-" : existing.saveScheme);
                SelectByTag(SaveIconsCombo, string.IsNullOrEmpty(existing.saveIcons) ? "-" : existing.saveIcons);
                SelectByTag(SaveWindowsCombo, string.IsNullOrEmpty(existing.saveWindows) ? "-" : existing.saveWindows);
                SaveProfileName.Text = string.IsNullOrEmpty(existing.saveProfileTemplate) ? Loc.T("Профиль") + " [N] [date]" : existing.saveProfileTemplate;
                SaveSchemeName.Text = string.IsNullOrEmpty(existing.saveSchemeTemplate) ? Loc.T("Схема") + " [N] [date]" : existing.saveSchemeTemplate;
                SaveIconsName.Text = string.IsNullOrEmpty(existing.saveIconsTemplate) ? Loc.T("Значки") + " [N] [date]" : existing.saveIconsTemplate;
                SaveWindowsName.Text = string.IsNullOrEmpty(existing.saveWindowsTemplate) ? Loc.T("Окна") + " [N] [date]" : existing.saveWindowsTemplate;
                SaveProfileSchemeCheck.IsChecked = existing.profileScheme;
                SaveProfileIconsCheck.IsChecked = existing.profileIcons;
                SaveProfileWindowsCheck.IsChecked = existing.profileWindows;
                LoadBrightnessRows(existing.brightness, existing.dimming);
            }
            else
            {
                SelectByTag(SaveProfileCombo, "-");
                SelectByTag(SaveSchemeCombo, "-");
                SelectByTag(SaveIconsCombo, "-");
                SelectByTag(SaveWindowsCombo, "-");
                SaveProfileName.Text = Loc.T("Профиль") + " [N] [date]";
                SaveSchemeName.Text = Loc.T("Схема") + " [N] [date]";
                SaveIconsName.Text = Loc.T("Значки") + " [N] [date]";
                SaveWindowsName.Text = Loc.T("Окна") + " [N] [date]";
            }
            EnsureInitialBrightnessRow();
            SelectAction(initialAction);
            loading = false;
            // Скрытый держатель ModeCombo больше не занимает 120 px слева;
            // строка полей применения и строка сохранения живут в разных строках сетки.
            Grid.SetRow(ApplyGrid, 4);
            ApplyGrid.ColumnDefinitions[0].Width = new GridLength(0);
            ApplyGrid.ColumnDefinitions[1].Width = new GridLength(0);
            // Зазоры между полями раскладок — 8 px, как в строке «Сохранить».
            ApplyGrid.ColumnDefinitions[3].Width = new GridLength(8);
            ApplyGrid.ColumnDefinitions[5].Width = new GridLength(8);
            ApplyGrid.ColumnDefinitions[2].Width = new GridLength(1, GridUnitType.Star);
            ApplyGrid.ColumnDefinitions[4].Width = new GridLength(1, GridUnitType.Star);
            ApplyGrid.ColumnDefinitions[6].Width = new GridLength(1, GridUnitType.Star);
            PresetCombo.Width = double.NaN;
            IconCombo.Width = double.NaN;
            WindowCombo.Width = double.NaN;
            PresetCombo.HorizontalAlignment = HorizontalAlignment.Stretch;
            IconCombo.HorizontalAlignment = HorizontalAlignment.Stretch;
            WindowCombo.HorizontalAlignment = HorizontalAlignment.Stretch;
            // В режиме «Применить + Профиль» профиль тянется на три колонки,
            // переключатели категорий остаются справа без пустого разрыва.
            Grid.SetColumnSpan(ProfileCombo, 3);
            ProfileCombo.Width = double.NaN;
            ProfileCombo.HorizontalAlignment = HorizontalAlignment.Stretch;
            UpdateActionVisibility();

            Localizer.Apply(this);
            Loaded += delegate
            {
                Localizer.Apply(this);
                InstallHook();
            };
            Closed += delegate { UninstallHook(); };
        }

        void InstallHook()
        {
            if (hookHandle != IntPtr.Zero) return;
            hookProc = HookCallback;
            hookHandle = SetWindowsHookEx(WH_KEYBOARD_LL, hookProc, GetModuleHandle(null), 0);
        }

        void UninstallHook()
        {
            if (hookHandle == IntPtr.Zero) return;
            UnhookWindowsHookEx(hookHandle);
            hookHandle = IntPtr.Zero;
            hookProc = null;
            ResetHeldKeys();
        }

        void ResetHeldKeys()
        {
            winHeld = false;
            ctrlHeld = false;
            altHeld = false;
            shiftHeld = false;
        }

        IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0)
            {
                var info = (KBDLLHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(KBDLLHOOKSTRUCT));
                int msg = wParam.ToInt32();
                bool down = msg == WM_KEYDOWN || msg == WM_SYSKEYDOWN;
                bool up = msg == WM_KEYUP || msg == WM_SYSKEYUP;

                if (info.vkCode == VK_LWIN || info.vkCode == VK_RWIN)
                {
                    if (down) winHeld = true;
                    else if (up) winHeld = false;
                    // Глушим Win, иначе открывается «Пуск» и клавиша уходит в оболочку.
                    return new IntPtr(1);
                }

                // Запоминаем состояние модификаторов по факту нажатия/отпускания.
                // Парные VK (левый/правый) тоже учитываем.
                if (down || up)
                {
                    uint vk = info.vkCode;
                    if (vk == VK_CONTROL || vk == VK_LCONTROL || vk == VK_RCONTROL) ctrlHeld = down;
                    else if (vk == VK_MENU || vk == VK_LMENU || vk == VK_RMENU) altHeld = down;
                    else if (vk == VK_SHIFT || vk == VK_LSHIFT || vk == VK_RSHIFT) shiftHeld = down;
                }

                if (down && winHeld && ComboText.IsKeyboardFocused)
                {
                    // Модификаторы и навигацию не считаем основной клавишей.
                    if (IsModifierVk(info.vkCode) || info.vkCode == 0x09 ||
                        info.vkCode == 0x0D || info.vkCode == 0x1B)
                        return CallNextHookEx(hookHandle, nCode, wParam, lParam);

                    ModifierKeys mods = ModifierKeys.Windows;
                    if (ctrlHeld || AsyncKeyDown(VK_CONTROL)) mods |= ModifierKeys.Control;
                    if (altHeld || AsyncKeyDown(VK_MENU)) mods |= ModifierKeys.Alt;
                    if (shiftHeld || AsyncKeyDown(VK_SHIFT)) mods |= ModifierKeys.Shift;
                    string combo = HotkeyStore.Format(mods,
                        KeyInterop.KeyFromVirtualKey((int)info.vkCode));
                    if (!string.IsNullOrEmpty(combo))
                    {
                        ComboText.Text = combo;
                        SetError("");
                        return new IntPtr(1);
                    }
                }
            }
            return CallNextHookEx(hookHandle, nCode, wParam, lParam);
        }

        static bool IsModifierVk(uint vk)
        {
            return vk == VK_SHIFT || vk == VK_LSHIFT || vk == VK_RSHIFT ||
                   vk == VK_CONTROL || vk == VK_LCONTROL || vk == VK_RCONTROL ||
                   vk == VK_MENU || vk == VK_LMENU || vk == VK_RMENU;
        }

        static void AddChoice(ComboBox combo, MarkedName name, string tag, bool dim, bool bold)
        {
            var item = new ComboBoxItem
            {
                Content = name,
                ContentTemplate = combo.FindResource("MarkedNameTemplate") as DataTemplate,
                Tag = tag
            };
            if (dim) item.Foreground = (Brush)combo.FindResource("FgDim");
            if (bold) item.FontWeight = FontWeights.Bold;
            combo.Items.Add(item);
        }

        static void AddChoice(ComboBox combo, string text, string tag, bool dim, bool bold)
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
            if (bold) item.FontWeight = FontWeights.Bold;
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

        static string SelectedTag(ComboBox combo)
        {
            var item = combo.SelectedItem as ComboBoxItem;
            return item == null ? HotkeyStore.None : (item.Tag as string ?? HotkeyStore.None);
        }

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

        void ModeCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ModeCombo == null || ProfilePanel == null) return;
            bool profileMode = ModeCombo.SelectedIndex == 1;
            Visibility separateVisibility = profileMode ? Visibility.Collapsed : Visibility.Visible;
            PresetCombo.Visibility = separateVisibility;
            IconCombo.Visibility = separateVisibility;
            WindowCombo.Visibility = separateVisibility;
            if (PresetLabel != null) PresetLabel.Visibility = separateVisibility;
            if (IconLabel != null) IconLabel.Visibility = separateVisibility;
            if (WindowLabel != null) WindowLabel.Visibility = separateVisibility;
            if (ProfileLabel != null) ProfileLabel.Visibility = profileMode ? Visibility.Visible : Visibility.Collapsed;
            ProfileCombo.Visibility = profileMode ? Visibility.Visible : Visibility.Collapsed;
            ProfilePanel.Visibility = profileMode ? Visibility.Visible : Visibility.Collapsed;
            if (ApplyGrid != null && ApplyGrid.ColumnDefinitions.Count >= 7)
            {
                ApplyGrid.ColumnDefinitions[6].Width = profileMode
                    ? GridLength.Auto : new GridLength(1, GridUnitType.Star);
                // В профиле зазор до переключателей = 2 + отступ панели 6 = 8, как в «Сохранить».
                ApplyGrid.ColumnDefinitions[5].Width = new GridLength(profileMode ? 2 : 8);
            }
            if (ModeSeparateButton != null) ModeSeparateButton.IsChecked = ModeCombo.SelectedIndex == 0;
            if (ModeProfileButton != null) ModeProfileButton.IsChecked = ModeCombo.SelectedIndex == 1;
            RefreshSaveUi();
        }

        // Сегментированный переключатель только задаёт состояние скрытому ModeCombo.
        void ModeSegment_Checked(object sender, RoutedEventArgs e)
        {
            if (ModeCombo == null) return;
            ModeCombo.SelectedIndex = sender == ModeProfileButton ? 1 : 0;
        }

        // ---- Этап 130: два выбора в одну строку + панели сохранения ----

        static void PopulateSaveCombo(ComboBox combo, IEnumerable<string> names, string newTag, NameKind kind)
        {
            if (combo == null) return;
            combo.Items.Clear();
            AddChoice(combo, "-", "-", true, false);
            foreach (string n in names)
                if (!string.IsNullOrEmpty(n)) AddChoice(combo, new MarkedName(kind, n), n, false, false);
            AddChoice(combo, Loc.T("Новый"), newTag, false, true);
            combo.SelectedIndex = 0;
        }

        void ActionSegment_Checked(object sender, RoutedEventArgs e)
        {
            if (loading || SaveRow == null) return;
            actionSave = sender == ActionSaveButton;
            SetError("");
            RefreshSaveUi();
        }

        void ObjectSegment_Checked(object sender, RoutedEventArgs e)
        {
            if (loading || SaveRow == null || ModeCombo == null) return;
            ModeCombo.SelectedIndex = sender == ObjectProfileButton ? 1 : 0;
            SetError("");
            RefreshSaveUi();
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
            if (ActionCombo == null) return EventStore.ActionApplyLayout;
            int i = ActionCombo.SelectedIndex;
            return i >= 0 && i < ActionKeys.Length ? ActionKeys[i] : EventStore.ActionApplyLayout;
        }

        void ActionCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (loading) return;
            SetError("");
            UpdateActionVisibility();
        }

        void UpdateActionVisibility()
        {
            if (ActionCombo == null || ModeCombo == null || ApplyGrid == null || SaveRow == null) return;
            string action = SelectedAction();
            actionSave = action == EventStore.ActionSaveProfile || action == EventStore.ActionSaveLayout;
            int desiredMode = (action == EventStore.ActionApplyProfile || action == EventStore.ActionSaveProfile) ? 1 : 0;
            if (ModeCombo.SelectedIndex != desiredMode) ModeCombo.SelectedIndex = desiredMode;
            RefreshSaveUi();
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
                    HotkeyMonitorChangeRow row = null;
                    foreach (HotkeyMonitorChangeRow existing in brightnessRows)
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
                foreach (HotkeyMonitorChangeRow row in brightnessRows)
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
            var row = new HotkeyMonitorChangeRow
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
                foreach (HotkeyMonitorChangeRow row in brightnessRows)
                {
                    if (row == null || row.MonitorCombo == null) continue;
                    string currentKey = ChangeKey(row.Change);
                    row.MonitorCombo.Items.Clear();
                    foreach (MonitorInfo m in dimmingMonitors)
                    {
                        if (m == null) continue;
                        string key = MonitorKey(m);
                        bool usedByOther = false;
                        foreach (HotkeyMonitorChangeRow other in brightnessRows)
                        {
                            if (other == null || other == row) continue;
                            if (string.Equals(ChangeKey(other.Change), key, StringComparison.OrdinalIgnoreCase)) { usedByOther = true; break; }
                        }
                        if (usedByOther) continue;
                        AddChoice(row.MonitorCombo, MonitorLabel(m), key, false, false);
                    }
                    if (!string.IsNullOrEmpty(currentKey) && !ContainsTag(row.MonitorCombo, currentKey))
                        AddChoice(row.MonitorCombo, MonitorLabelForChange(row.Change), currentKey, false, false);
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
            foreach (HotkeyMonitorChangeRow row in brightnessRows)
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

        void RefreshSaveUi()
        {
            if (ActionApplyButton == null || ModeCombo == null || ApplyGrid == null ||
                SaveRow == null || SaveProfilePanel == null || SaveLayoutsPanel == null ||
                SaveProfileNameBox == null || SaveSchemeNameBox == null ||
                SaveIconsNameBox == null || SaveWindowsNameBox == null) return;
            bool profileMode = ModeCombo.SelectedIndex == 1;
            bool brightnessAction = SelectedAction() == EventStore.ActionBrightness;
            ActionApplyButton.IsChecked = !actionSave;
            ActionSaveButton.IsChecked = actionSave;
            ObjectProfileButton.IsChecked = profileMode;
            ObjectLayoutsButton.IsChecked = !profileMode;
            if (ModeSegmentBorder != null) ModeSegmentBorder.Visibility = Visibility.Collapsed;
            // В режиме «Применить» показываем строку полей, в «Сохранить» — панель сохранения, в «Изменить яркость» — яркость/затемнение.
            ApplyGrid.Visibility = (actionSave || brightnessAction) ? Visibility.Collapsed : Visibility.Visible;
            ApplyGrid.Margin = new Thickness(0, 0, 0, 0);
            SaveRow.Visibility = actionSave ? Visibility.Visible : Visibility.Collapsed;
            if (BrightnessPanel != null) BrightnessPanel.Visibility = brightnessAction ? Visibility.Visible : Visibility.Collapsed;
            SaveProfilePanel.Visibility = actionSave && profileMode ? Visibility.Visible : Visibility.Collapsed;
            SaveLayoutsPanel.Visibility = actionSave && !profileMode ? Visibility.Visible : Visibility.Collapsed;
            if (actionSave)
            {
                SaveProfileNameBox.Visibility = SelectedTag(SaveProfileCombo) == "@new" ? Visibility.Visible : Visibility.Collapsed;
                SaveSchemeNameBox.Visibility = SelectedTag(SaveSchemeCombo) == "@new" ? Visibility.Visible : Visibility.Collapsed;
                SaveIconsNameBox.Visibility = SelectedTag(SaveIconsCombo) == "@new" ? Visibility.Visible : Visibility.Collapsed;
                SaveWindowsNameBox.Visibility = SelectedTag(SaveWindowsCombo) == "@new" ? Visibility.Visible : Visibility.Collapsed;
                UpdateOverwriteHints();
            }
            RefreshTokenHints();
        }

        static string TokenHintText()
        {
            return Loc.T("Поддерживаются") + ": [N], [date], [time], [datetime], [scheme], [mon]";
        }

        // Подсказка о токенах вместо кнопок: в профиле — под полем имени,
        // в раскладке — под тройкой полей, если открыто хотя бы одно имя.
        void RefreshTokenHints()
        {
            if (SaveProfileTokenHint != null) SaveProfileTokenHint.Text = TokenHintText();
            if (SaveLayoutTokenHint == null || SaveSchemeNameBox == null || SaveIconsNameBox == null ||
                SaveWindowsNameBox == null) return;
            SaveLayoutTokenHint.Text = TokenHintText();
            bool anyName = actionSave && SaveLayoutsPanel.Visibility == Visibility.Visible &&
                (SaveSchemeNameBox.Visibility == Visibility.Visible ||
                 SaveIconsNameBox.Visibility == Visibility.Visible ||
                 SaveWindowsNameBox.Visibility == Visibility.Visible);
            SaveLayoutTokenHint.Visibility = anyName ? Visibility.Visible : Visibility.Collapsed;
        }

        static void SetOverwriteHint(TextBlock hint, ComboBox combo, string kind)
        {
            if (hint == null) return;
            string tag = SelectedTag(combo);
            bool existing = tag != "-" && tag != "@new";
            hint.Visibility = existing ? Visibility.Visible : Visibility.Collapsed;
            if (existing) hint.Text = Loc.T("Перезапишет «") + tag + "»";
        }

        void UpdateOverwriteHints()
        {
            SetOverwriteHint(ProfileOverwriteHint, SaveProfileCombo, "Профиль");
            SetOverwriteHint(SchemeOverwriteHint, SaveSchemeCombo, "Схема");
            SetOverwriteHint(IconsOverwriteHint, SaveIconsCombo, "Значки");
            SetOverwriteHint(WindowsOverwriteHint, SaveWindowsCombo, "Окна");
        }

        void SaveProfileCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (loading || SaveProfileNameBox == null) return;
            SaveProfileNameBox.Visibility = SelectedTag(SaveProfileCombo) == "@new" ? Visibility.Visible : Visibility.Collapsed;
            SetOverwriteHint(ProfileOverwriteHint, SaveProfileCombo, "Профиль");
            RefreshTokenHints();
        }

        void SaveLayoutCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (loading) return;
            if (sender == SaveSchemeCombo)
            {
                SaveSchemeNameBox.Visibility = SelectedTag(SaveSchemeCombo) == "@new" ? Visibility.Visible : Visibility.Collapsed;
                SetOverwriteHint(SchemeOverwriteHint, SaveSchemeCombo, "Схема");
            }
            else if (sender == SaveIconsCombo)
            {
                SaveIconsNameBox.Visibility = SelectedTag(SaveIconsCombo) == "@new" ? Visibility.Visible : Visibility.Collapsed;
                SetOverwriteHint(IconsOverwriteHint, SaveIconsCombo, "Значки");
            }
            else if (sender == SaveWindowsCombo)
            {
                SaveWindowsNameBox.Visibility = SelectedTag(SaveWindowsCombo) == "@new" ? Visibility.Visible : Visibility.Collapsed;
                SetOverwriteHint(WindowsOverwriteHint, SaveWindowsCombo, "Окна");
            }
            RefreshTokenHints();
        }

        void PresetCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (loading) return;
            // При выборе схемы «Значки из схемы» становится значением по умолчанию;
            // явно выбранную раскладку не перезаписываем. В поле остаётся «-».
            string preset = SelectedTag(PresetCombo);
            string icons = SelectedTag(IconCombo);
            if (preset != HotkeyStore.None && icons == HotkeyStore.None)
                iconsFromPreset = true;
            else if (icons != HotkeyStore.None || preset == HotkeyStore.None)
                iconsFromPreset = false;
        }

        string IconTag()
        {
            string icons = SelectedTag(IconCombo);
            return icons == HotkeyStore.None && iconsFromPreset ? HotkeyStore.FromPreset : icons;
        }

        void ComboText_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            // Навигация и отмена не являтся горячей клавишей.
            if (e.Key == Key.Escape || e.Key == Key.Tab || e.Key == Key.Enter) return;
            e.Handled = true;

            // Одни модификаторы комбинацией не считаем — ждём обычную клавишу.
            switch (e.Key)
            {
                case Key.LeftCtrl:
                case Key.RightCtrl:
                case Key.LeftAlt:
                case Key.RightAlt:
                case Key.LeftShift:
                case Key.RightShift:
                    // Обычные модификаторы уже видны через Keyboard.Modifiers;
                    // Win в них не входит, поэтому его запоминаем отдельно.
                    return;
                case Key.LWin:
                case Key.RWin:
                    winHeld = true;
                    return;
            }

            ModifierKeys mods = Keyboard.Modifiers;
            if (winHeld) mods |= ModifierKeys.Windows;
            string combo = HotkeyStore.Format(mods, e.Key);
            if (string.IsNullOrEmpty(combo))
            {
                SetError(Loc.T("Нужен хотя бы один модификатор"));
                return;
            }

            ComboText.Text = combo;
            SetError("");
        }

        void ComboText_PreviewKeyUp(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.LWin || e.Key == Key.RWin) winHeld = false;
        }

        void ComboText_LostFocus(object sender, RoutedEventArgs e)
        {
            ResetHeldKeys();
        }

        void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            string action = SelectedAction();
            bool brightnessAction = action == EventStore.ActionBrightness;
            bool profileMode = ModeCombo.SelectedIndex == 1;
            List<EventMonitorChange> brightnessChanges = new List<EventMonitorChange>();
            List<EventMonitorChange> dimmingChanges = new List<EventMonitorChange>();
            if (brightnessAction) ReadBrightnessChanges(out brightnessChanges, out dimmingChanges);
            var b = new HotkeyBinding
            {
                combo = (ComboText.Text ?? "").Trim(),
                action = action,
                brightness = brightnessChanges,
                dimming = dimmingChanges,
                scheme = SelectedTag(PresetCombo),
                icons = IconTag(),
                windows = SelectedTag(WindowCombo),
                profileMode = profileMode,
                profile = SelectedTag(ProfileCombo),
                profileScheme = (actionSave ? SaveProfileSchemeCheck : ProfileSchemeCheck).IsChecked == true,
                profileIcons = (actionSave ? SaveProfileIconsCheck : ProfileIconsCheck).IsChecked == true,
                profileWindows = (actionSave ? SaveProfileWindowsCheck : ProfileWindowsCheck).IsChecked == true,
                saveMode = actionSave,
                saveProfile = SelectedTag(SaveProfileCombo),
                saveScheme = SelectedTag(SaveSchemeCombo),
                saveIcons = SelectedTag(SaveIconsCombo),
                saveWindows = SelectedTag(SaveWindowsCombo),
                saveProfileTemplate = (SaveProfileName.Text ?? "").Trim(),
                saveSchemeTemplate = (SaveSchemeName.Text ?? "").Trim(),
                saveIconsTemplate = (SaveIconsName.Text ?? "").Trim(),
                saveWindowsTemplate = (SaveWindowsName.Text ?? "").Trim()
            };

            var used = new List<string>();
            foreach (HotkeyBinding h in HotkeyStore.Load())
            {
                // При изменении собственное сочетание можно оставить; при
                // дублировании оно остаётся занятым — нужно новое.
                if (!duplicateMode && existingCombo != null &&
                    string.Equals(h.combo, existingCombo, StringComparison.OrdinalIgnoreCase)) continue;
                used.Add(h.combo);
            }

            string error;
            if (brightnessAction)
            {
                error = HotkeyStore.ValidateCombo(b.combo, used);
                if (error == null)
                {
                    int changeCount = (b.brightness == null ? 0 : b.brightness.Count) + (b.dimming == null ? 0 : b.dimming.Count);
                    if (changeCount == 0) error = Loc.T("Выберите монитор");
                    else
                    {
                        var checks = new List<EventMonitorChange>();
                        if (b.brightness != null) checks.AddRange(b.brightness);
                        if (b.dimming != null) checks.AddRange(b.dimming);
                        foreach (EventMonitorChange c in checks)
                        {
                            int changeKind, changeAmount;
                            if (c == null || !EventStore.TryParseMonitorChange(c.value, out changeKind, out changeAmount))
                            {
                                error = Loc.T("Некорректное значение изменения");
                                break;
                            }
                        }
                    }
                }
            }
            else if (actionSave)
            {
                bool anyTarget = profileMode ? b.saveProfile != "-" :
                    (b.saveScheme != "-" || b.saveIcons != "-" || b.saveWindows != "-");
                error = HotkeyStore.ValidateCombo(b.combo, used);
                if (error == null && !anyTarget) error = Loc.T("Не выбрано ни одной цели");
            }
            else if (profileMode)
            {
                string errorText;
                bool ok = BindingProfiles.Validate(b.profile, b.profileScheme, b.profileIcons,
                                                   b.profileWindows, out errorText);
                error = ok ? null : errorText;
            }
            else
            {
                error = HotkeyStore.Validate(b, used, presetNames, iconNames, windowNames);
            }
            if (error != null) { SetError(error); return; }

            Result = b;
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
