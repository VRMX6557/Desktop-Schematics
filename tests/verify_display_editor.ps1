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
Check (($main -match 'GetBrightnessInfo\s*\(') -or ($main -match 'GetBrightnessKind\s*\(')) 'display_editor.kindDetection'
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
Check ($scheme -match 'modeBox\s*=\s*new\s+ComboBox' -and $scheme -match 'modeBox\.HorizontalAlignment\s*=\s*HorizontalAlignment\.Stretch') 'display_editor.scaleStretch'
Check ($scheme -match 'var\s+stateBtn\s*=\s*new\s+ToggleButton' -and $scheme -match 'Grid\.SetColumn\(stateBtn,\s*2\)' -and $scheme -match 'headRow\.Children\.Add\(stateBtn\)' -and $scheme -match 'modeBox\.IsEnabled\s*=\s*em\.Enabled') 'display_editor.stateStretch'
Check ($scheme -match 'Grid\.SetColumn\(orientCol,\s*0\)' -and $scheme -match 'Grid\.SetColumn\(freqCol,\s*2\)' -and $scheme -match 'Grid\.SetColumn\(xCol,\s*0\)' -and $scheme -match 'Grid\.SetColumn\(yCol,\s*2\)') 'display_editor.columnGap'
Check ($scheme -match 'slider\s*=\s*new\s+Slider[\s\S]{0,600}?Margin\s*=\s*new\s+Thickness\(0,\s*2,\s*0,\s*0\)') 'display_editor.sliderFlush'
Check ($scheme -match 'var\s+displayRow\s*=\s*new\s+Grid[\s\S]{0,700}?GridLength\(1,\s*GridUnitType\.Star\)[\s\S]{0,700}?GridLength\(1,\s*GridUnitType\.Star\)') 'display_editor.twoStarColumns'
Check ($scheme -notmatch 'var\s+displayRow\s*=[\s\S]{0,700}?GridLength\(12,\s*GridUnitType\.Pixel\)') 'display_editor.noFixedGapColumn'
Check ($scheme -match 'Grid\.SetColumn\(brightCol,\s*0\)') 'display_editor.brightnessColumn'
Check ($scheme -match 'Grid\.SetColumn\(dimCol,\s*1\)') 'display_editor.dimmingColumn'
$starCols = ([regex]::Matches($scheme, 'GridLength\(1,\s*GridUnitType\.Star\)')).Count
Check ($starCols -ge 8) 'display_editor.sharedStarColumns'
Check ($scheme -match 'var\s+modeCol\s*=\s*new\s+StackPanel\(\);' -and $scheme -match 'modeCol\.Margin\s*=\s*new\s+Thickness\(12,\s*0,\s*0,\s*0\)') 'display_editor.controlsRowGap'
Check ($scheme -notmatch 'brightCol\.Margin\s*=') 'display_editor.noBrightnessMargin'
Check ($scheme -match 'dimCol\.Margin\s*=\s*new\s+Thickness\(12,\s*2,\s*0,\s*0\)') 'display_editor.dimmingLeftGap'
Check ($scheme -notmatch 'dimCol\.HorizontalAlignment\s*=\s*HorizontalAlignment\.Left') 'display_editor.dimmingStretch'
$modeBoxAdds = ([regex]::Matches($main, '\.Children\.Add\(modeBox\)')).Count
$modeColAdds = ([regex]::Matches($main, '\.Children\.Add\(modeCol\)')).Count
$stateAdds = ([regex]::Matches($main, '\.Children\.Add\(stateBtn\)')).Count
Check ($modeBoxAdds -eq 1) 'display_editor.modeSingleParent'
Check ($modeColAdds -eq 1) 'display_editor.modeColSingleParent'
Check ($modeBoxAdds -eq 1 -and $modeColAdds -eq 1) 'display_editor.dpiSingleParent'
Check ($stateAdds -eq 1) 'display_editor.stateSingleParent'
Check ($scheme -match 'headRow\.Children\.Add\(star\);' -and $scheme -match 'headRow\.Children\.Add\(stateBtn\);' -and $scheme -match 'Grid\.SetColumn\(star,\s*0\)' -and $scheme -match 'Grid\.SetColumn\(stateBtn,\s*2\)') 'display_editor.stateBtnAndStar'
Check ($main -notmatch 'dpiCol' -and $main -notmatch 'dpiBox' -and $main -notmatch 'stateCol' -and $main -notmatch 'enBox') 'display_editor.noDuplicateDpiParent'
Check ($main -notmatch 'controlsRow\.Children\.Add\(modeBox\)') 'display_editor.noDuplicateModeParent'

# ---- stage 121: one row (Orientation + Frequency + X + Y) + compact combos ----
$deg = [string][char]0x00B0
$zeroDeg = 'Loc.T("0' + $deg + '")'
$zeroDegDefaultPrefix = 'Loc.T("0' + $deg + ' \('
Check ($scheme -match 'var\s+orientationFreq\s*=\s*new\s+Grid' -and $scheme -match 'var\s+row1\s*=\s*new\s+Grid') 'display_editor.gridStar'
Check ($scheme -match 'orientationFreq\.ColumnDefinitions\.Add' -and $scheme -match 'Grid\.SetColumn\(orientCol,\s*0\)' -and $scheme -match 'Grid\.SetColumn\(freqCol,\s*2\)' -and $scheme -match 'Grid\.SetColumn\(xCol,\s*0\)' -and $scheme -match 'Grid\.SetColumn\(yCol,\s*2\)') 'display_editor.oneRowFourCols'
Check ($scheme -match ('cbo\.Items\.Add\(' + [regex]::Escape($zeroDeg) + '\);')) 'display_editor.orientationZero'
Check ($scheme -notmatch [regex]::Escape($zeroDegDefaultPrefix)) 'display_editor.orientationNoDefault'
Check ($scheme -match 'freqCombo\s*=\s*new\s+ComboBox') 'display_editor.freqCombo'
Check ($scheme -match 'DisplayModes\.GetFrequencies\s*\(') 'display_editor.freqList'
Check ($scheme -match 'freqCombo\.SelectionChanged\s*\+=') 'display_editor.freqChanged'
Check ($scheme -notmatch 'freqBox\s*=\s*new\s+TextBox') 'display_editor.noFreqTextBox'
Check ($scheme -match 'editorPosBoxes\[em\]\s*=\s*new\s+TextBox\[\]\s*\{\s*xBox,\s*yBox\s*\}') 'display_editor.xyStored'
Check ($scheme -match 'Grid\.SetColumn\(xCol,\s*0\)' -and $scheme -match 'Grid\.SetColumn\(yCol,\s*2\)') 'display_editor.xyOneRow'
# ---- v3: orientation+frequency above resolution; X=Y+8+Y; rows ----
Check ($scheme -match 'orientationFreq\s*=\s*new\s+Grid' -and $scheme -match 'Grid\.SetColumn\(orientCol,\s*0\)' -and $scheme -match 'Grid\.SetColumn\(freqCol,\s*2\)') 'display_editor.v3OrientationFreqPair'
Check ($scheme -match 'Grid\.SetColumn\(orientationFreq,\s*0\)' -and $scheme -match 'Grid\.SetColumn\(resCol,\s*0\)') 'display_editor.v3OrientationFreqAboveResolution'
Check ($scheme -match 'posPair\s*=\s*new\s+Grid' -and $scheme -match 'Grid\.SetColumn\(xCol,\s*0\)' -and $scheme -match 'Grid\.SetColumn\(yCol,\s*2\)') 'display_editor.v3PosPair'
Check ($scheme -match 'Grid\.SetColumn\(modeCol,\s*1\)' -and $scheme -match 'Grid\.SetColumn\(resCol,\s*0\)' -and $scheme -match 'row2\.Children\.Add\(resCol\)' -and $scheme -match 'row2\.Children\.Add\(modeCol\)' -and $scheme -notmatch 'var\s+dpiCol' -and $scheme -notmatch 'var\s+stateCol') 'display_editor.v3ScaleState'
Check ($scheme -match 'GridLength\(8,\s*GridUnitType\.Pixel\)' -and $scheme -match 'Thickness\(12,\s*0,\s*0,\s*0\)') 'display_editor.v3Gaps'
# ---- v4: reduce vertical spacing only; horizontal v3 unchanged ----
Check ($scheme -match 'Padding\s*=\s*new\s+Thickness\(10,\s*6,\s*10,\s*6\)') 'display_editor.v4CardPadding'
Check ($scheme -notmatch 'Thickness\(0,\s*0,\s*0,\s*8\)' -and $scheme -match 'Thickness\(0,\s*0,\s*0,\s*4\)') 'display_editor.v4MarginBottom4'
Check ($scheme -match 'var\s+headRow\s*=\s*new\s+Grid\s*\{\s*Margin\s*=\s*new\s+Thickness\(0,\s*0,\s*0,\s*4\)\s*\}' -and $scheme -match 'var\s+nameRow\s*=\s*new\s+StackPanel\s*\{\s*Margin\s*=\s*new\s+Thickness\(0,\s*0,\s*0,\s*4\)\s*\}' -and $scheme -match 'var\s+row1\s*=\s*new\s+Grid\s*\{\s*Margin\s*=\s*new\s+Thickness\(0,\s*0,\s*0,\s*4\)\s*\}') 'display_editor.v4HeadNameRow4'
Check ($scheme -match 'var\s+col\s*=\s*new\s+StackPanel\s*\{\s*Margin\s*=\s*new\s+Thickness\(0,\s*2,\s*0,\s*0\)' -and $scheme -match 'var\s+displayRow\s*=\s*new\s+Grid\s*\{\s*Margin\s*=\s*new\s+Thickness\(0,\s*0,\s*0,\s*0\)\s*\}' -and $scheme -match 'dimCol\.Margin\s*=\s*new\s+Thickness\(12,\s*2,\s*0,\s*0\)') 'display_editor.v4DisplayTop'

# ---- star: vector geometry, centered header, no render transform ----
$starStart = $scheme.IndexOf('var star = new System.Windows.Shapes.Path')
$starBlock = ''
if ($starStart -ge 0) { $starBlock = $scheme.Substring($starStart, [Math]::Min(1600, $scheme.Length - $starStart)) }
Check ($starStart -ge 0 -and $starBlock -match 'Width\s*=\s*16' -and $starBlock -match 'Height\s*=\s*16' -and $starBlock -match 'Stretch\s*=\s*Stretch\.Uniform') 'display_editor.starVector16'
Check ($starBlock -notmatch 'ScaleTransform' -and $starBlock -notmatch 'RenderTransform') 'display_editor.starNoTransform'
Check ($scheme -match 'head\.VerticalAlignment\s*=\s*VerticalAlignment\.Center') 'display_editor.headCenter'
Check ($scheme -match 'kv\.Value\.Fill\s*=') 'display_editor.starFill'
Check ($scheme -match 'Geometry\s+PrimaryStarGeometry\s*\(') 'display_editor.starGeometry'

Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
