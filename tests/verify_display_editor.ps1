# RED/GREEN harness: scheme editor exposes brightness and dimming controls.
# Pure ASCII; Russian strings are assembled by U() below.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0
$model = try { Src 'Services.cs' } catch { '' }
$main = try { Src 'MainWindow' } catch { '' }
$bright = ([char]0x042F) + [char]0x0440 + [char]0x043A + [char]0x043E + [char]0x0441 + [char]0x0442 + [char]0x044C
$dim = ([char]0x0417) + [char]0x0430 + [char]0x0442 + [char]0x0435 + [char]0x043C + [char]0x043D + [char]0x0435 + [char]0x043D + [char]0x0438 + [char]0x0435

Check ($model -match 'class\s+EditableMonitor') 'display_editor.modelType'
Check ($model -match '\bBrightness\s*=') 'display_editor.modelBrightness'
Check ($model -match '\bDimming\s*=') 'display_editor.modelDimming'
Check ($main -match [regex]::Escape($bright)) 'display_editor.brightnessLabel'
Check ($main -match [regex]::Escape($dim)) 'display_editor.dimmingLabel'
Check ($main -match 'new\s+Slider') 'display_editor.slider'
Check ($main -match 'new\s+TextBox') 'display_editor.textBox'
Check ($main -match 'ValueChanged') 'display_editor.sliderChanged'
Check ($main -match 'LostFocus') 'display_editor.textCommitted'
Check ($main -match 'GetBrightnessInfo\s*\(') 'display_editor.kindDetection'
Check ($main -match 'KindText\s*\(') 'display_editor.kindTooltip'
Check ($main -match 'ToolTip') 'display_editor.tooltip'
Check ($main -match 'IsEnabled\s*=\s*false') 'display_editor.unsupportedDisabled'
Check ($main -match 'Math\.Max\(\s*0\s*,\s*Math\.Min\(\s*100') 'display_editor.clamp'
Check ($main -match 'BrightnessKind\.None') 'display_editor.noneKind'
$sliderCount = ([regex]::Matches($main, 'BuildDisplayControl\s*\(')).Count
Check ($sliderCount -ge 3) 'display_editor.twoSliders'
Check ($main -match 'BuildDisplayControl\s*\([^)]*int\s+rightInset') 'display_editor.insetParameter'
Check ($main -match 'Margin\s*=\s*new\s+Thickness\(0,\s*0,\s*rightInset,\s*0\)[\s\S]{0,400}?IsEnabled\s*=\s*enabled') 'display_editor.boxInset'
Check ($main -match 'Margin\s*=\s*new\s+Thickness\(0,\s*4,\s*rightInset,\s*0\)') 'display_editor.sliderInset'
Check ($main -match 'brightEnabled,[\s\S]{0,600}?16\)') 'display_editor.brightnessInset16'
Check ($main -match 'true,\s*em\.Dimming,[\s\S]{0,600}?8\)') 'display_editor.dimmingInset8'
Check ($main -match 'static\s+void\s+AlignControlWidths\s*\(') 'display_editor.widthHelper'
Check ($main -match 'resBox\.Width\s*=\s*freqWidth') 'display_editor.resolutionWidth'
Check ($main -match 'extra\s*=\s*Math\.Max\(\s*0,\s*freqWidth\s*-\s*100') 'display_editor.widthExtra'
Check ($main -match 'narrow\s*=\s*Math\.Max\(\s*60,\s*100\s*-\s*extra\s*/\s*2') 'display_editor.widthEqualReduction'
Check ($main -match 'dpiBox\.Width\s*=\s*narrow') 'display_editor.scaleWidth'
Check ($main -match 'enBox\.Width\s*=\s*narrow') 'display_editor.stateWidth'
Check ($main -match 'AlignControlWidths\s*\(\s*resBox,\s*dpiBox,\s*enBox,\s*freqBox\.ActualWidth\s*\)') 'display_editor.widthHelperCall'

Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
