$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$fail = 0
$dir = Join-Path (Split-Path -Parent $PSScriptRoot) 'Desktop Schematics'
function ReadSrc([string]$name) {
  $p = Join-Path $dir $name
  if (Test-Path -LiteralPath $p) { return [System.IO.File]::ReadAllText($p, [System.Text.Encoding]::UTF8) }
  return ''
}
$hx = ReadSrc 'HotkeyDialog.xaml'
$hc = ReadSrc 'HotkeyDialog.xaml.cs'
$ex = ReadSrc 'EventDialog.xaml'
$ec = ReadSrc 'EventDialog.xaml.cs'
$mh = ReadSrc 'MainWindow.Hotkeys.cs'
$me = ReadSrc 'MainWindow.Events.cs'

$mode = U @(0x0420,0x0435,0x0436,0x0438,0x043C)
$separate = U @(0x041E,0x0442,0x0434,0x0435,0x043B,0x044C,0x043D,0x043E)
$profile = U @(0x041F,0x0440,0x043E,0x0444,0x0438,0x043B,0x044C)
$schemeLabel = U @(0x0421,0x0445,0x0435,0x043C,0x0430,0x003A)
$presetLabel = U @(0x041F,0x0440,0x0435,0x0441,0x0435,0x0442,0x003A)

foreach ($pair in @(@($hx,$hc,'hotkey'), @($ex,$ec,'event'))) {
  $x = $pair[0]; $c = $pair[1]; $tag = $pair[2]
  $ok = $x.Contains('x:Name="ModeCombo"') -and $x.Contains($mode) -and
        $x.Contains($separate) -and $x.Contains($profile) -and
        $c.Contains('ModeCombo_SelectionChanged')
  Check $ok ('profileUi.modeCombo.' + $tag)

  $modeRow = '(?s)<StackPanel[^>]*Orientation="Horizontal"[^>]*Grid.ColumnSpan="3"[^>]*>.*?Content="' + $mode + ':"' +
             '.*?x:Name="ModeCombo".*?</StackPanel>'
  $ok = [regex]::IsMatch($x, $modeRow)
  Check $ok ('profileUi.modeComboNearLabel.' + $tag)

  $ok = [regex]::IsMatch($x, '(?s)x:Name="ProfilePanel"[^>]*Margin="0,1[0-9],0,0"')
  Check $ok ('profileUi.profilePanelGap.' + $tag)

  $ok = $x.Contains('x:Name="ProfileCombo"') -and
        $x.Contains('x:Name="ProfileSchemeCheck"') -and
        $x.Contains('x:Name="ProfileIconsCheck"') -and
        $x.Contains('x:Name="ProfileWindowsCheck"') -and
        $c.Contains('BindingProfiles.Validate(')
  Check $ok ('profileUi.profileControls.' + $tag)

  $ok = [regex]::IsMatch($x, '(?s)x:Name="PresetCombo".{0,160}Width="150"') -and
        [regex]::IsMatch($x, '(?s)x:Name="IconCombo".{0,160}Width="150"') -and
        [regex]::IsMatch($x, '(?s)x:Name="WindowCombo".{0,160}Width="150"') -and
        [regex]::IsMatch($x, '(?s)x:Name="ModeCombo".{0,160}Width="140"') -and
        [regex]::IsMatch($x, '(?s)x:Name="ProfileCombo".{0,160}Width="230"')
  Check $ok ('profileUi.narrowCombos.' + $tag)

  $ok = $x.Contains('Content="' + $schemeLabel + '"') -and
        (-not $x.Contains('Content="' + $presetLabel + '"'))
  Check $ok ('profileUi.schemeLabel.' + $tag)
}

Check ($mh.Contains('BindingProfiles.CountProfiles()') -and
        [regex]::IsMatch($mh, 'names\.Count == 0 && iconNames\.Count == 0 && BindingProfiles\.CountProfiles\(\) == 0')) 'profileUi.emptyProfilesGuard'

$ok = [regex]::IsMatch($me, 'profileMode\s*=\s*existing\.profileMode') -and
      [regex]::IsMatch($me, 'profile\s*=\s*existing\.profile') -and
      [regex]::IsMatch($me, 'profileScheme\s*=\s*existing\.profileScheme') -and
      [regex]::IsMatch($me, 'profileIcons\s*=\s*existing\.profileIcons') -and
      [regex]::IsMatch($me, 'profileWindows\s*=\s*existing\.profileWindows')
Check $ok 'profileUi.duplicateCopiesProfileFields'

Finalize

