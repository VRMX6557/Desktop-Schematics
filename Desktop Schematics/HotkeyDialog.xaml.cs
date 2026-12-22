using System;
using System.Collections.Generic;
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
                SelectByTag(IconCombo, HotkeyStore.IconOf(existing));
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
                SelectByTag(IconCombo, HotkeyStore.None);
                SelectByTag(WindowCombo, HotkeyStore.None);
                // Пустой профиль должен выглядеть как «-», а не как пустое поле.
                SelectByTag(ProfileCombo, ProfileStore.None);
            }
            loading = false;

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
            var item = new ComboBoxItem { Content = MarkVisual.Label(combo, name), Tag = tag };
            if (dim) item.Foreground = (Brush)combo.FindResource("FgDim");
            if (bold) item.FontWeight = FontWeights.Bold;
            combo.Items.Add(item);
        }

        static void AddChoice(ComboBox combo, string text, string tag, bool dim, bool bold)
        {
            var item = new ComboBoxItem { Content = text, Tag = tag };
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

        void ModeCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ModeCombo == null || ProfilePanel == null) return;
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
            string preset = SelectedTag(PresetCombo);
            string icons = SelectedTag(IconCombo);
            // При выборе пресета «Из пресета» становится значением по умолчанию;
            // явно выбранную раскладку не перезаписываем.
            if (preset != HotkeyStore.None && icons == HotkeyStore.None)
                SelectByTag(IconCombo, HotkeyStore.FromPreset);
            else if (preset == HotkeyStore.None && icons == HotkeyStore.FromPreset)
                SelectByTag(IconCombo, HotkeyStore.None);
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
            bool profileMode = ModeCombo.SelectedIndex == 1;
            var b = new HotkeyBinding
            {
                combo = (ComboText.Text ?? "").Trim(),
                scheme = SelectedTag(PresetCombo),
                icons = SelectedTag(IconCombo),
                windows = SelectedTag(WindowCombo),
                profileMode = profileMode,
                profile = SelectedTag(ProfileCombo),
                profileScheme = ProfileSchemeCheck.IsChecked == true,
                profileIcons = ProfileIconsCheck.IsChecked == true,
                profileWindows = ProfileWindowsCheck.IsChecked == true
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
            if (profileMode)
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
