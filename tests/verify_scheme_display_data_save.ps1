# RED/GREEN harness: scheme toggles control whether display numbers are saved.
# Pure ASCII; Russian strings are assembled by U() when needed.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0
$scheme = try { Src 'Scheme.cs' } catch { '' }
$code = try { Src 'MainWindow' } catch { '' }

Check ($scheme -match 'using\s+System\.Linq;') 'display_save.schemeLinq'
Check ($scheme -match '\[ScriptIgnore\][\s\S]{0,120}public\s+bool\s+HasBrightnessData') 'display_save.hasBrightnessData'
Check ($scheme -match '\[ScriptIgnore\][\s\S]{0,120}public\s+bool\s+HasDimmingData') 'display_save.hasDimmingData'
Check ($scheme -match 'monitors\s*!=\s*null\s*&&\s*monitors\.Any\(m\s*=>\s*m\.brightness\.HasValue\)') 'display_save.brightnessAny'
Check ($scheme -match 'monitors\s*!=\s*null\s*&&\s*monitors\.Any\(m\s*=>\s*m\.dimming\.HasValue\)') 'display_save.dimmingAny'
Check ($scheme -match 'ApplyBrightness\s*\{\s*get\s*\{\s*return\s*!applyBrightness\.HasValue\s*\|\|\s*applyBrightness\.Value;\s*\}\s*\}') 'display_save.applyBrightnessCompat'
Check ($scheme -match 'ApplyDimming\s*\{\s*get\s*\{\s*return\s*!applyDimming\.HasValue\s*\|\|\s*applyDimming\.Value;\s*\}\s*\}') 'display_save.applyDimmingCompat'

$saveStart = $code.IndexOf('void SaveScheme(')
$saveEnd = $code.IndexOf('void BtnSaveScheme_Click', $saveStart)
$save = if ($saveStart -ge 0 -and $saveEnd -gt $saveStart) { $code.Substring($saveStart, $saveEnd - $saveStart) } else { '' }
Check ($save -match 'mr\.brightness\s*=\s*SchemeDisplayToggles\.WriteValue\(schemeApplyBrightness,\s*em\.BrightnessOn,\s*ClampDisplayValue\(em\.Brightness\)\)') 'display_save.brightnessNullWhenOff'
Check ($save -match 'mr\.dimming\s*=\s*SchemeDisplayToggles\.WriteValue\(schemeApplyDimming,\s*em\.DimmingOn,\s*ClampDisplayValue\(em\.Dimming\)\)') 'display_save.dimmingNullWhenOff'
Check (-not ($save -match 'mr\.brightness\s*=\s*ClampDisplayValue')) 'display_save.noUnconditionalBrightness'
Check (-not ($save -match 'mr\.dimming\s*=\s*ClampDisplayValue')) 'display_save.noUnconditionalDimming'
Check ($save -match 'target\.applyBrightness\s*=\s*schemeApplyBrightness;') 'display_save.saveBrightnessFlag'
Check ($save -match 'target\.applyDimming\s*=\s*schemeApplyDimming;') 'display_save.saveDimmingFlag'
Check ($save -match 'SchemeStore\.Save\(target\)') 'display_save.storeCallKept'

Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
