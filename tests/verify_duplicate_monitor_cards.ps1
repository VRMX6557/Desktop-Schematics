# RED/GREEN harness: duplicate RTK0012 cards CH-01/02/03/04/07. Pure ASCII.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0

$native = try { Src 'NativeDisplayCapture.cs' } catch { '' }
$mon = try { Src 'Services.Monitors.cs' } catch { '' }
$editor = try { Src 'MainWindow.Scheme.cs' } catch { '' }
$layout = try { Src 'SchemeLayout.cs' } catch { '' }
$capture = try { Src 'Services.Capture.cs' } catch { '' }
$services = try { Src 'Services.cs' } catch { '' }
$schemeStore = try { Src 'Services.Store.cs' } catch { '' }
$xaml = try { Src 'MainWindow.xaml' } catch { '' }
$displayNative = try { Src 'DisplayNative.cs' } catch { '' }
$pills = try { Src 'MonitorDataPills.cs' } catch { '' }

function Slice([string]$text, [string]$from, [string]$to) {
  if ([string]::IsNullOrEmpty($text)) { return '' }
  $i = $text.IndexOf($from)
  if ($i -lt 0) { return '' }
  if ([string]::IsNullOrEmpty($to)) { return $text.Substring($i) }
  $j = $text.IndexOf($to, $i + $from.Length)
  if ($j -le $i) { return $text.Substring($i) }
  return $text.Substring($i, $j - $i)
}

$cap = Slice $native 'public static List<MonitorInfo> CaptureMonitors()' '// Factual per-monitor Windows scale percent'
$gm = Slice $mon 'public static List<MonitorInfo> GetMonitors' '// -------- native commands'
$ca = Slice $editor 'List<MonitorInfo> CaptureAllMonitors()' 'void MainTabs_SelectionChanged'
$refresh = Slice $editor 'void BtnRefreshScheme_Click' '// A scheme label lives only in UI'
$open = Slice $editor 'void OpenSchemeInEditor' '// A user can also create a scheme from current state'
$freq = Slice $editor 'Action updateFreqList' 'orientCol.Children.Add'
$res = Slice $editor '// Resolution' '// Mode + state'
$km = Slice $layout 'public static List<CfgMonitor> KnownMonitors' 'internal static void ParseSummary'
$savecfg = Slice $layout 'public static void SaveConfig' 'internal static void ParseCfgFile'
$rs = Slice $editor 'void RenderScheme()' '// --- drag ---'
$bep = Slice $editor 'void BuildEditorPanel()' '// A user can choose a name'
$sp = Slice $editor 'static void SetPrimary' '// User zoom'

# CH-01 dedup key and native enumeration
Check ($native -match 'MonitorKey\s*\(') 'dup.monitorKey'
Check ($native -match 'DedupMonitor') 'dup.nativeDedup'
Check ($native -match 'OrdinalIgnoreCase') 'dup.ordinalIgnoreCase'
Check ($native -match 'MonitorId') 'dup.monitorId'
Check ($native -match 'ShortId') 'dup.shortId'
Check ($native -match 'Name') 'dup.nameFallback'
Check ($native -match 'PreferMonitor') 'dup.preferMonitor'
Check ($native -match 'AddMonitor') 'dup.addMonitor'
Check ($cap -match 'DISPLAY_DEVICE_DISCONNECT') 'dup.disconnectFiltered'
Check ($cap -match 'if\s*\(\s*!attached\s*&&\s*!monitorPresent\s*\)\s*continue;') 'dup.disabledKept'
Check ($cap -notmatch 'if\s*\(\s*!mi\.Active\s*\)\s*continue;') 'dup.noActiveOnlyFilter'
Check ($native -match 'HasMode') 'dup.hasMode'
Check ($native -match 'HasPosition') 'dup.hasPosition'
Check ($native -match 'DM_POSITION') 'dup.dmPosition'
Check ($displayNative -match 'DM_POSITION\s*=\s*0x00000020') 'dup.dmPositionConst'
Check ($native -match 'mi\.Primary\s*=\s*primary\s*&&\s*active') 'dup.nativePrimaryActive'
Check ($native -match 'mi\.Disconnected\s*=\s*!monitorPresent\s*&&\s*!active') 'dup.disabledNotDisconnected'

# MonitorService no-arg + dedup + Primary
Check ($mon -match 'public static List<MonitorInfo> GetMonitors\(\)') 'dup.noArgPreserved'
Check ($mon -match 'return GetMonitors\(false\)') 'dup.noArgIncludeDisabledFalse'
Check ($mon -match 'public static List<MonitorInfo> GetMonitors\(bool includeDisabled\)') 'dup.includeDisabled'
Check ($mon -match 'DedupMonitorInfos') 'dup.serviceDedup'
Check ($mon -match 'OrdinalIgnoreCase') 'dup.serviceOrdinalIgnoreCase'
Check ($gm -match 'mi\.Disconnected') 'dup.serviceDisconnectedFiltered'
Check ($gm -match '!includeDisabled\s*&&\s*!mi\.Active') 'dup.serviceDisabledOptIn'
Check ($mon -match 'Primary\s*&&\s*Active') 'dup.servicePrimaryActive'
Check ($mon -match 'Primary\s*&&\s*!.*Disconnected') 'dup.servicePrimaryNotDisconnected'
Check ($mon -match 'SetPrimary\s*\(' -and $mon -match 'm\.Active') 'dup.serviceSetPrimaryActive'
Check ($mon -notmatch 'Width\s*=\s*.*\?\s*.*:\s*1920' -or $mon -match 'ApplySettings') 'dup.serviceNoInventedModeCaveat'
Check ($mon -match 'sb.AppendLine\("Width="\s*\+\s*\(mi\.Width\s*>\s*0\s*\?\s*mi\.Width\s*:\s*0\)\)') 'dup.writeCfgNo1920'
Check ($mon -match 'sb.AppendLine\("Height="\s*\+\s*\(mi\.Height\s*>\s*0\s*\?\s*mi\.Height\s*:\s*0\)\)') 'dup.writeCfgNo1080'

# CaptureAllMonitors + KnownMonitors + editorMonitors
Check ($ca -match 'MonitorService\.GetMonitors\(true\)') 'dup.captureIncludeDisabled'
Check ($ca -match 'DedupMonitorInfos') 'dup.captureFinalDedup'
Check ($ca -match 'SchemeLayout\.KnownMonitors') 'dup.captureKnownMonitors'
Check ($ca -notmatch 'em\.Freq\s*=\s*cm\.Freq\s*>\s*0\s*\?\s*cm\.Freq\s*:\s*60') 'dup.noKnownFreq60'
Check ($ca -match 'em\.Freq\s*=\s*cm\.Freq') 'dup.knownFreqPreserved'
Check ($ca -match 'HasMode') 'dup.knownHasMode'
Check ($ca -match 'HasPosition') 'dup.knownHasPosition'
Check ($refresh -notmatch 'em\.Freq\s*=\s*mi\.Freq\s*>\s*0\s*\?\s*mi\.Freq\s*:\s*60') 'dup.noRefreshFreq60'
Check ($refresh -match 'em\.Freq\s*=\s*mi\.Freq') 'dup.refreshFreqPreserved'
Check ($refresh -match 'em\.HasPosition') 'dup.refreshHasPosition'
Check ($km -match 'seenMonitors') 'dup.knownSeen'
Check ($km -match 'MonitorKey\s*\(') 'dup.knownKey'
Check ($km -notmatch 'seenMonitors\.Add\(cm\.Name\)\s*;\s*//') 'dup.knownNotNameOnly'
Check ($layout -match 'Primary\s*=.*mr\.enabled' -or $layout -match 'Primary\s*=.*Enabled') 'dup.layoutPrimaryActive'

# CH-02 no fake 0x0 / no invented real resolution
Check ($editor -match 'ResolutionText\s*\(') 'dup.resolutionText'
Check ($editor -match 'HasMode') 'dup.editorHasMode'
Check ($res -notmatch 'resBox\.Items\.Insert\(0,\s*curRes\)\s*;' -or $editor -match 'if\s*\(!string\.IsNullOrEmpty\(curRes\)') 'dup.noInsertEmptyResolution'
Check ($res -match 'curRes\s*=\s*ResolutionText') 'dup.curResFromResolutionText'
Check ($editor -match '0.0.*1.-1' -or $editor -match '\\u2014') 'dup.dashUnicode'
Check ($editor -notmatch 'string curRes = em\.Info\.Width \+ ".*" \+ em\.Info\.Height') 'dup.noRawCurRes'
Check ($rs -match 'ModeSizeText') 'dup.canvasModeSizeText'
Check ($savecfg -notmatch 'Width\s*=\s*.*\?\s*.*:\s*1920') 'dup.saveCfgNo1920'
Check ($savecfg -notmatch 'Height\s*=\s*.*\?\s*.*:\s*1080') 'dup.saveCfgNo1080'
Check ($savecfg -notmatch 'DisplayFrequency\s*=\s*.*\?\s*.*:\s*60') 'dup.saveCfgNoFreq60'
Check ($savecfg -match 'DisplayFrequency=') 'dup.saveCfgFreq'

# CH-03 no invented 60 Hz
Check ($editor -notmatch 'em\.Freq\s*=\s*mi\.Freq\s*>\s*0\s*\?\s*mi\.Freq\s*:\s*60') 'dup.noEmFreq60'
Check ($freq -notmatch 'curFreq\s*=\s*emLocal\.Freq\s*>\s*0\s*\?\s*emLocal\.Freq\s*:\s*60') 'dup.noCurFreq60'
Check ($freq -notmatch 'freqCombo\.Items\.Add\(curFreq\.ToString\(\)\)' -or $freq -match 'hasFreq') 'dup.freqHasFreq'
Check ($freq -match 'hasFreq') 'dup.freqHasFreqExplicit'
Check ($editor -notmatch 'em\.Freq\s*=\s*cm\.Freq\s*>\s*0\s*\?\s*cm\.Freq\s*:\s*60') 'dup.noOpenFreq60'
Check ($savecfg -notmatch 'DisplayFrequency\s*=\s*\(em\.Freq\s*>\s*0\s*\?\s*em\.Freq\s*:\s*60\)') 'dup.noSaveFreq60'
Check ($editor -match 'emLocal\.Freq\s*=\s*f' -or $editor -match 'em\.Freq\s*=\s*f') 'dup.realFreqEditable'

# CH-04 no fake X=0/Y=0, 0/0, 0,0
Check ($editor -match 'HasPosition') 'dup.positionHasPosition'
Check ($editor -match 'XPositionText') 'dup.xPositionText'
Check ($editor -match 'YPositionText') 'dup.yPositionText'
Check ($editor -match 'PositionText') 'dup.positionText'
Check ($editor -match 'emLocal\.HasPosition\s*=\s*true') 'dup.userPositionMarksKnown'
Check ($editor -match 'posSummary') 'dup.summaryNoFakeZeroPosition'
Check ($savecfg -match 'PositionX=' -and $savecfg -match 'em\.HasPosition\s*\?' -and $savecfg -match 'em\.X\.ToString\(\)') 'dup.positionPersistence'
Check ($savecfg -notmatch 'PositionX="\s*\+\s*em\.X\s*;' -and $savecfg -notmatch 'PositionX="\s*\+\s*em\.X\s*\r?$') 'dup.noAlwaysSaveZeroPosition'
Check ($layout -match 'HasPositionX' -and $layout -match 'HasPositionY' -and $layout -match 'HasPosition\s*=\s*cur\.HasPositionX\s*&&\s*cur\.HasPositionY') 'dup.positionReload'
Check ($layout -match 'cm\.HasPosition\s*=\s*true' -and $layout -match 'cm\.HasPositionX\s*=\s*true' -and $layout -match 'cm\.HasPositionY\s*=\s*true') 'dup.positionSummaryReload'
Check ($editor -match 'HasPosition\s*=\s*cm\.HasPosition' -and $editor -match 'em\.HasPosition\s*=\s*cm\.HasPosition') 'dup.knownPositionNotAlwaysKnown'
Check ($schemeStore -match 'HasPosition') 'dup.cfgHasPositionInMemory'
Check ($services -match 'HasPosition') 'dup.editableHasPosition'
Check ($capture -match 'HasPosition') 'dup.monitorInfoHasPosition'
Check ($capture -match 'HasMode') 'dup.monitorInfoHasMode'
Check ($rs -notmatch 'Text\s*=\s*em\.X\s*\+\s*", "\s*\+\s*em\.Y\s*,' -or $rs -match 'PositionText') 'dup.noRawPositionText'
Check ($editor -notmatch 'xBox\.Text\s*=\s*em\.X\.ToString\(\)' -or $editor -match 'XPositionText') 'dup.noRawXBox'
Check ($editor -notmatch 'yBox\.Text\s*=\s*em\.Y\.ToString\(\)' -or $editor -match 'YPositionText') 'dup.noRawYBox'

# CH-01 counts after dedup + CH-09 removed duplicate hint
Check ($xaml -notmatch 'x:Name="SchemeHint"') 'dup.noSchemeHint'
Check ($xaml -notmatch 'TextTrimming="CharacterEllipsis"') 'dup.hintNoTrim'
Check ($editor -notmatch 'SchemeHint\.Text') 'dup.noSchemeHintText'
Check ($editor -match ('SetStatus\(Loc\.T\("' + (U (0x421,0x445,0x435,0x43C,0x430,0x20,0x43E,0x431,0x43D,0x43E,0x432,0x43B,0x435,0x43D,0x430,0x20)) + '\("')) 'dup.bottomStatusOnly'
Check ($editor -match 'editorMonitors\.Count') 'dup.countEditorMonitors'
Check ($editor -match 'offCount') 'dup.offCount'
Check ($editor -match '!m\.Enabled') 'dup.offCountDisabled'

# RenderScheme + mark + CH-05 not touched + CH-06 not separate
Check ($rs -match 'renderMonitors') 'dup.renderDedup'
Check ($rs -match 'markData') 'dup.markKept'
Check ($rs -match 'M0,6 L6,0 L12,6') 'dup.markTop'
Check (([regex]::Matches($rs, 'MonitorDataPills\.Build')).Count -eq 1) 'dup.pillsOnce'
Check ($pills -match 'root.Children.Add\(Pill\("SchemeDataSunBrush"') 'dup.pillsSun'
Check ($pills -match 'root.Children.Add\(Pill\("SchemeDataMoonBrush"') 'dup.pillsMoon'
Check ($editor -notmatch 'pillBrightness\s*=\s*null\s*;\s*//.*CH-05') 'dup.noCh05'
Check ($sp -match 'if\s*\(!who\.Enabled\)\s*return;') 'dup.primaryDisabledRejected'
Check ($sp -match 'em\.Primary\s*=\s*\(em\s*==\s*who\s*&&\s*em\.Enabled\)' -or $sp -match 'em\.Primary\s*=\s*\(em\s*==\s*who\)\s*&&\s*em\.Enabled') 'dup.primaryActiveOnlySet'

# CH-08 disabled last-known placement/mode; applied when enabled; CH-01 dup + mark + CH-05/CH-06 preserved
Check ($editor -match 'Cursor\s*=\s*panning\s*\?\s*Cursors\.ScrollAll\s*:\s*Cursors\.SizeAll') 'dup.ch08.cursorSizeAll'
Check ($editor -notmatch 'if\s*\(\s*!on\s*\).*dragEm' -and $editor -notmatch 'if\s*\(\s*!em\.Enabled\s*\).*dragEm') 'dup.ch08.noDisabledDragGuard'
Check ($editor -match 'dragEm\.X\s*=\s*nx' -and $editor -match 'dragEm\.Y\s*=\s*ny') 'dup.ch08.dragXY'
Check ($editor -match 'dragEm\.HasPosition\s*=\s*true') 'dup.ch08.dragSetsHasPosition'
Check ($editor -match 'MouseLeftButtonDown\s*\+=\s*SchemeBorder_MouseLeftButtonDown' -and $editor -match 'MouseMove\s*\+=\s*SchemeBorder_MouseMove' -and $editor -match 'MouseLeftButtonUp\s*\+=\s*SchemeBorder_MouseLeftButtonUp') 'dup.ch08.dragEvents'
Check ($editor -match 'EnsureAllMonitorsTouch') 'dup.ch08.snapIncludesDisabled'
$schemeSize = Slice $editor 'static Size SchemeSizeOf(EditableMonitor em)' 'double CurrentScale()'
Check ($schemeSize -match 'em\.Info\.Width' -and $schemeSize -match 'em\.Info\.Height' -and $schemeSize -match 'em\.OrientIndex' -and $schemeSize -match 'em\.Info\.OrientIndex') 'dup.ch08.schemeSizeLastKnown'
Check ($editor -match 'ModeSizeText\(em\)' -and $editor -match 'em\.Info\.HasMode') 'dup.ch08.modeSizeNotFake'
Check ($mon -match 'em\.Freq\s*>\s*0\s*\?\s*em\.Freq\s*:\s*\(mi\.Freq\s*>\s*0\s*\?\s*mi\.Freq\s*:\s*0\)') 'dup.ch08.freqLastKnownNo60'
Check ($mon -match 'int width = mi\.Width\s*>\s*0\s*\?\s*mi\.Width\s*:\s*0' -and $mon -match 'int height = mi\.Height\s*>\s*0\s*\?\s*mi\.Height\s*:\s*0') 'dup.ch08.modeLastKnownNo1920'
Check ($mon -notmatch 'int freq = em\.Freq\s*>\s*0\s*\?\s*em\.Freq\s*:\s*\(mi\.Freq\s*>\s*0\s*\?\s*mi\.Freq\s*:\s*60\)') 'dup.ch08.noInvented60'
Check ($mon -notmatch 'int width = mi\.Width\s*>\s*0\s*\?\s*mi\.Width\s*:\s*1920' -and $mon -notmatch 'int height = mi\.Height\s*>\s*0\s*\?\s*mi\.Height\s*:\s*1080') 'dup.ch08.noInvented1920x1080'
Check ($mon -match 's\.Freq\s*>\s*0\s*\?\s*s\.Freq\s*:\s*dm\.dmDisplayFrequency' -and $mon -match 's\.Width\s*>\s*0\s*\?\s*s\.Width\s*:\s*dm\.dmPelsWidth') 'dup.ch08.applyFallsBackCurrentNotInvented'
Check ($editor -match 'string args = MonitorService\.BuildSetMonitorsArgs\(snapshot\.Where\(m\s*=>\s*m\.Enabled\)\)' -and $mon -match 'CDS_SET_PRIMARY') 'dup.ch08.applyEnabledSaved'
Check ($mon -match 'PrimaryOk') 'dup.ch08.primaryActiveOnly'
Check ($editor -match 'mr\.summary = string\.Format' -and $editor -match 'em\.Info\.Width' -and $editor -match 'em\.Freq' -and $editor -match 'em\.X' -and $editor -match 'em\.Y') 'dup.ch08.summaryLastKnown'
Check ($savecfg -match 'DisplayFrequency=' -and $savecfg -match 'PositionX=' -and $savecfg -match 'PositionY=' -and $savecfg -match 'Width=' -and $savecfg -match 'Height=') 'dup.ch08.savedCfg'
Check ($km -match 'Freq' -and $km -match 'PosX' -and $km -match 'Width' -and $km -match 'Height' -and $km -match 'OrientIndex' -and $km -match 'HasPosition') 'dup.ch08.knownMonitorsLastKnown'

# C#5 no new syntax in touched files
Check ($native -cnotmatch '\bnameof\s*\(' -and $native -cnotmatch '\?\.\w' -and $native -cnotmatch '\?\?=') 'dup.csharp5.native'
Check ($mon -cnotmatch '\bnameof\s*\(' -and $mon -cnotmatch '\?\?=') 'dup.csharp5.mon'
Check ($editor -cnotmatch '\bnameof\s*\(' -and $editor -cnotmatch '\?\?=') 'dup.csharp5.editor'
Check ($layout -cnotmatch '\bnameof\s*\(' -and $layout -cnotmatch '\?\?=') 'dup.csharp5.layout'

# no data format additions
Check ($capture -notmatch 'public bool HasMode\s*=\s*.*Json') 'dup.noSerializedMode'
Check ($capture -notmatch 'public bool HasPosition\s*=\s*.*Json') 'dup.noSerializedPosition'

Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
