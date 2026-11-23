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

# 4a. Compact Apply button; checkboxes centered in the remaining space.
$applyBlock = Slice $tabProfiles '<StackPanel Grid.Row="1"' '</Grid>'
$applyBtn = TagOf $main 'x:Name="BtnProfileApply"'
Check ($applyBlock.Contains('<Grid>') -and $applyBlock.Contains('ColumnDefinition Width="100"') -and $applyBlock.Contains('HorizontalAlignment="Center"') -and $applyBtn.Contains('Width="100"') -and -not $applyBtn.Contains('HorizontalAlignment="Stretch"')) 'ui.applyCompact'

# 5. Hotkey dialog: labels and combo boxes share the same left edge.
$hotSeparate = Slice $hotkey 'x:Name="SeparatePanel"' '</StackPanel>'
Check ($hotSeparate.Length -gt 0 -and -not $hotSeparate.Contains('Margin="6,0,') -and -not $hotSeparate.Contains('Margin="0,0,6,0"')) 'ui.hotkeyAlign'

# 6. Event dialog: same alignment in the Separate mode.
$evtSeparate = Slice $eventDlg 'x:Name="SeparatePanel"' '</StackPanel>'
Check ($evtSeparate.Length -gt 0 -and -not $evtSeparate.Contains('Margin="6,0,') -and -not $evtSeparate.Contains('Margin="0,0,6,0"')) 'ui.eventAlign'

# 7. Event dialog: the Profile label and the list are on one horizontal row.
$evtProfile = Slice $eventDlg 'x:Name="ProfilePanel"' 'Grid.Row="13"'
$iHorizontal = $evtProfile.IndexOf('<StackPanel Orientation="Horizontal">')
$iLabel = $evtProfile.IndexOf('Content="' + $profileLabel + '"')
$iCombo = $evtProfile.IndexOf('x:Name="ProfileCombo"')
Check ($iHorizontal -ge 0 -and $iLabel -gt $iHorizontal -and $iCombo -gt $iLabel -and $evtProfile.Contains('VerticalAlignment="Center"')) 'ui.eventProfileInline'

# 8. The Presets stub tab and its empty partial class are gone.
$presetsFile = Join-Path (Join-Path (Split-Path -Parent $PSScriptRoot) 'Desktop Schematics') 'MainWindow.Presets.cs'
Check (-not $main.Contains('Header="' + $presets + '"') -and -not (Test-Path -LiteralPath $presetsFile) -and -not $csproj.Contains('MainWindow.Presets.cs')) 'ui.noPresetsTab'

# 9. The Schemas tab is renamed; the localization pair already exists.
Check ($main.Contains('Header="' + $schemes + '"') -and -not $main.Contains('Header="' + $schemaOld + '"') -and $settings.Contains('{ "' + $schemes + '", "Schemes" }')) 'ui.schemesTabRename'

# 10/11. With an explicit Width, Stretch centers the combo in its Grid cell.
# The three combo boxes must be explicitly left-aligned to match their labels.
function CheckCombosLeft([string]$text, [string]$name) {
  $part = Slice $text 'x:Name="SeparatePanel"' '</StackPanel>'
  $ok = $part.Length -gt 0
  foreach ($combo in @('PresetCombo', 'IconCombo', 'WindowCombo')) {
    $tag = TagOf $part ('x:Name="' + $combo + '"')
    $ok = $ok -and $tag.Contains('HorizontalAlignment="Left"')
  }
  Check $ok $name
}
CheckCombosLeft $hotkey 'ui.hotkeyComboLeft'
CheckCombosLeft $eventDlg 'ui.eventComboLeft'

# 12/13. Fixed 150/12/150/12/150 columns inside a 518px dialog.
function CheckSpacing([string]$text, [string]$name) {
  $part = Slice $text 'x:Name="SeparatePanel"' 'x:Name="ProfilePanel"'
  $ok = $part.Length -gt 0 -and $text.Contains('Width="518" SizeToContent="Height"')
  $ok = $ok -and ([regex]::Matches($part, '<ColumnDefinition Width="150"/>').Count -eq 3)
  $ok = $ok -and ([regex]::Matches($part, '<ColumnDefinition Width="12"/>').Count -eq 2)
  foreach ($col in @('0', '2', '4')) {
    $ok = $ok -and ([regex]::Matches($part, '<Label[^>]*Grid.Column="' + $col + '"').Count -eq 1)
  }
  $ok = $ok -and ([regex]::Matches($part, '<Label[^>]*Grid.Column="1"').Count -eq 0)
  $ok = $ok -and ([regex]::Matches($part, '<Label[^>]*Grid.Column="3"').Count -eq 0)
  $combos = @(@('PresetCombo', '0'), @('IconCombo', '2'), @('WindowCombo', '4'))
  foreach ($pair in $combos) {
    $tag = TagOf $part ('x:Name="' + $pair[0] + '"')
    $ok = $ok -and $tag.Contains('Grid.Column="' + $pair[1] + '"')
  }
  Check $ok $name
}
CheckSpacing $hotkey 'ui.hotkeySpacing'
CheckSpacing $eventDlg 'ui.eventSpacing'

# 14/15. Vertical gap under the Mode row: 8px in both dialogs.
function CheckVerticalGap([string]$text, [string]$name) {
  $tag = TagOf $text 'x:Name="SeparatePanel"'
  Check ($tag.Contains('Margin="0,4,0,0"')) $name
}
CheckVerticalGap $hotkey 'ui.hotkeyVerticalGap'
CheckVerticalGap $eventDlg 'ui.eventVerticalGap'

Finalize
