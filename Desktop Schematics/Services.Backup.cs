using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;

namespace MonitorPresets
{
    // ======================== Backup package (.zip) ========================
    // Экспорт и импорт ВСЕХ пользовательских данных одним архивом:
    // manifest.json + userdata/ + events/ + hotkeys/ + корневые JSON и icon2.png.
    // Папки schemes/, icons_data/ и windows_data/ находятся внутри userdata/.
    //
    // Формат v2: в manifest добавлен словарь checksums — SHA-256 каждой записи
    // (ключ = имя записи с прямыми слешами). Перед применением архив проверяется
    // целиком: версия, дата, число записей, распакованный объём и контрольные суммы.
    //
    // Список <Reference> в csproj зафиксирован харнессами, поэтому штатный
    // System.IO.Compression.ZipArchive вызывается через рефлексию.
    public static class BackupService
    {
        const string ManifestFile = "manifest.json";
        const string ManifestVersion = "2";
        const string CopyMark = " (копия ";
        static readonly string[] DataDirs = { "userdata", "events", "hotkeys" };
        static readonly string[] DataFiles = {
            "app.settings.json", "app.events.json", "app.ui.settings.json",
            "app.undo.json", "presets.settings.json", "app.profiles.json", "icon2.png"
        };

        // Защита от zip-bomb и слишком كبيرого архива.
        const int MaxEntries = 10000;
        const long MaxUncompressedBytes = 268435456L; // 256 MiB
        const long MaxEntryBytes = 67108864L;         // 64 MiB на запись
        const int MaxBackupFolders = 3;               // ретенция backup_*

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
            public Dictionary<string, string> checksums { get; set; }
        }

        // Элемент плана отката: куда писали и откуда восстановить оригинал.
        class RollbackItem
        {
            public string dest;
            public string backup;
            public RollbackItem(string d, string b) { dest = d; backup = b; }
        }

        // ---------- тонкая оболочка над System.IO.Compression.ZipArchive ----------
        static Assembly ZipAsm;
        static Type TArchive, TMode, TEntry;
        static MethodInfo MCreateEntry, MOpen;
        static PropertyInfo PEntries, PFullName, PLength;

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
            PLength = TEntry.GetProperty("Length");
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

        static long GetEntryLength(object entry)
        {
            if (PLength == null) return 0L;
            object v = PLength.GetValue(entry, null);
            return v is long ? (long)v : 0L;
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

        // Копирование с жёстким лимитом: ZipArchive других реализаций может
        // сообщать маленький Length, но раскрываться в огромный поток.
        static int CopyStreamLimited(Stream from, Stream to, long limit, string name)
        {
            byte[] buf = new byte[81920];
            int n;
            long total = 0;
            while ((n = from.Read(buf, 0, buf.Length)) > 0)
            {
                total += n;
                if (total > limit)
                    throw new InvalidDataException("Запись архива превышает лимит объёма: " + name);
                to.Write(buf, 0, n);
            }
            return total > int.MaxValue ? int.MaxValue : (int)total;
        }

        // ---------- SHA-256 ----------
        static string ComputeChecksum(Stream s)
        {
            using (SHA256 sha = SHA256.Create()) return ToHex(sha.ComputeHash(s));
        }

        static string ToHex(byte[] data)
        {
            StringBuilder sb = new StringBuilder(data.Length * 2);
            foreach (byte b in data) sb.Append(b.ToString("x2", CultureInfo.InvariantCulture));
            return sb.ToString();
        }

        // ---------- экспорт ----------
        public static string ExportBackup(string archivePath)
        {
            return ExportBackup(archivePath, false);
        }

        public static string ExportBackup(string archivePath, bool overwrite)
        {
            string report;
            try
            {
                if (string.IsNullOrEmpty(archivePath)) throw new ArgumentException("Не указан путь к архиву.");
                string full = Path.GetFullPath(archivePath);
                string outDir = Path.GetDirectoryName(full);
                if (!string.IsNullOrEmpty(outDir) && !Directory.Exists(outDir)) Directory.CreateDirectory(outDir);

                // Существующий архив НЕ перезаписывается молча: только явное подтверждение.
                if (File.Exists(full))
                {
                    if (!overwrite) throw new IOException("Архив уже существует: " + full);
                    FileInfo old = new FileInfo(full);
                    old.Delete();
                }

                var checksums = new Dictionary<string, string>();
                int nPresets = 0, nWindows = 0, nEvents = 0, nHotkeys = 0, nSettings = 0;
                using (FileStream fs = new FileStream(full, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    object archive = OpenArchive(fs, true);
                    try
                    {
                        nPresets = AddFolder(archive, DataDirs[0], "userdata", checksums);
                        nEvents = AddFolder(archive, DataDirs[1], "events", checksums);
                        nHotkeys = AddFolder(archive, DataDirs[2], "hotkeys", checksums);
                        nWindows = CountFiles(Path.Combine(Tools.Root, "userdata", "windows_data"));
                        foreach (string file in DataFiles)
                        {
                            string path = Path.Combine(Tools.Root, file);
                            if (!File.Exists(path)) continue;
                            WriteEntryFile(archive, file, path, checksums);
                            nSettings++;
                        }
                        var manifest = new BackupManifest
                        {
                            version = ManifestVersion,
                            created = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
                            presets = nPresets,
                            windows = nWindows,
                            events = nEvents,
                            hotkeys = nHotkeys,
                            settings = nSettings,
                            checksums = checksums
                        };
                        string json = new JavaScriptSerializer().Serialize(manifest);
                        WriteEntryBytes(archive, ManifestFile, new UTF8Encoding(false).GetBytes(json), null);
                    }
                    finally { DisposeArchive(archive); }
                }
                PruneBackupFolders();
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

        static int CountFiles(string dir)
        {
            try
            {
                if (!Directory.Exists(dir)) return 0;
                int count = 0;
                foreach (string file in Directory.EnumerateFiles(dir, "*", SearchOption.AllDirectories)) count++;
                return count;
            }
            catch { return 0; }
        }

        static int AddFolder(object archive, string dataDir, string prefix, Dictionary<string, string> checksums)
        {
            int count = 0;
            string root = Path.Combine(Tools.Root, dataDir);
            if (!Directory.Exists(root)) return 0;
            foreach (string file in Directory.EnumerateFiles(root, "*", SearchOption.AllDirectories))
            {
                try
                {
                    string rel = file.Substring(root.Length)
                        .TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                    string name = prefix + "/" + rel.Replace('\\', '/');
                    WriteEntryFile(archive, name, file, checksums);
                    count++;
                }
                catch (Exception ex) { Log.Write("backup export skip " + file + ": " + ex.Message); }
            }
            return count;
        }

        static void WriteEntryFile(object archive, string name, string filePath, Dictionary<string, string> checksums)
        {
            string sum;
            using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                sum = ComputeChecksum(fs);
            if (checksums != null) checksums[name] = sum;
            using (Stream entry = CreateEntry(archive, name))
            using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                CopyStream(fs, entry);
        }

        static void WriteEntryBytes(object archive, string name, byte[] data, Dictionary<string, string> checksums)
        {
            if (checksums != null)
            {
                using (MemoryStream ms = new MemoryStream(data)) checksums[name] = ComputeChecksum(ms);
            }
            using (Stream entry = CreateEntry(archive, name)) entry.Write(data, 0, data.Length);
        }

        // ---------- проверка архива до применения ----------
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
                if (m == null) throw new InvalidDataException("Не удалось прочитать manifest.json.");
                return m;
            }
            throw new InvalidDataException("В архиве отсутствует manifest.json.");
        }

        static void ValidateArchive(object archive, BackupManifest man)
        {
            // Поддерживается только текущий формат v2.
            string v = man.version;
            if (v != "2")
                throw new InvalidDataException("Неизвестная версия manifest.json в архиве.");

            // created: строгий формат и разумные границы (защита от подмены даты).
            DateTime created;
            if (!DateTime.TryParseExact(man.created, "yyyy-MM-dd HH:mm:ss",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out created))
                throw new InvalidDataException("Некорректное поле created в manifest.json.");
            if (created.Year < 2000 || created > DateTime.Now.AddDays(1))
                throw new InvalidDataException("Дата created вне допустимого диапазона.");

            if (man.presets < 0 || man.windows < 0 || man.events < 0 ||
                man.hotkeys < 0 || man.settings < 0)
                throw new InvalidDataException("Некорректные счётчики в manifest.json.");

            bool verify = true;
            if (man.checksums == null)
                throw new InvalidDataException("В архиве v2 отсутствует раздел checksums.");
            Dictionary<string, string> sums = man.checksums;

            int count = 0;
            long total = 0;
            foreach (object entry in GetEntries(archive))
            {
                string name = GetEntryName(entry);
                if (string.IsNullOrEmpty(name)) continue;
                name = name.Replace('\\', '/');
                if (string.Equals(name, ManifestFile, StringComparison.OrdinalIgnoreCase)) continue;
                if (name.EndsWith("/", StringComparison.Ordinal)) continue;

                count++;
                if (count > MaxEntries)
                    throw new InvalidDataException("Слишком много записей в архиве.");
                long len = GetEntryLength(entry);
                if (len > MaxEntryBytes)
                    throw new InvalidDataException("Слишком большая запись в архиве: " + name);
                total += len;
                if (total > MaxUncompressedBytes)
                    throw new InvalidDataException("Слишком большой распакованный объём архива.");

                if (verify)
                {
                    string expected;
                    if (!sums.TryGetValue(name, out expected) || string.IsNullOrEmpty(expected))
                        throw new InvalidDataException("Отсутствует контрольная сумма для записи: " + name);
                    string actual;
                    using (Stream s = OpenEntry(entry)) actual = ComputeChecksum(s);
                    if (!string.Equals(actual, expected, StringComparison.OrdinalIgnoreCase))
                        throw new InvalidDataException("Контрольная сумма не совпадает для записи: " + name);
                }
            }
        }

        // ---------- импорт ----------
        public static string ImportBackup(string archivePath)
        {
            return ImportBackup(archivePath, false);
        }

        public static string ImportBackup(string archivePath, bool replaceSettings)
        {
            int copied = 0, skipped = 0, renamed = 0, replaced = 0;
            string report;
            bool committed = false;
            string backupDir = null;
            var rollbackItems = new List<RollbackItem>();
            var createdDirs = new List<string>();
            try
            {
                if (string.IsNullOrEmpty(archivePath) || !File.Exists(archivePath))
                    throw new FileNotFoundException("Архив данных не найден.", archivePath);
                using (FileStream fs = new FileStream(archivePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    object archive = OpenArchive(fs, false);
                    try
                    {
                        // Сначала проверяем manifest и весь архив — неизвестный/битый
                        // архив не применяется и не создаёт backup_*.
                        BackupManifest man = ReadManifest(archive);
                        ValidateArchive(archive, man);
                        Log.Write("backup manifest: version=" + man.version + " presets=" + man.presets +
                                  " windows=" + man.windows + " events=" + man.events +
                                  " hotkeys=" + man.hotkeys + " settings=" + man.settings);

                        // Полный backup текущих данных ДО применения — рядом с корнем.
                        backupDir = BackupExisting();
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
                            if (!IsUnderRoot(dest, rootFull))
                            {
                                skipped++;
                                Log.Write("backup import skipped (outside root or reparse point): " + name);
                                continue;
                            }
                            string dir = Path.GetDirectoryName(dest);
                            if (!Directory.Exists(dir))
                            {
                                Directory.CreateDirectory(dir);
                                createdDirs.Add(dir);
                            }

                            // existing wins: существующий файл НЕ перезаписывается,
                            // а получает суффикс " (копия N)". Никаких удалений нет.
                            // В режиме replaceSettings файлы заменяются атомарно.
                            string tmp = dest + ".v2tmp" + Guid.NewGuid().ToString("N");
                            try
                            {
                                using (Stream src = OpenEntry(entry))
                                using (FileStream outFs = new FileStream(tmp, FileMode.CreateNew,
                                            FileAccess.Write, FileShare.None))
                                    CopyStreamLimited(src, outFs, MaxEntryBytes, name);

                                if (File.Exists(dest) && replaceSettings)
                                {
                                    string bak = EnsureBackedUp(backupDir, name, dest);
                                    ReplaceAtomic(tmp, dest);
                                    rollbackItems.Add(new RollbackItem(dest, bak));
                                    replaced++;
                                }
                                else
                                {
                                    string target = File.Exists(dest) ? MakeCopyName(dest) : dest;
                                    File.Move(tmp, target);
                                    rollbackItems.Add(new RollbackItem(target, null));
                                    if (!string.Equals(target, dest, StringComparison.Ordinal)) renamed++;
                                    else copied++;
                                }
                            }
                            catch
                            {
                                FileInfo leftover = new FileInfo(tmp);
                                if (leftover.Exists) leftover.Delete();
                                throw;
                            }
                        }
                    }
                    finally { DisposeArchive(archive); }
                }

                PruneBackupFolders();
                if (replaceSettings) ReloadSettingsAndManagers();
                committed = true;

                report = "Импорт данных… завершён: скопировано " + copied +
                         ", заменено " + replaced + ", пропущено " + skipped +
                         ", переименовано " + renamed + ".";
                Log.Write("backup import ok: " + report);
            }
            catch (Exception ex)
            {
                // Откат при ЛЮБОМ исключении в цикле импорта: созданные файлы
                // удаляются, заменённые — восстанавливаются из backup_*.
                if (!committed)
                {
                    Rollback(rollbackItems, createdDirs);
                    Log.Write("backup import rolled back: " + ex.Message);
                }
                Log.Write("backup import error: " + ex);
                throw;
            }
            return report;
        }

        // Путь считается безопасным только если он находится под root и ни один
        // компонент пути (включая конечный файл) не является reparse point/junction.
        static bool IsUnderRoot(string dest, string rootFull)
        {
            if (string.IsNullOrEmpty(dest) || string.IsNullOrEmpty(rootFull)) return false;
            if (!dest.StartsWith(rootFull, StringComparison.OrdinalIgnoreCase)) return false;
            if (dest.Length <= rootFull.Length) return false;
            if (HasReparsePointInPath(dest, rootFull))
            {
                Log.Write("backup import reparse point: " + dest);
                return false;
            }
            return true;
        }

        static bool HasReparsePointInPath(string dest, string rootFull)
        {
            try
            {
                string root = rootFull.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                char[] seps = new char[] { Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar };
                string rel = dest.Substring(root.Length).TrimStart(seps);
                string cur = root;
                if (IsReparsePoint(cur)) return true;
                string[] parts = rel.Split(seps, StringSplitOptions.RemoveEmptyEntries);
                for (int i = 0; i < parts.Length; i++)
                {
                    cur = Path.Combine(cur, parts[i]);
                    if (!File.Exists(cur) && !Directory.Exists(cur)) break;
                    if (IsReparsePoint(cur)) return true;
                }
            }
            catch { return true; } // при сомнении — пропускаем запись
            return false;
        }

        static bool IsReparsePoint(string path)
        {
            FileAttributes a = File.GetAttributes(path);
            return (a & FileAttributes.ReparsePoint) != 0;
        }

        static string EnsureBackedUp(string backupDir, string name, string dest)
        {
            string rel = name.Replace('/', Path.DirectorySeparatorChar);
            string bak = Path.Combine(backupDir, rel);
            if (!File.Exists(bak) && File.Exists(dest))
            {
                string d = Path.GetDirectoryName(bak);
                if (!Directory.Exists(d)) Directory.CreateDirectory(d);
                File.Copy(dest, bak, false);
            }
            return File.Exists(bak) ? bak : null;
        }

        static void ReplaceAtomic(string temp, string dest)
        {
            if (File.Exists(dest)) File.Replace(temp, dest, null);
            else File.Move(temp, dest);
        }

        static void ReloadSettingsAndManagers()
        {
            // Интерфейс от потока B: эти методы сбрасывают кэш загруженных JSON.
            AppSettings.ResetCache();
            AppUiSettings.ResetCache();
            HotkeyManager.Reload();
            EventManager.Reload();
        }

        static void Rollback(List<RollbackItem> items, List<string> createdDirs)
        {
            for (int i = items.Count - 1; i >= 0; i--)
            {
                RollbackItem it = items[i];
                try
                {
                    if (!string.IsNullOrEmpty(it.backup) && File.Exists(it.backup))
                        File.Copy(it.backup, it.dest, true);
                    else
                    {
                        FileInfo fi = new FileInfo(it.dest);
                        if (fi.Exists) fi.Delete();
                    }
                }
                catch (Exception ex) { Log.Write("backup rollback file " + it.dest + ": " + ex.Message); }
            }
            for (int i = createdDirs.Count - 1; i >= 0; i--)
            {
                try
                {
                    DirectoryInfo di = new DirectoryInfo(createdDirs[i]);
                    if (di.Exists) di.Delete(false);
                }
                catch (Exception ex) { Log.Write("backup rollback dir " + createdDirs[i] + ": " + ex.Message); }
            }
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

        // Держим только последние MaxBackupFolders папок backup_* рядом с корнем.
        static void PruneBackupFolders()
        {
            try
            {
                string root = Tools.Root.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                string parent = Path.GetDirectoryName(root);
                if (string.IsNullOrEmpty(parent)) return;
                var dirs = new List<DirectoryInfo>();
                foreach (DirectoryInfo di in new DirectoryInfo(parent).GetDirectories("backup_*"))
                {
                    if (Regex.IsMatch(di.Name, @"^backup_\d{8}_\d{6}(_\d+)?$")) dirs.Add(di);
                }
                dirs.Sort(delegate(DirectoryInfo a, DirectoryInfo b)
                {
                    return string.CompareOrdinal(b.Name, a.Name);
                });
                for (int i = MaxBackupFolders; i < dirs.Count; i++)
                {
                    try
                    {
                        dirs[i].Delete(true);
                        Log.Write("backup prune: " + dirs[i].Name);
                    }
                    catch (Exception ex) { Log.Write("backup prune error: " + ex.Message); }
                }
            }
            catch (Exception ex) { Log.Write("backup prune error: " + ex.Message); }
        }

        // Короткие псевдонимы для вызова из UI.
        public static string Export(string archivePath) { return ExportBackup(archivePath); }
        public static string Import(string archivePath) { return ImportBackup(archivePath); }
    }
}
