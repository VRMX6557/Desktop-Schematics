$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
# Stage 76: stability between apply steps. Pure ASCII.
$fail = 0

$app = Src 'App.xaml.cs'
$aggPath = Join-Path $PSScriptRoot 'run_verify_all.ps1'
$agg = if (Test-Path -LiteralPath $aggPath) { ReadText $aggPath } else { '' }

Check ($app.Contains('bool monitorsOk = true;')) 'stability.flag'
Check ($app.Contains('MonitorService.WaitStable(out stable)')) 'stability.wait'
Check ($app.Contains('apply step monitors: stable')) 'stability.logMonitors'
Check ($app.Contains('apply step monitors: failed, icons/windows skipped')) 'stability.logFail'
Check ($app.Contains('apply step icons skipped: monitors not applied')) 'stability.iconsGate'
Check ($app.Contains('apply step windows skipped: monitors not applied')) 'stability.windowsGate'
Check ($app.Contains('if (!monitorsOk)')) 'stability.guard'
Check ($agg.Contains("'verify_stage76_apply_stability.ps1'")) 'agg.entry'

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
Write-Output ('HARNESS_FAIL=' + $fail)
exit $(if ($fail -eq 0) { 0 } else { 1 })
