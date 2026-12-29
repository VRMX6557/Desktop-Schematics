$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
# 2026-12-24: isolated in-memory demo sandbox on DemoData + scrollable demo tab. Pure ASCII.
$fail = 0

$dm = Src 'DemoMode.cs'
$ss = Src 'SchemeStore.cs'
$pr = Src 'Profiles.cs'
$hk = Src 'Hotkeys.cs'
$ev = Src 'Events.cs'
$st = Src 'Services.Store.cs'
$wl = Src 'Services.Windows.cs'
$mn = Src 'Services.Monitors.cs'
$app = Src 'App.xaml.cs'
$mw = Src 'MainWindow.xaml.cs'
$demo = Src 'MainWindow.Demo.cs'
$xaml = Src 'MainWindow.xaml'
$xaml = Src 'MainWindow.xaml'
$aggPath = Join-Path $PSScriptRoot 'run_verify_all.ps1'
$agg = if (Test-Path -LiteralPath $aggPath) { (Get-Content -LiteralPath $aggPath -Raw -Encoding UTF8) } else { '' }

# DemoMode / DemoData core
Check ($dm.Contains('public static void NotifyChanged()')) 'demo.notify'
Check ($dm.Contains('SchemeMonitors')) 'demo.schemeMonitors'
Check ($dm.Contains('public static void ApplyScheme(Scheme s, bool applyBrightness, bool applyDimming, bool applyLayout)')) 'demo.applyScheme'
Check ($dm.Contains('public static List<MonitorInfo> ToMonitorInfos(bool includeDisabled)')) 'demo.toMonitorInfos'
Check ($dm.Contains('public int Brightness') -and $dm.Contains('public int Dimming')) 'demo.monitorFlags'
Check (([regex]::Matches($dm, 'Schemes\.Add\(MakeScheme\(')).Count -ge 3) 'demo.schemesMany'
Check (([regex]::Matches($dm, 'WindowLayouts\.Add\(MakeWindowLayout\(')).Count -ge 3) 'demo.windowLayoutsMany'
Check (([regex]::Matches($dm, 'IconLayouts\.Add\(')).Count -ge 3) 'demo.iconLayoutsMany'
Check (([regex]::Matches($dm, 'Profiles\.Add\(new ProfileBinding')).Count -ge 3) 'demo.profilesMany'
Check (([regex]::Matches($dm, 'Hotkeys\.Add\(new HotkeyBinding')).Count -ge 3) 'demo.hotkeysMany'
Check (([regex]::Matches($dm, 'Events\.Add\(new EventBinding')).Count -ge 3) 'demo.eventsMany'

# Store redirects
Check ([regex]::IsMatch($ss, 'public static List<Scheme> LoadAll\(\)\s*\{\s*if \(DemoMode\.Enabled\)')) 'redirect.schemesRead'
Check ([regex]::IsMatch($ss, 'public static void Save\(Scheme s\)\s*\{\s*if \(DemoMode\.Enabled\)')) 'redirect.schemesSave'
Check ([regex]::IsMatch($pr, 'public static List<ProfileBinding> Load\(\)\s*\{\s*if \(DemoMode\.Enabled\)')) 'redirect.profilesRead'
Check ([regex]::IsMatch($pr, 'public static void Save\(List<ProfileBinding> list\)\s*\{\s*if \(DemoMode\.Enabled\)')) 'redirect.profilesSave'
Check ([regex]::IsMatch($st, 'public static List<string> List\(\)\s*\{\s*if \(DemoMode\.Enabled\)')) 'redirect.iconsRead'
Check ([regex]::IsMatch($wl, 'public static List<string> List\(\)\s*\{\s*if \(DemoMode\.Enabled\)')) 'redirect.windowsRead'
Check ([regex]::IsMatch($hk, 'public static List<HotkeyBinding> Load\(\)\s*\{\s*if \(DemoMode\.Enabled\)')) 'redirect.hotkeysRead'
Check ([regex]::IsMatch($ev, 'public static EventStoreData Load\(\)\s*\{\s*if \(DemoMode\.Enabled\)')) 'redirect.eventsRead'
Check ([regex]::IsMatch($mn, 'public static List<MonitorInfo> GetMonitors\(bool includeDisabled\)\s*\{\s*if \(DemoMode\.Enabled\)')) 'redirect.monitors'

# Demo apply + UI
$sch = Src 'MainWindow.Scheme.cs'
Check ($app.Contains('DemoData.ApplyScheme(')) 'apply.demoScheme'
Check ([regex]::IsMatch($sch, 'void BtnApplyScheme_Click\([\s\S]{0,1200}?if \(DemoMode\.Enabled\)[\s\S]{0,1200}?DemoData\.Monitors\.Clear\(\)[\s\S]{0,600}?DemoData\.Notify\(\)')) 'apply.demoExtendPath'
Check ([regex]::IsMatch($sch, 'if \(DemoMode\.Enabled && DemoMonitorCanvas != null\) RenderDemoMonitors\(\)')) 'apply.demoCanvasOnTabSwitch'
Check ($demo.Contains('DemoMonitorCanvas.SizeChanged')) 'apply.demoCanvasOnResize'
Check ($dm.Contains('SelectDemoTabOnChange')) 'demo.selectTabFlag'
Check ($mw.Contains('DemoMode.SelectDemoTabOnChange')) 'demo.selectTabOnlyOnEnable'
Check (-not $xaml.Contains('DemoSchemeCombo') -and -not $xaml.Contains('DemoMonitorSummaryText')) 'ui.demoHeaderRowsRemoved'
Check ([regex]::IsMatch($demo, 'BtnDemoApplyScheme_Click[\s\S]{0,600}?ApplyScheme\(')) 'ui.demoApplyHandler'
Check ([regex]::IsMatch($xaml, '<TabItem x:Name="DemoTab"[\s\S]{0,400}?ScrollViewer')) 'ui.demoScroll'
Check ($agg.Contains("'verify_demo_sandbox.ps1'")) 'agg.entry'
Check (-not ($dm -match '\$"')) 'csharp5.noInterpolation'
Check (-not ($dm.Contains('nameof('))) 'csharp5.noNameof'
Check (-not ($dm.Contains('?.'))) 'csharp5.noNullCond'
Check (-not ($dm.Contains('out var '))) 'csharp5.noOutVar'

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
Write-Output ('HARNESS_FAIL=' + $fail)
exit $(if ($fail -eq 0) { 0 } else { 1 })
