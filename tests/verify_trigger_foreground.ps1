$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
# RED/GREEN harness: EventTriggers.Foreground.cs (app launch: start/stop by process presence).
# Pure ASCII; no table-rendering cmdlets.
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

$src = ReadText 'EventTriggers.Foreground.cs'

# --- File and contract shape ---
Check ($src -ne '') 'foreground.fileExists'
Check ($src.Contains('namespace MonitorPresets')) 'foreground.namespace'
Check ($src.Contains('public static class ForegroundTrigger')) 'foreground.class'
Check ($src.Contains('public static bool IsTrue(EventBinding b)')) 'foreground.method'
Check ($src.Contains('using System.Diagnostics;')) 'foreground.using.diagnostics'

# --- Param parsing: "<proc>|start|stop", legacy without suffix = start ---
Check ($src.Contains('public static void ParseParam')) 'foreground.parseParam'
Check ($src.Contains('mode = "start"')) 'foreground.defaultStart'
Check ($src.Contains('"stop"')) 'foreground.stopMode'
Check ($src.Contains('"start"')) 'foreground.startMode'
Check ($src.Contains('LastIndexOf')) 'foreground.lastPipe'
Check ($src.Contains('StringComparison.OrdinalIgnoreCase')) 'foreground.ordinalIgnoreCase'

# --- Process presence detection: start => running, stop => not running ---
Check ($src.Contains('Process.GetProcesses')) 'foreground.getProcesses'
Check ($src.Contains('.ProcessName')) 'foreground.processName'
Check ($src.Contains('IsProcessRunning')) 'foreground.presenceCheck'
Check ($src.Contains('!running')) 'foreground.stopNegatesRunning'
Check ($src.Contains('.exe')) 'foreground.exeNormalization'
Check ($src.Contains('EndsWith')) 'foreground.endsWithExe'
Check ($src.Contains('string.Equals')) 'foreground.stringEquals'

# --- Empty param and defensive error handling ---
Check ($src.Contains('string.IsNullOrEmpty(b.param)')) 'foreground.emptyParam'
Check ([regex]::IsMatch($src, 'if\s*\(b\s*==\s*null\s*\|\|\s*string\.IsNullOrEmpty\(b\.param\)\)\s*return false;')) 'foreground.nullAndEmptyFalse'
Check ($src.Contains('try')) 'foreground.try'
Check ($src.Contains('catch')) 'foreground.catch'
Check ([regex]::IsMatch($src, 'catch\s*\{\s*return false;\s*\}')) 'foreground.catchReturnsFalse'

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
exit $(if ($fail -eq 0) { 0 } else { 1 })
