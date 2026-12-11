# P1 reliability harness: launch-path guard and event history serialization.
# ASCII only.
$ErrorActionPreference = 'Stop'
$fail = 0

function Check([bool]$ok, [string]$name) {
  if ($ok) { Write-Output ('PASS ' + $name) }
  else { Write-Output ('FAIL ' + $name); $script:fail++ }
}

$root = Split-Path -Parent $PSScriptRoot
$app = Join-Path $root 'Desktop Schematics'
$windows = [System.IO.File]::ReadAllText((Join-Path $app 'Services.Windows.cs'), [System.Text.Encoding]::UTF8)
$appCode = [System.IO.File]::ReadAllText((Join-Path $app 'App.xaml.cs'), [System.Text.Encoding]::UTF8)

Check ($windows.Contains('static bool IsSafeLaunchPath(string path)')) 'launch.guardDefined'
Check ($windows.Contains('uri.IsUnc')) 'launch.rejectUnc'
Check ($windows.Contains('Uri.UriSchemeFile')) 'launch.rejectNonFileScheme'
Check ($windows.Contains('System.IO.Path.IsPathRooted(path)')) 'launch.requireRootedPath'
Check ($windows.Contains('System.IO.Path.GetFullPath(path)')) 'launch.normalizePath'
Check ($windows.Contains('System.IO.Path.GetExtension(full), ".exe"')) 'launch.exeOnly'
Check ($windows.Contains('File.Exists(full)')) 'launch.mustExist'
Check ($windows.Contains('if (!IsSafeLaunchPath(path))')) 'launch.guardUsed'
Check ($windows.Contains('Process.Start(path)')) 'launch.startStillPresent'

Check ($appCode.Contains('static readonly object EventHistorySync')) 'events.syncDefined'
Check ($appCode.Contains('lock (EventHistorySync)')) 'events.syncUsed'
$loadIdx = $appCode.IndexOf('EventStore.Load()')
$saveIdx = $appCode.IndexOf('EventStore.Save(data.rules, data.history)')
$lockIdx = $appCode.IndexOf('lock (EventHistorySync)')
Check ($lockIdx -ge 0 -and $lockIdx -lt $loadIdx -and $lockIdx -lt $saveIdx) 'events.loadSaveInsideLock'

$services = [System.IO.File]::ReadAllText((Join-Path $app 'Services.cs'), [System.Text.Encoding]::UTF8)
$capture = [System.IO.File]::ReadAllText((Join-Path $app 'Services.Capture.cs'), [System.Text.Encoding]::UTF8)
Check ($services.Contains('public static bool WaitUntil(WaitCondition condition, int timeoutMs, int intervalMs)')) 'delays.waitUntilDefined'
Check (([regex]::Matches($capture, [regex]::Escape('D.WaitUntil('))).Count -ge 5) 'delays.captureUsesWaitUntil'
Check (-not $capture.Contains('Thread.Sleep(250)')) 'delays.no250msSleep'
Check (-not $capture.Contains('Thread.Sleep(400)')) 'delays.no400msSleep'

Write-Output ('HARNESS_FAIL=' + $fail)
exit $fail
