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
$emptyRu = U @(0x28,0x043D,0x0435,0x0442,0x20,0x0440,0x0430,0x0441,0x043A,0x043B,0x0430,0x0434,0x043E,0x043A,0x29)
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
Check ($iconBody.Contains('ApplyPresetInBackground(null, "tray icons", true')) 'tray.icons.apply'
Check (-not $iconBody.Contains('MonitorService.ApplyPreset')) 'tray.icons.noMonitors'

# Windows: restore from the named layout; no monitor work.
Check ($windowBody.Contains('WindowLayoutStore.Load(') -and
       $windowBody.Contains('WindowLayoutStore.Restore(')) 'tray.windows.restore'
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

Write-Output ('LAYOUTS_FAIL=' + $script:fail)
exit $script:fail
