# RED/GREEN harness: the empty log placeholder row must be gone.
# Pure ASCII; Russian strings are assembled by U().
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0
$root = Split-Path -Parent $PSScriptRoot
$xaml = ReadText (Join-Path $root 'Desktop Schematics\MainWindow.xaml')

Check (-not $xaml.Contains('x:Name="DetailsBorder"')) 'log.stubBorderRemoved'
Check (-not $xaml.Contains('x:Name="DetailsPanel"')) 'log.stubPanelRemoved'
Check (-not $xaml.Contains('x:Name="PreviewRow"')) 'log.stubRowRemoved'

Check ($xaml.Contains('x:Name="SettingsShowLog"')) 'log.showLogKept'
Check ($xaml.Contains('x:Name="BtnSettingsOpenLog"')) 'log.openButtonKept'
Check ($xaml.Contains('x:Name="BtnSettingsClearLog"')) 'log.clearButtonKept'
Check ($xaml.Contains('x:Name="LogLabel"')) 'log.labelKept'
Check ($xaml.Contains('x:Name="LogBox"')) 'log.boxKept'

$gridStart = $xaml.IndexOf('<Grid Margin="0,10,0,0" Height="460">')
$gridEnd = if ($gridStart -ge 0) { $xaml.IndexOf('</Grid>', $gridStart) } else { -1 }
$grid = ''
if ($gridStart -ge 0 -and $gridEnd -gt $gridStart) {
  $grid = $xaml.Substring($gridStart, $gridEnd - $gridStart + 7)
}
Check ($grid.Length -gt 0) 'log.gridFound'
Check (([regex]::Matches($grid, '<RowDefinition')).Count -eq 2) 'log.twoRowsOnly'
Check ($grid.Contains('x:Name="LogLabel"') -and $grid.Contains('Grid.Row="0"')) 'log.labelInRow0'
Check ($grid.Contains('x:Name="LogBox"') -and $grid.Contains('Grid.Row="1"')) 'log.boxInRow1'
Check (-not $grid.Contains('Grid.Row="2"')) 'log.noThirdRowRef'

Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
