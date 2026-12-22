# RED/GREEN harness: approved PC profile mark P1 (12x12).
# Pure ASCII.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0

$root = Split-Path -Parent $PSScriptRoot
$common = ReadText (Join-Path $root 'Desktop Schematics\Themes\Common.xaml')
$shortcuts = ReadText (Join-Path $root 'Desktop Schematics\Services.ShortcutIcons.cs')
$converter = ReadText (Join-Path $root 'Desktop Schematics\MarkIconConverter.cs')
$profiles = ReadText (Join-Path $root 'Desktop Schematics\MainWindow.Profiles.cs')
$dialog = ReadText (Join-Path $root 'Desktop Schematics\ProfileDialog.xaml')

$pcProfilesPath = 'M1.5,3 L10.5,3 M4,1.75 L4,4.25 M1.5,6 L10.5,6 M8,4.75 L8,7.25 M1.5,9 L10.5,9 M5,7.75 L5,10.25'

Check ($common.Contains('x:Key="ProfileMarkGeometry"') -and $common.Contains($pcProfilesPath)) 's158.pcProfileGeometry'
Check ($shortcuts.Contains('const string ProfileMarkGeometry = "' + $pcProfilesPath + '"')) 's158.pcShortcutGeometry'
Check (-not $common.Contains('M1.2,2.2') -and -not $shortcuts.Contains('M1.2,2.2')) 's158.noOldPcFigures'
Check ($converter.Contains('ProfileMarkGeometry')) 's158.converterBinding'
Check ($profiles.Contains('"ProfileMarkGeometry"')) 's158.previewCaptionBinding'
Check ($dialog.Contains('MarkIconConverter')) 's158.dialogBinding'

Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
