$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$root = (Join-Path $repo 'Desktop Schematics')
$fail = 0
function Check([bool]$ok, [string]$name) {
    if ($ok) { Write-Output ('PASS ' + $name) }
    else { Write-Output ('FAIL ' + $name); $script:fail++ }
}
$file = Join-Path $root 'Events.cs'
$code = ''
if (Test-Path -LiteralPath $file) { $code = Get-Content -LiteralPath $file -Raw -Encoding UTF8 }

Check ([regex]::IsMatch($code, 'class EventBinding')) 'model.binding'
Check ([regex]::IsMatch($code, 'class EventRecord')) 'model.record'
Check ([regex]::IsMatch($code, 'class EventStore')) 'model.store'
Check ([regex]::IsMatch($code, 'Types\s*=\s*new string\[\]\s*\{\s*"schedule",\s*"idle",\s*"power",\s*"monitor",\s*"foreground",\s*"process"\s*\}')) 'model.typesSix'
Check (-not $code.Contains('"device"') -and -not $code.Contains('case "device"')) 'model.noDeviceType'
Check (-not $code.Contains('display-change') -and -not $code.Contains('process-start') -and -not $code.Contains('"wake"') -and -not $code.Contains('"unlock"') -and -not $code.Contains('device-change')) 'model.noOldTypes'
Check ([regex]::IsMatch($code, 'app\.events\.json')) 'model.separateFile'
Check ([regex]::IsMatch($code, 'Path = Tools\.Root')) 'model.root'
Check ([regex]::IsMatch($code, 'bool IsEnabled\(')) 'model.enabledFilter'
Check ([regex]::IsMatch($code, 'if \(!File\.Exists\(') -and [regex]::IsMatch($code, 'return result')) 'store.missingFile'
Check (-not [regex]::IsMatch($code, 'app\.settings\.json')) 'model.noSettingsWrite'
Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
exit $(if ($fail -eq 0) { 0 } else { 1 })
