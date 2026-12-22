# Taskbar group icon must come from appicon.ico, not from a quick-action shortcut.
# ASCII only; no Format-Table.
param([string]$Root)

. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
if ([string]::IsNullOrEmpty($Root)) { $Root = Split-Path -Parent $PSScriptRoot }

$script:fail = 0

$link = Src 'Services.ShortcutLink.cs'
$main = Src 'MainWindow.xaml.cs'
$projPath = Join-Path $Root 'Desktop Schematics\MonitorPresets.csproj'
$proj = ''
try { if (Test-Path $projPath) { $proj = ReadText $projPath } } catch { }

# Window-level AppID is required for RelaunchIconResource to take effect.
Check ($link.Contains('SHGetPropertyStoreForWindow')) 'relaunch.windowStoreApi'
Check ($link.Contains('SetWindowAppIdentity')) 'relaunch.windowMethod'
Check ($link.Contains('9F4C2855-9F79-4B39-A8D0-E1D42DE1D5F3')) 'relaunch.propertyFmtid'
Check ($link.Contains('RelaunchCommandKey')) 'relaunch.commandKey'
Check ($link.Contains('RelaunchDisplayNameKey')) 'relaunch.displayNameKey'
Check ($link.Contains('RelaunchIconKey')) 'relaunch.iconKey'
Check ($link.Contains('F29F85E0-4FF9-1068-AB91-08002B27B3D9')) 'relaunch.appIdKey'
Check ($link.Contains(',0')) 'relaunch.iconResourceIndex'
Check ($main.Contains('SourceInitialized')) 'relaunch.windowHook'
Check ($main.Contains('SetWindowAppIdentity')) 'relaunch.windowCall'
Check ($main.Contains('WindowInteropHelper')) 'relaunch.windowHandle'

# A shortcut with the app's AppID would become the taskbar group representative.
Check (-not ($link.Contains('SetShortcutAppId'))) 'relaunch.noShortcutAppId'
Check (-not ($link.Contains('SHGetPropertyStoreFromParsingName'))) 'relaunch.noShortcutStoreApi'
Check ($proj.Contains('<ApplicationIcon>appicon.ico</ApplicationIcon>')) 'relaunch.embeddedIcon'

$all = $link + $main
Check (-not ($all -match '\$"')) 'csharp5.noInterpolation'
Check (-not ($all.Contains('nameof('))) 'csharp5.noNameof'
Check (-not ($all.Contains('?.'))) 'csharp5.noNullCond'
Check (-not ($all.Contains('??='))) 'csharp5.noCoalesceAssign'
Check (-not ($all.Contains('out var '))) 'csharp5.noOutVar'

Finalize