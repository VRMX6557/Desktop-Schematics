$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
# 2026-12-24: demo scheme cards and monitor popup match the Scheme tab. Pure ASCII.
$fail = 0

$sch = Src 'MainWindow.Scheme.cs'
$demo = Src 'MainWindow.Demo.cs'
$dm = Src 'DemoMode.cs'
$xaml = Src 'MainWindow.xaml'
$aggPath = Join-Path $PSScriptRoot 'run_verify_all.ps1'
$agg = if (Test-Path -LiteralPath $aggPath) { (Get-Content -LiteralPath $aggPath -Raw -Encoding UTF8) } else { '' }

# Shared card factory
Check ($sch.Contains('static Border BuildSchemeCard(')) 'card.sharedFactory'
Check ([regex]::IsMatch($sch, 'void RenderScheme\(\)[\s\S]{0,9000}?BuildSchemeCard\(')) 'card.usedInRealScheme'
Check ([regex]::IsMatch($demo, 'void RenderDemoMonitors\(\)[\s\S]{0,6000}?BuildSchemeCard\(')) 'card.usedInDemoScheme'
Check ($demo.Contains('MonitorDataPills') -or $sch.Contains('MonitorDataPills.Build')) 'card.pillsShared'
Check ($demo.Contains('DemoEditableOf(')) 'card.demoEditableConverter'
Check ($demo.Contains('DemoMonitorCanvas.Children.Add(')) 'card.canvasChildren'

# DemoMonitor fields
Check ($dm.Contains('public bool BrightnessOn')) 'demo.brightnessOnField'
Check ($dm.Contains('public int OrientIndex')) 'demo.orientField'
Check ($dm.Contains('public string Mode')) 'demo.modeField'
Check ($dm.Contains('OrientationText =')) 'demo.orientationText'

# Popup parity with real monitor panel
foreach($name in @('DemoMonResCombo','DemoMonHzCombo','DemoMonOrientCombo','DemoMonModeCombo','DemoMonBrightnessOnToggle','DemoMonBrightnessSlider','DemoMonDimmingSlider','BtnDemoMonEnabled','BtnDemoPrimary')){
  Check ($xaml.Contains('x:Name="' + $name + '"')) ('popup.' + $name)
}
Check ($xaml.Contains('DemoMonBrightnessOnToggle')) 'popup.brightnessToggle'
Check ([regex]::IsMatch($demo, 'ShowDemoMonitorPopup[\s\S]{0,2200}?DemoMonBrightnessOnToggle')) 'popup.showToggle'
Check ([regex]::IsMatch($demo, 'BtnDemoSaveMonitor_Click[\s\S]{0,2600}?DemoMonBrightnessSlider')) 'popup.saveSliders'
Check ([regex]::IsMatch($demo, 'border\.MouseLeftButtonUp[\s\S]{0,900}?ResolveToContact\(mon\.X, mon\.Y, em, editable, scale\)')) 'drag.sameContactSnap'
Check ($demo.Contains('EnsureAllMonitorsTouch(editable)')) 'drag.sameEnsureTouch'
Check ($xaml.Contains('Style="{StaticResource SchemeBrightnessSlider}"') -and $xaml.Contains('Style="{StaticResource SchemeDimmingSlider}"')) 'popup.sliderStyles'
Check ($agg.Contains("'verify_demo_scheme_ui_parity.ps1'")) 'agg.entry'
Check (-not ($dm -match '\$"')) 'csharp5.noInterpolation'
Check (-not ($demo.Contains('?.'))) 'csharp5.noNullCond'

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
Write-Output ('HARNESS_FAIL=' + $fail)
exit $(if ($fail -eq 0) { 0 } else { 1 })
