# RED/GREEN harness for the binding field rename: preset -> scheme.
# Pure ASCII: Russian strings are not needed here.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0

$events = Src 'Events.cs'
$hotkeys = Src 'Hotkeys.cs'
$services = Src 'Services.cs'

# Mirrors the helper regex so the legacy cases are tested before C# is built.
function Norm([string]$json) {
  if ($json.Contains('"scheme"')) { return $json }
  return [regex]::Replace($json, '(?<!\\)"preset"\s*:', '"scheme":')
}

Check ($events.Contains('public string scheme') -and -not $events.Contains('public string preset')) 'model.eventsScheme'
Check ($hotkeys.Contains('public string scheme') -and -not $hotkeys.Contains('public string preset')) 'model.hotkeysScheme'
Check (-not ($events -match '\bb\.preset\b')) 'model.eventsNoPropertyUse'
Check (-not ($hotkeys -match '\bb\.preset\b')) 'model.hotkeysNoPropertyUse'

Check ($services.Contains('public static string NormalizeBindingJson(string json)')) 'helper.signature'
Check ($services.Contains('"(?<!\\\\)\"preset\"')) 'helper.regexSource'
Check ([regex]::Matches($events, 'NormalizeBindingJson\(').Count -ge 2) 'helper.eventsCallSites'
Check ([regex]::Matches($hotkeys, 'NormalizeBindingJson\(').Count -ge 3) 'helper.hotkeysCallSites'
Check ($hotkeys.Contains('NormalizeBindingJson(legacy)')) 'helper.migrationCall'
Check ($hotkeys.Contains('NormalizeBindingJson(text)')) 'helper.importCall'

Check (((Norm '{"type":"schedule","preset":"Work"}') -match '"scheme":"Work"') -and -not ((Norm '{"type":"schedule","preset":"Work"}') -match '"preset"')) 'legacy.presetKeyRead'
Check ((Norm '{"scheme":"New","preset":"Old"}') -match '"scheme":"New"') 'legacy.bothKeysSchemeWins'
Check ((Norm '{"history":[{"Preset":"Work"}]}') -match '"Preset":"Work"') 'legacy.historyPresetIntact'
Check ((Norm '{"param":"escaped \"preset\": text"}') -match 'preset') 'legacy.stringValueIntact'
Check ((Norm '{"combo":"Ctrl+1","preset":"Work"}') -match '"scheme":"Work"') 'legacy.importAndMigration'

Write-Output ('SCHEME_FIELD_FAIL=' + $fail)
Finalize
