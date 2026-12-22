$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
# RED/GREEN harness: EventTriggers.Power.cs (power trigger detector).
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
function HasRegex([string]$text, [string]$pattern) {
    return ([regex]::IsMatch($text, $pattern))
}

$src = ReadText 'EventTriggers.Power.cs'

# --- File and class shape ---
Check ($src -ne '') 'power.fileExists'
Check ($src.Contains('namespace MonitorPresets')) 'power.namespace'
Check ($src.Contains('public static class PowerTrigger')) 'power.class'
Check ($src.Contains('public static bool IsTrue(EventBinding b)')) 'power.method'
Check ($src.Contains('if (b == null')) 'power.nullGuard'

# --- Power source (System.Windows.Forms) ---
Check ($src.Contains('using System.Windows.Forms;')) 'power.usingForms'
Check ($src.Contains('SystemInformation.PowerStatus')) 'power.powerStatus'
Check ($src.Contains('PowerStatus')) 'power.powerStatusType'
Check ($src.Contains('PowerLineStatus.Online')) 'power.online'
Check ($src.Contains('PowerLineStatus.Offline')) 'power.offline'
Check ($src.Contains('BatteryLifePercent')) 'power.batteryLifePercent'

# --- param values ---
Check ($src.Contains('"ac"')) 'power.ac'
Check ($src.Contains('"below:"')) 'power.below'
Check ($src.Contains('"above:"')) 'power.above'

# --- N parsing, range 0..100, percent conversion ---
Check ($src.Contains('int.TryParse')) 'power.tryParse'
Check (HasRegex $src 'threshold\s*<\s*0') 'power.rangeLow'
Check (HasRegex $src 'threshold\s*>\s*100') 'power.rangeHigh'
Check ($src.Contains('* 100')) 'power.multiply100'

# --- Unknown battery (e.g. 255) must be rejected ---
Check (HasRegex $src 'battery\s*>\s*1') 'power.unknownBattery'

# --- Strict comparisons and failure path ---
Check ($src.Contains('percent < threshold')) 'power.percentBelow'
Check ($src.Contains('percent > threshold')) 'power.percentAbove'
Check ($src.Contains('return false;')) 'power.returnFalse'

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
exit $(if ($fail -eq 0) { 0 } else { 1 })
