using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;

namespace MonitorPresets
{
    // Attached to a theme by a hidden id; the visible name can change freely.
    public sealed class IconThemeEntry
    {
        // WPF bindings (theme cards) work with properties only.
        public IconThemeEntry()
        {
            // C# 5: no auto-property initializers; JavaScriptSerializer calls this ctor,
            // so fields missing from old JSON get the current-behaviour defaults.
            Id = "";
            Name = "";
            Accent = "#FF58B6FF";
            Secondary = "#FFC9AEFF";
            Gradient = false;
            CornerRadius = 8;
            Background = "#1B3446";
            Transparency = 100;
            BuiltIn = false;
            Mode = "";
            PlateColor1 = "#FF7850";
            PlateColor2 = "#C82878";
            GlyphColor = "#FFFFFF";
            PlateGradient = true;
            PlateAngle = 160;
            PlateOpacity = 100;
            GlyphOpacity = 100;
            PlateRadiusPercent = 22;
            MaskThreshold = 128;
            Created = "";
            ModeLabel = "Tint";
            IsActive = false;
        }
        public string Id { get; set; }
        public string Name { get; set; }
        public string Accent { get; set; }
        public string Secondary { get; set; }
        public bool Gradient { get; set; }
        public int CornerRadius { get; set; }
        public string Background { get; set; }
        public int Transparency { get; set; }
        public bool BuiltIn { get; set; }
        public string Mode { get; set; }
        public string PlateColor1 { get; set; }
        public string PlateColor2 { get; set; }
        public string GlyphColor { get; set; }
        public bool PlateGradient { get; set; }
        public int PlateAngle { get; set; }
        public int PlateOpacity { get; set; }
        public int GlyphOpacity { get; set; }
        public int PlateRadiusPercent { get; set; }
        public int MaskThreshold { get; set; }
        public string Created { get; set; }
        public string ModeLabel { get; set; }
        public bool IsActive { get; set; }
    }

    public sealed class IconThemeState
    {
        public string ActiveId;
        public bool AskOnCreate;
        public List<IconThemeEntry> Themes;
    }

    // Original IconLocation of every desktop shortcut we have ever themed.
    public sealed class IconOriginalRecord
    {
        public string LinkPath;
        public string IconPath;
        public int IconIndex;
    }

    public static class IconThemeStore
    {
        public const string DefaultId = "default";
        public const string DefaultName = "По умолчанию";
        public const string ModePlateGlyph = "PlateGlyph";

        static string StorePath
        {
            get { return Path.Combine(Tools.Root, "app.icon_themes.json"); }
        }

        static string OriginalsPath
        {
            get { return Path.Combine(Tools.Root, "app.icon_theme_originals.json"); }
        }

        public static bool IsDefault(string id)
        {
            return string.Equals(id, DefaultId, StringComparison.OrdinalIgnoreCase);
        }

        static IconThemeEntry NewDefault()
        {
            return new IconThemeEntry
            {
                Id = DefaultId,
                Name = DefaultName,
                Accent = "#FF58B6FF",
                Secondary = "#FFC9AEFF",
                Gradient = false,
                CornerRadius = 8,
                Background = "#1B3446",
                Transparency = 100,
                BuiltIn = true
            };
        }

        static IconThemeState NewState()
        {
            var state = new IconThemeState();
            state.Themes = new List<IconThemeEntry>();
            state.Themes.Add(NewDefault());
            state.ActiveId = DefaultId;
            state.AskOnCreate = true;
            return state;
        }

        public static IconThemeEntry EnsureDefault(IconThemeState state)
        {
            if (state == null) state = NewState();
            if (state.Themes == null) state.Themes = new List<IconThemeEntry>();

            IconThemeEntry builtIn = null;
            foreach (IconThemeEntry theme in state.Themes)
            {
                if (theme != null && IsDefault(theme.Id)) { builtIn = theme; break; }
            }
            if (builtIn == null)
            {
                builtIn = NewDefault();
                state.Themes.Insert(0, builtIn);
            }
            else
            {
                state.Themes.Remove(builtIn);
                state.Themes.Insert(0, builtIn);
                builtIn.Name = DefaultName;
                builtIn.BuiltIn = true;
            }
            if (string.IsNullOrEmpty(state.ActiveId) || FindIn(state, state.ActiveId) == null)
                state.ActiveId = DefaultId;
            return builtIn;
        }

        static IconThemeEntry FindIn(IconThemeState state, string id)
        {
            if (state == null || state.Themes == null || string.IsNullOrEmpty(id)) return null;
            foreach (IconThemeEntry theme in state.Themes)
                if (theme != null && string.Equals(theme.Id, id, StringComparison.OrdinalIgnoreCase)) return theme;
            return null;
        }

        public static IconThemeState Load()
        {
            try
            {
                if (!File.Exists(StorePath)) return NewState();
                var js = new JavaScriptSerializer();
                IconThemeState state = js.Deserialize<IconThemeState>(File.ReadAllText(StorePath));
                if (state == null) return NewState();
                EnsureDefault(state);
                return state;
            }
            catch (Exception ex)
            {
                Log.Write("IconThemeStore.Load error: " + ex.Message);
                return NewState();
            }
        }

        public static void Save(IconThemeState state)
        {
            IconThemeEntry builtIn = EnsureDefault(state);
            if (builtIn == null) state = NewState();
            var js = new JavaScriptSerializer();
            Tools.WriteTextAtomic(StorePath, js.Serialize(state), new UTF8Encoding(true));
        }

        public static IconThemeEntry Find(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            return FindIn(Load(), id);
        }

        public static IconThemeEntry Add(string name)
        {
            IconThemeState state = Load();
            IconThemeEntry entry = NewDefault();
            entry.Id = Guid.NewGuid().ToString("N");
            entry.Name = string.IsNullOrEmpty(name) ? Loc.T("Тема") : name;
            entry.BuiltIn = false;
            entry.Created = System.DateTime.Now.ToString("dd.MM.yyyy");
            state.Themes.Add(entry);
            Save(state);
            return entry;
        }

        public static IconThemeEntry Duplicate(string id)
        {
            if (IsDefault(id)) return null;
            IconThemeState state = Load();
            IconThemeEntry source = FindIn(state, id);
            if (source == null) return null;
            var copy = new IconThemeEntry
            {
                Id = Guid.NewGuid().ToString("N"),
                Name = source.Name + " " + Loc.T("Копия"),
                Accent = source.Accent,
                Secondary = source.Secondary,
                Gradient = source.Gradient,
                CornerRadius = source.CornerRadius,
                Background = source.Background,
                Transparency = source.Transparency,
                BuiltIn = false,
                Created = System.DateTime.Now.ToString("dd.MM.yyyy"),
                Mode = source.Mode,
                PlateColor1 = source.PlateColor1,
                PlateColor2 = source.PlateColor2,
                GlyphColor = source.GlyphColor,
                PlateGradient = source.PlateGradient,
                PlateAngle = source.PlateAngle,
                PlateOpacity = source.PlateOpacity,
                GlyphOpacity = source.GlyphOpacity,
                PlateRadiusPercent = source.PlateRadiusPercent,
                MaskThreshold = source.MaskThreshold
            };
            state.Themes.Add(copy);
            Save(state);
            return copy;
        }

        public static bool Rename(string id, string name)
        {
            if (IsDefault(id)) return false;
            if (string.IsNullOrEmpty(name)) return false;
            IconThemeState state = Load();
            IconThemeEntry theme = FindIn(state, id);
            if (theme == null) return false;
            theme.Name = name;
            Save(state);
            return true;
        }

        public static bool Remove(string id)
        {
            if (IsDefault(id)) return false;
            IconThemeState state = Load();
            IconThemeEntry theme = FindIn(state, id);
            if (theme == null) return false;
            state.Themes.Remove(theme);
            if (string.Equals(state.ActiveId, id, StringComparison.OrdinalIgnoreCase))
                state.ActiveId = DefaultId;
            Save(state);
            return true;
        }

        public static bool SetActive(string id)
        {
            IconThemeState state = Load();
            if (FindIn(state, id) == null) return false;
            state.ActiveId = id;
            Save(state);
            return true;
        }

        public static void SetAskOnCreate(bool value)
        {
            IconThemeState state = Load();
            state.AskOnCreate = value;
            Save(state);
        }

        public static List<IconOriginalRecord> LoadOriginals()
        {
            try
            {
                if (!File.Exists(OriginalsPath)) return new List<IconOriginalRecord>();
                var js = new JavaScriptSerializer();
                List<IconOriginalRecord> list = js.Deserialize<List<IconOriginalRecord>>(File.ReadAllText(OriginalsPath));
                if (list == null) return new List<IconOriginalRecord>();
                var result = new List<IconOriginalRecord>();
                foreach (IconOriginalRecord record in list)
                    if (record != null && !string.IsNullOrEmpty(record.LinkPath)) result.Add(record);
                return result;
            }
            catch (Exception ex)
            {
                Log.Write("IconThemeStore.LoadOriginals error: " + ex.Message);
                return new List<IconOriginalRecord>();
            }
        }

        public static void SaveOriginals(List<IconOriginalRecord> records)
        {
            var js = new JavaScriptSerializer();
            Tools.WriteTextAtomic(OriginalsPath, js.Serialize(records ?? new List<IconOriginalRecord>()),
                                  new UTF8Encoding(true));
        }

        public static IconOriginalRecord FindOriginal(string linkPath)
        {
            if (string.IsNullOrEmpty(linkPath)) return null;
            foreach (IconOriginalRecord record in LoadOriginals())
                if (string.Equals(record.LinkPath, linkPath, StringComparison.OrdinalIgnoreCase)) return record;
            return null;
        }

        public static void RememberOriginal(string linkPath, string iconPath, int iconIndex)
        {
            if (string.IsNullOrEmpty(linkPath)) return;
            List<IconOriginalRecord> records = LoadOriginals();
            foreach (IconOriginalRecord record in records)
                if (string.Equals(record.LinkPath, linkPath, StringComparison.OrdinalIgnoreCase)) return;
            records.Add(new IconOriginalRecord
            {
                LinkPath = linkPath,
                IconPath = iconPath ?? "",
                IconIndex = iconIndex
            });
            SaveOriginals(records);
        }
    }
}
