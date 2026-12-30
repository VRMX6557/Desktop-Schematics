# Verifies explicit AppUserModelID is set by the app and used by quick-action shortcuts.
# ASCII only; no Format-Table.
param([string]$Root)

. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
if ([string]::IsNullOrEmpty($Root)) { $Root = Split-Path -Parent $PSScriptRoot }

$script:fail = 0

$appPath = Join-Path $Root 'Desktop Schematics\App.xaml.cs'
$linkPath = Join-Path $Root 'Desktop Schematics\Services.ShortcutLink.cs'
$app = ''
$link = ''
try { if (Test-Path $appPath) { $app = [System.IO.File]::ReadAllText($appPath) } } catch { }
try { if (Test-Path $linkPath) { $link = [System.IO.File]::ReadAllText($linkPath) } } catch { }
$all = $app + $link

Check ($all.Contains('DesktopSchematics.App')) 'appid.constant'
Check ($all.Contains('SetCurrentProcessExplicitAppUserModelID')) 'appid.processCall'
Check ($app.Contains('SetProcessAppId') -or $app.Contains('SetCurrentProcessExplicitAppUserModelID')) 'appid.inAppStartup'
Check ($link.Contains('PKEY_AppUserModel_ID')) 'appid.shortcutProperty'
Check ($link.Contains('IPropertyStore')) 'appid.shortcutStore'
Check ($link.Contains('SetValue')) 'appid.shortcutWrite'
Check (-not ($all -match '\$"')) 'csharp5.noInterpolation'
Check (-not ($all.Contains('nameof('))) 'csharp5.noNameof'
Check (-not ($all.Contains('?.'))) 'csharp5.noNullCond'
Check (-not ($all.Contains('??='))) 'csharp5.noCoalesceAssign'
Check (-not ($all.Contains('out var '))) 'csharp5.noOutVar'
Finalize
