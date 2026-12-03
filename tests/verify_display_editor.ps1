# RED/GREEN harness: scheme editor grid is built from shared columns, not pixel hacks.
# Pure ASCII; Russian strings are assembled by U() or char codes below.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0
$model = try { Src 'Services.cs' } catch { '' }
$main = try { Src 'MainWindow' } catch { '' }
$scheme = try { Src 'MainWindow.Scheme.cs' } catch { '' }
$editorStart = $scheme.IndexOf('StackPanel BuildDisplayControl')
$editorEnd = $scheme.IndexOf('void HighlightEditorBoxes')
$editor = ''
if ($editorStart -ge 0 -and $editorEnd -gt $editorStart) { $editor = $scheme.Substring($editorStart, $editorEnd - $editorStart) }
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

# Result-oriented grid invariants: no negative pixel corrections, no late width recalculation.
Check ($scheme -notmatch 'AlignControlWidths') 'display_editor.noDeadWidthHelper'
Check ($editor -notmatch 'Thickness\(\s*-') 'display_editor.noNegativeMargins'
Check ($scheme -notmatch 'resBox\s*=\s*new\s+ComboBox[\s\S]{0,240}?Width\s*=') 'display_editor.noFixedResolutionWidth'
Check ($scheme -notmatch '(resBox|freqBox|yBox)\.Loaded\s*\+=') 'display_editor.noLoadedWidthBinding'
Check ($scheme -notmatch 'int\s+rightInset|int\s+leftInset') 'display_editor.noInsetParameters'
Check ($scheme -notmatch 'label\.Margin\s*=\s*new\s+Thickness\(leftInset') 'display_editor.noLabelInset'
Check ($scheme -notmatch 'box\s*=\s*new\s+TextBox[\s\S]{0,360}?Thickness\(0,\s*0,\s*rightInset') 'display_editor.noBoxInset'
Check ($scheme -notmatch 'slider[\s\S]{0,600}?Thickness\(leftInset,\s*4') 'display_editor.noSliderInset'
Check ($scheme -notmatch 'brightCol\.Width\s*=|dimCol\.Width\s*=') 'display_editor.noColumnWidthOverride'
Check ($scheme -match 'resBox\s*=\s*new\s+ComboBox[\s\S]{0,240}?HorizontalAlignment\s*=\s*HorizontalAlignment\.Stretch') 'display_editor.resolutionStretch'
Check ($scheme -match 'dpiBox\s*=\s*new\s+ComboBox[\s\S]{0,240}?HorizontalAlignment\s*=\s*HorizontalAlignment\.Stretch') 'display_editor.scaleStretch'
Check ($scheme -match 'enBox\s*=\s*new\s+ComboBox[\s\S]{0,240}?HorizontalAlignment\s*=\s*HorizontalAlignment\.Stretch') 'display_editor.stateStretch'
Check ($scheme -match 'right\s*=\s*new\s+StackPanel\s*\{\s*Margin\s*=\s*new\s+Thickness\(12,\s*0,\s*0,\s*0\)') 'display_editor.columnGap'
Check ($scheme -match 'slider\s*=\s*new\s+Slider[\s\S]{0,600}?Margin\s*=\s*new\s+Thickness\(0,\s*4,\s*0,\s*0\)') 'display_editor.sliderFlush'
Check ($scheme -match 'var\s+displayRow\s*=\s*new\s+Grid[\s\S]{0,700}?GridLength\(1,\s*GridUnitType\.Star\)[\s\S]{0,700}?GridLength\(1,\s*GridUnitType\.Star\)') 'display_editor.twoStarColumns'
Check ($scheme -notmatch 'var\s+displayRow\s*=[\s\S]{0,700}?GridLength\(12,\s*GridUnitType\.Pixel\)') 'display_editor.noFixedGapColumn'
Check ($scheme -match 'Grid\.SetColumn\(brightCol,\s*0\)') 'display_editor.brightnessColumn'
Check ($scheme -match 'Grid\.SetColumn\(dimCol,\s*1\)') 'display_editor.dimmingColumn'
$starCols = ([regex]::Matches($scheme, 'GridLength\(1,\s*GridUnitType\.Star\)')).Count
Check ($starCols -ge 8) 'display_editor.sharedStarColumns'
Check ($scheme -match 'var\s+rightControls\s*=\s*new\s+Grid\(\)[\s\S]{0,400}?rightControls\.Margin\s*=\s*new\s+Thickness\(12,\s*0,\s*0,\s*0\)') 'display_editor.controlsRowGap'
Check ($scheme -notmatch 'brightCol\.Margin\s*=') 'display_editor.noBrightnessMargin'
Check ($scheme -match 'dimCol\.Margin\s*=\s*new\s+Thickness\(12,\s*4,\s*0,\s*0\)') 'display_editor.dimmingLeftGap'
Check ($scheme -notmatch 'dimCol\.HorizontalAlignment\s*=\s*HorizontalAlignment\.Left') 'display_editor.dimmingStretch'
$dpiAdds = ([regex]::Matches($main, '\.Children\.Add\(dpiCol\)')).Count
$stateAdds = ([regex]::Matches($main, '\.Children\.Add\(stateCol\)')).Count
Check ($dpiAdds -eq 1) 'display_editor.dpiSingleParent'
Check ($stateAdds -eq 1) 'display_editor.stateSingleParent'
Check ($main -notmatch 'controlsRow\.Children\.Add\(dpiCol\)') 'display_editor.noDuplicateDpiParent'

Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
