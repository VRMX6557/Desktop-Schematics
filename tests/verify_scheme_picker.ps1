. "$PSScriptRoot\Verify-Lib.ps1"

$xaml = Src 'MainWindow.xaml'
$scheme = Src 'MainWindow.Scheme.cs'
$main = Src 'MainWindow.xaml.cs'
$settings = Src 'Settings.cs'

# Russian literals are assembled from Unicode code points (ASCII-only .ps1).
$create = U @(1057,1086,1079,1076,1072,1090,1100)
$current = U @(1058,1077,1082,1091,1097,1077,1077)
$rename = U @(1055,1077,1088,1077,1080,1084,1077,1085,1086,1074,1072,1090,1100)

function MethodBody([string]$src, [string]$sig) {
  $m = [regex]::Match($src, '\b' + $sig + '\([^)]*\)\s*\{([\s\S]*?)\n        \}')
  if ($m.Success) { return $m.Groups[1].Value }
  return ''
}

$refreshBody = MethodBody $scheme 'RefreshSchemePicker'
$selBody = MethodBody $scheme 'SchemePicker_SelectionChanged'
$openBody = MethodBody $scheme 'OpenSchemeInEditor'
$createBody = MethodBody $scheme 'CreateSchemeFromCurrentState'
$renameBody = MethodBody $scheme 'BtnRenameScheme_Click'
$tabBody = MethodBody $scheme 'MainTabs_SelectionChanged'

Check (
  $xaml.Contains('x:Name="SchemePicker"') -and
  $xaml.Contains('ItemContainerStyle="{StaticResource PresetPickerItemStyle}"') -and
  $xaml.Contains('SelectionChanged="SchemePicker_SelectionChanged"')
) 'sp.xamlPicker'

Check (
  $xaml.Contains('{x:Static local:MainWindow.PickerCreateText}') -and
  $settings.Contains('{ "' + $create + '", "Create" }')
) 'sp.boldCreate'

Check (
  ($xaml -match ('x:Name="BtnRefreshScheme"[^>]*Content="' + [regex]::Escape($current) + '"')) -and
  $settings.Contains('{ "' + $current + '", "Current" }')
) 'sp.currentLabel'

Check (
  $scheme.Contains('void SchemePicker_SelectionChanged(') -and
  $scheme.Contains('void RefreshSchemePicker(') -and
  $scheme.Contains('void OpenSchemeInEditor(') -and
  $scheme.Contains('void CreateSchemeFromCurrentState(')
) 'sp.handlers'

Check (
  ($refreshBody.Contains('SchemePicker.Items.Add(new MarkedName(NameKind.Scheme, "-"))') -or $refreshBody.Contains('SchemePicker.Items.Insert(0, new MarkedName(NameKind.Scheme, "-"))')) -and
  $refreshBody.Contains('PickerCreateText') -and
  $refreshBody.Contains('SchemeStore.LoadAll()')
) 'sp.itemsOrder'

Check (
  $refreshBody.Contains('NameMarks.SchemeName(') -and
  ($scheme.Contains('NameMarks.Strip(NameMarks.Scheme,') -or $selBody.Contains('NameMarks.Strip(NameMarks.Scheme,')) -and
  $settings.Contains('public const string Scheme = "\u25A4 "')
) 'sp.markInPicker'

Check (
  $openBody.Contains('SchemeLayout.Load(') -and
  -not ($openBody -match 'ApplyScheme|MonitorService\.Apply')
) 'sp.loadNoApply'

Check (
  $main.Contains('bool _pickerSync') -and
  $scheme.Contains('_pickerSync = true') -and
  $scheme.Contains('_pickerSync = false')
) 'sp.syncFlag'

Check ($openBody.Contains('MainTabs.SelectedIndex = 1')) 'sp.tabIndexOne'

Check (
  $createBody.Contains('CaptureAllMonitors()') -and
  $createBody.Contains('Count == 0') -and
  $createBody.Contains('new RenameDialog') -and
  $createBody.Contains('allowExisting: false') -and
  $createBody.Contains('NameMarks.Scheme') -and
  $createBody.Contains('SchemeStore.Save(') -and
  $createBody.Contains('SchemeLayout.SaveConfig(')
) 'sp.createGuards'

Check (
  ($xaml -match ('x:Name="BtnRenameScheme"[^>]*Content="' + [regex]::Escape($rename) + '"')) -and
  $xaml.Contains('Click="BtnRenameScheme_Click"') -and
  $scheme.Contains('void BtnRenameScheme_Click(') -and
  $scheme.Contains('SchemeStore.Rename(')
) 'sp.renameButton'

Check (
  $renameBody.Contains('"-"') -and
  $renameBody.Contains('PickerCreateText') -and
  $renameBody.Contains('Warn(') -and
  $renameBody.Contains('catch (IOException')
) 'sp.renameGuards'

Check (
  ($xaml -match 'x:Name="BtnRenameScheme"[^>]*IsEnabled="False"') -and
  $refreshBody.Contains('BtnRenameScheme.IsEnabled') -and
  $selBody.Contains('BtnRenameScheme.IsEnabled')
) 'sp.renameEnabled'

Check ([regex]::Matches($createBody + $renameBody, 'prefix:\s*NameMarks\.Scheme').Count -ge 2) 'sp.nameMarkInDialog'

# A ComboBox selection change bubbles to the TabControl; without this guard
# MainTabs_SelectionChanged re-enters RefreshSchemePicker and overflows the stack.
Check ($tabBody -match 'e\.OriginalSource\s*!=\s*MainTabs') 'sp.tabGuard'

Finalize
