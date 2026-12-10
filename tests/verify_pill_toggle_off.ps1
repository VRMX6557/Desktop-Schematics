# RED/GREEN harness: off brightness/dimming must show dash in monitor pills.
# Pure ASCII; Russian strings are assembled by U() when needed.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0
$root = Split-Path -Parent $PSScriptRoot
$src = Src 'MainWindow.Scheme.cs'
$pills = Src 'MonitorDataPills.cs'

$i = $src.IndexOf('bool hasBrightness = SchemeDisplayToggles.CanWrite')
$j = if ($i -ge 0) { $src.IndexOf('border.Child = overlay;', $i) } else { -1 }
$region = if ($i -ge 0 -and $j -gt $i) { $src.Substring($i, $j - $i) } else { '' }

$bright = [regex]::Match($region, 'int\?\s+(\w+)\s*=\s*SchemeDisplayToggles\.WriteValue\(schemeApplyBrightness')
$dim = [regex]::Match($region, 'int\?\s+(\w+)\s*=\s*SchemeDisplayToggles\.WriteValue\(schemeApplyDimming')
$call = [regex]::Match($region, 'MonitorDataPills\.Build\(\s*(\w+)\s*,\s*(\w+)')

Check ($region.Length -gt 0) 'pill.callRegionFound'
Check ($bright.Success) 'pill.brightnessUsesWriteValue'
Check ($dim.Success) 'pill.dimmingUsesWriteValue'
Check ($call.Success) 'pill.buildCallFound'
if ($call.Success -and $bright.Success) {
  Check ($call.Groups[1].Value -eq $bright.Groups[1].Value) 'pill.brightnessNullPassed'
} else { Check $false 'pill.brightnessNullPassed' }
if ($call.Success -and $dim.Success) {
  Check ($call.Groups[2].Value -eq $dim.Groups[1].Value) 'pill.dimmingNullPassed'
} else { Check $false 'pill.dimmingNullPassed' }
Check ($region -notmatch 'MonitorDataPills\.Build\(\s*em\.Brightness') 'pill.rawValueNotPassed'
Check ($region -match 'SchemeDisplayToggles\.CanWrite\(schemeApplyBrightness, em\.BrightnessOn\)') 'pill.brightnessFlagKept'
Check ($region -match 'SchemeDisplayToggles\.CanWrite\(schemeApplyDimming, em\.DimmingOn\)') 'pill.dimmingFlagKept'
Check ($src -match 'mr\.brightness = SchemeDisplayToggles\.WriteValue\(') 'pill.savedBrightnessStillGated'
Check ($src -match 'mr\.dimming = SchemeDisplayToggles\.WriteValue\(') 'pill.savedDimmingStillGated'
Check ($region -match 'BrightnessKind\.None') 'pill.unavailableChecked'
Check (($region -match 'brightInfo\.Kind\s*==\s*BrightnessKind\.None[\s\S]{0,200}?pillBrightness\s*=\s*null') -or ($region -match 'GetBrightnessKind\s*\([\s\S]{0,200}?BrightnessKind\.None[\s\S]{0,200}?pillBrightness\s*=\s*null')) 'pill.unavailableNull'
Check ([regex]::Matches($src, 'emLocal\.(BrightnessOn|DimmingOn)\s*=\s*on;[\s\S]{0,400}?RenderScheme\(\);').Count -ge 2) 'pill.toggleRepaints'
Check ($pills -match 'value\.HasValue\s*\?[^:]*:\s*"\\u2014"') 'pill.dashWhenNull'

Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
