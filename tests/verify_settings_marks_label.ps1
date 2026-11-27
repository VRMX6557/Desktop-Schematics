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
$xaml=ReadText (Join-Path $root 'MainWindow.xaml')
$st=ReadText (Join-Path $root 'Settings.cs')

# Russian label and "Marks" with the third window mark.
$sLabels=U @(0x041C,0x0435,0x0442,0x043A,0x0438)  # Russian label
$sOldRu=$sLabels + (U @(0x20,0x25A3,0x2F,0x25C6))
$sNewRu=$sLabels + (U @(0x20,0x25A3,0x2F,0x25A4,0x2F,0x25C6,0x2F,0x25E7))
$sNewEn=(U @(0x4D,0x61,0x72,0x6B,0x73,0x20)) + (U @(0x25A3,0x2F,0x25A4,0x2F,0x25C6,0x2F,0x25E7))

Check ($xaml.Contains('Content="' + $sNewRu + '"')) 'marks.xamlLabel'
Check (-not $xaml.Contains('Content="' + $sOldRu + '"')) 'marks.xamlNoOld'
Check ($st.Contains('{ "' + $sNewRu + '", "' + $sNewEn + '" }')) 'marks.locKey'
Check (-not $st.Contains('{ "' + $sOldRu + '"')) 'marks.locNoOld'
Check ($st.Contains((U @(0x043C,0x0435,0x0442,0x043A,0x0438,0x20)) + (U @(0x25A3,0x2F,0x25A4,0x2F,0x25C6,0x2F,0x25E7)))) 'marks.comment'

Write-Output ("RESULT=" + $(if ($script:fail -eq 0) { 'PASS' } else { 'FAIL' }))
Write-Output ("FAIL=" + $script:fail)
Finalize
