$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$fail = 0
$dir = Join-Path (Split-Path -Parent $PSScriptRoot) 'Desktop Schematics'
$q = [char]34
$dx = ReadText (Join-Path $dir 'EventDialog.xaml')
$dc = ReadText (Join-Path $dir 'EventDialog.xaml.cs')
$mx = ReadText (Join-Path $dir 'MainWindow.xaml')
$mw = Src 'MainWindow'
$sc = Src 'MainWindow.Settings.cs'
$loc = ReadText (Join-Path $dir 'Settings.cs')

$wake = U @(1057,32,1082,1086,1076,1086,1074,1086,1081,32,1092,1088,1072,1079,1086,1081)
$cont = U @(1041,1077,1079,32,1082,1086,1076,1086,1074,1086,1081,32,1092,1088,1072,1079,1099)
$wakeLabel = U @(1050,1086,1076,1086,1074,1072,1103,32,1092,1088,1072,1079,1072,58)
$cmdLabel = U @(1050,1086,1084,1072,1085,1076,1072,58)
$allow = U @(1056,1072,1079,1088,1077,1096,1080,1090,1100,32,1079,1072,1087,1080,1089,1099,1074,1072,1090,1100,32,1075,1086,1083,1086,1089)
$defaultDevice = U @(1059,1089,1090,1088,1086,1081,1089,1090,1074,1086,32,1087,1086,32,1091,1084,1086,1083,1095,1072,1085,1080,1102)
$deviceLabel = U @(1059,1089,1090,1088,1086,1081,1089,1090,1074,1086,58)
$voiceType = U @(1043,1086,1083,1086,1089,1086,1074,1072,1103,32,1082,1086,1084,1072,1085,1076,1072)
$wakeHint = U @(1042,1074,1077,1076,1080,1090,1077,32,1082,1086,1076,1086,1074,1091,1102,32,1092,1088,1072,1079,1091)
$znachki = U @(1047,1085,1072,1095,1082,1080)

Check ($dx.Contains('x:Name="VoicePanel"')) 'event.voicePanel'
Check ($dx.Contains('x:Name="VoiceModeCombo"')) 'event.voiceModeCombo'
Check ($dx.Contains('x:Name="WakeWordBox"')) 'event.wakeWordBox'
Check ($dx.Contains('x:Name="CommandBox"')) 'event.commandBox'
Check ($dc.Contains('AddChoice(VoiceModeCombo, Loc.T(' + $q + $wake + $q + '), "wake", false);')) 'event.wakeChoice'
Check ($dc.Contains('AddChoice(VoiceModeCombo, Loc.T(' + $q + $cont + $q + '), "continuous", false);')) 'event.continuousChoice'
Check ($dc.Contains('VoicePanel.Visibility = type == "voice" ? Visibility.Visible : Visibility.Collapsed;')) 'event.voiceVisibility'
Check ($dc.Contains('case "voice":')) 'event.buildParamCase'
Check ($dc.Contains('return CommandBox.Text.Trim();')) 'event.commandInParam'
$iMode = $dx.IndexOf('x:Name="VoiceModeCombo"')
$iModeRowStart = $dx.LastIndexOf('<Grid Margin=', $iMode)
$iWake = $dx.IndexOf('x:Name="WakeWordBox"')
$iWakeStart = $dx.LastIndexOf('<TextBox', $iWake)
$wakeTag = $dx.Substring($iWakeStart, $dx.IndexOf('/>', $iWake) - $iWakeStart)
$iHint = $dx.IndexOf('x:Name="WakeWordHint"')
$iHintStart = $dx.LastIndexOf('<TextBlock', $iHint)
$hintTag = $dx.Substring($iHintStart, $dx.IndexOf('/>', $iHint) - $iHintStart)
$iCmd = $dx.IndexOf('x:Name="CommandBox"')
$iCmdStart = $dx.LastIndexOf('<TextBox', $iCmd)
$cmdTag = $dx.Substring($iCmdStart, $dx.IndexOf('/>', $iCmd) - $iCmdStart)
$iCmdRowStart = $dx.LastIndexOf('<Grid Margin=', $iCmd)
$iCmdRowEnd = $dx.IndexOf('</Grid>', $iCmd)
$modeRow = $dx.Substring($iModeRowStart, $iCmdRowStart - $iModeRowStart)
$cmdRow = $dx.Substring($iCmdRowStart, $iCmdRowEnd - $iCmdRowStart)
Check ($modeRow.Contains('x:Name="WakeWordPanel"')) 'event.wakeOnModeRow'
Check ($modeRow.Contains('x:Name="WakeWordBox"')) 'event.wakeBoxOnModeRow'
Check ($modeRow.Contains('Width="160"')) 'event.modeComboNarrow'
Check (!$dx.Substring($iCmdRowStart).Contains('x:Name="WakeWordPanel"')) 'event.noSeparateWakeRow'
Check (!$dx.Contains('Content="' + $wakeLabel + '"')) 'event.noWakeLabel'
Check ($modeRow.Contains('Width="*"')) 'event.modeRowStretchColumn'
Check ($wakeTag.Contains('HorizontalAlignment="Stretch"')) 'event.wakeBoxStretch'
Check (!$wakeTag.Contains('Width=')) 'event.wakeBoxNoFixedWidth'
Check ($cmdTag.Contains('HorizontalAlignment="Stretch"')) 'event.commandBoxStretch'
Check (!$cmdTag.Contains('Width=')) 'event.commandBoxNoFixedWidth'
Check ($modeRow.Contains('<Grid x:Name="WakeWordPanel"')) 'event.wakePanelIsGrid'
Check ($wakeTag.Contains('Grid.Column="0"')) 'event.wakeBoxInStretchCell'
Check ($modeRow.Contains('Margin="0,0,0,6"') -and $cmdRow.Contains('Margin="0,0,0,0"')) 'event.wakeAndCommandRightEdges'
Check ($dc.Contains('b.voiceMode = SelectedTag(VoiceModeCombo);')) 'event.saveVoiceMode'
Check ($dc.Contains('b.wakeWord = WakeWordBox.Text.Trim();')) 'event.saveWakeWord'
Check ($dc.Contains('case "voice":')) 'event.restoreCase'

# Подсказка внутри поля кодовой фразы: серый watermark, который не пишется в данные.
Check ($dx.Contains('x:Name="WakeWordHint"')) 'event.wakeHint'
Check ($dx.Contains('Text="' + $wakeHint + '"')) 'event.wakeHintText'
Check ($hintTag.Contains('FontStyle="Italic"')) 'event.wakeHintItalic'
Check ($wakeTag.Contains('TextChanged="WakeWordBox_TextChanged"')) 'event.wakeHintTextChanged'
Check ($wakeTag.Contains('GotFocus="WakeWordBox_GotFocus"')) 'event.wakeHintGotFocus'
Check ($wakeTag.Contains('LostFocus="WakeWordBox_LostFocus"')) 'event.wakeHintLostFocus'
Check ($dc.Contains('WakeWordHint.Visibility = string.IsNullOrEmpty(WakeWordBox.Text)')) 'event.wakeHintLogic'
Check (!$dc.Contains('WakeWordBox.Text = ' + $q + $wakeHint + $q)) 'event.wakeHintNotStored'

Check ($mx.Contains('x:Name="VoiceAllowRecording"')) 'settings.allowCheckBox'
Check ($mx.Contains('x:Name="VoiceDeviceCombo"')) 'settings.deviceCombo'
Check ($mx.Contains('Checked="VoiceAllowRecording_Changed"')) 'settings.allowHandler'
Check ($mx.Contains('SelectionChanged="VoiceDeviceCombo_SelectionChanged"')) 'settings.deviceHandler'
$iAllow = $mx.IndexOf('x:Name="VoiceAllowRecording"')
$iAllowRowStart = $mx.LastIndexOf('<StackPanel Orientation="Horizontal"', $iAllow)
$iAllowRowEnd = $mx.IndexOf('</StackPanel>', $iAllow)
$allowRow = $mx.Substring($iAllowRowStart, $iAllowRowEnd - $iAllowRowStart)
Check ($allowRow.Contains('x:Name="VoiceDeviceCombo"')) 'settings.deviceOnAllowRow'
Check (!$allowRow.Contains('<TextBlock')) 'settings.noDeviceLabelOnRow'
Check (!$mx.Contains('Text="' + $deviceLabel + '"')) 'settings.noDeviceLabel'
$iStart = $mx.IndexOf('x:Name="SettingsAutostart"')
$iLog = $mx.IndexOf('x:Name="SettingsShowLog"')
Check ($iAllow -gt $iStart -and $iAllow -lt $iLog) 'settings.inSystemGroup'

Check ($mw.Contains('baseVoiceAllow')) 'model.baseVoiceAllow'
Check ($mw.Contains('baseVoiceDevice')) 'model.baseVoiceDevice'
Check ($mw.Contains('selVoiceAllow')) 'model.selVoiceAllow'
Check ($mw.Contains('selVoiceDevice')) 'model.selVoiceDevice'
Check ($sc.Contains('VoiceDeviceCombo.Items.Add(Loc.T(' + $q + $defaultDevice + $q + '));')) 'settings.defaultDeviceFirst'
Check ($sc.Contains('VoiceDeviceCombo.IsEnabled = selVoiceAllow;')) 'settings.listFollowsAllow'
Check ($sc.Contains('VoiceAllowRecording.IsChecked = selVoiceAllow;')) 'settings.allowRestored'
Check ($sc.Contains('selVoiceAllow != baseVoiceAllow')) 'settings.pendingAllow'
Check ($sc.Contains('selVoiceDevice != baseVoiceDevice')) 'settings.pendingDevice'
Check ($sc.Contains('SetItalic(VoiceAllowRecording,')) 'settings.italicAllow'
Check ($sc.Contains('SetItalic(VoiceDeviceCombo,')) 'settings.italicDevice'
Check ($sc.Contains('VoiceStore.Save(')) 'settings.voiceSave'

Check ($loc.Contains('En[' + $q + $wake + $q + ']')) 'loc.wake'
Check ($loc.Contains('En[' + $q + $cont + $q + ']')) 'loc.continuous'
Check ($loc.Contains('En[' + $q + $wakeLabel + $q + ']')) 'loc.wakeLabel'
Check ($loc.Contains('En[' + $q + $cmdLabel + $q + ']')) 'loc.commandLabel'
Check ($loc.Contains('En[' + $q + $allow + $q + ']')) 'loc.allow'
Check ($loc.Contains('En[' + $q + $defaultDevice + $q + ']')) 'loc.defaultDevice'
Check ($loc.Contains('En[' + $q + $deviceLabel + $q + ']')) 'loc.deviceLabel'
Check ($loc.Contains('En[' + $q + $voiceType + $q + ']')) 'loc.voiceType'

# Кнопка микрофона кодовой фразы скрывается вместе с полем при режиме "Без кодовой фразы".
Check ($dc.Contains('WakeWordMicButton.Visibility = WakeWordPanel.Visibility;')) 'event.micFollowsWakePanel'
Check (!$dc.Contains('AddChoice(IconCombo, Loc.T(' + $q + $znachki + $q + '), EventStore.FromPreset, false);')) 'event.noFromPresetIconChoice'

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
exit $(if ($fail -eq 0) { 0 } else { 1 })
