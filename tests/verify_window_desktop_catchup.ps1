$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
# 2026-12-25: catch-up pass for windows assigned to a virtual desktop. Pure ASCII.
$fail = 0

$win = Src 'Services.Windows.cs'
$aggPath = Join-Path $PSScriptRoot 'run_verify_all.ps1'
$agg = if (Test-Path -LiteralPath $aggPath) { (Get-Content -LiteralPath $aggPath -Raw -Encoding UTF8) } else { '' }

Check ($win.Contains('const int DesktopCatchupMs')) 'catchup.const'
Check ([regex]::IsMatch($win, 'public static int Restore\(WindowLayout layout\)[\s\S]{0,9000}?pendingDesktop')) 'catchup.pendingList'
Check ($win.Contains('virtual desktop target not found:')) 'catchup.notFoundLog'
Check ($win.Contains('virtual desktop moved:')) 'catchup.movedLog'
Check ($win.Contains('virtual desktop move skipped:')) 'catchup.skippedLogKept'
Check ([regex]::IsMatch($win, 'foreach \(WindowEntry e in pendingDesktop\)')) 'catchup.secondPass'
Check ([regex]::IsMatch($win, 'DesktopCatchupMs - waitedCatchup')) 'catchup.sharedBudget'
Check ([regex]::IsMatch($win, 'VirtualDesktopService\.MoveToDesktop\(found\.Hwnd, e\.Desktop\)[\s\S]{0,700}?ApplyPlacement\(')) 'catchup.reapplyAfterMove'
Check ($agg.Contains("'verify_window_desktop_catchup.ps1'")) 'agg.entry'
Check (-not ($win -match '\$"')) 'csharp5.noInterpolation'
Check (-not ($win.Contains('?.'))) 'csharp5.noNullCond'
Check (-not ($win.Contains('out var '))) 'csharp5.noOutVar'

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
Write-Output ('HARNESS_FAIL=' + $fail)
exit $(if ($fail -eq 0) { 0 } else { 1 })
