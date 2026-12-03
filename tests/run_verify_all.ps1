$ErrorActionPreference = 'Continue'
# Aggregator for all Desktop Schematics harnesses.
# Runs from the repository: no absolute paths, plain output only.
$fail = 0
$dir = $PSScriptRoot
. (Join-Path $dir 'Verify-Lib.ps1')
# Delta check across the whole run: userdata must not change during any harness.
$repoRoot = Split-Path -Parent $dir
$udRoot = Join-Path $repoRoot 'userdata'
$udBefore = Get-UserdataSnapshot $udRoot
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
   'verify_profile_card_type_icons.ps1',
   'verify_monitor_data_pills.ps1',
   'verify_profile_apply_toggles.ps1',
   'verify_profile_combo_items.ps1',
   'verify_settings_log_compact.ps1',
   'verify_settings_spacing.ps1',
    'verify_settings_frame_footer.ps1',
   'verify_disconnected_monitor.ps1',
   'verify_display_labels_disabled.ps1',
   'verify_pill_toggle_off.ps1',
   'verify_library_headings.ps1',
   'verify_profile_shot_button.ps1',
   'verify_marks_always_on.ps1',
   'verify_log_stub_removed.ps1',
   'verify_profile_preview_caption_code.ps1',
   'verify_profile_preview_caption.ps1',
   'verify_profile_preview.ps1',
   'verify_marks_always_on_code.ps1',
   'verify_log_stub_removed_code.ps1',
   'verify_library_headings_localization.ps1',
   'verify_loc_exact_match.ps1',
   'verify_dialog_localization.ps1',
    'verify_localizer_binding_safe.ps1',
    'verify_tab_localization.ps1',
    'verify_dialogs_and_menus_localized.ps1',
   'verify_tray_localization.ps1',
   'verify_tray_arrows.ps1',
   'verify_themed_messagebox.ps1',
   'verify_mainwindow_localization.ps1',
   'verify_mainwindow_xaml_localization.ps1',
   'verify_compatibility_localization.ps1',
   'verify_profile_rightclick_crash.ps1',
   'verify_list_type_vector_icons.ps1',
  'verify_scheme_picker.ps1',
  'verify_scheme_display_data_marks.ps1',
  'verify_scheme_picker_autofit.ps1',
  'verify_scheme_picker_service_icons.ps1',
  'verify_scheme_slider_colors.ps1',
  'verify_scheme_per_monitor_toggles.ps1',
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
  'verify_drag_live_coordinates.ps1',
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
$udAfter = Get-UserdataSnapshot $udRoot
$udSame = (@(Compare-Object -ReferenceObject $udBefore -DifferenceObject $udAfter)).Count -eq 0
Write-Output ('USERDATA_UNCHANGED=' + $udSame)
if (-not $udSame) { $fail++ }
Write-Output ('HARNESS_FAIL=' + $fail)
exit $fail
