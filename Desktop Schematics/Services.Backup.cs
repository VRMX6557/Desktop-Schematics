using System;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Text;
using System.Web.Script.Serialization;

namespace MonitorPresets
{
    // ======================== Backup package (.zip) ========================
    // Экспорт и импорт ВСЕХ пользовательских данных одним архивом:
    // manifest.json + presets/ + windows/ + events/ + hotkeys/ + корневые JSON и icon2.png.
    //
    // Список <Reference> в csproj зафиксирован харнессами, поэтому штатный
    // System.IO.Compression.ZipArchive (сборка System.IO.Compression, есть в GAC
    // .NET Framework 4.5+) вызывается через рефлексию. Никаких новых ссылок
    // на сборки и никаких удалений файлов при импорте.
    public static class BackupService
    {
        const string ManifestFile = "manifest.json";
        const string ManifestVersion = "1";
        const string CopyMark = " (копия ";
        static readonly string[] DataDirs = { "presets", "windows", "events", "hotkeys" };
        static readonly string[] DataFiles = {
            "app.settings.json", "app.events.json", "app.ui.settings.json",
            "presets.settings.json", "app.windows.json", "icon2.png"
        };

        // Простой DTO для JavaScriptSerializer: имена свойств = ключи manifest.json.
        class BackupManifest
        {
            public string version { get; set; }
            public string created { get; set; }
            public int presets { get; set; }
            public int windows { get; set; }
            public int events { get; set; }
            public int hotkeys { get; set; }
            public int settings { get; set; }
        }

        // ---------- тонкая оболочка над System.IO.Compression.ZipArchive ----------
        static Assembly ZipAsm;
        static Type TArchive, TMode, TEntry;
        static MethodInfo MCreateEntry, MOpen;
        static PropertyInfo PEntries, PFullName;

        static void EnsureZip()
        {
            if (TArchive != null) return;
            // Сначала явный путь из каталога рантайма (там лежит mscorlib.dll) —
            // частичное имя Assembly.Load не всегда разрешается в GAC на .NET 4.x.
            string runtimeDir = Path.GetDirectoryName(typeof(object).Assembly.Location);
            string asmPath = runtimeDir == null ? null : Path.Combine(runtimeDir, "System.IO.Compression.dll");
            ZipAsm = asmPath != null && File.Exists(asmPath)
                ? Assembly.LoadFrom(asmPath) : Assembly.Load("System.IO.Compression");
            TArchive = ZipAsm.GetType("System.IO.Compression.ZipArchive");
            TMode = ZipAsm.GetType("System.IO.Compression.ZipArchiveMode");
            TEntry = ZipAsm.GetType("System.IO.Compression.ZipArchiveEntry");
            if (TArchive == null || TMode == null || TEntry == null)
                throw new InvalidOperationException("System.IO.Compression.ZipArchive недоступна.");
            MCreateEntry = TArchive.GetMethod("CreateEntry", new[] { typeof(string) });
            PEntries = TArchive.GetProperty("Entries");
            PFullName = TEntry.GetProperty("FullName");
            MOpen = TEntry.GetMethod("Open");
            if (MCreateEntry == null || PEntries == null || PFullName == null || MOpen == null)
                throw new InvalidOperationException("Не удалось получить API ZipArchive.");
        }

        static object OpenArchive(Stream stream, bool create)
        {
            EnsureZip();
            object mode = Enum.Parse(TMode, create ? "Create" : "Read");
            return Activator.CreateInstance(TArchive, new object[] { stream, mode });
        }

        static Stream CreateEntry(object archive, string name)
        {
            object entry = MCreateEntry.Invoke(archive, new object[] { name });
            return (Stream)MOpen.Invoke(entry, null);
        }

        static IEnumerable GetEntries(object archive)
        {
            return (IEnumerable)PEntries.GetValue(archive, null);
        }

        static string GetEntryName(object entry)
        {
            return (string)PFullName.GetValue(entry, null);
        }

        static Stream OpenEntry(object entry)
        {
            return (Stream)MOpen.Invoke(entry, null);
        }

        static void DisposeArchive(object archive)
        {
            IDisposable d = archive as IDisposable;
            if (d != null) d.Dispose();
        }

        static void CopyStream(Stream from, Stream to)
        {
            byte[] buf = new byte[81920];
            int n;
            while ((n = from.Read(buf, 0, buf.Length)) > 0) to.Write(buf, 0, n);
        }

        // ---------- экспорт ----------
        public static string ExportBackup(string archivePath)
        {
            string report;
            try
            {
                if (string.IsNullOrEmpty(archivePath)) throw new ArgumentException("Не указан путь к архиву.");
                string full = Path.GetFullPath(archivePath);
                string outDir = Path.GetDirectoryName(full);
                if (!string.IsNullOrEmpty(outDir) && !Directory.Exists(outDir)) Directory.CreateDirectory(outDir);

                int nPresets = 0, nWindows = 0, nEvents = 0, nHotkeys = 0, nSettings = 0;
                using (FileStream fs = new FileStream(full, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    object archive = OpenArchive(fs, true);
                    try
                    {
                        nPresets = AddFolder(archive, DataDirs[0], "presets");
                        nWindows = AddFolder(archive, DataDirs[1], "windows");
                        nEvents = AddFolder(archive, DataDirs[2], "events");
                        nHotkeys = AddFolder(archive, DataDirs[3], "hotkeys");
                        foreach (string file in DataFiles)
                        {
                            string path = Path.Combine(Tools.Root, file);
                            if (!File.Exists(path)) continue;
                            WriteEntryFile(archive, file, path);
                            nSettings++;
                        }
                        var manifest = new BackupManifest
                        {
                            version = ManifestVersion,
                            created = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                            presets = nPresets,
                            windows = nWindows,
                            events = nEvents,
                            hotkeys = nHotkeys,
                            settings = nSettings
                        };
                        string json = new JavaScriptSerializer().Serialize(manifest);
                        WriteEntryBytes(archive, ManifestFile, new UTF8Encoding(false).GetBytes(json));
                    }
                    finally { DisposeArchive(archive); }
                }
                int total = nPresets + nWindows + nEvents + nHotkeys + nSettings;
                report = "Экспорт данных… завершён: файлов " + total + ", архив " + full;
                Log.Write("backup export ok: " + report);
            }
            catch (Exception ex)
            {
                Log.Write("backup export error: " + ex);
                throw;
            }
            return report;
        }

        static int AddFolder(object archive, string dataDir, string prefix)
        {
            int count = 0;
            string root = Path.Combine(Tools.Root, dataDir);
            if (!Directory.Exists(root)) return 0;
            foreach (string file in Directory.GetFiles(root, "*", SearchOption.AllDirectories))
            {
                try
                {
                    string rel = file.Substring(root.Length)
                        .TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                    string name = prefix + "/" + rel.Replace('\\', '/');
                    WriteEntryFile(archive, name, file);
                    count++;
                }
                catch (Exception ex) { Log.Write("backup export skip " + file + ": " + ex.Message); }
            }
            return count;
        }

        static void WriteEntryFile(object archive, string name, string filePath)
        {
            using (Stream entry = CreateEntry(archive, name))
            using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                CopyStream(fs, entry);
        }

        static void WriteEntryBytes(object archive, string name, byte[] data)
        {
            using (Stream entry = CreateEntry(archive, name)) entry.Write(data, 0, data.Length);
        }

        // ---------- импорт ----------
        public static string ImportBackup(string archivePath)
        {
            int copied = 0, skipped = 0, renamed = 0;
            string report;
            try
            {
                if (string.IsNullOrEmpty(archivePath) || !File.Exists(archivePath))
                    throw new FileNotFoundException("Архив данных не найден.", archivePath);
                using (FileStream fs = new FileStream(archivePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    object archive = OpenArchive(fs, false);
                    try
                    {
                        // Сначала проверяем manifest — неизвестный архив не применяем.
                        BackupManifest man = ReadManifest(archive);
                        Log.Write("backup manifest: version=" + man.version + " presets=" + man.presets +
                                  " windows=" + man.windows + " events=" + man.events +
                                  " hotkeys=" + man.hotkeys + " settings=" + man.settings);

                        // Полный backup текущих данных ДО применения — рядом с корнем.
                        string backupDir = BackupExisting();
                        Log.Write("backup existing data: " + backupDir);

                        string rootFull = Path.GetFullPath(Tools.Root);
                        char sep = Path.DirectorySeparatorChar;
                        if (!rootFull.EndsWith(sep.ToString(), StringComparison.Ordinal)) rootFull += sep;

                        foreach (object entry in GetEntries(archive))
                        {
                            string name = GetEntryName(entry);
                            if (string.IsNullOrEmpty(name)) continue;
                            name = name.Replace('\\', '/');
                            if (string.Equals(name, ManifestFile, StringComparison.OrdinalIgnoreCase)) continue;
                            if (name.EndsWith("/", StringComparison.Ordinal)) continue;

                            string dest = Path.GetFullPath(Path.Combine(Tools.Root, name.Replace('/', sep)));
                            if (!dest.StartsWith(rootFull, StringComparison.OrdinalIgnoreCase))
                            {
                                skipped++;
                                Log.Write("backup import skipped (outside root): " + name);
                                continue;
                            }
                            string dir = Path.GetDirectoryName(dest);
                            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);

                            // existing wins: существующий файл НЕ перезаписывается,
                            // а получает суффикс " (копия N)". Никаких удалений нет.
                            string target = File.Exists(dest) ? MakeCopyName(dest) : dest;
                            if (!string.Equals(target, dest, StringComparison.Ordinal)) renamed++;
                            else copied++;
                            using (Stream src = OpenEntry(entry))
                            using (FileStream outFs = new FileStream(target, FileMode.CreateNew, FileAccess.Write))
                                CopyStream(src, outFs);
                        }
                    }
                    finally { DisposeArchive(archive); }
                }
                report = "Импорт данных… завершён: скопировано " + copied +
                         ", пропущено " + skipped + ", переименовано " + renamed + ".";
                Log.Write("backup import ok: " + report);
            }
            catch (Exception ex)
            {
                Log.Write("backup import error: " + ex);
                throw;
            }
            return report;
        }

        static BackupManifest ReadManifest(object archive)
        {
            foreach (object entry in GetEntries(archive))
            {
                string name = GetEntryName(entry);
                if (!string.Equals(name, ManifestFile, StringComparison.OrdinalIgnoreCase)) continue;
                string json;
                using (Stream s = OpenEntry(entry))
                using (StreamReader r = new StreamReader(s, Encoding.UTF8)) json = r.ReadToEnd();
                BackupManifest m = new JavaScriptSerializer().Deserialize<BackupManifest>(json);
                if (m == null || m.version != ManifestVersion)
                    throw new InvalidDataException("Неизвестная версия manifest.json в архиве.");
                return m;
            }
            throw new InvalidDataException("В архиве отсутствует manifest.json.");
        }

        static string MakeCopyName(string path)
        {
            string dir = Path.GetDirectoryName(path);
            string stem = Path.GetFileNameWithoutExtension(path);
            string ext = Path.GetExtension(path);
            for (int i = 1; ; i++)
            {
                string candidate = Path.Combine(dir, stem + CopyMark + i + ")" + ext);
                if (!File.Exists(candidate)) return candidate;
            }
        }

        // Копируем текущие данные в backup_yyyyMMdd_HHmmss рядом с корнем приложения.
        static string BackupExisting()
        {
            string root = Tools.Root.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            string parent = Path.GetDirectoryName(root);
            if (string.IsNullOrEmpty(parent)) parent = Tools.Root;
            string stamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            string backupDir = Path.Combine(parent, "backup_" + stamp);
            for (int i = 1; Directory.Exists(backupDir); i++)
                backupDir = Path.Combine(parent, "backup_" + stamp + "_" + i);
            Directory.CreateDirectory(backupDir);

            foreach (string d in DataDirs)
            {
                try { CopyDirForBackup(Path.Combine(Tools.Root, d), Path.Combine(backupDir, d)); }
                catch (Exception ex) { Log.Write("backup existing dir " + d + ": " + ex.Message); }
            }
            foreach (string f in DataFiles)
            {
                try
                {
                    string src = Path.Combine(Tools.Root, f);
                    if (File.Exists(src)) File.Copy(src, Path.Combine(backupDir, f), false);
                }
                catch (Exception ex) { Log.Write("backup existing file " + f + ": " + ex.Message); }
            }
            return backupDir;
        }

        static void CopyDirForBackup(string srcDir, string dstDir)
        {
            if (!Directory.Exists(srcDir)) return;
            if (!Directory.Exists(dstDir)) Directory.CreateDirectory(dstDir);
            foreach (string file in Directory.GetFiles(srcDir, "*", SearchOption.TopDirectoryOnly))
            {
                try { File.Copy(file, Path.Combine(dstDir, Path.GetFileName(file)), false); }
                catch (Exception ex) { Log.Write("backup existing copy " + file + ": " + ex.Message); }
            }
            foreach (string sub in Directory.GetDirectories(srcDir, "*", SearchOption.TopDirectoryOnly))
                CopyDirForBackup(sub, Path.Combine(dstDir, Path.GetFileName(sub)));
        }

        // Короткие псевдонимы для вызова из UI.
        public static string Export(string archivePath) { return ExportBackup(archivePath); }
        public static string Import(string archivePath) { return ImportBackup(archivePath); }
    }
}
