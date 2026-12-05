$ErrorActionPreference = 'Stop'
$repo = Split-Path -Parent $PSScriptRoot
$root = $repo
$exe = Join-Path $root 'Desktop Schematics.exe'
$pv = (Get-Item -LiteralPath $exe).VersionInfo.ProductVersion
if ([string]::IsNullOrWhiteSpace($pv)) { $pv = '0.0.1 Beta' }
$suffix = ($pv.Trim() -replace '\s+','-').ToLowerInvariant()
$setup = Join-Path $root ('installer\Output\DS_' + $suffix + '_setup.exe')
$test = Join-Path $env:TEMP ('ds_installer_test_' + [guid]::NewGuid().ToString('N'))
$files = @(
  'Desktop Schematics.exe', 'MultiMonitorTool.exe', 'DesktopOK.exe',
  'DesktopOK.ini', 'MultiMonitorTool.cfg', 'monitors.cfg',
  'app.settings.json', 'app.events.json', 'app.ui.settings.json',
  'presets.settings.json', 'icon2.png'
)
$dirs = @('userdata\schemes', 'userdata\screenshots', 'userdata\icons_data\icons', 'userdata\icons_data\icons_screenshots', 'userdata\windows_data\windows', 'userdata\windows_data\windows_screenshots', 'hotkeys', 'events')
$script:fail = 0
function Check([bool]$ok, [string]$name) {
  if ($ok) { Write-Output ("PASS " + $name) } else { Write-Output ("FAIL " + $name); $script:fail++ }
}

$argsLine = '/VERYSILENT /NOICONS /DIR="' + $test + '"'
Start-Process -FilePath $setup -ArgumentList $argsLine -Wait
$all = $true
foreach ($f in $files) { if (-not (Test-Path -LiteralPath (Join-Path $test $f))) { $all = $false } }
Check $all 'install.files'
$empty = $true
foreach ($d in $dirs) {
  $p = Join-Path $test $d
  if (-not (Test-Path -LiteralPath $p)) { $empty = $false; continue }
  if ((Get-ChildItem -LiteralPath $p -Force | Measure-Object).Count -ne 0) { $empty = $false }
}
Check $empty 'install.emptyDirs'
$scenarioEmpty = $true
foreach ($d in @('hotkeys', 'events')) {
  $p = Join-Path $test $d
  if (-not (Test-Path -LiteralPath $p)) { $scenarioEmpty = $false; continue }
  if ((Get-ChildItem -LiteralPath $p -Force | Measure-Object).Count -ne 0) { $scenarioEmpty = $false }
}
Check $scenarioEmpty 'install.emptyScenarioDirs'
Check (-not (Test-Path -LiteralPath (Join-Path $test 'app.windows.json'))) 'install.noWindowsData'

$marker = Join-Path $test 'userdata\schemes\user.txt'
[System.IO.File]::WriteAllText($marker, 'user')
$cfg = Join-Path $test 'app.ui.settings.json'
$cfgHash = (Get-FileHash -LiteralPath $cfg -Algorithm SHA256).Hash

Start-Process -FilePath $setup -ArgumentList $argsLine -Wait
Check (Test-Path -LiteralPath $marker) 'reinstall.userFileKept'
Check ((Get-FileHash -LiteralPath $cfg -Algorithm SHA256).Hash -eq $cfgHash) 'reinstall.configKept'

$key = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Run'
Set-ItemProperty -Path $key -Name 'MonitorPresetsApp' -Value ((Join-Path $test 'Desktop Schematics.exe')) -Force
$unins = Join-Path $test 'unins000.exe'
Check (Test-Path -LiteralPath $unins) 'uninstall.found'
Start-Process -FilePath $unins -ArgumentList '/VERYSILENT' -Wait
$reg = Get-ItemProperty -Path $key -Name 'MonitorPresetsApp' -ErrorAction SilentlyContinue
Check ($null -eq $reg) 'uninstall.registryRemoved'
Check (Test-Path -LiteralPath $marker) 'uninstall.userFileKept'

[System.IO.Directory]::Delete($test, $true)
Write-Output ('TEST_DIR=' + $test)
Write-Output ("RESULT=" + $(if ($script:fail -eq 0) { 'PASS' } else { 'FAIL' }))
Write-Output ("FAIL=" + $script:fail)
exit $script:fail
