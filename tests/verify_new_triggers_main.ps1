$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
# RED/GREEN harness: task 13 - MainWindow EditEvent guard, duplicate seed, Reload.
# Pure ASCII: Russian literals are assembled from Unicode code points by U().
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

$code = ((Get-ChildItem -LiteralPath (Join-Path $repo 'Desktop Schematics') -Filter 'MainWindow*.cs' | Sort-Object Name | ForEach-Object { [System.IO.File]::ReadAllText($_.FullName, [System.Text.Encoding]::UTF8) }) -join "`n")
$unknownMsg = U @(0x041D,0x0435,0x0438,0x0437,0x0432,0x0435,0x0441,0x0442,0x043D,0x043E,0x0435,0x0020,0x0441,0x043E,0x0431,0x044B,0x0442,0x0438,0x0435)

# --- EditEvent block ---
$edit = BlockAfter $code 'void EditEvent(EventBinding existing, bool duplicate)'
Check ($edit -ne '') 'main.editEventPresent'

# No "no triggers available" guard; unknown types are warned instead.
Check (-not $edit.Contains('Types.Length == 0')) 'main.noTypesGuard'
Check (-not $edit.Contains((U @(0x041D,0x0435,0x0442,0x0020,0x0434,0x043E,0x0441,0x0442,0x0443,0x043F,0x043D,0x044B,0x0445,0x0020,0x0442,0x0440,0x0438,0x0433,0x0433,0x0435,0x0440,0x043E,0x0432)))) 'main.noOldTriggerMessage'

# Unknown-type guard: exact condition, Warn + return, before opening the dialog.
Check ($edit.Contains('existing != null && Array.IndexOf(EventStore.Types, existing.type) < 0')) 'main.unknownTypeCondition'
Check ([regex]::IsMatch($edit, 'Warn\(Loc\.T\("' + $unknownMsg + '"\)\);\s*return;')) 'main.unknownTypeWarnReturn'
$warnIdx = $edit.IndexOf('Warn(Loc.T("' + $unknownMsg + '"))')
$dlgIdx = $edit.IndexOf('new EventDialog(')
Check ($warnIdx -ge 0 -and $dlgIdx -gt $warnIdx) 'main.unknownGuardBeforeDialog'

# --- Duplicate seed: must copy param and delay too ---
$seed = BlockAfter $edit 'seed = new EventBinding'
Check ($seed.Contains('type = existing.type')) 'main.seedType'
Check ($seed.Contains('scheme = existing.scheme')) 'main.seedPreset'
Check ($seed.Contains('icons = existing.icons')) 'main.seedIcons'
Check ($seed.Contains('enabled = existing.enabled')) 'main.seedEnabled'
Check ($seed.Contains('param = existing.param')) 'main.seedParam'
Check ($seed.Contains('delay = existing.delay')) 'main.seedDelay'

# --- CommitEvents: Reload after save ---
$commit = BlockAfter $code 'void CommitEvents(List<EventBinding> rules)'
Check ($commit -ne '') 'main.commitEventsPresent'
Check ($commit.Contains('EventStore.Save(')) 'main.commitSave'
Check ($commit.Contains('EventManager.Reload();')) 'main.reloadPresent'
$saveIdx = $commit.IndexOf('EventStore.Save(')
$reloadIdx = $commit.IndexOf('EventManager.Reload()')
Check ($saveIdx -ge 0 -and $reloadIdx -gt $saveIdx) 'main.reloadAfterSave'

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
exit $(if ($fail -eq 0) { 0 } else { 1 })
