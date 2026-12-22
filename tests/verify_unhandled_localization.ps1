# Unhandled-exception MessageBox localization harness. ASCII only; Russian via U().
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
$appCode = ReadText (Join-Path $app 'App.xaml.cs')
$settings = ReadText (Join-Path $app 'Settings.cs')

$msg = U(@(1055,1088,1086,1080,1079,1086,1096,1083,1072,32,1085,1077,1087,1088,1077,1076,1074,1080,1076,1077,1085,1085,1072,1103,32,1086,1096,1080,1073,1082,1072,46,32,1055,1086,1076,1088,1086,1073,1085,1086,1089,1090,1080,32,1079,1072,1087,1080,1089,1072,1085,1099,32,1074,32,1083,1086,1075,58,92,110))
$title = U(@(1054,1096,1080,1073,1082,1072,32,68,101,115,107,116,111,112,32,83,99,104,101,109,97,116,105,99,115))

$q = [char]34
Check ($appCode.Contains('Loc.T(' + $q + $msg + $q + ') + logPath')) 'unhandled.messageLocalized'
Check ($appCode.Contains('Loc.T(' + $q + $title + $q + ')')) 'unhandled.titleLocalized'
Check ($settings.Contains('En[' + $q + $msg + $q + ']')) 'unhandled.messageEnKey'
Check ($settings.Contains('En[' + $q + $title + $q + ']')) 'unhandled.titleEnKey'

Write-Output ('HARNESS_FAIL=' + $fail)
exit $fail
