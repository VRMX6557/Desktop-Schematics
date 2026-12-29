$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
# RED/GREEN harness: the "device" event type and its detector are removed.
# Pure ASCII; Russian strings (none here) via U().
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

$events = ReadText 'Events.cs'
$dispatch = ReadText 'EventTriggers.cs'
$dialogXaml = ReadText 'EventDialog.xaml'
$dialogCode = ReadText 'EventDialog.xaml.cs'
$settings = ReadText 'Settings.cs'
$proj = ReadText 'MonitorPresets.csproj'

Check (-not (Test-Path -LiteralPath (Join-Path $root 'EventTriggers.Device.cs'))) 'device.fileRemoved'
Check (-not $events.Contains('"device"')) 'device.noTypeInEvents'
Check (-not $events.Contains('case "device"')) 'device.noCaseInEvents'
Check (-not $dispatch.Contains('"device"')) 'device.noCaseInDispatch'
Check (-not $dialogXaml.Contains('DevicePanel')) 'device.noPanel'
Check (-not $dialogXaml.Contains('DeviceCombo')) 'device.noCombo'
Check (-not $dialogCode.Contains('DeviceTrigger')) 'device.noDetectorCall'
Check (-not $dialogCode.Contains('DeviceCombo')) 'device.noComboCode'
Check (-not $proj.Contains('EventTriggers.Device.cs')) 'device.noCompileEntry'
Check (-not $settings.Contains('En["' + (U @(0x041F,0x043E,0x0434,0x043A,0x043B,0x044E,0x0447,0x0435,0x043D,0x0438,0x0435,0x0020,0x0443,0x0441,0x0442,0x0440,0x043E,0x0439,0x0441,0x0442,0x0432,0x0430)) + '"]')) 'device.noLocKey'

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
exit $(if ($fail -eq 0) { 0 } else { 1 })
