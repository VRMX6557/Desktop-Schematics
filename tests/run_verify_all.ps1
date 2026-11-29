$ErrorActionPreference = 'Continue'
# Aggregator for all Desktop Schematics harnesses.
# Runs from the repository: no absolute paths, plain output only.
$fail = 0
$dir = $PSScriptRoot
$harnesses = @(
  'verify_no_old_triggers.ps1',
  'verify_events_model.ps1',
  'verify_window_binding_model.ps1',
  'verify_new_triggers_model.ps1',
  'verify_events_manager.ps1',
  'verify_new_triggers_manager.ps1',
  'verify_events_ui.ps1',
  'verify_new_triggers_ui.ps1',
  'verify_once_date_ui.ps1',
  'verify_time_error_reset.ps1',
  'verify_schedule_dialog_layout.ps1',
  'verify_calendar_theme_contrast.ps1',
  'verify_calendar_item_theme.ps1',
  'verify_single_instance_retry.ps1',
  'verify_window_dialogs.ps1',
  'verify_window_apply.ps1',
  'verify_new_triggers_main.ps1',
  'verify_events_localization.ps1',
  'verify_triggers_dispatch.ps1',
  'verify_trigger_schedule.ps1',
  'verify_trigger_idle.ps1',
  'verify_trigger_power.ps1',
  'verify_trigger_monitor.ps1',
  'verify_trigger_foreground.ps1',
  'verify_trigger_process.ps1',
  'verify_trigger_device.ps1',
  'verify_new_triggers_history.ps1',
  'verify_event_toggle_menu.ps1',
  'verify_event_clear_button.ps1',
  'verify_event_history_button.ps1',
  'verify_no_event_buttons.ps1',
  'verify_windows_model.ps1',
  'verify_profiles_model.ps1',
  'verify_profile_marks.ps1',
  'verify_profiles_preview.ps1',
  'verify_profiles_data.ps1',
  'verify_independent_types_storage.ps1',
  'verify_independent_types_scheme.ps1',
  'verify_independent_types_ui.ps1',
  'verify_independent_types_compat.ps1',
  'verify_display_flags_model.ps1',
  'verify_display_flags_apply.ps1',
  'verify_display_flags_schemes_ui.ps1',
  'verify_display_flags_profiles_ui.ps1',
  'verify_profile_dialog_icon_toggles.ps1',
  'verify_profile_flags_deserialization.ps1',
   'verify_profile_apply_icons.ps1',
   'verify_list_type_vector_icons.ps1',
  'verify_scheme_picker.ps1',
  'verify_scheme_display_data_marks.ps1',
  'verify_scheme_picker_autofit.ps1',
  'verify_profile_dialog_compact.ps1',
  'verify_ui_design_fixes.ps1',
  'verify_profiles_ui.ps1',
  'verify_binding_profiles_model.ps1',
  'verify_binding_profiles_ui.ps1',
  'verify_binding_profiles_apply.ps1',
  'verify_windows_capture.ps1',
  'verify_windows_picker.ps1',
  'verify_windows_ui.ps1',
  'verify_event_card_order.ps1',
  'verify_power_labels.ps1',
  'verify_event_card_condition.ps1',
  'verify_ui_options.ps1',
  'verify_compare_menu.ps1',
  'verify_settings_marks_label.ps1',
  'verify_settings_italic.ps1',
  'verify_shotviewer_localization.ps1',
  'verify_app_version.ps1',
  'verify_version_source.ps1',
  'verify_backup_package.ps1',
  'verify_installer.ps1',
  'verify_installer_language.ps1',
  'verify_scenario_folders.ps1',
  'verify_presets_unchanged.ps1',
  'verify_harness_lib.ps1',
  'verify_graph_extractor.ps1',
  'verify_no_user_data_in_git.ps1',
  'verify_build_artifacts.ps1',
  'verify_backup_runtime.ps1',
  'verify_localization.ps1',
  'verify_unhandled_localization.ps1',
  'verify_catch_logging.ps1',
  'verify_reliability_p1.ps1',
  'verify_csharp_unit.ps1',
  'verify_backup_v2.ps1',
  'verify_behavior.ps1',
  'verify_autostart_tray.ps1',
  'verify_tray_layouts.ps1',
  'verify_screenshot_settings.ps1',
  'verify_scheme_contact.ps1',
  'verify_scheme_drag_pan.ps1',
  'verify_scheme_orientation.ps1',
  'verify_monitor_orientation_apply.ps1',
  'verify_userdata_folder.ps1',
  'verify_status_reset.ps1',
  'verify_scheme_preset_suppression.ps1',
  'verify_window_picker_separators.ps1',
  'verify_background_checkbox.ps1',
  'verify_preset_wording.ps1',
  'verify_preset_wording_cleanup.ps1',
  'verify_scheme_field.ps1',
  'verify_public_docs.ps1',
  'verify_public_publish.ps1',
  'verify_cleanup.ps1'
)
foreach ($h in $harnesses) {
  $p = Join-Path $dir $h
  if (-not (Test-Path -LiteralPath $p)) {
    Write-Output ('=== ' + $h + ' MISSING')
    Write-Output 'EXIT=1'
    $fail++
    continue
  }
  Write-Output ('=== ' + $h)
  $out = & powershell.exe -NoProfile -ExecutionPolicy Bypass -File $p 2>&1
  $out | ForEach-Object { Write-Output $_ }
  $code = $LASTEXITCODE
  Write-Output ('EXIT=' + $code)
  if ($code -ne 0) { $fail++ }
}
Write-Output ('HARNESS_FAIL=' + $fail)
exit $fail
