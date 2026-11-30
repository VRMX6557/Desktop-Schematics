# RED/GREEN harness: empty hotkey list explains itself.
# Pure ASCII; Russian strings are assembled by U().
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0

$xaml = try { Src 'MainWindow.xaml' } catch { '' }
$start = $xaml.IndexOf('x:Name="HotkeyList"')
$end = $xaml.IndexOf('x:Name="EventList"')
$hot = ''
if ($start -ge 0 -and $end -gt $start) {
  $from = [Math]::Max(0, $start - 300)
  $hot = $xaml.Substring($from, $end - $from)
}

$hint1 = U @(1043,1086,1088,1103,1095,1080,1077,32,1082,1083,1072,1074,1080,1096,1080,32,1087,1086,1103,1074,1103,1090,1089,1103,32,1079,1076,1077,1089,1100)
$hint2 = U @(1053,1072,1078,1084,1080,1090,1077,32,171,1057,1086,1079,1076,1072,1090,1100,187,44,32,1095,1090,1086,1073,1099,32,1085,1072,1079,1085,1072,1095,1080,1090,1100,32,1089,1086,1095,1077,1090,1072,1085,1080,1077,32,1076,1083,1103,32,1087,1088,1086,1092,1080,1083,1103,32,1080,1083,1080,32,1089,1093,1077,1084,1099,46)

$code = try { Src 'MainWindow.Hotkeys.cs' } catch { '' }

Check ($hot.Length -gt 0) 'empty.regionFound'
Check ($hot.Contains($hint1) -and $hot.Contains($hint2)) 'empty.text'
Check ($hot.Contains('IsHitTestVisible="False"')) 'empty.mouseTransparent'
Check ($hot.Contains('HotkeysEmpty') -and $hot.Contains('RelativeSource') -and $hot.Contains('Value="True"')) 'empty.triggerUsesRealState'
Check (-not $hot.Contains('Items.Count')) 'empty.noItemsCountTrigger'
Check ($code.Contains('DependencyProperty.Register("HotkeysEmpty"')) 'empty.stateProperty'
Check ($code.Contains('!items.Any(i => i is HotkeyBinding)')) 'empty.ignoresCreateMarker'
Check ($code.Contains('HotkeysEmpty = empty;')) 'empty.stateUpdated'
Check ($hot.Contains('Foreground="{StaticResource FgDim}"')) 'empty.dimText'
Check ($hot.Contains('HorizontalAlignment="Center"') -and $hot.Contains('VerticalAlignment="Center"')) 'empty.centered'
Check (-not $hot.Contains('Loc.T')) 'empty.noLocChanges'
Check ($hot.Contains('ContextMenu="{StaticResource HotkeyEmptyMenu}"')) 'empty.contextMenuKept'

Finalize
