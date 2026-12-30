$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$fail = 0
$ap = Src 'AutomationPause.cs'
$app = Src 'App.xaml.cs'
$mw = Src 'MainWindow.xaml.cs'
$xaml = Src 'MainWindow.xaml'
$csproj = Src 'MonitorPresets.csproj'
$agg = ReadText (Join-Path $PSScriptRoot 'run_verify_all.ps1')

Check ($ap.Contains('public static class AutomationPause')) 'pause.class'
Check ($ap.Contains('public static void Pause(int minutes)')) 'pause.pause'
Check ($ap.Contains('public static void Resume()')) 'pause.resume'
Check ($ap.Contains('public static bool IsPaused')) 'pause.isPaused'
Check ($ap.Contains('public static string StatusText()')) 'pause.status'
Check ($app.Contains('if (AutomationPause.IsPaused)')) 'hook.skip'
Check ($app.Contains('MakePauseSubmenu()')) 'tray.submenu'
Check ($app.Contains('AutomationPause.Pause(15)') -and $app.Contains('AutomationPause.Pause(30)') -and $app.Contains('AutomationPause.Resume()')) 'tray.actions'
Check ($xaml.Contains('x:Name="PauseBadge"')) 'ui.badge'
Check ($mw.Contains('RefreshPauseUi(')) 'ui.refresh'
Check ($csproj.Contains('Compile Include="AutomationPause.cs"')) 'csproj.compile'
Check ($agg.Contains("'verify_stage30_automation_pause.ps1'")) 'agg.entry'
Check (-not ($ap -match '\$"')) 'csharp5.noInterpolation'
Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
Write-Output ('HARNESS_FAIL=' + $fail)
exit $(if ($fail -eq 0) { 0 } else { 1 })
