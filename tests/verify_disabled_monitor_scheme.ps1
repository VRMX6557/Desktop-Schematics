# RED/GREEN harness: disabled-but-connected monitors appear; disconnected stays hidden; no data format change.
# Pure ASCII; Russian strings are assembled by U() when needed.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0

$native = try { Src 'NativeDisplayCapture.cs' } catch { '' }
$mon = try { Src 'Services.Monitors.cs' } catch { '' }
$editor = try { Src 'MainWindow.Scheme.cs' } catch { '' }
$displayNative = try { Src 'DisplayNative.cs' } catch { '' }
$schemeLayout = try { Src 'SchemeLayout.cs' } catch { '' }
$schemeStore = try { Src 'SchemeStore.cs' } catch { '' }

function Slice([string]$text, [string]$from, [string]$to) {
  if ([string]::IsNullOrEmpty($text)) { return '' }
  $i = $text.IndexOf($from)
  if ($i -lt 0) { return '' }
  if ([string]::IsNullOrEmpty($to)) { return $text.Substring($i) }
  $j = $text.IndexOf($to, $i + $from.Length)
  if ($j -le $i) { return $text.Substring($i) }
  return $text.Substring($i, $j - $i)
}

$cap = Slice $native 'public static List<MonitorInfo> CaptureMonitors()' 'list.Add(mi);'
$gm = Slice $mon 'public static List<MonitorInfo> GetMonitors()' '// -------- native commands'
$ca = Slice $editor 'List<MonitorInfo> CaptureAllMonitors()' 'void MainTabs_SelectionChanged'
$rs = Slice $editor 'void RenderScheme()' '// --- drag ---'
$save = Slice $editor 'Scheme s = new Scheme' 'mr.brightness'
$apply = Slice $editor 'void BtnApplyScheme_Click' 'static MonitorInfo CloneForApply'
$applyScheme = Slice $mon 'public static string ApplyScheme' 'static string IdOf'

# --- native enumeration: disabled-but-connected vs disconnected ---
Check ($cap -match 'EnumDisplayDevices\s*\(') 'off.native.enumDisplayDevices'
Check ($cap -match 'EnumDisplaySettingsEx\s*\(') 'off.native.enumDisplaySettingsEx'
Check ($cap -match 'DISPLAY_DEVICE_ATTACHED_TO_DESKTOP') 'off.native.attachedFlag'
Check ($cap -match 'DISPLAY_DEVICE_ACTIVE') 'off.native.activeFlag'
Check ($cap -match 'DISPLAY_DEVICE_PRIMARY_DEVICE') 'off.native.primaryFlag'
Check ($cap -match 'DISPLAY_DEVICE_DISCONNECT' -or $displayNative -match 'DISPLAY_DEVICE_DISCONNECT\s*=\s*0x02000000') 'off.native.disconnectFlag'
Check ($cap -match 'monitorPresent') 'off.native.monitorPresent'
Check ($cap -match 'child\.DeviceID') 'off.native.childDeviceId'
Check ($cap -match '!string\.IsNullOrEmpty\s*\(\s*monitorId\s*\)') 'off.native.childEdid'
Check ($cap -match 'child\.StateFlags') 'off.native.childStateFlags'
Check ($cap -match 'DISPLAY_DEVICE_DISCONNECT') 'off.native.childDisconnectChecked'
Check ($cap -notmatch 'monitorPresent\s*=.*monitorName') 'off.native.nameNotEdid'
Check ($cap -match 'if\s*\(\s*!attached\s*&&\s*!monitorPresent\s*\)\s*continue;') 'off.native.keepDisabledConnected'
Check ($cap -notmatch 'if\s*\(\s*!attached\s*\)\s*continue;') 'off.native.oldAttachedSkipRemoved'
Check ($cap -match 'ENUM_CURRENT_SETTINGS') 'off.native.currentSettings'
Check ($cap -match 'ENUM_REGISTRY_SETTINGS') 'off.native.registrySettings'
Check ($cap -match 'haveCurrent') 'off.native.haveCurrent'
Check ($cap -match 'mi\.Active\s*=\s*active\s*&&\s*haveCurrent') 'off.native.activeRequiresCurrent'
Check ($cap -match 'mi\.Disconnected\s*=\s*!monitorPresent\s*&&\s*!active') 'off.native.disconnectedDefinition'
Check ($cap -match 'mi\.Primary\s*=\s*primary\s*&&\s*active') 'off.native.primaryKept'
Check ($cap -match 'mi\.Primary\s*=\s*false' -or $cap -match 'mi\.Primary\s*=\s*primary\s*&&\s*active') 'off.native.disabledPrimaryFalse'
Check ($cap -match 'mi\.DpiScale\s*=\s*DisplayNative\.ReadDpiScalePercent') 'off.native.dpiReadOnly'
Check ($cap -match 'haveCurrent\s*\|\|\s*width\s*>\s*0') 'off.native.geometryKnownOnly'
Check ($cap -notmatch 'ChangeDisplaySettingsEx\s*\(') 'off.native.noMutationInCapture'
Check ($cap -notmatch 'SetDisplayConfig') 'off.native.noSetDisplayConfig'
Check ($cap -notmatch 'MultiMonitorTool' -and $native -notmatch 'DesktopOK') 'off.native.noThirdParty'
Check ($native -match 'ShortIdOf') 'off.native.shortId'
Check ($native -match 'SerialOf') 'off.native.serialBestEffort'
Check ($native -match 'OrientationText') 'off.native.orientation'

# C#5 source checks (no C#6+ constructs introduced by this harness target).
Check ($native -cnotmatch '\bnameof\s*\(' -and $native -cnotmatch '\?\.\w' -and $native -cnotmatch '\?\?=') 'off.csharp5.native'
Check ($mon -cnotmatch '\bnameof\s*\(' -and $mon -cnotmatch '\?\?=') 'off.csharp5.monitors'
Check ($editor -cnotmatch '\bnameof\s*\(' -and $editor -cnotmatch '\?\?=') 'off.csharp5.editor'

# --- MonitorService no-arg preserved + opt-in includeDisabled ---
Check ($mon -match 'public static List<MonitorInfo> GetMonitors\(\)') 'off.getMonitors.noArgPreserved'
Check ($mon -match 'public static List<MonitorInfo> GetMonitors\(bool includeDisabled\)') 'off.getMonitors.includeDisabledOverload'
Check ($gm -match 'NativeDisplayCapture\.CaptureMonitors') 'off.getMonitors.nativeCapture'
Check ($gm -match 'mi\.Disconnected') 'off.getMonitors.disconnectedFlag'
Check ($gm -match 'DisplayDevices\.IsConnected\(mi\.Name\)') 'off.getMonitors.physicalCheck'
Check ($gm -match 'continue;') 'off.getMonitors.skipDisconnected'
Check ($gm -match 'list\.Count == 0') 'off.getMonitors.emptyWarning'
Check ($mon -match 'public static bool IsConnected\(string deviceName\)') 'off.isConnected.helper'
Check ($mon -match 'DISPLAY_DEVICE_ACTIVE') 'off.isConnected.activeFlag'
Check ($mon -match 'monitor\.DeviceID') 'off.isConnected.edid'
Check ($mon -match 'DISPLAY_DEVICE_DISCONNECT') 'off.isConnected.disconnectFlag'
Check ($mon -match 'monitor\.StateFlags') 'off.isConnected.childStateFlags'
Check ($mon -match 'd\.StateFlags\s*&\s*DisplayNative\.DISPLAY_DEVICE_DISCONNECT') 'off.isConnected.adapterDisconnect'
Check ($mon -match 'DisplayDevices\.IsConnected\(m\.Name\)' -or $editor -match 'DisplayDevices\.IsConnected\(m\.Name\)') 'off.callers.physicalCheck'

# includeDisabled must never re-enable disconnected.
$gmFull = Slice $mon 'public static List<MonitorInfo> GetMonitors' '// -------- native commands'
Check ($gmFull -match 'mi\.Disconnected\s*\|\|' -or $gmFull -match 'if\s*\(\s*mi\.Disconnected') 'off.getMonitors.disconnectedAlwaysFiltered'
Check ($gmFull -match 'DisplayDevices\.IsConnected') 'off.getMonitors.isConnectedAlwaysChecked'

# no-arg apply-path is not switched to includeDisabled.
$applySchemeMon = Slice $mon 'public static string ApplyScheme' 'static string IdOf'
Check ($applySchemeMon -match 'GetMonitors\(\)') 'off.apply.noArgGetMonitors'
Check ($applySchemeMon -notmatch 'GetMonitors\(true\)') 'off.apply.notIncludeDisabled'
Check ($applySchemeMon -match 'DisplayDevices\.IsConnected\(cm\.Name\)') 'off.apply.disconnectedSkipped'
$setPrimary = Slice $mon 'public static void SetPrimary' 'public static void SetMonitors'
Check ($setPrimary -match '!m\.Active') 'off.apply.setPrimarySkipsDisabled'
Check ($setPrimary -match 'm\.Disconnected') 'off.apply.setPrimarySkipsDisconnected'
Check ($setPrimary -match 'm\.Active\s*&&\s*!m\.Disconnected') 'off.apply.setPrimaryActiveTarget'

# --- editor CaptureAllMonitors ---
Check ($ca -match 'MonitorService\.GetMonitors\(true\)') 'off.capture.includeDisabled'
Check ($ca -notmatch 'MonitorService\.GetMonitors\(\)\s*\.Where') 'off.capture.noArgRemovedForEditor'
Check ($ca -match '!m\.Disconnected') 'off.capture.dropDisconnected'
Check ($ca -match 'm\.Name\.Length > 0') 'off.capture.nameRequired'
Check ($ca -match 'DisplayDevices\.IsConnected\(m\.Name\)') 'off.capture.physical'
Check ($ca -match 'SchemeLayout\.KnownMonitors') 'off.capture.knownFallback'
Check ($ca -match 'DisplayDevices\.IsConnected\(cm\.Name\)') 'off.capture.knownPhysical'
Check ($ca -match 'Active = false') 'off.capture.knownDisabledActiveFalse'
Check ($ca -match 'Disconnected = false') 'off.capture.knownDisconnectedFalse'
Check ($ca -match 'Primary = false') 'off.capture.knownPrimaryFalse'
Check ($ca -match 'cm\.Width' -and $ca -match 'cm\.Height' -and $ca -match 'cm\.PosX') 'off.capture.knownGeometry'
Check ($editor -match 'em\.Enabled\s*=\s*mi\.Active') 'off.capture.emEnabledFromActive'
Check ($editor -match 'em\.Enabled\s*=\s*cm\.Enabled') 'off.capture.savedSchemeEnabled'
Check ($editor -match 'Active\s*=\s*cm\.Enabled') 'off.capture.openSchemeActive'
Check ($editor -match 'Disconnected\s*=\s*false') 'off.capture.knownDisconnected'

# --- rendering: existing !on; active unchanged; no mutation/apply in render ---
Check ($editor -match 'bool on = em\.Enabled') 'off.render.onFromEnabled'
Check ($rs -match 'if\s*\(\s*!on\s*\)') 'off.render.offBranch'
Check ($rs -match 'Loc\.T\(') 'off.render.localizedState'
Check ($rs -match 'FgDim') 'off.render.fgDim'
Check ($rs -match 'PanelBg') 'off.render.panelBg'
Check ($rs -match 'Opacity\s*=\s*on\s*\?\s*1\s*:\s*0\.8') 'off.render.opacity'
Check ($rs -match 'Canvas\.SetZIndex') 'off.render.zIndex'
Check ($rs -match 'BorderThickness') 'off.render.borderThickness'
Check ($rs -match 'bool isPrimary\s*=\s*on\s*&&\s*em\.Primary' -and $rs -match 'if\s*\(\s*isPrimary\s*\)') 'off.render.primaryStar'
Check ($rs -notmatch 'if\s*\(\s*em\.Primary\s*\)') 'off.render.disabledPrimaryStarHidden'
Check ($rs -match 'SchemeSizeOf') 'off.render.schemeSize'
Check ($rs -match 'MonitorDataPills\.Build') 'off.render.pills'
Check ($rs -match 'SchemeDisplayToggles') 'off.render.displayToggles'
Check ($rs -notmatch 'ChangeDisplaySettingsEx\s*\(') 'off.render.noChangeDisplaySettingsEx'
Check ($rs -notmatch 'MonitorService\.Disable\s*\(') 'off.render.noDisable'
Check ($rs -notmatch 'MonitorService\.Enable\s*\(') 'off.render.noEnable'
Check ($rs -notmatch 'MonitorService\.ApplyScheme\s*\(') 'off.render.noApplyScheme'
Check ($rs -notmatch 'MonitorService\.SetPrimary\s*\(') 'off.render.noSetPrimary'
Check ($rs -notmatch 'em\.Info\.Active\s*=' -and $rs -notmatch 'em\.Enabled\s*=') 'off.render.noMutation'

# --- save / apply invariants ---
Check ($editor -match 'mr\.enabled\s*=\s*em\.Enabled') 'off.save.mrEnabled'
Check ($editor -match 'mr\.primary\s*=\s*em\.Enabled\s*&&\s*em\.Primary') 'off.save.mrPrimary'
Check ($editor -notmatch 'mr\.primary\s*=\s*em\.Primary\s*;') 'off.save.disabledPrimaryNotSaved'
Check ($editor -match 'enabled=em\.Enabled' -or $editor -match 'mr\.enabled\s*=\s*em\.Enabled') 'off.save.enabled'
Check ($schemeLayout -match 'cm\.Enabled\s*=\s*mr\.enabled' -or $schemeLayout -match 'Enabled\s*=\s*mr\.enabled') 'off.layout.enabled'
Check ($schemeLayout -match 'cm\.Primary\s*=\s*mr\.primary\s*&&\s*cm\.Enabled' -or $schemeLayout -match 'Primary\s*=\s*mr\.primary\s*&&\s*mr\.enabled') 'off.layout.disabledPrimaryCleared'
Check ($schemeStore -match '"enabled"') 'off.store.enabledJson'
Check ($schemeStore -match 'enabled') 'off.store.enabledRead'
Check ($schemeLayout -notmatch 'AppendLine\("Enabled=') 'off.format.cfgNoEnabled'
Check ($schemeLayout -notmatch 'AppendLine\("Primary=') 'off.format.cfgNoPrimary'
Check ($apply -match 'Where\(m => m\.Enabled\)') 'off.apply.onlyEnabledToSetMonitors'
Check ($apply -match 'MonitorService\.Disable') 'off.apply.disableOff'
Check ($apply -match 'if\s*\(!m\.Enabled\)\s*continue;') 'off.apply.skipDisabledBrightness'
Check ($mon -match 'DisabledOk') 'off.apply.disabledOk'
Check ($mon -match 'static bool DisabledOk') 'off.apply.disabledOkDefined'
Check ($mon -match 'BuildSetMonitorsArgs\(IEnumerable<EditableMonitor> mons\)') 'off.apply.buildSetMonitorsArgsKept'
Check ($mon -match 'public static void SetMonitors\(string args\)') 'off.apply.setMonitorsKept'
Check ($mon -notmatch 'SetDisplayConfig') 'off.apply.noSetDisplayConfig'

# no data format additions in this harness target
Check ($native -notmatch 'public bool Off' -and $native -notmatch 'DisconnectedJson') 'off.format.monitorInfoUnchangedHint'
Check ($schemeLayout -notmatch 'Enabled\s*=\s*AppendLine') 'off.format.noCfgEnabled'

Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
