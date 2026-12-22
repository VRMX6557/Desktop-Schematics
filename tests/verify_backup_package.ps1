$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
# RED/GREEN harness: full user-data backup package (zip export/import).
# Pure ASCII; Russian strings are built with U() only.
$root = $repo
$dir = Join-Path $root 'Desktop Schematics'
$fail = 0

$svcPath = Join-Path $dir 'Services.Backup.cs'
$mwPath  = Join-Path $dir 'MainWindow.Backup.cs'
$projPath = Join-Path $dir 'MonitorPresets.csproj'
$xamlPath = Join-Path $dir 'MainWindow.xaml'
$settingsPath = Join-Path $dir 'Settings.cs'
$dispatchPath = (Join-Path $PSScriptRoot 'verify_triggers_dispatch.ps1')
$aggPath = (Join-Path $PSScriptRoot 'run_verify_all.ps1')

$exportLabel = U(@(1069,1082,1089,1087,1086,1088,1090,32,1076,1072,1085,1085,1099,1093,8230))
$importLabel = U(@(1048,1084,1087,1086,1088,1090,32,1076,1072,1085,1085,1099,1093,8230))
$copyLabel   = U(@(32,40,1082,1086,1087,1080,1103,32))

# --- New source files exist ---
Check (Test-Path -LiteralPath $svcPath) 'backup.serviceFile.exists'
Check (Test-Path -LiteralPath $mwPath) 'backup.windowFile.exists'

# --- Services.Backup.cs ---
if (Test-Path -LiteralPath $svcPath) {
  $svc = ReadText $svcPath
  Check ($svc.Contains('ZipArchive')) 'backup.service.zipArchive'
  Check ($svc.Contains('manifest.json')) 'backup.service.manifestFile'
  Check ($svc.Contains('ExportBackup')) 'backup.service.exportMethod'
  Check ($svc.Contains('ImportBackup')) 'backup.service.importMethod'
  foreach ($f in @('version','created','presets','windows','events','hotkeys','settings')) {
    Check ($svc.Contains($f)) ('backup.service.manifestField.' + $f)
  }
  Check ($svc.Contains('existing wins')) 'backup.service.existingWins'
  Check ($svc.Contains($copyLabel)) 'backup.service.copySuffix'
  Check ($svc.Contains('BackupExisting') -or $svc.Contains('CreateBackup')) 'backup.service.backupBeforeApply'
  Check (-not $svc.Contains('File.Delete(')) 'backup.service.noFileDelete'
  Check (-not $svc.Contains('Directory.Delete(')) 'backup.service.noDirectoryDelete'
  Check ($svc.Contains('catch')) 'backup.service.catch'
  Check ($svc.Contains('Log.Write')) 'backup.service.logWrite'
  Check ($svc.Contains('JavaScriptSerializer')) 'backup.service.javaScriptSerializer'
  Check (-not $svc.Contains('"app.voice.json"')) 'backup.service.noVoiceFile'
}

# --- MainWindow.Backup.cs ---
if (Test-Path -LiteralPath $mwPath) {
  $mw = ReadText $mwPath
  Check ($mw.Contains('public partial class MainWindow : Window')) 'backup.window.partialClass'
  Check ($mw.Contains('BtnBackupExport_Click')) 'backup.window.exportHandler'
  Check ($mw.Contains('BtnBackupImport_Click')) 'backup.window.importHandler'
  Check ($mw.Contains('SaveFileDialog')) 'backup.window.saveDialog'
  Check ($mw.Contains('OpenFileDialog')) 'backup.window.openDialog'
  Check ($mw.Contains('BackupService.ExportBackup')) 'backup.window.exportCall'
  Check ($mw.Contains('BackupService.ImportBackup')) 'backup.window.importCall'
  Check ($mw.Contains('MessageBox.Show')) 'backup.window.messageBox'
  Check ($mw.Contains('Log.Write')) 'backup.window.logWrite'
  Check ($mw.Contains('SetStatus')) 'backup.window.status'
  Check ($mw.Contains('.zip')) 'backup.window.zipFilter'
}

# --- csproj registration ---
$proj = ReadText $projPath
Check ($proj.Contains('<Compile Include="Services.Backup.cs" />')) 'backup.csproj.serviceCompile'
Check ($proj.Contains('<Compile Include="MainWindow.Backup.cs" />')) 'backup.csproj.windowCompile'

# --- MainWindow.xaml buttons ---
$xaml = ReadText $xamlPath
Check ($xaml.Contains('x:Name="BtnBackupExport"')) 'backup.xaml.exportName'
Check ($xaml.Contains('x:Name="BtnBackupImport"')) 'backup.xaml.importName'
Check ($xaml.Contains('Content="' + $exportLabel + '"')) 'backup.xaml.exportLabel'
Check ($xaml.Contains('Content="' + $importLabel + '"')) 'backup.xaml.importLabel'
Check ($xaml.Contains('Click="BtnBackupExport_Click"')) 'backup.xaml.exportClick'
Check ($xaml.Contains('Click="BtnBackupImport_Click"')) 'backup.xaml.importClick'

# --- EN localization keys for the two new labels ---
$settings = ReadText $settingsPath
Check ($settings.Contains('En["' + $exportLabel + '"]')) 'backup.loc.enExportLabel'
Check ($settings.Contains('En["' + $importLabel + '"]')) 'backup.loc.enImportLabel'

# --- verify_triggers_dispatch.ps1: exactly two new Compile names, in csproj order ---
$dispatch = ReadText $dispatchPath
Check ($dispatch.Contains("'Services.Backup.cs'")) 'backup.dispatch.hasService'
Check ($dispatch.Contains("'MainWindow.Backup.cs'")) 'backup.dispatch.hasWindow'
Check (([regex]::Matches($dispatch, '\.Backup\.cs')).Count -eq 2) 'backup.dispatch.exactlyTwo'
$iDispatchM = $dispatch.IndexOf("'MainWindow.Backup.cs'")
$iDispatchS = $dispatch.IndexOf("'Services.Backup.cs'")
$iProjM = $proj.IndexOf('MainWindow.Backup.cs')
$iProjS = $proj.IndexOf('Services.Backup.cs')
Check ($iDispatchM -gt 0 -and $iDispatchS -gt 0 -and $iDispatchM -lt $iDispatchS) 'backup.dispatch.order'
Check ($iProjM -gt 0 -and $iProjS -gt 0 -and $iProjM -lt $iProjS) 'backup.csproj.order'

# --- Aggregator registration right after verify_version_source.ps1 ---
$agg = ReadText $aggPath
Check ($agg.Contains("'verify_backup_package.ps1'")) 'backup.aggregator.registered'
Check ($agg.IndexOf("'verify_backup_package.ps1'") -gt $agg.IndexOf("'verify_version_source.ps1'")) 'backup.aggregator.afterVersion'

Finalize
