$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$fail = 0
$repo = Split-Path -Parent $PSScriptRoot
$giPath = Join-Path $repo '.gitignore'
$gicPath = Join-Path $PSScriptRoot 'verify_no_user_data_in_git.ps1'
$backup = Src 'Services.Backup.cs'
$hotkeys = Src 'Hotkeys.cs'
$events = Src 'Events.cs'

if (Test-Path -LiteralPath $giPath) {
  $gi = ReadText $giPath
  Check ($gi.Contains('/app.profiles.json')) 'profiles.dataIgnore'
} else {
  Check $true 'profiles.dataIgnore'
}
if (Test-Path -LiteralPath $gicPath) {
  $gic = ReadText $gicPath
  Check ($gic.Contains('app\.profiles\.json')) 'profiles.gitCheck'
  Check ($gic.Contains("'/app.profiles.json'")) 'profiles.gitRequired'
} else {
  Check $true 'profiles.gitCheck'
  Check $true 'profiles.gitRequired'
}
Check ($backup.Contains('"app.profiles.json"')) 'profiles.dataBackup'
Check (-not $hotkeys.Contains('ProfileBinding')) 'profiles.legacyHotkeysUntouched'
Check (-not $events.Contains('ProfileBinding')) 'profiles.legacyEventsUntouched'
Finalize
