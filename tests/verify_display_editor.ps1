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
Check ($main -match 'var\s+rightControls\s*=\s*new\s+Grid') 'display_editor.rightControlsGrid'
Check ($main -match 'dpiCol\.Margin\s*=\s*new\s+Thickness\(0,\s*0,\s*6,\s*0\)') 'display_editor.scaleLeftGap'
Check ($main -match 'stateCol\.Margin\s*=\s*new\s+Thickness\(0\)') 'display_editor.stateFlushRight'
Check ($main -match 'var\s+dpiBox\s*=\s*new\s+ComboBox\s*\{[^}]*HorizontalAlignment\s*=\s*HorizontalAlignment\.Stretch') 'display_editor.scaleStretch'
Check ($main -match 'var\s+enBox\s*=\s*new\s+ComboBox\s*\{[^}]*HorizontalAlignment\s*=\s*HorizontalAlignment\.Stretch') 'display_editor.stateStretch'
Check ($main -match 'var\s+displayRow\s*=\s*new\s+Grid') 'display_editor.displayGrid'
Check ($main -match 'double\s+positionWidth\s*=\s*yBox\.ActualWidth') 'display_editor.positionWidth'
Check ($main -match 'dimCol\.Width\s*=\s*positionWidth') 'display_editor.dimmingWidth'
Check ($main -match 'true,\s*em\.Dimming,[\s\S]{0,600}?0\)') 'display_editor.dimmingInsetZero'
$dpiAdds = ([regex]::Matches($main, '\.Children\.Add\(dpiCol\)')).Count
$stateAdds = ([regex]::Matches($main, '\.Children\.Add\(stateCol\)')).Count
Check ($dpiAdds -eq 1) 'display_editor.dpiSingleParent'
Check ($stateAdds -eq 1) 'display_editor.stateSingleParent'
Check ($main -notmatch 'controlsRow\.Children\.Add\(dpiCol\)') 'display_editor.noDuplicateDpiParent'
Check ($main -match 'resBox\s*=\s*new\s+ComboBox[\s\S]{0,240}?Thickness\(-8,\s*0,\s*0,\s*2\)') 'display_editor.resolutionLeftInset'
Check ($main -match 'BuildDisplayControl\(\s*"' + [regex]::Escape($bright) + '[\s\S]{0,600}?,\s*0,\s*-6\)\s*;') 'display_editor.brightnessLeftInset'
Check ($main -match 'int\s+leftInset') 'display_editor.leftInsetParameter'
Check ($main -match 'label\.Margin\s*=\s*new\s+Thickness\(leftInset,\s*0,\s*0,\s*0\)') 'display_editor.labelLeftInset'
Check ($main -match 'box\s*=\s*new\s+TextBox[\s\S]{0,360}?Thickness\(0,\s*0,\s*rightInset,\s*0\)') 'display_editor.boxUnmoved'
Check ($main -match 'resBox\.Width\s*=\s*freqBox\.ActualWidth\s*;') 'display_editor.resolutionWidthUnchanged'
Check ($main -match 'slider[\s\S]{0,600}?Thickness\(leftInset,\s*4,\s*rightInset,\s*0\)') 'display_editor.sliderLeftInset'
Check ($main -match 'freqBox\.Loaded\s*\+=') 'display_editor.frequencyWidthBinding'

Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
