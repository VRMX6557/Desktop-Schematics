$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
# RED/GREEN harness: task 14 - history EventRecord.Param + dedup by param.
# Pure ASCII: no non-ASCII bytes; no table-formatting cmdlets.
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

$events = ReadText 'Events.cs'
$app = ReadText 'App.xaml.cs'

# --- Events.cs: EventRecord gets a Param property ---
$record = BlockAfter $events 'public class EventRecord'
Check ($record -ne '') 'hist.recordPresent'
Check ($record.Contains('public string Param { get; set; }')) 'hist.recordParam'

# --- App.xaml.cs: callback extracts param, dedups on it, stores it ---
$cb = BlockAfter $app 'EventManager.Init(delegate(EventBinding e)'
Check ($cb -ne '') 'hist.callbackPresent'
Check ($cb.Contains('string param = e.param ?? "";')) 'hist.paramExtract'
Check ($cb.Contains('duplicate = last.Type == type && last.Preset == historyProfileName && last.Param == param && last.Result == result;')) 'hist.dedupExact'
Check ($cb.Contains('last.Type == type')) 'hist.dedupKeepsType'
Check ($cb.Contains('last.Preset == historyProfileName')) 'hist.dedupKeepsPreset'
Check ($cb.Contains('last.Result == result')) 'hist.dedupKeepsResult'

$newRec = BlockAfter $cb 'new EventRecord'
Check ($newRec -ne '') 'hist.newRecordPresent'
Check ($newRec.Contains('Param = param')) 'hist.newRecordParam'
Check ($newRec.Contains('Time = ')) 'hist.newRecordTime'
Check ($newRec.Contains('Type = type')) 'hist.newRecordType'
Check ($newRec.Contains('Preset = historyProfileName')) 'hist.newRecordPreset'
Check ($newRec.Contains('Result = result')) 'hist.newRecordResult'

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
exit $(if ($fail -eq 0) { 0 } else { 1 })
