using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;

namespace MonitorPresets
{
    // Применение и возврат темы значков для всех ярлыков Рабочего стола.
    public static class IconThemeService
    {
        [DllImport("shell32.dll")]
        static extern void SHChangeNotify(int eventId, uint flags, System.IntPtr item1, System.IntPtr item2);
        const int SHCNE_ASSOCCHANGED = 0x08000000;
        const uint SHCNF_IDLIST = 0x0000;

        static void NotifyIcons()
        {
            SHChangeNotify(SHCNE_ASSOCCHANGED, SHCNF_IDLIST, System.IntPtr.Zero, System.IntPtr.Zero);
        }
        public static List<string> DesktopLinks()
        {
            var result = new List<string>();
            string dir = ShortcutLink.DesktopDirectory;
            if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) return result;
            foreach (string path in Directory.GetFiles(dir, "*.lnk"))
                result.Add(path);
            return result;
        }

        public static IconThemeEntry ActiveTheme()
        {
            IconThemeState state = IconThemeStore.Load();
            IconThemeEntry theme = IconThemeStore.Find(state.ActiveId);
            if (theme == null) theme = IconThemeStore.Find(IconThemeStore.DefaultId);
            return theme;
        }

        public static void ApplyAll()
        {
            IconThemeEntry theme = ActiveTheme();
            foreach (string linkPath in DesktopLinks())
            {
                if (theme == null || IconThemeStore.IsDefault(theme.Id))
                {
                    RestoreCore(linkPath);
                    continue;
                }
                ApplyToCore(linkPath);
            }
            NotifyIcons();
        }

        public static void RestoreAll()
        {
            foreach (string linkPath in DesktopLinks())
                RestoreCore(linkPath);
            NotifyIcons();
        }

        public static void ApplyTo(string linkPath)
        {
            ApplyToCore(linkPath);
            NotifyIcons();
        }

        static void ApplyToCore(string linkPath)
        {
            if (string.IsNullOrEmpty(linkPath) || !File.Exists(linkPath)) return;
            IconThemeEntry theme = ActiveTheme();
            if (theme == null || IconThemeStore.IsDefault(theme.Id))
            {
                RestoreCore(linkPath);
                return;
            }

            string location;
            int index;
            IconOriginalRecord original = IconThemeStore.FindOriginal(linkPath);
            if (original != null)
            {
                location = original.IconPath ?? "";
                index = original.IconIndex;
            }
            else
            {
                ShortcutLink.GetIconLocation(linkPath, out location, out index);
                if (string.IsNullOrEmpty(location))
                {
                    Log.Write("Icon theme skipped: empty icon location for " + linkPath);
                    return;
                }
                IconThemeStore.RememberOriginal(linkPath, location, index);
            }

            try
            {
                using (Bitmap source = IconThemeArt.Extract(location))
                {
                    if (source == null)
                    {
                        Log.Write("Icon theme skipped: cannot extract " + location);
                        return;
                    }
                    using (Bitmap tinted = IconThemeArt.Tint(source, theme))
                    {
                        if (tinted == null) return;
                        string cache = IconThemeArt.CachePath(theme, location);
                        Directory.CreateDirectory(Path.GetDirectoryName(cache));
                        ShortcutIcons.WriteIco(tinted, cache);
                        ShortcutLink.SetIconLocation(linkPath, cache, 0);
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Write("Icon theme apply error for " + linkPath + ": " + ex.Message);
            }
        }

        public static void Restore(string linkPath)
        {
            RestoreCore(linkPath);
            NotifyIcons();
        }

        static void RestoreCore(string linkPath)
        {
            if (string.IsNullOrEmpty(linkPath)) return;
            List<IconOriginalRecord> records = IconThemeStore.LoadOriginals();
            IconOriginalRecord found = null;
            foreach (IconOriginalRecord record in records)
            {
                if (string.Equals(record.LinkPath, linkPath, StringComparison.OrdinalIgnoreCase))
                {
                    found = record;
                    break;
                }
            }
            if (found == null) return;

            try
            {
                ShortcutLink.SetIconLocation(linkPath, found.IconPath ?? "", found.IconIndex);
            }
            catch (Exception ex)
            {
                Log.Write("Icon theme restore error for " + linkPath + ": " + ex.Message);
            }
            records.RemoveAll(r => string.Equals(r.LinkPath, linkPath, StringComparison.OrdinalIgnoreCase));
            IconThemeStore.SaveOriginals(records);
        }

        public static void ApplyNewShortcut(ShortcutEntry entry, string linkPath)
        {
            if (entry == null) return;
            string path = linkPath;
            if (string.IsNullOrEmpty(path))
                path = Path.Combine(ShortcutLink.DesktopDirectory,
                                    ShortcutLink.FileName(entry, ShortcutStore.Load()));
            ApplyTo(path);
        }
    }
}
