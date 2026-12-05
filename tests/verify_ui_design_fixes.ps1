. "$PSScriptRoot\Verify-Lib.ps1"

# Slice of text from the first occurrence of $from up to (not including) $to.
function Slice([string]$text, [string]$from, [string]$to) {
  $i = $text.IndexOf($from)
  if ($i -lt 0) { return '' }
  $j = $text.IndexOf($to, $i)
  if ($j -lt 0) { return $text.Substring($i) }
  return $text.Substring($i, $j - $i)
}

# The opening tag that contains the given x:Name.
function TagOf([string]$text, [string]$name) {
  $i = $text.IndexOf($name)
  if ($i -lt 0) { return '' }
  $j = $text.IndexOf('>', $i)
  if ($j -lt 0) { return $text.Substring($i) }
  return $text.Substring($i, $j - $i + 1)
}

$main = Src 'MainWindow.xaml'
$hotkey = Src 'HotkeyDialog.xaml'
$eventDlg = Src 'EventDialog.xaml'
$settings = Src 'Settings.cs'
$csproj = Src 'MonitorPresets.csproj'
$previewHelper = Src 'PreviewHelper.cs'

$create = U(1057,1086,1079,1076,1072,1090,1100)
$presets = U(1055,1088,1077,1089,1077,1090,1099)
$schemaOld = U(1057,1093,1077,1084,1072)
$schemes = U(1057,1093,1077,1084,1099)
$profileLabel = U(1055,1088,1086,1092,1080,1083,1100,58)
$profilesTabName = U(1055,1088,1086,1092,1080,1083,1080)
$watermark = U(1057,1085,1080,1084,1086,1082,32,1082,1086,1085,1092,1080,1075,1091,1088,1072,1094,1080,1080,32,1089,1093,1077,1084,1099,32,1086,1090,1089,1091,1090,1089,1090,1074,1091,1077,1090)

# 1. Profile cards: local ItemContainerStyle, no Margin="4" on the card.
$profiles = Slice $main 'x:Name="ProfilesList"' '</ListBox>'
$cardTag = TagOf $main 'x:Name="ProfileCard"'
Check ($profiles.Contains('<ListBox.ItemContainerStyle>') -and $profiles.Contains('TargetType="ListBoxItem"') -and -not $cardTag.Contains('Margin="4"')) 'ui.profileCardStyle'

# 2. The Create button is a standalone button right after the profiles list.
$profBlock = Slice $main 'x:Name="ProfilesList"' '<StackPanel Grid.Row="1"'
$listEnd = $profBlock.LastIndexOf('</ListBox>')
$newPos = $profBlock.IndexOf('x:Name="BtnProfileNew"')
Check ($listEnd -ge 0 -and $newPos -gt $listEnd -and $profBlock.Contains('Content="' + $create + '"')) 'ui.createLast'

# 3. The missing-snapshot watermark moves to the bottom-right of the preview canvas.
Check ($previewHelper.Contains('Canvas.SetRight(watermark, 8)') -and $previewHelper.Contains('Canvas.SetBottom(watermark, 8)') -and $previewHelper.Contains($watermark)) 'ui.captionBottomRight'

# 4. The Apply block is flush with the bottom of the preview.
$tabProfiles = Slice $main ('Header="' + $profilesTabName + '"') ('Header="' + $schemes + '"')
Check ($tabProfiles.Contains('<Grid Grid.Column="0" Margin="0,0,10,0">') -and -not $tabProfiles.Contains('Margin="0,0,10,8"')) 'ui.applyAlign'

# 4a. Compact Apply button; icon toggles sit next to it with a small gap.
$applyBlock = Slice $tabProfiles '<StackPanel Grid.Row="1"' '</Grid>'
$applyBtn = TagOf $main 'x:Name="BtnProfileApply"'
$iconGrid = Slice $applyBlock '<Grid Grid.Column="1" VerticalAlignment="Center">' '</Grid>'
$equalGaps = (([regex]::Matches($iconGrid, '<ColumnDefinition Width="\*"/>')).Count -eq 2) -and (([regex]::Matches($iconGrid, '<ColumnDefinition Width="8"/>')).Count -eq 4)
Check ($applyBlock.Contains('<Grid>') -and $applyBlock.Contains('ColumnDefinition Width="100"') -and $applyBlock.Contains('HorizontalAlignment="Left"') -and $equalGaps -and $applyBtn.Contains('Width="100"') -and -not $applyBtn.Contains('HorizontalAlignment="Stretch"')) 'ui.applyCompact'

# 5/6. Compact mode row: no stray left margins in either dialog.
$hotModeRow = Slice $hotkey '<Grid Grid.Row="3"' 'x:Name="ProfilePanel"'
$eventModeRow = Slice $eventDlg '<Grid Grid.Row="10"' 'x:Name="ProfilePanel"'
Check ($hotModeRow.Length -gt 0 -and -not $hotModeRow.Contains('Margin="6,0,') -and -not $hotModeRow.Contains('Margin="0,0,6,0"')) 'ui.hotkeyAlign'
Check ($eventModeRow.Length -gt 0 -and -not $eventModeRow.Contains('Margin="6,0,') -and -not $eventModeRow.Contains('Margin="0,0,6,0"')) 'ui.eventAlign'

# 7. Event dialog: profile picker is inline with the mode, without a separate label.
$evtProfile = Slice $eventDlg 'x:Name="ProfilePanel"' 'Grid.Row="13"'
$profileComboTag = Slice $eventModeRow '<ComboBox Grid.Column="2" Grid.ColumnSpan="5" x:Name="ProfileCombo"' '</Grid>'
$modeRowHasCombo = $eventModeRow.Contains('x:Name="ModeCombo"') -and $profileComboTag.Contains('Grid.Column="2" Grid.ColumnSpan="5"') -and $profileComboTag.Contains('Visibility="Collapsed"')
$profileRowClean = $evtProfile.Length -gt 0 -and -not $evtProfile.Contains('Content="' + $profileLabel + '"') -and -not $evtProfile.Contains('x:Name="ProfileCombo"')
Check ($modeRowHasCombo -and $profileRowClean) 'ui.eventProfileInline'

# 8. The Presets stub tab and its empty partial class are gone.
$presetsFile = Join-Path (Join-Path (Split-Path -Parent $PSScriptRoot) 'Desktop Schematics') 'MainWindow.Presets.cs'
Check (-not $main.Contains('Header="' + $presets + '"') -and -not (Test-Path -LiteralPath $presetsFile) -and -not $csproj.Contains('MainWindow.Presets.cs')) 'ui.noPresetsTab'

# 9. The Schemas tab is renamed; the localization pair already exists.
Check ($main.Contains('Header="' + $schemes + '"') -and -not $main.Contains('Header="' + $schemaOld + '"') -and $settings.Contains('{ "' + $schemes + '", "Schemes" }')) 'ui.schemesTabRename'

# 10/11. The four combo boxes are explicitly left-aligned in the compact row.
function CheckCombosLeft([string]$part, [string]$name) {
  $ok = $part.Length -gt 0
  foreach ($combo in @('ModeCombo', 'PresetCombo', 'IconCombo', 'WindowCombo')) {
    $tag = TagOf $part ('x:Name="' + $combo + '"')
    $ok = $ok -and $tag.Contains('HorizontalAlignment="Left"')
  }
  Check $ok $name
}
CheckCombosLeft $hotModeRow 'ui.hotkeyComboLeft'
CheckCombosLeft $eventModeRow 'ui.eventComboLeft'

# 12/13. Fixed 120/6/112/6/112/6/112 columns inside a 518px dialog.
function CheckSpacing([string]$part, [string]$text, [string]$name) {
  $ok = $part.Length -gt 0 -and $text.Contains('Width="518" SizeToContent="Height"')
  $ok = $ok -and ([regex]::Matches($part, '<ColumnDefinition Width="112"/>').Count -eq 3)
  $ok = $ok -and ([regex]::Matches($part, '<ColumnDefinition Width="6"/>').Count -eq 3)
  $ok = $ok -and ([regex]::Matches($part, '<ColumnDefinition Width="120"/>').Count -eq 1)
  $combos = @(@('ModeCombo', '0'), @('PresetCombo', '2'), @('IconCombo', '4'), @('WindowCombo', '6'))
  foreach ($pair in $combos) {
    $ok = $ok -and [regex]::IsMatch($part, 'Grid.Column="' + $pair[1] + '" x:Name="' + $pair[0] + '"')
  }
  Check $ok $name
}
CheckSpacing $hotModeRow $hotkey 'ui.hotkeySpacing'
CheckSpacing $eventModeRow $eventDlg 'ui.eventSpacing'

# 14/15. The separate panel is gone; the mode row holds all four combos.
Check (-not $hotkey.Contains('x:Name="SeparatePanel"') -and $hotkey.Contains('<Grid Grid.Row="3"')) 'ui.hotkeyVerticalGap'
Check (-not $eventDlg.Contains('x:Name="SeparatePanel"') -and $eventDlg.Contains('<Grid Grid.Row="10"')) 'ui.eventVerticalGap'

Finalize
