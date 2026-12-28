# Stage126: per-monitor mode combo is extend-only; disabled mirror item; no Windows DPI scale.
# Keeps SaveScale API and in-memory DpiScale, but scheme combo does not call SaveScale.
# No GUI. No Apply. Pure ASCII. Russian strings are assembled with U().
$repo = Split-Path -Parent $PSScriptRoot
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$fail = 0

$ms = Src 'MainWindow.Scheme.cs'
$svc = Src 'Services.cs'
$settings = Src 'Settings.cs'
$schemeModel = Src 'Scheme.cs'
$servicesCapture = Src 'Services.Capture.cs'
$schemeStore = Src 'SchemeStore.cs'
$schemeLayout = Src 'SchemeLayout.cs'
$store = Src 'Services.Store.cs'
$mon = Src 'Services.Monitors.cs'

# Russian keys assembled from character codes; this .ps1 stays pure ASCII.
$modeKey = U(@(1056,1077,1078,1080,1084))
$modeColonKey = U(@(1056,1077,1078,1080,1084,58))
$extendKey = U(@(1056,1072,1089,1096,1080,1088,1077,1085,1080,1077))
$mirrorKey = U(@(1047,1077,1088,1082,1072,1083,1080,1088,1086,1074,1072,1085,1080,1077,32,1076,1088,1091,1075,1086,1075,1086,32,1084,1086,1085,1080,1090,1086,1088,1072))
$mirrorShortKey = U(@(1047,1077,1088,1082,1072,1083,1086))
$mirrorNoteKey = U(@(1053,1077,1076,1086,1087,1091,1089,1090,1080,1084,1099,1081,32,1080,1089,1090,1086,1095,1085,1080,1082,32,1079,1077,1088,1082,1072,1083,1072))

# Extract the per-monitor mode block.
$start = $ms.IndexOf('var modeBox')
$block = ''
if ($start -ge 0) {
  $end = $ms.IndexOf('modeSyncing = false;', $start)
  if ($end -lt 0) { $end = $ms.Length }
  $block = $ms.Substring($start, $end - $start)
}

# Mode combo: full mirror; source choice inside modeBox; no disabled placeholder.
Check ($block -match 'modeBox\s*=\s*new\s+ComboBox') 'modeReadonly.comboKept'
Check (-not ($block -match 'modeBox\s*=\s*new\s+ListBox')) 'modeReadonly.notListBox'
Check ($block.Contains('modeBox.Tag')) 'modeReadonly.tagExtend'
Check ($block.Contains('mode=extend') -or $ms.Contains('mode=extend')) 'modeReadonly.modeExtendMarker'
Check ($block.Contains('modeBox.SelectedIndex')) 'modeReadonly.selectedIndexExtend'
Check ($block.Contains('modeBox.SelectedItem')) 'modeReadonly.selectedItem'
Check ($block.Contains('modeBox.IsEnabled = em.Enabled;')) 'modeReadonly.enabledFollowsMonitor'
Check ($block -match 'modeBox\.HorizontalAlignment\s*=\s*HorizontalAlignment\.Stretch') 'modeReadonly.stretchKept'
Check ($block -match 'modeBox\.Margin\s*=\s*new\s+Thickness\(0\)') 'modeReadonly.marginKept'
Check ($block.Contains('modeBox.Items.Add')) 'modeReadonly.itemsAdd'
Check ($block.Contains('modeBox.Items')) 'modeReadonly.items'
Check ($block.Contains('modeBox.Items.Add(extendItem);')) 'modeReadonly.extendItem'
Check ($block.Contains('modeBox.Items.Add(mirrorItem);')) 'modeReadonly.mirrorItemAdded'
Check ($block.Contains('mirrorItem = new ComboBoxItem')) 'modeReadonly.mirrorComboItem'
Check ($block.Contains('mirrorItem.Content')) 'modeReadonly.mirrorContent'
Check ($block.Contains('mirrorItem.Content = Loc.T("' + $mirrorShortKey + '") +')) 'modeReadonly.mirrorContentKey'
Check (-not $block.Contains('mirrorItem.IsEnabled = false;')) 'modeReadonly.mirrorEnabled'
Check ($block.Contains('mirrorItem.Tag')) 'modeReadonly.mirrorTag'
Check ($block.Contains('mirrorItem.ToolTip')) 'modeReadonly.mirrorToolTip'
Check ($block.Contains('Loc.T("' + $modeKey + '")') -or $ms.Contains('Loc.T("' + $modeKey + '")')) 'modeReadonly.modeCaption'
Check ($block.Contains('Loc.T("' + $extendKey + '")')) 'modeReadonly.extendLabel'
Check ($ms.Contains('Loc.T("' + $mirrorKey + '")')) 'modeReadonly.mirrorLabel'
Check ($block.Contains('AutomationProperties.SetName(modeBox, Loc.T("' + $modeKey + '"));')) 'modeReadonly.automationName'
Check ($block.Contains('AutomationProperties.SetHelpText(modeBox,')) 'modeReadonly.automationHelp'
Check ($block.Contains('modeBox.SelectionChanged')) 'modeReadonly.selectionChanged'
Check (-not $block.Contains('mirror -> extend')) 'modeReadonly.noSilentMirrorExtend'
Check (-not $block.Contains('mirror->extend')) 'modeReadonly.noSilentMirrorExtendCompact'

# Mode column + row placement.
Check ($ms -match 'var\s+modeCol\s*=\s*new\s+StackPanel\(\);') 'modeReadonly.modeCol'
Check ($ms -match 'modeCol\.Margin\s*=\s*new\s+Thickness\(12,\s*0,\s*0,\s*0\)') 'modeReadonly.modeColGap'
Check ($ms -match 'Grid\.SetColumn\(modeCol,\s*1\);') 'modeReadonly.modeColColumn'
Check ($ms -match 'Grid\.SetColumn\(resCol,\s*0\);') 'modeReadonly.resolutionColumn'
Check ($ms -match 'row2\.Children\.Add\(resCol\);') 'modeReadonly.resolutionInRow2'
Check ($ms -match 'row2\.Children\.Add\(modeCol\);') 'modeReadonly.modeColInRow2'
Check ($ms -match 'modeCol\.Children\.Add\(modeBox\);') 'modeReadonly.modeBoxSingleParent'
Check ($ms -match 'modeCol\.Children\.Add\(new\s+TextBlock\s*\{\s*Text\s*=\s*Loc\.T\("' + [regex]::Escape($modeColonKey) + '"\)') 'modeReadonly.modeCaptionDetail'
Check (-not $ms.Contains('var rightControls')) 'modeReadonly.noRightControls'

# Removed per-monitor DPI scale controls must not return in this block or anywhere removed.
Check (-not $block.Contains('dpiBox')) 'modeReadonly.noDpiBox'
Check (-not $block.Contains('dpiCol')) 'modeReadonly.noDpiCol'
Check (-not $block.Contains('dpiValues')) 'modeReadonly.noDpiValues'
Check (-not $block.Contains('actualScale')) 'modeReadonly.noActualScale'
Check (-not ($block -match '\bsel\b')) 'modeReadonly.noSel'
Check (-not ($block -match '\bmatched\b')) 'modeReadonly.noMatched'
Check (-not $block.Contains('DpiScale')) 'modeReadonly.noDpiScale'
Check (-not $block.Contains('SaveScale')) 'modeReadonly.noSaveScaleFromCombo'
Check (-not $ms.Contains('var dpiBox')) 'modeReadonly.noDpiBoxInScheme'
Check (-not $ms.Contains('var dpiCol')) 'modeReadonly.noDpiColInScheme'
Check (-not $ms.Contains('int[] dpiValues')) 'modeReadonly.noDpiValuesInScheme'
Check (-not $block.Contains('emLocal.DpiScale =')) 'modeReadonly.noEmLocalDpiScaleAssignFromCombo'
Check (-not $block.Contains('emLocal.Info.DpiScale')) 'modeReadonly.noInfoDpiScaleFromCombo'

# Full mirror native topology; source inside modeBox; no separate output; no cloning shortcuts.
Check ($block.Contains('mirrorSource')) 'modeReadonly.mirrorSource'
Check (-not $block.Contains('mirrorTarget')) 'modeReadonly.noMirrorTarget'
Check (-not $block.Contains('mirrorSourceBox')) 'modeReadonly.noMirrorSourceBox'
Check (-not $block.Contains('mirrorTargetBox')) 'modeReadonly.noMirrorTargetBox'
Check (-not $block.Contains('SetMonitors')) 'modeReadonly.noSetMonitorsInCombo'
Check ($ms.Contains('SetDisplayConfig')) 'modeReadonly.setDisplayConfigFullMirror'
Check (-not $ms.Contains('DISPLAYCONFIG_TOPOLOGY_CLONE')) 'modeReadonly.noDisplayConfigClone'
Check (-not $ms.Contains('DisplaySwitch /clone')) 'modeReadonly.noDisplaySwitchClone'
Check ($ms.Contains('mirrorSource')) 'modeReadonly.mirrorSourceAnywhereScheme'
Check (-not $ms.Contains('mirrorTarget')) 'modeReadonly.noMirrorTargetAnywhereScheme'

# SaveScale API + in-memory DPI preserved, but scheme combo no longer calls SaveScale.
Check ($svc -match 'public\s+static\s+void\s+SaveScale\s*\(') 'modeReadonly.saveScaleApiKept'
Check ($svc -match 'public\s+static\s+Dictionary<string,\s*int>\s+LoadScales\s*\(') 'modeReadonly.loadScalesApiKept'
Check ($svc.Contains('public int DpiScale')) 'modeReadonly.editableDpiScaleKept'
Check ($servicesCapture.Contains('public int DpiScale = 100;')) 'modeReadonly.monitorInfoDpiScaleKept'
Check (-not $ms.Contains('Tools.SaveScale')) 'modeReadonly.saveScaleNotCalledByScheme'
Check ($ms.Contains('em.DpiScale = scales.ContainsKey(key) ? scales[key] : 100;')) 'modeReadonly.emDpiScalePreserved'
Check ($ms.Contains('scales')) 'modeReadonly.scalesPreserved'

# No serialized format additions; Apply/Save contracts unchanged.
Check ($schemeModel.Contains('public class Scheme')) 'modeReadonly.schemeKept'
Check ($servicesCapture.Contains('public class MonitorRef')) 'modeReadonly.monitorRefKept'
Check ($servicesCapture.Contains('public class CfgMonitor') -or $store.Contains('public class CfgMonitor')) 'modeReadonly.cfgMonitorKept'
Check ($schemeStore.Contains('public static void Save(Scheme')) 'modeReadonly.schemeStoreSaveKept'
Check ($schemeLayout.Contains('public static void SaveConfig')) 'modeReadonly.schemeLayoutSaveConfigKept'
Check ($schemeLayout.Contains('public static List<CfgMonitor> Load')) 'modeReadonly.schemeLayoutLoadKept'
Check ($ms.Contains('void SaveScheme')) 'modeReadonly.saveSchemeKept'
Check ($mon.Contains('public static string BuildSetMonitorsArgs(IEnumerable<EditableMonitor> mons)')) 'modeReadonly.buildSetMonitorsArgsContract'
Check ($mon.Contains('public static void SetMonitors(string args)')) 'modeReadonly.setMonitorsContract'
Check ($mon.Contains('public static string ApplyScheme(Scheme s)')) 'modeReadonly.applySchemeContract'
Check ($servicesCapture.Contains('mirrorSource')) 'modeReadonly.monitorRefMirrorSource'
Check (-not $schemeModel.Contains('mirrorTarget')) 'modeReadonly.schemeNoMirrorTarget'
Check (-not $schemeModel.Contains('monitorMode')) 'modeReadonly.schemeNoMonitorMode'
Check (-not $schemeModel.Contains('public bool mode;')) 'modeReadonly.schemeNoModeField'
Check (-not $schemeModel.Contains('public string mode;')) 'modeReadonly.schemeNoModeStringField'

# Required localization keys; nothing shared is removed.
Check ($settings.Contains('En["' + $modeKey + '"]')) 'modeReadonly.locMode'
Check ($settings.Contains('En["' + $extendKey + '"]')) 'modeReadonly.locExtend'
Check ($settings.Contains('En["' + $mirrorKey + '"]')) 'modeReadonly.locMirror'
Check ($settings.Contains('En["' + $mirrorShortKey + '"]')) 'modeReadonly.locMirrorShort'
Check ($settings.Contains('En["' + $mirrorNoteKey + '"]')) 'modeReadonly.locMirrorNote'
Check ($settings.Contains('En["' + (U(@(1042,1082,1083))) + '"]')) 'modeReadonly.locOnKept'
Check ($settings.Contains('En["' + (U(@(1042,1099,1082,1083))) + '"]')) 'modeReadonly.locOffKept'

Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
