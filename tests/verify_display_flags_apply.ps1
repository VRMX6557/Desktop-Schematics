# RED/GREEN harness: background apply honours independent display flags.
# Pure ASCII; Russian strings are assembled by U() when needed.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0
$app = try { Src 'App.xaml.cs' } catch { '' }

Check ($app -match 'ApplyBinding\(string preset, string icons, string windows, string sourceLabel,\s*bool applyBrightness, bool applyDimming, Action<string> status\)') 'flags_apply.bindingOverload'
Check ($app -match 'ApplySchemeInBackground\(Scheme p, string source, bool withIcons,\s*string iconLayout, string windowLayout,\s*bool applyBrightness, bool applyDimming, Action<string> onFinished\)') 'flags_apply.backgroundOverload'
Check ($app -match 'return ApplyBinding\(preset, icons, "-", sourceLabel, true, true, status\)') 'flags_apply.legacyBindingDefaults'
Check ($app -match 'return ApplySchemeInBackground\(p, source, withIcons, null, "-", true, true, onFinished\)') 'flags_apply.legacyBackgroundDefaults'
Check ($app -match 'brightness\s*=\s*m\.brightness') 'flags_apply.copyBrightness'
Check ($app -match 'dimming\s*=\s*m\.dimming') 'flags_apply.copyDimming'
Check ($app -match 'if\s*\(\s*applyBrightness\s*&&\s*schemeApplied\s*\)') 'flags_apply.brightnessGate'
Check ($app -match 'if\s*\(\s*applyDimming\s*&&\s*schemeApplied\s*\)') 'flags_apply.dimmingGate'
Check ($app -match 'if\s*\(\s*!m\.enabled\s*\)\s*continue;\s*if\s*\(\s*applyBrightness\s*&&\s*schemeApplied\s*\)') 'flags_apply.disabledSkippedBeforeExtras'
Check ($app -match 'applyBrightness[\s\S]{0,500}DisplayService\.SetBrightness') 'flags_apply.setBrightness'
Check ($app -match 'applyDimming[\s\S]{0,500}DimOverlayManager\.Show') 'flags_apply.showOverlay'
Check ($app -match 'Dispatcher\.Invoke[\s\S]{0,200}DimOverlayManager\.Show') 'flags_apply.overlayOnUiThread'
Check ($app -match 'DimOverlayManager\.UpdateFocused\(\)') 'flags_apply.updateFocused'
Check ($app -match 'ProfileDisplayFlags\(string profileName, out bool brightness, out bool dimming\)') 'flags_apply.profileFlagsHelper'
Check ($app -match 'ProfileDisplayFlags\(h\.profile, out') 'flags_apply.hotkeyFlags'
Check ($app -match 'ProfileDisplayFlags\(e\.profile, out') 'flags_apply.eventFlags'
Check ($app -match 'ApplyBinding\(schemeName, iconsName, windowsName, source, brightness, dimming, applyLayout, HotkeyStatus\)') 'flags_apply.hotkeyPassesFlags'
Check ($app -match 'ApplyBinding\(schemeName, iconsName, windowsName, label, brightness, dimming, applyLayout, null\)') 'flags_apply.eventPassesFlags'
Check ($app -match 'found\.ApplyBrightness') 'flags_apply.trayProfileFlags'
Check ($app -match 'static int ClampDisplayValue\(int') 'flags_apply.clampHelper'
Check ($app -notmatch 'ApplySchemeInBackground\(found, sourceLabel, legacyFromSchemeIcons, layout, windowName, null\)') 'flags_apply.bindingUsesFlags'

Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
