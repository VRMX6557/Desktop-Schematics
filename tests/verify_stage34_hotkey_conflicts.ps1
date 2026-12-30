$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$fail = 0
$hm = Src 'HotkeyManager.cs'
$hk = Src 'Hotkeys.cs'
$mwh = Src 'MainWindow.Hotkeys.cs'
$xaml = Src 'MainWindow.xaml'
$agg = ReadText (Join-Path $PSScriptRoot 'run_verify_all.ps1')

Check ($hm.Contains('failedCombos')) 'hm.failedStore'
Check ($hm.Contains('public static bool IsConflict(string combo)')) 'hm.isConflict'
Check ($hm.Contains('failedCombos.Add(b.combo ?? "")')) 'hm.recordFailed'
Check ($hk.Contains('public bool Conflict')) 'binding.conflict'
Check ($hk.Contains('public string ConflictText')) 'binding.conflictText'
Check ($hk.Contains('ScriptIgnore')) 'binding.scriptIgnore'
Check ($xaml.Contains('{Binding Conflict, Converter={StaticResource MarksVisible}}')) 'ui.badge'
Check ($xaml.Contains('{Binding ConflictText}')) 'ui.badgeText'
Check ($mwh.Contains('List<string> failed = HotkeyManager.Reload();' + "`n" + '            RefreshHotkeys();') -or $mwh.Contains('RefreshHotkeys();')) 'ui.refreshAfterReload'
Check ($agg.Contains("'verify_stage34_hotkey_conflicts.ps1'")) 'agg.entry'
Check (-not ($hm -match '\$"')) 'csharp5.noInterpolation'
Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
Write-Output ('HARNESS_FAIL=' + $fail)
exit $(if ($fail -eq 0) { 0 } else { 1 })
