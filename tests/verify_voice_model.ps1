$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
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

$voice = ReadText 'Voice.cs'
$events = ReadText 'Events.cs'
$msgCommand = U @(1059,1082,1072,1078,1080,1090,1077,32,1075,1086,1083,1086,1089,1086,1074,1091,1102,32,1082,1086,1084,1072,1085,1076,1091)
$msgWake = U @(1059,1082,1072,1078,1080,1090,1077,32,1082,1086,1076,1086,1074,1091,1102,32,1092,1088,1072,1079,1091)
$typeName = U @(1043,1086,1083,1086,1089,1086,1074,1072,1103,32,1082,1086,1084,1072,1085,1076,1072)

Check ($voice -ne '') 'voice.fileExists'
Check ($voice.Contains('class VoiceSettings')) 'voice.settingsClass'
Check ($voice.Contains('public bool allowRecording { get; set; }')) 'voice.allowRecording'
Check ($voice.Contains('public int deviceIndex { get; set; }')) 'voice.deviceIndex'
Check ($voice.Contains('public string language { get; set; }')) 'voice.language'
Check ($voice.Contains('public int timeoutMs { get; set; }')) 'voice.timeoutMs'
Check ([regex]::IsMatch($voice, '(?s)VoiceSettings\(\)\s*\{.*?allowRecording\s*=\s*true;')) 'voice.allowRecordingDefault'
Check ([regex]::IsMatch($voice, '(?s)VoiceSettings\(\)\s*\{.*?deviceIndex\s*=\s*-1;')) 'voice.deviceIndexDefault'
Check ([regex]::IsMatch($voice, '(?s)VoiceSettings\(\)\s*\{.*?timeoutMs\s*=\s*5000;')) 'voice.timeoutDefault'
Check ($voice.Contains('class VoiceStore')) 'voice.storeClass'
Check ($voice.Contains('public static VoiceSettings Load()')) 'voice.storeLoad'
Check ($voice.Contains('public static void Save(VoiceSettings settings)')) 'voice.storeSave'
Check ($voice.Contains('app.voice.json')) 'voice.storePath'
Check ($voice.Contains('JavaScriptSerializer')) 'voice.storeSerializer'
Check ($voice.Contains('Tools.Root')) 'voice.storeRoot'
Check ($voice.Contains('WriteTextAtomic')) 'voice.storeAtomicWrite'

Check ($events.Contains('public string voiceMode { get; set; }')) 'model.voiceMode'
Check ($events.Contains('public string wakeWord { get; set; }')) 'model.wakeWord'
Check ($events.Contains('"schedule", "idle", "power", "monitor", "foreground", "process", "voice"')) 'model.typesSeven'
Check ($events.Contains('case "voice": return Loc.T("' + $typeName + '")')) 'model.voiceTypeName'
Check ($events.Contains('case "voice":')) 'model.voiceValidate'
Check ($events.Contains('Loc.T("' + $msgCommand + '")')) 'model.voiceCommandMessage'
Check ($events.Contains('Loc.T("' + $msgWake + '")')) 'model.voiceWakeMessage'
Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
exit $(if ($fail -eq 0) { 0 } else { 1 })
