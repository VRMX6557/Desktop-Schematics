# RED/GREEN harness: per-profile display apply toggles.
# Pure ASCII; Russian strings are assembled by U() when needed.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0
$xaml = try { Src 'MainWindow.xaml' } catch { '' }
$dlgXaml = try { Src 'ProfileDialog.xaml' } catch { '' }
$dlgCode = try { Src 'ProfileDialog.xaml.cs' } catch { '' }
$code = try { Src 'MainWindow.Profiles.cs' } catch { '' }

# Icons next to the profile Apply button; checkboxes in a second row of the same frame.
Check ($xaml -match 'x:Name="BtnProfileApply"[\s\S]{0,700}x:Name="ProfileBrightnessToggle"') 'flags_profiles_ui.brightnessNearApply'
Check ($xaml -match 'x:Name="ProfileBrightnessToggle"[\s\S]{0,400}x:Name="ProfileDimmingToggle"') 'flags_profiles_ui.dimmingNearBrightness'
Check ($xaml -match 'x:Name="ProfileBrightnessToggle"[\s\S]{0,300}ToolTip=') 'flags_profiles_ui.brightnessTooltip'
Check ($xaml -match 'x:Name="ProfileDimmingToggle"[\s\S]{0,300}ToolTip=') 'flags_profiles_ui.dimmingTooltip'
Check ($xaml -match '<Grid.RowDefinitions>\s*<RowDefinition Height="Auto"/>\s*<RowDefinition Height="Auto"/>[\s\S]{0,3000}ApplySchemeCheck') 'flags_profiles_ui.twoRows'
Check ($xaml -match 'Grid.Row="1"[\s\S]{0,300}ApplySchemeCheck[\s\S]{0,500}ApplyWindowsCheck') 'flags_profiles_ui.checkboxSecondRow'

# Profile dialog exposes both flags.
Check ($dlgXaml -match 'x:Name="ApplyBrightnessCheck"') 'flags_profiles_ui.dialogBrightnessCheck'
Check ($dlgXaml -match 'x:Name="ApplyDimmingCheck"') 'flags_profiles_ui.dialogDimmingCheck'
Check ($dlgCode -match 'public bool ApplyBrightness = true;') 'flags_profiles_ui.resultBrightness'
Check ($dlgCode -match 'public bool ApplyDimming = true;') 'flags_profiles_ui.resultDimming'
Check ($dlgCode -match 'ApplyBrightnessCheck\.IsChecked\s*=\s*editing\.ApplyBrightness') 'flags_profiles_ui.dialogLoadBrightness'
Check ($dlgCode -match 'ApplyDimmingCheck\.IsChecked\s*=\s*editing\.ApplyDimming') 'flags_profiles_ui.dialogLoadDimming'
Check ($dlgCode -match 'ApplyBrightness\s*=\s*ApplyBrightnessCheck\.IsChecked == true') 'flags_profiles_ui.dialogSaveBrightness'
Check ($dlgCode -match 'ApplyDimming\s*=\s*ApplyDimmingCheck\.IsChecked == true') 'flags_profiles_ui.dialogSaveDimming'

# List selection, toggles, duplicate, edit and apply path.
Check ($code -match 'ProfileBrightnessToggle\.IsChecked\s*=\s*p\s*!=\s*null\s*&&\s*p\.ApplyBrightness') 'flags_profiles_ui.loadBrightnessFlag'
Check ($code -match 'ProfileDimmingToggle\.IsChecked\s*=\s*p\s*!=\s*null\s*&&\s*p\.ApplyDimming') 'flags_profiles_ui.loadDimmingFlag'
Check ($code -match 'void ProfileBrightnessToggle_Click') 'flags_profiles_ui.brightnessHandler'
Check ($code -match 'void ProfileDimmingToggle_Click') 'flags_profiles_ui.dimmingHandler'
Check ($code -match 'p\.applyBrightness\s*=\s*ProfileBrightnessToggle\.IsChecked == true') 'flags_profiles_ui.saveBrightnessFlag'
Check ($code -match 'p\.applyDimming\s*=\s*ProfileDimmingToggle\.IsChecked == true') 'flags_profiles_ui.saveDimmingFlag'
Check ($code -match 'applyBrightness\s*=\s*p\.applyBrightness[\s\S]{0,150}applyDimming\s*=\s*p\.applyDimming') 'flags_profiles_ui.duplicateFlags'
Check ($code -match 'target\.applyBrightness\s*=\s*dlg\.Chosen\.ApplyBrightness') 'flags_profiles_ui.editBrightness'
Check ($code -match 'target\.applyDimming\s*=\s*dlg\.Chosen\.ApplyDimming') 'flags_profiles_ui.editDimming'
Check ($code -match 'App\.ApplyBinding\(scheme, icons, windows,[\s\S]{0,80}p\.ApplyBrightness, p\.ApplyDimming') 'flags_profiles_ui.applyFlagsPassed'

Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
