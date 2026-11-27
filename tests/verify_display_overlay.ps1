# RED/GREEN harness: dimming overlay must be click-through, per-monitor and focus-aware.
# Pure ASCII; Russian strings are assembled by U() when needed.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0
$src = try { Src 'DimOverlay.cs' } catch { '' }

Check ($src -match 'class\s+DimOverlayManager') 'display_overlay.managerType'
Check ($src -match 'static\s+void\s+Show\s*\(') 'display_overlay.show'
Check ($src -match 'static\s+void\s+Move\s*\(') 'display_overlay.move'
Check ($src -match 'static\s+void\s+SetOpacity\s*\(') 'display_overlay.setOpacity'
Check ($src -match 'static\s+void\s+CloseAll\s*\(') 'display_overlay.closeAll'
Check ($src -match 'static\s+void\s+UpdateFocused\s*\(') 'display_overlay.updateFocused'
Check ($src -match 'ShowInTaskbar\s*=\s*false') 'display_overlay.noTaskbar'
Check ($src -match 'IsHitTestVisible\s*=\s*false') 'display_overlay.hitTestFalse'
Check ($src -match 'Focusable\s*=\s*false') 'display_overlay.notFocusable'
Check ($src -match 'CreateWindowEx') 'display_overlay.createWindow'
Check ($src -match 'WS_EX_TRANSPARENT') 'display_overlay.transparentStyle'
Check ($src -match 'WS_EX_NOACTIVATE') 'display_overlay.noActivate'
Check ($src -match 'WS_EX_LAYERED') 'display_overlay.layeredStyle'
Check ($src -match 'SetLayeredWindowAttributes') 'display_overlay.setAlpha'
Check ($src -match 'SetWindowPos') 'display_overlay.topmost'
Check ($src -match 'HWND_TOPMOST') 'display_overlay.topmostFlag'
Check ($src -match 'GetForegroundWindow') 'display_overlay.foreground'
Check ($src -match 'GetWindowRect') 'display_overlay.windowRect'
Check ($src -match 'MonitorFromRect') 'display_overlay.monitorFromRect'
Check ($src -match 'MONITOR_DEFAULTTONEAREST') 'display_overlay.nearestMonitor'
Check ($src -match 'GetMonitorInfo') 'display_overlay.monitorInfo'
Check ($src -match 'DispatcherTimer') 'display_overlay.timer'
Check ($src -match 'FromMilliseconds\(500\)') 'display_overlay.timer500'
Check ($src -match '1\.0\s*-.*Dimming\s*/\s*100\.0') 'display_overlay.opacityFormula'
$collapsedCount = ([regex]::Matches($src, 'Visibility\.Collapsed')).Count
Check ($collapsedCount -ge 1) 'display_overlay.hiddenAt100'
Check ($src -match 'focusHidden') 'display_overlay.focusHiddenState'
# dpiAware: преобразование через PresentationSource убрано (вызывало вылезание слоя).
Check ($src -match 'static\s+void\s+EnsureLayered\s*\(') 'display_overlay.ensureLayeredHelper'
Check ($src -match 'window\.Show\(\);[\s\S]{0,300}?EnsureLayered\(overlay\)') 'display_overlay.layeredAfterShow'
$applyAlpha = [regex]::Match($src, 'static void ApplyAlpha[\s\S]*?\n        }').Value
Check ($applyAlpha -match 'EnsureLayered\(overlay\)') 'display_overlay.layeredInApplyAlpha'
Check ($applyAlpha -match '\.Opacity\s*=') 'display_overlay.wpfOpacity'
Check ($src -match 'AllowsTransparency\s*=\s*true') 'display_overlay.allowsTransparency'

Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
