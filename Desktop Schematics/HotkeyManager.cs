using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows.Input;
using System.Windows.Interop;

namespace MonitorPresets
{
    // Глобальные горячие клавиши. Регистрируем их на скрытом message-only окне:
    // WM_HOTKEY приходит даже когда приложение свёрнуто в трей. Низкоуровневые
    // хуки не используются.
    public static class HotkeyManager
    {
        const int WM_HOTKEY = 0x0312;
        const uint MOD_NOREPEAT = 0x4000;
        static readonly IntPtr HWND_MESSAGE = new IntPtr(-3);

        [DllImport("user32.dll", SetLastError = true)]
        static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll", SetLastError = true)]
        static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        static HwndSource source;
        static readonly Dictionary<int, HotkeyBinding> registered = new Dictionary<int, HotkeyBinding>();
        static readonly HashSet<string> failedCombos = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        static Action<HotkeyBinding> pressed;
        static int nextId = 1;
        static int lastId;
        static int lastTick;

        // Возвращает комбинации, которые не удалось зарегистрировать при старте,
        // чтобы приложение могло показать их в статусе после создания окна.
        public static List<string> Init(Action<HotkeyBinding> onPressed)
        {
            pressed = onPressed;
            if (source != null) return Reload();
            var p = new HwndSourceParameters("DesktopSchematics_Hotkeys", 0, 0)
            {
                ParentWindow = HWND_MESSAGE
            };
            source = new HwndSource(p);
            source.AddHook(WndProc);
            return Reload();
        }

        static IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg != WM_HOTKEY) return IntPtr.Zero;
            handled = true;
            int id = wParam.ToInt32();
            // MOD_NOREPEAT есть не везде; дополнительно отсекаем повтор <200 мс.
            int tick = Environment.TickCount;
            if (id == lastId && unchecked(tick - lastTick) < 200) return IntPtr.Zero;
            lastId = id;
            lastTick = tick;
            HotkeyBinding b;
            if (!registered.TryGetValue(id, out b) || pressed == null) return IntPtr.Zero;
            try { pressed(b); }
            catch (Exception ex) { Log.Write("hotkey callback error: " + ex); }
            return IntPtr.Zero;
        }

        // Перерегистрирует все привязки. Возвращает комбинации, которые Windows
        // отказалась зарегистрировать (заняты другой программой или не разобраны).
        public static List<string> Reload()
        {
            var failed = new List<string>();
            if (source == null) return failed;
            foreach (int id in new List<int>(registered.Keys))
            {
                try { UnregisterHotKey(source.Handle, id); }
                catch (Exception ex) { Log.Write("hotkey unregister error: " + ex.Message); }
            }
            registered.Clear();
            failedCombos.Clear();
            lastId = 0;
            foreach (HotkeyBinding b in HotkeyStore.Load())
            {
                if (!HotkeyStore.IsEnabled(b)) continue;
                int mods;
                Key key;
                if (!HotkeyStore.TryParse(b.combo, out mods, out key))
                {
                    failed.Add(b.combo);
                    failedCombos.Add(b.combo ?? "");
                    Log.Write("hotkey parse error: " + b.combo);
                    continue;
                }
                int id = nextId++;
                uint nativeMods = (uint)mods | MOD_NOREPEAT;
                uint vk = (uint)KeyInterop.VirtualKeyFromKey(key);
                bool ok = RegisterHotKey(source.Handle, id, nativeMods, vk);
                if (!ok)
                {
                    failed.Add(b.combo);
                    failedCombos.Add(b.combo ?? "");
                    Log.Write("hotkey register error: " + b.combo + " (win32=" + Marshal.GetLastWin32Error() + ")");
                    continue;
                }
                registered[id] = b;
            }
            Log.Write("hotkeys registered: " + registered.Count);
            return failed;
        }

        // Этап 34: комбинация не зарегистрирована Windows (занята другой программой).
        public static bool IsConflict(string combo)
        {
            if (string.IsNullOrEmpty(combo)) return false;
            lock (failedCombos) return failedCombos.Contains(combo);
        }

        public static void Dispose()
        {
            if (source == null) return;
            foreach (int id in new List<int>(registered.Keys))
            {
                try { UnregisterHotKey(source.Handle, id); } catch (Exception ex) { Log.Write("hotkey unregister error: " + ex.Message); }
            }
            registered.Clear();
            source.RemoveHook(WndProc);
            source.Dispose();
            source = null;
            pressed = null;
        }
    }
}
