# RED/GREEN harness: every Russian string visible in MainWindow.xaml must be a Loc key.
# Pure ASCII; Russian strings are assembled by U() when needed.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0
$root = Split-Path -Parent $PSScriptRoot
$xaml = ReadText (Join-Path $root 'Desktop Schematics\MainWindow.xaml')
$settings = ReadText (Join-Path $root 'Desktop Schematics\Settings.cs')

$keys = @{}
foreach ($m in [regex]::Matches($settings, '\{\s*"((?:[^"\\]|\\.)*)"\s*,')) { $keys[$m.Groups[1].Value] = $true }
foreach ($m in [regex]::Matches($settings, 'En\[\s*"((?:[^"\\]|\\.)*)"\s*\]')) { $keys[$m.Groups[1].Value] = $true }

$visible = @{}
foreach ($m in [regex]::Matches($xaml, '(?:Text|Content|Header|ToolTip|Title|Value)="([^"\r\n]*)"')) {
  $v = $m.Groups[1].Value
  if ($v -match '[\u0400-\u04FF]') { $visible[$v] = $true }
}
foreach ($m in [regex]::Matches($xaml, '>\s*([^<>\r\n]*[\u0400-\u04FF][^<>\r\n]*)\s*<')) {
  $v = $m.Groups[1].Value.Trim()
  if ($v.Length -gt 0) { $visible[$v] = $true }
}

$missing = @()
foreach ($v in ($visible.Keys | Sort-Object)) {
  if (-not $keys.ContainsKey($v)) { $missing += $v }
}
Check ($missing.Count -eq 0) ('xaml.allVisibleStringsHaveKeys (missing ' + $missing.Count + ')')
foreach ($v in ($missing | Select-Object -First 20)) { Write-Output ('MISSING ' + $v) }

$show = U (1055,1086,1082,1072,1079,1072,1090,1100,58)
$background = U (1056,1072,1073,1086,1090,1072,1090,1100,32,1074,32,1092,1086,1085,1077)
$brightnessTip = U (1071,1088,1082,1086,1089,1090,1100,32,8212,32,1087,1088,1080,1084,1077,1085,1103,1090,1100,32,1103,1088,1082,1086,1089,1090,1100,32,1080,1079,32,1074,1099,1073,1088,1072,1085,1085,1086,1081,32,1089,1093,1077,1084,1099,32,1087,1088,1086,1092,1080,1083,1103)
$dimmingTip = U (1047,1072,1090,1077,1084,1085,1077,1085,1080,1077,32,8212,32,1087,1088,1080,1084,1077,1085,1103,1090,1100,32,1079,1072,1090,1077,1084,1085,1077,1085,1080,1077,32,1080,1079,32,1074,1099,1073,1088,1072,1085,1085,1086,1081,32,1089,1093,1077,1084,1099,32,1087,1088,1086,1092,1080,1083,1103)
$schemeTip = U (1057,1093,1077,1084,1072,32,8212,32,1087,1088,1080,1084,1077,1085,1103,1090,1100,32,1089,1093,1077,1084,1091,32,1080,1079,32,1087,1088,1086,1092,1080,1083,1103)
$iconsTip = U (1047,1085,1072,1095,1082,1080,32,8212,32,1087,1088,1080,1084,1077,1085,1103,1090,1100,32,1079,1085,1072,1095,1082,1080,32,1080,1079,32,1087,1088,1086,1092,1080,1083,1103)
$windowsTip = U (1054,1082,1085,1072,32,8212,32,1087,1088,1080,1084,1077,1085,1103,1090,1100,32,1086,1082,1085,1072,32,1080,1079,32,1087,1088,1086,1092,1080,1083,1103)
$profileHint = U (1042,1099,1073,1077,1088,1080,1090,1077,32,1087,1088,1086,1092,1080,1083,1100,32,1076,1083,1103,32,1087,1088,1086,1089,1084,1086,1090,1088,1072,32,1080,32,1087,1088,1080,1084,1077,1085,1077,1085,1080,1103)
$iconHint = U (1042,1099,1073,1077,1088,1080,1090,1077,32,1088,1072,1089,1082,1083,1072,1076,1082,1091,32,1079,1085,1072,1095,1082,1086,1074,32,1076,1083,1103,32,1087,1088,1086,1089,1084,1086,1090,1088,1072,32,1080,32,1079,1072,1075,1088,1091,1079,1082,1080)
$windowHint = U (1042,1099,1073,1077,1088,1080,1090,1077,32,1088,1072,1089,1082,1083,1072,1076,1082,1091,32,1086,1082,1086,1085,32,1076,1083,1103,32,1087,1088,1086,1089,1084,1086,1090,1088,1072,32,1080,32,1079,1072,1075,1088,1091,1079,1082,1080)
$checks = @(
  @($show, 'xaml.showLabel'),
  @($background, 'xaml.backgroundCheckbox'),
  @($brightnessTip, 'xaml.profileBrightnessTip'),
  @($dimmingTip, 'xaml.profileDimmingTip'),
  @($schemeTip, 'xaml.profileSchemeTip'),
  @($iconsTip, 'xaml.profileIconsTip'),
  @($windowsTip, 'xaml.profileWindowsTip'),
  @($profileHint, 'xaml.profileEmptyHint'),
  @($iconHint, 'xaml.iconEmptyHint'),
  @($windowHint, 'xaml.windowEmptyHint')
)
foreach ($c in $checks) {
  Check ($xaml.Contains([string]$c[0])) ([string]$c[1])
  Check ($keys.ContainsKey([string]$c[0])) (([string]$c[1]) + '.key')
}

# Layout must stay untouched: keep the original panel structure markers.
Check ($xaml.Contains('x:Name="PreviewOnlyPanel"')) 'xaml.layoutPreviewPanel'
Check ($xaml.Contains('x:Name="SettingsBackground"')) 'xaml.layoutBackground'
Check ($xaml.Contains('ToolTip="')) 'xaml.tooltipsPresent'

# Setter Value Strings are invisible to Localizer; the code must translate them.
$code = try { Src 'MainWindow.xaml.cs' } catch { '' }
Check ($code.Contains('LocalizeItemContainerToolTip(ProfilesList)')) 'xaml.profileSetterTooltipLocalized'
Check ($code.Contains('LocalizeItemContainerToolTip(IconList)')) 'xaml.iconSetterTooltipLocalized'
Check ($code.Contains('LocalizeItemContainerToolTip(WindowList)')) 'xaml.windowSetterTooltipLocalized'
Check ($code.Contains('setter.Value = Loc.T(')) 'xaml.setterValueUsesLoc'

Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
