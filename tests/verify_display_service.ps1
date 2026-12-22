# RED/GREEN harness: brightness service must support DDC/CI and WMI with safe fallbacks.
# Pure ASCII; Russian strings are assembled by U() when needed.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0
$src = try { Src 'Services.Display.cs' } catch { '' }
$proj = try { Src 'MonitorPresets.csproj' } catch { '' }

Check ($src -match 'enum\s+BrightnessKind') 'display_service.kindEnum'
Check ($src -match '\bNone\b') 'display_service.kindNone'
Check ($src -match '\bDdcCi\b') 'display_service.kindDdc'
Check ($src -match '\bWmi\b') 'display_service.kindWmi'
Check ($src -match 'class\s+BrightnessInfo') 'display_service.infoType'
Check ($src -match '\bKind\b') 'display_service.infoKind'
Check ($src -match '\bCurrent\b') 'display_service.infoCurrent'
Check ($src -match 'class\s+DisplayService') 'display_service.serviceType'
Check ($src -match 'GetPhysicalMonitorsFromHMONITOR') 'display_service.ddcPhysical'
Check ($src -match 'GetMonitorBrightness') 'display_service.ddcGet'
Check ($src -match 'SetMonitorBrightness') 'display_service.ddcSet'
$ddcAvailable = [regex]::Match($src, 'static bool DdcAvailable[\s\S]*?\n        }').Value
Check ($ddcAvailable -match 'GetMonitorBrightness') 'display_service.ddcProbeByBrightness'
Check ($ddcAvailable -notmatch 'GetMonitorCapabilities') 'display_service.ddcNoCapabilityGate'
Check ($src -match 'DestroyPhysicalMonitors') 'display_service.ddcDestroy'
Check ($src -match 'WmiMonitorBrightness') 'display_service.wmiBrightness'
Check ($src -match 'WmiMonitorBrightnessMethods') 'display_service.wmiMethods'
Check ($src -match 'GetBrightnessInfo\s*\(') 'display_service.getInfo'
Check ($src -match 'GetBrightness\s*\(') 'display_service.getBrightness'
Check ($src -match 'SetBrightness\s*\(') 'display_service.setBrightness'
Check ($src -match 'KindText\s*\(') 'display_service.kindText'
Check ($src -match 'Math\.Max\(\s*0\s*,\s*Math\.Min\(\s*100') 'display_service.clamp'
$catchCount = ([regex]::Matches($src, '\bcatch\b')).Count
Check ($catchCount -ge 4) 'display_service.noCrash'
Check ($src -match 'return\s+false') 'display_service.falseOnError'
Check ($proj -match 'System\.Management') 'display_service.managementRef'
Check ($src -match 'static\s+T\s+WithPhysicalMonitor\s*<T>\s*\(') 'display_service.handleScope'
Check ($src -match 'DestroyPhysicalMonitors\(count,\s*items\)') 'display_service.handleCleanup'
Check ($src -match 'WmiNameMatches\s*\(') 'display_service.wmiNameMatcher'
Check ($src -match 'IndexOf\([^,]+,\s*StringComparison\.OrdinalIgnoreCase\)') 'display_service.wmiShortIdMatch'

Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
