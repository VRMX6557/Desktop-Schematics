$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
# Stage 74: precheck before apply. Pure ASCII.
$fail = 0

$pc = Src 'Precheck.cs'
$app = Src 'App.xaml.cs'
$csproj = Src 'MonitorPresets.csproj'
$aggPath = Join-Path $PSScriptRoot 'run_verify_all.ps1'
$agg = if (Test-Path -LiteralPath $aggPath) { ReadText $aggPath } else { '' }

Check ($pc.Contains('public static class Precheck')) 'precheck.class'
Check ($pc.Contains('public static List<PrecheckProblem> Check(')) 'precheck.check'
Check ($pc.Contains('public static bool EnsureReady(')) 'precheck.ensureReady'
Check ($pc.Contains('public static void ShowProblems(')) 'precheck.showProblems'
Check ($pc.Contains('IconLayoutStore.List().Contains(iconLayout)')) 'check.iconsExist'
Check ($pc.Contains('DokLayout.Load(path)')) 'check.iconsReadable'
Check ($pc.Contains('WindowLayoutStore.Load(windowLayout)')) 'check.windows'
Check ($pc.Contains('DisplayDevices.IsConnected')) 'check.monitors'
Check ($pc.Contains('BuildDialog(problems)')) 'dialog.build'
Check ($pc.Contains('ShowDialog()')) 'dialog.modal'
Check ($pc.Contains('Dispatcher')) 'dialog.dispatcher'

Check ($app.Contains('Precheck.EnsureReady(p, iconLayout, wl)')) 'hook.ensureReady'
$idxMethod = $app.IndexOf('public static bool ApplySchemeInBackground')
$idxPre = $app.IndexOf('Precheck.EnsureReady(p, iconLayout, wl)', $idxMethod)
$idxDemo = $app.IndexOf('if (DemoMode.Enabled)', $idxMethod)
Check ($idxPre -gt 0 -and $idxDemo -gt 0 -and $idxPre -lt $idxDemo) 'hook.beforeDemo'
Check ($pc.Contains('apply precheck failed')) 'precheck.log'
Check ($csproj.Contains('Compile Include="Precheck.cs"')) 'csproj.compile'
Check ($agg.Contains("'verify_stage74_precheck_apply.ps1'")) 'agg.entry'

Check (-not ($pc -match '\$"')) 'csharp5.noInterpolation'
Check (-not ($pc.Contains('?.'))) 'csharp5.noNullCond'

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
Write-Output ('HARNESS_FAIL=' + $fail)
exit $(if ($fail -eq 0) { 0 } else { 1 })
