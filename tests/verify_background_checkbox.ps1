$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
$script:fail = 0
function Check([bool]$ok, [string]$name) {
  if ($ok) { Write-Output ('PASS ' + $name) }
  else { Write-Output ('FAIL ' + $name); $script:fail++ }
}
function ReadText([string]$p) { return [System.IO.File]::ReadAllText($p, [System.Text.Encoding]::UTF8) }
function U([int[]]$codes) {
  $sb = New-Object System.Text.StringBuilder
  foreach ($c in $codes) { [void]$sb.Append([char]$c) }
  return $sb.ToString()
}
function MethodBody([string]$src, [string]$sig) {
  $m = [regex]::Match($src, '\b' + $sig + '\([^)]*\)\s*\{([\s\S]*?)\n        \}')
  if ($m.Success) { return $m.Groups[1].Value }
  return ''
}
$root = Join-Path $repo 'Desktop Schematics'
$settings = ReadText (Join-Path $root 'Settings.cs')
$mw = ReadText (Join-Path $root 'MainWindow.xaml.cs')
$mws = ReadText (Join-Path $root 'MainWindow.Settings.cs')
$app = ReadText (Join-Path $root 'App.xaml.cs')

Check ($settings.Contains('Get("background", "true")')) 'bg.defaultTrue'
Check ((MethodBody $mws 'RefreshSettingsUi').Contains('SettingsBackground.IsChecked = selBackground;')) 'bg.refresh'
Check ($mw.Contains('public bool SelectedRunInBackground') -and $mw.Contains('return selBackground;')) 'bg.property'
$exitBody = MethodBody $app 'OnExit'
Check ($exitBody.Contains('AppUiSettings.RunInBackground = w.SelectedRunInBackground')) 'bg.onExit'
Check (-not (MethodBody $mws 'SettingsBackground_Changed').Contains('AppUiSettings.RunInBackground')) 'bg.noImmediateWrite'
Check (-not $exitBody.Contains('ApplyPendingSettings(')) 'bg.noApplyOnExit'

Write-Output ('BACKGROUND_FAIL=' + $script:fail)
exit $script:fail
