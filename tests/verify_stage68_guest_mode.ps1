$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$fail = 0
$gm = Src 'GuestMode.cs'
$undo = Src 'UndoStore.cs'
$app = Src 'App.xaml.cs'
$mw = Src 'MainWindow.xaml.cs'
$xaml = Src 'MainWindow.xaml'
$st = Src 'Settings.cs'
$csproj = Src 'MonitorPresets.csproj'
$agg = ReadText (Join-Path $PSScriptRoot 'run_verify_all.ps1')
$tr = ReadText (Join-Path $PSScriptRoot 'verify_triggers_dispatch.ps1')

$guestTitle = U @(1043,1086,1089,1090,1077,1074,1086,1081,32,1088,1077,1078,1080,1084,58,32)
$guestEnd = U @(1042,1077,1088,1085,1091,1090,1100,32,1075,1086,1089,1090,1077,1074,1086,1081,32,1088,1077,1078,1080,1084)
$returnNow = U @(1042,1077,1088,1085,1091,1090,1100,32,1089,1077,1081,1095,1072,1089)

Check ($gm.Contains('public static class GuestMode')) 'guest.class'
Check ($gm.Contains('public static bool StartProfile(string name, int minutes, Func<bool> apply)')) 'guest.startProfile'
Check ($gm.Contains('public static bool StartScheme(string name, int minutes, Func<bool> apply)')) 'guest.startScheme'
Check ($gm.Contains('public static void ReturnNow()')) 'guest.returnNow'
Check ($gm.Contains('public static string StatusText()')) 'guest.status'
Check ($gm.Contains('public static bool IsActive')) 'guest.isActive'
Check ($gm.Contains('UndoStore.Capture(')) 'guest.capture'
Check ($gm.Contains('UndoStore.RestoreCapture(cap)')) 'guest.restore'
Check ($gm.Contains('Microsoft.Win32.SystemEvents.SessionEnding')) 'guest.sessionEnding'
Check ($undo.Contains('public static void RestoreCapture(UndoCapture cap)')) 'undo.restoreCapture'
Check ($app.Contains('MouseButtons.Right')) 'tray.rightClick'
Check ($app.Contains('ShowGuestTimeMenu(')) 'tray.timeMenu'
Check ($app.Contains('GuestMode.StartProfile(')) 'tray.guestProfile'
Check ($app.Contains('GuestMode.StartScheme(')) 'tray.guestScheme'
Check ($app.Contains('GuestMode.ReturnNow()')) 'tray.returnNow'
Check ($app.Contains($guestEnd)) 'tray.endItem'
Check ($app.Contains('StartGuestProfile)')) 'tray.profileHook'
Check ($app.Contains('StartGuestScheme)')) 'tray.schemeHook'
Check ($xaml.Contains('x:Name="GuestBadge"')) 'ui.badge'
Check ($xaml.Contains('x:Name="GuestBadgeText"')) 'ui.badgeText'
Check ($xaml.Contains('x:Name="BtnGuestReturn"')) 'ui.button'
Check ($xaml.Contains($returnNow)) 'ui.buttonText'
Check ($mw.Contains('GuestMode.Changed += GuestMode_Changed')) 'ui.subscribe'
Check ($mw.Contains('GuestMode.Changed -= GuestMode_Changed')) 'ui.unsubscribe'
Check ($mw.Contains('void RefreshGuestUi()')) 'ui.refresh'
Check ($mw.Contains('void BtnGuestReturn_Click(')) 'ui.click'
Check ($st.Contains('En["' + $guestTitle + '"]')) 'loc.title'
Check ($st.Contains('En["' + $guestEnd + '"]')) 'loc.end'
Check ($st.Contains('En["' + $returnNow + '"]')) 'loc.returnNow'
Check ($csproj.Contains('Compile Include="GuestMode.cs"')) 'csproj.compile'
$iAuto = $csproj.IndexOf('Compile Include="AutomationPause.cs"')
$iGuest = $csproj.IndexOf('Compile Include="GuestMode.cs"')
$iEvents = $csproj.IndexOf('Compile Include="Events.cs"')
Check ($iAuto -ge 0 -and $iGuest -gt $iAuto -and $iEvents -gt $iGuest) 'csproj.order'
Check ($tr.Contains("'GuestMode.cs'")) 'triggers.expected'
Check ($agg.Contains("'verify_stage68_guest_mode.ps1'")) 'agg.entry'
Check (-not ($gm -match '\$"')) 'csharp5.noInterpolation'
Check (-not ($gm.Contains('?.'))) 'csharp5.noNullConditional'
Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
Write-Output ('HARNESS_FAIL=' + $fail)
exit $(if ($fail -eq 0) { 0 } else { 1 })
