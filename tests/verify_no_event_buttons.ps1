$repo = Split-Path -Parent $PSScriptRoot
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$src = Get-Content ((Join-Path $repo 'Desktop Schematics') + '\MainWindow.xaml') -Raw
$fail = 0
foreach ($id in @('BtnEventAdd','BtnEventEdit','BtnEventDelete')) {
  if ($src -match ('x:Name="' + $id + '"')) { Write-Output ('RED: ' + $id + ' still present'); $fail++ }
}
if ($fail -gt 0) { exit 1 }
Write-Output 'PASS: inactive event buttons removed'
Finalize
