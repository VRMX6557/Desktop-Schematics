$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$root = (Join-Path $repo 'Desktop Schematics')
$fail = 0
function Check([bool]$ok, [string]$name) {
    if ($ok) { Write-Output ('PASS ' + $name) }
    else { Write-Output ('FAIL ' + $name); $script:fail++ }
}

$events = Get-Content -LiteralPath (Join-Path $root 'Events.cs') -Raw -Encoding UTF8
$hotkeys = Get-Content -LiteralPath (Join-Path $root 'Hotkeys.cs') -Raw -Encoding UTF8
$settings = Get-Content -LiteralPath (Join-Path $root 'Settings.cs') -Raw -Encoding UTF8
$emptyChoice = U @(1042,1099,1073,1077,1088,1080,1090,1077,32,1087,1088,1077,1089,1077,1090,44,32,1079,1085,1072,1095,1082,1080,32,1080,1083,1080,32,1086,1082,1085,1072)
$windowMissing = U @(1054,1082,1085,1072,32,1085,1077,32,1085,1072,1081,1076,1077,1085,1072)

Check ($events.Contains('public string windows { get; set; }')) 'model.eventWindowsField'
Check ($hotkeys.Contains('public string windows { get; set; }')) 'model.hotkeyWindowsField'
Check ($events.Contains('windows = "-"')) 'model.eventWindowsDefault'
Check ($hotkeys.Contains('windows = "-"')) 'model.hotkeyWindowsDefault'
Check ([regex]::IsMatch($events, 'Types\s*=\s*new string\[\]\s*\{\s*"schedule",\s*"idle",\s*"power",\s*"monitor",\s*"foreground",\s*"process",\s*"voice"\s*\}')) 'model.typesSix'
Check ($events.Contains('public static string WindowOf(EventBinding b)')) 'model.eventWindowOf'
Check ($hotkeys.Contains('public static string WindowOf(HotkeyBinding b)')) 'model.hotkeyWindowOf'
Check ($events.Contains('ICollection<string> windowNames')) 'model.eventValidateWindows'
Check ($hotkeys.Contains('ICollection<string> windowNames')) 'model.hotkeyValidateWindows'
Check ($events.Contains('NameMarks.WindowName')) 'model.eventWindowMark'
Check ($hotkeys.Contains('NameMarks.WindowName')) 'model.hotkeyWindowMark'
Check ($settings.Contains('En["' + $emptyChoice + '"]')) 'model.locEmptyChoice'
Check ($settings.Contains('En["' + $windowMissing + '"]')) 'model.locWindowMissing'
Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
exit $(if ($fail -eq 0) { 0 } else { 1 })
