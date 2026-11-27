$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference='Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$script:fail=0
function Check([bool]$ok,[string]$name) {
  if ($ok) { Write-Output ("PASS " + $name) } else { Write-Output ("FAIL " + $name); $script:fail++ }
}
function ReadText([string]$p) { return [System.IO.File]::ReadAllText($p, [System.Text.Encoding]::UTF8) }
$root=$repo
$dir=Join-Path $root 'installer'
$iss=Join-Path $dir 'DesktopSchematics.iss'
$exe=Join-Path $root 'Desktop Schematics.exe'
$pv=(Get-Item -LiteralPath $exe).VersionInfo.ProductVersion
if ([string]::IsNullOrWhiteSpace($pv)) { $pv='0.0.1 Beta' }
$suffix=($pv.Trim() -replace '\s+','-').ToLowerInvariant()
$setup=Join-Path $dir ('Output\DS_' + $suffix + '_setup.exe')
$oldSetup=Join-Path $dir 'Output\DS_setup.exe'
$buildScript=(Join-Path $repo 'build\build_installer.ps1')
$src=''
$build=''
if (Test-Path -LiteralPath $iss) { $src=ReadText $iss }
if (Test-Path -LiteralPath $buildScript) { $build=ReadText $buildScript }

Check (Test-Path -LiteralPath $dir) 'installer.dir'
Check (Test-Path -LiteralPath $iss) 'installer.iss'
Check ($src.Contains('AppId={{1D614753-6910-474A-A19B-8925BE77B3C4}')) 'installer.appId'
Check ($src.Contains('AppVersion={#AppVersion}')) 'installer.versionDefine'
Check ($src.Contains('OutputBaseFilename=DS_{#SetupSuffix}_setup')) 'installer.suffixDefine'
Check ($build.Contains('/dSetupSuffix=')) 'installer.buildPassesSuffix'
Check ($build.Contains('ProductVersion') -and $build.Contains('ToLowerInvariant')) 'installer.buildComputesSuffix'
Check ($src.Contains('DefaultDirName={localappdata}\Desktop Schematics')) 'installer.defaultDir'
Check ($src.Contains('DisableDirPage=no')) 'installer.dirPage'
Check ($src.Contains('PrivilegesRequired=lowest')) 'installer.privileges'
Check ($src.Contains('SetupIconFile=Desktop Schematics\appicon.ico')) 'installer.setupIcon'
Check ($src.Contains('uninsneveruninstall')) 'installer.configFlags'
Check ($src.Contains('#ifndef AppVersion') -and $src.Contains('#define AppVersion 0.0.16.23')) 'installer.versionDefault'
Check ($src.Contains('#ifndef SetupSuffix') -and $src.Contains('#define SetupSuffix 0.0.16.23b')) 'installer.suffixDefault'
Check ($src.Contains('Source: "installer\templates\monitors.template.cfg"; DestDir: "{app}"; DestName: "monitors.cfg"')) 'installer.monitorsTemplate'
Check ($src.Contains('Source: "installer\templates\DesktopOK.template.ini"; DestDir: "{app}"; DestName: "DesktopOK.ini"')) 'installer.desktopOkTemplate'
Check ($src.Contains('Source: "installer\templates\MultiMonitorTool.template.cfg"; DestDir: "{app}"; DestName: "MultiMonitorTool.cfg"')) 'installer.mmtTemplate'
$uiTemplate = ReadText (Join-Path $dir 'templates\app.ui.settings.template.json')
Check ($uiTemplate.Contains('"background":"true"')) 'installer.backgroundSetting'

$bad=$false
foreach ($line in ($src -split "`r?`n")) {
  if ($line -match '^\s*Source:') {
    if ($line -match 'userdata\\') { $bad=$true }
  }
}
Check (-not $bad) 'installer.noUserData'

Check ($src.Contains('{app}\userdata\schemes') -and $src.Contains('{app}\userdata\screenshots') -and $src.Contains('{app}\userdata\icons_data\icons') -and $src.Contains('{app}\userdata\icons_data\icons_screenshots') -and $src.Contains('{app}\userdata\windows_data\windows') -and $src.Contains('{app}\userdata\windows_data\windows_screenshots')) 'installer.emptyDirs'
Check ($src.Contains('desktopicon') -and $src.Contains('unchecked')) 'installer.tasksUnchecked'
Check ($src.Contains('RegDeleteValue') -and $src.Contains('MonitorPresetsApp')) 'installer.uninstallRegistry'
Check (-not $src.Contains('RegWrite')) 'installer.noRegistryWrite'
Check ($src.Contains('NextButtonClick') -and $src.Contains('wpSelectDir') -and $src.Contains('PROGRAM FILES')) 'installer.pathGuard'
Check (Test-Path -LiteralPath $setup) 'installer.setupExe'
Check (-not (Test-Path -LiteralPath $oldSetup)) 'installer.noOldSetupName'
Write-Output ("SETUP_NAME=DS_" + $suffix + "_setup.exe")
Check ($suffix -eq '0.0.16.23b') 'installer.suffixFormat'

Write-Output ("RESULT=" + $(if ($script:fail -eq 0) { 'PASS' } else { 'FAIL' }))
Write-Output ("FAIL=" + $script:fail)
Finalize
