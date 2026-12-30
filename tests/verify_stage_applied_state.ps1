$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
# Stage base: AppliedState runtime for applied marks/tray/status. Pure ASCII.
$fail = 0

$state = Src 'AppliedState.cs'
$csproj = Src 'MonitorPresets.csproj'
$aggPath = Join-Path $PSScriptRoot 'run_verify_all.ps1'
$agg = if (Test-Path -LiteralPath $aggPath) { ReadText $aggPath } else { '' }

Check ($state.Contains('public static class AppliedState')) 'state.class'
Check ($state.Contains('namespace MonitorPresets')) 'state.namespace'
Check ($state.Contains('public static string Profile')) 'state.profile'
Check ($state.Contains('public static string Scheme')) 'state.scheme'
Check ($state.Contains('public static string Icons')) 'state.icons'
Check ($state.Contains('public static string Windows')) 'state.windows'
Check ($state.Contains('public static string LastKind')) 'state.lastKind'
Check ($state.Contains('public static string LastTargetName')) 'state.lastTargetName'
Check ($state.Contains('public static DateTime? LastAppliedAt')) 'state.lastAppliedAt'
Check ($state.Contains('public static event Action Changed')) 'state.changed'
Check ($state.Contains('public static void SetProfile(string name)')) 'state.setProfile'
Check ($state.Contains('public static void SetScheme(string name)')) 'state.setScheme'
Check ($state.Contains('public static void SetIcons(string name)')) 'state.setIcons'
Check ($state.Contains('public static void SetWindows(string name)')) 'state.setWindows'
Check ($state.Contains('public static void Clear()')) 'state.clear'
Check ($state.Contains('public static bool IsApplied(string kind, string name)')) 'state.isApplied'
Check ($state.Contains('lock (sync)')) 'state.lock'
Check ($state.Contains('StringComparison.OrdinalIgnoreCase')) 'state.ignoreCase'
Check ($state.Contains('Dispatcher.CheckAccess()')) 'state.dispatcherCheck'
Check ($state.Contains('Dispatcher.BeginInvoke(')) 'state.beginInvoke'
Check ($state.Contains('Log.Write(')) 'state.logErrors'
Check ($state.Contains('catch (Exception ex)')) 'state.catch'
Check ($state.Contains('lastKind = "profile"')) 'state.kindProfile'
Check ($state.Contains('lastKind = "scheme"')) 'state.kindScheme'
Check ($state.Contains('DateTime.Now')) 'state.now'
Check (-not ($state -match '\$"')) 'csharp5.noInterpolation'
Check (-not ($state.Contains('?.'))) 'csharp5.noNullCond'
Check (-not ($state.Contains('nameof('))) 'csharp5.noNameof'
Check ($csproj.Contains('Compile Include="AppliedState.cs"')) 'csproj.compile'
Check ($agg.Contains("'verify_stage_applied_state.ps1'")) 'agg.entry'
Check ($state.Contains('public static void RecordApply(')) 'state.recordApply'
Check ($state.Contains('public static void Touch()')) 'state.touch'

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
Write-Output ('HARNESS_FAIL=' + $fail)
exit $(if ($fail -eq 0) { 0 } else { 1 })
