$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference='Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$script:fail=0
function Check([bool]$ok,[string]$name) {
  if ($ok) { Write-Output ("PASS " + $name) } else { Write-Output ("FAIL " + $name); $script:fail++ }
}
function ReadText([string]$p) { return [System.IO.File]::ReadAllText($p, [System.Text.Encoding]::UTF8) }
$root=$repo
$sv=ReadText (Join-Path $root 'Desktop Schematics\Services.cs')
$hk=ReadText (Join-Path $root 'Desktop Schematics\Hotkeys.cs')
$ev=ReadText (Join-Path $root 'Desktop Schematics\Events.cs')
$iss=ReadText (Join-Path $root 'installer\DesktopSchematics.iss')

Check ($sv.Contains('HotkeysDir')) 'folders.toolsHotkeysDir'
Check ($sv.Contains('EventsDir')) 'folders.toolsEventsDir'
Check ($hk.Contains('Tools.HotkeysDir')) 'folders.hotkeyDirUsed'
Check ($hk.Contains('hk-')) 'folders.hotkeyFilePrefix'
Check ($hk.Contains('.migrated')) 'folders.hotkeyMarker'
Check ($hk.Contains('AppSettings.Hotkeys')) 'folders.hotkeyLegacyRead'
Check (-not $hk.Contains('AppSettings.Hotkeys = js.Serialize')) 'folders.hotkeyNoLegacyWrite'
Check ($ev.Contains('Tools.EventsDir')) 'folders.eventDirUsed'
Check ($ev.Contains('ev-')) 'folders.eventFilePrefix'
Check ($ev.Contains('history.json')) 'folders.eventHistoryFile'
Check ($ev.Contains('.migrated')) 'folders.eventMarker'
Check ($ev.Contains('app.events.json')) 'folders.eventLegacyRead'
Check (-not $ev.Contains('WriteTextAtomic(Path')) 'folders.eventNoLegacyWrite'
Check ($iss.Contains('{app}\hotkeys')) 'folders.issHotkeysDir'
Check ($iss.Contains('{app}\events')) 'folders.issEventsDir'

Write-Output ("RESULT=" + $(if ($script:fail -eq 0) { 'PASS' } else { 'FAIL' }))
Write-Output ("FAIL=" + $script:fail)
Finalize
