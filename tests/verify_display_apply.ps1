# RED/GREEN harness: applying a scheme must apply brightness and dimming safely.
# Pure ASCII; Russian strings are assembled by hex character codes when needed.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0
$main = try { Src 'MainWindow' } catch { '' }
$ctor = try { Src 'MainWindow.xaml.cs' } catch { '' }

$start = $main.IndexOf('void BtnApplyScheme_Click')
$apply = if ($start -ge 0) { $main.Substring($start) } else { '' }
$taskPos = $apply.IndexOf('Task.Run(')
$brightPos = $apply.IndexOf('DisplayService.SetBrightness(')
$invokePos = $apply.IndexOf('Dispatcher.Invoke(')
$overlayPos = -1
foreach ($name in @('DimOverlayManager.Show(', 'DimOverlayManager.Move(', 'DimOverlayManager.SetOpacity(')) {
  $p = $apply.IndexOf($name)
  if ($p -ge $overlayPos) { $overlayPos = $p }
}

Check ($apply.Length -gt 0) 'display_apply.methodPresent'
Check ($brightPos -ge 0) 'display_apply.setBrightness'
Check ($taskPos -ge 0 -and $brightPos -gt $taskPos) 'display_apply.brightnessInBackground'
Check ($apply -match 'catch\s*\(') 'display_apply.catchErrors'
Check ($invokePos -ge 0) 'display_apply.dispatcherInvoke'
Check ($overlayPos -gt $invokePos) 'display_apply.overlayInDispatcher'
Check ($apply -match 'brightnessFailed') 'display_apply.trackFailures'
Check ($apply -match 'brightnessFailed[\s\S]*?SetStatus\(') 'display_apply.honestStatus'
Check ($main -match 'ClampDisplayValue\(em\.Brightness\)') 'display_apply.clampBrightness'
Check ($main -match 'ClampDisplayValue\(em\.Dimming\)') 'display_apply.clampDimming'
Check ($ctor -match 'Closing\s*\+=') 'display_apply.closeHandler'
Check ($ctor -match 'DimOverlayManager\.CloseAll\s*\(\s*\)') 'display_apply.closeOverlays'

Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
