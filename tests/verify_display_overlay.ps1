# RED/GREEN harness: dimming overlay must be click-through, per-monitor.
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
Check ($src -match 'CreateWindowEx') 'display_overlay.createWindow'
Check ($src -match 'WS_EX_TRANSPARENT') 'display_overlay.transparentStyle'
Check ($src -match 'WS_EX_NOACTIVATE') 'display_overlay.noActivate'
Check ($src -match 'WS_EX_LAYERED') 'display_overlay.layeredStyle'
Check ($src -match 'SetWindowPos') 'display_overlay.topmost'
Check ($src -match 'HWND_TOPMOST') 'display_overlay.topmostFlag'
Check ($src -match 'UpdateLayeredWindow') 'display_overlay.updateLayered'
Check ($src -match 'GetWindowRect') 'display_overlay.windowRect'

Write-Output ('HARNESS_FAIL=' + $fail)
Finalize