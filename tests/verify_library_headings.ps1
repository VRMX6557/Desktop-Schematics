# RED/GREEN harness: section headings must use the "Raspolozhenie ..." wording.
# Pure ASCII; Russian strings are assembled by U().
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0
$root = Split-Path -Parent $PSScriptRoot
$xaml = ReadText (Join-Path $root 'Desktop Schematics\MainWindow.xaml')

$oldIcons = U (1041,1080,1073,1083,1080,1086,1090,1077,1082,1072,32,1079,1085,1072,1095,1082,1086,1074)
$newIcons = U (1056,1072,1089,1087,1086,1083,1086,1078,1077,1085,1080,1077,32,1079,1085,1072,1095,1082,1086,1074)
$oldWindows = U (1041,1080,1073,1083,1080,1086,1090,1077,1082,1072,32,1086,1082,1086,1085)
$newWindows = U (1056,1072,1089,1087,1086,1083,1086,1078,1077,1085,1080,1077,32,1086,1082,1086,1085)

Check (-not $xaml.Contains($oldIcons)) 'headings.noOldIcons'
Check (-not $xaml.Contains($oldWindows)) 'headings.noOldWindows'
Check ($xaml.Contains('Text="' + $newIcons + '"')) 'headings.newIcons'
Check ($xaml.Contains('Text="' + $newWindows + '"')) 'headings.newWindows'
Check (([regex]::Matches($xaml, [regex]::Escape('Text="' + $newIcons + '"'))).Count -eq 1) 'headings.newIconsOnce'
Check (([regex]::Matches($xaml, [regex]::Escape('Text="' + $newWindows + '"'))).Count -eq 1) 'headings.newWindowsOnce'

Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
