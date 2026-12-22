# RED/GREEN harness: screenshot button in the profile preview area.
# Pure ASCII; Russian strings are assembled by U().
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0
$root = Split-Path -Parent $PSScriptRoot
$xaml = ReadText (Join-Path $root 'Desktop Schematics\MainWindow.xaml')

$panelPos = $xaml.IndexOf('x:Name="PreviewOnlyPanel"')
$scrollPos = $xaml.IndexOf('x:Name="ProfilePreviewScroll"')
$region = ''
if ($panelPos -ge 0 -and $scrollPos -gt $panelPos) {
  $region = $xaml.Substring($panelPos, $scrollPos - $panelPos)
}
$shot = U (1057,1076,1077,1083,1072,1090,1100,32,1089,1082,1088,1080,1085,1096,1086,1090)
$button = [regex]::Match($region, '<Button[^>]*x:Name="BtnProfileShot"[^>]*>').Value

Check ($panelPos -ge 0 -and $scrollPos -gt $panelPos) 'shot.previewRegionFound'
Check ($region.Contains('x:Name="PreviewSchemeCheck"') -and $region.Contains('x:Name="PreviewIconsCheck"') -and $region.Contains('x:Name="PreviewWindowsCheck"')) 'shot.previewChecksKept'
Check ($button.Length -gt 0) 'shot.buttonInPreviewArea'
Check ($button.Contains('Click="BtnProfileShot_Click"')) 'shot.clickHandler'
Check ($button.Contains('Content="' + $shot + '"')) 'shot.buttonCaption'
Check ($button.Contains('HorizontalAlignment="Right"')) 'shot.rightAligned'
Check (([regex]::Matches($xaml, 'x:Name="BtnProfileShot"')).Count -eq 1) 'shot.buttonDeclaredOnce'

Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
