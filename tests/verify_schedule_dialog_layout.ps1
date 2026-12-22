# RED/GREEN harness: schedule dialog row geometry and error text contrast.
$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
# ASCII only: Russian literals are assembled from Unicode code points by U().
$root = Join-Path $repo 'Desktop Schematics'
$fail = 0
function U([int[]]$codes) {
    $sb = New-Object System.Text.StringBuilder
    foreach ($c in $codes) { [void]$sb.Append([char]$c) }
    return $sb.ToString()
}
function TagOf([string]$text, [string]$element, [string]$name) {
    $m = [regex]::Match($text, '<' + $element + '[^>]*x:Name="' + $name + '"[^>]*>')
    if ($m.Success) { return $m.Value }
    return ''
}

$xaml = ReadText (Join-Path $root 'EventDialog.xaml')
$repeatTag = TagOf $xaml 'ComboBox' 'RepeatCombo'
$dateTag = TagOf $xaml 'DatePicker' 'OnceDatePicker'
$hintTag = TagOf $xaml 'TextBlock' 'OnceHint'
$errorTag = TagOf $xaml 'TextBlock' 'TimeErrorText'

# The Russian label must stay in the same row as both controls.
$repeatLabel = U @(1055,1086,1074,1090,1086,1088,58)
Check ($xaml.Contains('Content="' + $repeatLabel + '"')) 'layout.repeatLabel'

Check ($repeatTag.Contains('Height="28"')) 'layout.repeatComboHeight28'
Check ($dateTag.Contains('x:Name="OnceDatePicker" Width="128" Margin="8,0,0,0"')) 'layout.pickerMarginPreserved'
Check ($dateTag.Contains('Height="28"')) 'layout.oncePickerHeight28'
$marginAt = $dateTag.IndexOf('Margin="8,0,0,0"')
$heightAt = $dateTag.IndexOf('Height="28"')
Check ($marginAt -ge 0 -and $heightAt -gt $marginAt) 'layout.pickerHeightAfterMargin'
Check ($hintTag.Contains('Margin="0,0,0,6"')) 'layout.onceHintGap6'
Check ($errorTag.Contains('Foreground="#FFFFA0A0"')) 'layout.timeErrorContrast'

$repeatHeight = [regex]::Match($repeatTag, 'Height="(\d+)"').Groups[1].Value
$dateHeight = [regex]::Match($dateTag, 'Height="(\d+)"').Groups[1].Value
Check ($repeatHeight.Length -gt 0 -and $dateHeight.Length -gt 0 -and $repeatHeight -eq $dateHeight) 'layout.onceRowEqualHeights'

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
exit $(if ($fail -eq 0) { 0 } else { 1 })
