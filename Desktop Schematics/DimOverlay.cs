using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;

namespace MonitorPresets
{
    // Чёрный слой затемнения поверх одного монитора.
    // Не получает щелчки и не забирает фокус; 100 = скрыт, 0 = чёрный.
    public static class DimOverlayManager
    {
        [StructLayout(LayoutKind.Sequential)]
        struct Rect
        {
            public int Left, Top, Right, Bottom;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        struct MonitorInfoEx
        {
            public int cbSize;
            public Rect rcMonitor;
            public Rect rcWork;
            public int dwFlags;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
            public string DeviceName;
        }

        sealed class Overlay
        {
            public string Key;
            public Window Window;
            public IntPtr Handle;
            public int Dimming = 100;
        }

        const int WS_EX_TRANSPARENT = 0x00000020;
        const int WS_EX_NOACTIVATE = 0x08000000;
        const int WS_EX_LAYERED = 0x00080000;
        const int WS_EX_TOOLWINDOW = 0x00000080;
        const int GWL_EXSTYLE = -20;
        const uint LWA_ALPHA = 0x00000002;
        const uint SWP_NOMOVE = 0x0002;
        const uint SWP_NOSIZE = 0x0001;
        const uint SWP_NOACTIVATE = 0x0010;
        const uint SWP_SHOWWINDOW = 0x0040;
        const uint MONITOR_DEFAULTTONEAREST = 0x00000002;
        static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        static extern IntPtr CreateWindowEx(int exStyle, string className, string windowName, int style,
            int x, int y, int width, int height, IntPtr parent, IntPtr menu, IntPtr instance, IntPtr param);

        [DllImport("user32.dll")]
        static extern bool DestroyWindow(IntPtr hwnd);

        [DllImport("user32.dll", EntryPoint = "GetWindowLongW")]
        static extern int GetWindowLong(IntPtr hwnd, int index);

        [DllImport("user32.dll", EntryPoint = "SetWindowLongW")]
        static extern int SetWindowLong(IntPtr hwnd, int index, IntPtr value);

        [DllImport("user32.dll")]
        static extern bool SetWindowPos(IntPtr hwnd, IntPtr after, int x, int y, int cx, int cy, uint flags);

        [DllImport("user32.dll")]
        static extern bool SetLayeredWindowAttributes(IntPtr hwnd, uint key, byte alpha, uint flags);

        [DllImport("user32.dll")]
        static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        static extern bool GetWindowRect(IntPtr hwnd, out Rect rect);

        [DllImport("user32.dll")]
        static extern IntPtr MonitorFromRect(ref Rect rect, uint flags);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        static extern bool GetMonitorInfo(IntPtr monitor, ref MonitorInfoEx info);

        static readonly Dictionary<string, Overlay> overlays = new Dictionary<string, Overlay>();
        static readonly HashSet<string> focusHidden = new HashSet<string>();
        static DispatcherTimer timer;
        static IntPtr anchor;

        static string Normalize(string value)
        {
            if (string.IsNullOrEmpty(value)) return "";
            string s = value.Trim().Replace("/", "\\");
            int slash = s.LastIndexOf('\\');
            if (slash >= 0 && slash < s.Length - 1) s = s.Substring(slash + 1);
            return s.Trim();
        }

        static string KeyOf(MonitorInfo info)
        {
            if (info == null) return "";
            string value = Normalize(info.Name);
            return value.Length > 0 ? value : Normalize(info.ShortId);
        }

        static IntPtr EnsureAnchor()
        {
            if (anchor != IntPtr.Zero) return anchor;
            anchor = CreateWindowEx(WS_EX_NOACTIVATE | WS_EX_TOOLWINDOW, "Static", "DS dim anchor", 0,
                0, 0, 0, 0, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);
            return anchor;
        }

        // WPF перезаписывает расширенный стиль окна в Show() — layered-флаг
        // нужно восстановить после показа и перед каждым изменением альфы.
        static void EnsureLayered(Overlay overlay)
        {
            if (overlay == null || overlay.Handle == IntPtr.Zero) return;
            int ex = GetWindowLong(overlay.Handle, GWL_EXSTYLE);
            int need = WS_EX_TRANSPARENT | WS_EX_NOACTIVATE | WS_EX_LAYERED | WS_EX_TOOLWINDOW;
            if ((ex & need) == need) return;
            SetWindowLong(overlay.Handle, GWL_EXSTYLE, new IntPtr(ex | need));
        }

        static void ApplyAlpha(Overlay overlay)
        {
            if (overlay == null || overlay.Handle == IntPtr.Zero) return;
            EnsureLayered(overlay);
            bool hidden = overlay.Dimming >= 100 || focusHidden.Contains(overlay.Key);
            Log.Write("DimOverlay.ApplyAlpha: key=" + overlay.Key + " dimming=" + overlay.Dimming + " hidden=" + hidden + " focusHidden=" + (focusHidden.Contains(overlay.Key) ? "yes" : "no"));
            if (hidden)
            {
                overlay.Window.Visibility = Visibility.Collapsed;
                overlay.Window.Opacity = 0.0;
                SetLayeredWindowAttributes(overlay.Handle, 0, 0, LWA_ALPHA);
                return;
            }
            double opacity = 1.0 - overlay.Dimming / 100.0;
            overlay.Window.Opacity = opacity;
            byte alpha = (byte)Math.Round(opacity * 255.0);
            SetLayeredWindowAttributes(overlay.Handle, 0, alpha, LWA_ALPHA);
            overlay.Window.Visibility = Visibility.Visible;
        }

        static void EnsureTimer()
        {
            if (timer != null) return;
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromMilliseconds(500);
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        static void StopTimer()
        {
            if (timer == null) return;
            timer.Stop();
            timer.Tick -= Timer_Tick;
            timer = null;
        }

        static void Timer_Tick(object sender, EventArgs e)
        {
            UpdateFocused();
        }

        public static void Show(MonitorInfo monitor, int dimming)
        {
            if (monitor == null) return;
            string key = KeyOf(monitor);
            if (key.Length == 0) { Log.Write("DimOverlay.Show: пустой ключ, monitor=" + (monitor == null ? "null" : monitor.ShortId)); return; }
            Overlay existing;
            if (overlays.TryGetValue(key, out existing))
            {
                existing.Dimming = dimming;
                Move(monitor, dimming);
                ApplyAlpha(existing);
                return;
            }

            var window = new Window();
            window.WindowStyle = WindowStyle.None;
            window.AllowsTransparency = true;
            window.ResizeMode = ResizeMode.NoResize;
            window.ShowInTaskbar = false;
            window.ShowActivated = false;
            window.IsHitTestVisible = false;
            window.Focusable = false;
            window.Background = Brushes.Black;
            window.BorderThickness = new Thickness(0);
            window.Margin = new Thickness(0);
            window.Left = 0;
            window.Top = 0;
            window.Width = 1;
            window.Height = 1;

            var overlay = new Overlay();
            overlay.Key = key;
            overlay.Window = window;
            overlay.Dimming = dimming;

            var helper = new WindowInteropHelper(window);
            helper.Owner = EnsureAnchor();
            overlay.Handle = helper.EnsureHandle();
            SetWindowLong(overlay.Handle, GWL_EXSTYLE,
                new IntPtr(WS_EX_TRANSPARENT | WS_EX_NOACTIVATE | WS_EX_LAYERED | WS_EX_TOOLWINDOW));
            SetLayeredWindowAttributes(overlay.Handle, 0, 0, LWA_ALPHA);

            overlays[key] = overlay;
            window.Show();
            EnsureLayered(overlay);
            Log.Write("DimOverlay.Show: key=" + key + " dimming=" + dimming + " handle=" + overlay.Handle + " anchor=" + anchor);
            Move(monitor, dimming);
            ApplyAlpha(overlay);
            EnsureTimer();
        }

        public static void Move(MonitorInfo monitor, int dimming)
        {
            if (monitor == null) return;
            string key = KeyOf(monitor);
            Overlay overlay;
            if (!overlays.TryGetValue(key, out overlay)) return;
            overlay.Dimming = dimming;

            double left = monitor.PosX;
            double top = monitor.PosY;
            double width = monitor.Width;
            double height = monitor.Height;
            PresentationSource source = PresentationSource.FromVisual(overlay.Window);
            if (source != null && source.CompositionTarget != null)
            {
                Matrix transform = source.CompositionTarget.TransformFromDevice;
                Point a = transform.Transform(new Point(left, top));
                Point b = transform.Transform(new Point(left + width, top + height));
                left = a.X;
                top = a.Y;
                width = Math.Max(1, b.X - a.X);
                height = Math.Max(1, b.Y - a.Y);
            }
            overlay.Window.Left = left;
            overlay.Window.Top = top;
            overlay.Window.Width = width;
            overlay.Window.Height = height;
            SetWindowPos(overlay.Handle, HWND_TOPMOST, 0, 0, 0, 0,
                SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE | SWP_SHOWWINDOW);
            ApplyAlpha(overlay);
        }

        public static void SetOpacity(string monitorKey, int value)
        {
            Overlay overlay;
            if (!overlays.TryGetValue(monitorKey, out overlay)) return;
            overlay.Dimming = value;
            ApplyAlpha(overlay);
        }

        public static void UpdateFocused()
        {
            var hidden = new HashSet<string>();
            IntPtr foreground = GetForegroundWindow();
            if (foreground != IntPtr.Zero)
            {
                Rect rect;
                if (GetWindowRect(foreground, out rect))
                {
                    IntPtr monitor = MonitorFromRect(ref rect, MONITOR_DEFAULTTONEAREST);
                    if (monitor != IntPtr.Zero)
                    {
                        var info = new MonitorInfoEx();
                        info.cbSize = Marshal.SizeOf(typeof(MonitorInfoEx));
                        if (GetMonitorInfo(monitor, ref info))
                        {
                            string device = Normalize(info.DeviceName);
                            foreach (string key in overlays.Keys)
                            {
                                if (string.Equals(key, device, StringComparison.OrdinalIgnoreCase)) hidden.Add(key);
                            }
                        }
                    }
                }
            }
            focusHidden.Clear();
            foreach (string key in hidden) focusHidden.Add(key);
            foreach (Overlay overlay in overlays.Values) ApplyAlpha(overlay);
        }

        public static void CloseAll()
        {
            StopTimer();
            focusHidden.Clear();
            foreach (Overlay overlay in overlays.Values)
            {
                try
                {
                    overlay.Window.Visibility = Visibility.Collapsed;
                    overlay.Window.Close();
                }
                catch
                {
                    // Слой уже закрыт — продолжаем очистку остальных.
                }
            }
            overlays.Clear();
            if (anchor != IntPtr.Zero)
            {
                try { DestroyWindow(anchor); }
                catch
                {
                    // Окно-анкер уже уничтожено системой.
                }
                anchor = IntPtr.Zero;
            }
        }
    }
}
