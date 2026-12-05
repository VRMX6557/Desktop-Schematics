$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
# RED/GREEN harness: Task 7 - EventTriggers.Monitor.cs (specific monitor detector).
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

$src = ReadText 'EventTriggers.Monitor.cs'

# --- File and class shape ---
Check ($src -ne '') 'monitor.fileExists'
Check ($src.Contains('namespace MonitorPresets')) 'monitor.namespace'
Check ($src.Contains('public static class MonitorTrigger')) 'monitor.class'
Check ($src.Contains('public static bool IsTrue(EventBinding b)')) 'monitor.method'

# --- Data source: exactly the editor source (MMT /stab via MonitorService.GetMonitors) ---
Check ($src.Contains('MonitorService.GetMonitors()')) 'monitor.source'

# --- Condition tokens ---
Check ($src.Contains('.Active')) 'monitor.active'
Check ($src.Contains('Disconnected')) 'monitor.disconnected'
Check ($src.Contains('!m.Disconnected')) 'monitor.notDisconnected'
Check ($src.Contains('.ShortId')) 'monitor.shortId'
Check ($src.Contains('b.param')) 'monitor.param'
Check ($src.Contains('string.Equals(')) 'monitor.stringEquals'
Check ($src.Contains('StringComparison.OrdinalIgnoreCase')) 'monitor.ordinalIgnoreCase'

# --- Empty param -> false ---
Check ($src.Contains('string.IsNullOrEmpty(b.param)')) 'monitor.emptyParamGuard'
Check ($src.Contains('if (string.IsNullOrEmpty(b.param)) return false;')) 'monitor.emptyParamReturnsFalse'

# --- Snapshot errors suppressed ---
Check ($src.Contains('try')) 'monitor.try'
Check ($src.Contains('catch')) 'monitor.catch'

# --- No direct P/Invoke or alternate monitor enumeration ---
$forbidden = @('EnumDisplayDevices','DllImport','Runtime.InteropServices',
               'extern ','Marshal','IntPtr','SetupAPI','setupapi','CreateFile',
               'DeviceIoControl','EnumDisplayMonitors','EnumDisplaySettings','P/Invoke')
foreach ($f in $forbidden) {
    Check (-not $src.Contains($f)) ('monitor.no.' + $f.Replace('/','_'))
}

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
exit $(if ($fail -eq 0) { 0 } else { 1 })
