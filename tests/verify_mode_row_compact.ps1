. "$PSScriptRoot\Verify-Lib.ps1"

# Compact mode row: source-level harness (ASCII-only .ps1).
$evXaml = Src 'EventDialog.xaml'
$hkXaml = Src 'HotkeyDialog.xaml'
$evCs = Src 'EventDialog.xaml.cs'
$hkCs = Src 'HotkeyDialog.xaml.cs'

$modeLabel = U @(1056,1077,1078,1080,1084,58)
$modeRowLabel = 'Content="' + $modeLabel + '" Margin="0,0,6,4"'
Check (-not $evXaml.Contains($modeRowLabel) -and -not $hkXaml.Contains($modeRowLabel)) 'mode.noModeLabel'

$evGrid = $evXaml.Contains('Grid.Row="10" Grid.ColumnSpan="3"') -and -not $evXaml.Contains('x:Name="SeparatePanel"')
$evGrid = $evGrid -and $evXaml.Contains('Grid.Column="0" x:Name="ModeCombo"')
$evGrid = $evGrid -and $evXaml.Contains('Grid.Column="2" x:Name="PresetCombo"')
$evGrid = $evGrid -and $evXaml.Contains('Grid.Column="4" x:Name="IconCombo"')
$evGrid = $evGrid -and $evXaml.Contains('Grid.Column="6" x:Name="WindowCombo"')
Check $evGrid 'mode.eventGrid'

Check ($evXaml.Contains('Grid.Column="2" Grid.ColumnSpan="5" x:Name="ProfileCombo"') -and $evXaml.Contains('x:Name="ProfileCombo" Width="230" Height="28"')) 'mode.eventProfileCombo'

$hkGrid = $hkXaml.Contains('Grid.Row="3" Grid.ColumnSpan="3"') -and -not $hkXaml.Contains('x:Name="SeparatePanel"')
$hkGrid = $hkGrid -and $hkXaml.Contains('Grid.Column="0" x:Name="ModeCombo"')
$hkGrid = $hkGrid -and $hkXaml.Contains('Grid.Column="2" x:Name="PresetCombo"')
$hkGrid = $hkGrid -and $hkXaml.Contains('Grid.Column="4" x:Name="IconCombo"')
$hkGrid = $hkGrid -and $hkXaml.Contains('Grid.Column="6" x:Name="WindowCombo"')
Check $hkGrid 'mode.hotkeyGrid'

$separateAssignments = $evCs.Contains('PresetCombo.Visibility = separateVisibility') -and $evCs.Contains('IconCombo.Visibility = separateVisibility') -and $evCs.Contains('WindowCombo.Visibility = separateVisibility')
Check ($separateAssignments -and $evCs.Contains('bool profileMode = ModeCombo.SelectedIndex == 1;')) 'mode.eventSeparateVisibility'

Check ($evCs.Contains('ProfileCombo.Visibility = profileMode ? Visibility.Visible : Visibility.Collapsed;') -and $evCs.Contains('ProfilePanel.Visibility = profileMode ? Visibility.Visible : Visibility.Collapsed;')) 'mode.eventProfileVisibility'

$hkVisibility = $hkCs.Contains('PresetCombo.Visibility = separateVisibility') -and $hkCs.Contains('IconCombo.Visibility = separateVisibility') -and $hkCs.Contains('WindowCombo.Visibility = separateVisibility')
Check ($hkVisibility -and $hkCs.Contains('ProfilePanel.Visibility = profileMode ? Visibility.Visible : Visibility.Collapsed;')) 'mode.hotkeyVisibility'

$evPreset = $evXaml.Contains('SelectionChanged="PresetCombo_SelectionChanged"') -and $evCs.Contains('void PresetCombo_SelectionChanged')
$hkPreset = $hkXaml.Contains('SelectionChanged="PresetCombo_SelectionChanged"') -and $hkCs.Contains('void PresetCombo_SelectionChanged')
Check ($evPreset -and $hkPreset) 'mode.presetHandler'

function CountNeedle([string]$text, [string]$needle) {
  $n = 0; $idx = 0
  while (($idx = $text.IndexOf($needle, $idx)) -ge 0) { $n++; $idx += $needle.Length }
  return $n
}
$evWidths = (CountNeedle $evXaml 'Width="112"') -ge 3 -and $evXaml.Contains('x:Name="ModeCombo" Width="120"')
$hkWidths = (CountNeedle $hkXaml 'Width="112"') -ge 3 -and $hkXaml.Contains('x:Name="ModeCombo" Width="120"')
Check ($evWidths -and $hkWidths) 'mode.widthsFit'

Finalize
