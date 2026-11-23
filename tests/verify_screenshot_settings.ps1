$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
# TDD harness for screenshot settings: pure ASCII; Russian strings via U().
$script:fail = 0
function Check([bool]$ok, [string]$name) {
  if ($ok) { Write-Output ('PASS ' + $name) }
  else { Write-Output ('FAIL ' + $name); $script:fail++ }
}
function U([int[]]$codes) {
  $sb = New-Object System.Text.StringBuilder
  foreach ($c in $codes) { [void]$sb.Append([char]$c) }
  return $sb.ToString()
}
function ReadText([string]$p) { return [System.IO.File]::ReadAllText($p, [System.Text.Encoding]::UTF8) }
function MethodBody($src, $sig) {
  $m = [regex]::Match($src, '\b' + $sig + '\([^)]*\)\s*\{([\s\S]*?)\n        \}')
  if ($m.Success) { return $m.Groups[1].Value }
  return ''
}

$root = Join-Path $repo 'Desktop Schematics'
$set = ReadText (Join-Path $root 'Settings.cs')
$xaml = ReadText (Join-Path $root 'MainWindow.xaml')
$xcs = ReadText (Join-Path $root 'MainWindow.xaml.cs')
$scs = ReadText (Join-Path $root 'MainWindow.Settings.cs')
$ics = ReadText (Join-Path $root 'MainWindow.Icons.cs')
$wcs = ReadText (Join-Path $root 'MainWindow.Windows.cs')
$st = ReadText (Join-Path $root 'Services.Store.cs')
$sv = ReadText (Join-Path $root 'Services.cs')

$forbid = U @(0x417,0x430,0x43f,0x440,0x435,0x442,0x438,0x442,0x44c,0x20,0x441,0x43e,0x437,0x434,0x430,0x43d,0x438,0x435,0x20,0x441,0x43a,0x440,0x438,0x43d,0x448,0x43e,0x442,0x43e,0x432)
$delete = U @(0x423,0x434,0x430,0x43b,0x438,0x442,0x44c,0x20,0x441,0x43a,0x440,0x438,0x43d,0x448,0x43e,0x442,0x44b)
$confirm = U @(0x423,0x434,0x430,0x43b,0x438,0x442,0x44c,0x20,0x432,0x441,0x435,0x20,0x441,0x43e,0x445,0x440,0x430,0x43d,0x451,0x43d,0x43d,0x44b,0x435,0x20,0x441,0x43a,0x440,0x438,0x43d,0x448,0x43e,0x442,0x44b,0x3f)
$count = U @(0x423,0x434,0x430,0x43b,0x435,0x43d,0x43e,0x20,0x441,0x43d,0x438,0x43c,0x43a,0x43e,0x432,0x3a,0x20)
$saved = U @(0x420,0x430,0x441,0x43a,0x43b,0x430,0x434,0x43a,0x430,0x20,0x441,0x43e,0x445,0x440,0x430,0x43d,0x435,0x43d,0x430,0x3a,0x20)
$skip = U @(0x417,0x43d,0x430,0x447,0x43a,0x438,0x20,0x441,0x43e,0x445,0x440,0x430,0x43d,0x435,0x43d,0x44b,0x2c,0x20,0x441,0x43e,0x437,0x434,0x430,0x43d,0x438,0x435,0x20,0x441,0x43d,0x438,0x43c,0x43a,0x430,0x20,0x437,0x430,0x43f,0x440,0x435,0x449,0x435,0x43d,0x43e)

# 1-2: model and default
$def = 'Get("forbidScreenshots", "false")'
Check ($set.Contains('ForbidScreenshots') -and $set.Contains($def)) 'model.property'
Check ($set.Contains($def)) 'model.defaultFalse'

# 3-6: XAML controls
Check ($xaml.Contains('x:Name="SettingsForbidScreenshots"') -and $xaml.Contains($forbid)) 'ui.checkbox'
Check ($xaml.Contains('Checked="SettingsForbidScreenshots_Changed"') -and $xaml.Contains('Unchecked="SettingsForbidScreenshots_Changed"')) 'ui.checkboxHandlers'
Check (-not $xaml.Contains('x:Name="ForbidScreenshotsApplied"')) 'ui.noApplied'
Check ($xaml.Contains('x:Name="BtnDeleteScreenshots"') -and $xaml.Contains($delete)) 'ui.deleteButton'

# 7-11: pending-apply logic
Check ($xcs.Contains('baseForbidScreenshots = AppUiSettings.ForbidScreenshots;') -and $xcs.Contains('selForbidScreenshots = baseForbidScreenshots;')) 'logic.fields'
Check ((MethodBody $scs 'RefreshSettingsUi').Contains('SettingsForbidScreenshots.IsChecked = selForbidScreenshots;')) 'logic.refresh'
$h = MethodBody $scs 'SettingsForbidScreenshots_Changed'
Check ($h.Contains('selForbidScreenshots = SettingsForbidScreenshots.IsChecked == true;') -and $h.Contains('UpdatePendingMarkers();')) 'logic.handler'
Check ((MethodBody $scs 'HasPendingChanges').Contains('selForbidScreenshots != baseForbidScreenshots')) 'logic.pending'
Check ((MethodBody $scs 'UpdatePendingMarkers').Contains('SetItalic(SettingsForbidScreenshots, selForbidScreenshots != baseForbidScreenshots)')) 'logic.pendingItalic'
$a = MethodBody $scs 'ApplyPendingSettings'
Check ($a.Contains('AppUiSettings.ForbidScreenshots = selForbidScreenshots;') -and $a.Contains('App.AppliedSettings.Add("screenshots")') -and $a.Contains('baseForbidScreenshots = selForbidScreenshots;')) 'logic.apply'

# 12-15: capture guards
$ib = MethodBody $ics 'BtnIconsSave_Click'
Check ($ib.Contains('shotSkipped = AppUiSettings.ForbidScreenshots') -and $ib.Contains('if (!shotSkipped)') -and $ib.Contains('DesktopCapture.Save(png, hwnd)')) 'guard.icons'
Check ($ib.Contains('if (shotOk && !shotSkipped)') -and $ib.Contains('currentShotPath = null;')) 'guard.previewCache'
$sb = MethodBody $st 'SaveCurrentWithShot'
Check ($sb.Contains('shotSkipped = AppUiSettings.ForbidScreenshots') -and $sb.Contains('if (!shotSkipped)') -and $sb.Contains('DesktopCapture.Save(ShotPathOf(name)')) 'guard.store'
$wb = MethodBody $wcs 'BtnWindowSaveCurrent_Click'
Check ($wb.Contains('shotSkipped = AppUiSettings.ForbidScreenshots') -and $wb.Contains($saved)) 'guard.windows'
$ib2 = MethodBody $ics 'BtnIconSaveCurrent_Click'
Check ($ib2.Contains('shotSkipped = AppUiSettings.ForbidScreenshots') -and $ib2.Contains($skip)) 'guard.saveCurrentSkip'

# 16-18: immediate delete
Check ($sv.Contains('public static int DeleteScreenshots()') -and $sv.Contains('ShotsDir') -and $sv.Contains('IconLayoutStore.ShotsDir') -and $sv.Contains('WindowLayoutStore.ShotsDir')) 'delete.dirs'
$dm = [regex]::Match($sv, '\bpublic static int DeleteScreenshots\([^)]*\)\s*\{([\s\S]*?)\n        \}')
$db = ''
if ($dm.Success) { $db = $dm.Groups[1].Value }
Check ($db.Contains('*.png') -and $db.Contains('*.shot.txt') -and -not $db.Contains('.dok') -and -not $db.Contains('.cfg') -and -not $db.Contains('.preset.json')) 'delete.safeExt'
$del = MethodBody $scs 'BtnDeleteScreenshots_Click'
Check ($del.Contains('MessageBoxButton.YesNo') -and $del.Contains('Tools.DeleteScreenshots()') -and $del.Contains($count) -and $del.Contains('SetStatus(')) 'delete.immediate'

Write-Output ('SCREENSHOTS_FAIL=' + $script:fail)
exit $script:fail
