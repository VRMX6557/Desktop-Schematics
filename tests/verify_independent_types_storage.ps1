# Storage harness for independent types (Scheme/SchemeStore/SchemeLayout).
# ASCII only. Pure string checks over source files.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')

$root = Split-Path -Parent $PSScriptRoot
$dir = Join-Path $root 'Desktop Schematics'

function ReadIf([string]$name) {
  $p = Join-Path $dir $name
  if (Test-Path -LiteralPath $p) { return (ReadText $p) }
  return ''
}

$schema = ReadIf 'Scheme.cs'
$store = ReadIf 'SchemeStore.cs'
$layout = ReadIf 'SchemeLayout.cs'

$ok = $schema.Contains('class Scheme') -and $schema.Contains('List<MonitorRef> monitors') -and
      $schema.Contains('NameMarks.SchemeName(') -and $schema.Contains('public Scheme(')
Check $ok 'storage.schemeClass'

$ok = $store.Contains('static class SchemeStore') -and $store.Contains('static string PathOf(string name)') -and
      $store.Contains('static List<Scheme> LoadAll()') -and $store.Contains('static void Save(Scheme s)') -and
      $store.Contains('static void SaveOrder(') -and $store.Contains('static void Rename(') -and
      $store.Contains('*.scheme.json') -and $store.Contains('schemes')
Check $ok 'storage.schemeStore'

$ok = $layout.Contains('static class SchemeLayout') -and $layout.Contains('static List<CfgMonitor> Load(Scheme s)') -and
      $layout.Contains('static void SaveConfig(') -and $layout.Contains('.cfg')
Check $ok 'storage.schemeLayout'

$all = $schema + "`n" + $store + "`n" + $layout
$ok = (-not $all.Contains('PresetStore')) -and (-not $all.Contains('PresetFile')) -and (-not $all.Contains('*.preset.json'))
Check $ok 'storage.noPresetReads'

$csproj = ReadText (Join-Path $dir 'MonitorPresets.csproj')
$ok = $csproj.Contains('<Compile Include="Scheme.cs" />') -and
      $csproj.Contains('<Compile Include="SchemeStore.cs" />') -and
      $csproj.Contains('<Compile Include="SchemeLayout.cs" />')
Check $ok 'storage.csproj'

$runs = ReadText (Join-Path $PSScriptRoot 'run_verify_all.ps1')
Check $runs.Contains('verify_independent_types_storage.ps1') 'storage.harnessRegistered'

Finalize
