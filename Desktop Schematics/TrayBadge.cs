using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Resources;

namespace MonitorPresets
{
    // Этап 24 (вариант B): иконка трея = иконка приложения + цветная точка
    // профиля/схемы в правом нижнем углу и подсказка с именем и временем.
    public static class TrayBadge
    {
        static readonly string[] PaletteHex = new string[]
        {
            "#0E8CD5", "#2E9E56", "#C9891A", "#C64545", "#0FA3A3", "#6A6A75"
        };

        static readonly Color[] Palette = BuildPalette();

        static Color[] BuildPalette()
        {
            Color[] list = new Color[PaletteHex.Length];
            for (int i = 0; i < PaletteHex.Length; i++)
                list[i] = ColorTranslator.FromHtml(PaletteHex[i]);
            return list;
        }

        // Стабильный выбор цвета по имени (32-битный FNV-1a, unchecked).
        public static Color ColorForName(string name)
        {
            if (string.IsNullOrEmpty(name)) return Color.Empty;
            uint hash = 2166136261u;
            for (int i = 0; i < name.Length; i++)
            {
                hash ^= name[i];
                hash = unchecked(hash * 16777619u);
            }
            int index = (int)(hash % (uint)Palette.Length);
            return Palette[index];
        }

        // Цвет текущего применённого профиля/схемы; пусто — нейтральная иконка.
        public static Color ColorForApplied()
        {
            string kind = AppliedState.LastKind;
            string name = AppliedState.LastTargetName;
            if (string.IsNullOrEmpty(kind) || string.IsNullOrEmpty(name)) return Color.Empty;
            return ColorForName(name);
        }

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool DestroyIcon(IntPtr hIcon);

        static Icon LoadBaseIcon(out bool ownBase)
        {
            ownBase = false;
            try
            {
                StreamResourceInfo info = Application.GetResourceStream(
                    new Uri("pack://application:,,,/appicon.ico"));
                if (info != null && info.Stream != null)
                {
                    using (Stream s = info.Stream)
                    {
                        Icon icon = new Icon(s);
                        ownBase = true;
                        return icon;
                    }
                }
            }
            catch (Exception ex) { Log.Write("tray icon load error: " + ex.Message); }
            return SystemIcons.Application;
        }

        public static Icon Create(Color dotColor)
        {
            Icon baseIcon = null;
            bool ownBase = false;
            try
            {
                baseIcon = LoadBaseIcon(out ownBase);
                using (Bitmap bmp = new Bitmap(32, 32, PixelFormat.Format32bppArgb))
                {
                    using (Graphics g = Graphics.FromImage(bmp))
                    {
                        g.Clear(Color.Transparent);
                        g.SmoothingMode = SmoothingMode.AntiAlias;
                        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                        g.DrawIcon(baseIcon, new Rectangle(0, 0, 32, 32));
                        if (dotColor != Color.Empty)
                        {
                            // Точка ~10 px в правом нижнем углу с тёмной окантовкой 2 px.
                            using (SolidBrush ring = new SolidBrush(Color.FromArgb(255, 24, 24, 28)))
                                g.FillEllipse(ring, 17, 17, 14, 14);
                            using (SolidBrush dot = new SolidBrush(dotColor))
                                g.FillEllipse(dot, 19, 19, 10, 10);
                        }
                    }
                    IntPtr h = bmp.GetHicon();
                    try
                    {
                        using (Icon temp = Icon.FromHandle(h))
                            return (Icon)temp.Clone();
                    }
                    finally { DestroyIcon(h); }
                }
            }
            catch (Exception ex)
            {
                Log.Write("tray badge create error: " + ex.Message);
                return (Icon)SystemIcons.Application.Clone();
            }
            finally
            {
                if (ownBase && baseIcon != null) baseIcon.Dispose();
            }
        }

        public static string BuildTooltip()
        {
            string text = "Desktop Schematics";
            string kind = AppliedState.LastKind;
            string name = AppliedState.LastTargetName;
            if (!string.IsNullOrEmpty(kind) && !string.IsNullOrEmpty(name))
            {
                string label = null;
                if (kind == "profile") label = Loc.T("Профиль");
                else if (kind == "scheme") label = Loc.T("Схема");
                if (label != null)
                {
                    text = "Desktop Schematics \u2014 " + label + " \u00AB" + name + "\u00BB";
                    DateTime? at = AppliedState.LastAppliedAt;
                    if (at.HasValue) text += " \u00B7 " + at.Value.ToString("HH:mm");
                }
            }
            // Ограничение NotifyIcon.Text — 63 символа.
            if (text.Length > 63) text = text.Substring(0, 60) + "...";
            return text;
        }
    }
}
