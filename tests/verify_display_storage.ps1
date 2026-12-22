# RED/GREEN harness: display values live in MonitorRef and survive save/open.
# Pure ASCII; Russian strings are assembled by U() when needed.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0
$capture = try { Src 'Services.Capture.cs' } catch { '' }
$main = try { Src 'MainWindow' } catch { '' }

Check ($capture -match 'class\s+MonitorRef') 'display_storage.refType'
Check ($capture -match '\bbrightness\s*=') 'display_storage.refBrightness'
Check ($capture -match '\bdimming\s*=') 'display_storage.refDimming'
Check ($main -match 'Brightness\s*=\s*m\.Brightness') 'display_storage.snapshotBrightness'
Check ($main -match 'Dimming\s*=\s*m\.Dimming') 'display_storage.snapshotDimming'
Check ($main -match 'mr\.brightness\s*=.*em\.Brightness') 'display_storage.saveBrightness'
Check ($main -match 'mr\.dimming\s*=.*em\.Dimming') 'display_storage.saveDimming'
Check ($main -match 'schemeRef\.brightness|r\.brightness') 'display_storage.loadBrightness'
Check ($main -match 'schemeRef\.dimming|r\.dimming') 'display_storage.loadDimming'
Check ($main -match 'DisplayService\.GetBrightness') 'display_storage.currentFallback'
Check ($main -match 'Math\.Max\(\s*0\s*,\s*Math\.Min\(\s*100') 'display_storage.clamp'
Check ($main -match 'monitorId') 'display_storage.matchMonitorId'
Check ($main -match 'shortId') 'display_storage.matchShortId'
Check ($main -notmatch 'app\.display\.json') 'display_storage.noSeparateFile'

Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
