. "$PSScriptRoot\Verify-Lib.ps1"

$xaml = Src 'ProfileDialog.xaml'
$code = Src 'ProfileDialog.xaml.cs'

# Russian literals are assembled from Unicode code points (ASCII-only .ps1).
$schemeWord = U @(1057,1091,1077,1084,1070)
$iconsWord = U @(1047,1085,1070,1095,1082,1080)
$windowsWord = U @(1054,1082,1085,1070)
$hint = U @(1042,1099,1073,1077,1088,1080,1090,1077,32,1088,1072,1089,1082,1083,1072,1076,1082,1091)
$profileWord = U @(1055,1088,1086,1092,1080,1083,1100)

Check (
  -not $xaml.Contains('ApplySchemeCheck') -and
  -not $xaml.Contains('ApplyIconsCheck') -and
  -not $xaml.Contains('ApplyWindowsCheck')
) 'pd.noCheckBoxes'

Check ($xaml.Contains('Title="' + $profileWord + '"')) 'pd.title'
Check ([regex]::IsMatch($xaml, 'Width="500"')) 'pd.windowWidth'
Check ($xaml.Contains('Text="' + $hint + '"')) 'pd.hintText'
Check ([regex]::IsMatch($xaml, 'Height="178"')) 'pd.windowHeight178'
Check ([regex]::IsMatch($xaml, '<Grid Margin="8">')) 'pd.outerMargin8'
Check ([regex]::IsMatch($xaml, 'x:Name="NameBox" Width="350"')) 'pd.nameBox350'
Check ([regex]::IsMatch($xaml, 'StackPanel Grid.Row="0"[^>]*Margin="0,0,0,8"') -and
       [regex]::IsMatch($xaml, 'TextBox x:Name="NameBox" Width="350"')) 'pd.nameRowMargin8'

$colMatches = [regex]::Matches($xaml, '<ColumnDefinition Width="([^"]+)"/>')
$fixedCols = $false
if ($colMatches.Count -ge 5) {
  $fixedCols = $colMatches[0].Groups[1].Value -eq '196' -and
               $colMatches[1].Groups[1].Value -eq '12' -and
               $colMatches[2].Groups[1].Value -eq '124' -and
               $colMatches[3].Groups[1].Value -eq '12' -and
               $colMatches[4].Groups[1].Value -eq '124'
}
Check $fixedCols 'pd.spacerColumns'
Check ([regex]::IsMatch($xaml, 'x:Name="ApplyBrightnessIcon"[^>]*Margin="0,0,8,0"') -and
       [regex]::IsMatch($xaml, 'x:Name="ApplyDimmingIcon"[^>]*Margin="0,0,8,0"')) 'pd.toggleMargins8'
Check ([regex]::IsMatch($xaml, 'Text="' + $hint + '"[^>]*Margin="0,0,0,8"')) 'pd.hintMargin8'
Check ([regex]::Matches($xaml, 'Margin="0,0,0,0"').Count -ge 3) 'pd.comboMargins0'

Check (-not $xaml.Contains('x:Key="AccentButton"') -and
       -not $xaml.Contains('Style="{StaticResource AccentButton}"')) 'pd.noAccentOk'
Check ($xaml.Contains('x:Name="SchemeChevron"') -and
       $xaml.Contains('Data="M0,0 L4,4 L8,0"') -and
       $xaml.Contains('IsHitTestVisible="False"')) 'pd.schemeChevron'
Check (-not $xaml.Contains('Content="' + [string][char]1071 + [string][char]1072 + [string][char]1088 + [string][char]1077 + [string][char]1085 + [string][char]1080 + [string][char]1077 + '"')) 'pd.noSunMoonCaptions'

$sun = $xaml.IndexOf('ApplyBrightnessIcon')
$moon = $xaml.IndexOf('ApplyDimmingIcon')
$list = $xaml.IndexOf('x:Name="SchemeList"')
Check ($sun -ge 0 -and $moon -gt $sun -and $list -gt $moon) 'pd.sunMoonBeforeScheme'

Check ($code.Contains('static void Fill(ComboBox box, NameKind kind, IEnumerable<string> names, string selected, string category)')) 'pd.fillSignature'
Check ($code.Contains('UpdateCategoryForeground(box)') -and
       $code.Contains('SelectionChanged') -and
       $code.Contains('FgDim') -and
       $code.Contains('"Fg"')) 'pd.categoryForeground'

Check (($code.Contains('Content = category') -or $code.Contains('Content = new MarkedName(NameKind.None, category)')) -and $code.Contains('Tag = ProfileStore.None')) 'pd.categoryFirst'
Check ($code.Contains('ApplyScheme = Pick(SchemeList) != ProfileStore.None') -and
       $code.Contains('ApplyIcons = Pick(IconsList) != ProfileStore.None') -and
       $code.Contains('ApplyWindows = Pick(WindowsList) != ProfileStore.None')) 'pd.applyFromPick'
Check ($code.Contains('editing.applyScheme ? editing.scheme : ProfileStore.None') -and
       $code.Contains('editing.applyIcons ? editing.icons : ProfileStore.None') -and
       $code.Contains('editing.applyWindows ? editing.windows : ProfileStore.None')) 'pd.editingFlags'
Check (-not $code.Contains('ApplySchemeCheck') -and
       -not $code.Contains('ApplyIconsCheck') -and
       -not $code.Contains('ApplyWindowsCheck')) 'pd.codeNoCheckBoxes'
Check ($code.Contains('Fill(SchemeList, NameKind.Scheme, schemes,') -and
       $code.Contains('schemeWord') -and
       $code.Contains('iconsWord') -and
       $code.Contains('windowsWord')) 'pd.fillCategoryNames'

Finalize
