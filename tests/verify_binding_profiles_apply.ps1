. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')

$code = Src 'App.xaml.cs'
$prof = U @(1055,1088,1086,1092,1080,1083,1100)

Check ($code.Contains('if (h.profileMode)')) 'apply.hotkeyProfileBranch'
Check ($code.Contains('if (e.profileMode)')) 'apply.eventProfileBranch'
Check (([regex]::Matches($code, 'BindingProfiles\.Resolve\(')).Count -ge 2) 'apply.resolveBoth'
Check ($code.Contains(($prof + ': '))) 'apply.profileSource'
Check ($code.Contains('ProfileStore.None')) 'apply.noneForDisabled'
Check ($code.Contains('historyProfileName')) 'apply.historyProfileName'
Check ($code.Contains('Preset = historyProfileName')) 'apply.historyPreset'
Check ($code.Contains('ApplyBinding(schemeName, iconsName, windowsName')) 'apply.resolvedApply'

Finalize
