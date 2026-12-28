$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
# ASCII only: Russian strings are not needed here.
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

$bp = ReadText 'BindingProfiles.cs'
$events = ReadText 'Events.cs'
$hotkeys = ReadText 'Hotkeys.cs'
$profiles = ReadText 'Profiles.cs'

$desc = BlockAfter $bp 'public static string Description('
Check ($desc.Contains('return NameMarks.ProfileName(profile);')) 'card.profileOnly'
Check (-not $desc.Contains('parts.Add(') -and -not $desc.Contains('Resolve(')) 'card.noCategoryMarks'
Check ($events.Contains('ConditionText(type, param)') -and $events.Contains('BindingProfiles.Description(')) 'card.eventConditionKept'
Check ($hotkeys.Contains('BindingProfiles.Description(')) 'card.hotkeyUsesHelper'

$profileDesc = BlockAfter $profiles 'public string Description'
Check ($profileDesc.Contains('NameMarks.SchemeName(') -and $profileDesc.Contains('NameMarks.IconName(')) 'card.libraryUnchanged'

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
Write-Output ('HARNESS_FAIL=' + $fail)
exit $(if ($fail -eq 0) { 0 } else { 1 })
