$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
# RED/GREEN harness: task 12 (typed editors) + task 1 of idle-units-and-spacing plan.
# Pure ASCII: Russian literals are assembled from Unicode code points by U().
$root = (Join-Path $repo 'Desktop Schematics')
$fail = 0
function Check([bool]$ok, [string]$name) {
    if ($ok) { Write-Output ('PASS ' + $name) }
    else { Write-Output ('FAIL ' + $name); $script:fail++ }
}
function ReadText([string]$name) {
    $p = Join-Path $root $name
    if (Test-Path -LiteralPath $p) { return (Get-Content -LiteralPath $p -Raw -Encoding UTF8) }
    return ''
}
function U([int[]]$codes) {
    $sb = New-Object System.Text.StringBuilder
    foreach ($c in $codes) { [void]$sb.Append([char]$c) }
    return $sb.ToString()
}
function BlockAfter([string]$text, [string]$marker) {
    $i = $text.IndexOf($marker)
    if ($i -lt 0) { return '' }
    $open = $text.IndexOf('{', $i)
    if ($open -lt 0) { return '' }
    $depth = 0
    for ($j = $open; $j -lt $text.Length; $j++) {
        $c = $text[$j]
        if ($c -eq '{') { $depth++ }
        elseif ($c -eq '}') {
            $depth--
            if ($depth -eq 0) { return $text.Substring($open + 1, $j - $open - 1) }
        }
    }
    return ''
}

$xaml = ReadText 'EventDialog.xaml'
$code = ReadText 'EventDialog.xaml.cs'
$settings = ReadText 'Settings.cs'
$darkTheme = ReadText 'Themes\Dark.xaml'
$lightTheme = ReadText 'Themes\Light.xaml'
# Shared styles moved to Common.xaml: check attributes across all three theme files.
$commonTheme = ReadText 'Themes\Common.xaml'
$allThemes = $darkTheme + "`n" + $lightTheme + "`n" + $commonTheme

# Russian literals (ASCII source only).
$delayCaption = U @(0x0417,0x0430,0x0434,0x0435,0x0440,0x0436,0x043A,0x0430,0x003A)
$delaySec = U @(0x0441,0x0435,0x043A,0x002E)
$disconnected = U @(0x043D,0x0435,0x0020,0x043F,0x043E,0x0434,0x043A,0x043B,0x044E,0x0447,0x0451,0x043D)
$secWord = U @(0x0421,0x0435,0x043A,0x0443,0x043D,0x0434,0x003A)
$minWord = U @(0x041C,0x0438,0x043D,0x0443,0x0442,0x003A)
$oldMinWord = U @(0x041C,0x0438,0x043D,0x0443,0x0442)
$secShort = U @(0x0441)
$minShort = U @(0x043C,0x0438,0x043D)
$presetCaption = U @(0x0421,0x0445,0x0435,0x043C,0x0430,0x003A)
$iconsCaption = U @(0x0417,0x043D,0x0430,0x0447,0x043A,0x0438,0x003A)
$deviceCaption = U @(0x0423,0x0441,0x0442,0x0440,0x043E,0x0439,0x0441,0x0442,0x0432,0x043E,0x003A)
$processCaption = U @(0x041F,0x0440,0x043E,0x0446,0x0435,0x0441,0x0441,0x003A)
$monitorCaption = U @(0x041C,0x043E,0x043D,0x0438,0x0442,0x043E,0x0440,0x003A)
$timeCaption = U @(0x0412,0x0440,0x0435,0x043C,0x044F,0x003A)
$addCaption = U @(0x0414,0x043E,0x0431,0x0430,0x0432,0x0438,0x0442,0x044C)
$oldAddCaption = U @(0x0414,0x043E,0x0431,0x0430,0x0432,0x0438,0x0442,0x044C,0x0020,0x0432,0x0440,0x0435,0x043C,0x044F)
$badTime = U @(0x041D,0x0435,0x0434,0x043E,0x043F,0x0443,0x0441,0x0442,0x0438,0x043C,0x044B,0x0439,0x0020,0x0444,0x043E,0x0440,0x043C,0x0430,0x0442,0x0020,0x0432,0x0440,0x0435,0x043C,0x0435,0x043D,0x0438)

# --- XAML: named controls ---
$names = @('SchedulePanel','HourCombo','MinuteCombo','AddTimeButton','TimeErrorText','TimeList',
           'IdlePanel','UnitCombo','IdleTextBox','PowerPanel','PowerModeCombo','PowerPercentBox',
           'MonitorPanel','MonitorCombo','ForegroundPanel','ForegroundCombo','ForegroundModeCombo',
           'DelayPanel','DelayLabel','DelayBox',
           'PresetCombo','IconCombo','BtnOk','BtnCancel')
foreach ($n in $names) {
    Check ($xaml.Contains('x:Name="' + $n + '"')) ('ui.name.' + $n)
}

# --- XAML: editors are collapsed StackPanels in a ColumnSpan=2 row ---
$panels = @('SchedulePanel','IdlePanel','PowerPanel','MonitorPanel','ForegroundPanel')
foreach ($n in $panels) {
    Check ([regex]::IsMatch($xaml, 'x:Name="' + $n + '"[^>]*Visibility="Collapsed"')) ('ui.collapsed.' + $n)
    Check ([regex]::IsMatch($xaml, 'x:Name="' + $n + '"[^>]*Grid.ColumnSpan="3"')) ('ui.colspan3.' + $n)
}
Check ([regex]::IsMatch($xaml, 'x:Name="PowerPercentBox"[^>]*Visibility="Collapsed"')) 'ui.powerPercent.collapsed'
Check ([regex]::IsMatch($xaml, 'x:Name="DelayPanel"[^>]*Visibility="Collapsed"')) 'ui.delayPanel.collapsed'

# --- XAML: delay caption, editable free-text combos ---
Check ($xaml.Contains('Content="' + $delayCaption + '"')) 'ui.delayCaption'
Check ($xaml.Contains('Content="' + $delaySec + '"')) 'ui.delaySec'
Check ([regex]::IsMatch($xaml, 'x:Name="DelayLabel"[\s\S]*?x:Name="DelayBox"[\s\S]*?Content="' + $delaySec + '"')) 'ui.delayOrder'
Check ([regex]::IsMatch($xaml, 'x:Name="DelayBox"[^>]*Width="60"')) 'ui.delayBoxWidth'
foreach ($n in @('ForegroundCombo')) {
    Check ([regex]::IsMatch($xaml, 'x:Name="' + $n + '"[^>]*IsEditable="True"')) ('ui.editable.' + $n)
}

# --- Task 1 XAML: idle units selector and text field ---
Check ($xaml.Contains('<ComboBoxItem Content="' + $secWord + '"/>')) 'ui.idle.secondsItem'
Check ($xaml.Contains('<ComboBoxItem Content="' + $minWord + '"/>')) 'ui.idle.minutesItem'
Check ([regex]::IsMatch($xaml, 'x:Name="UnitCombo"[^>]*SelectedIndex="1"')) 'ui.idle.unitDefaultMinutes'
Check ([regex]::IsMatch($xaml, 'x:Name="UnitCombo"[^>]*Margin="0,0,8,0"')) 'ui.idle.unitSpacing'
Check ([regex]::IsMatch($xaml, 'x:Name="UnitCombo"[^>]*Width="80"')) 'ui.idle.unitComboWidth'
Check ([regex]::IsMatch($xaml, 'x:Name="IdleTextBox"[^>]*Width="40"')) 'ui.idle.idleTextBoxWidth'
Check ([regex]::IsMatch($xaml, 'x:Name="IdleTextBox"[^>]*MaxLength="3"')) 'ui.idle.idleTextBoxMaxLength'
Check ([regex]::IsMatch($xaml, 'x:Name="IdleTextBox"[^>]*PreviewTextInput="DigitOnly_PreviewTextInput"')) 'ui.idle.idleTextBoxDigitOnly'
Check ([regex]::IsMatch($xaml, 'x:Name="UnitCombo"[\s\S]*?x:Name="IdleTextBox"')) 'ui.idle.orderUnitBeforeText'
Check (-not $xaml.Contains('x:Name="IdleCombo"')) 'ui.idle.noIdleCombo'
Check (-not $xaml.Contains('Content="' + $oldMinWord + '"')) 'ui.idle.noStaticMinutLabel'

# --- Task 1 XAML: equal top and bottom margins on all six editors ---
foreach ($n in $panels) {
    Check ([regex]::IsMatch($xaml, 'x:Name="' + $n + '"[^>]*Margin="0,8,0,8"')) ('ui.margin.' + $n)
}

# --- Preset/Icons moved directly above the dialog buttons ---
Check ($xaml.Contains('Content="' + $presetCaption + '"')) 'ui.presetCaption'
Check ($xaml.Contains('Content="' + $iconsCaption + '"')) 'ui.iconsCaption'
Check (-not $xaml.Contains('Content="' + $deviceCaption + '"')) 'ui.noDeviceCaption'
Check (-not $xaml.Contains('Content="' + (U @(0x0423,0x0441,0x0442,0x0440,0x043E,0x0439,0x0441,0x0442,0x0432,0x043E)) + '"')) 'ui.deviceNoOldCaption'
Check (-not $xaml.Contains('x:Name="DevicePanel"')) 'ui.noDevicePanel'
Check (-not $xaml.Contains('x:Name="DeviceCombo"')) 'ui.noDeviceCombo'
Check ($xaml.Contains('Content="' + $processCaption + '"')) 'ui.processCaption'
Check (-not $xaml.Contains('Content="' + (U @(0x041F,0x0440,0x043E,0x0446,0x0435,0x0441,0x0441)) + '"')) 'ui.processNoOldCaption'
$stateCaption = U @(0x0421,0x043E,0x0441,0x0442,0x043E,0x044F,0x043D,0x0438,0x0435,0x003A)
Check ($xaml.Contains('x:Name="ForegroundModeCombo"')) 'ui.foregroundModeCombo'
Check ($xaml.Contains('Content="' + $stateCaption + '"')) 'ui.stateCaption'
Check ($xaml.Contains('Content="' + $monitorCaption + '"')) 'ui.monitorCaption'
Check (-not $xaml.Contains('Content="' + (U @(0x041C,0x043E,0x043D,0x0438,0x0442,0x043E,0x0440)) + '"')) 'ui.monitorNoOldCaption'
Check ($xaml.Contains('Content="' + $timeCaption + '"')) 'ui.timeCaption'
Check (-not $xaml.Contains('Content="' + (U @(0x0412,0x0440,0x0435,0x043C,0x044F)) + '"')) 'ui.timeNoOldCaption'
Check ([regex]::IsMatch($xaml, 'x:Name="DelayPanel"[\s\S]*?Content="' + $presetCaption + '"')) 'ui.presetAfterEditors'
Check ([regex]::IsMatch($xaml, 'Content="' + $presetCaption + '"[\s\S]*?Content="' + $iconsCaption + '"')) 'ui.presetBeforeIcons'
Check ([regex]::IsMatch($xaml, 'Content="' + $iconsCaption + '"[\s\S]*?x:Name="IconCombo"[\s\S]*?x:Name="BtnOk"')) 'ui.presetIconsBeforeButtons'
Check ([regex]::IsMatch($xaml, 'x:Name="PresetCombo"[^>]*Grid.Row="1"') -and -not [regex]::IsMatch($xaml, 'x:Name="PresetCombo"[^>]*Margin="6,0,')) 'ui.presetComboLeft'
Check ([regex]::IsMatch($xaml, 'x:Name="IconCombo"[^>]*Grid.Row="1"') -and -not [regex]::IsMatch($xaml, 'x:Name="IconCombo"[^>]*Margin="6,0,')) 'ui.iconComboRight'
Check ([regex]::IsMatch($xaml, 'Content="' + $presetCaption + '"[^>]*Margin="0,0,6,4"')) 'ui.presetLabelMarginLeft'
Check ([regex]::IsMatch($xaml, 'Content="' + $iconsCaption + '"[^>]*Margin="0,0,6,4"')) 'ui.iconsLabelMarginRight'
Check ([regex]::IsMatch($xaml, 'x:Name="DelayPanel"[^>]*Grid.Row="9"')) 'ui.delayRow'

# --- ComboBox popup: top-left corner touches the button's bottom-left corner ---
Check ($allThemes.Contains('HorizontalOffset="0"') -and -not $darkTheme.Contains('HorizontalOffset="0"') -and -not $lightTheme.Contains('HorizontalOffset="0"')) 'ui.popup.horizontalOffset'
Check ($allThemes.Contains('VerticalOffset="0"') -and -not $darkTheme.Contains('VerticalOffset="0"') -and -not $lightTheme.Contains('VerticalOffset="0"')) 'ui.popup.verticalOffset'
Check ($allThemes.Contains('Margin="0,0,6,6"') -and -not $darkTheme.Contains('Margin="0,0,6,6"') -and -not $lightTheme.Contains('Margin="0,0,6,6"')) 'ui.popup.noTopGap'
Check ($allThemes.Contains('Width="{TemplateBinding ActualWidth}"') -and -not $darkTheme.Contains('Width="{TemplateBinding ActualWidth}"') -and -not $lightTheme.Contains('Width="{TemplateBinding ActualWidth}"')) 'ui.popup.widthAligned'

# --- Code-behind: required methods and lookups ---
Check ([regex]::IsMatch($code, 'string BuildParam\(\)')) 'code.buildParam'
Check ([regex]::IsMatch($code, 'void UpdateEditorVisibility\(\)')) 'code.updateVisibility'
Check ($code.Contains('MonitorService.GetMonitors()')) 'code.monitorLookup'
Check (-not $code.Contains('DeviceTrigger')) 'code.noDeviceTrigger'
Check ($code.Contains('Process.GetProcesses()')) 'code.processLookup'
Check ($code.Contains('using System.Diagnostics;')) 'code.diagnosticsUsing'
Check ($code.Contains('int.TryParse(DelayBox.Text')) 'code.delayParse'
Check (-not $code.Contains('Types.Length == 0')) 'code.noTypesGuard'

# --- Code-behind: time fields are text boxes with validation ---
Check (-not $code.Contains('HourCombo.Items.Add')) 'code.noHourComboItems'
Check (-not $code.Contains('MinuteCombo.Items.Add')) 'code.noMinuteComboItems'
Check ([regex]::IsMatch($xaml, 'x:Name="HourCombo"[^>]*MaxLength="2"')) 'ui.hourBox.maxLength'
Check ([regex]::IsMatch($xaml, 'x:Name="MinuteCombo"[^>]*MaxLength="2"')) 'ui.minuteBox.maxLength'
Check ($xaml.Contains('PreviewTextInput="DigitOnly_PreviewTextInput"')) 'ui.timeBox.digitOnly'
Check ($code.Contains('void DigitOnly_PreviewTextInput') -and $code.Contains('char.IsDigit')) 'code.digitOnlyHandler'
Check ($code.Contains('AddChoice(PowerModeCombo') -and $code.Contains('"ac"') -and
       $code.Contains('"below"') -and $code.Contains('"above"')) 'code.powerModes'
Check ([regex]::IsMatch($code, 'Loc\.T\("[^"]*[^\x00-\x7F]')) 'code.powerLabelsLocalized'
Check ($code.Contains('AddChoice(MonitorCombo') -and $code.Contains('Tools.LoadNames()') -and
       $code.Contains('m.ShortId') -and $code.Contains('m.Active') -and
       $code.Contains('m.Disconnected')) 'code.monitorItems'
Check (-not $code.Contains('m.MonitorName')) 'code.monitorNoRawName'
Check ($code.Contains('" (" + shortId + ")"')) 'monitorSchemeName'
Check ($code.Contains('AddChoice(ForegroundCombo') -and $code.Contains('.exe') -and
       $code.Contains('ForegroundCombo.IsEditable = true')) 'code.foregroundItems'
Check ($code.Contains('AddChoice(ForegroundModeCombo') -and $code.Contains('"start"') -and $code.Contains('"stop"')) 'code.foregroundModeItems'
Check ($code.Contains('ForegroundTrigger.ParseParam')) 'code.foregroundParseParam'
Check ($code.Contains('ForegroundModeCombo')) 'code.foregroundModeComboUsed'
Check (-not $code.Contains('DeviceCombo') -and -not $code.Contains('"device"')) 'code.noDeviceItems'
Check ([regex]::IsMatch($xaml, 'x:Name="ForegroundCombo"[^>]*Width="150"')) 'foregroundWidths.process'
Check ([regex]::IsMatch($xaml, 'x:Name="ForegroundModeCombo"[^>]*Width="80"')) 'foregroundWidths.mode'
Check ([regex]::IsMatch($xaml, 'x:Name="ForegroundCombo"[^>]*Margin="0,0,6,0"')) 'foregroundWidths.processMargin'
Check ([regex]::IsMatch($xaml, 'Content="' + $stateCaption + '"[^>]*Margin="0,0,6,0"')) 'foregroundWidths.stateMargin'

# --- Task 1 code-behind: old idle combo removed ---
Check (-not $code.Contains('idleMinutes')) 'code.idle.noIdleMinutesArray'
Check (-not $code.Contains('IdleCombo')) 'code.idle.noIdleCombo'
Check (-not $code.Contains('AddChoice(IdleCombo')) 'code.idle.noIdleComboChoices'
Check (-not $code.Contains('IdleCombo.IsEditable')) 'code.idle.noIdleComboEditable'

# --- Task 1 code-behind: new idle units behavior ---
Check ($code.Contains('UnitCombo.SelectedIndex = 1')) 'code.idle.unitDefaultMinutes'
Check ($code.Contains('IdleTextBox.Text = param')) 'code.idle.restoreText'
Check ($code.Contains('IdleTextBox.Text.Trim()')) 'code.idle.buildTrim'
Check ($code.Contains('int.TryParse')) 'code.idle.tryParse'
Check ($code.Contains('(value + 59) / 60')) 'code.idle.ceilExpr'
Check ($code.Contains('Math.Max(1,')) 'code.idle.minOne'
Check ($code.Contains('CultureInfo.InvariantCulture')) 'code.idle.invariantCulture'

# --- Task 1 code-behind: source-level conversion examples ---
Check ($code.Contains('30 ' + $secShort + ' -> 1 ' + $minShort)) 'code.idle.example30'
Check ($code.Contains('60 ' + $secShort + ' -> 1 ' + $minShort)) 'code.idle.example60'
Check ($code.Contains('90 ' + $secShort + ' -> 2 ' + $minShort)) 'code.idle.example90'

# --- Code-behind: edit an existing rule ---
Check ($code.Contains('if (binding != null)') -and $code.Contains('binding.param')) 'code.bindingParse'
Check ($code.Contains('TimeList.Items.Add')) 'code.timeListFill'
Check ($code.Contains('DelayBox.Text = binding.delay.ToString()')) 'code.delayFill'

# --- FINAL FIX: editing a monitor rule whose monitor is currently disconnected ---
$monitorCase = ''
$mc = [regex]::Match($code, '(?s)case "monitor":(.*?)case "foreground":')
if ($mc.Success) { $monitorCase = $mc.Groups[1].Value }
$foregroundCase = ''
$fc = [regex]::Match($code, '(?s)case "foreground":(.*?)DelayBox\.Text')
if ($fc.Success) { $foregroundCase = $fc.Groups[1].Value }
Check ($code.Contains('static bool ContainsTag(ComboBox combo, string tag)')) 'code.hasContainsTag'
Check ($monitorCase.Contains('ContainsTag(MonitorCombo, param)')) 'code.monitorParamKnown'
Check ($monitorCase.Contains('AddChoice(MonitorCombo')) 'code.monitorSyntheticItem'
Check ($monitorCase.Contains('Loc.T("' + $disconnected + '")')) 'code.monitorDisconnectedLabel'
Check ($monitorCase.Contains('SelectByTag(MonitorCombo, param)')) 'code.monitorReselect'
Check ((ReadText 'Settings.cs').Contains('En["' + $disconnected + '"]')) 'code.monitorDisconnectedLocEn'
Check ($foregroundCase.Contains('ForegroundTrigger.ParseParam') -and $foregroundCase.Contains('ForegroundCombo.Text = proc') -and $foregroundCase.Contains('SelectByTag(ForegroundModeCombo, mode)')) 'code.foregroundRestore'

# --- Code-behind: selection change and visibility toggles ---
$sel = BlockAfter $code 'void TypeCombo_SelectionChanged'
Check ($sel.Contains('UpdateEditorVisibility()') -and $sel.Contains('SetError("");')) 'code.typeChanged'
Check ($code.Contains('DelayPanel.Visibility')) 'code.delayVisibility'
Check ($code.Contains('bool noDelay = type == "schedule" || type == "idle"')) 'code.noDelayVisibility'
Check ($code.Contains('PowerPercentBox.Visibility') -and $code.Contains('"below"') -and
       $code.Contains('"above"')) 'code.percentVisibility'

# --- Code-behind: add-time and save ---
$add = BlockAfter $code 'void AddTimeButton_Click'
Check ($add.Contains('HourCombo') -and $add.Contains('MinuteCombo') -and
       $add.Contains('TimeList.Items.Add') -and $add.Contains('23') -and
       $add.Contains('59')) 'code.addTime'
Check ($add.Contains('return;')) 'code.addTimeDuplicateGuard'
Check ($xaml.Contains('Content="' + $addCaption + '"')) 'ui.addButton.caption'
Check (-not $xaml.Contains('Content="' + $oldAddCaption + '"')) 'ui.addButton.noOldCaption'
Check ([regex]::IsMatch($xaml, 'x:Name="AddTimeButton"[\s\S]*?x:Name="TimeErrorText"')) 'ui.timeError.afterAddButton'
Check ($code.Contains('Loc.T("' + $badTime + '")')) 'code.badTimeLiteral'
Check ($add.Contains('TimeErrorText.Visibility = Visibility.Visible') -and $add.Contains('TimeErrorText.Visibility = Visibility.Collapsed')) 'code.timeErrorToggle'
$build = BlockAfter $code 'string BuildParam()'
Check ($build.Contains('case "foreground":') -and $build.Contains('ForegroundModeCombo') -and $build.Contains('+ "|" + mode')) 'code.foregroundBuildParam'

$ok = BlockAfter $code 'void BtnOk_Click'
Check ($ok.Contains('param = BuildParam()')) 'code.saveParam'
Check ($ok.Contains('type == "schedule" || type == "idle" ? 0')) 'code.noDelayZeroDelay'
Check ($ok.Contains('EventStore.Validate(') -and $ok.Contains('DialogResult = true')) 'code.saveValidate'

# Smart schedule: one "Repeat" row with conditional weekdays/date, before TimeList.
$x7 = $xaml.Contains('x:Name="RepeatCombo"') -and
      $xaml.Contains('x:Name="WeekdaysPanel"') -and
      $xaml.Contains('x:Name="OnceDatePicker"')
Check ($x7) 'schedule.ui.controls'
Check ($xaml.Contains('x:Name="Day1Check"') -and $xaml.Contains('x:Name="Day7Check"')) 'schedule.ui.weekdays'
Check ([regex]::IsMatch($xaml, 'x:Name="RepeatCombo"[\s\S]*?x:Name="WeekdaysPanel"[\s\S]*?x:Name="OnceDatePicker"[\s\S]*?x:Name="TimeList"')) 'schedule.ui.oneRowOrder'
Check ($code.Contains('scheduleMode') -and $code.Contains('scheduleDays') -and
       $code.Contains('scheduleDate')) 'schedule.ui.restoreSave'
$repeat = U @(0x041F,0x043E,0x0432,0x0442,0x043E,0x0440)
Check ($settings.Contains('En["' + $repeat + '"]')) 'schedule.ui.loc'
Check ($code.Contains('if (WeekdaysPanel == null || OnceDatePicker == null || RepeatCombo == null || OnceHint == null) return;')) 'schedule.ui.guard'

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
exit $(if ($fail -eq 0) { 0 } else { 1 })
