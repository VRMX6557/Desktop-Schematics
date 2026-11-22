$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
# RED/GREEN harness: exactly six new event triggers, no old ones, listeners + delay present.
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
function HasLoc([string]$settings, [string]$key) {
    return ($settings.Contains('{ "' + $key + '"') -or
            $settings.Contains('En["' + $key + '"]'))
}

$events  = ReadText 'Events.cs'
$dialog  = ReadText 'EventDialog.xaml.cs'
$main    = ((Get-ChildItem -LiteralPath (Join-Path $repo 'Desktop Schematics') -Filter 'MainWindow*.cs' | Sort-Object Name | ForEach-Object { [System.IO.File]::ReadAllText($_.FullName, [System.Text.Encoding]::UTF8) }) -join "`n")
$settings = ReadText 'Settings.cs'

# --- Types array: exactly the six new ids ---
$typesBody = ''
$tm = [regex]::Match($events, '(?s)Types\s*=\s*new string\[\]\s*\{([^}]*)\}')
Check ($tm.Success) 'trig.typesInitializer'
if ($tm.Success) { $typesBody = $tm.Groups[1].Value }
foreach ($t in @('schedule','idle','power','monitor','foreground','process','voice')) {
    Check ($typesBody.Contains('"' + $t + '"')) ('trig.type.' + $t)
}
Check (-not $typesBody.Contains('"device"')) 'trig.noDevice'
Check ([regex]::Matches($typesBody, '"[a-z-]+"').Count -eq 7) 'trig.typesCountSeven'

# --- Old trigger types gone (quoted literals, whole file and the Types array) ---
foreach ($old in @('display-change','unlock','device-change','process-start','device')) {
    Check (-not $events.Contains('"' + $old + '"')) ('trig.noOld.' + $old)
    Check (-not $typesBody.Contains('"' + $old + '"')) ('trig.noOldInTypes.' + $old)
}

# --- Listeners present: hidden message-only window + WM hooks ---
Check ($events.Contains('using System.Windows.Interop;')) 'trig.usingInterop'
Check ($events.Contains('HwndSource')) 'trig.hwndSource'
Check ($events.Contains('DesktopSchematicsEvents')) 'trig.hiddenWindow'
Check ($events.Contains('AddHook(WndProc)')) 'trig.wndProcHook'
Check ($events.Contains('static IntPtr WndProc(')) 'trig.wndProc'
Check ($events.Contains('0x007E')) 'trig.wmDisplayChange'
Check ($events.Contains('0x0219')) 'trig.wmDeviceChange'

# --- Delay machinery present: dispatcher timer + delay field applied ---
Check ($events.Contains('using System.Windows.Threading;')) 'trig.usingThreading'
Check ($events.Contains('DispatcherTimer')) 'trig.dispatcherTimer'
Check ($events.Contains('TimeSpan.FromSeconds(1)')) 'trig.timerInterval'
Check ($events.Contains('public int delay { get; set; }')) 'trig.delayProperty'
Check ($events.Contains('AddSeconds(b.delay)')) 'trig.delayApplied'
Check ($events.Contains('EventTriggers.IsTrue(b)')) 'trig.detectorCall'

# --- Framework pieces that must remain ---
Check ([regex]::IsMatch($events, 'class EventStore')) 'trig.storeKept'
Check ([regex]::IsMatch($events, 'class EventRecord')) 'trig.historyKept'
Check ([regex]::IsMatch($events, 'class EventManager')) 'trig.managerKept'
Check ([regex]::IsMatch($events, 'public static void Init\(')) 'trig.initKept'

# --- UI handles the six-type list safely (iteration / membership, no fixed index) ---
Check ($dialog.Contains('foreach (string type in EventStore.Types)')) 'trig.dialogIteratesTypes'
Check ($main.Contains('Array.IndexOf(EventStore.Types, existing.type)')) 'trig.editGuard'

# --- Localization: new message present ---
$newMsg = U @(0x041D,0x0435,0x0442,0x0020,0x0434,0x043E,0x0441,0x0442,0x0443,0x043F,0x043D,0x044B,0x0445,0x0020,0x0442,0x0440,0x0438,0x0433,0x0433,0x0435,0x0440,0x043E,0x0432)
Check (HasLoc $settings $newMsg) 'trig.locNewKey'

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
exit $(if ($fail -eq 0) { 0 } else { 1 })
