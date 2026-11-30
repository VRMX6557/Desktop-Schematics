$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
# TDD harness: autostart launches the app in the tray only.
# Pure ASCII .ps1; Russian strings are assembled from Unicode code points by U().
$fail = 0
function Check([bool]$ok, [string]$name) {
  if ($ok) { Write-Output ('PASS ' + $name) }
  else { Write-Output ('FAIL ' + $name); $script:fail++ }
}
function U([int[]]$codes) {
  $sb = New-Object System.Text.StringBuilder
  foreach ($c in $codes) { [void]$sb.Append([char]$c) }
  return $sb.ToString()
}
function ReadText([string]$p) {
  return [System.IO.File]::ReadAllText($p, [System.Text.Encoding]::UTF8)
}
function MethodBody([string]$src, [string]$sig) {
  $pattern = 'void ' + $sig + '\([^)]*\)\s*\{([\s\S]*?)\n        \}'
  $m = [regex]::Match($src, $pattern)
  if ($m.Success) { return $m.Groups[1].Value }
  return ''
}

$storePath = Join-Path $repo 'Desktop Schematics\Services.Store.cs'
$appPath = Join-Path $repo 'Desktop Schematics\App.xaml.cs'
$store = ReadText $storePath
$app = ReadText $appPath

$startup = MethodBody $app 'App_Startup'
$toggle = MethodBody $app 'SetRunInBackground'
$rebuild = MethodBody $app 'RebuildUi'
$exit = MethodBody $app 'OnExit'

# Command line written to the Run key must carry the tray flag.
Check ($store.Contains('TrayArg = "--tray"')) 'autostart.flag.const'
Check ([regex]::IsMatch($store, 'SetValue\(Val,[\s\S]{0,200}\+ TrayArg')) 'autostart.command.flag'

# Old records without the flag must be rewritten once, matched case-insensitively.
$ixUpgrade = $store.IndexOf('UpgradeLegacyCommand()')
$ixCmp = if ($ixUpgrade -ge 0) { $store.IndexOf('StringComparison.OrdinalIgnoreCase', $ixUpgrade) } else { -1 }
$ixSet = if ($ixCmp -ge 0) { $store.IndexOf('Set(true)', $ixCmp) } else { -1 }
Check ($ixUpgrade -ge 0 -and $store.Contains('Assembly.GetExecutingAssembly().Location') -and
       $ixCmp -ge 0 -and $ixSet -ge 0) 'autostart.legacy.upgrade'

Check ($store.Contains('IsTrayLaunch(string[] args)')) 'autostart.args.helper'

# Startup detects the flag, self-heals the record, and never opens a window on that path.
Check ($startup.Contains('AutoStart.IsTrayLaunch(e.Args)') -and
       $startup.Contains('AutoStart.UpgradeLegacyCommand()')) 'autostart.startup.detect'
# A legacy Run record has no flag, so the upgrade must run on every launch,
# not only when the flag was already present.
Check ([regex]::IsMatch($startup, '(?m)^\s*AutoStart\.UpgradeLegacyCommand\(\);\s*$')) 'autostart.legacy.unconditional'
Check ($startup.Contains('if (!trayLaunch && !shortcutPending) ShowMain();') -and $startup.Contains('shortcutPending')) 'autostart.manual.window'

# A tray launch forces background mode for this session only, without persisting it.
$ixBg = $startup.IndexOf('if (BackgroundActive)')
$ixStart = if ($ixBg -ge 0) { $startup.IndexOf('StartBackgroundManagers()', $ixBg) } else { -1 }
Check ($app.Contains('ForceBackgroundSession') -and $app.Contains('BackgroundActive') -and
       $ixBg -ge 0 -and $ixStart -ge 0) 'autostart.force.session'
Check (-not $startup.Contains('AppUiSettings.RunInBackground = true')) 'autostart.no.persist'

# An explicit toggle in the UI clears the session-only override.
Check ($toggle.Contains('ForceBackgroundSession = false;')) 'autostart.explicit.toggle.wins'

# RebuildUi and OnExit must observe the effective mode, not a stale persisted one.
Check ($rebuild.Contains('BackgroundActive')) 'autostart.rebuild.shutdown'
$ixSave = $exit.IndexOf('AppUiSettings.RunInBackground = w.SelectedRunInBackground')
$ixGuard = $exit.IndexOf('if (w != null)')
Check ($ixGuard -ge 0 -and $ixSave -ge $ixGuard) 'autostart.exit.no.save'

# Existing ways to open a window from the tray stay intact.
Check ($app.Contains('tray.DoubleClick += delegate { ShowMain(); };') -and
       $app.Contains('Dispatcher.Invoke(delegate { ShowMain(); })')) 'autostart.existing.open.paths'

Write-Output ('AUTOSTART_FAIL=' + $script:fail)
exit $script:fail
