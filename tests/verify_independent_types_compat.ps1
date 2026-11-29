. "$PSScriptRoot\Verify-Lib.ps1"

$hotkeys = Src 'Hotkeys.cs'
$events = Src 'Events.cs'
$profiles = Src 'Profiles.cs'
$store = Src 'SchemeStore.cs'
$versionPath = Join-Path (Split-Path -Parent $PSScriptRoot) 'build\version.txt'
$version = if (Test-Path -LiteralPath $versionPath) { ReadText $versionPath } else { '' }

# Russian literals are assembled from Unicode code points (ASCII-only .ps1).
$legacy = U @(1091,1089,1090,1072,1088,1077,1074,1096,1077,1077,32,1079,1085,1072,1095,1077,1085,1080,1077) # ustarevshee znachenie

Check (
  $hotkeys.Contains('FromPreset = "fromPreset"') -and
  $events.Contains('FromPreset = "fromPreset"') -and
  $hotkeys.Contains($legacy) -and
  $events.Contains($legacy)
) 'compat.legacyFromPreset'

Check (
  -not $store.Contains('.preset.json') -and
  -not $store.Contains('PresetFile') -and
  -not $store.Contains('PresetStore')
) 'compat.noMigration'

Check (
  $hotkeys.Contains('public string combo') -and
  $hotkeys.Contains('public string scheme') -and
  $hotkeys.Contains('public string icons') -and
  $hotkeys.Contains('public string windows') -and
  $hotkeys.Contains('public bool profileMode') -and
  $hotkeys.Contains('public string profile') -and
  $hotkeys.Contains('public bool profileScheme') -and
  $events.Contains('public string type') -and
  $events.Contains('public string scheme') -and
  $events.Contains('public string icons') -and
  $events.Contains('public string windows') -and
  $events.Contains('public string param') -and
  $events.Contains('public bool profileMode') -and
  $events.Contains('public string profile') -and
  $events.Contains('public bool profileScheme') -and
  $profiles.Contains('public string scheme')
) 'compat.bindingsShape'

Check (
  $version.Contains('0.0.17.22') -and
  $version.Contains('ASSEMBLY=0.0.17.22')
) 'compat.releaseVersion'

Finalize
