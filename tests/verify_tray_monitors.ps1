$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
# TDD harness: tray submenu "Monitors" with brightness/dimming sliders.
# Pure ASCII .ps1; Russian strings are assembled from Unicode code points by U().
$fail = 0
function Check([bool]$ok, [string]$name) {
  if ($ok) { Write-Output ('PASS ' + $name) }
  else { Write-Output ('FAIL ' + $name); $script:fail++ }
}
function U([int[]]$codes) {
  $sb = New-Object System.Text.StringBuilder
  foreach ($c in $codes) { [void]$sb.Append([char]$c) }
  return $sb.ToString()
}
function ReadText([string]$p) {
  return [System.IO.File]::ReadAllText($p, [System.Text.Encoding]::UTF8)
}

$appPath = Join-Path $repo 'Desktop Schematics\App.xaml.cs'
$trayPath = Join-Path $repo 'Desktop Schematics\TrayMonitors.cs'
$dimPath = Join-Path $repo 'Desktop Schematics\DimOverlay.cs'
$setPath = Join-Path $repo 'Desktop Schematics\Settings.cs'
$csprojPath = Join-Path $repo 'Desktop Schematics\MonitorPresets.csproj'
$allPath = Join-Path $repo 'tests\run_verify_all.ps1'

$app = ReadText $appPath
$dim = ReadText $dimPath
$settings = ReadText $setPath
$csproj = ReadText $csprojPath
$all = ReadText $allPath
$tray = if (Test-Path -LiteralPath $trayPath) { ReadText $trayPath } else { '' }

$monitors = U @(0x041C,0x043E,0x043D,0x0438,0x0442,0x043E,0x0440,0x044B)
$noMonitors = U @(0x28,0x043D,0x0435,0x0442,0x20,0x043C,0x043E,0x043D,0x0438,0x0442,0x043E,0x0440,0x043E,0x0432,0x29)
$windows = U @(0x041E,0x043A,0x043D,0x0430)
$q = [string][char]34

Check ($tray.Length -gt 0) 'tray.file'
Check ($tray.Contains('class TraySlider')) 'tray.slider'
Check ($tray.Contains('class TrayMonitorMenu')) 'tray.menu'
Check ($tray.Contains('public static ToolStripMenuItem Build(ContextMenuStrip menu, bool light, Action<string> log)')) 'tray.buildSignature'
Check ($csproj.Contains('<Compile Include="TrayMonitors.cs" />')) 'tray.csproj'

Check ($tray.Contains('0xB9, 0x8A, 0x22') -and $tray.Contains('0xE9, 0xB8, 0x24') -and $tray.Contains('0x8B, 0x62, 0xD6')) 'tray.colors'
Check ($tray.Contains('DisplayService.GetBrightnessInfo') -and $tray.Contains('DisplayService.SetBrightness')) 'tray.brightnessApi'
Check ($tray.Contains('DimOverlayManager.GetDimming') -and $tray.Contains('DimOverlayManager.Show')) 'tray.dimmingApi'
Check ($tray.Contains('DemoData.Monitors') -and $tray.Contains('DemoData.Notify()')) 'tray.demo'
Check ($tray.Contains('Tools.LoadNames()')) 'tray.customNames'
Check ($tray.Contains('if (brightOn)')) 'tray.hideUnsupportedBrightness'
Check (-not $tray.Contains('MessageBox.Show')) 'tray.noModal'
Check ($tray.Contains('Task.Run') -or $tray.Contains('ThreadPool')) 'tray.brightnessAsync'
Check ($tray.Contains('ToolStripControlHost')) 'tray.host'

Check ($app.Contains('TrayMonitorMenu.Build(trayMenu')) 'app.trayBuild'
$ixWindows = $app.IndexOf('MakeLayoutSubmenu(Loc.T(' + $q + $windows + $q)
$ixMonitors = $app.IndexOf('TrayMonitorMenu.Build(trayMenu')
Check ($ixWindows -ge 0 -and $ixMonitors -ge 0 -and $ixWindows -lt $ixMonitors) 'app.monitorsAfterWindows'
Check ($app.Contains('Loc.T(' + $q + $monitors + $q + ')') -or $tray.Contains('Loc.T(' + $q + $monitors + $q + ')')) 'tray.headerLocalized'
Check ($tray.Contains('Loc.T(' + $q + $noMonitors + $q + ')')) 'tray.emptyLocalized'

Check ($dim.Contains('public static int GetDimming(MonitorInfo')) 'dim.getDimming'
Check ($settings.Contains('{ ' + $q + $monitors + $q + ', ' + $q + 'Monitors' + $q + ' }')) 'loc.monitors'
Check ($settings.Contains('{ ' + $q + $noMonitors + $q + ', ' + $q + '(no monitors)' + $q + ' }')) 'loc.noMonitors'
Check ($settings.Contains('En[' + $q + $monitors + $q + '] = ' + $q + 'Monitors' + $q + ';')) 'loc.enMonitors'
Check ($settings.Contains('En[' + $q + $noMonitors + $q + '] = ' + $q + '(no monitors)' + $q + ';')) 'loc.enNoMonitors'

Check ($all.Contains("'verify_tray_monitors.ps1'")) 'all.includes'

Write-Output ('TRAY_MONITORS_FAIL=' + $script:fail)
exit $script:fail
