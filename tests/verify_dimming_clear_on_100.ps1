# RED/GREEN harness: dimming 100 must actually clear an applied overlay.
# Pure ASCII; Russian strings are assembled by U() when needed.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0
$src = try { Src 'DimOverlay.cs' } catch { '' }

Check ($src -match 'DllImport\("user32\.dll"[^\r\n]*\)\]\s*static extern bool ShowWindow') 'dimmingClear100.showWindowImport'
Check ($src -match 'const int SW_HIDE\s*=\s*0') 'dimmingClear100.swHideConst'

$applyStart = $src.IndexOf('static void ApplyAlpha(')
$applyEnd = $src.IndexOf('static void WithPhysicalPixels', $applyStart)
$apply = if ($applyStart -ge 0 -and $applyEnd -gt $applyStart) { $src.Substring($applyStart, $applyEnd - $applyStart) } else { '' }
$hideStart = $apply.IndexOf('if (dimming >= 100)')
$hideEnd = if ($hideStart -ge 0) { $apply.IndexOf('return;', $hideStart) } else { -1 }
$hide = if ($hideStart -ge 0 -and $hideEnd -gt $hideStart) { $apply.Substring($hideStart, $hideEnd - $hideStart) } else { '' }

Check ($hide.Length -gt 0) 'dimmingClear100.hideBranch'
Check ($hide -match 'ShowWindow\(overlay\.Handle,\s*SW_HIDE\)') 'dimmingClear100.hideUsesShowWindow'
Check ($hide -notmatch 'UpdateLayeredWindow') 'dimmingClear100.noBrokenAlphaZeroCall'

$showStart = $src.IndexOf('public static void Show(')
$showEnd = $src.IndexOf('public static void Move(', $showStart)
$show = if ($showStart -ge 0 -and $showEnd -gt $showStart) { $src.Substring($showStart, $showEnd - $showStart) } else { '' }
$posAt = $show.IndexOf('SetWindowPos(existing.Handle')
$alphaAt = $show.IndexOf('ApplyAlpha(existing, dimming)')
Check ($posAt -ge 0 -and $alphaAt -gt $posAt) 'dimmingClear100.hideNotUndoneByShowPos'
Check ($show -match 'ApplyAlpha\(existing, dimming\)') 'dimmingClear100.existingOverlayRefreshed'
Check ($show -match 'SWP_SHOWWINDOW') 'dimmingClear100.reshowPath'

$moveStart = $src.IndexOf('public static void Move(')
$moveEnd = $src.IndexOf('public static void SetOpacity(', $moveStart)
$move = if ($moveStart -ge 0 -and $moveEnd -gt $moveStart) { $src.Substring($moveStart, $moveEnd - $moveStart) } else { '' }
Check ($move -match 'ApplyAlpha\(overlay, dimming\)') 'dimmingClear100.moveRefreshesAlpha'

Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
