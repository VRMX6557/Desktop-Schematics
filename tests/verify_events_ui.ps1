$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$root = (Join-Path $repo 'Desktop Schematics')
$fail = 0
function Check([bool]$ok, [string]$name) {
    if ($ok) { Write-Output ('PASS ' + $name) }
    else { Write-Output ('FAIL ' + $name); $script:fail++ }
}
function ReadText([string]$name) {
    $p = Join-Path $root $name
    if (Test-Path -LiteralPath $p) { return (Get-Content -LiteralPath $p -Raw -Encoding UTF8) }
    return ''
}
$xaml = (ReadText 'MainWindow.xaml') + (ReadText 'EventDialog.xaml')
$code = ((Get-ChildItem -LiteralPath (Join-Path $repo 'Desktop Schematics') -Filter 'MainWindow*.cs' | Sort-Object Name | ForEach-Object { [System.IO.File]::ReadAllText($_.FullName, [System.Text.Encoding]::UTF8) }) -join "`n")
$dialog = (ReadText 'EventDialog.xaml') + (ReadText 'EventDialog.xaml.cs')

Check ([regex]::IsMatch($xaml, 'x:Name="EventList"')) 'ui.list'
Check ([regex]::IsMatch($xaml, 'BindingCardStyle')) 'ui.cardStyle'
Check ([regex]::IsMatch($xaml, 'EventCreateTemplate')) 'ui.createTemplate'
Check ([regex]::IsMatch($xaml, 'EventHistoryTemplate')) 'ui.historyTemplate'
Check ([regex]::IsMatch($code, 'void RefreshEvents\(')) 'ui.refresh'
Check ([regex]::IsMatch($code, 'EventList_PreviewMouseRightButtonUp')) 'ui.contextMenu'
Check ([regex]::IsMatch($dialog, 'class EventDialog')) 'ui.dialog'
Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
exit $(if ($fail -eq 0) { 0 } else { 1 })
