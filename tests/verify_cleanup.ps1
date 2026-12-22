# Cleanup verification (Task E): dead code must be gone, live handlers preserved.
# ASCII only; Russian literals are built with U().
$ErrorActionPreference = 'Stop'
$fail = 0

function U([int[]]$codes) {
  $sb = New-Object System.Text.StringBuilder
  foreach ($c in $codes) { [void]$sb.Append([char]$c) }
  return $sb.ToString()
}

function ReadText([string]$path) {
  return [System.IO.File]::ReadAllText($path, [System.Text.Encoding]::UTF8)
}

function Check([bool]$ok, [string]$name) {
  if ($ok) { Write-Output ('PASS ' + $name) }
  else { Write-Output ('FAIL ' + $name); $script:fail++ }
}

$root = Split-Path -Parent $PSScriptRoot
$app = Join-Path $root 'Desktop Schematics'
$settings = ReadText (Join-Path $app 'MainWindow.Settings.cs')
$events = ReadText (Join-Path $app 'MainWindow.Events.cs')
$hotkeys = ReadText (Join-Path $app 'MainWindow.Hotkeys.cs')

# 1. Dead settings button wrappers removed; combo selection handlers kept.
Check (-not $settings.Contains('SettingsTheme_Click')) 'cleanup.noSettingsThemeClick'
Check (-not $settings.Contains('SettingsLang_Click')) 'cleanup.noSettingsLangClick'
Check ($settings.Contains('void SettingsThemeCombo_SelectionChanged')) 'cleanup.themeComboHandlerAlive'
Check ($settings.Contains('void SettingsLangCombo_SelectionChanged')) 'cleanup.langComboHandlerAlive'

# 2. Dead MenuItem branch of EventEnabled_Click removed; checkbox branch kept.
Check (-not $events.Contains('MenuItem item = sender as MenuItem')) 'cleanup.noEventMenuItemBranch'
Check (-not $events.Contains('!b.enabled')) 'cleanup.noEventToggleExpression'
Check (-not $events.Contains((U @(1087,1091,1085,1082,1090,32,1084,1077,1085,1102)))) 'cleanup.noDeadMenuComment'
Check ($events.Contains('void EventEnabled_Click')) 'cleanup.eventHandlerAlive'
Check ($events.Contains('CheckBox cb = sender as CheckBox')) 'cleanup.checkBoxBranchAlive'

# 3. Debug log removed; context menu positioning kept.
Check (-not $hotkeys.Contains('menu width=')) 'cleanup.noDebugLog'
Check ($hotkeys.Contains('void ContextMenu_Opened')) 'cleanup.contextMenuHandlerAlive'

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
exit $(if ($fail -eq 0) { 0 } else { 1 })
