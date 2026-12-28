$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
# RED/GREEN harness: Task 37 - event card field order.
# Pure ASCII, no Russian literals needed.
$root = (Join-Path $repo 'Desktop Schematics')
$fail = 0
function Check([bool]$ok, [string]$name) {
    if ($ok) { Write-Output ('PASS ' + $name) }
    else { Write-Output ('FAIL ' + $name); $script:fail++ }
}
function ReadText([string]$n) {
    $p = Join-Path $root $n
    if (Test-Path -LiteralPath $p) { return (Get-Content -LiteralPath $p -Raw -Encoding UTF8) }
    return ''
}

$src = ReadText 'Events.cs'
Check ($src.Contains('public string Description')) 'card.descriptionGetter'

$desc = [regex]::Match($src, '(?s)public string Description.*?parts\.Add\(NameMarks\.IconName[\s\S]*?\n\s*\}').Value
$iParam  = $desc.IndexOf('ConditionText(type, param)')
$iDelay  = $desc.IndexOf('parts.Add(delay')
$iPreset = $desc.IndexOf('parts.Add(NameMarks.SchemeName')
$iIcon   = $desc.IndexOf('parts.Add(NameMarks.IconName')

Check ($iParam -ge 0) 'card.hasParam'
Check ($iDelay -ge 0) 'card.hasDelay'
Check ($iPreset -ge 0) 'card.hasPreset'
Check ($iIcon -ge 0) 'card.hasIcons'

Check ($iParam -lt $iPreset)  'card.paramBeforePreset'
Check ($iDelay -lt $iPreset)  'card.delayBeforePreset'
Check ($iParam -lt $iIcon)    'card.paramBeforeIcons'
Check ($iDelay -lt $iIcon)    'card.delayBeforeIcons'
Check ($iPreset -lt $iIcon)   'card.presetBeforeIcons'

Check (-not $src.Contains('DedupKey')) 'card.noDedupKeyHere'

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
Write-Output ('FAIL=' + $fail)
Finalize
