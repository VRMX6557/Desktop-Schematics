# RED/GREEN harness: display labels must not have a dashed underline.
# Pure ASCII; Russian strings are assembled by U() when needed.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0
$root = Split-Path -Parent $PSScriptRoot
$xaml = ReadText (Join-Path $root 'Desktop Schematics\MainWindow.xaml')
$src = try { Src 'MainWindow' } catch { '' }

$start = $xaml.IndexOf('<Style x:Key="SchemeValueToggle"')
$end = if ($start -ge 0) { $xaml.IndexOf('</Style>', $start) } else { -1 }
$style = if ($start -ge 0 -and $end -gt $start) { $xaml.Substring($start, $end - $start + 8) } else { '' }

Check ($style.Length -gt 0) 'underline.styleFound'
Check ($style -notmatch '<Line\b') 'underline.noLineElement'
Check ($style -notmatch 'StrokeDashArray') 'underline.noDashArray'
Check ($style -notmatch 'Grid\.Row="1"') 'underline.noSecondRowRef'
Check (([regex]::Matches($style, '<RowDefinition')).Count -eq 1) 'underline.singleRow'
Check ($style -match 'ContentPresenter') 'underline.textPresenterKept'
Check ($style -match 'Cursor"\s+Value="Hand"') 'underline.handCursorKept'
Check ($style -match 'IsMouseOver') 'underline.hoverTriggerKept'
Check ($style -match 'IsKeyboardFocused') 'underline.focusTriggerKept'
Check ($style -match 'Accent') 'underline.accentHighlightKept'

Check ($src -match 'SetResourceReference\(FrameworkElement\.StyleProperty,\s*"SchemeValueToggle"\)') 'underline.styleStillApplied'
Check ($src -match 'label\.Click\s*\+=\s*delegate') 'underline.clickHandlerKept'

$bright = U (1071,1088,1082,1086,1089,1090,1100,32,9432)
$dim = U (1047,1072,1090,1077,1084,1085,1077,1085,1080,1077)
Check ($src -match 'BuildDisplayControl\(\s*"' + [regex]::Escape($bright)) 'underline.brightnessLabelKept'
Check ($src -match 'BuildDisplayControl\(\s*"' + [regex]::Escape($dim)) 'underline.dimmingLabelKept'

Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
