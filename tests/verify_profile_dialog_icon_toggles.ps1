# RED/GREEN harness: compact profile dialog with category-first combos.
# Pure ASCII; Russian strings are assembled by U() when needed.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$fail = 0

$xaml = Src 'ProfileDialog.xaml'
$code = Src 'ProfileDialog.xaml.cs'

Check (-not $xaml.Contains('ApplyBrightnessCheck')) 'iconToggles.noBrightnessCheckBox'
Check (-not $xaml.Contains('ApplyDimmingCheck')) 'iconToggles.noDimmingCheckBox'
Check (-not $xaml.Contains('ApplySchemeCheck')) 'iconToggles.noSchemeCheckBox'
Check (-not $xaml.Contains('CheckBox')) 'iconToggles.noCheckBoxes'
Check ($xaml.Contains('x:Name="ApplyBrightnessIcon"') -and $xaml.Contains('x:Name="ApplyDimmingIcon"')) 'iconToggles.twoIconButtons'
Check ($xaml.Contains('SunIconGeometry') -and $xaml.Contains('MoonIconGeometry')) 'iconToggles.sunMoonGeometry'
Check ($xaml -match 'ApplyBrightnessIcon[\s\S]{0,500}ApplyDimmingIcon[\s\S]{0,500}SchemeList') 'iconToggles.sameRow'
Check ($code.Contains('public bool ApplyBrightness = true;') -and $code.Contains('public bool ApplyDimming = true;')) 'iconToggles.resultFieldsKept'
Check ($code.Contains('ApplyBrightnessIcon.IsChecked = savedBrightness;')) 'iconToggles.loadBrightness'
Check ($code.Contains('ApplyDimmingIcon.IsChecked = savedDimming;')) 'iconToggles.loadDimming'
Check ($code -match 'ApplyBrightness = ApplyBrightnessIcon\.IsEnabled \? ApplyBrightnessIcon\.IsChecked == true : savedBrightness') 'iconToggles.saveBrightness'
Check ($code -match 'ApplyDimming = ApplyDimmingIcon\.IsEnabled \? ApplyDimmingIcon\.IsChecked == true : savedDimming') 'iconToggles.saveDimming'
# The icon row and all three combos share the same 28 px / 16 px rhythm.
Check ($xaml -match 'Orientation="Horizontal"[^>]*Height="28"[^>]*Margin="0,0,0,0"') 'iconToggles.iconRowHeight'

Check ($xaml.Contains('Height="178"')) 'iconToggles.compactWindowHeight'
Check ($xaml.Contains('<Grid Margin="8">')) 'iconToggles.outerMargin8'
Check ($xaml -match 'Grid.Row="3"[^>]*Margin="0,8,0,0"') 'iconToggles.buttonMargin8'
Check (-not $xaml.Contains('Height="*"')) 'iconToggles.noSqueezedRow'
Check ($xaml -match 'ComboBox x:Name="SchemeList"[^>]*Width="124"' -and $xaml -match 'ComboBox x:Name="IconsList"[^>]*Width="124"' -and $xaml -match 'ComboBox x:Name="WindowsList"[^>]*Width="124"') 'iconToggles.comboWidths124'
Check ($xaml.Contains('<Setter Property="Width" Value="28"/>') -and $xaml.Contains('<Setter Property="Height" Value="28"/>')) 'iconToggles.toggleSetterSize'
Check (([regex]::Matches($xaml, 'Border x:Name="iconBd" Width="28" Height="28"')).Count -eq 2) 'iconToggles.toggleBorderSize'
Check (([regex]::Matches($xaml, 'Stretch="Uniform" Width="16" Height="16"')).Count -eq 2) 'iconToggles.toggleGlyphSize'
$okCaption = [string][char]1054 + [string][char]1050
$saveCaption = [string][char]1057 + [string][char]1086 + [string][char]1093 + [string][char]1088 + [string][char]1072 + [string][char]1085 + [string][char]1080 + [string][char]1090 + [string][char]1100
Check ($xaml.Contains('Content="' + $okCaption + '"')) 'iconToggles.okCaptionKept'
Check (-not $xaml.Contains('Content="' + $saveCaption + '"')) 'iconToggles.saveCaptionAbsent'
$brightnessTip = U @(1071,1088,1082,1086,1089,1090,1100)
$dimmingTip = U @(1047,1072,1090,1077,1084,1085,1077,1085,1080,1077)
Check ($xaml.Contains('ToolTip="' + $brightnessTip + '"') -and $xaml.Contains('ToolTip="' + $dimmingTip + '"')) 'iconToggles.tooltipsKept'
Check ($xaml -match 'ColumnDefinition Width="196"' -and $xaml -match 'ColumnDefinition Width="12"' -and $xaml -match 'ColumnDefinition Width="124"') 'iconToggles.spacerColumns'
Check ([regex]::IsMatch($xaml, 'x:Name="ApplyBrightnessIcon"[^>]*Margin="0,0,8,0"') -and
       [regex]::IsMatch($xaml, 'x:Name="ApplyDimmingIcon"[^>]*Margin="0,0,8,0"')) 'iconToggles.toggleMargins8'
Check (-not $xaml.Contains('x:Key="AccentButton"') -and -not $xaml.Contains('Style="{StaticResource AccentButton}"')) 'iconToggles.noAccentOk'

Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
