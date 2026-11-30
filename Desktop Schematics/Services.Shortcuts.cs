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
            foreach (ShortcutEntry e in entries)
            {
                if (e.Category == category && e.Name == oldName)
                {
                    e.Name = newName;
                    Save(entries);
                    return true;
                }
            }
            return false;
        }

        public static bool Remove(string category, string name)
        {
            List<ShortcutEntry> entries = Load();
            for (int i = 0; i < entries.Count; i++)
            {
                if (entries[i].Category == category && entries[i].Name == name)
                {
                    entries.RemoveAt(i);
                    Save(entries);
                    return true;
                }
            }
            return false;
        }
    }
}
