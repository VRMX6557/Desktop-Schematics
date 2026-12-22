$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
# Idea 3: verify ShotViewer.cs no longer contains the four hardcoded Russian
# literals and that every replacement key has an English entry in Loc.En.
# This file is pure ASCII: Russian keys are assembled from Unicode code points
# by U() so PowerShell 5.1 never has to parse non-ASCII bytes in a .ps1.
$root = (Join-Path $repo 'Desktop Schematics')
$fail = 0
function Check([bool]$ok, [string]$name) {
    if ($ok) { Write-Output ('PASS ' + $name) }
    else { Write-Output ('FAIL ' + $name); $script:fail++ }
}
function U([int[]]$codes) {
    $sb = New-Object System.Text.StringBuilder
    foreach ($c in $codes) { [void]$sb.Append([char]$c) }
    return $sb.ToString()
}
$shot = ''
$shotFile = Join-Path $root 'ShotViewer.cs'
if (Test-Path -LiteralPath $shotFile) {
    $shot = Get-Content -LiteralPath $shotFile -Raw -Encoding UTF8
}
$settings = ''
$settingsFile = Join-Path $root 'Settings.cs'
if (Test-Path -LiteralPath $settingsFile) {
    $settings = Get-Content -LiteralPath $settingsFile -Raw -Encoding UTF8
}
# Accept both dictionary forms used in Settings.cs:
#   { "key", "value" }         (collection initializer)
#   En["key"] = "value";       (indexer in static Loc constructor)
function HasLocEnValue([string]$key, [string]$value) {
    $k = [regex]::Escape($key)
    $v = [regex]::Escape($value)
    $initializer = '\{\s*"' + $k + '"\s*,\s*"' + $v + '"\s*\}'
    $indexer = [regex]::Escape('En["' + $key + '"]') + '\s*=\s*"' + $v + '"'
    return ([regex]::IsMatch($settings, $initializer) -or [regex]::IsMatch($settings, $indexer))
}

# Key 1: title prefix "Screenshot of desktop desktop - " (with trailing space).
$titleKey = U @(0x0421,0x043D,0x0438,0x043C,0x043E,0x043A,0x0020,0x0440,0x0430,0x0431,0x043E,0x0447,0x0435,0x0433,0x043E,0x0020,0x0441,0x0442,0x043E,0x043B,0x0430,0x0020,0x2014,0x0020)
$titleEn = 'Desktop screenshot ' + (U @(0x2014)) + ' '
# Key 2: "Copy".
$copyKey = U @(0x041A,0x043E,0x043F,0x0438,0x0440,0x043E,0x0432,0x0430,0x0442,0x044C)
# Key 3: "Close".
$closeKey = U @(0x0417,0x0430,0x043A,0x0440,0x044B,0x0442,0x044C)
# Key 4: "Screenshot copied to clipboard".
$statusKey = U @(0x0421,0x043D,0x0438,0x043C,0x043E,0x043A,0x0020,0x0441,0x043A,0x043E,0x043F,0x0438,0x0440,0x043E,0x0432,0x0430,0x043D,0x0020,0x0432,0x0020,0x0431,0x0443,0x0444,0x0435,0x0440,0x0020,0x043E,0x0431,0x043C,0x0435,0x043D,0x0430)

# Naked Russian literals must be gone at all four places.
Check (-not $shot.Contains('Title = "' + $titleKey)) 'shot.title.naked'
Check (-not $shot.Contains('Content = "' + $copyKey + '"')) 'shot.copy.naked'
Check (-not $shot.Contains('Content = "' + $closeKey + '"')) 'shot.close.naked'
Check (-not $shot.Contains('SetStatusLocal("' + $statusKey + '")')) 'shot.status.naked'

# Localized calls must be present, with the title concatenation preserved.
Check ($shot.Contains('Loc.T("' + $titleKey + '") + presetName')) 'shot.title.loc'
Check ($shot.Contains('Loc.T("' + $copyKey + '")')) 'shot.copy.loc'
Check ($shot.Contains('Loc.T("' + $closeKey + '")')) 'shot.close.loc'
Check ($shot.Contains('SetStatusLocal(Loc.T("' + $statusKey + '"))')) 'shot.status.loc'

# English translations for all four keys must exist in Settings.cs Loc.En.
Check (HasLocEnValue $titleKey $titleEn) 'loc.title.en'
Check (HasLocEnValue $copyKey 'Copy') 'loc.copy.en'
Check (HasLocEnValue $closeKey 'Close') 'loc.close.en'
Check (HasLocEnValue $statusKey 'Screenshot copied to clipboard') 'loc.status.en'

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
exit $(if ($fail -eq 0) { 0 } else { 1 })
