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
$xamlCode=ReadText (Join-Path $root 'MainWindow.xaml.cs')
$settingsCode=ReadText (Join-Path $root 'MainWindow.Settings.cs')

# Marks are now always shown: no checkbox and no legend in the settings UI.
Check (-not $xaml.Contains('x:Name="SettingsMarks"')) 'marks.noToggle'
Check (-not $xaml.Contains('x:Name="MarksProfile"') -and -not $xaml.Contains('x:Name="MarksScheme"') -and -not $xaml.Contains('x:Name="MarksIcon"') -and -not $xaml.Contains('x:Name="MarksWindow"')) 'marks.noLegend'
Check (-not $xaml.Contains('&#x25A3;') -and -not $xaml.Contains('&#x25E7;')) 'marks.xamlNoOld'

# Typed marks stay in the data model and the status line.
Check ($st.Contains('public static MarkedName ProfileName') -and $st.Contains('public static MarkedName SchemeName') -and $st.Contains('public static MarkedName IconName') -and $st.Contains('public static MarkedName WindowName')) 'marks.modelKept'
Check ($xaml.Contains('x:Name="StatusMark"') -and $xamlCode.Contains('StatusMark.Visibility')) 'marks.statusKept'

# Legacy "marks" setting is still read safely for compatibility but never disables marks.
Check ($settingsCode.Contains('marks') -and -not $settingsCode.Contains('SettingsMarks_Changed')) 'marks.legacyReadSafe'
$sLabels=U @(0x041C,0x0435,0x0442,0x043A,0x0438)
Check (-not $st.Contains('{ "' + $sLabels + ' 0x25A3')) 'marks.locNoOld'

Write-Output ("RESULT=" + $(if ($script:fail -eq 0) { 'PASS' } else { 'FAIL' }))
Write-Output ("FAIL=" + $script:fail)
Finalize
