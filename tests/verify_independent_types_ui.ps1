. "$PSScriptRoot\Verify-Lib.ps1"

function ReadIf($name) {
  $p = Join-Path (Join-Path (Get-Location) 'Desktop Schematics') $name
  if (Test-Path -LiteralPath $p) { return [System.IO.File]::ReadAllText($p, [System.Text.Encoding]::UTF8) }
  return ''
}

$icons = ReadIf 'MainWindow.Icons.cs'
$store = ReadIf 'Services.Store.cs'

$usesStore = ($icons.Contains('IconLayoutStore.LoadAll()') -or $icons.Contains('IconLayoutStore.List()'))
$noPresetIcons = (-not $icons.Contains('PresetStore')) -and (-not $icons.Contains('Preset p')) -and (-not $icons.Contains('presets.Where('))
Check ($usesStore -and $noPresetIcons -and -not $store.Contains('SaveFromPreset')) 'ui.iconsNoPreset'

# --- Tab order and Preset type removal (the Presets stub tab is gone) ---
$xaml = ReadIf 'MainWindow.xaml'
$csproj = ReadIf 'MonitorPresets.csproj'
$settings = U(1053,1072,1089,1090,1088,1086,1081,1082,1080)
$prof = U(1055,1088,1086,1092,1080,1083,1080)
$schema = U(1057,1093,1077,1084,1099)

$dir = Join-Path (Split-Path -Parent $PSScriptRoot) 'Desktop Schematics'
$all = ((Get-ChildItem -LiteralPath $dir -Filter '*.cs' -File | Sort-Object Name | ForEach-Object { [System.IO.File]::ReadAllText($_.FullName, [System.Text.Encoding]::UTF8) }) -join "`n")
Check (-not [regex]::IsMatch($all, '\bclass\s+Preset\s*[:{]') -and -not [regex]::IsMatch($all, '\bclass\s+PresetStore\b') -and -not [regex]::IsMatch($all, '\bclass\s+PresetLayout\b')) 'ui.noPresetType'
Check (-not $csproj.Contains('PresetStore.cs') -and -not $csproj.Contains('PresetLayout.cs')) 'ui.csprojClean'

$iProf = $xaml.IndexOf('Header="' + $prof + '"')
$iSchema = $xaml.IndexOf('Header="' + $schema + '"')
$iSet = $xaml.IndexOf('Header="' + $settings + '"')
Check ($iProf -ge 0 -and $iSchema -ge 0 -and $iSet -ge 0 -and $iProf -lt $iSchema -and $iSchema -lt $iSet) 'ui.tabIndices'

Finalize
