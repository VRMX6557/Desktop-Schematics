$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
# Stage 73: idempotent apply for icons and windows. Pure ASCII.
$fail = 0

$ico = Src 'DesktopIcons.cs'
$store = Src 'Services.Store.cs'
$win = Src 'Services.Windows.cs'
$app = Src 'App.xaml.cs'
$mi = Src 'MainWindow.Icons.cs'
$mw = Src 'MainWindow.Windows.cs'
$st = Src 'Settings.cs'
$aggPath = Join-Path $PSScriptRoot 'run_verify_all.ps1'
$agg = if (Test-Path -LiteralPath $aggPath) { ReadText $aggPath } else { '' }

Check ($ico.Contains('public static bool IconsLoad(string path, out bool changed)')) 'icons.outOverload'
Check ($ico.Contains('PositionsMatch(current, wanted)')) 'icons.compare'
Check ($ico.Contains('icons already match, skipped')) 'icons.skipLog'
Check ($store.Contains('public static bool Load(string name, out bool changed)')) 'store.outOverload'
Check ($win.Contains('public static int Restore(WindowLayout layout, out bool changed)')) 'win.outOverload'
Check ($win.Contains('IsWindowAlreadyPlaced(found, e, layout)')) 'win.compare'
Check ($win.Contains('window already placed, skipped')) 'win.skipLog'
Check ($win.Contains('public static bool IsAlreadyApplied(WindowLayout layout)')) 'win.isApplied'
Check ($app.Contains('apply icons: already matches, skipped')) 'app.iconsLog'
Check ($app.Contains('apply windows: already matches, skipped')) 'app.windowsLog'
Check ($app.Contains('apply done: changes not required')) 'app.doneLog'
Check ($app.Contains('if (undoCapture != null && anyChanged)')) 'app.undoOnlyWhenChanged'
Check ($app.Contains('result = Loc.T("' + (U @(0x418,0x437,0x43C,0x435,0x43D,0x435,0x43D,0x438,0x439,0x20,0x43D,0x435,0x20,0x442,0x440,0x435,0x431,0x443,0x435,0x442,0x441,0x44F,0x2E)) + '")')) 'app.noChangesText'
Check ($mi.Contains('DesktopIcons.IconsLoad(dok, out changed)')) 'ui.iconsChanged'
Check ($mi.Contains('IconLayoutStore.Load(icon, out changed)')) 'ui.storeChanged'
Check ($mw.Contains('WindowLayoutStore.IsAlreadyApplied(layout)')) 'ui.windowsApplied'
Check ($st.Contains('En["' + (U @(0x418,0x437,0x43C,0x435,0x43D,0x435,0x43D,0x438,0x439,0x20,0x43D,0x435,0x20,0x442,0x440,0x435,0x431,0x443,0x435,0x442,0x441,0x44F,0x2E)) + '"]')) 'loc.noChanges'
Check ($agg.Contains("'verify_stage73_idempotency.ps1'")) 'agg.entry'

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
Write-Output ('HARNESS_FAIL=' + $fail)
exit $(if ($fail -eq 0) { 0 } else { 1 })
