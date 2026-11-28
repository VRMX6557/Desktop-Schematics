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

Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
