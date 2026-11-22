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

# --- Task 4: stub tab, tab order, Preset type removal ---
$xaml = ReadIf 'MainWindow.xaml'
$csproj = ReadIf 'MonitorPresets.csproj'
$pres = U(1055,1088,1077,1089,1077,1090,1099)
$settings = U(1053,1072,1089,1090,1088,1086,1081,1082,1080)
$prof = U(1055,1088,1086,1092,1080,1083,1080)
$schema = U(1057,1093,1077,1084,1072)
$stub = U(1055,1088,1077,1089,1077,1090,1099,32,1073,1086,1083,1100,1096,1077,32,1085,1077,32,1080,1089,1087,1086,1083,1100,1079,1091,1102,1090,1089,1103,46)

$iPres = $xaml.IndexOf('Header="' + $pres + '"')
$iSet = $xaml.IndexOf('Header="' + $settings + '"')
Check ($iPres -ge 0 -and $iSet -ge 0 -and $iPres -gt $iSet) 'ui.stubTabLast'

$stubRegion = $xaml.Substring([Math]::Max($iPres, 0))
$nextTab = $stubRegion.IndexOf('<TabItem', 1)
if ($nextTab -gt 0) { $stubRegion = $stubRegion.Substring(0, $nextTab) }
Check ($stubRegion.Contains('<TextBlock') -and -not $stubRegion.Contains('ItemsSource') -and -not $stubRegion.Contains('{Binding')) 'ui.stubContent'
Check ($xaml.Contains($stub)) 'ui.stubText'

$dir = Join-Path (Split-Path -Parent $PSScriptRoot) 'Desktop Schematics'
$all = ((Get-ChildItem -LiteralPath $dir -Filter '*.cs' -File | Sort-Object Name | ForEach-Object { [System.IO.File]::ReadAllText($_.FullName, [System.Text.Encoding]::UTF8) }) -join "`n")
Check (-not [regex]::IsMatch($all, '\bclass\s+Preset\s*[:{]') -and -not [regex]::IsMatch($all, '\bclass\s+PresetStore\b') -and -not [regex]::IsMatch($all, '\bclass\s+PresetLayout\b')) 'ui.noPresetType'
Check (-not $csproj.Contains('PresetStore.cs') -and -not $csproj.Contains('PresetLayout.cs')) 'ui.csprojClean'

$iProf = $xaml.IndexOf('Header="' + $prof + '"')
$iSchema = $xaml.IndexOf('Header="' + $schema + '"')
Check ($iProf -ge 0 -and $iSchema -ge 0 -and $iProf -lt $iSchema -and $iSchema -lt $iPres) 'ui.tabIndices'

Finalize
