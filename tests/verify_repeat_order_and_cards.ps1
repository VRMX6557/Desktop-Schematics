. "$PSScriptRoot\Verify-Lib.ps1"

# Repeat editor polish: source-level harness (ASCII-only .ps1).
$xaml = Src 'EventDialog.xaml'
$theme = Src 'Themes/Common.xaml'

# Task 1: short date fits 128 px; calendar popup uses dark day/button styles.
Check ($xaml.Contains('x:Name="OnceDatePicker" Width="128"') -and $xaml.Contains('SelectedDateFormat="Short"')) 'date.shortFormat'
Check ($theme.Contains('TargetType="{x:Type CalendarDayButton}"') -and $theme.Contains('Property="IsSelected"')) 'calendar.darkDayButton'
Check ($theme.Contains('TargetType="{x:Type CalendarButton}"')) 'calendar.darkCalendarButton'

# Task 2: repeat row is above the time entry row.
$repeatLabel = U @(1055,1086,1074,1090,1086,1088,58)
Check ($xaml.IndexOf('Content="' + $repeatLabel + '"') -lt $xaml.IndexOf('x:Name="HourCombo"')) 'order.repeatBeforeTime'

# Task 3: every schedule card shows its repeat mode; weekly/once formats stay.
$events = Src 'Events.cs'
$repeatWord = U @(1087,1086,1074,1090,1086,1088)
$dailyWord = U @(1082,1072,1078,1076,1099,1081,32,1076,1077,1085,1100)
$onceWord = U @(1086,1076,1080,1085,32,1088,1072,1079)
Check ($events.Contains('Loc.T("' + $repeatWord + '") + ": " + Loc.T("' + $dailyWord + '")')) 'card.dailyRepeat'
Check ($events.Contains('Loc.T("' + $repeatWord + '") + ": " + string.Join(", ", chosen.ToArray())')) 'card.weeklyKept'
Check ($events.Contains('Loc.T("' + $onceWord + '") + ": " + date.ToString("dd.MM.yyyy")')) 'card.onceKept'
Check ($events.Contains('ScheduleDetail(this)') -and -not $events.Contains('if (scheduleMode == "weekly" || scheduleMode == "once")')) 'card.allModes'

Finalize
