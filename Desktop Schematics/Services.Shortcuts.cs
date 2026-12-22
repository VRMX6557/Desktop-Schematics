using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;

namespace MonitorPresets
{
    // Стабильная привязка ярлыка к записи. Имя записи может меняться, ID — нет.
    public sealed class ShortcutEntry
    {
        public string Id;
        public string Category;
        public string Name;
    }

    public static class ShortcutStore
    {
        public const string Profile = "profile";
        public const string Scheme = "scheme";
        public const string Icons = "icons";
        public const string Windows = "windows";

        static string StorePath
        {
            get { return Path.Combine(Tools.Root, "app.shortcuts.json"); }
        }

        public static List<ShortcutEntry> Load()
        {
            try
            {
                if (!File.Exists(StorePath)) return new List<ShortcutEntry>();
                var js = new JavaScriptSerializer();
                var list = js.Deserialize<List<ShortcutEntry>>(File.ReadAllText(StorePath));
                if (list == null) return new List<ShortcutEntry>();
                var result = new List<ShortcutEntry>();
                foreach (ShortcutEntry e in list)
                {
                    if (e == null || string.IsNullOrEmpty(e.Id) ||
                        string.IsNullOrEmpty(e.Category) || string.IsNullOrEmpty(e.Name)) continue;
                    result.Add(e);
                }
                return result;
            }
            catch (Exception ex)
            {
                Log.Write("ShortcutStore.Load error: " + ex.Message);
                return new List<ShortcutEntry>();
            }
        }

        public static void Save(List<ShortcutEntry> entries)
        {
            var js = new JavaScriptSerializer();
            Tools.WriteTextAtomic(StorePath, js.Serialize(entries ?? new List<ShortcutEntry>()),
                                  new UTF8Encoding(true));
        }

        public static ShortcutEntry Add(string category, string name)
        {
            ShortcutEntry existing = Find(category, name);
            if (existing != null) return existing;
            var entry = new ShortcutEntry
            {
                Id = Guid.NewGuid().ToString("N"),
                Category = category,
                Name = name
            };
            List<ShortcutEntry> entries = Load();
            entries.Add(entry);
            Save(entries);
            return entry;
        }

        public static ShortcutEntry Find(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            foreach (ShortcutEntry e in Load())
                if (string.Equals(e.Id, id, StringComparison.OrdinalIgnoreCase)) return e;
            return null;
        }

        public static ShortcutEntry Find(string category, string name)
        {
            if (string.IsNullOrEmpty(category) || string.IsNullOrEmpty(name)) return null;
            foreach (ShortcutEntry e in Load())
                if (e.Category == category && e.Name == name) return e;
            return null;
        }

        public static bool Rename(string category, string oldName, string newName)
        {
            if (string.IsNullOrEmpty(newName)) return false;
            List<ShortcutEntry> entries = Load();
            bool changed = false;
            foreach (ShortcutEntry e in entries)
            {
                if (e.Category == category && e.Name == oldName)
                {
                    e.Name = newName;
                    changed = true;
                }
            }
            if (changed) Save(entries);
            return changed;
        }

        public static bool Remove(string category, string name)
        {
            List<ShortcutEntry> entries = Load();
            List<ShortcutEntry> doomed = new List<ShortcutEntry>();
            foreach (ShortcutEntry e in entries)
                if (e.Category == category && e.Name == name) doomed.Add(e);
            foreach (ShortcutEntry e in doomed) entries.Remove(e);
            if (doomed.Count > 0) Save(entries);
            return doomed.Count > 0;
        }

        public static bool RemoveById(string id)
        {
            if (string.IsNullOrEmpty(id)) return false;
            List<ShortcutEntry> entries = Load();
            List<ShortcutEntry> doomed = new List<ShortcutEntry>();
            foreach (ShortcutEntry e in entries)
                if (string.Equals(e.Id, id, StringComparison.OrdinalIgnoreCase)) doomed.Add(e);
            foreach (ShortcutEntry e in doomed) entries.Remove(e);
            if (doomed.Count > 0) Save(entries);
            return doomed.Count > 0;
        }
    }

    // Задание второго экземпляра: маленький JSON во временном каталоге.
    public static class ShortcutTask
    {
        // Имя события, которым второй экземпляр будит первый для выполнения задания.
        public const string ShortcutName = "DesktopSchematics_Shortcut";

        static string TaskPath
        {
            get { return Path.Combine(Path.GetTempPath(), "DesktopSchematics", "shortcut", "task.json"); }
        }

        public static void Write(string id)
        {
            if (string.IsNullOrEmpty(id)) return;
            var js = new JavaScriptSerializer();
            Tools.WriteTextAtomic(TaskPath, js.Serialize(new ShortcutEntry { Id = id }),
                                  new UTF8Encoding(false));
        }

        public static bool TryRead(out string id)
        {
            id = null;
            try
            {
                if (!File.Exists(TaskPath)) return false;
                var js = new JavaScriptSerializer();
                ShortcutEntry entry = js.Deserialize<ShortcutEntry>(File.ReadAllText(TaskPath));
                if (entry == null || string.IsNullOrEmpty(entry.Id)) return false;
                id = entry.Id;
                return true;
            }
            catch (Exception ex)
            {
                Log.Write("ShortcutTask.TryRead error: " + ex.Message);
                return false;
            }
        }

        public static void Clear()
        {
            try
            {
                if (File.Exists(TaskPath)) File.Delete(TaskPath);
            }
            catch (Exception ex) { Log.Write("ShortcutTask.Clear error: " + ex.Message); }
        }
    }
}
