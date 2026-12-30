$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$app = Get-Content -LiteralPath (Join-Path $repo 'Desktop Schematics\App.xaml.cs') -Raw -Encoding UTF8
$fail = 0
function Check([bool]$ok, [string]$name) {
    if ($ok) { Write-Output ('PASS ' + $name) }
    else { Write-Output ('FAIL ' + $name); $script:fail++ }
}
$emptyChoice = U @(1042,1099,1073,1077,1088,1080,1090,1077,32,1089,1093,1077,1084,1091,44,32,1079,1085,1072,1095,1082,1080,32,1080,1083,1080,32,1086,1082,1085,1072)

Check ($app.Contains('public static bool ApplyBinding(string preset, string icons, string windows, string sourceLabel, Action<string> status)')) 'apply.bindingSignature'
Check ($app.Contains('HotkeyStore.WindowOf(h)')) 'apply.hotkeyWindowOf'
Check ($app.Contains('EventStore.WindowOf(e)')) 'apply.eventWindowOf'
Check ($app.Contains('string windowName = string.IsNullOrEmpty(windows) ? "-" : windows;')) 'apply.windowName'
Check ($app.Contains('found == null && (iconName == "-" || legacyFromSchemeIcons) && windowName == "-"')) 'apply.emptyGuard'
Check ($app.Contains('if (windowName != "-")')) 'apply.windowValidation'
Check ($app.Contains('WindowLayoutStore.List().Contains(windowName)')) 'apply.windowExists'
Check ($app.Contains('Loc.T("' + $emptyChoice + '")')) 'apply.emptyMessage'
Check ($app.Contains('ApplySchemeInBackground(found, sourceLabel, legacyFromSchemeIcons, layout, windowName,') -and $app.Contains('applyBrightness, applyDimming, applyLayout, null, appliedProfile: profileName))')) 'apply.bindingCall'
Check ($app.Contains('string windowLayout, Action<string> onFinished')) 'apply.overloadSignature'
Check ($app.Contains('WindowLayoutStore.Load(wl)')) 'apply.windowLoad'
Check ($app.Contains('WindowLayoutStore.Restore(')) 'apply.windowRestore'
Check ($app.Contains('string.IsNullOrEmpty(windowLayout) ? "-" : windowLayout')) 'apply.windowGuard'
Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
Write-Output ('HARNESS_FAIL=' + $fail)
exit $(if ($fail -eq 0) { 0 } else { 1 })
