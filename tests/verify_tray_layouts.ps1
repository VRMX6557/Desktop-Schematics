$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
# TDD harness: tray submenus "Icons" and "Windows".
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
function MethodBody([string]$src, [string]$sig) {
  $pattern = 'void ' + $sig + '\([^)]*\)\s*\{([\s\S]*?)\n        \}'
  $m = [regex]::Match($src, $pattern)
  if ($m.Success) { return $m.Groups[1].Value }
  return ''
}

$appPath = Join-Path $repo 'Desktop Schematics\App.xaml.cs'
$setPath = Join-Path $repo 'Desktop Schematics\Settings.cs'
$app = ReadText $appPath
$settings = ReadText $setPath

$icons = U @(0x0417,0x043D,0x0430,0x0447,0x043A,0x0438)
$windows = U @(0x041E,0x043A,0x043D,0x0430)
$presets = U @(0x0421,0x0445,0x0435,0x043C,0x044B)
$emptyRu = U @(0x28,0x043D,0x0435,0x0442,0x20,0x0440,0x0430,0x0441,0x043A,0x043B,0x0430,0x0434,0x043E,0x043A,0x29)
$emptyPresetsRu = U @(0x28,0x043D,0x0435,0x0442,0x20,0x0441,0x0445,0x0435,0x043C,0x29)
$q = [string][char]34

# Submenus are mounted in CreateTray with localized headers.
Check ($app.Contains('MakeLayoutSubmenu(Loc.T(' + $q + $icons + $q)) 'tray.submenu.icons'
Check ($app.Contains('MakeLayoutSubmenu(Loc.T(' + $q + $windows + $q)) 'tray.submenu.windows'

# Both layout libraries are listed.
Check ($app.Contains('IconLayoutStore.List()')) 'tray.icons.list'
Check ($app.Contains('WindowLayoutStore.List()')) 'tray.windows.list'

$iconBody = MethodBody $app 'ApplyIconLayoutFromTray'
$windowBody = MethodBody $app 'ApplyWindowLayoutFromTray'

# Icons: only ApplyPresetInBackground with p=null; no monitor work.
Check ($iconBody.Contains('ApplySchemeInBackground(null, "tray icons", true')) 'tray.icons.apply'
Check (-not $iconBody.Contains('MonitorService.ApplyPreset')) 'tray.icons.noMonitors'

# Windows: restore from the named layout; no monitor work.
Check ($windowBody.Contains('WindowLayoutStore.Load(') -and
       $windowBody.Contains('WindowLayoutStore.RestoreAsync(')) 'tray.windows.restore'
Check (-not $windowBody.Contains('MonitorService.ApplyPreset')) 'tray.windows.noMonitors'

# Cleanup of nested items on every Opening (no leak across reopen).
Check ($app.Contains('while (mi.DropDownItems.Count > 0)')) 'tray.dropdown.cleanup'

# C# 5 closure: name is copied before the delegate.
Check ($app.Contains('string picked = n;')) 'tray.closure.copy'

# Empty list placeholder is localized and has an En key.
Check ($app.Contains('Loc.T(' + $q + $emptyRu + $q + ')')) 'tray.empty.localized'
Check ($settings.Contains($emptyRu) -and $settings.Contains('(no layouts)')) 'tray.loc.enKey'

# Both submenu headers are localized too.
Check ($app.Contains('Loc.T(' + $q + $icons + $q + ')') -and
       $app.Contains('Loc.T(' + $q + $windows + $q + ')')) 'tray.headers.localized'

# Presets are now a submenu instead of a flat list.
$createBody = MethodBody $app 'CreateTray'

Check ($app.Contains('MakeLayoutSubmenu(Loc.T(' + $q + $presets + $q +
       '), presetNames, ApplySchemeFromTray, Loc.T(' + $q + $emptyPresetsRu + $q + '), StartGuestScheme)')) 'tray.presets.submenu'

Check (-not $createBody.Contains('foreach (Scheme sc in presets)') -and
       -not $createBody.Contains('MakeItem(prName')) 'tray.presets.noFlatItems'

$ixPresets = $app.IndexOf('MakeLayoutSubmenu(Loc.T(' + $q + $presets + $q)
$ixIcons = $app.IndexOf('MakeLayoutSubmenu(Loc.T(' + $q + $icons + $q)
Check ($ixPresets -ge 0 -and $ixIcons -ge 0 -and $ixPresets -lt $ixIcons) 'tray.presets.order'

if ($ixPresets -ge 0 -and $ixIcons -ge $ixPresets) {
  $between = $app.Substring($ixPresets, $ixIcons - $ixPresets)
} else {
  $between = ''
}
Check ($ixPresets -ge 0 -and $ixIcons -ge 0 -and
       -not $between.Contains('new ToolStripSeparator()')) 'tray.presets.noSeparatorBetweenLayouts'

$presetBody = MethodBody $app 'ApplySchemeFromTray'
Check ($presetBody.Contains('SchemeStore.LoadAll()') -and
       $presetBody.Contains('ApplySchemeInBackground(p, "tray", true')) 'tray.presets.apply'

Check ($presetBody.Contains('if (trayApplying)') -and
       $presetBody.Contains('trayApplying = false')) 'tray.presets.guard'

Check ($app.Contains('Loc.T(' + $q + $emptyPresetsRu + $q + ')') -and
       $settings.Contains($emptyPresetsRu) -and $settings.Contains('(no schemes)')) 'tray.presets.emptyLocalized'

Check ($app.Contains('string emptyText') -and
       $app.Contains('if (string.IsNullOrEmpty(emptyText))')) 'tray.presets.helperSignature'

# The tray menu must not reserve space for an icon/check column: text starts at the left edge.
Check ($app.Contains('trayMenu.ShowImageMargin = false;') -and
       $app.Contains('trayMenu.ShowCheckMargin = false;')) 'tray.margin.main'
$subMatch = [regex]::Match($app, 'ToolStripMenuItem MakeLayoutSubmenu\([^)]*\)\s*\{([\s\S]*?)\n        \}')
$subBody = if ($subMatch.Success) { $subMatch.Groups[1].Value } else { '' }
Check ($subBody.Contains('ToolStripDropDownMenu') -and
       $subBody.Contains('ShowImageMargin = false;') -and
       $subBody.Contains('ShowCheckMargin = false;')) 'tray.margin.submenu'

# Separators are drawn edge-to-edge in both themes by one shared renderer.
$trayColorsPath = Join-Path $repo 'Desktop Schematics\TrayColors.cs'
$trayColors = ReadText $trayColorsPath
Check ($trayColors.Contains('OnRenderSeparator(ToolStripSeparatorRenderEventArgs e') -and
       $trayColors.Contains('e.Graphics.DrawLine(') -and
       $trayColors.Contains('e.Item.Width')) 'tray.separator.fullWidth'

$colorsBody = MethodBody $app 'ApplyTrayColors'
Check ($colorsBody.Contains('new TrayMenuRenderer(light)') -and
       -not $colorsBody.Contains('new ToolStripProfessionalRenderer')) 'tray.renderer.shared'

# TDD: tray "Profiles" submenu (first item of the dynamic group).
$profiles = U @(0x041F,0x0440,0x043E,0x0444,0x0438,0x043B,0x0438)
$emptyProfilesRu = U @(0x28,0x043D,0x0435,0x0442,0x20,0x043F,0x0440,0x043E,0x0444,0x0438,0x043B,0x0435,0x0439,0x29)
$profileBody = MethodBody $app 'ApplyProfileFromTray'

Check ($app.Contains('MakeLayoutSubmenu(Loc.T(' + $q + $profiles + $q +
       '), profileNames, ApplyProfileFromTray, Loc.T(' + $q + $emptyProfilesRu + $q + '), StartGuestProfile)')) 'tray.profiles.submenu'

$ixProfiles = $app.IndexOf('MakeLayoutSubmenu(Loc.T(' + $q + $profiles + $q)
Check ($ixProfiles -ge 0 -and $ixPresets -ge 0 -and $ixProfiles -lt $ixPresets) 'tray.profiles.order'

Check ($profileBody.Contains('ProfileStore.Load()')) 'tray.profiles.load'
Check ($profileBody.Contains('ProfileStore.SchemeOf(') -and
       $profileBody.Contains('ProfileStore.IconsOf(') -and
       $profileBody.Contains('ProfileStore.WindowsOf(')) 'tray.profiles.resolve'
Check ($profileBody.Contains('ProfileStore.None')) 'tray.profiles.none'
Check ($profileBody.Contains('ProfileCompatibility.Check(') -and
       -not $profileBody.Contains('MessageBox.Show')) 'tray.profiles.compat'
Check ($profileBody.Contains('ApplyBinding(schemeForApply, icons, windows') -and
       -not $profileBody.Contains('TryBeginApply')) 'tray.profiles.apply'
Check (-not $profileBody.Contains('new MainWindow()') -and
       -not $profileBody.Contains('MainWindow.')) 'tray.profiles.noWindow'
Check ($app.Contains('Loc.T(' + $q + $emptyProfilesRu + $q + ')') -and
       $settings.Contains($emptyProfilesRu) -and
       $settings.Contains('(no profiles)')) 'tray.profiles.loc'

Write-Output ('LAYOUTS_FAIL=' + $script:fail)
exit $script:fail
