$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$fail = 0
$sch = Src 'MainWindow.Scheme.cs'
$agg = ReadText (Join-Path $PSScriptRoot 'run_verify_all.ps1')
Check ($sch.Contains('SchemeSpecPill(')) 'specs.pillHelper'
Check ($sch.Contains('specs.Children.Add(SchemeSpecPill(ModeSizeText(em), brush))')) 'specs.resolution'
Check ($sch.Contains('specs.Children.Add(SchemeSpecPill(freq')) 'specs.freq'
Check ($sch.Contains('em.OrientIndex == 1') -and $sch.Contains('SchemeSpecPill("90')) 'specs.orientation'
Check (-not ($sch.Contains('DpiScale + "%"'))) 'specs.noDpiStale'
Check (-not ($sch.Contains('specs.Children.Add(SchemeSpecPill(Loc.T('))) 'specs.noPrimaryDuplicate'
Check ($agg.Contains("'verify_stage45_monitor_specs.ps1'")) 'agg.entry'
Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
Write-Output ('HARNESS_FAIL=' + $fail)
exit $(if ($fail -eq 0) { 0 } else { 1 })
