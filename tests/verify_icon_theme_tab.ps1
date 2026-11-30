# RED/GREEN harness: icons tab shell with layout/theme subtabs.
# Pure ASCII; Russian strings are assembled by U().
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0

$xaml = Src 'MainWindow.xaml'
$settings = Src 'Settings.cs'

$icons = U @(1047,1085,1072,1095,1082,1080)
$windows = U @(1054,1082,1085,1072)
$layout = U @(1056,1072,1089,1087,1086,1083,1086,1078,1077,1085,1080,1077)
$theme = U @(1058,1077,1084,1072)
$empty = U @(1059,1087,1088,1072,1074,1083,1077,1085,1080,1077,32,1090,1077,1084,1072,1084,1080,32,1079,1085,1072,1095,1082,1086,1074,32,1087,1086,1103,1074,1080,1090,1089,1103,32,1087,1086,1079,1078,1077,46)

$start = $xaml.IndexOf('<TabItem Header="' + $icons + '">')
$end = $xaml.IndexOf('<TabItem Header="' + $windows + '">')
$region = ''
if ($start -ge 0 -and $end -gt $start) { $region = $xaml.Substring($start, $end - $start) }

$matches = [regex]::Matches($region, '<TabItem Header="[^"]+">')
$first = ''
$second = ''
if ($matches.Count -ge 3) {
  $first = $region.Substring($matches[1].Index, $matches[2].Index - $matches[1].Index)
  $second = $region.Substring($matches[2].Index)
}

Check ($region.Length -gt 0) 'shell.regionFound'
Check ($region.Contains('<TabControl x:Name="IconSubTabs" SelectedIndex="0">')) 'shell.usesTabControl'
Check ($region.Contains('Header="' + $layout + '"') -and $region.Contains('Header="' + $theme + '"')) 'shell.subtabLabels'
$layoutIds = @('x:Name="IconList"','x:Name="BtnIconNew"','x:Name="BtnIconLoad"','x:Name="IconDetails"','x:Name="IconPreviewImage"','x:Name="IconPreviewHint"')
$layoutOk = $true
foreach ($id in $layoutIds) { if (-not $first.Contains($id)) { $layoutOk = $false } }
Check $layoutOk 'shell.layoutPreserved'
$bad = @('Click=','Shortcut','IconLayoutStore','ProfileStore','SchemeStore','WindowLayoutStore','.lnk','app.','userdata')
$logicOk = $true
foreach ($token in $bad) { if ($second.Contains($token)) { $logicOk = $false } }
Check ($logicOk -and $second.Length -gt 0) 'shell.noThemeLogic'
Check ($second.Contains('Foreground="{StaticResource FgDim}"') -and $second.Contains($empty)) 'shell.emptyState'
Check ($settings.Contains('{ "' + $layout + '", "Layout" }') -and $settings.Contains('{ "' + $empty + '", "Icon theme management will be available later." }')) 'loc.keys'
Check ($region.Length -gt 0 -and -not ($region.Contains('userdata') -or $region.Contains('app.shortcuts'))) 'shell.noDataChanges'

Finalize
