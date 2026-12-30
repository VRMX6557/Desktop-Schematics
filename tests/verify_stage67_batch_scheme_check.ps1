$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$fail = 0
$plan = Src 'DryRunPlan.cs'
$sch = Src 'MainWindow.Scheme.cs'
$xaml = Src 'MainWindow.xaml'
$st = Src 'Settings.cs'
$agg = ReadText (Join-Path $PSScriptRoot 'run_verify_all.ps1')
$lbl = U @(0x41F,0x440,0x43E,0x432,0x435,0x440,0x438,0x442,0x44C,0x20,0x432,0x441,0x435,0x20,0x441,0x445,0x435,0x43C,0x44B)
Check ($plan.Contains('public class SchemeCheckResult')) 'batch.resultClass'
Check ($plan.Contains('public static List<SchemeCheckResult> CheckAllSchemes()')) 'batch.checkAll'
Check (([regex]::Matches($plan, 'r\.badge = "')).Count -ge 3) 'batch.badges'
Check ($sch.Contains('void SchemeMenuCheckAll_Click(')) 'ui.handler'
Check ($sch.Contains('DryRunPlan.CheckAllSchemes()')) 'ui.callsBatch'
Check ($sch.Contains('item.Badge = res.badge')) 'ui.itemBadge'
Check ($xaml.Contains('Click="SchemeMenuCheckAll_Click"')) 'ui.menuItem'
Check ($xaml.Contains('Text="{Binding Badge}"')) 'ui.templateBadge'
Check ($st.Contains('public string Badge')) 'model.badge'
Check ($agg.Contains("'verify_stage67_batch_scheme_check.ps1'")) 'agg.entry'
Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
Write-Output ('HARNESS_FAIL=' + $fail)
exit $(if ($fail -eq 0) { 0 } else { 1 })
