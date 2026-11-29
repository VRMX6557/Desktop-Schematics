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
Check ([regex]::IsMatch($xaml, 'x:Name="NameBox" Width="300"')) 'pd.nameBox'

$colMatches = [regex]::Matches($xaml, '<ColumnDefinition Width="([^"]+)"/>')
$ratioOk = $false
if ($colMatches.Count -ge 3) {
  $ratioOk = $colMatches[0].Groups[1].Value -eq '1.15*' -and
             $colMatches[1].Groups[1].Value -eq '1*' -and
             $colMatches[2].Groups[1].Value -eq '1*'
}
Check $ratioOk 'pd.columnRatios'

$sun = $xaml.IndexOf('ApplyBrightnessIcon')
$moon = $xaml.IndexOf('ApplyDimmingIcon')
$list = $xaml.IndexOf('x:Name="SchemeList"')
Check ($sun -ge 0 -and $moon -gt $sun -and $list -gt $moon) 'pd.sunMoonBeforeScheme'

Check ($code.Contains('static void Fill(ComboBox box, NameKind kind, IEnumerable<string> names, string selected, string category)')) 'pd.fillSignature'
Check ($code.Contains('Content = category') -and $code.Contains('Tag = ProfileStore.None')) 'pd.categoryFirst'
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
       $code.Contains('"' + $schemeWord + '")') -and
       $code.Contains('"' + $iconsWord + '")') -and
       $code.Contains('"' + $windowsWord + '")')) 'pd.fillCategoryNames'

Finalize
