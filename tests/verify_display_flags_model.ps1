# RED/GREEN harness: scheme and profile keep independent display apply flags.
# Pure ASCII; Russian strings are assembled by U() when needed.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0
$scheme = try { Src 'Scheme.cs' } catch { '' }
$store = try { Src 'SchemeStore.cs' } catch { '' }
$profiles = try { Src 'Profiles.cs' } catch { '' }

Check ($scheme -match 'public\s+bool\?\s+applyBrightness\s*;') 'flags_model.schemeBrightnessField'
Check ($scheme -match 'public\s+bool\?\s+applyDimming\s*;') 'flags_model.schemeDimmingField'
Check ($scheme -match 'ScriptIgnore[\s\S]{0,120}ApplyBrightness\s*\{') 'flags_model.schemeBrightnessHelper'
Check ($scheme -match 'ScriptIgnore[\s\S]{0,120}ApplyDimming\s*\{') 'flags_model.schemeDimmingHelper'
Check ($scheme -match 'ApplyBrightness[\s\S]{0,160}applyBrightness\.HasValue') 'flags_model.brightnessDefaultsOn'
Check ($scheme -match 'ApplyDimming[\s\S]{0,160}applyDimming\.HasValue') 'flags_model.dimmingDefaultsOn'

Check ($store -match 'd\["applyBrightness"\]') 'flags_model.saveSchemeBrightnessFlag'
Check ($store -match 'd\["applyDimming"\]') 'flags_model.saveSchemeDimmingFlag'
Check ($store -match 'md\["brightness"\]') 'flags_model.saveBrightnessValue'
Check ($store -match 'md\["dimming"\]') 'flags_model.saveDimmingValue'
Check ($store -match 'TryGetValue\("applyBrightness"') 'flags_model.loadSchemeBrightnessFlag'
Check ($store -match 'TryGetValue\("applyDimming"') 'flags_model.loadSchemeDimmingFlag'
Check ($store -match 'TryGetValue\("brightness"') 'flags_model.loadBrightnessValue'
Check ($store -match 'TryGetValue\("dimming"') 'flags_model.loadDimmingValue'
Check ($store -match 'Convert\.ToBoolean\(mv\)') 'flags_model.parseBool'

Check ($profiles -match 'public\s+bool\?\s+applyBrightness\s*\{\s*get;') 'flags_model.profileBrightnessFlag'
Check ($profiles -match 'public\s+bool\?\s+applyDimming\s*\{\s*get;') 'flags_model.profileDimmingFlag'
Check ($profiles -notmatch 'apply(Brightness|Dimming)\s*=\s*(true|false)') 'flags_model.profileFlagsDefaultToNull'

Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
