. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')

# ASCII-only harness: the four name marks must be listed in the UI label and
# in the canonical agent checklist. Cyrillic strings are built via U().
$fail = 0

$settings = Src 'Settings.cs'
$agents = ReadText (Join-Path (Split-Path -Parent $PSScriptRoot) 'AGENTS.md')

$sq = [char]0x25A3
$sc = [char]0x25A4
$sd = [char]0x25C6
$sw = [char]0x25E7

$marks4 = "$sq/$sc/$sd/$sw"
$marks3 = "$sq/$sd/$sw"

$ruLabel = U(1052,1077,1090,1082,1080,32) + $marks4
$enLabel = 'Marks ' + $marks4
$oldEn = 'Marks ' + $marks3

Check ($settings.Contains($ruLabel)) 'marks.ruLabelFour'
Check ($settings.Contains($enLabel)) 'marks.enLabelFour'
Check (-not $settings.Contains($oldEn)) 'marks.noOldEnLabel'

$rule = [regex]::Match($agents, '(?m)^9\. .*$').Value
Check ($rule.Contains($sq)) 'marks.agentsProfile'
Check ($rule.Contains($sc)) 'marks.agentsScheme'
Check ($rule.Contains($sd)) 'marks.agentsIcons'
Check ($rule.Contains($sw)) 'marks.agentsWindows'
$profWord = U(1087,1088,1086,1092,1080,1083,1100)
$schemeWord = U(1089,1093,1077,1084,1072,32,1084,1086,1085,1080,1090,1086,1088,1086,1074)
$iconsWord = U(1079,1085,1072,1095,1082,1080)
$windowsWord = U(1086,1082,1085,1072)
Check ($rule.Contains($profWord)) 'marks.agentsProfileWord'
Check ($rule.Contains($schemeWord)) 'marks.agentsSchemeWord'
Check ($rule.Contains($iconsWord)) 'marks.agentsIconsWord'
Check ($rule.Contains($windowsWord)) 'marks.agentsWindowsWord'
Check ($rule.Contains('NameMarks.*')) 'marks.agentsUiOnly'

Finalize
