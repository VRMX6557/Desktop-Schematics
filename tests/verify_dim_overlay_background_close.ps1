# RED/GREEN harness: dim overlay must survive main window close in background mode.
# Pure ASCII; Russian strings are assembled by U() when needed.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0
$mw = try { Src 'MainWindow.xaml.cs' } catch { '' }
$app = try { Src 'App.xaml.cs' } catch { '' }

# MainWindow must not unconditionally clear dim overlays on Closing.
Check (-not [regex]::IsMatch($mw, 'Closing\s*\+=\s*delegate\s*\{\s*DimOverlayManager\.CloseAll\(\);\s*\};')) 'dim_bg_close.mainWindowNoUnconditionalCloseAll'
# In background mode the main window can close while app stays alive; only clear when not background-active.
Check ([regex]::IsMatch($mw, 'Closing\s*\+=.*App\.BackgroundActive.*DimOverlayManager\.CloseAll\(\)', [System.Text.RegularExpressions.RegexOptions]::Singleline)) 'dim_bg_close.mainWindowConditionalCloseAll'
# Real app exit must always clear overlays.
Check ([regex]::IsMatch($app, 'protected\s+override\s+void\s+OnExit[\s\S]*DimOverlayManager\.CloseAll\(\)[\s\S]*base\.OnExit\(e\)')) 'dim_bg_close.appExitCloseAll'

Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
