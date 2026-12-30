$ErrorActionPreference = 'Continue'
# Functional smoke test for BackupService in an isolated TEMP root (Task A).
# Derived from backup_func_test.ps1; adds explicit PASS/FAIL summary.
# Does not touch the working repository root. Pure ASCII.
$repo = Split-Path -Parent $PSScriptRoot
$bin = Join-Path $repo 'Desktop Schematics\bin\Desktop Schematics.exe'
$fail = 0
function Check([bool]$ok, [string]$name) {
  if ($ok) { Write-Output ('PASS ' + $name) }
  else { Write-Output ('FAIL ' + $name); $script:fail++ }
}

if (-not (Test-Path -LiteralPath $bin)) {
  Write-Output ('MISSING_BIN=' + $bin)
  Write-Output 'NOTE=run build_task12.ps1 first (post-build gate)'
  Check $false 'runtime.binExists'
  Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
  Write-Output ('FAIL=' + $fail)
  exit 1
}

$test = Join-Path $env:TEMP 'backup_func_test'
if (Test-Path -LiteralPath $test) { Remove-Item -LiteralPath $test -Recurse -Force }
New-Item -ItemType Directory -Path $test -Force | Out-Null
foreach ($d in @('userdata','events','hotkeys')) { New-Item -ItemType Directory -Path (Join-Path $test $d) -Force | Out-Null }
foreach ($d in @('userdata\schemes','userdata\icons_data\icons','userdata\windows_data\windows')) { New-Item -ItemType Directory -Path (Join-Path $test $d) -Force | Out-Null }
New-Item -ItemType File -Path (Join-Path $test 'MultiMonitorTool.exe') -Force | Out-Null
Set-Content -LiteralPath (Join-Path $test 'userdata\schemes\a.preset.json') -Value '{"name":"a"}' -Encoding ASCII
Set-Content -LiteralPath (Join-Path $test 'userdata\schemes\b.cfg') -Value 'cfg' -Encoding ASCII
Set-Content -LiteralPath (Join-Path $test 'events\rule.json') -Value '{}' -Encoding ASCII
Set-Content -LiteralPath (Join-Path $test 'hotkeys\keys.json') -Value '[]' -Encoding ASCII
Set-Content -LiteralPath (Join-Path $test 'userdata\windows_data\windows\lay.json') -Value '{}' -Encoding ASCII
Set-Content -LiteralPath (Join-Path $test 'app.settings.json') -Value '{}' -Encoding ASCII
Copy-Item -LiteralPath $bin -Destination (Join-Path $test 'Desktop Schematics.exe') -Force
Check $true 'runtime.isolatedRoot'

$src = Join-Path $test 'Probe.cs'
Set-Content -LiteralPath $src -Encoding ASCII -Value @'
using System;
using System.Reflection;
class Probe {
  static void Main(string[] args) {
    string p = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Desktop Schematics.exe");
    Assembly a = Assembly.LoadFrom(p);
    Type t = a.GetType("MonitorPresets.BackupService");
    string m = args[1] == "export" ? "ExportBackup" : "ImportBackup";
    MethodInfo mi = t.GetMethod(m, BindingFlags.Public | BindingFlags.Static, null, new Type[] { typeof(string) }, null);
    try {
      string r = (string)mi.Invoke(null, new object[] { args[0] });
      Console.WriteLine("RESULT=" + r);
    } catch (Exception ex) {
      Console.WriteLine("ERROR=" + ex.GetBaseException().Message);
      Environment.Exit(2);
    }
  }
}
'@
$fw = [System.Runtime.InteropServices.RuntimeEnvironment]::GetRuntimeDirectory().TrimEnd('\')
$csc = Join-Path $fw 'csc.exe'
$sysDll = Join-Path $fw 'System.dll'
$probeExe = Join-Path $test 'Probe.exe'
& $csc /nologo /target:exe /out:$probeExe /r:$sysDll $src 2>&1 | Out-Null
Check ($LASTEXITCODE -eq 0) 'runtime.probeCompiled'
if ($LASTEXITCODE -ne 0) {
  Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
  Write-Output ('FAIL=' + $fail)
  exit 1
}

$zip = Join-Path $test 'package.zip'
$out = & $probeExe $zip export 2>&1
Write-Output ('EXPORT_OUTPUT=' + ($out -join ' | '))
Check ($LASTEXITCODE -eq 0) 'runtime.exportExit'
Check (Test-Path -LiteralPath $zip) 'runtime.zipCreated'
if (-not (Test-Path -LiteralPath $zip)) {
  Write-Output ('RESULT=FAIL')
  Write-Output ('FAIL=' + $fail)
  exit 1
}

$out = & $probeExe $zip import 2>&1
Write-Output ('IMPORT_POPULATED_OUTPUT=' + ($out -join ' | '))
Check ($LASTEXITCODE -eq 0) 'runtime.importPopulatedExit'

$inner = Join-Path $test 'userdata\schemes'
$innerFiles = @(Get-ChildItem -LiteralPath $inner -File -ErrorAction SilentlyContinue | ForEach-Object { $_.Name } | Sort-Object)
Write-Output ('INNER_FILES=' + ($innerFiles -join ', '))
Check ($innerFiles -contains 'a.preset.json') 'runtime.originalsIntact'
$backups = @(Get-ChildItem -LiteralPath (Split-Path $test -Parent) -Directory -Filter 'backup_*' -ErrorAction SilentlyContinue)
Write-Output ('BACKUP_FOLDERS=' + $backups.Count)
Check ($backups.Count -ge 1) 'runtime.backupCreated'

foreach ($d in @('userdata','events','hotkeys')) {
  Remove-Item -LiteralPath (Join-Path $test $d) -Recurse -Force
  New-Item -ItemType Directory -Path (Join-Path $test $d) -Force | Out-Null
}
Remove-Item -LiteralPath (Join-Path $test 'app.settings.json') -Force -ErrorAction SilentlyContinue
$out = & $probeExe $zip import 2>&1
Write-Output ('IMPORT_EMPTY_OUTPUT=' + ($out -join ' | '))
Check ($LASTEXITCODE -eq 0) 'runtime.importEmptyExit'

Add-Type -AssemblyName System.IO.Compression.FileSystem
$za = [System.IO.Compression.ZipFile]::OpenRead($zip)
$entries = @($za.Entries | ForEach-Object { $_.FullName } | Sort-Object)
$za.Dispose()
Write-Output ('ZIP_ENTRIES=' + ($entries -join ', '))
Check ($entries -contains 'manifest.json') 'runtime.zipManifest'
Check (@($entries | Where-Object { $_ -like 'userdata/*' }).Count -ge 1) 'runtime.zipPresets'
Write-Output ('ARCHIVE_BYTES=' + (Get-Item -LiteralPath $zip).Length)

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
Write-Output ('FAIL=' + $fail)
exit $(if ($fail -eq 0) { 0 } else { 1 })
