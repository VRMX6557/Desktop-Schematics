$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$fail = 0
$sch = Src 'MainWindow.Scheme.cs'
$pills = Src 'MonitorDataPills.cs'
$agg = ReadText (Join-Path $PSScriptRoot 'run_verify_all.ps1')
Check ($pills.Contains('public static class MonitorPort')) 'port.class'
Check ($pills.Contains('WmiMonitorConnectionParams')) 'port.wmi'
Check ($pills.Contains('VideoOutputTechnology')) 'port.tech'
Check ($sch.Contains('string port = em.Info == null ? "" : MonitorPort.Label(em.Info);')) 'port.cardLabel'
Check ($sch.Contains('overlay.Children.Add(SchemePortBadge(port, brush));')) 'port.cardBadge'
Check ($sch.Contains('HorizontalAlignment = HorizontalAlignment.Left') -and $sch.Contains('VerticalAlignment = VerticalAlignment.Bottom')) 'port.bottomLeft'
Check ($agg.Contains("'verify_stage70_monitor_ports.ps1'")) 'agg.entry'
Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
Write-Output ('HARNESS_FAIL=' + $fail)
exit $(if ($fail -eq 0) { 0 } else { 1 })
