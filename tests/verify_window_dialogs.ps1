$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$root = (Join-Path $repo 'Desktop Schematics')
$fail = 0
function Check([bool]$ok, [string]$name) {
    if ($ok) { Write-Output ('PASS ' + $name) }
    else { Write-Output ('FAIL ' + $name); $script:fail++ }
}
function ReadText([string]$name) {
    return (Get-Content -LiteralPath (Join-Path $root $name) -Raw -Encoding UTF8)
}
$settings = ReadText 'Settings.cs'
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

$ex = ReadText 'EventDialog.xaml'
$ec = ReadText 'EventDialog.xaml.cs'
$hx = ReadText 'HotkeyDialog.xaml'
$hc = ReadText 'HotkeyDialog.xaml.cs'

Check ($ex.Contains('Width="518"')) 'event.width518'
Check ($hx.Contains('Width="518"')) 'hotkey.width518'
Check ([regex]::Matches($ex, '<ColumnDefinition Width="\*"/>').Count -ge 7) 'event.threeColumns'
Check ([regex]::Matches($hx, '<ColumnDefinition Width="\*"/>').Count -ge 4) 'hotkey.threeColumns'
Check ($ex.Contains('Grid.ColumnSpan="2"')) 'event.colspan3'
Check ($hx.Contains('Grid.ColumnSpan="2"')) 'hotkey.colspan3'
Check ($ex.Contains('x:Name="ProcessPanel"')) 'event.processPanel'
Check ($ex.Contains('x:Name="ProcessCombo"')) 'event.processCombo'
Check ($ex.Contains('x:Name="ProcessModeCombo"')) 'event.processModeCombo'
Check ([regex]::IsMatch($ex, 'x:Name="ProcessPanel"[^>]*Grid.Row="8"')) 'event.processPanelRow'
Check ($ex.Contains('x:Name="WindowCombo"')) 'event.windowCombo'
Check ($ex.Contains('x:Name="IconCombo"') -and $ex.IndexOf('x:Name="IconCombo"') -lt $ex.IndexOf('x:Name="WindowCombo"')) 'event.windowAfterIcons'
Check ([regex]::IsMatch($ex, 'x:Name="WindowCombo"[^>]*Grid.Row="1"[^>]*Grid.Column="4"')) 'event.windowColumn'
Check ([regex]::IsMatch($hx, 'x:Name="WindowCombo"[^>]*Grid.Row="1"[^>]*Grid.Column="4"')) 'hotkey.windowColumn'
Check ([regex]::IsMatch($ex, 'x:Name="IconCombo"[^>]*Grid.Row="1"[^>]*Grid.Column="2"') -and -not [regex]::IsMatch($ex, 'x:Name="IconCombo"[^>]*Margin="6,0,')) 'event.iconMargin'
Check ([regex]::IsMatch($ex, 'x:Name="WindowCombo"[^>]*Grid.Row="1"[^>]*Grid.Column="4"') -and -not [regex]::IsMatch($ex, 'x:Name="WindowCombo"[^>]*Margin="6,0,')) 'event.windowMargin'

$ctor = BlockAfter $ec 'public EventDialog(EventBinding binding)'
Check ($ctor.Contains('WindowLayoutStore.List()')) 'event.windowList'
Check ($ec.Contains('List<string> windowNames')) 'event.windowNames'
Check ($ctor.Contains('AddChoice(WindowCombo')) 'event.windowChoices'
Check ($ctor.Contains('EventStore.WindowOf(binding)')) 'event.windowRestore'
Check ($ctor.Contains('AddChoice(ProcessModeCombo')) 'event.processModeChoices'
Check ($ctor.Contains('"open"') -and $ctor.Contains('"close"')) 'event.processModes'
$openLabel = U @(1054,1090,1082,1088,1099,1090,1080,1077)
$closeLabel = U @(1047,1072,1082,1088,1099,1090,1080,1077)
Check ($ctor.Contains('Loc.T("' + $openLabel + '")') -and $ctor.Contains('Loc.T("' + $closeLabel + '")')) 'event.processModeLabels'
Check ($settings.Contains('En["' + $openLabel + '"]') -and $settings.Contains('En["' + $closeLabel + '"]')) 'event.processModeEn'
Check ($ctor.Contains('ProcessTrigger.ParseParam')) 'event.processRestore'
$vis = BlockAfter $ec 'void UpdateEditorVisibility()'
Check ($vis.Contains('ProcessPanel.Visibility = type == "process"')) 'event.processVisibility'
$build = BlockAfter $ec 'string BuildParam()'
Check ($build.Contains('case "process":')) 'event.processBuild'
Check ($build.Contains('ProcessModeCombo') -and $build.Contains('+ "|" + mode')) 'event.processParam'
$ok = BlockAfter $ec 'void BtnOk_Click'
Check ($ok.Contains('windows = SelectedTag(WindowCombo)')) 'event.windowSave'
Check ($ok.Contains('EventStore.Validate(b, presetNames, iconNames, windowNames)')) 'event.validate4'

$hcCtor = BlockAfter $hc 'public HotkeyDialog(HotkeyBinding existing'
Check ($hcCtor.Contains('WindowLayoutStore.List()')) 'hotkey.windowList'
Check ($hc.Contains('List<string> windowNames')) 'hotkey.windowNames'
Check ($hcCtor.Contains('AddChoice(WindowCombo')) 'hotkey.windowChoices'
Check ($hcCtor.Contains('HotkeyStore.WindowOf(existing)')) 'hotkey.windowRestore'
$hkOk = BlockAfter $hc 'void BtnOk_Click'
Check ($hkOk.Contains('windows = SelectedTag(WindowCombo)')) 'hotkey.windowSave'
Check ($hkOk.Contains('presetNames, iconNames, windowNames)')) 'hotkey.validate5'

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
exit $(if ($fail -eq 0) { 0 } else { 1 })
