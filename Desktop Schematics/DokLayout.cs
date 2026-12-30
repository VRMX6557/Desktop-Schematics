using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace MonitorPresets
{
    // ============================ DokLayout ============================
    // NirSoft-style .dok icon layout, read + written natively.
    // Section [DesktopOK-Icon-Layout]; entries name=x,y; empty lines; comments
    // (; or #); negative coordinates; RU names. Encodings: UTF-8 BOM, UTF-8,
    // UTF-16 LE/BE BOM, ANSI/CP1251. Reading never modifies the file.
    // Own .dok writer; old NirSoft .dok still reads. C# 5, .NET Framework 4.8.
    public class DokEntry
    {
        public string Name = "";
        public int X, Y;
    }

    public static class DokLayout
    {
        public const string Section = "[DesktopOK-Icon-Layout]";

        // ---- parse ----

        public static List<DokEntry> Parse(string text)
        {
            var result = new List<DokEntry>();
            if (string.IsNullOrEmpty(text)) return result;
            string norm = text.Replace("\r\n", "\n").Replace('\r', '\n');
            string[] lines = norm.Split('\n');

            bool inSection = false;
            bool sawSection = false;
            foreach (string raw in lines)
            {
                string line = raw.Trim();
                if (line.Length == 0) continue;                 // empty lines
                if (line.StartsWith(";") || line.StartsWith("#")) continue; // comments
                if (line.StartsWith("["))
                {
                    string header = line.Trim();
                    inSection = header.Equals(Section, StringComparison.OrdinalIgnoreCase);
                    sawSection = sawSection || inSection;
                    continue;
                }
                int eq = line.IndexOf('=');
                if (eq <= 0) continue;                          // key=value required
                string name = line.Substring(0, eq).Trim();     // name (RU ok)
                string value = line.Substring(eq + 1).Trim();
                if (name.Length == 0) continue;

                // If a section header is present, only read inside it; otherwise accept all.
                if (sawSection && !inSection) continue;

                int x, y;
                if (TryParseXy(value, out x, out y))
                    result.Add(new DokEntry { Name = name, X = x, Y = y });
            }
            return result;
        }

        static bool TryParseXy(string value, out int x, out int y)
        {
            x = 0; y = 0;
            if (string.IsNullOrEmpty(value)) return false;
            int comma = value.IndexOf(',');
            if (comma < 0)
            {
                // tolerate "x y" separation
                string[] parts = value.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length < 2) return false;
                return int.TryParse(parts[0].Trim(), out x) & int.TryParse(parts[1].Trim(), out y);
            }
            string a = value.Substring(0, comma).Trim();
            string b = value.Substring(comma + 1).Trim();
            // trim any trailing comment after y
            int sp = b.IndexOfAny(new[] { ' ', '\t', ';', '#' });
            if (sp >= 0) b = b.Substring(0, sp).Trim();
            return int.TryParse(a, out x) & int.TryParse(b, out y);
        }

        // ---- write ----

        public static string Write(IEnumerable<DokEntry> entries)
        {
            var sb = new StringBuilder();
            sb.Append(Section).Append("\r\n");
            if (entries != null)
            {
                foreach (DokEntry e in entries)
                {
                    if (e == null || string.IsNullOrEmpty(e.Name)) continue;
                    sb.Append(e.Name).Append('=').Append(e.X).Append(',').Append(e.Y).Append("\r\n");
                }
            }
            return sb.ToString();
        }

        public static void Save(string path, IEnumerable<DokEntry> entries)
        {
            string text = Write(entries);
            Tools.WriteTextAtomic(path, text, new UTF8Encoding(false));
        }

        // ---- read ----

        public static List<DokEntry> Load(string path)
        {
            if (string.IsNullOrEmpty(path) || !File.Exists(path)) return new List<DokEntry>();
            byte[] raw = File.ReadAllBytes(path);
            return Parse(Decode(raw));
        }

        public static string ReadText(string path)
        {
            return Decode(File.ReadAllBytes(path));
        }

        // ---- encoding detection ----

        public static string Decode(byte[] raw)
        {
            if (raw == null || raw.Length == 0) return "";
            // UTF-8 BOM
            if (raw.Length >= 3 && raw[0] == 0xEF && raw[1] == 0xBB && raw[2] == 0xBF)
                return new UTF8Encoding(false).GetString(raw, 3, raw.Length - 3);
            // UTF-16 LE BOM
            if (raw.Length >= 2 && raw[0] == 0xFF && raw[1] == 0xFE)
                return Encoding.Unicode.GetString(raw, 2, raw.Length - 2);
            // UTF-16 BE BOM
            if (raw.Length >= 2 && raw[0] == 0xFE && raw[1] == 0xFF)
                return Encoding.BigEndianUnicode.GetString(raw, 2, raw.Length - 2);
            // No BOM: strict UTF-8, else ANSI/CP1251.
            try
            {
                var strict = new UTF8Encoding(false, true);
                return strict.GetString(raw);
            }
            catch (DecoderFallbackException)
            {
                return AnsiEncoding().GetString(raw);
            }
        }

        static Encoding AnsiEncoding()
        {
            try { return Encoding.GetEncoding(1251); }
            catch (Exception) { return Encoding.Default; }
        }
    }
}
