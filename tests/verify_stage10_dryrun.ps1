$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
# Stage 10: dry-run apply plan via context menu. Pure ASCII.
$fail = 0

$plan = Src 'DryRunPlan.cs'
$xaml = Src 'MainWindow.xaml'
$prof = Src 'MainWindow.Profiles.cs'
$sch = Src 'MainWindow.Scheme.cs'
$ico = Src 'MainWindow.Icons.cs'
$win = Src 'MainWindow.Windows.cs'
$st = Src 'Settings.cs'
$csproj = Src 'MonitorPresets.csproj'
$aggPath = Join-Path $PSScriptRoot 'run_verify_all.ps1'
$agg = if (Test-Path -LiteralPath $aggPath) { ReadText $aggPath } else { '' }
$lbl = U @(0x41F,0x43E,0x43A,0x430,0x437,0x430,0x442,0x44C,0x20,0x43F,0x43B,0x430,0x43D)

Check ($plan.Contains('public static class DryRunPlan')) 'plan.class'
Check ($plan.Contains('public static List<string> Build(')) 'plan.build'
Check ($plan.Contains('public static void Show(')) 'plan.show'
Check ($plan.Contains('SchemeLayout.Load(scheme)')) 'plan.scheme'
Check ($plan.Contains('IconLayoutStore.List().Contains(iconLayout)')) 'plan.icons'
Check ($plan.Contains('WindowLayoutStore.IsAlreadyApplied(wl)')) 'plan.windows'
Check ($plan.Contains('Precheck.Check(scheme, iconLayout, wlForCheck)')) 'plan.precheck'
Check ($plan.Contains('BuildDialog(')) 'plan.dialog'
Check ($plan.Contains('ShowDialog()')) 'plan.modal'
Check ($plan.Contains('WindowStartupLocation = WindowStartupLocation.CenterOwner')) 'plan.dialogLayout'

Check ($xaml.Contains('Header="' + $lbl + '" Click="ProfileMenuPlan_Click"')) 'ui.profileMenu'
Check ($xaml.Contains('Header="' + $lbl + '" Click="SchemeMenuPlan_Click"')) 'ui.schemeMenu'
Check ($xaml.Contains('Header="' + $lbl + '" Click="IconMenuPlan_Click"')) 'ui.iconMenu'
Check ($xaml.Contains('Header="' + $lbl + '" Click="WindowMenuPlan_Click"')) 'ui.windowMenu'
Check ($prof.Contains('void ProfileMenuPlan_Click(')) 'handler.profile'
Check ($sch.Contains('void SchemeMenuPlan_Click(')) 'handler.scheme'
Check ($ico.Contains('void IconMenuPlan_Click(')) 'handler.icons'
Check ($win.Contains('void WindowMenuPlan_Click(')) 'handler.windows'
Check ($prof.Contains('DryRunPlan.Build(') -and $prof.Contains('DryRunPlan.Show(')) 'handler.profileUses'
Check ($sch.Contains('DryRunPlan.Build(') -and $sch.Contains('DryRunPlan.Show(')) 'handler.schemeUses'
Check ($ico.Contains('DryRunPlan.Build(') -and $ico.Contains('DryRunPlan.Show(')) 'handler.iconsUses'
Check ($win.Contains('DryRunPlan.Build(') -and $win.Contains('DryRunPlan.Show(')) 'handler.windowsUses'
Check ($st.Contains('En["' + $lbl + '"]')) 'loc.label'
Check ($csproj.Contains('Compile Include="DryRunPlan.cs"')) 'csproj.compile'
Check ($agg.Contains("'verify_stage10_dryrun.ps1'")) 'agg.entry'

Check (-not ($plan -match '\$"')) 'csharp5.noInterpolation'
Check (-not ($plan.Contains('?.'))) 'csharp5.noNullCond'

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
Write-Output ('HARNESS_FAIL=' + $fail)
exit $(if ($fail -eq 0) { 0 } else { 1 })
