$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
# RED/GREEN harness: EventManager is a live dispatcher (timer, WM window, states, delay).
# Pure ASCII: Russian keys are assembled from Unicode code points by U().
$root = (Join-Path $repo 'Desktop Schematics')
$fail = 0
function Check([bool]$ok, [string]$name) {
    if ($ok) { Write-Output ('PASS ' + $name) }
    else { Write-Output ('FAIL ' + $name); $script:fail++ }
}
$appfile = Join-Path $root 'App.xaml.cs'
$mgrfile = Join-Path $root 'Events.cs'
$appcode = ''
$mgr = ''
if (Test-Path -LiteralPath $appfile) { $appcode = Get-Content -LiteralPath $appfile -Raw -Encoding UTF8 }
if (Test-Path -LiteralPath $mgrfile) { $mgr = Get-Content -LiteralPath $mgrfile -Raw -Encoding UTF8 }

# Framework that must remain
Check ([regex]::IsMatch($appcode, 'bool ApplyBinding\(')) 'mgr.sharedApply'
Check ([regex]::IsMatch($mgr, 'class EventManager')) 'mgr.class'
Check ([regex]::IsMatch($mgr, 'public static void Init\(')) 'mgr.initKept'
Check ([regex]::IsMatch($mgr, 'SetApplying\(')) 'mgr.suppressionKept'

# Live manager: timer + message-only window + WM notifications
Check ($mgr.Contains('using System.Windows.Threading;')) 'mgr.usingThreading'
Check ($mgr.Contains('using System.Windows.Interop;')) 'mgr.usingInterop'
Check ($mgr.Contains('DispatcherTimer')) 'mgr.dispatcherTimer'
Check ($mgr.Contains('TimeSpan.FromSeconds(1)')) 'mgr.interval1s'
Check ($mgr.Contains('HwndSource')) 'mgr.hwndSource'
Check ($mgr.Contains('DesktopSchematicsEvents')) 'mgr.hiddenWindow'
Check ($mgr.Contains('AddHook(WndProc)')) 'mgr.wndProcHook'
Check ($mgr.Contains('0x007E')) 'mgr.wmDisplayChange'
Check ($mgr.Contains('0x0219')) 'mgr.wmDeviceChange'

# State tracking, transitions, delay and detector calls
Check ($mgr.Contains('lastState')) 'mgr.lastState'
Check ($mgr.Contains('pending')) 'mgr.pending'
Check ($mgr.Contains('heavyDirty')) 'mgr.heavyDirty'
Check ($mgr.Contains('EventTriggers.IsTrue(b)')) 'mgr.isTrue'
Check ($mgr.Contains('AddSeconds(b.delay)')) 'mgr.delayApplied'
Check ($mgr.Contains('if (applying) return;')) 'mgr.fireGuard'
Check ($mgr.Contains('applying = value;')) 'mgr.setApplying'

# Lifecycle
Check ([regex]::IsMatch($mgr, 'public static void Reload\(')) 'mgr.reloadKept'
Check ($mgr.Contains('lastState.Clear()')) 'mgr.reloadClearsLastState'
Check ($mgr.Contains('pending.Clear()')) 'mgr.reloadClearsPending'
Check ([regex]::IsMatch($mgr, 'public static void Dispose\(')) 'mgr.disposeKept'
Check ($mgr.Contains('timer.Stop()')) 'mgr.disposeTimerStop'
Check ($mgr.Contains('notifyWindow.Dispose()')) 'mgr.disposeWindow'

# Unknown-preset message lives in App.xaml.cs (ApplyBinding), not in the manager
Check ([regex]::IsMatch($appcode, 'Scheme not found')) 'mgr.unknownPreset'

# Smart schedule: repeat detail is stored in the history record parameter.
# JournalDetail supersedes ScheduleDetail for readable repeat mode in history.
Check ($appcode.Contains('JournalDetail(') -or $appcode.Contains('ScheduleDetail(')) 'schedule.history.detail'

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
exit $(if ($fail -eq 0) { 0 } else { 1 })
