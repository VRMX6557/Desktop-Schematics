# RED/GREEN harness (stream C): localization map uses the new section headings.
# Pure ASCII; Russian strings are assembled by U().
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0
$settings = Src 'Settings.cs'

$oldIcons = U (1041,1080,1073,1083,1080,1086,1090,1077,1082,1072,32,1079,1085,1072,1095,1082,1086,1074)
$newIcons = U (1056,1072,1089,1087,1086,1083,1086,1078,1077,1085,1080,1077,32,1079,1085,1072,1095,1082,1086,1074)
$oldWindows = U (1041,1080,1073,1083,1080,1086,1090,1077,1082,1072,32,1086,1082,1086,1085)
$newWindows = U (1056,1072,1089,1087,1086,1083,1086,1078,1077,1085,1080,1077,32,1086,1082,1086,1085)

Check (-not $settings.Contains($oldIcons)) 'loc.noOldIconsKey'
Check (-not $settings.Contains($oldWindows)) 'loc.noOldWindowsKey'
Check ($settings.Contains('{ "' + $newIcons + '", "Icon layout" }')) 'loc.newIconsKey'
Check ($settings.Contains('{ "' + $newWindows + '", "Window layout" }')) 'loc.newWindowsKey'
Check ($settings.Contains('En.TryGetValue(ru, out en)')) 'loc.mapStillUsed'

Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
