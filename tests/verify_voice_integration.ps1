$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$fail = 0
$app = Src 'App.xaml.cs'
$events = Src 'Events.cs'
$settings = Src 'MainWindow.Settings.cs'

Check ($app.Contains('VoiceTriggerService.Instance.Start()')) 'app.voiceStart'
Check ($app.Contains('VoiceTriggerService.Instance.Stop()')) 'app.voiceStop'
Check ($app.Contains('VoiceTriggerService.Instance.ApplySettings(')) 'app.voiceApplySettings'
Check ($events.Contains('VoiceTriggerService.Instance.CommandRecognized += OnVoiceCommand;')) 'events.voiceSubscribe'
Check ($events.Contains('VoiceTriggerService.Instance.CommandRecognized -= OnVoiceCommand;')) 'events.voiceUnsubscribe'
Check ($events.Contains('NotifyVoice(phrase)')) 'events.voiceNotifyCall'
Check ($events.Contains('static void OnVoiceCommand(string phrase)')) 'events.voiceHandler'
Check ($settings.Contains('VoiceTriggerService.Instance.ApplySettings(voice,')) 'settings.voiceApplyAfterApply'

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
exit $(if ($fail -eq 0) { 0 } else { 1 })
