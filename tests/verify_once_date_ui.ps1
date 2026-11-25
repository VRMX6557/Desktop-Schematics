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
$settings = ReadText 'Settings.cs'
$common = ReadText 'Themes\Common.xaml'

# Task 1: separator and hint.
$separator = U @(32,183,32)
Check (-not $xaml.Contains($separator)) 'once.noSeparator'
Check ($xaml.Contains('x:Name="OnceHint"')) 'once.hintElement'
$update = BlockAfter $code 'void UpdateRepeatVisibility()'
$hint = BlockAfter $code 'void UpdateOnceHint(string mode)'
Check ($update.Contains('UpdateOnceHint(mode)') -and $hint.Contains('OnceHint.Text') -and $hint.Contains('OnceHint.Visibility')) 'once.hintUpdate'
Check ($code.Contains('void OnceDatePicker_SelectedDateChanged')) 'once.dateChanged'
Check ($code.Contains('OnceHint == null')) 'once.guardHint'
$hintEmpty = U @(1042,1099,1073,1077,1088,1080,1090,1077,32,1076,1072,1090,1091,32,8212,32,1073,1077,1079,32,1085,1077,1105,32,1089,1086,1073,1099,1090,1080,1077,32,1085,1077,32,1089,1086,1093,1088,1072,1085,1080,1090,1089,1103)
$hintPicked = U @(1057,1086,1073,1099,1090,1080,1077,32,1089,1088,1072,1073,1086,1090,1072,1077,1090,32,1086,1076,1080,1085,32,1088,1072,1079,32)
Check ($settings.Contains('En["' + $hintEmpty + '"]') -and $settings.Contains('En["' + $hintPicked + '"]')) 'once.hintLoc'

# Task 2: dark DatePicker with calendar icon.
Check ($common.Contains('<Style TargetType="{x:Type DatePicker}"')) 'once.pickerStyle'
Check ($common.Contains('DatePickerTextBox')) 'once.pickerTextBoxStyle'
$pickerStart = $common.IndexOf('<Style TargetType="{x:Type DatePicker}"')
$pickerRes = $common.IndexOf('Style.Resources', $pickerStart)
$pickerBtn = $common.IndexOf('TargetType="{x:Type Button}"', $pickerRes)
Check ($pickerStart -ge 0 -and $pickerRes -gt $pickerStart -and $pickerBtn -gt $pickerRes) 'once.pickerButtonStyle'
$pickerTpl = $common.IndexOf('<Setter Property="Template"', $pickerBtn)
$pickerBtnEnd = $common.IndexOf('</Style>', $pickerBtn)
Check ($pickerTpl -gt $pickerBtn -and $pickerTpl -lt $pickerBtnEnd) 'once.pickerButtonScope'
Check ($xaml.Contains('x:Name="OnceDatePicker" Width="160"')) 'once.pickerWidth'
Check ([regex]::IsMatch($xaml, 'x:Name="OnceDatePicker" Width="160"[\s\S]*?Background=')) 'once.pickerLocalStyle'
Check ($common.Contains('OverridesDefaultStyle="True"')) 'once.pickerOwnTemplate'
$pickerTplStart = $common.IndexOf('<ControlTemplate TargetType="{x:Type DatePicker}"')
Check ($pickerTplStart -ge 0) 'once.pickerControlTemplate'
Check ($common.Contains('x:Name="PART_TextBox"') -and $common.Contains('x:Name="PART_Button"') -and
       $common.Contains('x:Name="PART_Popup"') -and $common.Contains('x:Name="PART_Calendar"')) 'once.pickerParts'

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
exit $(if ($fail -eq 0) { 0 } else { 1 })
