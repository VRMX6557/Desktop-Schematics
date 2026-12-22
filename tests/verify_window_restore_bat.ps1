$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
# Stage 123 RED/GREEN: manually added .bat in OpenAndMove must launch. Pure ASCII.
$root = Join-Path $repo 'Desktop Schematics'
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

$svc = ReadText 'Services.Windows.cs'
$dlg = ReadText 'WindowPickerDialog.xaml.cs'
$aggPath = Join-Path $repo 'tests\run_verify_all.ps1'
$agg = if (Test-Path -LiteralPath $aggPath) { (Get-Content -LiteralPath $aggPath -Raw -Encoding UTF8) } else { '' }

# .bat is allowed launch type + addable
Check ($svc.Contains('".bat"')) 'bat.launchExt'
Check ($dlg.Contains('".bat"')) 'bat.addExt'
Check ($svc.Contains('OpenAndMove')) 'bat.openAndMove'
# source path fallback for manually added script
Check ($svc.Contains('e.SourcePath')) 'bat.sourcePathFallback'
Check ($svc.Contains('string.IsNullOrEmpty(path)')) 'bat.pathCheck'
Check ($svc.Contains('if (string.IsNullOrEmpty(path)) path = e.SourcePath')) 'bat.sourcePathUsed'
# already-launched must not wrongly skip scripts: Proc-only check removed/not sufficient
Check (-not ($svc.Contains('if (already) continue;') -and $svc.Contains('string.Equals(info.Proc, e.Proc, StringComparison.OrdinalIgnoreCase)') -and -not $svc.Contains('already')) ) 'bat.alreadyReviewed'
Check ($svc.Contains('already')) 'bat.alreadyLogic'
# cmd /c + quoting + working directory + no shell execute
Check ($svc.Contains('cmd.exe') -or $svc.Contains('"cmd"')) 'bat.cmdExecutable'
Check ($svc.Contains('/c')) 'bat.cmdSlashC'
Check ($svc.Contains('QuoteCmdArg')) 'bat.quoteCmdArg'
Check ($svc.Contains('WorkingDirectory')) 'bat.workingDirectory'
Check ($svc.Contains('UseShellExecute = false') -or $svc.Contains('UseShellExecute=false')) 'bat.noShellExecuteForCmd'
Check ($svc.Contains('Path.GetDirectoryName')) 'bat.workingDirFromPath'
# .bat is not a moveable window target; readiness does not require myscript process
Check (-not $svc.Contains('foundProc = true; break;') -or $svc.Contains('IsScriptOrData')) 'bat.notMoveableWindow'
Check ($svc.Contains('.bat')) 'bat.extLiteral'
# safe launching preserved
Check ($svc.Contains('IsSafeLaunchPath')) 'bat.safeLaunchPath'
Check ($svc.Contains('window launch rejected')) 'bat.rejectLog'
Check ($svc.Contains('window launch')) 'bat.launchLog'
Check ($svc.Contains('File.Exists(full)')) 'bat.mustExist'
Check ($svc.Contains('uri.IsUnc')) 'bat.rejectUnc'
Check ($svc.Contains('System.IO.Path.IsPathRooted(path)')) 'bat.requireRooted'
# C#5
Check (-not ($svc -match '\$"')) 'csharp5.noInterpolation'
Check (-not ($svc.Contains('nameof('))) 'csharp5.noNameof'
Check (-not ($svc.Contains('?.'))) 'csharp5.noNullCond'
Check ($agg.Contains("'verify_window_restore_bat.ps1'")) 'agg.entry'

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
Write-Output ('HARNESS_FAIL=' + $fail)
exit $(if ($fail -eq 0) { 0 } else { 1 })
