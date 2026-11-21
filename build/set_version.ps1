$ErrorActionPreference = 'Stop'
# Single source of truth: build\version.txt. ASCII only, English output.
$root = Split-Path -Parent $PSScriptRoot
$versionFile = Join-Path $PSScriptRoot 'version.txt'

$kv = @{}
foreach ($line in (Get-Content -LiteralPath $versionFile)) {
  if ($line -match '^([A-Z_]+)=(.*)$') { $kv[$Matches[1]] = $Matches[2] }
}
foreach ($key in @('VERSION', 'SUFFIX', 'DATE', 'ASSEMBLY')) {
  if (-not $kv.ContainsKey($key)) {
    Write-Output ('MISSING_KEY=' + $key)
    exit 1
  }
}

$enc = New-Object System.Text.UTF8Encoding($false)
function Patch([string]$path, [string]$pattern, [string]$replacement) {
  $text = [System.IO.File]::ReadAllText($path, [System.Text.Encoding]::UTF8)
  if (-not [System.Text.RegularExpressions.Regex]::IsMatch($text, $pattern)) {
    Write-Output ('NO_MATCH=' + $path + ' PATTERN=' + $pattern)
    exit 1
  }
  $out = [System.Text.RegularExpressions.Regex]::Replace($text, $pattern, $replacement)
  [System.IO.File]::WriteAllText($path, $out, $enc)
}

$asm = Join-Path $root 'Desktop Schematics\AssemblyInfo.cs'
Patch $asm 'AssemblyVersion\("[^"]+"\)' ('AssemblyVersion("' + $kv['ASSEMBLY'] + '")')
Patch $asm 'AssemblyFileVersion\("[^"]+"\)' ('AssemblyFileVersion("' + $kv['ASSEMBLY'] + '")')
Patch $asm 'AssemblyInformationalVersion\("[^"]+"\)' ('AssemblyInformationalVersion("' + $kv['VERSION'] + ' ' + $kv['SUFFIX'] + '")')

$main = Join-Path $root 'Desktop Schematics\MainWindow.xaml.cs'
Patch $main 'BuildDate = "[^"]+"' ('BuildDate = "' + $kv['DATE'] + '"')

Write-Output ('VERSION=' + $kv['VERSION'] + ' ' + $kv['SUFFIX'])
Write-Output ('ASSEMBLY=' + $kv['ASSEMBLY'])
Write-Output ('BUILD_DATE=' + $kv['DATE'])
Write-Output 'PATCHED=3+1'
