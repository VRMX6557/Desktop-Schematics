$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
# RED/GREEN harness: task 11 - EventManager dispatcher (timer, states, delay, gating).
# FINAL FIX: the notify window must be a hidden top-level HWND (broadcast-capable),
# not a message-only window, and heavy detectors must have a periodic re-poll fallback.
# Pure ASCII: Russian keys are assembled from Unicode code points by U().
$root = (Join-Path $repo 'Desktop Schematics')
$fail = 0
function Check([bool]$ok, [string]$name) {
    if ($ok) { Write-Output ('PASS ' + $name) }
    else { Write-Output ('FAIL ' + $name); $script:fail++ }
}
function ReadText([string]$name) {
    $p = Join-Path $root $name
    if (Test-Path -LiteralPath $p) { return (Get-Content -LiteralPath $p -Raw -Encoding UTF8) }
    return ''
}
function U([int[]]$codes) {
    $sb = New-Object System.Text.StringBuilder
    foreach ($c in $codes) { [void]$sb.Append([char]$c) }
    return $sb.ToString()
}
function BlockAfter([string]$text, [string]$marker) {
    $i = $text.IndexOf($marker)
    if ($i -lt 0) { return '' }
    $open = $text.IndexOf('{', $i)
    if ($open -lt 0) { return '' }
    $depth = 0
    for ($j = $open; $j -lt $text.Length; $j++) {
        $c = $text[$j]
        if ($c -eq '{') { $depth++ }
        elseif ($c -eq '}') {
            $depth--
            if ($depth -eq 0) { return $text.Substring($open + 1, $j - $open - 1) }
        }
    }
    return ''
}

$events = ReadText 'Events.cs'
$mgr = BlockAfter $events 'public static class EventManager'

# --- usings ---
Check ($events.Contains('using System.Windows.Threading;')) 'manager.usingThreading'
Check ($events.Contains('using System.Windows.Interop;')) 'manager.usingInterop'

# --- infrastructure: timer + hidden top-level notify window (broadcast-capable) ---
Check ($mgr.Contains('DispatcherTimer')) 'manager.dispatcherTimer'
Check ($mgr.Contains('HwndSource')) 'manager.hwndSource'
Check ($mgr.Contains('HwndSourceParameters("DesktopSchematicsEvents", 0, 0)')) 'manager.hwndParams'
Check (-not $mgr.Contains('new IntPtr(-3)')) 'manager.noMessageOnlyParent'
Check (-not $mgr.Contains('HWND_MESSAGE')) 'manager.noHwndMessage'
Check ($mgr.Contains('WindowStyle = 0')) 'manager.windowStyleNone'
Check ($mgr.Contains('ExtendedWindowStyle = 0x80')) 'manager.wsExToolWindow'
Check ($mgr.Contains('0x007E')) 'manager.wmDisplayChange'
Check ($mgr.Contains('0x0219')) 'manager.wmDeviceChange'
Check ($mgr.Contains('TimeSpan.FromSeconds(1)')) 'manager.interval1s'

# --- periodic heavy re-poll insurance (a missed broadcast must not disable triggers) ---
Check ($mgr.Contains('const int PeriodicHeavyTicks = 30;')) 'manager.periodicTicksConst'
Check ($mgr.Contains('static int tickCount;')) 'manager.tickCounter'
$tick = BlockAfter $mgr 'static void Tick(object sender, EventArgs e)'
Check ($tick.Contains('tickCount++') -and $tick.Contains('PeriodicHeavyTicks') -and
       $tick.Contains('heavyDirty = 1;')) 'manager.periodicHeavyDirty'

# --- state fields ---
Check ($mgr.Contains('lastState')) 'manager.lastState'
Check ($mgr.Contains('pending')) 'manager.pending'
Check ($mgr.Contains('heavyDirty')) 'manager.heavyDirty'

# --- key + heavy classification ---
Check ($mgr.Contains('KeyOf')) 'manager.keyOf'
Check ($mgr.Contains('(b.type ?? "") + "|" + (b.param ?? "") + "|" + (b.scheme ?? "") + "|" + (b.icons ?? "")')) 'manager.keyFormat'
Check ($mgr.Contains('b.type == "monitor"')) 'manager.heavyKinds'
Check (-not $mgr.Contains('b.type == "device"')) 'manager.noDeviceHeavy'

# --- transitions and delay ---
Check ($mgr.Contains('AddSeconds(b.delay)')) 'manager.addSeconds'
Check ($mgr.Contains('EventTriggers.IsTrue(b)')) 'manager.isTrue'
Check ($mgr.Contains('if (applying) return;')) 'manager.fireGuard'
Check ($mgr.Contains('pending.Remove(key);')) 'manager.pendingRemove'
Check ($mgr.Contains('applying = value;')) 'manager.setApplying'

# --- cross-thread gate visibility (SetApplying on UI, clear on worker, read on timer) ---
Check ($mgr.Contains('static volatile bool applying;')) 'manager.volatileApplying'

# --- lifecycle ---
$init = BlockAfter $mgr 'public static void Init(Action<EventBinding> callback)'
Check ($init.Contains('timer.Start()')) 'manager.timerStart'
Check ($init.Contains('AddHook')) 'manager.addHook'
$reload = BlockAfter $mgr 'public static void Reload()'
Check ($reload.Contains('lastState.Clear()')) 'manager.reloadClearsLastState'
Check ($reload.Contains('pending.Clear()')) 'manager.reloadClearsPending'
Check ($reload.Contains('heavyDirty = 1;')) 'manager.reloadHeavyDirty'
$dispose = BlockAfter $mgr 'public static void Dispose()'
Check ($dispose.Contains('timer.Stop()')) 'manager.disposeTimerStop'
Check ($dispose.Contains('RemoveHook')) 'manager.removeHook'
Check ($dispose.Contains('notifyWindow.Dispose()')) 'manager.disposeWindow'

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
exit $(if ($fail -eq 0) { 0 } else { 1 })
