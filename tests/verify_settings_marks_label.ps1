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

# Russian label is plain text; four vector icons are rendered by name.
$sLabels=U @(0x041C,0x0435,0x0442,0x043A,0x0438)  # Russian label
$sMarksEn=U @(0x4D,0x61,0x72,0x6B,0x73)  # Marks
$sComment=U @(0x043C,0x0435,0x0442,0x043A,0x0438,0x20,0x0432,0x0438,0x043D,0x0442,0x0435,0x0440,0x0444,0x0435,0x0439,0x0441,0x0435)

Check ($xaml.Contains('Text="' + $sLabels + '"') -and $xaml.Contains('x:Name="MarksProfile"') -and $xaml.Contains('x:Name="MarksScheme"') -and $xaml.Contains('x:Name="MarksIcon"') -and $xaml.Contains('x:Name="MarksWindow"')) 'marks.xamlLabel'
Check (-not $xaml.Contains('&#x25A3;') -and -not $xaml.Contains('&#x25E7;')) 'marks.xamlNoOld'
Check ($st.Contains('{ "' + $sLabels + '", "' + $sMarksEn + '" }')) 'marks.locKey'
Check (-not $st.Contains('{ "' + $sLabels + ' 0x25A3')) 'marks.locNoOld'
Check ($st.Contains('// ' + $sLabels)) 'marks.comment'

Write-Output ("RESULT=" + $(if ($script:fail -eq 0) { 'PASS' } else { 'FAIL' }))
Write-Output ("FAIL=" + $script:fail)
Finalize
