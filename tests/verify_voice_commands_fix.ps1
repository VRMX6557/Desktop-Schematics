$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$fail = 0
$voice = Src 'Services.Voice.cs'
$events = Src 'Events.cs'

Check (!$voice.Contains('expectedPhrase')) 'voiceFix.noExpectedPhrase'
Check ($voice.Contains('CollectVoicePhrases(rules, !wakeArmed)')) 'voiceFix.grammarByState'
Check ($voice.Contains('IsContinuousCommand(rules, text)')) 'voiceFix.continuousIndependent'
Check (!$voice.Contains('HasWakeRules()) return')) 'voiceFix.noWakeFilter'
Check ($voice.Contains('System.Threading.Timer wakeTimer')) 'voiceFix.wakeTimerField'
Check ($voice.Contains('void OnWakeTimeout(object state)')) 'voiceFix.timerCallback'
Check ($voice.Contains('wakeTimer.Change(')) 'voiceFix.timerArmed'
Check ($voice.Contains('wakeTimer.Dispose()')) 'voiceFix.timerDisposed'
Check ($voice.Contains('wakeArmed = false;')) 'voiceFix.disarmsOnCommand'
Check ($events.Contains('FindVoiceRules(')) 'voiceFix.fireAllMatches'
Finalize
