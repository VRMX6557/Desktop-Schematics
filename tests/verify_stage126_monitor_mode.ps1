# Stage 126 safe slice: per-monitor DPI/scale removed; mode=extend + relocated state; mirror reserved disabled.
# No format changes; no GUI; no Apply; pure ASCII. Russian strings assembled with U().
$repo = Split-Path -Parent $PSScriptRoot
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$fail = 0

$scheme = Src 'MainWindow.Scheme.cs'
$settings = Src 'Settings.cs'
$mon = Src 'Services.Monitors.cs'
$store = Src 'Services.Store.cs'
$schemeStore = Src 'SchemeStore.cs'
$schemeLayout = Src 'SchemeLayout.cs'
$schemeModel = Src 'Scheme.cs'
$servicesCapture = Src 'Services.Capture.cs'

function Slice-Source([string]$src, [string]$start, [string]$end) {
  $i = $src.IndexOf($start)
  if ($i -lt 0) { return '' }
  $j = $src.IndexOf($end, $i + $start.Length)
  if ($j -lt 0) { return $src.Substring($i) }
  return $src.Substring($i, $j - $i)
}

$build = Slice-Source $scheme 'void BuildEditorPanel()' 'void HighlightEditorBoxes'
$render = Slice-Source $scheme 'void RenderScheme()' 'void SchemeBorder_MouseLeftButtonDown'
$apply = Slice-Source $scheme 'void BtnApplyScheme_Click' 'void BtnSaveScheme_Click'
$save = Slice-Source $scheme 'void SaveScheme' 'void BtnSaveScheme_Click'

# ---- removed per-monitor DPI + scale + old state comboboxes ----
Check (-not $build.Contains('var dpiCol')) 's126.noDpiCol'
Check (-not $build.Contains('var dpiBox')) 's126.noDpiBox'
Check (-not $build.Contains('int[] dpiValues')) 's126.noDpiValues'
Check (-not $build.Contains('var enBox')) 's126.noEnBox'
Check (-not $build.Contains('var stateCol')) 's126.noStateCol'
Check (-not $scheme.Contains('Grid.SetColumn(dpiCol')) 's126.noDpiColumn'
Check (-not $scheme.Contains('Grid.SetColumn(stateCol')) 's126.noOldStateColumn'
Check (-not $build.Contains('dpiBox.SelectionChanged')) 's126.noDpiSelectionChanged'
Check (-not $build.Contains('enBox.SelectionChanged')) 's126.noEnSelectionChanged'
Check (-not $build.Contains('Tools.SaveScale')) 's126.noToolsSaveScaleFromEditor'

$mashtabKey = U(@(1052,1072,1089,1096,1090,1072,1073))
$stateKey = U(@(1057,1086,1089,1090,1086,1103,1085,1080,1077))
$onKey = U(@(1042,1082,1083))
$offKey = U(@(1042,1099,1082,1083))
$modeKey = U(@(1056,1077,1078,1080,1084))
$modeColonKey = U(@(1056,1077,1078,1080,1084,58))
$extendKey = U(@(1056,1072,1089,1096,1080,1088,1077,1085,1080,1077))
$mirrorKey = U(@(1047,1077,1088,1082,1072,1083,1080,1088,1086,1074,1072,1085,1080,1077,32,1076,1088,1091,1075,1086,1075,1086,32,1084,1086,1085,1080,1090,1086,1088,1072))
$mirrorShortKey = U(@(1047,1077,1088,1082,1072,1083,1086))
$mirrorNoteKey = U(@(1047,1077,1088,1082,1072,1083,1080,1088,1086,1074,1072,1085,1080,1077,32,1087,1086,1082,1072,32,1085,1077,32,1088,1077,1072,1083,1080,1079,1086,1074,1072,1085,1086,59,32,1087,1088,1080,1084,1077,1085,1103,1077,1090,1089,1103,32,1090,1086,1083,1100,1082,1086,32,171,1056,1072,1089,1096,1080,1088,1077,1085,1080,1077,187,46))

Check (-not $build.Contains('Loc.T("' + $mashtabKey + ':")')) 's126.noPerMonitorScaleCaption'
Check (-not $build.Contains('Loc.T("' + $stateKey + ':")')) 's126.noPerMonitorStateCaption'
Check (-not $build.Contains('Loc.T("' + $mashtabKey + '")')) 's126.noPerMonitorScaleKey'
Check (-not $build.Contains('100%')) 's126.noReadonlyScale100'
Check (-not $build.Contains('125%')) 's126.noReadonlyScale125'
Check (-not $build.Contains('150%')) 's126.noReadonlyScale150'
Check (-not $build.Contains('175%')) 's126.noReadonlyScale175'
Check (-not $build.Contains('200%')) 's126.noReadonlyScale200'

# ---- renderScheme: no DPI/scale suffix; rendering contracts retained ----
Check (-not $scheme.Contains('ModeSizeText(em) + ", " + em.Info.DpiScale + "%"')) 's126.noOldModeSizeDpiPercent'
Check (-not $render.Contains('em.Info.DpiScale + "%"')) 's126.noRenderInfoDpiPercent'
Check (-not $render.Contains('DpiScale + "%"')) 's126.noRenderDpiPercent'
Check (-not $render.Contains('DpiScale%')) 's126.noRenderDpiScalePercent'
Check ($render.Contains('Text = ModeSizeText(em),')) 's126.modeSizeOnly'
Check ($render.Contains('ModeSizeText(em)')) 's126.modeSizeKept'
Check ($render.Contains('PositionText(em)')) 's126.positionKept'
# Correct disabled check without raw Russian in this ASCII harness.
$offRenderKey = U(@(1042,1067,1050,1051,1070,1063,1045,1053))
Check ($render.Contains('Loc.T("' + $offRenderKey + '")')) 's126.disabledRenderedAscii'
Check ($render.Contains('MonitorDataPills.Build')) 's126.monitorDataPillsKept'
Check ($render.Contains('SchemeDisplayToggles.CanWrite')) 's126.schemeDisplayTogglesKept'
Check ($render.Contains('sp.Children[2]') -or $scheme.Contains('sp.Children[2]')) 's126.positionChildKept'
Check ($scheme.Contains('SchemeZoomLabel')) 's126.schemeZoomKept'
Check ($scheme.Contains('schemeZoomFactor')) 's126.schemeZoomFactorKept'

# ---- relocated state button + separate Primary ----
Check ($build.Contains('var stateBtn')) 's126.stateBtn'
Check ($build.Contains('new ToggleButton')) 's126.stateBtnToggleButton'
Check ($build.Contains('stateBtn.IsChecked')) 's126.stateBtnIsChecked'
Check ($build.Contains('bool enabled = stateBtn.IsChecked == true')) 's126.stateBtnMapsEnabled'
Check ($build.Contains('emLocal.Enabled = enabled')) 's126.stateBtnSetsEnabled'
Check (-not $build.Contains('emLocal.Enabled = enBox')) 's126.noEnBoxMapping'
Check ($build.Contains('headRow.Children.Add(stateBtn)')) 's126.stateBtnInHeadRow'
Check ($build.Contains('Grid.SetColumn(stateBtn, 2)')) 's126.stateBtnColumn'
Check ($build.Contains('headRow.Children.Add(star)')) 's126.starKept'
Check ($build.Contains('star.MouseLeftButtonDown')) 's126.starMouseLeftButtonDownKept'
Check ($scheme.Contains('void SetPrimary(EditableMonitor who')) 's126.setPrimaryKept'
Check ($build.Contains('Loc.T("' + $onKey + '")')) 's126.onLabel'
Check ($build.Contains('Loc.T("' + $offKey + '")')) 's126.offLabel'
Check ($build.Contains('Loc.T("' + $stateKey + '")')) 's126.stateAutomationName'
Check (-not $build.Contains('emLocal.Primary = stateBtn')) 's126.stateBtnDoesNotSetPrimaryDirectly'
Check ($build.Contains('if (!enabled && emLocal.Primary)')) 's126.primaryCannotDisable'
Check ($build.Contains('emLocal.Primary') -and $scheme.Contains('emLocal.Primary = false')) 's126.modeMirrorClearsPrimary'
Check ($build.Contains('stateBtn.IsChecked = true')) 's126.primaryDisableReverted'
Check ($build.Contains('stateBtn.IsEnabled = !(em.Primary && em.Enabled)')) 's126.primaryButtonProtected'
Check (-not $build.Contains('replacement.Primary = true')) 's126.disabledDoesNotMovePrimary'
Check ($build.Contains('modeBox.IsEnabled = em.Enabled')) 's126.modeBoxFollowsEnabled'

# ---- modeCol + modeBox variant A ----
Check ($build.Contains('var modeCol')) 's126.modeCol'
Check ($build.Contains('var modeBox')) 's126.modeBox'
Check ($build.Contains('var mirrorItem')) 's126.mirrorItem'
Check ($build.Contains('var extendItem')) 's126.extendItem'
Check ($build.Contains('new ComboBox')) 's126.modeBoxComboBox'
Check (-not $build.Contains('new ListBox')) 's126.modeBoxNotListBox'
Check ($build.Contains('modeBox.Items.Add')) 's126.modeBoxItemsAdd'
Check ($build.Contains('modeBox.Items')) 's126.modeBoxItems'
Check ($build.Contains('modeBox.SelectedItem')) 's126.modeBoxSelectedItem'
Check ($build.Contains('modeBox.SelectedIndex')) 's126.modeBoxSelectedIndex'
Check ($build.Contains('modeBox.SelectionChanged')) 's126.modeBoxSelectionChanged'
Check ($build.Contains('modeBox.Tag')) 's126.modeBoxTag'
Check ($build.Contains('Loc.T("' + $modeKey + '")')) 's126.modeCaption'
Check ($build.Contains('Text = Loc.T("' + $modeColonKey + '")')) 's126.modeCaptionColon'
Check ($build.Contains('Loc.T("' + $extendKey + '")')) 's126.modeExtendLabel'
Check ($build.Contains('extendItem')) 's126.extendItemKept'
Check ($build.Contains('Loc.T("' + $mirrorKey + '")')) 's126.modeMirrorLabel'
Check ($build.Contains('mirrorItem.Content')) 's126.mirrorItemContent'
Check ($build.Contains('mirrorItem.Tag')) 's126.mirrorItemTag'
Check ($build.Contains('mirrorItem.ToolTip')) 's126.mirrorItemToolTip'
$mirrorItemContentCheck = 'mirrorItem.Content = Loc.T("' + $mirrorShortKey + '") + ": " + SourceDisplayNamePlain(source);'
Check ($build.Contains($mirrorItemContentCheck)) 's126.mirrorItemContentExact'
Check ($build.Contains('mirrorItem.Tag = MonitorService.MonitorKey(source.Info.MonitorId, source.Info.ShortId, source.Info.Name);')) 's126.mirrorSourceKey'
Check ($build.Contains('extendItem.Tag = MirrorSchemePlanner.ExtendMode;')) 's126.extendTag'
Check (-not $build.Contains('modeMirror.IsEnabled = false')) 's126.modeMirrorDisabledRemoved'
Check (-not $build.Contains('modeMirror')) 's126.noModeMirrorPlaceholder'
Check ($build.Contains('modeBox.SelectedIndex')) 's126.modeExtendSelected'
Check ($build.Contains('modeBox.Tag')) 's126.modeExtendTag'
Check ($build.Contains('modeBox.HorizontalAlignment = HorizontalAlignment.Stretch')) 's126.modeBoxStretch'
Check ($build.Contains('modeCol.Margin = new Thickness(12, 0, 0, 0);')) 's126.modeColGap'
Check ($build.Contains('var resCol = new StackPanel { Margin = new Thickness(0) };')) 's126.resColAlignedToFreq'
Check (-not $build.Contains('modeBox.MinWidth')) 's126.noModeMinWidth'
Check ($build.Contains('modeBox.Margin = new Thickness(0);')) 's126.modeBoxNoExtraMargin'
Check ($scheme.Contains('Grid.SetColumn(modeCol, 1);')) 's126.modeColColumn'
Check ($scheme.Contains('row2.Children.Add(modeCol);')) 's126.modeColInRow2'
Check ($scheme.Contains('Grid.SetColumn(resCol, 0);')) 's126.resolutionColumn'
Check ($scheme.Contains('row2.Children.Add(resCol);')) 's126.resolutionInRow2'
Check (-not $scheme.Contains('var rightControls')) 's126.noRightControls'
Check ($build.Contains('mirrorSource')) 's126.mirrorSourceInsideModeBox'
Check (-not $build.Contains('mirrorTarget')) 's126.noMirrorTarget'
Check (-not $build.Contains('mirrorSourceBox')) 's126.noMirrorSourceBox'
Check (-not $build.Contains('mirrorTargetBox')) 's126.noMirrorTargetBox'
Check (-not $scheme.Contains('DisplaySwitch /clone')) 's126.noDisplaySwitchClone'
Check ($scheme.Contains('SetDisplayConfig')) 's126.setDisplayConfigFullMirror'
Check (-not $scheme.Contains('DISPLAYCONFIG_TOPOLOGY_CLONE')) 's126.noDisplayConfigClone'
Check (-not $scheme.Contains('mirror -> extend')) 's126.noSilentMirrorExtend'

# ---- localization keys ----
Check ($settings.Contains('En["' + $modeKey + '"]')) 's126.locMode'
Check ($settings.Contains('En["' + $extendKey + '"]')) 's126.locExtend'
Check ($settings.Contains('En["' + $mirrorKey + '"]')) 's126.locMirror'
Check ($settings.Contains('En["' + $mirrorShortKey + '"]')) 's126.locMirrorShort'
Check ($settings.Contains('En["' + $stateKey + '"]')) 's126.locState'
Check ($settings.Contains('En["' + $onKey + '"]')) 's126.locOn'
Check ($settings.Contains('En["' + $offKey + '"]')) 's126.locOff'

# ---- preserved in-memory DPI + native reads; NOT remove scale machinery ----
Check ($servicesCapture.Contains('public int DpiScale = 100;')) 's126.monitorInfoDpiScaleKept'
$editable = Src 'Services.cs'
Check ($editable.Contains('public int DpiScale')) 's126.editableDpiScaleKept'
Check ($editable.Contains('public static void SaveScale(')) 's126.saveScaleApiKept'
Check ($editable.Contains('public static Dictionary<string, int> LoadScales(')) 's126.loadScalesApiKept'
Check ($scheme.Contains('RefreshLiveDpiScales')) 's126.refreshLiveDpiScalesKept'
Check ($scheme.Contains('RefreshSchemeDpiAfterApply')) 's126.refreshSchemeDpiAfterApplyKept'
Check ($scheme.Contains('WM_DPICHANGED')) 's126.wmDpiChangedKept'
Check ($scheme.Contains('SchemeWndProc')) 's126.schemeWndProcKept'
Check ($scheme.Contains('liveDpiDirty')) 's126.liveDpiDirtyKept'
Check ($scheme.Contains('showingPresetScheme')) 's126.showingPresetSchemeKept'
Check ($scheme.Contains('RenderScheme')) 's126.renderSchemeKept'

# ---- no data format + apply/save regression checks ----
Check ($schemeStore.Contains('public static void Save(Scheme')) 's126.schemeStoreSaveKept'
Check ($schemeLayout.Contains('public static void SaveConfig')) 's126.schemeLayoutSaveConfigKept'
Check ($schemeLayout.Contains('public static List<CfgMonitor> Load')) 's126.schemeLayoutLoadKept'
Check ($schemeModel.Contains('public class Scheme')) 's126.schemeKept'
Check ($servicesCapture.Contains('public class MonitorRef')) 's126.monitorRefKept'
Check (-not $schemeModel.Contains('public bool mode;')) 's126.schemeNoModeField'
Check (-not $schemeModel.Contains('public string mode;')) 's126.schemeNoModeStringField'
Check (-not $schemeModel.Contains('mirrorTarget')) 's126.schemeNoMirrorTarget'
Check (-not $schemeModel.Contains('public int DpiScale;')) 's126.schemeNoDpiScaleField'
$monitorRefBody = Slice-Source $servicesCapture 'public class MonitorRef' '}'
Check ($monitorRefBody.Contains('public string mode;')) 's126.monitorRefMode'
Check ($monitorRefBody.Contains('public string mirrorSource;')) 's126.monitorRefMirrorSource'
Check (-not $monitorRefBody.Contains('mirrorTarget')) 's126.monitorRefNoMirrorTarget'
Check (-not $monitorRefBody.Contains('DpiScale')) 's126.monitorRefNoDpiScale'
Check ($servicesCapture.Contains('public class CfgMonitor') -or $store.Contains('public class CfgMonitor')) 's126.cfgMonitorKept'
Check ($mon.Contains('public static string BuildSetMonitorsArgs(IEnumerable<EditableMonitor> mons)')) 's126.buildSetMonitorsArgsKept'
Check ($mon.Contains('public static void SetMonitors(string args)')) 's126.setMonitorsKept'
Check ($mon.Contains('public static string ApplyScheme(Scheme s)')) 's126.applySchemeKept'
Check ($mon.Contains('public static void Disable(IEnumerable<string> ids)') -or $mon.Contains('public static void Disable(string ids)') -or $mon.Contains('public static void Disable(')) 's126.disableKept'
Check ($mon.Contains('public static void Enable(')) 's126.enableKept'
Check ($mon.Contains('public static void SetPrimary(')) 's126.setPrimaryMonitorKept'
Check ($mon.Contains('ChangeDisplaySettingsEx')) 's126.changeDisplaySettingsExKept'
Check ($scheme.Contains('SchemeSnapshot')) 's126.schemeSnapshotKept'
Check ($scheme.Contains('void SaveScheme')) 's126.saveSchemeKept'
Check ($scheme.Contains('mr.enabled')) 's126.mrEnabledKept'
Check ($scheme.Contains('mr.primary')) 's126.mrPrimaryKept'
Check ($scheme.Contains('mr.brightness')) 's126.mrBrightnessKept'
Check ($scheme.Contains('mr.dimming')) 's126.mrDimmingKept'
Check ($scheme.Contains('target.applyBrightness')) 's126.applyBrightnessKept'
Check ($scheme.Contains('target.applyDimming')) 's126.applyDimmingKept'
Check ($scheme.Contains('mr.enabled') -and $scheme.Contains('mr.primary')) 's126.savedStatePrimaryKept'

# scheme-level and per-monitor display flags unchanged
Check ($scheme.Contains('schemeApplyBrightness')) 's126.schemeApplyBrightnessKept'
Check ($scheme.Contains('schemeApplyDimming')) 's126.schemeApplyDimmingKept'
Check ($scheme.Contains('emLocal.BrightnessOn')) 's126.brightnessOnKept'
Check ($scheme.Contains('emLocal.DimmingOn')) 's126.dimmingOnKept'
Check ($scheme.Contains('emLocal.Brightness')) 's126.brightnessKept'
Check ($scheme.Contains('emLocal.Dimming')) 's126.dimmingKept'

Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
