$repo = Split-Path -Parent $PSScriptRoot
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$xaml = Get-Content -LiteralPath ((Join-Path $repo 'Desktop Schematics') + '\MainWindow.xaml') -Raw -Encoding UTF8
$code = ((Get-ChildItem -LiteralPath (Join-Path $repo 'Desktop Schematics') -Filter 'MainWindow*.cs' | Sort-Object Name | ForEach-Object { [System.IO.File]::ReadAllText($_.FullName, [System.Text.Encoding]::UTF8) }) -join "`n")
$fail = 0
function Check([bool]$ok, [string]$name) {
  if ($ok) { Write-Output ('PASS ' + $name) } else { Write-Output ('FAIL ' + $name); $script:fail = $script:fail + 1 }
}
Check ([regex]::IsMatch($xaml, 'x:Name="BtnEventClearHistory"')) 'clear.name'
Check ([regex]::IsMatch($xaml, 'x:Name="BtnEventClearHistory"[\s\S]{0,200}?Click="EventClearHistory_Click"')) 'clear.click'
Check ([regex]::IsMatch($code, 'BtnEventClearHistory\.Visibility\s*=')) 'clear.visibility'
Check ([regex]::IsMatch($code, 'void EventClearHistory_Click\(')) 'clear.handler'
Check ([regex]::IsMatch($xaml, 'x:Name="BtnEventClearHistory"[\s\S]{0,300}?Margin="0,2,6,6"')) 'clear.margin'
Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
Finalize
