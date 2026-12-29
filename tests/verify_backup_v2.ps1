$ErrorActionPreference = 'Stop'
# Backup format v2 verification harness (RED -> GREEN).
# Pure ASCII source; every Russian string is produced by U() only.
# No Format-Table. Exit code mirrors the number of failed checks.
$fail = 0

function U([int[]]$codes) {
  $sb = New-Object System.Text.StringBuilder
  foreach ($c in $codes) { [void]$sb.Append([char]$c) }
  return $sb.ToString()
}
function Check([bool]$ok, [string]$name) {
  if ($ok) { Write-Output ('PASS ' + $name) }
  else { Write-Output ('FAIL ' + $name); $script:fail++ }
}
function ReadText([string]$path) {
  return [System.IO.File]::ReadAllText($path, [System.Text.Encoding]::UTF8)
}
function Finalize {
  Write-Output ('BACKUP_V2_FAIL=' + $fail)
  exit $(if ($fail -eq 0) { 0 } else { 1 })
}

$here = $PSScriptRoot
if (-not $here) { $here = Split-Path -Parent $MyInvocation.MyCommand.Path }
$root = Split-Path -Parent $here
$dir = Join-Path $root 'Desktop Schematics'
$svcPath = Join-Path $dir 'Services.Backup.cs'
$mwPath = Join-Path $dir 'MainWindow.Backup.cs'
$binPath = Join-Path $dir 'bin\Desktop Schematics.exe'
$copyMark = U(@(32,40,1082,1086,1087,1080,1103,32))

Check (Test-Path -LiteralPath $svcPath) 'source.service.exists'
Check (Test-Path -LiteralPath $mwPath) 'source.window.exists'

if (-not (Test-Path -LiteralPath $svcPath)) { Finalize }
$svc = ReadText $svcPath
$mw = ReadText $mwPath

# ---------- 1. Manifest version 2 + checksums (v1 rejected) ----------
Check ($svc.Contains('const string ManifestVersion = "2";')) 'manifest.version2'
Check ($svc.Contains('class BackupManifest')) 'manifest.dto'
Check ($svc.Contains('Dictionary<string, string> checksums')) 'manifest.checksumsField'
Check ($svc.Contains('SHA256.Create()')) 'manifest.sha256'
Check ($svc.Contains('ComputeHash')) 'manifest.computeHash'
Check ($svc.Contains('ToHex')) 'manifest.hex'
Check ($svc.Contains('checksums[')) 'manifest.checksumsWritten'
Check ($svc.Contains('TryParseExact')) 'manifest.createdParsed'
Check ($svc.Contains('InvalidDataException')) 'manifest.invalidData'
Check ($svc.Contains('v != "2"') -and -not $svc.Contains('"1"')) 'manifest.v1Rejected'
Check (-not $svc.Contains('"app.voice.json"')) 'dataFiles.noVoiceFile'

# ---------- 2. Limits + checksum verification on import ----------
Check ($svc.Contains('MaxEntries')) 'limits.entries'
Check ($svc.Contains('MaxUncompressedBytes')) 'limits.uncompressed'
Check ($svc.Contains('MaxEntryBytes')) 'limits.perEntry'
Check ($svc.Contains('GetProperty("Length")')) 'limits.entryLength'
Check ($svc.Contains('CopyStreamLimited')) 'limits.copyGuard'
Check ($svc.Contains('ValidateArchive')) 'limits.validateArchive'

# ---------- 3. Rollback + retention + no direct deletions ----------
Check ($svc.Contains('BackupExisting()')) 'rollback.backupBeforeImport'
Check ($svc.Contains('Rollback(')) 'rollback.method'
Check ($svc.Contains('committed')) 'rollback.committedFlag'
Check ($svc.Contains('FileInfo(')) 'rollback.fileInfoDelete'
Check ($svc.Contains('DirectoryInfo(')) 'rollback.dirInfoDelete'
Check ($svc.Contains('File.Copy(')) 'rollback.restoreCopy'
Check (-not $svc.Contains('File.Delete(')) 'rollback.noFileDelete'
Check (-not $svc.Contains('Directory.Delete(')) 'rollback.noDirectoryDelete'
Check ($svc.Contains('PruneBackupFolders')) 'retention.prune'
Check ($svc.Contains('MaxBackupFolders = 3')) 'retention.keep3'
Check ($svc.Contains('GetDirectories("backup_*")')) 'retention.backupFolders'

# ---------- 4. Collision policy + FileMode.CreateNew ----------
Check ($svc.Contains('const string CopyMark = "' + $copyMark + '";')) 'collision.copyMark'
Check ($svc.Contains('MakeCopyName')) 'collision.makeCopyName'
Check ($svc.Contains('File.Exists(dest) ? MakeCopyName(dest) : dest')) 'collision.existingWins'
Check ($svc.Contains('FileMode.CreateNew')) 'export.createNew'
Check ($mw.Contains('File.Exists(dlg.FileName)')) 'export.confirmExists'
Check (([regex]::Matches($mw, 'MessageBoxButton.YesNo')).Count -ge 2) 'export.confirmDialog'

# ---------- 5. Replace-settings mode + cache reset + manager reload ----------
Check ($svc.Contains('ImportBackup(string archivePath, bool replaceSettings)')) 'replace.overload'
Check ($svc.Contains('replaceSettings')) 'replace.flag'
Check ($svc.Contains('ReplaceAtomic')) 'replace.atomicMethod'
Check ($svc.Contains('File.Replace(')) 'replace.fileReplace'
Check ($svc.Contains('AppSettings.ResetCache();')) 'cache.appSettingsReset'
Check ($svc.Contains('AppUiSettings.ResetCache();')) 'cache.appUiSettingsReset'
Check ($svc.Contains('HotkeyManager.Reload();')) 'cache.hotkeysReload'
Check ($svc.Contains('EventManager.Reload();')) 'cache.eventsReload'
Check ($mw.Contains('RefreshHotkeys();')) 'ui.hotkeysRefreshed'
Check ($mw.Contains('RefreshEvents();')) 'ui.eventsRefreshed'

# ---------- 6. Reparse-point resistant path check ----------
Check ($svc.Contains('IsUnderRoot')) 'path.isUnderRoot'
Check ($svc.Contains('HasReparsePointInPath')) 'path.reparseWalk'
Check ($svc.Contains('FileAttributes.ReparsePoint')) 'path.reparseFlag'
Check ($svc.Contains('StartsWith(')) 'path.startsWith'

# ---------- 7. Functional checks against the built binary ----------
if (Test-Path -LiteralPath $binPath) {
  $fw = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319'
  $tmpBase = Join-Path $env:TEMP 'ds_backup_v2_verify'
  if (Test-Path -LiteralPath $tmpBase) { Remove-Item -LiteralPath $tmpBase -Recurse -Force }
  New-Item -ItemType Directory -Path $tmpBase -Force | Out-Null

  $probeSrc = Join-Path $tmpBase 'Probe.cs'
  Set-Content -LiteralPath $probeSrc -Encoding ASCII -Value @'
using System;
using System.Reflection;
class Probe {
  static void Main(string[] args) {
    string p = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Desktop Schematics.exe");
    Assembly a = Assembly.LoadFrom(p);
    Type t = a.GetType("MonitorPresets.BackupService");
    string mode = args[0];
    try {
      if (mode == "cache") {
        Type st = a.GetType("MonitorPresets.AppSettings");
        PropertyInfo th = st.GetProperty("Theme");
        string before = (string)th.GetValue(null, null);
        MethodInfo mi = t.GetMethod("ImportBackup", new Type[] { typeof(string), typeof(bool) });
        mi.Invoke(null, new object[] { args[1], true });
        string after = (string)th.GetValue(null, null);
        Console.WriteLine("CACHE=" + before + "|" + after);
        return;
      }
      string m = mode == "export" ? "ExportBackup" : "ImportBackup";
      MethodInfo mv = t.GetMethod(m, new Type[] { typeof(string), typeof(bool) });
      string r = (string)mv.Invoke(null, new object[] { args[1], bool.Parse(args[2]) });
      Console.WriteLine("RESULT=" + r);
    } catch (Exception ex) {
      Console.WriteLine("ERROR=" + ex.GetBaseException().Message);
      Environment.Exit(2);
    }
  }
}
'@
  $probeExe = Join-Path $tmpBase 'Probe.exe'
  & "$fw\csc.exe" /nologo /target:exe /out:$probeExe /r:"$fw\System.dll" $probeSrc | Out-Null
  if ($LASTEXITCODE -eq 0) {
    function NewRoot([string]$name) {
      $r = Join-Path $tmpBase $name
      New-Item -ItemType Directory -Path $r -Force | Out-Null
      foreach ($d in @('events', 'hotkeys')) {
        New-Item -ItemType Directory -Path (Join-Path $r $d) -Force | Out-Null
      }
      foreach ($d in @('userdata\schemes', 'userdata\screenshots', 'userdata\icons_data\icons', 'userdata\icons_data\icons_screenshots', 'userdata\windows_data\windows', 'userdata\windows_data\windows_screenshots')) {
        New-Item -ItemType Directory -Path (Join-Path $r $d) -Force | Out-Null
      }
      Copy-Item -LiteralPath $binPath -Destination (Join-Path $r 'Desktop Schematics.exe') -Force
      Copy-Item -LiteralPath $probeExe -Destination (Join-Path $r 'Probe.exe') -Force
      return $r
    }
    function FileHash([string]$path) {
      $sha = [System.Security.Cryptography.SHA256]::Create()
      $s = [System.IO.File]::OpenRead($path)
      $h = [BitConverter]::ToString($sha.ComputeHash($s)).Replace('-', '').ToLowerInvariant()
      $s.Close()
      return $h
    }

    $rootA = NewRoot 'rootA'
    Set-Content -LiteralPath (Join-Path $rootA 'userdata\schemes\a.json') -Value '{"name":"a"}' -Encoding ASCII
    Set-Content -LiteralPath (Join-Path $rootA 'app.settings.json') -Value '{"theme":"dark"}' -Encoding ASCII
    $zip = Join-Path $tmpBase 'package.zip'
    & (Join-Path $rootA 'Probe.exe') export $zip false | Out-Null
    Check ($LASTEXITCODE -eq 0) 'func.export.exit'
    Check (Test-Path -LiteralPath $zip) 'func.export.zipExists'

    if (Test-Path -LiteralPath $zip) {
      Add-Type -AssemblyName System.IO.Compression.FileSystem
      $za = [System.IO.Compression.ZipFile]::OpenRead($zip)
      $manEntry = $za.GetEntry('manifest.json')
      $r = New-Object System.IO.StreamReader($manEntry.Open())
      $json = $r.ReadToEnd()
      $r.Close()
      $man = $json | ConvertFrom-Json
      Check ($man.version -eq '2') 'func.manifest.version2'
      Check ($null -ne $man.checksums) 'func.manifest.checksums'

      $bad = 0
      foreach ($e in $za.Entries) {
        if ($e.FullName -eq 'manifest.json') { continue }
        $s = $e.Open()
        $sha = [System.Security.Cryptography.SHA256]::Create()
        $h = [BitConverter]::ToString($sha.ComputeHash($s)).Replace('-', '').ToLowerInvariant()
        $s.Close()
        $p = $man.checksums.PSObject.Properties[$e.FullName]
        $expected = if ($null -eq $p) { '' } else { [string]$p.Value }
        if ($expected -ne $h) { $bad++ }
      }
      Check ($bad -eq 0) 'func.checksum.match'
      $za.Dispose()

      # --- rollback: corrupted entry must fail and leave existing data intact ---
      $extract = Join-Path $tmpBase 'extract'
      [System.IO.Compression.ZipFile]::ExtractToDirectory($zip, $extract)
      Set-Content -LiteralPath (Join-Path $extract 'userdata\schemes\a.json') -Value '{"name":"CORRUPT"}' -Encoding ASCII
      $badZip = Join-Path $tmpBase 'corrupt.zip'
      $zb = [System.IO.Compression.ZipFile]::Open($badZip, [System.IO.Compression.ZipArchiveMode]::Create)
      foreach ($f in (Get-ChildItem -LiteralPath $extract -Recurse -File)) {
        $rel = $f.FullName.Substring($extract.Length).TrimStart([char]'\', [char]'/').Replace([char]'\', [char]'/')
        $e = $zb.CreateEntry($rel)
        $st = $e.Open()
        $bytes = [System.IO.File]::ReadAllBytes($f.FullName)
        $st.Write($bytes, 0, $bytes.Length)
        $st.Close()
      }
      $zb.Dispose()

      $rootB = NewRoot 'rootB'
      $seedB = '{"name":"ORIG"}'
      Set-Content -LiteralPath (Join-Path $rootB 'userdata\schemes\a.json') -Value $seedB -Encoding ASCII
      $beforeB = FileHash (Join-Path $rootB 'userdata\schemes\a.json')
      & (Join-Path $rootB 'Probe.exe') import $badZip false | Out-Null
      Check ($LASTEXITCODE -ne 0) 'func.rollback.corruptRejected'
      Check ((FileHash (Join-Path $rootB 'userdata\schemes\a.json')) -eq $beforeB) 'func.rollback.dataIntact'

      # --- collision: existing file wins, a copy is created ---
      $rootC = NewRoot 'rootC'
      Set-Content -LiteralPath (Join-Path $rootC 'userdata\schemes\a.json') -Value $seedB -Encoding ASCII
      & (Join-Path $rootC 'Probe.exe') import $zip false | Out-Null
      Check ($LASTEXITCODE -eq 0) 'func.collision.importExit'
      Check ((FileHash (Join-Path $rootC 'userdata\schemes\a.json')) -eq $beforeB) 'func.collision.originalIntact'
      $copyName = 'a' + $copyMark + '1).json'
      Check (Test-Path -LiteralPath (Join-Path $rootC ('userdata\schemes\' + $copyName))) 'func.collision.copyCreated'

      # --- v1 archive is rejected ---
      $v1Dir = Join-Path $tmpBase 'v1'
      [System.IO.Compression.ZipFile]::ExtractToDirectory($zip, $v1Dir)
      $m1 = (Get-Content -LiteralPath (Join-Path $v1Dir 'manifest.json') -Raw | ConvertFrom-Json)
      $m1 | Add-Member -MemberType NoteProperty -Name version -Value '1' -Force
      $m1 | ConvertTo-Json -Compress | Set-Content -LiteralPath (Join-Path $v1Dir 'manifest.json') -Encoding ASCII
      $v1Zip = Join-Path $tmpBase 'v1.zip'
      $zv = [System.IO.Compression.ZipFile]::Open($v1Zip, [System.IO.Compression.ZipArchiveMode]::Create)
      foreach ($f in (Get-ChildItem -LiteralPath $v1Dir -Recurse -File)) {
        $rel = $f.FullName.Substring($v1Dir.Length).TrimStart([char]'\', [char]'/').Replace([char]'\', [char]'/')
        $e = $zv.CreateEntry($rel)
        $st = $e.Open()
        $bytes = [System.IO.File]::ReadAllBytes($f.FullName)
        $st.Write($bytes, 0, $bytes.Length)
        $st.Close()
      }
      $zv.Dispose()
      $rootD = NewRoot 'rootD'
      & (Join-Path $rootD 'Probe.exe') import $v1Zip false | Out-Null
      Check ($LASTEXITCODE -ne 0) 'func.v1.rejected'
      Check (-not (Test-Path -LiteralPath (Join-Path $rootD 'userdata\schemes\a.json'))) 'func.v1.notImported'

      # --- replace settings resets caches ---
      $rootE = NewRoot 'rootE'
      Set-Content -LiteralPath (Join-Path $rootE 'app.settings.json') -Value '{"theme":"light"}' -Encoding ASCII
      $lightZip = Join-Path $tmpBase 'light.zip'
      & (Join-Path $rootE 'Probe.exe') export $lightZip false | Out-Null
      $rootF = NewRoot 'rootF'
      Set-Content -LiteralPath (Join-Path $rootF 'app.settings.json') -Value '{"theme":"dark"}' -Encoding ASCII
      $cacheOut = & (Join-Path $rootF 'Probe.exe') cache $lightZip 2>&1
      $cacheLine = ($cacheOut | Where-Object { $_ -like 'CACHE=*' } | Select-Object -First 1)
      Check ($LASTEXITCODE -eq 0) 'func.cache.importExit'
      Check ($cacheLine -eq 'CACHE=dark|light') 'func.cache.resetEffective'
    }
  }
  else {
    Check $false 'func.probe.compiled'
  }
}
else {
  Write-Output ('SKIP functional: no built exe at ' + $binPath)
}

Finalize
