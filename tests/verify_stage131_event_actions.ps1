$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
# TDD harness: stage 131 event actions (apply/save profile/layout, brightness+dimming).
# Pure ASCII; Russian strings are assembled from Unicode code points by U().
$fail = 0
function Check([bool]$ok, [string]$name) {
  if ($ok) { Write-Output ('PASS ' + $name) }
  else { Write-Output ('FAIL ' + $name); $script:fail++ }
}
function U([int[]]$codes) {
  $sb = New-Object System.Text.StringBuilder
  foreach ($c in $codes) { [void]$sb.Append([char]$c) }
  return $sb.ToString()
}
function ReadText([string]$p) {
  return [System.IO.File]::ReadAllText($p, [System.Text.Encoding]::UTF8)
}
$src = Join-Path $repo 'Desktop Schematics'
$events = ReadText (Join-Path $src 'Events.cs')
$dlgXaml = ReadText (Join-Path $src 'EventDialog.xaml')
$dlgCs = ReadText (Join-Path $src 'EventDialog.xaml.cs')
$app = ReadText (Join-Path $src 'App.xaml.cs')
$mainEv = ReadText (Join-Path $src 'MainWindow.Events.cs')
$settings = ReadText (Join-Path $src 'Settings.cs')
$all = ReadText (Join-Path $repo 'tests\run_verify_all.ps1')

Check ($events.Contains('class EventMonitorChange')) 'model.changeClass'
Check ($events.Contains('public string action { get; set; }')) 'model.action'
Check ($events.Contains('public string saveProfile { get; set; }') -and
       $events.Contains('public string saveScheme { get; set; }') -and
       $events.Contains('public string saveIcons { get; set; }') -and
       $events.Contains('public string saveWindows { get; set; }')) 'model.saveFields'
Check ($events.Contains('public List<EventMonitorChange> brightness { get; set; }') -and
       $events.Contains('public List<EventMonitorChange> dimming { get; set; }')) 'model.changeLists'
Check ($events.Contains('public const string ActionSaveProfile = "saveProfile"') -and
       $events.Contains('public const string ActionSaveLayout = "saveLayout"') -and
       $events.Contains('public const string ActionBrightness = "brightness"')) 'model.actionConsts'
Check ($events.Contains('public static string ActionOf(EventBinding b)')) 'model.actionOf'
Check ($events.Contains('public static string ConditionKey(EventBinding b)')) 'model.conditionKey'
Check ($events.Contains('public static bool TryParseMonitorChange(')) 'model.parseChange'
Check ($events.Contains('public static int ApplyMonitorChange(')) 'model.applyChange'
Check ($events.Contains('ActionSaveProfile') -and $events.Contains('ActionSaveLayout') -and $events.Contains('ActionBrightness')) 'model.validateActions'
Check ($events.Contains('copy.action = source.action;') -and $events.Contains('copy.brightness')) 'model.copyFields'

Check ($dlgXaml.Contains('x:Name="ActionCombo"')) 'ui.actionCombo'
Check ($dlgXaml.Contains('x:Name="SaveProfilePanel"') -and $dlgXaml.Contains('x:Name="SaveProfileCombo"') -and
       $dlgXaml.Contains('x:Name="SaveProfileName"')) 'ui.saveProfile'
Check ($dlgXaml.Contains('x:Name="SaveLayoutPanel"') -and $dlgXaml.Contains('x:Name="SaveSchemeCombo"') -and
       $dlgXaml.Contains('x:Name="SaveIconsCombo"') -and $dlgXaml.Contains('x:Name="SaveWindowsCombo"')) 'ui.saveLayout'
Check ($dlgXaml.Contains('x:Name="BrightnessPanel"') -and $dlgXaml.Contains('x:Name="BrightnessListPanel"') -and
       $dlgXaml.Contains('x:Name="AddBrightnessRowButton"')) 'ui.brightness'
Check (-not $dlgXaml.Contains('x:Name="DimmingMonitorCombo"') -and -not $dlgXaml.Contains('x:Name="BrightnessMonitorCombo"') -and
       -not $dlgXaml.Contains('x:Name="DimmingListPanel"')) 'ui.brightnessSingleRow'
Check ($dlgXaml.Contains('<Grid Grid.Row="10"') -and $dlgXaml.Contains('x:Name="ProfilePanel"')) 'ui.legacyRowKept'

Check ($dlgCs.Contains('void ActionCombo_SelectionChanged(')) 'code.actionChanged'
Check ($dlgCs.Contains('void AddBrightnessRow_Click(') -and $dlgCs.Contains('void LoadBrightnessRows(') -and
       $dlgCs.Contains('void RebuildBrightnessRowCombos(') -and $dlgCs.Contains('void ReadBrightnessChanges(')) 'code.brightnessRows'
Check ($dlgCs.Contains('EventStore.TryParseMonitorChange(')) 'code.parseChange'
Check ($dlgCs.Contains('EventStore.ConditionKey(') -and $dlgCs.Contains('originalConditionKey')) 'code.duplicateCheck'
Check ($dlgCs.Contains('BindingProfiles.Validate(') -and
       $dlgCs.Contains('EventStore.Validate(b, presetNames, iconNames, windowNames)')) 'code.validateKept'
Check ($dlgCs.Contains('EventStore.ActionOf(binding)')) 'code.loadAction'
$hkXaml = ReadText (Join-Path $src 'HotkeyDialog.xaml')
$hkCs = ReadText (Join-Path $src 'HotkeyDialog.xaml.cs')
$hotkeys = ReadText (Join-Path $src 'Hotkeys.cs')
Check ($hkXaml.Contains('x:Name="ActionCombo"') -and $hkXaml.Contains('x:Name="BrightnessPanel"') -and
       $hkXaml.Contains('x:Name="BrightnessListPanel"') -and $hkXaml.Contains('x:Name="AddBrightnessRowButton"')) 'hk.ui'
Check ($hkCs.Contains('void ActionCombo_SelectionChanged(') -and $hkCs.Contains('SelectAction(') -and
       $hkCs.Contains('HotkeyStore.ActionOf(existing)') -and $hkCs.Contains('ReadBrightnessChanges(') -and
       $hkCs.Contains('void RebuildBrightnessRowCombos(')) 'hk.code'
Check ($dlgXaml.Contains('x:Name="ActionCombo"') -and $dlgXaml.Contains('HorizontalAlignment="Stretch"') -and
       $hkXaml.Contains('x:Name="ActionCombo"') -and $hkXaml.Contains('HorizontalAlignment="Stretch"')) 'ui.actionFullWidth'
Check ($hotkeys.Contains('public static string ActionOf(HotkeyBinding b)') -and
       $hotkeys.Contains('public List<EventMonitorChange> brightness { get; set; }')) 'hk.model'
Check ($app.Contains('ApplyBrightnessHotkey(') -and $app.Contains('HotkeyStore.ActionOf(h)')) 'app.hkBrightness'
Check ($dlgXaml.Contains('x:Name="SaveProfileTokenHint"') -and $dlgXaml.Contains('x:Name="SaveLayoutTokenHint"') -and
       $hkXaml.Contains('x:Name="SaveProfileTokenHint"') -and $hkXaml.Contains('x:Name="SaveLayoutTokenHint"')) 'ui.tokenHints'
Check (-not $dlgXaml.Contains('TokenButton_Click') -and -not $hkXaml.Contains('TokenButton_Click')) 'ui.noTokenButtons'

Check ($app.Contains('EventStore.ActionOf(e)')) 'app.actionOf'
Check ($app.Contains('ApplySaveEvent(')) 'app.saveEvent'
Check ($app.Contains('ApplyBrightnessEvent(')) 'app.brightnessEvent'
Check ($app.Contains('SaveProfileByEvent(')) 'app.saveProfileEvent'
Check ($app.Contains('DemoData.Notify()')) 'app.demoNotify'
Check ($mainEv.Contains('originalConditionKey')) 'main.originalKey'

$applyProfile = U @(0x041F,0x0440,0x0438,0x043C,0x0435,0x043D,0x0438,0x0442,0x044C,0x0020,0x043F,0x0440,0x043E,0x0444,0x0438,0x043B,0x044C)
$saveProfile = U @(0x0421,0x043E,0x0445,0x0440,0x0430,0x043D,0x0438,0x0442,0x044C,0x0020,0x043F,0x0440,0x043E,0x0444,0x0438,0x043B,0x044C)
$applyLayout = U @(0x041F,0x0440,0x0438,0x043C,0x0435,0x043D,0x0438,0x0442,0x044C,0x0020,0x0440,0x0430,0x0441,0x043A,0x043B,0x0430,0x0434,0x043A,0x0443)
$saveLayout = U @(0x0421,0x043E,0x0445,0x0440,0x0430,0x043D,0x0438,0x0442,0x044C,0x0020,0x0440,0x0430,0x0441,0x043A,0x043B,0x0430,0x0434,0x043A,0x0443)
$brightness = U @(0x042F,0x0440,0x043A,0x043E,0x0441,0x0442,0x044C)
$duplicate = U @(0x0422,0x0430,0x043A,0x043E,0x0435,0x0020,0x0441,0x043E,0x0431,0x044B,0x0442,0x0438,0x0435,0x0020,0x0443,0x0436,0x0435,0x0020,0x0435,0x0441,0x0442,0x044C)
$overwrite = U @(0x041F,0x0435,0x0440,0x0435,0x0437,0x0430,0x043F,0x0438,0x0448,0x0435,0x0442,0x0020,0x00AB)
foreach ($s in @($applyProfile,$saveProfile,$applyLayout,$saveLayout,$brightness,$duplicate,$overwrite)) {
  Check ($settings.Contains($s)) ('loc.' + $s.Substring(0, [Math]::Min(6, $s.Length)))
}
Check ($events.Contains('case ActionBrightness: return Loc.T("' + $brightness + '")')) 'model.actionNameBrightness'
Check ($all.Contains("'verify_stage131_event_actions.ps1'")) 'all.includes'

Write-Output ('STAGE131_FAIL=' + $script:fail)
exit $script:fail
