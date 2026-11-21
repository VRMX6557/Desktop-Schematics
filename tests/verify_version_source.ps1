$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference='Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$root=$repo
$verFile=Join-Path $root 'build\version.txt'
$setScript=Join-Path $root 'build\set_version.ps1'
$asm=ReadText (Join-Path $root 'Desktop Schematics\AssemblyInfo.cs')
$main=Src 'MainWindow'
$kv=@{}
if (Test-Path -LiteralPath $verFile) {
  foreach ($line in (Get-Content -LiteralPath $verFile)) {
    if ($line -match '^([A-Z_]+)=(.*)$') { $kv[$Matches[1]]=$Matches[2] }
  }
}
Check (Test-Path -LiteralPath $verFile) 'version.file_exists'
Check (Test-Path -LiteralPath $setScript) 'version.script_exists'
Check ($kv.ContainsKey('VERSION')) 'version.key.VERSION'
Check ($kv.ContainsKey('SUFFIX')) 'version.key.SUFFIX'
Check ($kv.ContainsKey('DATE')) 'version.key.DATE'
Check ($kv.ContainsKey('ASSEMBLY')) 'version.key.ASSEMBLY'
if ($kv.ContainsKey('ASSEMBLY')) {
  Check ($asm.Contains('AssemblyVersion("'+$kv['ASSEMBLY']+'")')) 'version.asm.version'
  Check ($asm.Contains('AssemblyFileVersion("'+$kv['ASSEMBLY']+'")')) 'version.asm.file'
}
if ($kv.ContainsKey('VERSION') -and $kv.ContainsKey('SUFFIX')) {
  $info=$kv['VERSION']+' '+$kv['SUFFIX']
  Check ($asm.Contains('AssemblyInformationalVersion("'+$info+'")')) 'version.asm.info'
}
if ($kv.ContainsKey('DATE')) {
  Check ($main.Contains('const string BuildDate = "'+$kv['DATE']+'";')) 'version.buildDate'
}
if (Test-Path -LiteralPath $setScript) {
  $script=ReadText $setScript
  Check ($script.Contains('VERSION')) 'version.script.version'
  Check ($script.Contains('ASSEMBLY')) 'version.script.assembly'
  Check ($script.Contains('AssemblyInformationalVersion')) 'version.script.info'
  Check ($script.Contains('BuildDate')) 'version.script.date'
  $bytes=[System.IO.File]::ReadAllBytes($setScript)
  Check ((($bytes | Where-Object { $_ -gt 127 }) | Measure-Object).Count -eq 0) 'version.script.ascii'
}
Finalize
