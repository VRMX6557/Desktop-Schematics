# RED/GREEN harness: brightness/dimming become icon toggles on the scheme row.
# Pure ASCII; Russian strings are assembled by U() when needed.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$fail = 0

$xaml = Src 'ProfileDialog.xaml'
$code = Src 'ProfileDialog.xaml.cs'

Check (-not $xaml.Contains('ApplyBrightnessCheck')) 'iconToggles.noBrightnessCheckBox'
Check (-not $xaml.Contains('ApplyDimmingCheck')) 'iconToggles.noDimmingCheckBox'
Check ($xaml.Contains('x:Name="ApplySchemeCheck"')) 'iconToggles.schemeCheckBoxKept'
Check ($xaml.Contains('x:Name="ApplyBrightnessIcon"') -and $xaml.Contains('x:Name="ApplyDimmingIcon"')) 'iconToggles.twoIconButtons'
Check ($xaml.Contains('SunIconGeometry') -and $xaml.Contains('MoonIconGeometry')) 'iconToggles.sunMoonGeometry'
Check ($xaml -match 'ApplySchemeCheck[\s\S]{0,500}ApplyBrightnessIcon[\s\S]{0,500}ApplyDimmingIcon') 'iconToggles.sameRow'
Check ($code.Contains('public bool ApplyBrightness = true;') -and $code.Contains('public bool ApplyDimming = true;')) 'iconToggles.resultFieldsKept'
Check ($code.Contains('ApplyBrightnessIcon.IsChecked = editing.ApplyBrightness')) 'iconToggles.loadBrightness'
Check ($code.Contains('ApplyDimmingIcon.IsChecked = editing.ApplyDimming')) 'iconToggles.loadDimming'
Check ($code -match 'ApplyBrightness\s*=\s*ApplyBrightnessIcon\.IsChecked == true') 'iconToggles.saveBrightness'
Check ($code -match 'ApplyDimming\s*=\s*ApplyDimmingIcon\.IsChecked == true') 'iconToggles.saveDimming'
# The icon row must match the 22 px checkbox row in the other columns.
Check ($xaml -match 'Orientation="Horizontal"[^>]*Height="22"[^>]*Margin="0,0,0,6"') 'iconToggles.iconRowHeight'

Check ($xaml.Contains('Height="230"')) 'iconToggles.compactWindowHeight'
Check ($xaml.Contains('Margin="0,6,0,0"')) 'iconToggles.compactButtonMargin'
Check (-not $xaml.Contains('Height="*"')) 'iconToggles.noSqueezedRow'
Check ($xaml -match 'ApplySchemeCheck[^>]*Height="22"' -and $xaml -match 'ApplyIconsCheck[^>]*Height="22"' -and $xaml -match 'ApplyWindowsCheck[^>]*Height="22"') 'iconToggles.alignedCheckRows'

Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
