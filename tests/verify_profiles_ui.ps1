$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$fail = 0
$dir = Join-Path (Split-Path -Parent $PSScriptRoot) 'Desktop Schematics'
function ReadText([string]$path) {
  if (Test-Path -LiteralPath $path) { return [System.IO.File]::ReadAllText($path, [System.Text.Encoding]::UTF8) }
  return ''
}
$xaml = ReadText (Join-Path $dir 'MainWindow.xaml')
$code = ReadText (Join-Path $dir 'MainWindow.Profiles.cs')
$dx = ReadText (Join-Path $dir 'ProfileDialog.xaml')
$dc = ReadText (Join-Path $dir 'ProfileDialog.xaml.cs')
$compat = ReadText (Join-Path $dir 'Profiles.Compatibility.cs')
$profileLabel = U @(0x041F,0x0440,0x043E,0x0444,0x0438,0x043B,0x0438)
$dash = U @(0x2212)
$srcLabel = U @(0x041F,0x0440,0x043E,0x0444,0x0438,0x043B,0x044C,0x003A,0x0020)
$menuEdit = U @(0x0418,0x0437,0x043C,0x0435,0x043D,0x0438,0x0442,0x044C)
$menuDup = U @(0x0414,0x0443,0x0431,0x043B,0x0438,0x0440,0x043E,0x0432,0x0430,0x0442,0x044C)
$menuDel = U @(0x0423,0x0434,0x0430,0x043B,0x0438,0x0442,0x044C)

Check ($xaml.Contains('Header="' + $profileLabel + '"')) 'profiles.tabAdded'
Check ($xaml.Contains('x:Name="ProfilesList"')) 'profiles.listAndButtons'
Check ($code.Contains('BtnProfileNew_Click')) 'profiles.listAndButtons'
Check ($code.Contains('BtnProfileDuplicate_Click')) 'profiles.listAndButtons'
Check ($code.Contains('BtnProfileDelete_Click')) 'profiles.listAndButtons'
Check ($xaml.Contains('PreviewMouseRightButtonUp="ProfilesList_PreviewMouseRightButtonUp"')) 'profiles.cardContextMenu'
Check ([regex]::IsMatch($xaml, '(?s)x:Name="ProfilesList".*?<ListBox\.ContextMenu>.*?BtnProfileEdit_Click.*?BtnProfileDuplicate_Click.*?BtnProfileDelete_Click.*?</ListBox\.ContextMenu>')) 'profiles.cardContextMenu'
Check ($xaml.Contains('Header="' + $menuEdit + '" Click="BtnProfileEdit_Click"')) 'profiles.cardContextMenu'
Check ($xaml.Contains('Header="' + $menuDup + '" Click="BtnProfileDuplicate_Click"')) 'profiles.cardContextMenu'
Check ($xaml.Contains('Header="' + $menuDel + '" Click="BtnProfileDelete_Click"')) 'profiles.cardContextMenu'
Check (-not $xaml.Contains('x:Name="BtnProfileEdit"')) 'profiles.cardContextMenu'
Check (-not $xaml.Contains('x:Name="BtnProfileDuplicate"')) 'profiles.cardContextMenu'
Check (-not $xaml.Contains('x:Name="BtnProfileDelete"')) 'profiles.cardContextMenu'
Check ($xaml.Contains('x:Name="BtnProfileNew"')) 'profiles.cardContextMenu'
Check ($code.Contains('void ProfilesList_PreviewMouseRightButtonUp(')) 'profiles.cardContextMenu'
$framePos = $xaml.IndexOf('<Grid Grid.Column="0" Margin="0,0,10,0">')
$frameFrag = $xaml.Substring($framePos, [Math]::Min(900, $xaml.Length - $framePos))
Check ($frameFrag.Contains('BorderBrush="{DynamicResource BorderCol}"') -and -not $frameFrag.Contains('CornerRadius=') -and -not $frameFrag.Contains('Margin="2"') -and $frameFrag.Contains('Background="Transparent"') -and $frameFrag.Contains('BorderThickness="0"')) 'profiles.fieldFrame'
$listPos = $xaml.IndexOf('x:Name="ProfilesList"')
$listEnd = $xaml.IndexOf('</ListBox>', $listPos)
$newPos = $xaml.IndexOf('x:Name="BtnProfileNew"')
Check ($newPos -gt $listEnd) 'profiles.newOutsideList'
Check (-not [regex]::IsMatch($xaml, '(?s)x:Name="ProfilesList".*?DataTrigger Binding="\{Binding IsNew\}".*?</ListBox>')) 'profiles.newOutsideList'
Check (-not $code.Contains('IsNew')) 'profiles.newOutsideList'
Check (-not $code.Contains('it.IsNew')) 'profiles.newOutsideList'
Check (-not [regex]::IsMatch($code, 'public bool IsNew\s*\{')) 'profiles.noIsProperty'
$btnPos = $xaml.IndexOf('x:Name="BtnProfileNew"')
$btnFrag = $xaml.Substring($btnPos, [Math]::Min(500, $xaml.Length - $btnPos))
Check ($btnFrag.Contains('Margin="7,4,0,0"')) 'profiles.newButtonStyle'
Check (-not $btnFrag.Contains('Padding="')) 'profiles.newButtonStyle'
Check (-not $btnFrag.Contains('FontSize=')) 'profiles.newButtonStyle'
Check ($btnFrag.Contains('DynamicResource')) 'profiles.newButtonStyle'
Check (-not $btnFrag.Contains('StaticResource')) 'profiles.newButtonStyle'
Check (-not $btnFrag.Contains('Margin="0,0,0,6"')) 'profiles.newButtonStyle'
$applyPos = $xaml.IndexOf('x:Name="BtnProfileApply"')
$applyFrag = $xaml.Substring($applyPos, [Math]::Min(200, $xaml.Length - $applyPos))
Check (-not $applyFrag.Contains('Padding="') -and -not $applyFrag.Contains('FontSize=')) 'profiles.sameHeight'
$tabStart = $xaml.IndexOf('<TabItem Header="' + $profileLabel + '">')
$tabFrag = $xaml.Substring($tabStart, [Math]::Min(2200, $xaml.Length - $tabStart))
Check ($tabFrag.Contains('<ColumnDefinition Width="330"/>')) 'profiles.columnWidth'
Check ($xaml.Contains('x:Name="ProfilePreviewCanvas"')) 'profiles.previewPanel'
Check ($xaml.Contains('x:Name="ProfilePreviewImage"')) 'profiles.previewPanel'
Check ($xaml.Contains('x:Name="PreviewSchemeCheck"')) 'profiles.previewPanel'
Check ($xaml.Contains('x:Name="PreviewIconsCheck"')) 'profiles.previewPanel'
Check ($xaml.Contains('x:Name="PreviewWindowsCheck"')) 'profiles.previewPanel'
Check ($xaml.Contains('x:Name="PreviewOnlyPanel"') -and $xaml.IndexOf('x:Name="PreviewOnlyPanel"') -lt $xaml.IndexOf('x:Name="ProfilePreviewCanvas"') -and -not $xaml.Contains('Panel.ZIndex="1"')) 'profiles.previewOverlay'
Check (-not [regex]::IsMatch($xaml, '(?s)x:Name="ProfilePreviewCaption"[^>]*TextWrapping="Wrap"')) 'profiles.captionNoWrap'
Check (-not [regex]::IsMatch($xaml, '(?s)\{Binding Info\}"[^>]*TextWrapping="Wrap"')) 'profiles.infoNoWrap'
Check ($code.Contains('ProfilePreviewOnly(')) 'profiles.previewExclusive'
Check ([regex]::IsMatch($code, '(?s)ProfilePreviewOnly\(.*?PreviewSchemeCheck\.IsChecked.*?PreviewIconsCheck\.IsChecked.*?PreviewWindowsCheck\.IsChecked')) 'profiles.previewExclusive'
Check ($xaml.Contains('x:Name="ProfileSchemeToggle"')) 'profiles.applyFlags'
Check ($xaml.Contains('x:Name="ProfileIconsToggle"')) 'profiles.applyFlags'
Check ($xaml.Contains('x:Name="ProfileWindowsToggle"')) 'profiles.applyFlags'
Check ($dx.Contains('x:Name="SchemeList"')) 'profiles.dialogThreeInRow'
Check ($dx.Contains('x:Name="IconsList"')) 'profiles.dialogThreeInRow'
Check ($dx.Contains('x:Name="WindowsList"')) 'profiles.dialogThreeInRow'
Check (([regex]::Matches($dx, '<ColumnDefinition')).Count -ge 3) 'profiles.dialogThreeInRow'
Check ($dx.Contains('<ComboBox x:Name="SchemeList"')) 'profiles.dialogDropDowns'
Check ($dx.Contains('<ComboBox x:Name="IconsList"')) 'profiles.dialogDropDowns'
Check ($dx.Contains('<ComboBox x:Name="WindowsList"')) 'profiles.dialogDropDowns'
Check (-not $dx.Contains('<ListBox x:Name="SchemeList"')) 'profiles.dialogDropDowns'
Check (-not $dx.Contains('<ListBox x:Name="IconsList"')) 'profiles.dialogDropDowns'
Check (-not $dx.Contains('<ListBox x:Name="WindowsList"')) 'profiles.dialogDropDowns'
Check ($dc.Contains('static void Fill(ComboBox box,')) 'profiles.dialogDropDowns'
Check ($dc.Contains('static string Pick(ComboBox box)')) 'profiles.dialogDropDowns'
Check ($dc.Contains('"' + $dash + '"')) 'profiles.dialogDashFirst'
Check ($code.Contains('ProfileStore.SchemeOf(p)')) 'profiles.applyFlagsRespected'
Check ($code.Contains('ProfileStore.IconsOf(p)')) 'profiles.applyFlagsRespected'
Check ($code.Contains('ProfileStore.WindowsOf(p)')) 'profiles.applyFlagsRespected'
Check ($code.Contains('App.ApplyBinding(')) 'profiles.applyCall'
Check (($code.Contains('"' + $srcLabel + '" + p.name')) -or ($code.Contains('Loc.T("' + $srcLabel + '") + p.name'))) 'profiles.applyCall'
Check ($compat.Contains('class ProfileCompatibility')) 'profiles.compatibilityClass'
Check ($compat.Contains('public static CompatibilityResult Check(ProfileBinding p)')) 'profiles.compatibilityCheck'
Check ($code.Contains('ProfileCompatibility.Check(p)')) 'profiles.compatibilityUsed'
Check ($code.Contains('MessageBox.Show(')) 'profiles.compatibilityOverride'
Finalize
