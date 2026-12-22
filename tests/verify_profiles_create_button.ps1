. "$PSScriptRoot\Verify-Lib.ps1"

# Slice of text from the first occurrence of $from up to (not including) $to.
function Slice([string]$text, [string]$from, [string]$to) {
  $i = $text.IndexOf($from)
  if ($i -lt 0) { return '' }
  $j = $text.IndexOf($to, $i)
  if ($j -lt 0) { return $text.Substring($i) }
  return $text.Substring($i, $j - $i)
}

$xaml = Src 'MainWindow.xaml'
$code = Src 'MainWindow.Profiles.cs'

# Profiles tab region: from the Profiles ListBox up to the Apply panel.
$profiles = Slice $xaml 'x:Name="ProfilesList"' '<StackPanel Grid.Row="1"'
$itemTemplate = Slice $profiles '<ListBox.ItemTemplate>' '</ListBox.ItemTemplate>'
$i = $profiles.IndexOf('</ListBox>')
$between = if ($i -ge 0) { $profiles.Substring($i) } else { '' }

Check ($xaml -notmatch 'IsNew') 'profiles.noIsNewXaml'
Check ($code -notmatch 'IsNew = true') 'profiles.noIsNewCode'
Check ($profiles -notmatch 'DataTrigger') 'profiles.noIsNewTrigger'
Check ($itemTemplate.Contains('ProfileCard') -and $itemTemplate.Contains('DisplayName')) 'profiles.cardKept'
Check (-not $itemTemplate.Contains('<Button')) 'profiles.noButtonInTemplate'
Check ($between.Contains('x:Name="BtnProfileNew"') -and $between.Contains('Click="BtnProfileNew_Click"')) 'profiles.outsideList'
Check ($between.Contains('Margin="7,4,0,0"') -and -not $between.Contains('Padding="') -and -not $between.Contains('FontSize=')) 'profiles.margin'
Check ($between.Contains('DynamicResource') -and -not $between.Contains('StaticResource')) 'profiles.dynamicResources'
Check ($code.Contains('BtnProfileNew_Click') -and $code.Contains('EditProfile(null)')) 'profiles.handler'

Finalize
