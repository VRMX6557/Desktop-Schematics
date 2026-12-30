$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
# RED/GREEN harness: Task 39 - human-readable event card condition.
# Pure ASCII; Russian strings are built from Unicode code points via U().
$root = (Join-Path $repo 'Desktop Schematics')
$fail = 0
function Check([bool]$ok, [string]$name) {
    if ($ok) { Write-Output ('PASS ' + $name) }
    else { Write-Output ('FAIL ' + $name); $script:fail++ }
}
function ReadText([string]$n) {
    $p = Join-Path $root $n
    if (Test-Path -LiteralPath $p) { return (Get-Content -LiteralPath $p -Raw -Encoding UTF8) }
    return ''
}
function U([int[]]$codes) {
    $sb = New-Object System.Text.StringBuilder
    foreach ($c in $codes) { [void]$sb.Append([char]$c) }
    return $sb.ToString()
}

$sBattery = U @(0x041E,0x0442,0x0020,0x0431,0x0430,0x0442,0x0430,0x0440,0x0435,0x0438)
$sLess    = U @(0x041C,0x0435,0x043D,0x044C,0x0448,0x0435)
$sMore    = U @(0x0411,0x043E,0x043B,0x044C,0x0448,0x0435)
$sAc      = U @(0x041E,0x0442,0x0020,0x0441,0x0435,0x0442,0x0438)
$sMin     = U @(0x0020,0x043C,0x0438,0x043D)

$src = ReadText 'Events.cs'
Check ($src.Contains('ConditionText(')) 'card.conditionText'

$cond = [regex]::Match($src, '(?s)ConditionText\(string type, string raw\).*?\n        \}').Value
Check ($cond.Contains('"ac"') -and $cond.Contains('Loc.T("' + $sAc + '")')) 'card.powerAc'
Check ($cond.Contains('"below:"') -and $cond.Contains('Loc.T("' + $sBattery + '")') -and $cond.Contains('Loc.T("' + $sLess + '")') -and $cond.Contains('"%"')) 'card.powerBelow'
Check ($cond.Contains('"above:"') -and $cond.Contains('Loc.T("' + $sMore + '")')) 'card.powerAbove'
Check ($cond.Contains('"idle"') -and $cond.Contains('Loc.T("' + $sMin + '")')) 'card.idleMin'
Check ($cond.Contains('return raw')) 'card.badParamRaw'

$desc = [regex]::Match($src, '(?s)public string Description.*?parts\.Add\(NameMarks\.IconName[\s\S]*?\n\s*\}').Value
$iParam  = $desc.IndexOf('ConditionText(type, param)')
$iDelay  = $desc.IndexOf('parts.Add(delay')
$iPreset = $desc.IndexOf('parts.Add(NameMarks.SchemeName')
$iIcon   = $desc.IndexOf('parts.Add(NameMarks.IconName')
Check (($iParam -ge 0) -and ($iParam -lt $iDelay) -and ($iDelay -lt $iPreset) -and ($iPreset -lt $iIcon)) 'card.orderKept'

$trig = ReadText 'EventTriggers.Power.cs'
Check ($trig.Contains('"below:"') -and $trig.Contains('"above:"') -and (-not $trig.Contains('Loc.T'))) 'card.noTriggerChanges'

$dlg = ReadText 'EventDialog.xaml.cs'
Check ($dlg.Contains('cond + ":" + PowerPercentBox.Text.Trim()')) 'card.noDialogChanges'

$settings = ReadText 'Settings.cs'
Check ($settings.Contains('En["' + $sMin + '"] = " min";')) 'loc.idleMin'

# Smart schedule: readable repeat detail after the unchanged param line.
$iDetail = $desc.IndexOf('ScheduleDetail(this)')
Check (($iDetail -gt $iParam) -and ($iDetail -lt $iDelay)) 'schedule.card.detailOrder'
Check ($desc.Contains('if (type == "schedule")') -and
       $src.Contains('Loc.T("' + $(U @(1087,1086,1074,1090,1086,1088)) + '") + ": " + Loc.T("' +
                     $(U @(1082,1072,1078,1076,1099,1081,32,1076,1077,1085,1100)) + '")')) 'schedule.card.detailModes'

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
Write-Output ('FAIL=' + $fail)
Finalize
