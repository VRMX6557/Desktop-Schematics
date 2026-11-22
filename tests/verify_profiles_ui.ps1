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

Check ($xaml.Contains('Header="' + $profileLabel + '"')) 'profiles.tabAdded'
Check ($xaml.Contains('x:Name="ProfilesList"')) 'profiles.listAndButtons'
Check ($code.Contains('BtnProfileNew_Click')) 'profiles.listAndButtons'
Check ($code.Contains('BtnProfileDuplicate_Click')) 'profiles.listAndButtons'
Check ($code.Contains('BtnProfileDelete_Click')) 'profiles.listAndButtons'
Check ($xaml.Contains('x:Name="ProfilePreviewCanvas"')) 'profiles.previewPanel'
Check ($xaml.Contains('x:Name="ProfilePreviewImage"')) 'profiles.previewPanel'
Check ($xaml.Contains('x:Name="PreviewSchemeCheck"')) 'profiles.previewPanel'
Check ($xaml.Contains('x:Name="PreviewIconsCheck"')) 'profiles.previewPanel'
Check ($xaml.Contains('x:Name="PreviewWindowsCheck"')) 'profiles.previewPanel'
Check ([regex]::IsMatch($xaml, '(?s)x:Name="ProfilePreviewCanvas".*?Panel\.ZIndex="1".*?x:Name="PreviewSchemeCheck".*?x:Name="PreviewIconsCheck".*?x:Name="PreviewWindowsCheck"')) 'profiles.previewOverlay'
Check (-not [regex]::IsMatch($xaml, '(?s)x:Name="ProfilePreviewCaption"[^>]*TextWrapping="Wrap"')) 'profiles.captionNoWrap'
Check (-not [regex]::IsMatch($xaml, '(?s)\{Binding Info\}"[^>]*TextWrapping="Wrap"')) 'profiles.infoNoWrap'
Check ($code.Contains('ProfilePreviewOnly(')) 'profiles.previewExclusive'
Check ([regex]::IsMatch($code, '(?s)ProfilePreviewOnly\(.*?PreviewSchemeCheck\.IsChecked.*?PreviewIconsCheck\.IsChecked.*?PreviewWindowsCheck\.IsChecked')) 'profiles.previewExclusive'
Check ($xaml.Contains('x:Name="ApplySchemeCheck"')) 'profiles.applyFlags'
Check ($xaml.Contains('x:Name="ApplyIconsCheck"')) 'profiles.applyFlags'
Check ($xaml.Contains('x:Name="ApplyWindowsCheck"')) 'profiles.applyFlags'
Check ($dx.Contains('x:Name="SchemeList"')) 'profiles.dialogThreeInRow'
Check ($dx.Contains('x:Name="IconsList"')) 'profiles.dialogThreeInRow'
Check ($dx.Contains('x:Name="WindowsList"')) 'profiles.dialogThreeInRow'
Check (([regex]::Matches($dx, '<ColumnDefinition')).Count -ge 3) 'profiles.dialogThreeInRow'
Check ($dc.Contains('"' + $dash + '"')) 'profiles.dialogDashFirst'
Check ($code.Contains('ProfileStore.SchemeOf(p)')) 'profiles.applyFlagsRespected'
Check ($code.Contains('ProfileStore.IconsOf(p)')) 'profiles.applyFlagsRespected'
Check ($code.Contains('ProfileStore.WindowsOf(p)')) 'profiles.applyFlagsRespected'
Check ($code.Contains('App.ApplyBinding(')) 'profiles.applyCall'
Check ($code.Contains('"' + $srcLabel + '" + p.name')) 'profiles.applyCall'
Check ($compat.Contains('class ProfileCompatibility')) 'profiles.compatibilityClass'
Check ($compat.Contains('public static CompatibilityResult Check(ProfileBinding p)')) 'profiles.compatibilityCheck'
Check ($code.Contains('ProfileCompatibility.Check(p)')) 'profiles.compatibilityUsed'
Check ($code.Contains('MessageBox.Show(')) 'profiles.compatibilityOverride'
Finalize
