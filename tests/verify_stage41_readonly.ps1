$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$fail = 0
$st = Src 'Settings.cs'
$mws = Src 'MainWindow.Settings.cs'
$mw = Src 'MainWindow.xaml.cs'
$xaml = Src 'MainWindow.xaml'
$stores = (Src 'SchemeStore.cs') + (Src 'Profiles.cs') + (Src 'Hotkeys.cs') + (Src 'Events.cs') + (Src 'Services.Store.cs') + (Src 'Services.Windows.cs')
$agg = ReadText (Join-Path $PSScriptRoot 'run_verify_all.ps1')

Check ($st.Contains('public static bool ReadOnly')) 'settings.flag'
Check ($st.Contains('public static class ReadOnlyGuard')) 'guard.class'
Check ($st.Contains('public static bool Blocked(string action)')) 'guard.blocked'
Check ($stores.Contains('ReadOnlyGuard.Blocked(')) 'guard.stores'
Check ($xaml.Contains('x:Name="SettingsReadOnly"')) 'ui.settingsCheck'
Check ($xaml.Contains('x:Name="ReadOnlyBadge"')) 'ui.badge'
Check ($mw.Contains('RefreshReadOnlyUi(')) 'ui.refresh'
Check ($mws.Contains('SettingsReadOnly_Changed')) 'ui.handler'
Check ($mws.Contains('AppUiSettings.ReadOnly = selReadOnly;')) 'settings.apply'
Check ($mws.Contains('baseReadOnly')) 'settings.base'
Check ($agg.Contains("'verify_stage41_readonly.ps1'")) 'agg.entry'
Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
Write-Output ('HARNESS_FAIL=' + $fail)
exit $(if ($fail -eq 0) { 0 } else { 1 })
