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

$create = U(1057,1086,1079,1076,1072,1090,1100)
$presets = U(1055,1088,1077,1089,1077,1090,1099)
$schemaOld = U(1057,1093,1077,1084,1072)
$schemes = U(1057,1093,1077,1084,1099)
$profileLabel = U(1055,1088,1086,1092,1083,1080,1100,58)

# 1. Profile cards: local ItemContainerStyle, no Margin="4" on the card.
$profiles = Slice $main 'x:Name="ProfilesList"' '</ListBox>'
$cardTag = TagOf $main 'x:Name="ProfileCard"'
Check ($profiles.Contains('<ListBox.ItemContainerStyle>') -and $profiles.Contains('TargetType="ListBoxItem"') -and -not $cardTag.Contains('Margin="4"')) 'ui.profileCardStyle'

# 2. The Create button stays the last item inside the profiles template.
$iCard = $profiles.IndexOf('x:Name="ProfileCard"')
$iNew = $profiles.IndexOf('x:Name="BtnProfileNew"')
$iTplEnd = $profiles.IndexOf('</DataTemplate>')
Check ($iCard -ge 0 -and $iNew -gt $iCard -and $iTplEnd -gt $iNew -and $profiles.Contains('Content="' + $create + '"')) 'ui.createLast'

# 3. The missing-snapshot caption moves to the bottom-right of the preview.
$captionTag = TagOf $main 'x:Name="ProfilePreviewCaption"'
Check ($captionTag.Contains('HorizontalAlignment="Right"') -and $captionTag.Contains('VerticalAlignment="Bottom"')) 'ui.captionBottomRight'

# 4. The Apply block is flush with the bottom of the preview.
Check ($main.Contains('<Grid Grid.Column="0" Margin="0,0,10,0">') -and -not $main.Contains('Margin="0,0,10,8"')) 'ui.applyAlign'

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

Finalize
