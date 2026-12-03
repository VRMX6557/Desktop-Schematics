$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
# RED/GREEN harness: ScheduleTrigger detector (EventTriggers.Schedule.cs).
# Pure ASCII; no table-rendering cmdlets. Russian strings (none here) via U().
$root = (Join-Path $repo 'Desktop Schematics')
$fail = 0
function Check([bool]$ok, [string]$name) {
    if ($ok) { Write-Output ('PASS ' + $name) }
    else { Write-Output ('FAIL ' + $name); $script:fail++ }
}
function ReadText([string]$name) {
    $p = Join-Path $root $name
    if (Test-Path -LiteralPath $p) { return (Get-Content -LiteralPath $p -Raw -Encoding UTF8) }
    return ''
}
function U([int[]]$codes) {
    $sb = New-Object System.Text.StringBuilder
    foreach ($c in $codes) { [void]$sb.Append([char]$c) }
    return $sb.ToString()
}

$src = ReadText 'EventTriggers.Schedule.cs'

# --- File and class shape ---
Check ($src -ne '') 'schedule.fileExists'
Check ($src.Contains('namespace MonitorPresets')) 'schedule.namespace'
Check ($src.Contains('public static class ScheduleTrigger')) 'schedule.class'
Check ($src.Contains('public static bool IsTrue(EventBinding b)')) 'schedule.method'
Check ($src.Contains('using System;')) 'schedule.usingSystem'
Check ($src.Contains('using System.Text.RegularExpressions;')) 'schedule.usingRegex'

# --- Parsing b.param into HH:MM pairs ---
Check ($src.Contains('b == null')) 'schedule.nullGuard'
Check ($src.Contains('string.IsNullOrEmpty(b.param)')) 'schedule.emptyGuard'
Check ($src.Contains("b.param.Split(',')")) 'schedule.split'
Check ($src.Contains('foreach')) 'schedule.foreach'
Check ($src.Contains('Trim()')) 'schedule.trim'
Check ($src.Contains('Regex.Match')) 'schedule.regexMatch'
Check ($src.Contains('(\d{1,2}):(\d{2})')) 'schedule.regexPattern'
Check ($src.Contains('int.Parse')) 'schedule.intParse'
Check ($src.Contains('23')) 'schedule.hourMax'
Check ($src.Contains('59')) 'schedule.minuteMax'

# --- Comparison against DateTime.Now ---
Check ($src.Contains('DateTime.Now')) 'schedule.dateTimeNow'
Check ($src.Contains('.Hour')) 'schedule.hourCompare'
Check ($src.Contains('.Minute')) 'schedule.minuteCompare'
Check ($src.Contains('return true;')) 'schedule.returnTrue'
Check ($src.Contains('return false;')) 'schedule.returnFalse'

# --- No delay/timer/cache/P-Invoke inside the detector ---
$forbidden = @('Timer','DispatcherTimer','Thread','Sleep','Task.Delay','delay','Delay',
               'DllImport','extern','InteropServices','Marshal','IntPtr',
               'static DateTime','static readonly','static Dictionary','static List')
foreach ($f in $forbidden) {
    Check (-not $src.Contains($f)) ('schedule.no.' + $f.Replace('.','_'))
}
Check (-not ($src -match 'static\s+(readonly|DateTime|Dictionary|List|int|bool|string)\s+\w+\s*=')) 'schedule.no.staticFieldCache'

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
exit $(if ($fail -eq 0) { 0 } else { 1 })
