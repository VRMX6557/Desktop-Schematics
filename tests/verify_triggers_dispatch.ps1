$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
# RED/GREEN harness: EventTriggers dispatch entry point + csproj registration.
# Pure ASCII; no table-rendering cmdlets. Russian strings (none here) via U().
$root = (Join-Path $repo 'Desktop Schematics')
$fail = 0
function Check([bool]$ok, [string]$name) {
    if ($ok) { Write-Output ('PASS ' + $name) }
    else { Write-Output ('FAIL ' + $name); $script:fail++ }
}
function ReadText([string]$name) {
    $p = Join-Path $root $name
    if (Test-Path -LiteralPath $p) { return (Get-Content -LiteralPath $p -Raw -Encoding UTF8) }
    return ''
}
function U([int[]]$codes) {
    $sb = New-Object System.Text.StringBuilder
    foreach ($c in $codes) { [void]$sb.Append([char]$c) }
    return $sb.ToString()
}

$src = ReadText 'EventTriggers.cs'

# --- Dispatcher file and class shape ---
Check ($src -ne '') 'dispatch.fileExists'
Check ($src.Contains('namespace MonitorPresets')) 'dispatch.namespace'
Check ($src.Contains('public static class EventTriggers')) 'dispatch.class'
Check ($src.Contains('public static bool IsTrue(EventBinding b)')) 'dispatch.method'
Check ($src.Contains('if (b == null) return false;')) 'dispatch.nullGuard'
Check ($src.Contains('switch (b.type)')) 'dispatch.switch'
Check ($src.Contains('default: return false;')) 'dispatch.default'
Check ($src.Contains('using System;')) 'dispatch.usingSystem'

# --- Six cases delegating to six isolated detectors ---
$cases = @('schedule','idle','power','monitor','foreground','process')
$classes = @('Schedule','Idle','Power','Monitor','Foreground','Process')
foreach ($i in 0..5) {
    Check ($src.Contains('case "' + $cases[$i] + '": return ' + $classes[$i] + 'Trigger.IsTrue(b);')) ('dispatch.case.' + $cases[$i])
}
Check (([regex]::Matches($src, 'case "')).Count -eq 6) 'dispatch.caseCount'
Check (-not $src.Contains('case "device"')) 'dispatch.noDevice'

# --- No heavy P/Invoke or direct MMT/SetupAPI work inside the dispatcher ---
$forbidden = @('DllImport','Runtime.InteropServices','extern ','MMT','SetupAPI','setupapi','Marshal','IntPtr','P/Invoke','CreateFile','DeviceIoControl')
foreach ($f in $forbidden) {
    Check (-not $src.Contains($f)) ('dispatch.no.' + $f.Replace('/','_'))
}

# --- csproj: exactly seven new Compile entries, right after Events.cs, order preserved ---
$proj = ReadText 'MonitorPresets.csproj'
Check ($proj -ne '') 'csproj.exists'
$newEntries = @('EventTriggers.cs','EventTriggers.Schedule.cs','EventTriggers.Idle.cs',
                'EventTriggers.Power.cs','EventTriggers.Monitor.cs',
                'EventTriggers.Foreground.cs','EventTriggers.Process.cs')
foreach ($e in $newEntries) {
    Check ($proj.Contains('<Compile Include="' + $e + '" />')) ('csproj.compile.' + $e)
}
Check (-not $proj.Contains('EventTriggers.Device.cs')) 'csproj.noDeviceCompile'
Check (([regex]::Matches($proj, '<Compile Include="EventTriggers[^"]*"')).Count -eq 7) 'csproj.compileCount'

$all = @()
foreach ($m in [regex]::Matches($proj, '<Compile Include="([^"]+)"')) { $all += $m.Groups[1].Value }
$expected = @(
 'App.xaml.cs','MainWindow.xaml.cs','MainWindow.Converters.cs',
 'MainWindow.Hotkeys.cs','MainWindow.Events.cs','MainWindow.Icons.cs',
 'MainWindow.Windows.cs','MainWindow.Connect.cs','MainWindow.Settings.cs','MainWindow.StatusBar.cs','MainWindow.Scheme.cs','MainWindow.Backup.cs','MainWindow.Profiles.cs','MainWindow.Demo.cs','DemoMode.cs','MonitorDataPills.cs',
 'HotkeyDialog.xaml.cs',
 'EventDialog.xaml.cs','AboutDialog.xaml.cs','WindowPickerDialog.xaml.cs','ProfileDialog.xaml.cs','PhoneClientWindow.xaml.cs','Services.cs','Services.Capture.cs','Services.Display.cs','DimOverlay.cs','Services.Windows.cs','Services.Connect.cs','PhoneApi.cs','MainWindow.PhoneSync.cs','Services.Qr.cs','Services.Monitors.cs','DisplayNative.cs','NativeDisplayCapture.cs','MonitorSetting.cs','DokLayout.cs','DesktopIcons.cs',
 'Services.Store.cs','Services.Shortcuts.cs','Services.ShortcutIcons.cs','Services.ShortcutLink.cs','MainWindow.Shortcuts.cs','Profiles.cs','BindingProfiles.cs','DialogFocus.cs','VirtualDesktopService.cs','PreviewHelper.cs','ShotCache.cs','Profiles.Compatibility.cs','Scheme.cs','SchemeStore.cs','SchemeLayout.cs','MirrorSchemePlanner.cs','DisplayConfigMirror.cs','Services.Backup.cs','UndoStore.cs','Precheck.cs','DryRunPlan.cs','ApplyProgress.cs','AppliedState.cs','AutomationPause.cs','GuestMode.cs','Events.cs','EventTriggers.cs','EventTriggers.Schedule.cs',
 'EventTriggers.Idle.cs','EventTriggers.Power.cs','EventTriggers.Monitor.cs',
 'EventTriggers.Foreground.cs','EventTriggers.Process.cs','Settings.cs','SchemeDataAvailability.cs','SchemeDisplayToggles.cs','SchemeGateSync.cs','MarkIconConverter.cs','SchemeIconBrushConverter.cs','AssemblyInfo.cs','Hotkeys.cs',
 'HotkeyManager.cs','RenameDialog.cs','ShotViewer.cs','ShotViewer.Compare.cs','ShotViewer.Bounds.cs','ImportDialog.cs','TrayColors.cs','TrayBadge.cs','TrayMonitors.cs','ThemedMessageBox.cs'
  
)
Check (($all -join '|') -eq ($expected -join '|')) 'csproj.compileOrder'

# --- No new Reference ---
$refs = @()
foreach ($m in [regex]::Matches($proj, '<Reference Include="([^"]+)"')) { $refs += $m.Groups[1].Value }
$expectedRefs = @('System','System.Core','System.Drawing','System.Management','System.Web.Extensions',
                  'System.Windows.Forms','System.Xaml','WindowsBase','PresentationCore','PresentationFramework')
Check (($refs -join '|') -eq ($expectedRefs -join '|')) 'csproj.referencesUnchanged'

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
exit $(if ($fail -eq 0) { 0 } else { 1 })
