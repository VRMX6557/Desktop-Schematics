# RED/GREEN harness (stream C): code must not touch the removed log placeholder.
# Pure ASCII; Russian strings are assembled by U().
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0
$settings = Src 'MainWindow.Settings.cs'

Check (-not $settings.Contains('DetailsBorder')) 'log.noDetailsBorder'
Check (-not $settings.Contains('DetailsPanel')) 'log.noDetailsPanel'
Check (-not $settings.Contains('PreviewRow')) 'log.noPreviewRow'
Check (-not $settings.Contains('GridLength(240)')) 'log.noStubHeight'

# The working log controls and handlers must survive the removal.
Check ($settings.Contains('SettingsShowLog.IsChecked')) 'log.showLogKept'
Check ($settings.Contains('LogLabel.Visibility')) 'log.labelVisibilityKept'
Check ($settings.Contains('LogBox.Visibility')) 'log.boxVisibilityKept'
Check ($settings.Contains('LogRow.Height')) 'log.rowHeightKept'
Check ($settings.Contains('void BtnSettingsOpenLog_Click')) 'log.openButtonHandlerKept'
Check ($settings.Contains('void BtnSettingsClearLog_Click')) 'log.clearButtonHandlerKept'
Check ($settings.Contains('LogBox.Clear()')) 'log.clearBoxKept'

Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
