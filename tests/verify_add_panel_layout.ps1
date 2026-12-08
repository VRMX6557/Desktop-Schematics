$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
# Approved mockup variant 2 + narrow browse. Pure ASCII + U(); no GUI/mockup checks.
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
$settings = ReadText 'Settings.cs'
$code = ReadText 'WindowPickerDialog.xaml.cs'
$addStart = $xaml.IndexOf('x:Name="AddPanel"')
$addEnd = if ($addStart -ge 0) { $xaml.IndexOf('x:Name="AddConfirmButton"', $addStart) } else { -1 }
$addPanel = if ($addStart -ge 0 -and $addEnd -gt $addStart) { $xaml.Substring($addStart, $addEnd - $addStart) } else { '' }
$aggPath = Join-Path $repo 'tests\run_verify_all.ps1'
$agg = if (Test-Path -LiteralPath $aggPath) { (Get-Content -LiteralPath $aggPath -Raw -Encoding UTF8) } else { '' }

# Russian via U()
$pathLabel = U @(0x041F,0x0443,0x0442,0x044C,0x0020,0x043A,0x0020,0x0444,0x0430,0x0439,0x043B,0x0443,0x003A)
$oldPathLabel = U @(0x041F,0x0443,0x0442,0x044C,0x0020,0x043A,0x0020,0x0444,0x0430,0x0439,0x043B,0x0443)
$drop = U @(0x0418,0x043B,0x0438,0x0020,0x043F,0x0435,0x0440,0x0435,0x0442,0x0430,0x0449,0x0438,0x0442,0x0435,0x0020,0x0441,0x044E,0x0434,0x0430)
$browse = U @(0x041E,0x0431,0x0437,0x043E,0x0440,0x2026)

$pathRowMatch = [regex]::Match($addPanel, '(?s)<Grid Margin="0,0,0,8">\s*<Grid\.ColumnDefinitions>.*?</Grid\.ColumnDefinitions>.*?</Grid>')
$pathRow = if ($pathRowMatch.Success) { $pathRowMatch.Value } else { '' }
$dropMatch = [regex]::Match($addPanel, '<Border[^>]*x:Name="AddDropZone"[^>]*>')
$dropTag = if ($dropMatch.Success) { $dropMatch.Value } else { '' }
$hintMatch = [regex]::Match($addPanel, '<TextBlock[^>]*x:Name="AddHint"[^>]*/>')
$hintTag = if ($hintMatch.Success) { $hintMatch.Value } else { '' }

Check ($xaml.Contains('Text="' + $pathLabel + '"')) 'xaml.pathLabelColon'
Check (-not $xaml.Contains('Text="' + $oldPathLabel + '"')) 'xaml.pathLabelWithoutColonRemoved'
Check ($settings.Contains('En["' + $pathLabel + '"]')) 'loc.pathLabelColon'
Check (-not $settings.Contains('En["' + $oldPathLabel + '"]')) 'loc.oldPathLabelRemoved'
Check ($pathRow.Contains('<ColumnDefinition Width="Auto"/>')) 'grid.firstAuto'
Check ($pathRow.Contains('<ColumnDefinition Width="*"/>')) 'grid.secondStar'
Check (([regex]::Matches($pathRow, '<ColumnDefinition Width="Auto"/>')).Count -eq 2) 'grid.thirdAutoTwoAutos'
Check (-not $pathRow.Contains('<ColumnDefinition/>')) 'grid.noDefaultStarFirst'
Check (-not $pathRow.Contains('<ColumnDefinition Width="*"/><ColumnDefinition Width="*"/>')) 'grid.notStarStar'
# first column Auto + second Width="*" + third Auto; no default star first column
Check ($pathRow.Contains('x:Name="AddPathLabel"')) 'grid.pathLabelKept'
Check ($pathRow.Contains('x:Name="AddPathBox"')) 'grid.pathBoxKept'
Check ($pathRow.Contains('x:Name="AddBrowseButton"')) 'grid.browseKept'
Check ($pathRow.Contains('Grid.Column="0"')) 'grid.column0'
Check ($pathRow.Contains('Grid.Column="1"')) 'grid.column1'
Check ($pathRow.Contains('Grid.Column="2"')) 'grid.column2'
Check ($pathRow.Contains('Margin="0,0,8,0"')) 'grid.pathLabelMarginKept'
Check ($pathRow.Contains('Content="' + $browse + '"')) 'grid.browseContent'
Check ($xaml.Contains('<TextBlock Text="' + $drop + '"')) 'drop.textKept'
Check ($dropTag.Contains('AllowDrop="True"')) 'drop.allowDropKept'
Check ($dropTag.Contains('Margin="0"')) 'drop.marginZero'
Check (-not $dropTag.Contains('Margin="0,0,8,0"')) 'drop.rightMarginRemoved'
Check ($dropTag.Contains('MinHeight="50"')) 'drop.minHeight50'
Check ($dropTag.Contains('Padding="8"')) 'drop.padding8'
Check ($hintTag.Contains('Visibility="Collapsed"')) 'hint.collapsed'
Check ($xaml.Contains('<Grid Margin="0,0,0,8">')) 'spacing.gridBottom8'
Check ($xaml.Contains('<StackPanel Orientation="Horizontal" HorizontalAlignment="Right" Margin="0,8,0,0">')) 'spacing.dropBottom8'
Check ($code.Contains('AddDropZone_Drop')) 'drop.handlersKept'
Check (-not $code.Contains('AddHint.Text')) 'hint.noText'
Check ($agg.Contains("'verify_add_panel_layout.ps1'")) 'agg.entry'

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
Write-Output ('HARNESS_FAIL=' + $fail)
exit $(if ($fail -eq 0) { 0 } else { 1 })
