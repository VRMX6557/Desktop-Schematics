$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference='Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
function Check([bool]$ok,[string]$name) {
    if ($ok) { Write-Output ("PASS " + $name) } else { Write-Output ("FAIL " + $name); $script:fail++ }
}
function ReadText([string]$p) { return (Get-Content -Raw -Encoding UTF8 $p) }
function U([int[]]$codes) {
    $sb = New-Object System.Text.StringBuilder
    foreach ($c in $codes) { [void]$sb.Append([char]$c) }
    return $sb.ToString()
}

$root = (Join-Path $repo 'Desktop Schematics')
$script:fail = 0

# Russian strings are built from Unicode code points to keep this file ASCII-only.
$sMode = U @(0x0420,0x0435,0x0436,0x0438,0x043C,0x20,0x043F,0x0438,0x0442,0x0430,0x043D,0x0438,0x044F,0x3A)
$sCond = U @(0x0423,0x0441,0x043B,0x043E,0x0432,0x0438,0x0435,0x20,0x0437,0x0430,0x0440,0x044F,0x0434,0x0430,0x3A)

$xaml = ReadText (Join-Path $root 'EventDialog.xaml')

Check ($xaml.Contains('Content="' + $sMode + '"')) 'xaml.modeLabelColon'
Check ($xaml.Contains('Content="' + $sCond + '"')) 'xaml.condLabelColon'

$box = [regex]::Match($xaml, '(?s)<TextBox x:Name="PowerPercentBox"[^>]*/>').Value
Check ($box.Length -gt 0) 'xaml.percentBoxFound'
Check ($box.Contains('Width="40"')) 'xaml.percentBoxWidth40'
Check ($box.Contains('TextAlignment="Right"')) 'xaml.percentBoxRightAlign'
Check (-not $box.Contains('Width="70"')) 'xaml.percentBoxNoOldWidth'

$boxIndex = $xaml.IndexOf('x:Name="PowerPercentBox"')
$signIndex = $xaml.IndexOf('<Label Content="%"', [StringComparison]::Ordinal)
Check ($signIndex -gt $boxIndex -and $signIndex -ge 0) 'xaml.percentSignAfterBox'

$code = ReadText (Join-Path $root 'EventDialog.xaml.cs')
Check ($code.Contains('case "power"')) 'code.powerCaseKept'
Check ($code.Contains('below:') -and $code.Contains('above:')) 'code.paramFormatKept'

if ($script:fail -eq 0) { Write-Output 'RESULT=PASS' } else { Write-Output 'RESULT=FAIL' }
Write-Output ("FAIL=" + $script:fail)
Finalize
