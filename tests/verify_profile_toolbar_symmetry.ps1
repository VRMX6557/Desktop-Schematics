# RED/GREEN harness: profile toolbar uses an even 8 px rhythm (approved variant A).
# Pure ASCII; Russian strings are assembled by U() when needed.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$fail = 0

$xaml = Src 'MainWindow.xaml'

Check ($xaml -match 'BorderBrush="\{StaticResource Accent\}" BorderThickness="1"\s+CornerRadius="3" Padding="6"') 'toolbar.borderPadding6'
Check ($xaml -match 'BtnProfileApply[\s\S]{0,500}Margin="8,0,0,0"') 'toolbar.iconGroupGap8'
Check ($xaml -match 'ProfileSchemeToggle[\s\S]{0,400}Margin="0,0,8,0"') 'toolbar.schemeGap8'
Check ($xaml -match 'ProfileIconsToggle[\s\S]{0,400}Margin="0,0,8,0"') 'toolbar.iconsGap8'
Check ($xaml -match 'ProfileWindowsToggle[\s\S]{0,400}Margin="0,0,8,0"') 'toolbar.windowsGap8'
Check ($xaml -match 'ProfileBrightnessToggle[\s\S]{0,400}Margin="0,0,8,0"') 'toolbar.brightnessGap8'
Check ($xaml -match 'ProfileDimmingToggle[\s\S]{0,400}Margin="0"') 'toolbar.noTrailingGap'
Check ($xaml.Contains('<Setter Property="Margin" Value="0,0,6,0"/>')) 'toolbar.sharedStylesUntouched'
Check ($xaml -match 'BtnApplyScheme[\s\S]{0,200}Margin="0,0,6,0"') 'toolbar.schemePanelUntouched'

Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
