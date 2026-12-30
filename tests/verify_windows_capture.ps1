$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
# RED/GREEN harness: Task 32 / Task 2 - screenshot with open windows.
# Pure ASCII: every Russian literal is assembled from Unicode code points by U().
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

$cap = ReadText 'Services.Capture.cs'
$method = ''
$m = [regex]::Match($cap, '(?s)public static bool SaveSelectedWindows\(.*?\n        \}\r?\n')
if ($m.Success) { $method = $m.Value }

Check ($cap.Contains('SaveSelectedWindows(')) 'capture.methodExists'
Check ($method.Length -gt 0) 'capture.methodBlock'
Check ($method.Contains('ICollection<IntPtr> keep')) 'capture.keepParam'
Check ($method.Contains('IntPtr ownHandle')) 'capture.ownHandle'
Check ($method.Contains('string metaPath')) 'capture.metaPathParam'
Check ($method.Contains('GetPhysicalScreenBounds')) 'capture.physicalBounds'
Check ($method.Contains('CopyFromScreen')) 'capture.copyFromScreen'
Check ($method.Contains('SW_HIDE')) 'capture.hideOwn'
Check ($method.Contains('SW_MINIMIZE')) 'capture.minimizeUnselected'
Check ($method.Contains('SW_RESTORE') -or $method.Contains('SW_SHOW')) 'capture.restoreWindows'
Check ($method.Contains('IsIconic')) 'capture.isIconic'
Check ($method.Contains('EnumWindows')) 'capture.enumWindows'
Check ($method.Contains('keep.Contains')) 'capture.keepFilter'
Check ([regex]::IsMatch($method, '(?s)try\s*\{.*\}\s*finally\s*\{')) 'capture.finally'
Check ($method.Contains('WriteMeta')) 'capture.writeMeta'
Check ($cap.Contains('const int SW_HIDE = 0, SW_SHOW = 5, SW_MINIMIZE = 6, SW_RESTORE = 9;')) 'capture.swConstants'
Check ($method.Contains('Directory.CreateDirectory') -and $method.IndexOf('Directory.CreateDirectory') -lt $method.IndexOf('bmp.Save')) 'capture.dirBeforeSave'

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
Write-Output ('FAIL=' + $fail)
Finalize
