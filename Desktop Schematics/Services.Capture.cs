using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web.Script.Serialization;

namespace MonitorPresets
{
    // ============================ Desktop screenshot ============================
    public static partial class DesktopCapture
    {
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        static extern int GetSystemMetrics(int index);
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        static extern bool ShowWindow(IntPtr h, int cmd);
        [DllImport("user32.dll")]
        static extern bool IsIconic(IntPtr h);

        delegate bool EnumWindowsProc(IntPtr h, IntPtr lParam);
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        static extern bool EnumWindows(EnumWindowsProc cb, IntPtr lParam);
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        static extern bool IsWindowVisible(IntPtr h);
        [System.Runtime.InteropServices.DllImport("user32.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
        static extern int GetClassName(IntPtr h, StringBuilder cls, int max);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        static extern IntPtr FindWindow(string cls, string name);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        static extern IntPtr FindWindowEx(IntPtr parent, IntPtr after, string cls, string name);
        [DllImport("user32.dll")]
        static extern bool PrintWindow(IntPtr h, IntPtr hdc, uint flags);
        [DllImport("user32.dll")]
        static extern bool GetWindowRect(IntPtr h, out DesktopRect rect);
        delegate bool EnumMonitorProc(IntPtr h, IntPtr hdc, ref DesktopRect rect, IntPtr data);
        [DllImport("user32.dll")]
        static extern bool EnumDisplayMonitors(IntPtr hdc, IntPtr clip, EnumMonitorProc cb, IntPtr data);
        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        static extern bool SystemParametersInfo(uint action, uint param, StringBuilder value, uint flags);

        [StructLayout(LayoutKind.Sequential)]
        struct DesktopRect
        {
            public int Left, Top, Right, Bottom;
            public int Width { get { return Right - Left; } }
            public int Height { get { return Bottom - Top; } }
        }


        const int SM_XVIRTUALSCREEN = 76, SM_YVIRTUALSCREEN = 77,
                  SM_CXVIRTUALSCREEN = 78, SM_CYVIRTUALSCREEN = 79;
        const int SW_HIDE = 0, SW_SHOW = 5, SW_MINIMIZE = 6, SW_RESTORE = 9;

        public static string PathOf(string presetName)
        {
            return Tools.ShotFile(presetName, ".png");
        }

        public static string MetaPathOf(string presetName)
        {
            return Tools.ShotFile(presetName, ".shot.txt");
        }

        // Returns the virtual-screen rectangle the screenshot was captured from.
        public static bool LoadMeta(string presetName, out int x, out int y, out int w, out int h)
        {
            x = y = w = h = 0;
            try
            {
                string p = MetaPathOf(presetName);
                if (!File.Exists(p)) return false;
                string[] a = File.ReadAllText(p).Split(',');
                return a.Length == 4 && int.TryParse(a[0], out x) && int.TryParse(a[1], out y)
                    && int.TryParse(a[2], out w) && int.TryParse(a[3], out h) && w > 0 && h > 0;
            }
            catch { return false; }
        }

        // Physical virtual-screen bounds. GetSystemMetrics returns DPI-virtualized
        // coordinates when the process is DPI-unaware (e.g. 1944 instead of 2160
        // with a 125%-scaled monitor), so we take each monitor's real position and
        // resolution from EnumDisplaySettingsEx and build the bounding box ourselves.
        static bool GetPhysicalScreenBounds(out int x, out int y, out int w, out int h)
        {
            x = y = w = h = 0;
            int minX = int.MaxValue, minY = int.MaxValue;
            int maxX = int.MinValue, maxY = int.MinValue;
            int found = 0;
            try
            {
                for (int i = 0; i < 32; i++)
                {
                    var dd = new NativeDisplay.DISPLAY_DEVICE();
                    dd.cb = Marshal.SizeOf(typeof(NativeDisplay.DISPLAY_DEVICE));
                    if (!NativeDisplay.EnumDisplayDevices(null, i, ref dd, 0)) break;
                    var dm = new NativeDisplay.DEVMODE();
                    dm.dmSize = (short)Marshal.SizeOf(typeof(NativeDisplay.DEVMODE));
                    if (!NativeDisplay.EnumDisplaySettingsEx(dd.DeviceName, NativeDisplay.ENUM_CURRENT_SETTINGS, ref dm, 0)) continue;
                    if ((dd.StateFlags & NativeDisplay.DISPLAY_DEVICE_ACTIVE) == 0) continue;
                    if (dm.dmPelsWidth <= 0 || dm.dmPelsHeight <= 0) continue;
                    found++;
                    minX = Math.Min(minX, dm.dmPositionX);
                    minY = Math.Min(minY, dm.dmPositionY);
                    maxX = Math.Max(maxX, dm.dmPositionX + dm.dmPelsWidth);
                    maxY = Math.Max(maxY, dm.dmPositionY + dm.dmPelsHeight);
                }
            }
            catch (Exception ex) { Log.Write("display bounds error: " + ex.Message); }
            if (found == 0 || maxX <= minX || maxY <= minY) return false;
            x = minX;
            y = minY;
            w = maxX - minX;
            h = maxY - minY;
            return true;
        }

        // Fallback: captures the whole virtual screen by minimizing other windows
        // temporarily and restoring them afterwards. Used only if the clean
        // (no-minimize) capture cannot be performed.
        static bool SaveMinimize(string path, IntPtr hideWindow, string metaPath)
        {
            bool hidden = false;
            var hiddenWindows = new List<IntPtr>();
            try
            {
                if (hideWindow != IntPtr.Zero)
                {
                    hidden = ShowWindow(hideWindow, SW_HIDE);
                    if (hidden) D.WaitUntil(delegate { return !IsWindowVisible(hideWindow); }, 1000, 50);
                }
                // Hide ALL visible top-level windows except the desktop shell itself,
                // so the capture contains wallpaper + icons + taskbars on every monitor.
                // Taskbars (Shell_TrayWnd) are intentionally left visible.
                EnumWindows(delegate(IntPtr h, IntPtr l)
                {
                    if (h == hideWindow || !IsWindowVisible(h)) return true;
                    var sb = new StringBuilder(256);
                    GetClassName(h, sb, sb.Capacity);
                    string cls = sb.ToString();
                    if (cls == "Progman" || cls == "WorkerW" || cls == "SHELLDLL_DefView") return true;
                    // Панели задач оставляем видимыми: они должны попасть в снимок.
                    if (cls == "Shell_TrayWnd" || cls == "Shell_SecondaryTrayWnd") return true;
                    if (ShowWindow(h, SW_MINIMIZE)) hiddenWindows.Add(h);
                    return true;
                }, IntPtr.Zero);
                D.WaitUntil(delegate
                {
                    foreach (IntPtr h in hiddenWindows)
                        if (!IsIconic(h)) return false;
                    return true;
                }, 1500, 50);
                int x, y, w, ht;
                // Сначала физические границы мониторов, метрики — только запасной вариант.
                // GetSystemMetrics в DPI-неосведомлённом процессе занижает высоту (1944 вместо 2160).
                if (!GetPhysicalScreenBounds(out x, out y, out w, out ht))
                {
                    x = GetSystemMetrics(SM_XVIRTUALSCREEN);
                    y = GetSystemMetrics(SM_YVIRTUALSCREEN);
                    w = GetSystemMetrics(SM_CXVIRTUALSCREEN);
                    ht = GetSystemMetrics(SM_CYVIRTUALSCREEN);
                }
                if (w <= 0 || ht <= 0) return false;
                using (var bmp = new System.Drawing.Bitmap(w, ht))
                using (var g = System.Drawing.Graphics.FromImage(bmp))
                {
                    g.CopyFromScreen(x, y, 0, 0, bmp.Size);
                    bmp.Save(path, System.Drawing.Imaging.ImageFormat.Png);
                }
                try
                {
                    string name = Path.GetFileNameWithoutExtension(path);
                    string meta = metaPath ?? MetaPathOf(name);
                    string metaDir = Path.GetDirectoryName(meta);
                    if (!string.IsNullOrEmpty(metaDir) && !Directory.Exists(metaDir)) Directory.CreateDirectory(metaDir);
                    File.WriteAllText(meta, x + "," + y + "," + w + "," + ht, new UTF8Encoding(false));
                }
                catch (Exception mex) { Log.Write("screenshot meta error: " + mex.Message); }
                Log.Write("desktop screenshot saved (all monitors): " + path + " " + w + "x" + ht + " at " + x + "," + y);
                return true;
            }
            catch (Exception ex) { Log.Write("desktop screenshot error: " + ex.Message); return false; }
            finally
            {
                foreach (IntPtr h in hiddenWindows)
                {
                    try { ShowWindow(h, SW_RESTORE); }
                    catch (Exception mex) { Log.Write("restore window error: " + mex.Message); }
                }
                if (hideWindow != IntPtr.Zero && hidden)
                {
                    try { ShowWindow(hideWindow, SW_SHOW); }
                    catch (Exception ex) { Log.Write("restore owner error: " + ex.Message); }
                }
            }
        }

        // Captures the desktop together with the selected open windows. All other
        // visible windows are minimized only for the duration of the capture and
        // are restored (including their previous minimized state) in finally.
        public static bool SaveSelectedWindows(string path, ICollection<IntPtr> keep, IntPtr ownHandle, string metaPath)
        {
            var minimized = new List<IntPtr>();
            bool hidden = false;
            try
            {
                if (ownHandle != IntPtr.Zero)
                {
                    hidden = ShowWindow(ownHandle, SW_HIDE);
                    if (hidden) D.WaitUntil(delegate { return !IsWindowVisible(ownHandle); }, 1000, 50);
                }
                // Only selected windows, the desktop shell and taskbars stay visible.
                EnumWindows(delegate(IntPtr h, IntPtr l)
                {
                    if (h == ownHandle || !IsWindowVisible(h)) return true;
                    if (keep != null && keep.Contains(h)) return true;
                    var sb = new StringBuilder(256);
                    GetClassName(h, sb, sb.Capacity);
                    string cls = sb.ToString();
                    if (cls == "Progman" || cls == "WorkerW" || cls == "SHELLDLL_DefView") return true;
                    if (cls == "Shell_TrayWnd" || cls == "Shell_SecondaryTrayWnd") return true;
                    // Already minimized windows are left untouched.
                    if (IsIconic(h)) return true;
                    if (ShowWindow(h, SW_MINIMIZE)) minimized.Add(h);
                    return true;
                }, IntPtr.Zero);
                D.WaitUntil(delegate
                {
                    foreach (IntPtr h in minimized)
                        if (!IsIconic(h)) return false;
                    return true;
                }, 1500, 50);
                int x, y, w, ht;
                if (!GetPhysicalScreenBounds(out x, out y, out w, out ht))
                {
                    x = GetSystemMetrics(SM_XVIRTUALSCREEN);
                    y = GetSystemMetrics(SM_YVIRTUALSCREEN);
                    w = GetSystemMetrics(SM_CXVIRTUALSCREEN);
                    ht = GetSystemMetrics(SM_CYVIRTUALSCREEN);
                }
                if (w <= 0 || ht <= 0) return false;
                using (var bmp = new System.Drawing.Bitmap(w, ht))
                using (var g = System.Drawing.Graphics.FromImage(bmp))
                {
                    g.CopyFromScreen(x, y, 0, 0, bmp.Size);
                    string shotDir = System.IO.Path.GetDirectoryName(path);
                    if (!string.IsNullOrEmpty(shotDir)) Directory.CreateDirectory(shotDir);
                    bmp.Save(path, System.Drawing.Imaging.ImageFormat.Png);
                }
                WriteMeta(path, metaPath, x, y, w, ht);
                Log.Write("window-layout screenshot saved: " + path + " " + w + "x" + ht + " at " + x + "," + y);
                return true;
            }
            catch (Exception ex) { Log.Write("window-layout screenshot error: " + ex.Message); return false; }
            finally
            {
                foreach (IntPtr h in minimized)
                {
                    try { ShowWindow(h, SW_RESTORE); }
                    catch (Exception ex) { Log.Write("restore window error: " + ex.Message); }
                }
                if (ownHandle != IntPtr.Zero && hidden)
                {
                    try { ShowWindow(ownHandle, SW_SHOW); }
                    catch (Exception ex) { Log.Write("restore owner error: " + ex.Message); }
                }
            }
        }

        // Builds a clean desktop screenshot WITHOUT minimizing or hiding any window:
        // wallpaper (filled per physical monitor) + desktop icons (PrintWindow of
        // SHELLDLL_DefView, black background made transparent) + taskbars (copied
        // directly, since they are always on top). No open window is touched.
        public static bool Save(string path, IntPtr hideWindow, string metaPath = null)
        {
            int x, y, w, h;
            try
            {
                if (SaveClean(path, out x, out y, out w, out h))
                {
                    WriteMeta(path, metaPath, x, y, w, h);
                    Log.Write("desktop screenshot saved without minimizing windows: " + path + " " + w + "x" + h + " at " + x + "," + y);
                    return true;
                }
            }
            catch (Exception ex) { Log.Write("clean screenshot error: " + ex.Message); }
            Log.Write("falling back to minimize-based screenshot capture");
            bool ok = SaveMinimize(path, hideWindow, metaPath);
            if (ok && !LoadMeta(Path.GetFileNameWithoutExtension(path), out x, out y, out w, out h) && !string.IsNullOrEmpty(metaPath))
            {
                try
                {
                    // SaveMinimize writes to its own default meta path; mirror it when a custom path was requested.
                    string def = MetaPathOf(Path.GetFileNameWithoutExtension(path));
                    if (File.Exists(def)) File.Copy(def, metaPath, true);
                }
                catch (Exception ex) { Log.Write("screenshot meta mirror error: " + ex.Message); }
            }
            return ok;
        }

        static void WriteMeta(string path, string metaPath, int x, int y, int w, int h)
        {
            try
            {
                string meta = metaPath ?? MetaPathOf(Path.GetFileNameWithoutExtension(path));
                string dir = Path.GetDirectoryName(meta);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);
                File.WriteAllText(meta, x + "," + y + "," + w + "," + h, new UTF8Encoding(false));
            }
            catch (Exception ex) { Log.Write("screenshot meta error: " + ex.Message); }
        }

        static List<DesktopRect> PhysicalMonitorRects()
        {
            var res = new List<DesktopRect>();
            for (int i = 0; i < 32; i++)
            {
                var dd = new NativeDisplay.DISPLAY_DEVICE();
                dd.cb = Marshal.SizeOf(typeof(NativeDisplay.DISPLAY_DEVICE));
                if (!NativeDisplay.EnumDisplayDevices(null, i, ref dd, 0)) break;
                var dm = new NativeDisplay.DEVMODE();
                dm.dmSize = (short)Marshal.SizeOf(typeof(NativeDisplay.DEVMODE));
                if (!NativeDisplay.EnumDisplaySettingsEx(dd.DeviceName, NativeDisplay.ENUM_CURRENT_SETTINGS, ref dm, 0)) continue;
                if ((dd.StateFlags & NativeDisplay.DISPLAY_DEVICE_ACTIVE) == 0) continue;
                if (dm.dmPelsWidth <= 0 || dm.dmPelsHeight <= 0) continue;
                res.Add(new DesktopRect
                {
                    Left = dm.dmPositionX, Top = dm.dmPositionY,
                    Right = dm.dmPositionX + dm.dmPelsWidth, Bottom = dm.dmPositionY + dm.dmPelsHeight
                });
            }
            return res;
        }

        static List<DesktopRect> LogicalMonitorRects()
        {
            var res = new List<DesktopRect>();
            try
            {
                EnumDisplayMonitors(IntPtr.Zero, IntPtr.Zero, delegate(IntPtr h, IntPtr hdc, ref DesktopRect r, IntPtr d)
                { res.Add(r); return true; }, IntPtr.Zero);
            }
            catch (Exception ex) { Log.Write("logical monitor rects error: " + ex.Message); }
            return res;
        }

        static IntPtr FindDesktopView()
        {
            IntPtr progman = FindWindow("Progman", null);
            if (progman != IntPtr.Zero)
            {
                IntPtr dv = FindWindowEx(progman, IntPtr.Zero, "SHELLDLL_DefView", null);
                if (dv != IntPtr.Zero) return dv;
            }
            IntPtr result = IntPtr.Zero;
            EnumWindows(delegate(IntPtr h, IntPtr l)
            {
                var sb = new StringBuilder(64);
                GetClassName(h, sb, sb.Capacity);
                if (sb.ToString() == "WorkerW")
                {
                    IntPtr dv = FindWindowEx(h, IntPtr.Zero, "SHELLDLL_DefView", null);
                    if (dv != IntPtr.Zero) { result = dv; return false; }
                }
                return true;
            }, IntPtr.Zero);
            return result;
        }

        // All taskbars: the primary one and one per additional monitor.
        // FindWindow returns only the first Shell_SecondaryTrayWnd, so the
        // taskbar on the bottom monitor was missing from the capture.
        static List<IntPtr> TaskbarWindows()
        {
            var res = new List<IntPtr>();
            EnumWindows(delegate(IntPtr h, IntPtr l)
            {
                var sb = new StringBuilder(64);
                GetClassName(h, sb, sb.Capacity);
                string cls = sb.ToString();
                if (cls == "Shell_TrayWnd" || cls == "Shell_SecondaryTrayWnd") res.Add(h);
                return true;
            }, IntPtr.Zero);
            return res;
        }

        static string DesktopWallpaper()
        {
            try
            {
                using (var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Control Panel\Desktop"))
                {
                    if (key != null)
                    {
                        string p = key.GetValue("Wallpaper") as string;
                        if (!string.IsNullOrEmpty(p) && File.Exists(p)) return p;
                        byte[] cache = key.GetValue("TranscodedImageCache") as byte[];
                        if (cache != null)
                        {
                            string s = Encoding.Unicode.GetString(cache);
                            int nul = s.IndexOf('\0');
                            if (nul > 0) s = s.Substring(0, nul);
                            if (!string.IsNullOrEmpty(s) && File.Exists(s)) return s;
                        }
                    }
                }
            }
            catch (Exception ex) { Log.Write("wallpaper registry read error: " + ex.Message); }
            try
            {
                var sb = new StringBuilder(1024);
                if (SystemParametersInfo(0x0073, (uint)sb.Capacity, sb, 0))
                {
                    string p = sb.ToString();
                    if (!string.IsNullOrEmpty(p) && File.Exists(p)) return p;
                }
            }
            catch (Exception ex) { Log.Write("wallpaper API read error: " + ex.Message); }
            return null;
        }

        static int WallpaperStyle()
        {
            try
            {
                using (var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Control Panel\Desktop"))
                {
                    if (key == null) return 10;
                    if (key.GetValue("TileWallpaper") as string == "1") return 1;
                    int v;
                    return int.TryParse(key.GetValue("WallpaperStyle") as string, out v) ? v : 10;
                }
            }
            catch { return 10; }
        }

        static void DrawWallpaper(System.Drawing.Graphics g, System.Drawing.Image wall, DesktopRect mon, int style, int minX, int minY)
        {
            int mw = mon.Width, mh = mon.Height;
            if (mw <= 0 || mh <= 0 || wall == null) return;
            if (style == 0)
            {
                g.DrawImageUnscaled(wall, mon.Left + (mw - wall.Width) / 2 - minX, mon.Top + (mh - wall.Height) / 2 - minY);
                return;
            }
            if (style == 2)
            {
                g.DrawImage(wall, mon.Left - minX, mon.Top - minY, mw, mh);
                return;
            }
            double sx = (double)mw / wall.Width, sy = (double)mh / wall.Height;
            double scale = style == 6 ? Math.Min(sx, sy) : Math.Max(sx, sy); // 6=Fit, 10=Fill, 22=Span, 1=Tile(approx)
            int dw = Math.Max(1, (int)Math.Round(wall.Width * scale));
            int dh = Math.Max(1, (int)Math.Round(wall.Height * scale));
            g.DrawImage(wall, mon.Left + (mw - dw) / 2 - minX, mon.Top + (mh - dh) / 2 - minY, dw, dh);
        }

        static void MakeBlackTransparent(System.Drawing.Bitmap bmp)
        {
            var rect = new System.Drawing.Rectangle(0, 0, bmp.Width, bmp.Height);
            var data = bmp.LockBits(rect, System.Drawing.Imaging.ImageLockMode.ReadWrite,
                System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            try
            {
                int stride = data.Stride;
                byte[] px = new byte[stride * bmp.Height];
                Marshal.Copy(data.Scan0, px, 0, px.Length);
                for (int yy = 0; yy < bmp.Height; yy++)
                {
                    int row = yy * stride;
                    for (int xx = 0; xx < bmp.Width; xx++)
                    {
                        int i = row + xx * 4;
                        if (px[i] < 12 && px[i + 1] < 12 && px[i + 2] < 12) px[i + 3] = 0;
                    }
                }
                Marshal.Copy(px, 0, data.Scan0, px.Length);
            }
            finally { bmp.UnlockBits(data); }
        }

        static bool SaveClean(string path, out int ox, out int oy, out int ow, out int oh)
        {
            ox = oy = ow = oh = 0;
            var mons = PhysicalMonitorRects();
            if (mons.Count == 0) return false;
            int minX = int.MaxValue, minY = int.MaxValue, maxX = int.MinValue, maxY = int.MinValue;
            foreach (var r in mons)
            {
                minX = Math.Min(minX, r.Left); minY = Math.Min(minY, r.Top);
                maxX = Math.Max(maxX, r.Right); maxY = Math.Max(maxY, r.Bottom);
            }
            int w = maxX - minX, ht = maxY - minY;
            if (w <= 0 || ht <= 0) return false;
            string wall = DesktopWallpaper();
            if (string.IsNullOrEmpty(wall)) return false;
            IntPtr defView = FindDesktopView();
            if (defView == IntPtr.Zero)
            {
                Log.Write("WARNING: desktop view window (SHELLDLL_DefView) not found; falling back to minimize-based capture.");
                return false;
            }
            int style = WallpaperStyle();
            var logical = LogicalMonitorRects();
            using (var wallImage = System.Drawing.Image.FromFile(wall))
            using (var bmp = new System.Drawing.Bitmap(w, ht, System.Drawing.Imaging.PixelFormat.Format32bppArgb))
            using (var g = System.Drawing.Graphics.FromImage(bmp))
            {
                // Зазоры между мониторами остаются прозрачными: заливаем холст
                // прозрачным, обои и слой иконок рисуются только по мониторам.
                g.Clear(System.Drawing.Color.Transparent);
                // Region без аргумента — бесконечная: Union с ней ничего не сужает.
                // Начинаем с первого монитора, затем добавляем остальные.
                using (var clip = new System.Drawing.Region(
                    new System.Drawing.Rectangle(mons[0].Left - minX, mons[0].Top - minY, mons[0].Width, mons[0].Height)))
                {
                    for (int i = 1; i < mons.Count; i++)
                    {
                        var r = mons[i];
                        clip.Union(new System.Drawing.Rectangle(r.Left - minX, r.Top - minY, r.Width, r.Height));
                    }
                    // Обои при стиле «Заполнить» могут быть шире монитора: клип
                    // не даёт им и слою иконок зайти в зазоры между мониторами.
                    g.Clip = clip;
                    if (style == 22)
                        DrawWallpaper(g, wallImage, new DesktopRect { Left = minX, Top = minY, Right = maxX, Bottom = maxY }, style, minX, minY);
                    else
                        foreach (var r in mons) DrawWallpaper(g, wallImage, r, style, minX, minY);

                    using (var icons = new System.Drawing.Bitmap(w, ht, System.Drawing.Imaging.PixelFormat.Format32bppArgb))
                    {
                        using (var ig = System.Drawing.Graphics.FromImage(icons))
                        {
                            IntPtr hdc = ig.GetHdc();
                            bool grabbed;
                            try { grabbed = PrintWindow(defView, hdc, 2); }
                            finally { ig.ReleaseHdc(hdc); }
                            if (!grabbed)
                            {
                                Log.Write("WARNING: PrintWindow(SHELLDLL_DefView, flags=2) failed; falling back to minimize-based capture.");
                                return false;
                            }
                        }
                        MakeBlackTransparent(icons);
                        g.DrawImage(icons, 0, 0);
                    }
                    g.ResetClip();
                }

                foreach (IntPtr tbw in TaskbarWindows())
                {
                    // Windows 11 hides taskbars on monitors that are not active.
                    // Reveal them for the capture and restore their state right after.
                    bool wasVisible = IsWindowVisible(tbw);
                    if (!wasVisible)
                    {
                        ShowWindow(tbw, SW_SHOW);
                        D.WaitUntil(delegate { return IsWindowVisible(tbw); }, 1000, 50);
                    }
                    try
                    {
                        DesktopRect r;
                        if (!GetWindowRect(tbw, out r) || r.Width <= 0 || r.Height <= 0) continue;
                        int cx = (r.Left + r.Right) / 2, cy = (r.Top + r.Bottom) / 2;
                        int px, py, pw, ph;
                        bool physical = false;
                        foreach (var p in mons)
                        {
                            if (Math.Abs(r.Width - p.Width) <= 2 && cx >= p.Left && cx <= p.Right && cy >= p.Top && cy <= p.Bottom)
                            { physical = true; break; }
                        }
                        if (physical)
                        {
                            px = r.Left - minX; py = r.Top - minY; pw = r.Width; ph = r.Height;
                        }
                        else
                        {
                            double sx = 1.0, sy = 1.0;
                            DesktopRect l = new DesktopRect(), pick = new DesktopRect();
                            foreach (var lm in logical)
                            {
                                if (cx < lm.Left || cx >= lm.Right || cy < lm.Top || cy >= lm.Bottom) continue;
                                l = lm;
                                int lcx = (l.Left + l.Right) / 2, lcy = (l.Top + l.Bottom) / 2;
                                double best = double.MaxValue;
                                foreach (var p in mons)
                                {
                                    int pcx = (p.Left + p.Right) / 2, pcy = (p.Top + p.Bottom) / 2;
                                    double d = Math.Sqrt((double)(pcx - lcx) * (pcx - lcx) + (double)(pcy - lcy) * (pcy - lcy));
                                    if (d < best) { best = d; pick = p; }
                                }
                                if (pick.Width > 0 && l.Width > 0 && l.Height > 0)
                                {
                                    sx = (double)pick.Width / l.Width;
                                    sy = (double)pick.Height / l.Height;
                                }
                                break;
                            }
                            if (pick.Width <= 0) continue;
                            // DPI-virtualized window rects: scale relative to the
                            // monitor origin, not the absolute screen origin.
                            px = (int)Math.Round(pick.Left + (r.Left - l.Left) * sx) - minX;
                            py = (int)Math.Round(pick.Top + (r.Top - l.Top) * sy) - minY;
                            pw = Math.Max(1, (int)Math.Round(r.Width * sx));
                            ph = Math.Max(1, (int)Math.Round(r.Height * sy));
                        }
                        if (px < 0) { pw += px; px = 0; }
                        if (py < 0) { ph += py; py = 0; }
                        if (px + pw > w) pw = w - px;
                        if (py + ph > ht) ph = ht - py;
                        if (pw <= 0 || ph <= 0) continue;
                        using (var tb = new System.Drawing.Bitmap(pw, ph, System.Drawing.Imaging.PixelFormat.Format32bppArgb))
                        using (var tg = System.Drawing.Graphics.FromImage(tb))
                        {
                            tg.CopyFromScreen(px + minX, py + minY, 0, 0, tb.Size);
                            g.DrawImage(tb, px, py);
                        }
                        Log.Write("taskbar captured: " + px + "," + py + " " + pw + "x" + ph);
                    }
                    finally
                    {
                        if (!wasVisible) ShowWindow(tbw, SW_HIDE);
                    }
                }
                bmp.Save(path, System.Drawing.Imaging.ImageFormat.Png);
            }
            ox = minX; oy = minY; ow = w; oh = ht;
            return true;
        }
    }

    // ============================ Monitor data ============================
    public class MonitorInfo
    {
        public string Name = "";            // \\.\DISPLAY2
        public string MonitorId = "";       // MONITOR\RTK0012\{...}\0002
        public string ShortId = "";         // RTK0012
        public string MonitorName = "";
        public string Serial = "";
        public string ResolutionText = "";
        public string PositionText = "";
        public string FrequencyText = "";
        public string OrientationText = "";
        public bool Primary, Active, Disconnected;
        public int PosX, PosY, Width, Height, Freq;
        // Factual per-monitor Windows scaling percent (GetDpiForMonitor, MDT_EFFECTIVE_DPI),
        // filled natively in NativeDisplayCapture.CaptureMonitors; 100 default / fallback.
        // In-memory only; not serialized; does not change MonitorInfo data format.
        public int DpiScale = 100;
        // In-memory only. HasMode = real current/registry/saved positive mode; no invented
        // resolution. HasPosition = real DM_POSITION or app-written saved position; zero
        // coordinates are not treated as "unknown" by themselves. Not serialized.
        public bool HasMode = false;
        public bool HasPosition = false;

        public string Summary
        {
            get
            {
                string res = HasMode && Width > 0 && Height > 0 ? Width + " X " + Height : "\u2014";
                string pos = HasPosition ? PositionText : "\u2014";
                string freq = Freq > 0 ? Freq.ToString() : "\u2014";
                return string.Format("{0}  {1}  @{2} Hz  {3}  {4}{5}",
                    ShortId, res, freq, pos, OrientationText,
                    Primary ? "  [основной]" : "");
            }
        }
        public string Header { get { return ShortId + (MonitorName.Length > 0 ? "  —  " + MonitorName : ""); } }

        public string OrientIndex
        {
            get
            {
                string o = (OrientationText ?? "").Trim();
                if (o == "90 Degrees") return "1";
                if (o == "180 Degrees") return "2";
                if (o == "270 Degrees") return "3";
                return "0";
            }
        }
    }

    // ============================ Preset data ============================
    public class MonitorRef
    {
        public string name = "";
        public string shortId = "";
        public string monitorId = "";
        public string summary = "";
        public bool enabled = true;
        public bool primary = false;
        public int? brightness = null; // optional: real brightness (0..100)
        public int? dimming = null;    // optional: artificial dimming (0..100)
        public string mode;            // null / "" / "extend" => extend; "mirror"; absent legacy=extend
        public string mirrorSource;    // stable source key on output B; required iff enabled mode=mirror; no remap
    }

}
