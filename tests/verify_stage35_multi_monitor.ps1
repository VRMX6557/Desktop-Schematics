$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$fail = 0

$ndc = Src 'NativeDisplayCapture.cs'
$mm = Src 'Services.Monitors.cs'
$ms = Src 'MainWindow.Scheme.cs'
$md = Src 'MainWindow.Demo.cs'
$sl = Src 'SchemeLayout.cs'
$ss = Src 'SchemeStore.cs'
$pc = Src 'Profiles.Compatibility.cs'
$sc = Src 'Services.Capture.cs'
$sw = Src 'Services.Windows.cs'
$mt = Src 'EventTriggers.Monitor.cs'
$dm = Src 'DemoMode.cs'
$shot = Src 'ShotViewer.Bounds.cs'
$mirror = Src 'MirrorSchemePlanner.cs'

# --- native enumeration / capture: dynamic lists, bound >= 4 ---
Check ($ndc -match 'List<MonitorInfo> CaptureMonitors\(\)') 'ndc.captureList'
Check ($ndc -match 'for \(int i = 0; i < 16; i\+\+\)') 'ndc.enumBound16'
Check (-not ($ndc -match 'i < 3\b')) 'ndc.noCap3'
Check ($ndc -match 'AddMonitor\(list, mi\);') 'ndc.addMonitor'
Check ($ndc -match 'return DedupMonitor\(list\);') 'ndc.dedupList'
Check ($ndc -match 'EnumDisplayMonitors\(IntPtr\.Zero, IntPtr\.Zero,') 'ndc.hMonitorMap'
Check ($ndc -match 'internal static string ShortIdOf') 'ndc.identity'

# --- MonitorService: snapshot / dedup / apply are list based ---
Check ($mm -match 'List<MonitorInfo> GetMonitors\(bool includeDisabled\)') 'mm.getMonitorsList'
Check ($mm -match 'foreach \(MonitorInfo mi in captured\)') 'mm.foreachCaptured'
Check ($mm -match 'public static List<MonitorInfo> DedupMonitorInfos') 'mm.dedupList'
Check ($mm -match 'foreach \(MonitorInfo mi in input\)') 'mm.dedupForeach'
Check ($mm -match 'public static string BuildSetMonitorsArgs') 'mm.buildArgs'
Check ($mm -match 'foreach \(EditableMonitor em in mons\)') 'mm.buildArgsForeach'
Check ($mm -match 'static bool LayoutOk\(List<MonitorInfo> actual, IEnumerable<EditableMonitor> mons\)') 'mm.layoutOkAll'
Check ($mm -match 'for \(int i = 0; i < 16; i\+\+\)') 'mm.displayDevicesBound16'
Check (-not ($mm -match '(monitors|mons|list|result)\.Count\s*(<=?|==)\s*3\b')) 'mm.noCap3'

# --- SchemeLayout: arbitrary MonitorRef / cfg sections ---
Check ($sl -match 'foreach \(MonitorRef raw in s\.monitors\)') 'sl.loadRaw'
Check ($sl -match 'foreach \(MonitorRef mr in s\.monitors\)') 'sl.loadMerge'
Check ($sl -match 'sb\.AppendLine\("\[Monitor" \+ \(i\+\+\) \+ "\]"\);') 'sl.saveDynamicSections'
Check ($sl -match 'foreach \(EditableMonitor em in mons\)') 'sl.saveForeach'
Check ($sl -match 'foreach \(string raw in File\.ReadAllLines\(cfg\)\)') 'sl.parseAllLines'
Check ($sl -match 'res\.Add\(cur\);') 'sl.parseAnySection'
Check (-not ($sl -match 'res\.Count\s*(<=?|==)\s*3\b')) 'sl.noCap3'

# --- SchemeStore: arbitrary MonitorRef list serialization ---
Check ($ss -match 'foreach \(MonitorRef m in s\.monitors\)') 'ss.saveForeach'
Check ($ss -match 'd\["monitors"\] = monitors;') 'ss.saveList'
Check ($ss -match 'foreach \(object item in arr\)') 'ss.fromJsonForeach'
Check ($ss -match 's\.monitors\.Add\(m\);') 'ss.fromJsonAdd'
Check (-not ($ss -match 's\.monitors\.Count\s*(<=?|==)\s*3\b')) 'ss.noCap3'

# --- Scheme editor: CaptureAllMonitors / RenderScheme / zoom / bbox ---
Check ($ms -match 'List<MonitorInfo> CaptureAllMonitors\(\)') 'ms.captureAll'
Check ($ms -match 'foreach \(CfgMonitor cm in SchemeLayout\.KnownMonitors') 'ms.knownMerge'
Check ($ms -match 'int monitorCount = renderMonitors\.Count;') 'ms.monitorCount'
Check ($ms -match 'var sizes = new Size\[monitorCount\];') 'ms.dynamicSizeArray'
Check ($ms -match 'for \(int i = 0; i < monitorCount; i\+\+\)') 'ms.renderLoopDynamic'
Check ($ms -match 'var boundsMonitors = renderMonitors\.Where') 'ms.boundsList'
Check ($ms -match 'maxX = em\.X \+ emSize\.Width;') 'ms.boundsMaxX'
Check ($ms -match 'minX = layoutMonitors\.Count == 0 \? 0 : layoutMonitors\.Min\(m => m\.X\);') 'ms.zoomMinX'
Check ($ms -match 'maxX = layoutMonitors\.Count == 0 \? 1 : layoutMonitors\.Max\(m => m\.X \+ SchemeSizeOf\(m\)\.Width\);') 'ms.zoomMaxX'
Check ($ms -match 'double fit = Math\.Max\(0\.0001, Math\.Min\(\(cw - SchemeZoomPadding \* 2\) / w, \(ch - SchemeZoomPadding \* 2\) / h\)\);') 'ms.zoomFitArbitrary'
Check ($ms -match 'static Border BuildSchemeCard\(EditableMonitor em') 'ms.cardPerMonitor'
Check ($ms -match 'foreach \(MonitorInfo mi in mons\)') 'ms.createSchemeRefsForeach'
Check (-not ($ms -match '(renderMonitors|editorMonitors|monitors)\.Count\s*(<=?|==)\s*3\b')) 'ms.noCap3'
Check (-not ($ms -match 'new\s+(EditableMonitor|MonitorInfo|MonitorRef|CfgMonitor)\[\s*[0-9]+\s*\]')) 'ms.noFixedMonitorArray'

# --- Demo mode: add monitor unbounded ---
$addStart = $md.IndexOf('void BtnDemoAddMonitor_Click')
$addEnd = $md.IndexOf('void BtnDemoDeleteMonitor_Click')
$addBody = if ($addStart -ge 0 -and $addEnd -gt $addStart) { $md.Substring($addStart, $addEnd - $addStart) } else { '' }
Check ($addStart -ge 0 -and $addEnd -gt $addStart) 'demo.addMethodPresent'
Check ($addBody.Contains('int n = DemoData.Monitors.Count + 1;')) 'demo.addSequentialId'
Check ($addBody.Contains('DemoData.Monitors.Add(mon);')) 'demo.addToList'
Check (-not ($addBody -match '(Count|Monitors)\s*(>=|>|==)\s*(3|4)\b')) 'demo.addUnbounded'
Check ($md -match 'for \(int i = 0; i < mons\.Count; i\+\+\)') 'demo.renderLoopDynamic'
Check ($dm -match 'foreach \(DemoMonitor m in Monitors\)') 'demo.toMonitorInfosForeach'
Check ($dm -match 'foreach \(DemoMonitor m in source\)') 'demo.cloneForeach'
Check (-not ($md -match 'DemoData\.Monitors\.Count\s*(<=?|==)\s*3\b')) 'demo.noCap3'

# --- Profiles compatibility / apply: bbox over all monitors ---
Check ($pc -match 'sx = mons\.Min\(m => m\.PosX\);') 'profile.minX'
Check ($pc -match 'sw = mons\.Max\(m => m\.PosX \+ m\.Width\) - sx;') 'profile.maxX'
Check ($pc -match 'sh = mons\.Max\(m => m\.PosY \+ m\.Height\) - sy;') 'profile.maxY'
Check (-not ($pc -match 'mons\.Count\s*(<=?|==)\s*3\b')) 'profile.noCap3'

# --- Icon / window layouts: all-monitor capture, per-window monitor key ---
Check ($sc -match 'static List<DesktopRect> PhysicalMonitorRects\(\)') 'capture.physicalRects'
Check ($sc -match 'for \(int i = 0; i < 32; i\+\+\)') 'capture.rectBound32'
Check ($sc -match 'foreach \(var r in mons\)') 'capture.rectForeach'
Check ($sc -match 'for \(int i = 1; i < mons\.Count; i\+\+\)') 'capture.regionUnionAll'
Check ($sw -match 'foreach \(MonitorPresets\.MonitorInfo mon in MonitorService\.GetMonitors\(\)\)') 'windows.monitorOfAll'
Check ($sw -match 'public string Monitor;') 'windows.perWindowMonitorKey'
Check ($sw -match 'string monitor = "";') 'windows.enumMonitor'
Check (-not ($sw -match 'monitors\[[0-9]\]')) 'windows.noMonitorIndexCap'

# --- Monitor connect event: dynamic enumeration ---
Check ($mt -match 'foreach \(MonitorInfo m in MonitorService\.GetMonitors\(\)\)') 'trigger.monitorForeach'
Check ($mt -match 'if \(m\.Active && !m\.Disconnected &&') 'trigger.activeCheck'
Check ($mt -match 'string\.Equals\(m\.ShortId, b\.param, StringComparison\.OrdinalIgnoreCase\)') 'trigger.byShortId'
Check (-not ($mt -match 'monitors\[[0-9]\]')) 'trigger.noIndexCap'

# --- Mirror / shot viewer helpers: list based ---
Check ($mirror -match 'foreach' -or $mirror -match 'list\.Count') 'mirror.listBased'
Check ($shot -match 'foreach \(CfgMonitor cm in monitors\)') 'shot.boundsForeach'
Check ($shot -match 'foreach \(CfgMonitor cm in monitors\)\s*\{') 'shot.overlayForeach'

# --- Global negative checks over inspected sources ---
$all = @($ndc, $mm, $ms, $md, $sl, $ss, $pc, $sc, $sw, $mt, $dm, $mirror) -join "`n"
Check (-not ($all -match 'new\s+(MonitorInfo|MonitorRef|EditableMonitor|DemoMonitor)\[\s*[0-9]+\s*\]')) 'global.noFixedMonitorArray'
Check (-not ($all -match '(monitors|Monitors|editorMonitors|renderMonitors)\s*\[\s*[3-9]\s*\]')) 'global.noLiteralIndex3Plus'
Check (-not ($all -match '(?i)max(monitors?|displays?)\s*=\s*3\b')) 'global.noMax3Const'

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
Write-Output ('HARNESS_FAIL=' + $fail)
exit $(if ($fail -eq 0) { 0 } else { 1 })
