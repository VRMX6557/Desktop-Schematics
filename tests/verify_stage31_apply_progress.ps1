$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$fail = 0
$ap = Src 'ApplyProgress.cs'
$app = Src 'App.xaml.cs'
$mw = Src 'MainWindow.xaml.cs'
$xaml = Src 'MainWindow.xaml'
$csproj = Src 'MonitorPresets.csproj'
$agg = ReadText (Join-Path $PSScriptRoot 'run_verify_all.ps1')

Check ($ap.Contains('public static class ApplyProgress')) 'ap.class'
Check ($ap.Contains('public static void Begin(') -and $ap.Contains('public static void End(')) 'ap.beginEnd'
Check ($ap.Contains('public static event Action Changed')) 'ap.changed'
Check ($app.Contains('ApplyProgress.Begin(') -and $app.Contains('ApplyProgress.End()')) 'hook.barrier'
Check ($app.Contains('ApplyProgress.SetLabel(')) 'hook.label'
Check ($xaml.Contains('x:Name="ApplyProgressPanel"') -and $xaml.Contains('x:Name="ApplyProgressText"')) 'ui.panel'
Check ($xaml.Contains('x:Name="ApplyProgressBar"') -and $xaml.Contains('IsIndeterminate="True"')) 'ui.bar'
Check ($mw.Contains('RefreshApplyProgressUi(')) 'ui.refresh'
Check ($mw.Contains('ApplyProgress.Changed +=')) 'ui.subscribe'
Check ($csproj.Contains('Compile Include="ApplyProgress.cs"')) 'csproj.compile'
Check ($agg.Contains("'verify_stage31_apply_progress.ps1'")) 'agg.entry'
Check (-not ($ap -match '\$"')) 'csharp5.noInterpolation'
Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
Write-Output ('HARNESS_FAIL=' + $fail)
exit $(if ($fail -eq 0) { 0 } else { 1 })
