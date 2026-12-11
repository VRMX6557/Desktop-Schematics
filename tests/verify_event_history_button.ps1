$repo = Split-Path -Parent $PSScriptRoot
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$xaml = Get-Content -LiteralPath ((Join-Path $repo 'Desktop Schematics') + '\MainWindow.xaml') -Raw -Encoding UTF8
$code = ((Get-ChildItem -LiteralPath (Join-Path $repo 'Desktop Schematics') -Filter 'MainWindow*.cs' | Sort-Object Name | ForEach-Object { [System.IO.File]::ReadAllText($_.FullName, [System.Text.Encoding]::UTF8) }) -join "`n")
$app  = Get-Content -LiteralPath ((Join-Path $repo 'Desktop Schematics') + '\App.xaml.cs') -Raw -Encoding UTF8

$fail = 0
function Check([bool]$ok, [string]$name) {
  if ($ok) { Write-Output ('PASS ' + $name) }
  else { Write-Output ('FAIL ' + $name); $script:fail++ }
}

Check ([regex]::IsMatch($xaml, 'x:Name="BtnEventHistory"')) 'hist.button'
Check ([regex]::IsMatch($xaml, 'Click="BtnEventHistory_Click"')) 'hist.click'
Check ([regex]::IsMatch($code, 'bool _eventHistoryVisible')) 'hist.flag'
Check ([regex]::IsMatch($code, 'void BtnEventHistory_Click')) 'hist.handler'
Check ([regex]::IsMatch($code, 'if \(_eventHistoryVisible\)')) 'hist.refreshBranch'
Check ([regex]::IsMatch($app, 'data\.history\.Count > 0') -and [regex]::IsMatch($app, 'data\.history\[data\.history\.Count - 1\]')) 'hist.dedup'

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
Finalize
