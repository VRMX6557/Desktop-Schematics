# Etap 21 no-3rd: no MultiMonitorTool/DesktopOK; native Win32 + SysListView32 + .dok/.cfg.
# Pure ASCII; Russian names are built by U().
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0
$root = Split-Path -Parent $PSScriptRoot
$app = Join-Path $root 'Desktop Schematics'

function SrcText([string]$name) { return [System.IO.File]::ReadAllText((Join-Path $app $name), [System.Text.Encoding]::UTF8) }

$mon = Src 'Services.Monitors.cs'
$dn = Src 'DisplayNative.cs'
$ndc = Src 'NativeDisplayCapture.cs'
$ms = Src 'MonitorSetting.cs'
$dok = Src 'DokLayout.cs'
$icons = Src 'DesktopIcons.cs'
$store = Src 'Services.Store.cs'
$layout = Src 'SchemeLayout.cs'
$tools = Src 'Services.cs'
$appx = Src 'App.xaml.cs'
$proj = Src 'MonitorPresets.csproj'
$iss = [System.IO.File]::ReadAllText((Join-Path $root 'installer\DesktopSchematics.iss'), [System.Text.Encoding]::UTF8)
$gitignorePath = Join-Path $root '.gitignore'
$gitignore = ''
if (Test-Path -LiteralPath $gitignorePath) { $gitignore = [System.IO.File]::ReadAllText($gitignorePath, [System.Text.Encoding]::UTF8) }

# ---- 1. No third-party executables / no external process starts ----
$codeAndBuild = ($mon + "`n" + $dn + "`n" + $store + "`n" + $tools + "`n" + $proj + "`n" + $iss + "`n" + $gitignore)
Check (-not $codeAndBuild.Contains('MultiMonitorTool.exe')) 'no3rd.noMultiMonitorToolExe'
Check (-not $codeAndBuild.Contains('DesktopOK.exe')) 'no3rd.noDesktopOKExe'
Check (-not $codeAndBuild.Contains('Tools.Mmt')) 'no3rd.noToolsMmt'
Check (-not $codeAndBuild.Contains('Tools.Dok')) 'no3rd.noToolsDok'
Check (-not $tools.Contains('static string Find(')) 'no3rd.noToolsFind'
Check (-not $tools.Contains('ToolCache')) 'no3rd.noToolCache'
Check (-not $tools.Contains('"mmt"')) 'no3rd.noMmtKey'
Check (-not $tools.Contains('"dok"')) 'no3rd.noDokKey'
Check (-not $mon.Contains('Run(Tools.Mmt')) 'no3rd.noRunMmt'
Check (-not $mon.Contains('Run(Tools.Dok')) 'no3rd.noRunDok'
Check (-not $mon.Contains('/SaveConfig ')) 'no3rd.noExternalSaveConfig'
Check (-not $mon.Contains('/LoadConfig ')) 'no3rd.noExternalLoadConfig'
Check (-not $mon.Contains('Run(Tools.Mmt, "/SetMonitors')) 'no3rd.noExternalSetMonitors'
Check (-not $mon.Contains('/SetPrimary')) 'no3rd.noExternalSetPrimary'
Check (-not $mon.Contains('/enable')) 'no3rd.noExternalEnable'
Check (-not $mon.Contains('/disable')) 'no3rd.noExternalDisable'
Check (-not $mon.Contains('/save /silent')) 'no3rd.noDesktopOkSave'
Check (-not $mon.Contains('/load /silent')) 'no3rd.noDesktopOkLoad'
# DisplaySwitch /extend is preserved (not MMT).
Check ($mon.Contains('DisplaySwitch.exe') -and $mon.Contains('/extend')) 'no3rd.displaySwitchExtend'
Check ($mon.Contains('public static void Extend()')) 'no3rd.extendKept'

# ---- 2. Native ChangeDisplaySettingsEx layer ----
Check ($dn.Contains('ChangeDisplaySettingsEx')) 'no3rd.changeDisplaySettingsEx'
Check ($dn.Contains('ChangeDisplaySettingsExW')) 'no3rd.changeDisplaySettingsExW'
Check ($dn.Contains('EnumDisplaySettingsEx')) 'no3rd.enumDisplaySettingsEx'
Check ($dn.Contains('EnumDisplayDevices')) 'no3rd.enumDisplayDevices'
Check ($dn.Contains('ENUM_CURRENT_SETTINGS') -and $dn.Contains('ENUM_REGISTRY_SETTINGS')) 'no3rd.enumModes'
Check ($dn.Contains('DM_POSITION') -and $dn.Contains('DM_PELSWIDTH') -and $dn.Contains('DM_PELSHEIGHT')) 'no3rd.dmPositionSize'
Check ($dn.Contains('DM_BITSPERPEL') -and $dn.Contains('DM_DISPLAYFREQUENCY') -and $dn.Contains('DM_DISPLAYORIENTATION')) 'no3rd.dmMode'
Check ($dn.Contains('CDS_UPDATEREGISTRY') -and $dn.Contains('CDS_NORESET') -and $dn.Contains('CDS_RESET')) 'no3rd.cdsFlags'
Check ($dn.Contains('CDS_SET_PRIMARY') -and $dn.Contains('CDS_TEST')) 'no3rd.cdsPrimaryTest'
Check ($dn.Contains('DISP_CHANGE_SUCCESSFUL') -and $dn.Contains('DISP_CHANGE_FAILED') -and $dn.Contains('DISP_CHANGE_BADMODE')) 'no3rd.dispChange'
Check ($dn.Contains('DISP_CHANGE_NOTUPDATED') -and $dn.Contains('DISP_CHANGE_BADFLAGS') -and $dn.Contains('DISP_CHANGE_BADPARAM')) 'no3rd.dispChange2'
Check ($dn.Contains('DISPLAY_DEVICE_ACTIVE') -and $dn.Contains('DISPLAY_DEVICE_PRIMARY_DEVICE') -and $dn.Contains('DISPLAY_DEVICE_ATTACHED_TO_DESKTOP')) 'no3rd.displayDeviceFlags'
Check (-not $dn.Contains('SetDisplayConfig')) 'no3rd.noSetDisplayConfig'

# NativeDisplayCapture
Check ($ndc.Contains('EnumDisplayDevices') -and $ndc.Contains('EnumDisplaySettingsEx')) 'no3rd.nativeCapture'
Check ($ndc.Contains('ENUM_CURRENT_SETTINGS') -and $ndc.Contains('ENUM_REGISTRY_SETTINGS')) 'no3rd.nativeCaptureModes'
Check ((Src 'Services.Capture.cs').Contains('public class MonitorInfo')) 'no3rd.monitorInfo'
Check ($mon.Contains('GetMonitors')) 'no3rd.getMonitors'

# Native commands
Check ($mon.Contains('public static void Enable(string ids)')) 'no3rd.enable'
Check ($mon.Contains('public static void Disable(string ids)')) 'no3rd.disable'
Check ($mon.Contains('public static void SetPrimary(string id)')) 'no3rd.setPrimary'
Check ($mon.Contains('public static void SetMonitors(string args)')) 'no3rd.setMonitors'
Check ($mon.Contains('public static void LoadConfig(string path)')) 'no3rd.loadConfig'
Check ($mon.Contains('public static void SaveConfig(string path)')) 'no3rd.saveConfig'

# MonitorSetting
Check ($ms.Contains('class MonitorSetting')) 'no3rd.monitorSetting'
Check ($ms.Contains('public static MonitorSetting FromCfg(CfgMonitor cm)')) 'no3rd.fromCfg'
Check ($ms.Contains('OrientIndex') -and $ms.Contains('BitsPerPixel') -and $ms.Contains('Primary')) 'no3rd.monitorSettingFields'

# ---- 3. Contract preservation ----
Check ($mon.Contains('public static string ApplyScheme(Scheme s)')) 'no3rd.applyScheme'
Check ($appx.Contains('public static bool ApplySchemeInBackground(Scheme p, string source, bool withIcons,')) 'no3rd.applySchemeInBackground'
Check ($appx.Contains('Interlocked.CompareExchange(ref applyingFlag, 1, 0)')) 'no3rd.interlocked'
Check ($appx.Contains('Interlocked.Exchange(ref applyingFlag, 0)')) 'no3rd.interlockedRelease'
Check ($mon.Contains('static bool ApplyConfig(List<CfgMonitor> target, Scheme s, List<string> steps, ref List<MonitorInfo> snap, bool safeLoadConfig)')) 'no3rd.applyConfig'
Check ($mon.Contains('safeLoadConfig')) 'no3rd.safeLoadConfig'
Check ($mon.Contains('public static string BuildSetMonitorsArgs(IEnumerable<EditableMonitor> mons)')) 'no3rd.buildSetMonitorsArgs'
Check ($mon.Contains('static bool EnabledOk(') -and $mon.Contains('static bool DisabledOk(')) 'no3rd.enabledDisabledOk'
Check ($mon.Contains('static bool PrimaryOk(')) 'no3rd.primaryOk'
Check ($mon.Contains('public static bool WaitForDisabled(') -and $mon.Contains('public static bool WaitForLayout(') -and $mon.Contains('public static void WaitStable(')) 'no3rd.waitFor'
Check ($mon.Contains('public class CfgMonitor') -or $store.Contains('public class CfgMonitor')) 'no3rd.cfgMonitor'
Check ($layout.Contains('public static class SchemeLayout')) 'no3rd.schemeLayout'
Check ($store.Contains('public static partial class IconLayoutStore')) 'no3rd.iconLayoutStore'
# .cfg format: no Primary= / Enabled added; orientation swap kept in BuildSetMonitorsArgs.
Check (-not $layout.Contains('AppendLine("Primary=')) 'no3rd.cfgNoPrimary'
Check (-not $layout.Contains('AppendLine("Enabled=')) 'no3rd.cfgNoEnabled'
Check ($mon.Contains('if (orient == 1 || orient == 3)')) 'no3rd.orientSwap'
Check (-not $mon.Contains('cm.BitsPerPixel')) 'no3rd.noCfgMonitorBitsPerPixelField'

# ---- 4. .dok / SysListView32 / IconsSave/IconsLoad ----
Check ($dok.Contains('public class DokEntry') -and $dok.Contains('public static class DokLayout')) 'no3rd.dokLayout'
Check ($dok.Contains('[DesktopOK-Icon-Layout]')) 'no3rd.dokSection'
Check ($dok.Contains('1251') -or $dok.Contains('CP1251')) 'no3rd.dokCp1251'
Check ($dok.Contains('UTF8') -and $dok.Contains('BigEndianUnicode') -and $dok.Contains('Unicode')) 'no3rd.dokEncodings'
Check ($icons.Contains('class DesktopIcons')) 'no3rd.desktopIcons'
Check ($icons.Contains('public static bool IconsSave(string path)')) 'no3rd.iconsSave'
Check ($icons.Contains('public static bool IconsLoad(string path)')) 'no3rd.iconsLoad'
Check ($icons.Contains('FindWindow') -and $icons.Contains('FindWindowEx')) 'no3rd.findWindow'
Check ($icons.Contains('Progman') -and $icons.Contains('WorkerW') -and $icons.Contains('SHELLDLL_DefView') -and $icons.Contains('SysListView32')) 'no3rd.shellWindows'
Check ($icons.Contains('LVM_GETITEMCOUNT') -and $icons.Contains('LVM_GETITEMPOSITION') -and $icons.Contains('LVM_SETITEMPOSITION') -and $icons.Contains('LVM_GETITEMTEXTW')) 'no3rd.lvm'
Check ($icons.Contains('GetWindowThreadProcessId') -and $icons.Contains('OpenProcess')) 'no3rd.process'
Check ($icons.Contains('VirtualAllocEx') -and $icons.Contains('WriteProcessMemory') -and $icons.Contains('ReadProcessMemory') -and $icons.Contains('VirtualFreeEx') -and $icons.Contains('CloseHandle')) 'no3rd.crossProcess'
Check ($icons.Contains('SendMessageTimeout') -and $icons.Contains('SHChangeNotify')) 'no3rd.sendMessageTimeoutShChangeNotify'
Check ($store.Contains('DesktopIcons.IconsSave') -and $store.Contains('DesktopIcons.IconsLoad')) 'no3rd.iconLayoutStoreNative'
Check ($store.Contains('SaveCurrentWithShot') -and $store.Contains('ForbidScreenshots') -and $store.Contains('.png') -and $store.Contains('.shot.txt')) 'no3rd.iconLayoutPreserved'
Check ($store.Contains('.dok')) 'no3rd.dokFormat'
Check (-not $store.Contains('DesktopOK.exe')) 'no3rd.noDesktopOKInStore'
# P/Invoke only in native layer / MonitorService, not EventTriggers.*

# ---- 5. Tools cleanup / root detection ----
Check (-not $tools.Contains('MultiMonitorTool.exe')) 'no3rd.toolsNoMmt'
Check (-not $tools.Contains('DesktopOK.exe')) 'no3rd.toolsNoDok'
Check ($tools.Contains('Directory.Exists(Path.Combine(dir, "userdata"))')) 'no3rd.detectRootUserdata'
Check ($tools.Contains('public static string PresetsDir { get { return Path.Combine(Root, "userdata"); } }')) 'no3rd.userdata'

# ---- 6. csproj + installer + gitignore ----
Check ($proj.Contains('<Compile Include="DisplayNative.cs" />')) 'no3rd.csprojDisplayNative'
Check ($proj.Contains('<Compile Include="NativeDisplayCapture.cs" />')) 'no3rd.csprojNativeCapture'
Check ($proj.Contains('<Compile Include="MonitorSetting.cs" />')) 'no3rd.csprojMonitorSetting'
Check ($proj.Contains('<Compile Include="DokLayout.cs" />')) 'no3rd.csprojDokLayout'
Check ($proj.Contains('<Compile Include="DesktopIcons.cs" />')) 'no3rd.csprojDesktopIcons'
Check (-not $iss.Contains('MultiMonitorTool.exe') -and -not $iss.Contains('DesktopOK.exe')) 'no3rd.issNoThirdPartyExe'
Check (-not $iss.Contains('DesktopOK.template.ini') -and -not $iss.Contains('MultiMonitorTool.template.cfg')) 'no3rd.issNoThirdPartyTemplates'
Check ($iss.Contains('installer\templates\monitors.template.cfg') -and $iss.Contains('DestName: "monitors.cfg"')) 'no3rd.issMonitorsTemplate'
if (Test-Path -LiteralPath $gitignorePath) {
  Check (-not $gitignore.Contains('/DesktopOK.ini') -and -not $gitignore.Contains('/MultiMonitorTool.cfg')) 'no3rd.gitignore'
} else {
  Write-Output 'SKIP no3rd.gitignore (no .gitignore in snapshot)'
}
Check ($proj.Contains('<LangVersion>5</LangVersion>')) 'no3rd.csharp5'

# ---- 7. .scheme.json untouched ----
$schemeStore = Src 'SchemeStore.cs'
Check ($schemeStore.Contains('.scheme.json')) 'no3rd.schemeJson'

Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
