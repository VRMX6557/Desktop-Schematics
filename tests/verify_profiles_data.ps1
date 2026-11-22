$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$fail = 0
$repo = Split-Path -Parent $PSScriptRoot
$gi = ReadText (Join-Path $repo '.gitignore')
$gic = ReadText (Join-Path $PSScriptRoot 'verify_no_user_data_in_git.ps1')
$backup = Src 'Services.Backup.cs'
$hotkeys = Src 'Hotkeys.cs'
$events = Src 'Events.cs'

Check ($gi.Contains('/app.profiles.json')) 'profiles.dataIgnore'
Check ($gic.Contains('app\.profiles\.json')) 'profiles.gitCheck'
Check ($gic.Contains("'/app.profiles.json'")) 'profiles.gitRequired'
Check ($backup.Contains('"app.profiles.json"')) 'profiles.dataBackup'
Check (-not $hotkeys.Contains('ProfileBinding')) 'profiles.legacyHotkeysUntouched'
Check (-not $events.Contains('ProfileBinding')) 'profiles.legacyEventsUntouched'
Finalize
