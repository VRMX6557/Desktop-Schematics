$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$fail = 0
$xaml = Src 'EventDialog.xaml'
$code = Src 'EventDialog.xaml.cs'
$voice = Src 'Services.Voice.cs'

Check ($xaml.Contains('x:Name="WakeWordMicButton"')) 'voiceMic.wakeButton'
Check ($xaml.Contains('x:Name="CommandMicButton"')) 'voiceMic.commandButton'
Check ($xaml.Contains('Click="WakeWordMicButton_Click"')) 'voiceMic.wakeHandler'
Check ($xaml.Contains('Click="CommandMicButton_Click"')) 'voiceMic.commandHandler'
Check ($code.Contains('void WakeWordMicButton_Click(')) 'voiceMic.wakeCode'
Check ($code.Contains('void CommandMicButton_Click(')) 'voiceMic.commandCode'
Check ($code.Contains('CapturePhrase(')) 'voiceMic.capture'
Check ($code.Contains('CancelDictation()')) 'voiceMic.cancel'
Check ($code.Contains('Dispatcher.BeginInvoke')) 'voiceMic.uiThread'
Check ($voice.Contains('System.Speech.Recognition.DictationGrammar')) 'voiceMic.grammar'
Check ($xaml.Contains('Fill="{DynamicResource Fg}"')) 'voiceMic.vectorIcon'
Check ($xaml.Contains('<ColumnDefinition Width="36"/>')) 'voiceMic.fullWidthColumn'
Check ($xaml.Contains('<Grid Margin="0,0,0,6">') -and $xaml.Contains('<Grid Margin="0,0,0,0">')) 'voiceMic.rightEdgeAligned'
$emoji = [char]::ConvertFromUtf32(127908)
Check (-not $xaml.Contains($emoji)) 'voiceMic.noEmoji'
Check ($voice.Contains('void FinishDictation()')) 'voiceMic.finish'
Finalize
