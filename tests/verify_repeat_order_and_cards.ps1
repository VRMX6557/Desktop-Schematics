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

Finalize
