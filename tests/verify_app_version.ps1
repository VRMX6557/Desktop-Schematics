$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference='Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$script:fail=0
function Check([bool]$ok,[string]$name) {
  if ($ok) { Write-Output ("PASS " + $name) } else { Write-Output ("FAIL " + $name); $script:fail++ }
}
function ReadText([string]$p) { return [System.IO.File]::ReadAllText($p, [System.Text.Encoding]::UTF8) }
function U([int[]]$codes) {
  $sb = New-Object System.Text.StringBuilder
  foreach ($c in $codes) { [void]$sb.Append([char]$c) }
  return $sb.ToString()
}
$root=(Join-Path $repo 'Desktop Schematics')
$ai=Join-Path $root 'AssemblyInfo.cs'
$mw=((Get-ChildItem -LiteralPath (Join-Path $repo 'Desktop Schematics') -Filter 'MainWindow*.cs' | Sort-Object Name | ForEach-Object { [System.IO.File]::ReadAllText($_.FullName, [System.Text.Encoding]::UTF8) }) -join "`n")
$csproj=ReadText (Join-Path $root 'MonitorPresets.csproj')
$about=ReadText (Join-Path $root 'AboutDialog.xaml.cs')
$st=ReadText (Join-Path $root 'Settings.cs')
$sVersion=U @(0x0412,0x0435,0x0440,0x0441,0x0438,0x044F)
$sDate=U @(0x0414,0x0430,0x0442,0x0430,0x20,0x0441,0x0431,0x43E,0x440,0x43A,0x438)

Check (Test-Path -LiteralPath $ai) 'version.assemblyInfo'
if (Test-Path -LiteralPath $ai) {
  $a=ReadText $ai
  Check ($a.Contains('AssemblyVersion("0.3.0.0")')) 'version.numericAttribute'
  Check ($a.Contains('AssemblyFileVersion("0.3.0.0")')) 'version.fileAttribute'
  Check ($a.Contains('AssemblyInformationalVersion("0.3.0.0b")')) 'version.infoAttribute'
}
Check ($csproj.Contains('Compile Include="AssemblyInfo.cs"')) 'version.csprojCompile'

Check ($mw.Contains('static string AppVersion()')) 'version.method'
Check ($mw -match 'Title\s*=\s*"Desktop Schematics[^"]*"\s*\+\s*AppVersion\(\)') 'version.titleUses'
Check ($mw.Contains('Title = "Desktop Schematics v" + AppVersion() + DemoMode.TitleSuffix;')) 'version.titleFormat'
Check ($about.Contains('Loc.T("' + $sVersion + '") + ": " + _version')) 'version.aboutUses'
Check ($mw.Contains('const string BuildDate = "22.12.2026"')) 'version.buildDate'
Check ($about.Contains('Loc.T("' + $sDate + '") + ": " + buildDate')) 'version.aboutDate'
Check ($st.Contains('{ "' + $sDate + '", "Build date" }')) 'version.dateLocKept'
Check ($st.Contains('{ "' + $sVersion + '", "Version" }')) 'version.locKept'

Write-Output ("RESULT=" + $(if ($script:fail -eq 0) { 'PASS' } else { 'FAIL' }))
Write-Output ("FAIL=" + $script:fail)
Finalize
