$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
# Visual wording only; no GUI, no mockup checks, no layout logic changes. Pure ASCII + U().
$root = Join-Path $repo 'Desktop Schematics'
$fail = 0
function Check([bool]$ok, [string]$name) {
    if ($ok) { Write-Output ('PASS ' + $name) }
    else { Write-Output ('FAIL ' + $name); $script:fail++ }
}
function ReadText([string]$name) {
    $p = Join-Path $root $name
    if (Test-Path -LiteralPath $p) { return (Get-Content -LiteralPath $p -Raw -Encoding UTF8) }
    return ''
}

$xaml = ReadText 'WindowPickerDialog.xaml'
$code = ReadText 'WindowPickerDialog.xaml.cs'
$settings = ReadText 'Settings.cs'
$aggPath = Join-Path $repo 'tests\run_verify_all.ps1'
$agg = if (Test-Path -LiteralPath $aggPath) { (Get-Content -LiteralPath $aggPath -Raw -Encoding UTF8) } else { '' }

# Russian via U()
$oldPathLabel = U @(0x041F,0x0443,0x0442,0x044C,0x0020,0x043A,0x0020,0x043F,0x0440,0x043E,0x0433,0x0440,0x0430,0x043C,0x043C,0x0435,0x002F,0x0441,0x0446,0x0435,0x043D,0x0430,0x0440,0x0438,0x044E,0x0020,0x0028,0x002E,0x0065,0x0078,0x0065,0x002F,0x002E,0x0062,0x0061,0x0074,0x002F,0x002E,0x0063,0x006D,0x0064,0x002F,0x002E,0x0070,0x0073,0x0031,0x0029)
$newPathLabel = U @(0x041F,0x0443,0x0442,0x044C,0x0020,0x043A,0x0020,0x0444,0x0430,0x0439,0x043B,0x0443,0x003A)
$oldDrop = U @(0x0418,0x043B,0x0438,0x0020,0x043F,0x0435,0x0440,0x0435,0x0442,0x0430,0x0449,0x0438,0x0442,0x0435,0x0020,0x0441,0x044E,0x0434,0x0430,0x0020,0x044F,0x0440,0x043B,0x044B,0x043A,0x0020,0x0028,0x002E,0x006C,0x006E,0x006B,0x0029,0x002C,0x0020,0x002E,0x0065,0x0078,0x0065,0x002C,0x0020,0x002E,0x0062,0x0061,0x0074,0x002C,0x0020,0x002E,0x0063,0x006D,0x0064,0x0020,0x0438,0x043B,0x0438,0x0020,0x002E,0x0070,0x0073,0x0031)
$newDrop = U @(0x0418,0x043B,0x0438,0x0020,0x043F,0x0435,0x0440,0x0435,0x0442,0x0430,0x0449,0x0438,0x0442,0x0435,0x0020,0x0441,0x044E,0x0434,0x0430)
$example = U @(0x041F,0x0440,0x0438,0x043C,0x0435,0x0440,0x003A,0x0020,0x0043,0x003A,0x005C,0x0054,0x006F,0x006F,0x006C,0x0073,0x005C,0x004D,0x0079,0x0054,0x006F,0x006F,0x006C,0x002E,0x0065,0x0078,0x0065)

Check (-not $xaml.Contains($oldPathLabel)) 'xaml.oldPathLabelRemoved'
Check ($xaml.Contains('Text="' + $newPathLabel + '"')) 'xaml.pathLabelFile'
Check (-not $xaml.Contains($oldDrop)) 'xaml.oldDropRemoved'
Check ($xaml.Contains('<TextBlock Text="' + $newDrop + '"')) 'xaml.dropOnlyShort'
Check (-not $xaml.Contains($example)) 'xaml.noExample'
Check (-not $xaml.Contains('MyTool.exe')) 'xaml.noMyTool'
Check (-not $code.Contains('MyTool.exe')) 'code.noMyTool'
Check (-not $code.Contains('AddHint.Text = Loc.T("' + $example.Substring(0,7))) 'code.noExampleAssignment'
Check (-not $code.Contains('AddHint.Text = Loc.T("' + $example.Substring(0,7))) 'code.noExampleAssignmentShort'
Check (-not $xaml.Contains('AddHint.Text')) 'xaml.noAddHintText'
Check (-not $code.Contains('AddHint.Text')) 'code.noAddHintText'
Check ($xaml.Contains('x:Name="AddHint"')) 'xaml.addHintKept'
Check ($xaml.Contains('x:Name="AddPathBox"')) 'xaml.pathBoxKept'
Check ($xaml.Contains('x:Name="AddBrowseButton"')) 'xaml.browseKept'
Check ($xaml.Contains('x:Name="AddDropZone"')) 'xaml.dropZoneKept'
Check ($xaml.Contains('x:Name="AddConfirmButton"')) 'xaml.confirmKept'
Check ($xaml.Contains('x:Name="AddCancelButton"')) 'xaml.cancelKept'
Check ($settings.Contains('En["' + $newPathLabel + '"]')) 'loc.pathLabelFile'
Check (-not $settings.Contains('En["' + $oldPathLabel + '"]')) 'loc.oldPathLabelRemoved'
Check (-not $settings.Contains('En["' + $example + '"]')) 'loc.noExample'
Check (-not $settings.Contains('MyTool.exe')) 'settings.noMyTool'
Check ($settings.Contains('En["' + $newDrop + '"]')) 'loc.dropShort'
Check (-not $settings.Contains('En["' + $oldDrop + '"]')) 'loc.oldDropRemoved'
Check ($agg.Contains("'verify_add_panel_wording.ps1'")) 'agg.entry'
Check (-not $xaml.Contains($example)) 'xaml.noPrimer'
Check (-not $code.Contains($example)) 'code.noPrimer'
Check (-not $settings.Contains($example)) 'settings.noPrimer'

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
Write-Output ('HARNESS_FAIL=' + $fail)
exit $(if ($fail -eq 0) { 0 } else { 1 })
