. "$PSScriptRoot\Verify-Lib.ps1"

# UI polish batch 3: source-level harness (ASCII-only .ps1).
$xaml = Src 'EventDialog.xaml'

# Task 1: time label, hour, minute and Add button share one row.
$timeLabel = U @(1042,1088,1077,1084,1103,58)
$i = $xaml.IndexOf('x:Name="HourCombo"')
$from = $xaml.LastIndexOf('<StackPanel Orientation="Horizontal"', $i)
$to = $xaml.IndexOf('</StackPanel>', $i)
$row = $xaml.Substring($from, $to - $from)
Check ($row.Contains('Content="' + $timeLabel + '"') -and
       $row.IndexOf('Content="' + $timeLabel + '"') -lt $row.IndexOf('x:Name="HourCombo"')) 'time.oneRow'

# Task 2: calendar styles live at ResourceDictionary level, not DatePicker.Resources.
$theme = Src 'Themes/Common.xaml'
$dpAt = $theme.IndexOf('<Style TargetType="{x:Type DatePicker}">')
$global = $theme.Substring(0, $dpAt)
$calAt = $global.IndexOf('x:Key="DarkCalendarDayButtonStyle"')
$calBlock = $global.Substring($calAt)
Check ($global.Contains('x:Key="DarkCalendarStyle"') -and
       $global.Contains('x:Key="DarkCalendarDayButtonStyle"') -and
       $global.Contains('x:Key="DarkCalendarButtonStyle"') -and
       $theme.Contains('Style="{StaticResource DarkCalendarStyle}"') -and
       $xaml.Contains('CalendarStyle="{StaticResource DarkCalendarStyle}"') -and
       $theme.Contains('Property="CalendarDayButtonStyle" Value="{StaticResource DarkCalendarDayButtonStyle}"') -and
       $calBlock.Contains('#FF1E1E20') -and
       $calBlock.Contains('#FFE0E0E0') -and -not $calBlock.Contains('DynamicResource')) 'calendar.globalStyles'

# Task 3: profile picker sits on the same row as ModeCombo, no "Profile:" label.
$profileLabel = U @(1055,1088,1086,1092,1080,1083,1100,58)
$hotkey = Src 'HotkeyDialog.xaml'
$eventCs = Src 'EventDialog.xaml.cs'
$hotkeyCs = Src 'HotkeyDialog.xaml.cs'
Check (-not $hotkey.Contains('Content="' + $profileLabel + '"') -and
       -not $xaml.Contains('Content="' + $profileLabel + '"')) 'profile.noLabel'
Check ($hotkey.Contains('Grid.Column="2" Grid.ColumnSpan="5" x:Name="ProfileCombo"') -and
       $xaml.Contains('Grid.Column="2" Grid.ColumnSpan="5" x:Name="ProfileCombo"')) 'profile.inlineBoth'
Check ($eventCs.Contains('ProfileCombo.Visibility = profileMode ? Visibility.Visible : Visibility.Collapsed') -and
       $hotkeyCs.Contains('ProfileCombo.Visibility = profileMode ? Visibility.Visible : Visibility.Collapsed')) 'profile.toggleBoth'

# Task 4: journal shows readable repeat mode.
$events = Src 'Events.cs'
$app = Src 'App.xaml.cs'
$mw = Src 'MainWindow.xaml'
$weekdaysWord = U @(1044,1085,1080,32,1085,1077,1076,1077,1083,1080)
$dateWord = U @(1044,1072,1090,1072)
$everyDayWord = U @(1050,1072,1078,1076,1099,1081,32,1076,1077,1085,1100)
Check ($events.Contains('public static string JournalDetail(EventBinding') -and
       $events.Contains('Loc.T("' + $weekdaysWord + '") + ": " + string.Join(", ", chosen.ToArray())') -and
       $events.Contains('Loc.T("' + $dateWord + '") + ": " + date.ToString("dd.MM.yyyy")') -and
       $events.Contains('Loc.T("' + $everyDayWord + '")')) 'journal.detailMethod'
Check ($app.Contains('EventBinding.JournalDetail(e)')) 'journal.appUses'
$history = $mw.Substring($mw.IndexOf('<DataTemplate x:Key="EventHistoryTemplate">'))
$history = $history.Substring(0, $history.IndexOf('</DataTemplate>'))
Check ($history.Contains('Text="{Binding Param}"')) 'journal.historyParamRun'

Finalize
