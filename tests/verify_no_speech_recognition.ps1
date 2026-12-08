. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$fail = 0

$events = Src 'Events.cs'
$triggers = Src 'EventTriggers.cs'

Check (-not $events.Contains('public string voiceMode')) 'nospeech.noVoiceModeField'
Check (-not $events.Contains('public string wakeWord')) 'nospeech.noWakeWordField'
Check (-not $events.Contains('case "voice":')) 'nospeech.noVoiceCase'
Check ($events.Contains('public static readonly string[] Types = new string[] { "schedule", "idle", "power", "monitor", "foreground", "process" };')) 'nospeech.sixTypes'
Check ($events.Contains('b.type == "voice"')) 'nospeech.legacyFilter'
Check ($events.Contains('events legacy voice rule ignored')) 'nospeech.legacyLog'
Check (-not $triggers.Contains('case "voice":')) 'nospeech.noVoiceTriggerCase'

$dialogXaml = Src 'EventDialog.xaml'
$dialogCs = Src 'EventDialog.xaml.cs'
$mainXaml = Src 'MainWindow.xaml'
$mainCs = Src 'MainWindow'
$app = Src 'App.xaml.cs'
$settings = Src 'Settings.cs'
Check (-not $dialogXaml.Contains('VoicePanel')) 'nospeech.noVoicePanel'
Check (-not $dialogXaml.Contains('VoiceModeCombo')) 'nospeech.noVoiceModeCombo'
Check (-not $dialogXaml.Contains('WakeWordBox')) 'nospeech.noWakeWordBox'
Check (-not $dialogXaml.Contains('WakeWordMicButton')) 'nospeech.noWakeMic'
Check (-not $dialogXaml.Contains('CommandBox')) 'nospeech.noCommandBox'
Check (-not $dialogXaml.Contains('CommandMicButton')) 'nospeech.noCommandMic'
Check (-not $dialogCs.Contains('VoiceTriggerService')) 'nospeech.noDialogService'
Check (-not $dialogCs.Contains('WakeWord')) 'nospeech.noDialogWake'
Check (-not $mainXaml.Contains('VoiceAllowRecording')) 'nospeech.noSettingsAllow'
Check (-not $mainXaml.Contains('VoiceDeviceCombo')) 'nospeech.noSettingsDevice'
Check (-not $mainCs.Contains('VoiceTriggerService')) 'nospeech.noMainService'
Check (-not $mainCs.Contains('selVoiceAllow')) 'nospeech.noMainVoiceFields'
Check (-not $app.Contains('VoiceTriggerService')) 'nospeech.noAppService'
$voiceLabel = U(1053,1086,1083,1086,1089,1086,1074,1070,1103,32,1082,1086,1084,1070,1085,1076,1070)
Check (-not $settings.Contains($voiceLabel)) 'nospeech.noVoiceLocalization'

# Task 3: speech source files, dependencies and model must be gone.
$root = Split-Path -Parent $PSScriptRoot
$appDir = Join-Path $root 'Desktop Schematics'
Check (-not (Test-Path -LiteralPath (Join-Path $appDir 'Services.Voice.cs'))) 'nospeech.noVoiceServiceFile'
Check (-not (Test-Path -LiteralPath (Join-Path $appDir 'EventTriggers.Voice.cs'))) 'nospeech.noVoiceTriggerFile'
Check (-not (Test-Path -LiteralPath (Join-Path $appDir 'Voice.cs'))) 'nospeech.noVoiceStoreFile'
$voskDir = Join-Path $appDir 'Vosk'
Check (-not (Test-Path -LiteralPath $voskDir)) 'nospeech.noVoskWrappers'
$modelDir = Join-Path $appDir 'model\vosk-model-small-ru-0.22'
Check (-not (Test-Path -LiteralPath $modelDir)) 'nospeech.noVoskModel'
$csproj = Src 'MonitorPresets.csproj'
Check (-not $csproj.Contains('System.Speech')) 'nospeech.noSystemSpeechRef'
Check (-not $csproj.Contains('Microsoft.Speech')) 'nospeech.noMicrosoftSpeechRef'
Check (-not $csproj.Contains('Services.Voice.cs')) 'nospeech.noVoiceServiceCompile'
Check (-not $csproj.Contains('Voice.cs')) 'nospeech.noVoiceStoreCompile'
Check (-not $csproj.Contains('EventTriggers.Voice.cs')) 'nospeech.noVoiceTriggerCompile'
Check (-not $csproj.Contains('Vosk\')) 'nospeech.noVoskCompile'
Check (-not $csproj.Contains('libvosk.dll')) 'nospeech.noVoskContent'
Check (-not $csproj.Contains('model\**\*')) 'nospeech.noModelContent'
$iss = ReadText (Join-Path $root 'installer\DesktopSchematics.iss')
Check (-not $iss.Contains('vosk')) 'nospeech.noSetupVosk'

# Task 4: voice harnesses must not be referenced or left on disk.
$aggregator = ReadText (Join-Path $PSScriptRoot 'run_verify_all.ps1')
Check (-not $aggregator.Contains('verify_voice_')) 'nospeech.noVoiceHarnessEntries'
$voiceHarnesses = @(Get-ChildItem -LiteralPath $PSScriptRoot -Filter 'verify_voice_*.ps1' -File)
Check ($voiceHarnesses.Count -eq 0) 'nospeech.noVoiceHarnessFiles'

Finalize
