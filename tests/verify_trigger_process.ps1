$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$root = (Join-Path $repo 'Desktop Schematics')
$fail = 0
function Check([bool]$ok, [string]$name) {
    if ($ok) { Write-Output ('PASS ' + $name) }
    else { Write-Output ('FAIL ' + $name); $script:fail++ }
}
$procFile = Join-Path $root 'EventTriggers.Process.cs'
$src = if (Test-Path -LiteralPath $procFile) { Get-Content -LiteralPath $procFile -Raw -Encoding UTF8 } else { '' }
$dispatch = Get-Content -LiteralPath (Join-Path $root 'EventTriggers.cs') -Raw -Encoding UTF8
$proj = Get-Content -LiteralPath (Join-Path $root 'MonitorPresets.csproj') -Raw -Encoding UTF8

Check ($src.Contains('namespace MonitorPresets')) 'process.namespace'
Check ($src.Contains('public static class ProcessTrigger')) 'process.class'
Check ($src.Contains('public static bool IsTrue(EventBinding b)')) 'process.method'
Check ($src.Contains('using System;')) 'process.usingSystem'
Check ($src.Contains('using System.Diagnostics;')) 'process.usingDiagnostics'
Check ($src.Contains('b == null')) 'process.nullGuard'
Check ($src.Contains('string.IsNullOrEmpty(b.param)')) 'process.emptyGuard'
Check ($src.Contains('public static void ParseParam(string param, out string proc, out string mode)')) 'process.parseParam'
Check ($src.Contains('mode = "open"')) 'process.defaultOpen'
Check ($src.Contains('"open"')) 'process.openSuffix'
Check ($src.Contains('"close"')) 'process.closeSuffix'
Check ($src.Contains('!running')) 'process.closeReturnsNotRunning'
Check ($src.Contains('Process.GetProcesses()')) 'process.enumerate'
Check ($dispatch.Contains('case "process": return ProcessTrigger.IsTrue(b);')) 'process.dispatch'
Check ($proj.Contains('EventTriggers.Process.cs')) 'process.compiled'
Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
exit $(if ($fail -eq 0) { 0 } else { 1 })
