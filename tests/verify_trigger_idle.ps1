$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
# RED/GREEN harness: Task 5 - EventTriggers.Idle.cs (idle-time detector).
# Pure ASCII; plain output only. Russian strings (none needed) would use U().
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
function StripComments([string]$text) {
    $t = [regex]::Replace($text, '(?s)/\*.*?\*/', '')
    return [regex]::Replace($t, '(?m)//.*$', '')
}

$src = StripComments (ReadText 'EventTriggers.Idle.cs')

# --- File and public shape ---
Check ($src -ne '') 'idle.fileExists'
Check ($src.Contains('namespace MonitorPresets')) 'idle.namespace'
Check ($src.Contains('public static class IdleTrigger')) 'idle.class'
Check ($src.Contains('public static bool IsTrue(EventBinding b)')) 'idle.method'
Check ([regex]::Matches($src, 'public static class ').Count -eq 1) 'idle.singleClass'
Check ($src.Contains('using System;')) 'idle.usingSystem'
Check ($src.Contains('using System.Runtime.InteropServices;')) 'idle.usingInterop'

# --- P/Invoke: user32.GetLastInputInfo + LASTINPUTINFO struct ---
Check ([regex]::IsMatch($src, 'DllImport\("user32\.dll"')) 'idle.dllImportUser32'
Check ($src.Contains('GetLastInputInfo')) 'idle.getLastInputInfo'
Check ([regex]::IsMatch($src, 'GetLastInputInfo\(\s*ref\s+')) 'idle.getLastInputInfoByRef'
Check ([regex]::IsMatch($src, 'struct\s+LASTINPUTINFO')) 'idle.structDecl'
Check ([regex]::IsMatch($src, 'StructLayout\s*\(')) 'idle.structLayout'
Check ([regex]::IsMatch($src, 'uint\s+cbSize\s*;')) 'idle.fieldCbSize'
Check ([regex]::IsMatch($src, 'uint\s+dwTime\s*;')) 'idle.fieldDwTime'
Check ($src.Contains('Marshal.SizeOf')) 'idle.sizeOfMarshal'
Check ([regex]::IsMatch($src, 'cbSize\s*=\s*(\(uint\)\s*)?Marshal\.SizeOf')) 'idle.cbSizeAssign'

# --- Arithmetic: wrap-safe idle milliseconds ---
Check ($src.Contains('Environment.TickCount')) 'idle.tickCount'
Check ($src.Contains('unchecked(')) 'idle.unchecked'
Check ($src.Contains('(int)info.dwTime')) 'idle.dwTimeCast'
Check ([regex]::IsMatch($src, 'int\s+idleMs\s*=')) 'idle.idleMsVar'
Check ([regex]::IsMatch($src, 'int\s+minutes\b')) 'idle.minutesVar'

# --- Param parsing: minutes 1..1440, comparison against 60000 ms ---
Check ([regex]::IsMatch($src, 'int\.TryParse\(b\.param,\s*out\s+')) 'idle.tryParse'
Check ([regex]::IsMatch($src, 'if\s*\(\s*!int\.TryParse\(b\.param,\s*out\s+\w+\)\s*\)\s*return false;')) 'idle.tryParseFailGuard'
Check ($src.Contains('minutes < 1') -and $src.Contains('minutes > 1440')) 'idle.minutesRange'
Check ($src.Contains('60000')) 'idle.multiplier'
Check ([regex]::IsMatch($src, 'idleMs\s*>=\s*minutes\s*\*\s*60000')) 'idle.compare'

# --- Failure paths and no timers/delays ---
Check ($src.Contains('if (b == null) return false;')) 'idle.nullGuard'
Check ([regex]::IsMatch($src, 'if\s*\(\s*!\s*GetLastInputInfo\(')) 'idle.pinvokeFailGuard'
Check ($src.Contains('return false;')) 'idle.falseReturn'
foreach ($bad in @('DispatcherTimer','System.Timers','Thread.Sleep','Task.Delay','async ','await ')) {
    Check (-not $src.Contains($bad)) ('idle.no.' + $bad.Replace('.','_').Replace(' ','_'))
}

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
exit $(if ($fail -eq 0) { 0 } else { 1 })
