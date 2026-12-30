$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Continue'
$proj = Join-Path $repo 'Desktop Schematics\MonitorPresets.csproj'
$fw = [System.Runtime.InteropServices.RuntimeEnvironment]::GetRuntimeDirectory().TrimEnd('\')
$msbuild = Join-Path $fw 'MSBuild.exe'
& $msbuild $proj /p:Configuration=Debug /p:Platform=AnyCPU /v:minimal /nologo
Write-Output ('MSBUILD_EXIT=' + $LASTEXITCODE)
