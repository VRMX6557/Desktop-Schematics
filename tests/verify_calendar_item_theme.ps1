. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')

# CalendarItem theme reachability harness (ASCII-only .ps1).
# The style must live outside the DatePicker Popup template: OnApplyTemplate()
# reparents _calendar and drops Border.Resources, so a style declared there
# never resolves and the system Aero CalendarItem wins.
$fail = 0
$theme = Src 'Themes/Common.xaml'

function Block([string]$text, [string]$startMarker, [string]$endMarker) {
  $a = $text.IndexOf($startMarker)
  if ($a -lt 0) { return '' }
  $b = $text.IndexOf($endMarker, $a)
  if ($b -le $a) { return '' }
  return $text.Substring($a, $b - $a)
}

$styleAt = $theme.IndexOf('<Style x:Key="DarkCalendarItemStyle"')
$popupAt = $theme.IndexOf('<Popup x:Name="PART_Popup" Grid.ColumnSpan="2"')
Check ($styleAt -ge 0) 'calitem.styleDefined'
Check ($popupAt -gt $styleAt) 'calitem.outsidePopup'
Check (-not $theme.Contains('<Border.Resources>')) 'calitem.noDeadResources'

$itemStyle = Block $theme '<Style x:Key="DarkCalendarItemStyle"' '</Style>'
Check ($itemStyle.Contains('TargetType="{x:Type CalendarItem}"')) 'calitem.targetType'
Check ($itemStyle.Contains('BorderBrush" Value="{DynamicResource BorderCol}"')) 'calitem.borderBrush'

$dayTitle = Block $itemStyle 'ResourceId=DayTitleTemplate' '</DataTemplate>'
Check ($dayTitle.Contains('TextElement.Foreground="{DynamicResource Fg}"')) 'calitem.dayTitleTextElementFg'

Check ($theme.Contains('CalendarItemStyle="{DynamicResource DarkCalendarItemStyle}"')) 'calitem.applied'

$dayStyle = Block $theme '<Style x:Key="DarkCalendarDayButtonStyle"' '</Style>'
Check ($dayStyle.Contains('Property="TextElement.Foreground" Value="#FFE0E0E0"')) 'calday.activeTextElementFg'
$inactive = Block $dayStyle 'Property="IsInactive"' '</Trigger>'
Check ($inactive.Contains('Property="TextElement.Foreground" Value="#FF8A8A92"')) 'calday.inactiveTextElementFg'

$calElement = [regex]::Match($theme, '<Calendar x:Name="PART_Calendar"[\s\S]*?/>').Value
Check ($calElement.Length -gt 0 -and $calElement.Contains('CalendarItemStyle="{DynamicResource DarkCalendarItemStyle}"')) 'calitem.onCalendar'

Finalize
