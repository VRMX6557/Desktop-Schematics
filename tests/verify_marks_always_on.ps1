# RED/GREEN harness: the "Marks" checkbox must be gone from the XAML.
# Pure ASCII; Russian strings are assembled by U().
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0
$root = Split-Path -Parent $PSScriptRoot
$xaml = ReadText (Join-Path $root 'Desktop Schematics\MainWindow.xaml')

Check (-not $xaml.Contains('x:Name="SettingsMarks"')) 'marks.checkboxRemoved'
Check (-not $xaml.Contains('SettingsMarks_Changed')) 'marks.handlersRemoved'
Check ($xaml.Contains('x:Name="SettingsLangCombo"')) 'marks.languageControlKept'
Check ($xaml.Contains('x:Name="SettingsAutostart"')) 'marks.autostartControlKept'
Check ($xaml.Contains('x:Name="SettingsBackground"')) 'marks.backgroundControlKept'

Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
