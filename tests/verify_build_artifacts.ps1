$ErrorActionPreference = 'Stop'
# Task A / Review Focus: fresh binaries. This is a POST-BUILD gate.
# It is expected to FAIL until the coordinator rebuilds the exe and the setup.
# Pure ASCII.
$repo = Split-Path -Parent $PSScriptRoot
$fail = 0
function Check([bool]$ok, [string]$name) {
  if ($ok) { Write-Output ('PASS ' + $name) }
  else { Write-Output ('FAIL ' + $name); $script:fail++ }
}

$kv = @{}
foreach ($line in (Get-Content -LiteralPath (Join-Path $repo 'build\version.txt'))) {
  if ($line -match '^([A-Z_]+)=(.*)$') { $kv[$Matches[1]] = $Matches[2] }
}
foreach ($k in @('VERSION','SUFFIX','DATE','ASSEMBLY')) { Check ($kv.ContainsKey($k)) ('version.key.' + $k) }

$rootExe = Join-Path $repo 'Desktop Schematics.exe'
$binExe = Join-Path $repo 'Desktop Schematics\bin\Desktop Schematics.exe'
Check (Test-Path -LiteralPath $rootExe) 'artifact.rootExe'
Check (Test-Path -LiteralPath $binExe) 'artifact.binExe'
if ((Test-Path -LiteralPath $rootExe) -and (Test-Path -LiteralPath $binExe)) {
  $h1 = (Get-FileHash -LiteralPath $rootExe -Algorithm SHA256).Hash
  $h2 = (Get-FileHash -LiteralPath $binExe -Algorithm SHA256).Hash
  Write-Output ('ROOT_SHA256=' + $h1)
  Write-Output ('BIN_SHA256=' + $h2)
  Check ($h1 -eq $h2) 'artifact.hashMatch'
} else {
  Write-Output 'ROOT_SHA256=MISSING'
  Write-Output 'BIN_SHA256=MISSING'
  Check $false 'artifact.hashMatch'
}

if ($kv.ContainsKey('VERSION') -and $kv.ContainsKey('SUFFIX') -and (Test-Path -LiteralPath $rootExe)) {
  $vi = (Get-Item -LiteralPath $rootExe).VersionInfo
  $wantInfo = $kv['VERSION'] + ' ' + $kv['SUFFIX']
  Write-Output ('EXE_PRODUCT=' + $vi.ProductVersion)
  Write-Output ('WANT_PRODUCT=' + $wantInfo)
  Check ($vi.ProductVersion -eq $wantInfo) 'artifact.productVersion'
  if ($kv.ContainsKey('ASSEMBLY')) {
    Write-Output ('EXE_FILE=' + $vi.FileVersion)
    Write-Output ('WANT_FILE=' + $kv['ASSEMBLY'])
    Check ($vi.FileVersion -eq $kv['ASSEMBLY']) 'artifact.fileVersion'
  }
}

$asm = [System.IO.File]::ReadAllText((Join-Path $repo 'Desktop Schematics\AssemblyInfo.cs'))
if ($kv.ContainsKey('ASSEMBLY')) {
  Check ($asm.Contains('AssemblyVersion("' + $kv['ASSEMBLY'] + '")')) 'artifact.asmVersion'
  Check ($asm.Contains('AssemblyFileVersion("' + $kv['ASSEMBLY'] + '")')) 'artifact.asmFile'
}
if ($kv.ContainsKey('VERSION') -and $kv.ContainsKey('SUFFIX')) {
  $info = $kv['VERSION'] + ' ' + $kv['SUFFIX']
  Check ($asm.Contains('AssemblyInformationalVersion("' + $info + '")')) 'artifact.asmInfo'
}

if ($kv.ContainsKey('VERSION') -and $kv.ContainsKey('SUFFIX')) {
  $name = 'desktopschematics_' + $kv['VERSION'] + '-' + $kv['SUFFIX'] + '_setup.exe'
  $setup = Join-Path $repo ('installer\Output\' + $name)
  Write-Output ('SETUP_NAME=' + $name)
  Check (Test-Path -LiteralPath $setup) 'artifact.setupExists'
}

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
Write-Output ('FAIL=' + $fail)
exit $(if ($fail -eq 0) { 0 } else { 1 })
