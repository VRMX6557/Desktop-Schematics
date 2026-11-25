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

Finalize
