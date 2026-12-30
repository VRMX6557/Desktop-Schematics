# RED/GREEN harness: physically disconnected monitor must not enter editor or apply.
# Pure ASCII; Russian strings are assembled by U() when needed.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0
$root = Split-Path -Parent $PSScriptRoot
$mon = Src 'Services.Monitors.cs'
$layout = Src 'SchemeLayout.cs'
$editor = Src 'MainWindow.Scheme.cs'

function Slice([string]$text, [string]$from, [string]$to) {
  $i = $text.IndexOf($from)
  if ($i -lt 0) { return '' }
  $j = $text.IndexOf($to, $i + $from.Length)
  if ($j -le $i) { return '' }
  return $text.Substring($i, $j - $i)
}

$warn = U (1085,1077,32,1087,1086,1076,1082,1083,1102,1095,1105,1085,32,8212,32,1087,1088,1086,1087,1091,1097,1077,1085)

Check ($mon -match 'DISPLAY_DEVICE_ACTIVE\s*=\s*0x1') 'disc.flagDeclared'
Check ($mon -match 'public static bool IsConnected\(string deviceName\)') 'disc.helperExists'
Check ($mon -match 'StateFlags\s*&\s*NativeDisplay\.DISPLAY_DEVICE_ACTIVE') 'disc.helperChecksActiveFlag'

$rowsStart = $mon.IndexOf('public static List<MonitorInfo> GetMonitors()')
$rowsEnd = if ($rowsStart -ge 0) { $mon.IndexOf('Log.Write("captured "', $rowsStart) } else { -1 }
$rows = if ($rowsStart -ge 0 -and $rowsEnd -gt $rowsStart) { $mon.Substring($rowsStart, $rowsEnd - $rowsStart) } else { '' }
Check ($rows -match 'mi\.Disconnected') 'disc.stabFlagParsed'
Check ($rows -match 'DisplayDevices\.IsConnected\(mi\.Name\)') 'disc.stabPhysicalCheck'
Check ($rows -match 'continue;') 'disc.stabRowSkipped'
Check ($rows -match 'NativeDisplayCapture\.CaptureMonitors') 'disc.nativeCapture'

$km = Slice $layout 'public static List<CfgMonitor> KnownMonitors' 'public static void SaveConfig'
Check ($km -match 'DisplayDevices\.IsConnected\(') 'disc.knownFiltered'
Check ($km -match 'continue;') 'disc.knownSkipsEntry'

$ca = Slice $editor 'List<MonitorInfo> CaptureAllMonitors()' 'void MainTabs_SelectionChanged'
Check ($ca -match '!m\.Disconnected') 'disc.editorDropsDisconnected'
Check ($ca -notmatch 'm\.Active\s*\|\|\s*!m\.Disconnected') 'disc.editorOldFilterRemoved'
Check ($ca -match 'DisplayDevices\.IsConnected\(m\.Name\)') 'disc.editorPhysicalCheck'
Check ($ca -notmatch 'if \(!physical\.Contains\(cm\.Name\)\) continue;') 'disc.editorOldKnownCheckRemoved'
Check ($ca -match 'DisplayDevices\.IsConnected\(cm\.Name\)') 'disc.editorKnownPhysicalCheck'

$ap = Slice $mon 'public static string ApplyScheme' 'static string IdOf'
Check ($ap -match 'List<CfgMonitor> skipped') 'disc.applyCollectsSkipped'
Check ($ap -match 'target = kept;') 'disc.applyFiltersTarget'
Check ($ap -match 'DisplayDevices\.IsConnected\(cm\.Name\)') 'disc.applyPhysicalCheck'
Check ($ap.Contains($warn)) 'disc.applyWarningText'
$filterAt = $ap.IndexOf('target = kept;')
$enableAt = $ap.IndexOf('EnabledOk(snap, target, false)')
Check ($filterAt -ge 0 -and $enableAt -gt $filterAt) 'disc.applyFilterBeforeEnable'

# Review finding: a stale .cfg still contains the disconnected monitor, so
# LoadConfig must not run when at least one row was skipped.
Check ($mon -match '(?s)static bool ApplyConfig\([^\)]*bool safeLoadConfig\)') 'disc.applyConfigGetsSafeFlag'
Check ($mon -match 'ApplyConfig\(target, s, steps, ref snap, skipped\.Count == 0\)') 'disc.applyPassesSafeFlag'
Check ($mon -match 'if \(safeLoadConfig && !EnabledOk\(snap, target, true\)\)') 'disc.loadConfigGuarded'

# Review finding: DeviceString can be cached for an unplugged cable; only a
# child device with an EDID (DeviceID) counts as physically present.
$ic = Slice $mon 'public static bool IsConnected(string deviceName)' '// ============================ Shared Win32 display interop'
Check ($ic -match 'monitor\.DeviceID') 'disc.helperRequiresEdid'
Check ($ic -notmatch 'monitor\.DeviceString') 'disc.helperIgnoresCachedName'

Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
