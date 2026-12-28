using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace MonitorPresets
{
    public static class DimOverlayManager
    {
        [StructLayout(LayoutKind.Sequential)]
        struct Rect { public int Left, Top, Right, Bottom; }

        sealed class Overlay
        {
            public string Key;
            public IntPtr Handle;
            public int Dimming = 100;
            public int Left, Top, Width, Height;
        }

        const int WS_EX_TRANSPARENT = 0x00000020;
        const int WS_EX_NOACTIVATE = 0x08000000;
        const int WS_EX_LAYERED = 0x00080000;
        const int WS_EX_TOOLWINDOW = 0x00000080;
        const uint SWP_NOACTIVATE = 0x0010;
        const uint SWP_SHOWWINDOW = 0x0040;
        const uint ULW_ALPHA = 0x00000002;
        const int SW_HIDE = 0;
        static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        static extern IntPtr CreateWindowEx(int exStyle, string className, string windowName, int style,
            int x, int y, int width, int height, IntPtr parent, IntPtr menu, IntPtr instance, IntPtr param);

        [DllImport("user32.dll")] static extern bool DestroyWindow(IntPtr hwnd);
        [DllImport("user32.dll")] static extern bool ShowWindow(IntPtr hwnd, int cmd);
        [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr hwnd, IntPtr after, int x, int y, int cx, int cy, uint flags);
        [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr hwnd, out Rect rect);
        [DllImport("user32.dll")] static extern IntPtr GetDC(IntPtr hwnd);
        [DllImport("user32.dll")] static extern int ReleaseDC(IntPtr hwnd, IntPtr hdc);
        [DllImport("gdi32.dll")] static extern IntPtr CreateCompatibleDC(IntPtr hdc);
        [DllImport("gdi32.dll")] static extern bool DeleteDC(IntPtr hdc);
        [DllImport("gdi32.dll")] static extern IntPtr SelectObject(IntPtr hdc, IntPtr obj);
        [DllImport("gdi32.dll")] static extern bool DeleteObject(IntPtr obj);
        [DllImport("user32.dll")] static extern bool UpdateLayeredWindow(IntPtr hwnd, IntPtr hdcDst, ref POINT pptDst, ref SIZE psize, IntPtr hdcSrc, ref POINT pptSrc, uint crKey, ref BLENDFUNCTION pblend, uint dwFlags);
        [DllImport("user32.dll")] static extern IntPtr SetThreadDpiAwarenessContext(IntPtr dpiContext);
        static readonly IntPtr DPI_PER_MONITOR_AWARE_V2 = new IntPtr(-4);

        [StructLayout(LayoutKind.Sequential)] struct POINT { public int x, y; }
        [StructLayout(LayoutKind.Sequential)] struct SIZE { public int cx, cy; }
        [StructLayout(LayoutKind.Sequential)] struct BLENDFUNCTION { public byte BlendOp, BlendFlags, SourceConstantAlpha, AlphaFormat; }

        static readonly Dictionary<string, Overlay> overlays = new Dictionary<string, Overlay>();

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

        static void ApplyAlpha(Overlay overlay, int dimming)
        {
            if (overlay == null || overlay.Handle == IntPtr.Zero) return;
            overlay.Dimming = dimming;
            if (dimming >= 100)
            {
                // Нулевая альфа без source-bitmap отклоняется Windows (ERROR_GEN_FAILURE),
                // поэтому слой остаётся видимым. Скрываем окно целиком.
                ShowWindow(overlay.Handle, SW_HIDE);
                return;
            }
            int w = Math.Max(1, overlay.Width);
            int h = Math.Max(1, overlay.Height);
            byte a = (byte)Math.Round((1.0 - dimming / 100.0) * 255.0);
            using (var bmp = new Bitmap(w, h, PixelFormat.Format32bppArgb))
            {
                // Одна заливка вместо миллионов SetPixel — слой появляется сразу.
                using (var g = System.Drawing.Graphics.FromImage(bmp))
                    g.Clear(Color.FromArgb(a, 0, 0, 0));
                IntPtr screenDc = GetDC(IntPtr.Zero);
                IntPtr memDc = CreateCompatibleDC(screenDc);
                IntPtr hBmp = bmp.GetHbitmap(Color.FromArgb(0));
                IntPtr oldBmp = SelectObject(memDc, hBmp);
                var ptDst = new POINT { x = overlay.Left, y = overlay.Top };
                var szDst = new SIZE { cx = w, cy = h };
                var ptSrc = new POINT { x = 0, y = 0 };
                var blend = new BLENDFUNCTION { BlendOp = 0, BlendFlags = 0, SourceConstantAlpha = 255, AlphaFormat = 1 };
                UpdateLayeredWindow(overlay.Handle, screenDc, ref ptDst, ref szDst, memDc, ref ptSrc, 0, ref blend, ULW_ALPHA);
                SelectObject(memDc, oldBmp);
                DeleteObject(hBmp);
                DeleteDC(memDc);
                ReleaseDC(IntPtr.Zero, screenDc);
            }
        }

        // Выполняет Win32-операции в режиме PER_MONITOR_AWARE_V2: координаты
        // и размеры остаются физическими пикселями и не масштабируются DPI.
        static void WithPhysicalPixels(Action action)
        {
            IntPtr prev = SetThreadDpiAwarenessContext(DPI_PER_MONITOR_AWARE_V2);
            try { action(); }
            finally { SetThreadDpiAwarenessContext(prev); }
        }

        public static void Show(MonitorInfo monitor, int dimming)
        {
            if (monitor == null) return;
            string key = KeyOf(monitor);
            if (key.Length == 0) return;
            WithPhysicalPixels(delegate
            {
                Overlay existing;
                if (overlays.TryGetValue(key, out existing))
                {
                    existing.Dimming = dimming;
                    existing.Left = monitor.PosX; existing.Top = monitor.PosY;
                    existing.Width = monitor.Width; existing.Height = monitor.Height;
                    SetWindowPos(existing.Handle, HWND_TOPMOST, monitor.PosX, monitor.PosY, Math.Max(1, monitor.Width), Math.Max(1, monitor.Height), SWP_NOACTIVATE | SWP_SHOWWINDOW);
                    ApplyAlpha(existing, dimming);
                    return;
                }
                IntPtr handle = CreateWindowEx(WS_EX_TRANSPARENT | WS_EX_NOACTIVATE | WS_EX_LAYERED | WS_EX_TOOLWINDOW,
                    "Static", "DS dim", 0, monitor.PosX, monitor.PosY, Math.Max(1, monitor.Width), Math.Max(1, monitor.Height),
                    IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);
                if (handle == IntPtr.Zero) return;
                var overlay = new Overlay();
                overlay.Key = key;
                overlay.Handle = handle;
                overlay.Dimming = dimming;
                overlay.Left = monitor.PosX; overlay.Top = monitor.PosY;
                overlay.Width = monitor.Width; overlay.Height = monitor.Height;
                overlays[key] = overlay;
                SetWindowPos(handle, HWND_TOPMOST, monitor.PosX, monitor.PosY, Math.Max(1, monitor.Width), Math.Max(1, monitor.Height), SWP_NOACTIVATE | SWP_SHOWWINDOW);
                ApplyAlpha(overlay, dimming);
            });
        }

        public static void Move(MonitorInfo monitor, int dimming)
        {
            if (monitor == null) return;
            string key = KeyOf(monitor);
            Overlay overlay;
            if (!overlays.TryGetValue(key, out overlay)) return;
            overlay.Left = monitor.PosX; overlay.Top = monitor.PosY;
            overlay.Width = monitor.Width; overlay.Height = monitor.Height;
            WithPhysicalPixels(delegate
            {
                SetWindowPos(overlay.Handle, HWND_TOPMOST, monitor.PosX, monitor.PosY, Math.Max(1, monitor.Width), Math.Max(1, monitor.Height), SWP_NOACTIVATE | SWP_SHOWWINDOW);
                ApplyAlpha(overlay, dimming);
            });
        }

        public static int GetDimming(MonitorInfo monitor)
        {
            if (monitor == null) return 100;
            string key = KeyOf(monitor);
            Overlay overlay;
            if (overlays.TryGetValue(key, out overlay)) return overlay.Dimming;
            return 100;
        }

        public static void SetOpacity(string monitorKey, int value)
        {
            Overlay overlay;
            if (!overlays.TryGetValue(monitorKey, out overlay)) return;
            SetWindowPos(overlay.Handle, HWND_TOPMOST, overlay.Left, overlay.Top, Math.Max(1, overlay.Width), Math.Max(1, overlay.Height), SWP_NOACTIVATE | SWP_SHOWWINDOW);
            ApplyAlpha(overlay, value);
        }

        public static void UpdateFocused() { }

        public static void CloseAll()
        {
            foreach (Overlay o in overlays.Values)
                try { DestroyWindow(o.Handle); }
                catch (Exception ex) { Log.Write("DimOverlay.CloseAll error: " + ex.Message); }
            overlays.Clear();
        }
    }
}