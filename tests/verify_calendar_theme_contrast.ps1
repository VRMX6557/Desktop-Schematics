. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')

# Calendar theme contrast harness (ASCII-only .ps1).
# Dark popup: no white frame, readable day headers/arrows, dimmed foreign dates,
# readable pills and watermark, visible focus, hover must not clear selection.
$fail = 0
$theme = Src 'Themes/Common.xaml'

function Block([string]$text, [string]$startMarker, [string]$endMarker) {
    $a = $text.IndexOf($startMarker)
    if ($a -lt 0) { return '' }
    $b = $text.IndexOf($endMarker, $a)
    if ($b -le $a) { return '' }
    return $text.Substring($a, $b - $a)
}

# 1. CalendarItem style: themed 1px border instead of native white 2px frame.
$itemStyle = Block $theme '<Style x:Key="DarkCalendarItemStyle"' '</Style>'
Check ($itemStyle.Length -gt 0) 'calitem.styleDefined'
Check ($itemStyle.Contains('TargetType="{x:Type CalendarItem}"')) 'calitem.targetType'
Check ($itemStyle.Contains('BorderBrush" Value="{DynamicResource BorderCol}"')) 'calitem.borderBrush'
Check ([regex]::IsMatch($itemStyle, 'BorderThickness" Value="[1-9][0-9]*"')) 'calitem.borderThickness'
Check ($theme.Contains('CalendarItemStyle="{DynamicResource DarkCalendarItemStyle}"')) 'calitem.applied'

# 2. Native template colors are replaced: no hardcoded dark-on-dark #FF333333,
#    no white frame, day titles and navigation arrows use the bright Fg brush.
Check (-not $theme.Contains('#FF333333') -and -not $theme.Contains('#333333')) 'calendar.noDimBrush'
Check (-not $theme.Contains('BorderBrush="#FFFFFFFF"')) 'calendar.noWhiteBorder'
Check ($itemStyle.Contains('DayTitleTemplate') -and $itemStyle.Contains('TextElement.Foreground="{DynamicResource Fg}"')) 'calendar.dayTitleFg'
Check ($itemStyle.Contains('x:Name="PART_PreviousButton"') -and $itemStyle.Contains('x:Name="PART_NextButton"')) 'calendar.navParts'
$navFg = ([regex]::Matches($itemStyle, 'Fill="\{DynamicResource Fg\}"')).Count
Check ($navFg -ge 2) 'calendar.arrowFg'

# 3. Dates outside the current month are dimmed, selected day wins.
$dayStyle = Block $theme '<Style x:Key="DarkCalendarDayButtonStyle"' '</Style>'
Check ($dayStyle.Contains('Property="IsInactive"') -and $dayStyle.Contains('Value="True"')) 'calendar.foreignDatesDim'
Check ($dayStyle.IndexOf('Property="IsInactive"') -lt $dayStyle.IndexOf('Property="IsSelected"')) 'calendar.selectedWins'

# 4. Placeholder and secondary captions must not use the dim token.
$pickerAt = $theme.IndexOf('<Style TargetType="{x:Type DatePicker}"')
$picker = if ($pickerAt -ge 0) { $theme.Substring($pickerAt) } else { '' }
$watermark = Block $picker 'x:Name="WatermarkText"' '/>'
Check ($watermark.Contains('Foreground="{DynamicResource Fg}"')) 'watermark.contrast'
$implicitText = Block $picker '<Style TargetType="{x:Type TextBlock}">' '</Style>'
Check ($implicitText.Contains('Value="{DynamicResource Fg}"')) 'captions.contrast'

# 5. Weekday pills: focus indicator, no focus suppression, readable text,
#    hover trigger before checked trigger so hover keeps the selected fill.
$pillStyle = Block $theme '<Style x:Key="WeekdayPill"' '</Style>'
Check ($pillStyle.Length -gt 0 -and -not $pillStyle.Contains('FocusVisualStyle" Value="{x:Null}"')) 'pill.focusNotSuppressed'
Check ($pillStyle.Contains('Property="FocusVisualStyle"') -and $pillStyle.Contains('BorderBrush="{DynamicResource Accent}"')) 'pill.focusVisual'
Check ($pillStyle.Contains('Foreground="{DynamicResource Fg}"') -and -not $pillStyle.Contains('Foreground="{DynamicResource FgDim}"')) 'pill.textContrast'
$hoverAt = $pillStyle.IndexOf('Property="IsMouseOver"')
$checkedAt = $pillStyle.IndexOf('Property="IsChecked"')
Check ($hoverAt -ge 0 -and $checkedAt -gt $hoverAt) 'pill.hoverBeforeChecked'

# 6. Keep the contract of the older once-date harness: explicit Calendar style
#    with bright foreground, no local Foreground on PART_Calendar.
$compat = Block $picker '<Style TargetType="{x:Type Calendar}"' '</Style>'
Check ($compat.Contains('<Setter Property="Foreground" Value="{DynamicResource Fg}"/>')) 'compat.calendarFg'
$calElement = [regex]::Match($theme, '<Calendar x:Name="PART_Calendar"[\s\S]*?/>').Value
Check ($calElement.Length -gt 0 -and -not $calElement.Contains('Foreground')) 'compat.calendarElementFg'

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
exit $(if ($fail -eq 0) { 0 } else { 1 })
