using System;
using System.Collections.Generic;
using System.Management;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace MonitorPresets
{
    // Компактные пилюли данных монитора: только значение, цвет унаследован от кисти данных.
    internal static class MonitorDataPills
    {
        public static StackPanel Build(int? brightness, int? dimming,
            bool hasBrightness, bool hasDimming, Func<string, Brush> res)
        {
            StackPanel root = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Top,
                Margin = new Thickness(0, 3, 3, 0),
                IsHitTestVisible = false
            };
            root.Children.Add(Pill("SchemeDataSunBrush", brightness, hasBrightness, res));
            root.Children.Add(Pill("SchemeDataMoonBrush", dimming, hasDimming, res));
            return root;
        }

        static Border Pill(string brushKey, int? value, bool hasValue, Func<string, Brush> res)
        {
            string resource = hasValue ? brushKey : "FgDimStrong";
            SolidColorBrush tint = res(resource) as SolidColorBrush;
            Color color = tint != null ? tint.Color : Colors.Gray;
            string textValue = hasValue && value.HasValue ? value.Value.ToString() : "\u2014";
            TextBlock text = new TextBlock
            {
                Text = textValue,
                Foreground = new SolidColorBrush(color),
                FontSize = 9,
                FontWeight = FontWeights.SemiBold,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                TextAlignment = TextAlignment.Center
            };
            return new Border
            {
                Width = 22,
                Height = 14,
                Margin = new Thickness(2, 0, 0, 0),
                Background = new SolidColorBrush(Color.FromArgb(0x2E, color.R, color.G, color.B)),
                BorderBrush = new SolidColorBrush(color),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(5),
                Padding = new Thickness(0),
                Child = text
            };
        }
    }

    // Этап 70: порт подключения монитора из WMI (WmiMonitorConnectionParams).
    // При отсутствии данных или ошибке WMI возвращает пустую строку («—» на схеме).
    public static class MonitorPort
    {
        static readonly object Sync = new object();
        static Dictionary<string, string> byId = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        static DateTime cachedAt = DateTime.MinValue;

        public static string Label(MonitorInfo mi)
        {
            if (mi == null) return "";
            lock (Sync)
            {
                if ((DateTime.Now - cachedAt).TotalSeconds > 30) RefreshLocked();
                string key = KeyOf(mi);
                string v;
                if (key.Length > 0 && byId.TryGetValue(key, out v)) return v ?? "";
                return "";
            }
        }

        static string KeyOf(MonitorInfo mi)
        {
            if (!string.IsNullOrEmpty(mi.ShortId)) return mi.ShortId;
            if (!string.IsNullOrEmpty(mi.MonitorId))
            {
                string[] parts = mi.MonitorId.Split('\\');
                for (int i = parts.Length - 1; i >= 0; i--)
                {
                    if (parts[i].Length > 0 && parts[i] != "0000" && !parts[i].StartsWith("{", StringComparison.Ordinal))
                        return parts[i];
                }
            }
            return mi.Name ?? "";
        }

        static void RefreshLocked()
        {
            cachedAt = DateTime.Now;
            byId = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                using (var searcher = new ManagementObjectSearcher(@"root\wmi",
                    "SELECT InstanceName, VideoOutputTechnology FROM WmiMonitorConnectionParams"))
                {
                    foreach (ManagementObject mo in searcher.Get())
                    {
                        try
                        {
                            string inst = mo["InstanceName"] as string;
                            if (string.IsNullOrEmpty(inst)) continue;
                            int tech = 0;
                            try { tech = Convert.ToInt32(mo["VideoOutputTechnology"]); }
                            catch (Exception ex)
                            {
                                try { tech = unchecked((int)Convert.ToInt64(mo["VideoOutputTechnology"])); }
                                catch (Exception ex2) { Log.Write("MonitorPort tech parse: " + ex2.Message); }
                            }
                            string label = MapTechnology(tech);
                            if (label.Length == 0) continue;
                            // InstanceName: DISPLAY\HKM2570\... — сохраняем по каждому сегменту-ID.
                            string[] parts = inst.Split('\\');
                            for (int i = 0; i < parts.Length; i++)
                            {
                                if (parts[i].Length > 2) byId[parts[i]] = label;
                            }
                        }
                        catch (Exception ex) { Log.Write("MonitorPort row error: " + ex.Message); }
                    }
                }
            }
            catch (Exception ex) { Log.Write("MonitorPort WMI unavailable: " + ex.Message); }
        }

        static string MapTechnology(int tech)
        {
            switch (tech)
            {
                case 0: return "VGA";
                case 1: return "S-Video";
                case 2: return "Composite";
                case 3: return "Component";
                case 4: return "DVI";
                case 5: return "HDMI";
                case 6: return "LVDS";
                case 8: return "D-JPN";
                case 9: return "SDI";
                case 10:
                case 11: return "DP";
                case 12:
                case 13: return "UDI";
                case 14: return "SDTV";
                case 15: return "Miracast";
                case 16: return "Wired";
                case 17: return "Virtual";
                case unchecked((int)0x80000000): return "eDP";
                default: return "";
            }
        }
    }
}
