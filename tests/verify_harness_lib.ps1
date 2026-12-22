$repo = Split-Path -Parent $PSScriptRoot
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$dir = $PSScriptRoot
$fail = 0
function Check([bool]$ok, [string]$name) {
  if ($ok) { Write-Output ('PASS ' + $name) } else { Write-Output ('FAIL ' + $name); $script:fail++ }
}
$lib = Join-Path $dir 'Verify-Lib.ps1'
$line = ". (Join-Path `$PSScriptRoot 'Verify-Lib.ps1')"
Check (Test-Path -LiteralPath $lib) 'lib.exists'
$lt = [System.IO.File]::ReadAllText($lib)
foreach ($fn in @('function U(', 'function ReadText(', 'function Src(', 'function Check(', 'function Finalize')) {
  Check ($lt.Contains($fn)) ('lib.' + $fn.Replace('function ', '').Replace('(', ''))
}
# These harnesses were ported from Temp and must dot-source the shared library.
$ported = @(
  'verify_no_old_triggers.ps1','verify_events_model.ps1','verify_new_triggers_model.ps1',
  'verify_events_manager.ps1','verify_new_triggers_manager.ps1','verify_events_ui.ps1',
  'verify_new_triggers_ui.ps1','verify_new_triggers_main.ps1','verify_events_localization.ps1',
  'verify_triggers_dispatch.ps1','verify_trigger_schedule.ps1','verify_trigger_idle.ps1',
  'verify_trigger_power.ps1','verify_trigger_monitor.ps1','verify_trigger_foreground.ps1',
  'verify_trigger_device.ps1','verify_new_triggers_history.ps1','verify_event_toggle_menu.ps1',
  'verify_event_clear_button.ps1','verify_event_history_button.ps1','verify_no_event_buttons.ps1',
  'verify_windows_model.ps1','verify_windows_capture.ps1','verify_windows_picker.ps1',
  'verify_windows_ui.ps1','verify_event_card_order.ps1','verify_power_labels.ps1',
  'verify_event_card_condition.ps1','verify_ui_options.ps1','verify_compare_menu.ps1',
  'verify_settings_marks_label.ps1','verify_shotviewer_localization.ps1','verify_app_version.ps1',
  'verify_version_source.ps1','verify_backup_package.ps1','verify_installer.ps1',
  'verify_scenario_folders.ps1','verify_presets_unchanged.ps1','verify_graph_extractor.ps1'
)
$agg = [System.IO.File]::ReadAllText((Join-Path $dir 'run_verify_all.ps1'))
$names = @()
foreach ($m in [regex]::Matches($agg, "'verify_[A-Za-z0-9_]+\.ps1'")) { $names += $m.Value.Trim("'") }
Check ($names.Count -ge 40) ('agg.count=' + $names.Count)
foreach ($n in $names) {
  $p = Join-Path $dir $n
  if (-not (Test-Path -LiteralPath $p)) { Check $false ('file.' + $n); continue }
  $t = [System.IO.File]::ReadAllText($p)
  Check (($t -match '(?m)^\s*Finalize\s*$') -or ($t -match '(?m)^\s*exit\b') -or ($t -match '(?m)^\s*exit\s')) ('exit.' + $n)
}
foreach ($n in $ported) {
  $p = Join-Path $dir $n
  if (-not (Test-Path -LiteralPath $p)) { Check $false ('ported.' + $n); continue }
  $t = [System.IO.File]::ReadAllText($p)
  Check ($t.Contains($line)) ('lib.' + $n)
  Check (-not $t.Contains('Documents\OpenCode projects')) ('noAbsPath.' + $n)
}
Write-Output ('TOTAL=' + $names.Count)
Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
exit $(if ($fail -eq 0) { 0 } else { 1 })
