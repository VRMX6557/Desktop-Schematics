$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
$root = $repo
$iss = Join-Path $root 'installer\DesktopSchematics.iss'
$exe = Join-Path $root 'Desktop Schematics.exe'
$pv = (Get-Item -LiteralPath $exe).VersionInfo.ProductVersion
if ([string]::IsNullOrWhiteSpace($pv)) { $pv = '0.0.1 Beta' }
$suffix = ($pv.Trim() -replace '\s+','-').ToLowerInvariant()
$setup = Join-Path $root ('installer\Output\desktopschematics_' + $suffix + '_setup.exe')

$candidates = @(
  (Join-Path $env:ProgramFiles 'Inno Setup 6\ISCC.exe'),
  (Join-Path ${env:ProgramFiles(x86)} 'Inno Setup 6\ISCC.exe'),
  (Join-Path $env:LOCALAPPDATA 'Programs\Inno Setup 6\ISCC.exe')
)
$iscc = $null
foreach ($c in $candidates) { if (-not [string]::IsNullOrWhiteSpace($c) -and (Test-Path -LiteralPath $c)) { $iscc = $c; break } }
if (-not $iscc) {
  $cmd = Get-Command ISCC.exe -ErrorAction SilentlyContinue
  if ($null -ne $cmd) { $iscc = $cmd.Source }
}
if (-not $iscc) { Write-Output 'ISCC_NOT_FOUND'; exit 1 }

$version = (Get-Item -LiteralPath $exe).VersionInfo.FileVersion
if ([string]::IsNullOrWhiteSpace($version)) { $version = '0.0.1.0' }

& $iscc "/dAppVersion=$version" "/dSetupSuffix=$suffix" $iss
$code = $LASTEXITCODE
Write-Output ("SETUP_EXIT=" + $code)
if ($code -ne 0) { exit $code }

if (-not (Test-Path -LiteralPath $setup)) {
  Write-Output 'SETUP_NOT_FOUND'
  exit 1
}
$outDir = Split-Path -Parent $setup
foreach ($old in (Get-ChildItem -LiteralPath $outDir -Filter 'desktopschematics*_setup.exe')) {
  if ($old.FullName -ne $setup) { [System.IO.File]::Delete($old.FullName) }
}
$fi = Get-Item -LiteralPath $setup
$hash = (Get-FileHash -LiteralPath $setup -Algorithm SHA256).Hash
Write-Output ("SETUP_NAME=" + $fi.Name)
Write-Output ("SETUP_PATH=" + $fi.FullName)
Write-Output ("SETUP_BYTES=" + $fi.Length)
Write-Output ("SETUP_SHA256=" + $hash)
