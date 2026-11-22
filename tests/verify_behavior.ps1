$ErrorActionPreference = 'Stop'
# Task D behavior harness: single apply gate, tray icons, PickerCreateText,
# 6-tab hotkeys, idempotent background managers, time-aware event dedup.
# Pure ASCII: Russian literals are assembled from Unicode code points by U().
$here = Split-Path -Parent $PSScriptRoot
$src = Join-Path $here 'Desktop Schematics'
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
function ReadSrc([string]$name) {
    $p = Join-Path $src $name
    if (-not (Test-Path -LiteralPath $p)) { return '' }
    return [System.IO.File]::ReadAllText($p, [System.Text.Encoding]::UTF8)
}

$app     = ReadSrc 'App.xaml.cs'
$scheme  = ReadSrc 'MainWindow.Scheme.cs'
$main    = ReadSrc 'MainWindow.xaml.cs'
$presets = ReadSrc 'MainWindow.Presets.cs'
$all = $app + "`n" + $scheme + "`n" + $main + "`n" + $presets

# --- 1. Single apply gate (App + scheme + preset/tray/hotkey/event) ---
Check ($app.Contains('public static bool TryBeginApply(')) 'gate.tryBegin'
Check ($app.Contains('public static void EndApply(')) 'gate.endApply'
Check ($app.Contains('Interlocked.CompareExchange(ref applyingFlag')) 'gate.interlockedBegin'
Check ($app.Contains('Interlocked.Exchange(ref applyingFlag')) 'gate.interlockedEnd'
Check ($scheme.Contains('App.TryBeginApply(')) 'gate.schemeUsesGate'
Check ($scheme.Contains('App.EndApply()')) 'gate.schemeEndApply'
Check ($scheme.Contains('EventManager.SetApplying(false)')) 'gate.schemeClearsEvents'
Check ([regex]::IsMatch($app, 'TryBeginApply\(')) 'gate.presetUsesGate'
Check ([regex]::IsMatch($app, 'finally[\s\S]{0,400}EndApply\(\)')) 'gate.finallyEndApply'

# --- 2. Tray applies with icons and considers preset iconLayout ---
$tray = ''
$ti = $app.IndexOf('void CreateTray()')
if ($ti -ge 0) { $tray = $app.Substring($ti) }
Check ($tray.Contains('ApplySchemeInBackground(p, "tray", true')) 'tray.withIcons'
Check ($app.Contains('legacyFromSchemeIcons')) 'tray.legacyFromSchemeIcons'

# --- 2b. Tray lifecycle: dispose on disable/exit and before recreate ---
$trayHelper = ''
$th = $app.IndexOf('void DisposeTray()')
if ($th -ge 0) { $trayHelper = $app.Substring($th, [Math]::Min(1200, $app.Length - $th)) }
Check ($th -ge 0) 'tray.disposeHelper'
Check ($trayHelper.Contains('tray.Visible = false;')) 'tray.hideBeforeDispose'
Check ($trayHelper.Contains('tray.Dispose();')) 'tray.disposeIcon'
Check ($trayHelper.Contains('trayMenu.Dispose();')) 'tray.disposeMenu'
Check ($trayHelper.Contains('tray = null;')) 'tray.nullIcon'
Check ($trayHelper.Contains('trayMenu = null;')) 'tray.nullMenu'
Check ($tray.Contains('DisposeTray();')) 'tray.disposeBeforeRecreate'
$stopBody = ''
$so = $app.IndexOf('static void StopBackgroundManagers()')
if ($so -ge 0) { $stopBody = $app.Substring($so, [Math]::Min(900, $app.Length - $so)) }
Check ($stopBody.Contains('DisposeTray()')) 'tray.disposeOnStop'
$exitBody = ''
$xo = $app.IndexOf('protected override void OnExit(')
if ($xo -ge 0) { $exitBody = $app.Substring($xo) }
Check ($exitBody.Contains('DisposeTray()')) 'tray.disposeOnExit'

# --- 3. PickerCreateText replaces the hardcoded constant ---
$create = U @(0x0421,0x043E,0x0437,0x0434,0x0430,0x0442,0x044C)
Check ($all.Contains('public static string PickerCreateText')) 'picker.property'
Check ($all.Contains('Loc.T("' + $create + '")')) 'picker.usesLoc'
Check (-not $all.Contains('const string PickerCreate =')) 'picker.noConstant'

# --- 4. Six tabs: D5/D6 and NumPad5/NumPad6 ---
Check ($main.Contains('case Key.D5:')) 'tabs.d5'
Check ($main.Contains('case Key.NumPad5:')) 'tabs.numpad5'
Check ($main.Contains('case Key.D6:')) 'tabs.d6'
Check ($main.Contains('case Key.NumPad6:')) 'tabs.numpad6'
Check ($main.Contains('index = 4; break;')) 'tabs.index4'
Check ($main.Contains('index = 5; break;')) 'tabs.index5'

# --- 5. Idempotent background managers in the same session ---
Check ($app.Contains('bool managersStarted')) 'bg.flag'
Check ($app.Contains('StartBackgroundManagers')) 'bg.startMethod'
Check ($app.Contains('StopBackgroundManagers')) 'bg.stopMethod'
Check ($app.Contains('if (managersStarted) return;')) 'bg.guard'
$startBody = ''
$si = $app.IndexOf('static List<string> StartBackgroundManagers()')
if ($si -ge 0) { $startBody = $app.Substring($si, [Math]::Min(3000, $app.Length - $si)) }
Check ($app.Contains('managersStarted = true;')) 'bg.markBeforeInit'
Check ($startBody.Contains('HotkeyManager.Init(')) 'bg.startsHotkeys'
Check ($startBody.Contains('CreateTray();')) 'bg.startsTray'
Check ($startBody.Contains('EventManager.Init(')) 'bg.startsEvents'
$setBg = ''
$bi = $app.IndexOf('public static void SetRunInBackground(bool on)')
if ($bi -ge 0) { $setBg = $app.Substring($bi, [Math]::Min(3000, $app.Length - $bi)) }
Check ($setBg.Contains('StartBackgroundManagers()')) 'bg.setOnStarts'
Check ($setBg.Contains('StopBackgroundManagers()')) 'bg.setOffStops'
Check ($setBg.Contains('catch (Exception')) 'bg.rollbackCatch'
Check ($setBg.Contains('HotkeyStatus(')) 'bg.restartWarning'

# --- 6. Time-aware event history dedup ---
Check ($app.Contains('last.Time')) 'history.comparesTime'
Check ($app.Contains('nowTime')) 'history.nowTime'
Check ($app.Contains('last.Time == nowTime')) 'history.timeInKey'

# --- 7. Empty preset menu is localized ---
Check ($main.Contains('static void TranslateMenu(ContextMenu menu)') -and $main.Contains('TranslateMenu(_hkEmptyMenu)')) 'menu.translateEmpty'

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
exit $(if ($fail -eq 0) { 0 } else { 1 })
