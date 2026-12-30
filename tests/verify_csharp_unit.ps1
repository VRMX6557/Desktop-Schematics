# Builds and runs the C# smoke tests against the shipped executable. ASCII only.
$ErrorActionPreference = 'Continue'
$fail = 0
$root = Split-Path -Parent $PSScriptRoot
$exe = Join-Path $root 'Desktop Schematics\bin\Desktop Schematics.exe'
if (-not (Test-Path -LiteralPath $exe)) {
  Write-Output ('FAIL csharp.mainExeMissing ' + $exe)
  Write-Output 'HARNESS_FAIL=1'
  exit 1
}
$fw = [System.Runtime.InteropServices.RuntimeEnvironment]::GetRuntimeDirectory().TrimEnd('\')
$msbuild = Join-Path $fw 'MSBuild.exe'
$proj = Join-Path $root 'tests\UnitTests\PresetLogic.Tests.csproj'
$build = & $msbuild $proj /p:Configuration=Debug /p:Platform=AnyCPU /v:minimal /nologo 2>&1
$build | ForEach-Object { Write-Output $_ }
if ($LASTEXITCODE -ne 0) {
  Write-Output ('FAIL csharp.build ' + $LASTEXITCODE)
  Write-Output 'HARNESS_FAIL=1'
  exit 1
}
$testExe = Join-Path $root 'tests\UnitTests\bin\PresetLogic.Tests.exe'
$out = & $testExe 2>&1
$out | ForEach-Object { Write-Output $_ }
$code = $LASTEXITCODE
if ($code -ne 0) { $fail++ }
Write-Output ('EXIT=' + $code)
Write-Output ('HARNESS_FAIL=' + $fail)
exit $fail
