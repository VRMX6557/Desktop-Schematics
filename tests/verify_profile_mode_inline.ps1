$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
# ASCII only: Russian literals are assembled from Unicode code points by U().
$root = (Join-Path $repo 'Desktop Schematics')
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
function U([int[]]$codes) {
    $sb = New-Object System.Text.StringBuilder
    foreach ($c in $codes) { [void]$sb.Append([char]$c) }
    return $sb.ToString()
}
function RegionAfter([string]$text, [string]$marker, [string]$close) {
    $i = $text.IndexOf($marker)
    if ($i -lt 0) { return '' }
    $end = $text.IndexOf($close, $i)
    if ($end -lt 0) { return $text.Substring($i) }
    return $text.Substring($i, $end - $i)
}
function BlockAfter([string]$text, [string]$marker) {
    $i = $text.IndexOf($marker)
    if ($i -lt 0) { return '' }
    $open = $text.IndexOf('{', $i)
    if ($open -lt 0) { return '' }
    $depth = 0
    for ($j = $open; $j -lt $text.Length; $j++) {
        $c = $text[$j]
        if ($c -eq '{') { $depth++ }
        elseif ($c -eq '}') {
            $depth--
            if ($depth -eq 0) { return $text.Substring($open + 1, $j - $open - 1) }
        }
    }
    return ''
}

$xaml = ReadText 'EventDialog.xaml'
$code = ReadText 'EventDialog.xaml.cs'

$modeRow = RegionAfter $xaml '<StackPanel Orientation="Horizontal" Grid.Row="10"' '</StackPanel>'
Check ($modeRow.Contains('x:Name="ProfileCombo"')) 'mode.profileComboInRow'
Check ($modeRow.Contains('Margin="8,0,0,0"') -and $modeRow.Contains('Visibility="Collapsed"')) 'mode.profileComboCollapsed'

$profilePanel = RegionAfter $xaml '<StackPanel x:Name="ProfilePanel"' '</StackPanel>'
Check (-not $profilePanel.Contains('x:Name="ProfileCombo"')) 'mode.comboNotInPanel'
$profileLabel = U @(1055,1088,1086,1092,1088,1083,1100,58)
Check (-not $xaml.Contains('Content="' + $profileLabel + '"')) 'mode.noProfileLabel'

$handler = BlockAfter $code 'void ModeCombo_SelectionChanged('
Check ($handler.Contains('ProfileCombo.Visibility =')) 'mode.comboVisibilityToggle'
Check ($handler.Contains('ProfilePanel.Visibility =')) 'mode.panelVisibilityToggle'

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
Write-Output ('HARNESS_FAIL=' + $fail)
exit $(if ($fail -eq 0) { 0 } else { 1 })
