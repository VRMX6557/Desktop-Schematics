. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$fail = 0

# Stage 125 / decision 7B: segmented "Separate | Profile" control over the hidden ModeCombo state holder.
$common = Src 'Themes/Common.xaml'
$hk = Src 'HotkeyDialog.xaml'
$ev = Src 'EventDialog.xaml'
$hkCs = Src 'HotkeyDialog.xaml.cs'
$evCs = Src 'EventDialog.xaml.cs'

Check ($common.Contains('x:Key="SegmentLeft"') -and $common.Contains('x:Key="SegmentRight"')) 'segment.styles'
foreach ($x in @($hk, $ev)) {
  Check ($x.Contains('x:Name="ModeSeparateButton"') -and $x.Contains('x:Name="ModeProfileButton"')) 'segment.buttons'
  Check ($x.Contains('Style="{StaticResource SegmentLeft}"') -and $x.Contains('Style="{StaticResource SegmentRight}"')) 'segment.buttonStyles'
  Check ($x.Contains('x:Name="ModeCombo" Width="120" Height="28" Visibility="Collapsed"')) 'segment.modeComboHidden'
}
Check ($hkCs.Contains('ModeCombo.SelectedIndex = sender == ModeProfileButton ? 1 : 0;') -and $evCs.Contains('ModeCombo.SelectedIndex = sender == ModeProfileButton ? 1 : 0;')) 'segment.setIndex'
Check ($hkCs.Contains('ModeProfileButton.IsChecked = ModeCombo.SelectedIndex == 1;') -and $evCs.Contains('ModeProfileButton.IsChecked = ModeCombo.SelectedIndex == 1;')) 'segment.syncProfile'
Check ($hkCs.Contains('ModeSeparateButton.IsChecked = ModeCombo.SelectedIndex == 0;') -and $evCs.Contains('ModeSeparateButton.IsChecked = ModeCombo.SelectedIndex == 0;')) 'segment.syncSeparate'

Write-Output ('HARNESS_FAIL=' + $fail)
exit $fail
