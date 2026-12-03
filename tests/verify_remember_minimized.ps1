$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
# RED/GREEN harness: ROADMAP stage 116 - checkbox "Remember minimized" in window picker.
# New OPTIONAL JSON field rememberMinimized, default enabled; old layouts read as before.
# Pure ASCII: every Russian literal is assembled from Unicode code points by U().
# No table-rendering cmdlets. C# 5 only. Source-level checks; no GUI, no Apply.
$root = (Join-Path $repo 'Desktop Schematics')
$fail = 0
function Check([bool]$ok, [string]$name) {
    if ($ok) { Write-Output ('PASS ' + $name) }
    else { Write-Output ('FAIL ' + $name); $script:fail++ }
}
function ReadText([string]$name) {
    $p = Join-Path $root $name
    if (Test-Path -LiteralPath $p) { return (Get-Content -LiteralPath $p -Raw -Encoding UTF8) }
    return ''
}

# --- Russian literals via U() (ASCII-only source) ---
# phrase "Zapomnit' svernutye" (Remember minimized)
$rememberMin = U @(0x0417,0x0430,0x043F,0x043E,0x043C,0x043D,0x0438,0x0442,0x044C,0x0020,0x0441,0x0432,0x0435,0x0440,0x043D,0x0443,0x0442,0x044B,0x0435)
# phrase "Vybrat' vse" (Select all)
$selectAll   = U @(0x0412,0x044B,0x0431,0x0440,0x0430,0x0442,0x044C,0x0020,0x0432,0x0441,0x0435)
# word "Zapomnit'" (remember)
$remember    = U @(0x0417,0x0430,0x043F,0x043E,0x043C,0x043D,0x0438,0x0442,0x044C)

$xaml     = ReadText 'WindowPickerDialog.xaml'
$code     = ReadText 'WindowPickerDialog.xaml.cs'
$svc      = ReadText 'Services.Windows.cs'
$settings = ReadText 'Settings.cs'
$aggPath  = Join-Path $repo 'tests\run_verify_all.ps1'
$agg      = if (Test-Path -LiteralPath $aggPath) { (Get-Content -LiteralPath $aggPath -Raw -Encoding UTF8) } else { '' }

# --- XAML: checkbox next to "Select all", default enabled ---
$cbMatch = [regex]::Match($xaml, '<CheckBox[^>]*x:Name="RememberMinimizedCheck"[^>]*/>')
Check $cbMatch.Success 'xaml.checkboxExists'
$cb = if ($cbMatch.Success) { $cbMatch.Value } else { '' }
Check ($xaml.Contains('Content="' + $rememberMin + '"')) 'xaml.label'
Check ($xaml.Contains($rememberMin)) 'xaml.labelAnywhere'
Check ($cb -match 'IsChecked="True"') 'xaml.defaultChecked'
# "next to Select all": both in the picker, SelectAllCheck before RememberMinimizedCheck, no other row between
Check ($xaml.Contains('x:Name="SelectAllCheck"')) 'xaml.selectAllKept'
$iAll = $xaml.IndexOf('x:Name="SelectAllCheck"')
$iRem = $xaml.IndexOf('x:Name="RememberMinimizedCheck"')
Check ($iAll -ge 0 -and $iRem -gt $iAll) 'xaml.nextToSelectAll'
Check ($xaml.Contains('Content="' + $selectAll + '"')) 'xaml.selectAllLabelKept'
# checkbox does not affect list composition or snapshot: no binding into WindowList rows / no Capture call added here
Check (-not ($cb -match 'Selected')) 'xaml.checkboxDoesNotTouchSelection'
Check (-not $xaml.Contains('SaveSelectedWindows')) 'xaml.noCaptureHook'
# theme through DynamicResource, no hardcoded colors; themes untouched
Check (-not $xaml.Contains('#FF')) 'xaml.noHardcodedColors'

# --- C#: dialog exposes flag, reads checkbox, passes into WindowLayoutStore.Save flow ---
Check ($code.Contains('public bool RememberMinimized { get; private set; }')) 'code.rememberMinimizedProperty'
Check ($code.Contains('RememberMinimizedCheck.IsChecked')) 'code.readsCheckbox'
Check ([regex]::IsMatch($code, 'RememberMinimizedCheck\.IsChecked\s*==\s*true')) 'code.readsCheckboxTrue'
Check ([regex]::IsMatch($code, 'pendingRememberMinimized\s*=')) 'code.pendingSet'
# saved window entries unchanged (stage 28 fields still captured)
Check ($code.Contains('Minimized = w.Minimized')) 'code.minimizedCaptured'
Check ($code.Contains('Maximized = w.Maximized')) 'code.maximizedCaptured'

# --- Services.Windows.cs: model, JSON round-trip, optional field, default true ---
Check ($svc.Contains('public bool RememberMinimized;')) 'svc.layoutField'
Check ($svc.Contains('RememberMinimized = true;')) 'svc.layoutDefaultTrue'
Check ($svc.Contains('public bool? rememberMinimized { get; set; }')) 'svc.dtoNullable'
Check ($svc.Contains('rememberMinimized')) 'svc.jsonKey'
# saved into layout
Check ([regex]::IsMatch($svc, 'd\.rememberMinimized\s*=\s*l\.RememberMinimized')) 'svc.toDtoWrites'
Check ($svc.Contains('pendingRememberMinimized')) 'svc.pending'
# read back from layout; OLD layouts WITHOUT the field read as before (true), no error
Check ([regex]::IsMatch($svc, 'l\.RememberMinimized\s*=\s*d\.rememberMinimized\.HasValue\s*\?\s*d\.rememberMinimized\.Value\s*:\s*true')) 'svc.fromDtoDefaultTrue'
Check (-not [regex]::IsMatch($svc, 'l\.RememberMinimized\s*=\s*d\.rememberMinimized;')) 'svc.notPlainBoolRead'
# restore depends on the flag: minimized restored minimized only when remembered; otherwise normal; maximized branch kept
Check ([regex]::IsMatch($svc, 'layout\.RememberMinimized\s*&&\s*e\.Minimized\s*\)?\s*\?\s*SW_SHOWMINIMIZED')) 'svc.restoreMinimizedDependsOnFlag'
Check ($svc.Contains('SW_SHOWMINIMIZED')) 'svc.swShowMinimized'
Check ($svc.Contains('SW_SHOWNORMAL')) 'svc.swShowNormal'
Check ([regex]::IsMatch($svc, 'e\.Maximized\s*\?\s*SW_SHOWMAXIMIZED\s*:\s*SW_SHOWNORMAL')) 'svc.maximizedBranchKept'
Check (-not [regex]::IsMatch($svc, 'wp\.showCmd\s*=\s*e\.Minimized\s*\?\s*SW_SHOWMINIMIZED')) 'svc.notUnconditionalMinimized'
# per-window minimized/maximized persistence (stage 28) not broken
Check ([regex]::IsMatch($svc, 'minimized\s*=\s*w\.Minimized')) 'svc.perWindowMinimizedSaved'
Check ($svc.Contains('Minimized = w.minimized')) 'svc.perWindowMinimizedRead'
Check ($svc.Contains('Maximized = w.maximized')) 'svc.perWindowMaximizedRead'

# --- localization (Settings.cs, compact, no full rewrite markers) ---
Check ($settings.Contains('{ "' + $rememberMin + '"')) 'loc.key'
Check ([regex]::IsMatch($settings, '\{\s*"' + $rememberMin + '"\s*,\s*"[^"]+"\s*\}')) 'loc.pair'

# --- localizer applies to whole dialog (checkbox label translated) ---
Check ($code.Contains('Localizer.Apply(this);')) 'loc.localizerApply'

# --- aggregator: one inserted line next to verify_windows_picker.ps1 ---
Check ($agg.Contains("'verify_remember_minimized.ps1'")) 'agg.entry'
Check ($agg.Contains("'verify_windows_picker.ps1'")) 'agg.neighborKept'

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
Write-Output ('FAIL=' + $fail)
Write-Output ('REMEMBER_MINIMIZED_FAIL=' + $fail)
Finalize
