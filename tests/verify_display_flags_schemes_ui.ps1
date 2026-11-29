# RED/GREEN harness: display toggles live next to the scheme Apply button.
# Pure ASCII; Russian strings are assembled by U() when needed.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0
$xaml = try { Src 'MainWindow.xaml' } catch { '' }
$code = try { Src 'MainWindow.Scheme.cs' } catch { '' }
$dark = try { Src 'Themes/Dark.xaml' } catch { '' }
$light = try { Src 'Themes/Light.xaml' } catch { '' }

Check ($xaml -match 'x:Name="SchemeBrightnessToggle"[\s\S]{0,300}ToolTip=') 'flags_schemes_ui.brightnessToggle'
Check ($xaml -match 'x:Name="SchemeDimmingToggle"[\s\S]{0,300}ToolTip=') 'flags_schemes_ui.dimmingToggle'
Check ($xaml -match 'Style x:Key="DisplayIconToggle"') 'flags_schemes_ui.iconStyle'
Check ($xaml -match 'DisplayIconToggle[\s\S]{0,1200}<Path') 'flags_schemes_ui.pathGlyph'
Check ($xaml -match 'CornerRadius="5"') 'flags_schemes_ui.roundedBadge'
Check ($xaml -match 'IsChecked" Value="True"') 'flags_schemes_ui.checkedTrigger'
Check ($xaml -match 'IsMouseOver" Value="True"') 'flags_schemes_ui.hoverTrigger'
Check ($dark -match 'DisplayOffBg') 'flags_schemes_ui.darkOffBrush'
Check ($dark -match 'DisplayOffBorder') 'flags_schemes_ui.darkOffBorder'
Check ($dark -match 'DisplayOffGlyph') 'flags_schemes_ui.darkOffGlyph'
Check ($light -match 'DisplayOffBg') 'flags_schemes_ui.lightOffBrush'
Check ($light -match 'DisplayOffBorder') 'flags_schemes_ui.lightOffBorder'
Check ($light -match 'DisplayOffGlyph') 'flags_schemes_ui.lightOffGlyph'

Check ($code -match 'bool\s+schemeApplyBrightness') 'flags_schemes_ui.brightnessField'
Check ($code -match 'bool\s+schemeApplyDimming') 'flags_schemes_ui.dimmingField'
Check ($code -match 'ApplyForScheme\(s, SchemeBrightnessToggle, SchemeDimmingToggle\)') 'flags_schemes_ui.loadBrightnessFlag'
Check ($code -match 'ApplyForScheme\(s, SchemeBrightnessToggle, SchemeDimmingToggle\)') 'flags_schemes_ui.loadDimmingFlag'
Check ($code -match 'target\.applyBrightness\s*=') 'flags_schemes_ui.saveBrightnessFlag'
Check ($code -match 'target\.applyDimming\s*=') 'flags_schemes_ui.saveDimmingFlag'
Check ($code -match 'SchemeBrightnessToggle_Click') 'flags_schemes_ui.brightnessHandler'
Check ($code -match 'SchemeDimmingToggle_Click') 'flags_schemes_ui.dimmingHandler'

$applyStart = $code.IndexOf('void BtnApplyScheme_Click')
$apply = if ($applyStart -ge 0) { $code.Substring($applyStart) } else { '' }
Check ($apply -match 'if\s*\(\s*schemeApplyBrightness\s*\)[\s\S]{0,600}DisplayService\.SetBrightness\(') 'flags_schemes_ui.conditionalBrightness'
Check ($apply -match 'if\s*\(\s*schemeApplyDimming\s*\)[\s\S]{0,400}DimOverlayManager\.Show\(') 'flags_schemes_ui.conditionalDimming'
Check ($apply -match 'DimOverlayManager\.UpdateFocused\(\)') 'flags_schemes_ui.alwaysUpdateFocused'
Check ($apply -match 'notApplied') 'flags_schemes_ui.honestStatus'

Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
