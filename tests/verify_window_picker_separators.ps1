$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$script:fail = 0
function Check([bool]$ok, [string]$name) {
  if ($ok) { Write-Output ("PASS " + $name) } else { Write-Output ("FAIL " + $name); $script:fail++ }
}
$xaml = [System.IO.File]::ReadAllText((Join-Path $repo 'Desktop Schematics\WindowPickerDialog.xaml'), [System.Text.Encoding]::UTF8)

$headerMatch = [regex]::Match($xaml, '<Grid Grid\.Row="2"[\s\S]*?</Grid>')
$header = if ($headerMatch.Success) { $headerMatch.Value } else { '' }
$overlayMatch = [regex]::Match($xaml, '<Grid IsHitTestVisible="False"[\s\S]*?</Grid>')
$overlay = if ($overlayMatch.Success) { $overlayMatch.Value } else { '' }

Check (([regex]::Matches($header, '<Border ')).Count -ge 2) 'sep.header.borders'
Check ($header.Contains('BorderCol')) 'sep.header.color'
Check ($overlayMatch.Success) 'sep.overlay.present'
Check ($overlay.Contains('IsHitTestVisible="False"')) 'sep.overlay.hitTestFalse'
Check ($overlay.Contains('ProcCheck') -and $overlay.Contains('ProcCol') -and $overlay.Contains('TitleCol') -and $overlay.Contains('MonCol')) 'sep.overlay.columns'
Check (([regex]::Matches($overlay, '<Border ')).Count -ge 2) 'sep.overlay.borders'
Check ($overlay.Contains('Margin="0,0,17,0"')) 'sep.overlay.scrollbarMargin'
Check ($xaml.Contains('WindowList_SelectionChanged') -and $xaml.Contains('RowCheck_Click')) 'sep.listbox.handlers'

Write-Output ('SEPARATORS_FAIL=' + $script:fail)
exit $script:fail
