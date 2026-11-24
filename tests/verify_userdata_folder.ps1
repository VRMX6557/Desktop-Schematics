$repo = Split-Path -Parent $PSScriptRoot
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$fail = 0

$services = Src 'Services.cs'
$store = Src 'Services.Store.cs'
$wins = Src 'Services.Windows.cs'
$backup = Src 'Services.Backup.cs'
$iss = ReadText (Join-Path $repo 'installer\DesktopSchematics.iss')
$ignore = ReadText (Join-Path $repo '.gitignore')
$presetsTest = ReadText (Join-Path $PSScriptRoot 'verify_presets_unchanged.ps1')

$iconPrefix = U @(1047,1085,1072,1095,1082,1080,32,45,32)
$winPrefix = U @(1054,1082,1085,1072,32,45,32)

Check ($services.Contains('Directory.Exists(Path.Combine(dir, "userdata"))')) 'userdata.detectRoot'
Check ($services.Contains('Path.Combine(Root, "userdata")')) 'userdata.presetsDir'
Check (-not $services.Contains('Migrate')) 'userdata.noMigration'
Check (-not $services.Contains('Directory.Exists(Path.Combine(dir, "presets"))')) 'userdata.noLegacyDetect'
Check ($services.Contains('Path.Combine(PresetsDir, "schemes")')) 'userdata.schemesDir'
Check ($store.Contains('Path.Combine(Tools.PresetsDir, "icons_data", "icons")')) 'userdata.iconsDir'
Check ($store.Contains('Path.Combine(Tools.PresetsDir, "icons_data", "icons_screenshots")')) 'userdata.iconShotsDir'
Check ($store.Contains($iconPrefix)) 'userdata.iconShotPrefix'
Check ($wins.Contains('Path.Combine(Tools.PresetsDir, "windows_data", "windows")')) 'userdata.windowsDir'
Check ($wins.Contains('Path.Combine(Tools.PresetsDir, "windows_data", "windows_screenshots")')) 'userdata.windowShotsDir'
Check ($wins.Contains($winPrefix)) 'userdata.windowShotPrefix'
Check ($wins.Contains('app.windows.json')) 'userdata.windowsJson'
Check ($backup.Contains('{ "userdata", "events", "hotkeys" }')) 'userdata.dataDirs'
Check ($backup.Contains('AddFolder(archive, DataDirs[0], "userdata", checksums)')) 'userdata.archivePrefix'
Check (-not $backup.Contains('MapLegacyEntryName') -and -not $backup.Contains('MapEntryFolder')) 'userdata.noLegacyImport'
Check ($backup.Contains('v != "2"') -and -not $backup.Contains('"1"')) 'userdata.noLegacyArchive'

$ud = Join-Path $repo 'userdata'
$old = Join-Path $repo 'presets'
$oldWin = Join-Path $repo 'windows'
Check (Test-Path -LiteralPath $ud -PathType Container) 'userdata.folderExists'
if (Test-Path -LiteralPath $old -PathType Container) { Check $false 'userdata.oldFolderGone' } else { Check $true 'userdata.oldFolderGone' }
if (Test-Path -LiteralPath $oldWin -PathType Container) { Check $false 'userdata.oldWindowsGone' } else { Check $true 'userdata.oldWindowsGone' }
if (Test-Path -LiteralPath (Join-Path $repo 'app.windows.json') -PathType Leaf) { Check $false 'userdata.oldJsonGone' } else { Check $true 'userdata.oldJsonGone' }

$dirs = @('schemes','screenshots','icons_data\icons','icons_data\icons_screenshots','windows_data\windows','windows_data\windows_screenshots')
foreach ($d in $dirs) {
  Check (Test-Path -LiteralPath (Join-Path $ud $d) -PathType Container) ('userdata.dir.' + $d.Replace('\','_'))
}
if (Test-Path -LiteralPath $ud -PathType Container) {
  $n = @(Get-ChildItem -LiteralPath $ud -Recurse -File).Count
  Check ($n -eq 16) 'userdata.fileCount'
  $iconPng = @(Get-ChildItem -LiteralPath (Join-Path $ud 'icons_data\icons_screenshots') -File -Filter '*.png' | Where-Object { $_.Name.StartsWith($iconPrefix) })
  Check ($iconPng.Count -eq 1) 'userdata.namedIconShots'
  $winPng = @(Get-ChildItem -LiteralPath (Join-Path $ud 'windows_data\windows_screenshots') -File -Filter '*.png' | Where-Object { $_.Name.StartsWith($winPrefix) })
  Check ($winPng.Count -eq 1) 'userdata.namedWindowShots'
  $json = Join-Path $ud 'windows_data\windows\app.windows.json'
  Check (Test-Path -LiteralPath $json -PathType Leaf) 'userdata.windowJsonFile'
  $root = $ud
  $now = @()
  Get-ChildItem -Path $root -Recurse -File | ForEach-Object {
    $rel = $_.FullName.Substring($root.Length).TrimStart('\')
    $h = (Get-FileHash -LiteralPath $_.FullName -Algorithm SHA256).Hash
    $now += ($rel + ' ' + $h)
  }
  $now = @($now | Sort-Object)
  $baseline = @(Get-Content -LiteralPath (Join-Path $PSScriptRoot 'presets_before_icon.txt') -Encoding UTF8 | Where-Object { $_.Trim().Length -gt 0 })
  $diff = @(Compare-Object -ReferenceObject $baseline -DifferenceObject $now)
  Check ($diff.Count -eq 0) 'userdata.hashesMatch'
} else {
  Check $false 'userdata.fileCount'
  Check $false 'userdata.hashesMatch'
}

Check ($iss.Contains('{app}\userdata\schemes')) 'userdata.installerDirs'
Check ($iss.Contains('{app}\userdata\icons_data\icons')) 'userdata.installerIcons'
Check ($iss.Contains('{app}\userdata\windows_data\windows')) 'userdata.installerWindows'
Check ($ignore.Contains('/userdata/')) 'userdata.gitignore'
Check ($presetsTest.Contains("'userdata'")) 'userdata.unchangedHarness'

Finalize
