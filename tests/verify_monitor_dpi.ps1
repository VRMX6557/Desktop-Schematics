# Stage126 removes per-monitor DPI/scale display; in-memory DpiScale machinery remains.
# Native read-only GetDpiForMonitor/MDT_EFFECTIVE_DPI still feeds MonitorInfo.DpiScale; re-read after Apply/render triggers.
# em.DpiScale app-stored untouched; .cfg schemes without live source -> Info.DpiScale=100; fallback 100; no scale in /SetMonitors.
# Pure ASCII; no GUI; no Apply.
$repo = Split-Path -Parent $PSScriptRoot
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$fail = 0

$dn = Src 'DisplayNative.cs'
$ndc = Src 'NativeDisplayCapture.cs'
$cap = Src 'Services.Capture.cs'
$mon = Src 'Services.Monitors.cs'
$ms = Src 'MainWindow.Scheme.cs'
$svc = Src 'Services.cs'
$store = Src 'Services.Store.cs'
$appx = Src 'App.xaml.cs'

# ---- 1. Native GetDpiForMonitor (shcore.dll, C#5, MDT_EFFECTIVE_DPI=0, out uint, hMonitor) ----
Check ($dn.Contains('shcore.dll')) 'dpi.shcoreDll'
Check ($dn.Contains('GetDpiForMonitor')) 'dpi.getDpiForMonitor'
Check ($dn.Contains('MDT_EFFECTIVE_DPI')) 'dpi.mdtEffective'
Check ($dn.Contains('MDT_EFFECTIVE_DPI = 0')) 'dpi.mdtEffectiveZero'
Check ($dn.Contains('out uint')) 'dpi.outUint'
Check ($dn.Contains('dpiX') -and $dn.Contains('dpiY')) 'dpi.dpiXY'
Check ($dn.Contains('IntPtr hMonitor') -or $dn.Contains('IntPtr hmonitor')) 'dpi.hMonitorParam'
Check ($dn.Contains('96')) 'dpi.base96'
Check ($dn.Contains('Math.Round')) 'dpi.round'
Check ($dn.Contains('* 100')) 'dpi.times100'
Check ($dn.Contains('100')) 'dpi.fallback100'
Check ($dn.Contains('DllNotFoundException')) 'dpi.catchDllMissing'
Check ($dn.Contains('EntryPointNotFoundException')) 'dpi.catchEntryPoint'
Check ($dn.Contains('return 100') -or $dn.Contains('return DPI_SCALE_FALLBACK')) 'dpi.fallbackReturn'
Check ($dn.Contains('DPI_SCALE_FALLBACK = 100')) 'dpi.fallbackConst'
Check ($dn.Contains('hMonitor == IntPtr.Zero')) 'dpi.zeroHandleGuard'
# read-only: no system scale write
Check (-not $dn.Contains('SetProcessDpiAwareness')) 'dpi.noSetDpiAwareness'
Check (-not $dn.Contains('SetThreadDpiAwarenessContext')) 'dpi.noSetThreadDpi'

# ---- 2. hMonitor from NativeDisplayCapture.CaptureMonitors ----
Check ($ndc.Contains('public static List<MonitorInfo> CaptureMonitors()')) 'dpi.captureMonitorsKept'
Check ($ndc.Contains('EnumDisplayMonitors')) 'dpi.enumDisplayMonitors'
Check ($ndc.Contains('GetMonitorInfo')) 'dpi.getMonitorInfo'
Check ($ndc.Contains('MONITORINFOEX')) 'dpi.monitorInfoEx'
Check ($ndc.Contains('szDevice')) 'dpi.szDevice'
Check ($ndc.Contains('hMonitor')) 'dpi.hMonitor'
Check ($ndc.Contains('ReadDpiScalePercent') -or $ndc.Contains('GetDpiForMonitor')) 'dpi.nativeRead'

# hMonitor enumeration natives live in DisplayNative (style reuse)
Check ($dn.Contains('EnumDisplayMonitors')) 'dpi.enumInDisplayNative'
Check ($dn.Contains('GetMonitorInfo')) 'dpi.getMonitorInfoInDisplayNative'
Check ($dn.Contains('MonitorEnumProc')) 'dpi.monitorEnumProc'

# ---- 3. MonitorInfo.DpiScale = 100, fill, data shape unchanged ----
Check ($cap.Contains('public class MonitorInfo')) 'dpi.monitorInfoKept'
Check ($cap.Contains('public int DpiScale = 100;')) 'dpi.monitorInfoDpiScale100'
Check ($ndc.Contains('DpiScale')) 'dpi.fillsDpiScale'
# no DpiScale added to serialized CfgMonitor / scheme data
Check ($store.Contains('public class CfgMonitor')) 'dpi.cfgMonitorKept'
$cfgBody = ''
$ci = $store.IndexOf('public class CfgMonitor')
if ($ci -ge 0) {
  $cj = $store.IndexOf('}', $ci)
  if ($cj -lt 0) { $cj = $store.Length - 1 }
  $cfgBody = $store.Substring($ci, $cj - $ci)
}
Check (-not $cfgBody.Contains('DpiScale')) 'dpi.cfgMonitorNoDpiScale'
Check (-not $ms.Contains('DpiScale = Convert') -and -not $ms.Contains('DpiScale = int.Parse')) 'dpi.cfgNotReadFromCfg'

# ---- 4. Stage 126: per-monitor scale display removed; in-memory DPI machinery retained ----
Check ($ms.Contains('Text = ModeSizeText(em),')) 'dpi.cardLabelNoInfoScale'
Check (-not $ms.Contains('emInfo.DpiScale + "%"')) 'dpi.cardLabelNoInfoDpiPercent'
Check (-not $ms.Contains('em.Info.DpiScale + "%"')) 'dpi.cardLabelNoInfoDpiPercentRendered'
Check (-not $ms.Contains('DpiScale + "%"')) 'dpi.noDpiScalePercentRendered'
Check (-not $ms.Contains('DpiScale%')) 'dpi.noDpiScalePercentMarker'
Check (-not $ms.Contains('var dpiBox')) 'dpi.noDpiBox'
Check (-not $ms.Contains('var dpiCol')) 'dpi.noDpiCol'
Check (-not $ms.Contains('int[] dpiValues')) 'dpi.noDpiValues'
Check (-not $ms.Contains('emSize.Height + ", " + em.DpiScale + "%"')) 'dpi.cardLabelNotEmDpiScale'
Check ($ms.Contains('em.DpiScale = scales.ContainsKey(key) ? scales[key] : 100;')) 'dpi.emDpiScalePreserved'
Check ($svc.Contains('public static void SaveScale(')) 'dpi.saveScaleKept'
Check ($svc.Contains('public static Dictionary<string, int> LoadScales(')) 'dpi.loadScalesKept'
Check ($svc.Contains('public int DpiScale')) 'dpi.editableDpiScaleKept'
Check ($cap.Contains('public int DpiScale')) 'dpi.monitorInfoDpiScaleKept'
Check ($ms.Contains('scales')) 'dpi.scalesKept'
Check ($ms.Contains('modeBox')) 'dpi.modeBoxKept'
Check ($ms.Contains('modeCol')) 'dpi.modeColKept'
Check ($ms.Contains('modeBox.Tag')) 'dpi.modeExtendTag'
Check ($ms.Contains('modeBox.SelectedIndex')) 'dpi.modeExtendSelected'
Check ($ms.Contains('modeBox.IsEnabled = em.Enabled;')) 'dpi.modeFollowsEnabled'
Check ($ms.Contains('var stateBtn')) 'dpi.stateBtnKept'
Check ($ms.Contains('emLocal.Enabled = enabled;')) 'dpi.stateBtnSetsEnabled'
Check ($ms.Contains('if (!enabled && emLocal.Primary)')) 'dpi.primaryCannotDisable'
Check ($ms.Contains('emLocal.Primary = false;') -or $ms.Contains('emLocal.Primary = false')) 'dpi.modeMirrorClearsPrimary'
Check (-not $ms.Contains('replacement.Primary = true;')) 'dpi.disabledDoesNotMovePrimary'
Check (-not $ms.Contains('em.DpiScale +')) 'dpi.noRenderedEmDpiScale'
Check (-not $ms.Contains('emLocal.DpiScale +')) 'dpi.noRenderedEmLocalDpiScale'

# ---- 5. .cfg scheme without live source -> Info.DpiScale = 100 ----
Check ($ms.Contains('OpenSchemeInEditor')) 'dpi.openSchemeKept'
Check ($ms.Contains('showingPresetScheme')) 'dpi.showingPresetScheme'
Check ($ms.Contains('RefreshLiveDpiScales')) 'dpi.refreshLiveDpiScales'
Check ($ms.Contains('if (showingPresetScheme) return;')) 'dpi.cfgNotRefreshed'
Check (-not $ms.Contains('mi.DpiScale = cm.')) 'dpi.cfgDpiFromCfgNo'
Check (-not $ms.Contains('DpiScale = cm.DpiScale')) 'dpi.cfgDpiFromCfgNo2'

# ---- 6. Post-apply: fresh re-capture + update em + RenderScheme (not changing ApplyScheme) ----
Check ($ms.Contains('void BtnApplyScheme_Click')) 'dpi.applyClickKept'
Check ($ms.Contains('RefreshSchemeDpiAfterApply')) 'dpi.postApplyRefresh'
$rab = ''
$ai = $ms.IndexOf('void BtnApplyScheme_Click')
$ri = $ms.IndexOf('RefreshSchemeDpiAfterApply', $ai)
Check ($ai -ge 0 -and $ri -gt $ai) 'dpi.postApplyCalledInApplyClick'
$pbody = ''
$pi = $ms.IndexOf('void RefreshSchemeDpiAfterApply')
if ($pi -ge 0) {
  $pj = $ms.IndexOf('void ', $pi + 8)
  if ($pj -lt 0) { $pj = $ms.Length - 1 }
  $pbody = $ms.Substring($pi, $pj - $pi)
}
Check ($pbody.Contains('CaptureAllMonitors') -or $pbody.Contains('SchemeSnapshot')) 'dpi.postApplyRecapture'
Check ($pbody.Contains('em.Info.DpiScale')) 'dpi.postApplyUpdateEm'
Check ($pbody.Contains('RenderScheme()')) 'dpi.postApplyRender'
Check ($pbody.Contains('DpiScale')) 'dpi.postApplyFreshScale'

# ---- 7. Apply contract untouched ----
Check ($mon.Contains('public static string ApplyScheme(Scheme s)')) 'dpi.applySchemeContract'
Check ($appx.Contains('public static bool ApplySchemeInBackground(Scheme p, string source, bool withIcons,')) 'dpi.applySchemeInBackgroundContract'
Check ($appx.Contains('MonitorService.ApplyScheme(')) 'dpi.applySchemeCalled'
Check ($appx.Contains('Interlocked.CompareExchange(ref applyingFlag, 1, 0)')) 'dpi.interlocked'
Check ($appx.Contains('Interlocked.Exchange(ref applyingFlag, 0)')) 'dpi.interlockedRelease'
Check ($mon.Contains('public static void SetMonitors(string args)')) 'dpi.setMonitorsContract'
Check ($mon.Contains('public static string BuildSetMonitorsArgs(IEnumerable<EditableMonitor> mons)')) 'dpi.buildSetMonitorsArgsContract'
# NO scale added to /SetMonitors
$bi = $mon.IndexOf('public static string BuildSetMonitorsArgs')
$body = ''
if ($bi -ge 0) {
  $bj = $mon.IndexOf('return string.Join', $bi)
  if ($bj -lt 0) { $bj = $mon.Length - 1 }
  $body = $mon.Substring($bi, $bj - $bi)
}
Check (-not $body.Contains('DpiScale')) 'dpi.noScaleInSetMonitorsArgs'
Check (-not $body.Contains('Masshtab')) 'dpi.noScaleInSetMonitorsArgs2'
Check ($mon.Contains('ChangeDisplaySettingsEx')) 'dpi.changeDisplaySettingsExKept'
Check (-not $mon.Contains('em.DpiScale = ')) 'dpi.emDpiScaleNotWrittenByApply'
Check (-not $mon.Contains('mi.DpiScale = ')) 'dpi.noInfoMutationApply'

Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
