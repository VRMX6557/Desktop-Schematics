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

Finalize
