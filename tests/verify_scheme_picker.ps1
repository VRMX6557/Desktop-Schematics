. "$PSScriptRoot\Verify-Lib.ps1"

$xaml = Src 'MainWindow.xaml'
$scheme = Src 'MainWindow.Scheme.cs'
$main = Src 'MainWindow.xaml.cs'
$settings = Src 'Settings.cs'
$store = Src 'SchemeStore.cs'
$markIcon = Src 'MarkIconConverter.cs'

# Russian literals are assembled from Unicode code points (ASCII-only .ps1).
$create = U @(1057,1086,1079,1076,1072,1090,1100)
$current = U @(1058,1077,1082,1091,1097,1077,1077)
$rename = U @(1055,1077,1088,1077,1080,1084,1077,1085,1086,1074,1072,1090,1100)
$duplicate = U @(1044,1091,1073,1083,1080,1088,1086,1074,1072,1090,1100)
$delete = U @(1053,1076,1072,1083,1080,1090,1100)

function MethodBody([string]$src, [string]$sig) {
  $m = [regex]::Match($src, '\b' + $sig + '\([^)]*\)\s*\{([\s\S]*?)\n        \}')
  if ($m.Success) { return $m.Groups[1].Value }
  return ''
}

$refreshBody = MethodBody $scheme 'RefreshSchemePicker'
$selBody = MethodBody $scheme 'SchemePicker_SelectionChanged'
$openBody = MethodBody $scheme 'OpenSchemeInEditor'
$createBody = MethodBody $scheme 'CreateSchemeFromCurrentState'
$saveBody = MethodBody $scheme 'BtnSaveScheme_Click'
$menuBody = MethodBody $scheme 'SchemeContextMenu_Opened'
$nameFromMenuBody = MethodBody $scheme 'SchemeNameFromMenu'
$menuRenameBody = MethodBody $scheme 'BtnSchemeRename_Click'
$menuDupBody = MethodBody $scheme 'BtnSchemeDuplicate_Click'
$menuDelBody = MethodBody $scheme 'BtnSchemeDelete_Click'
$tabBody = MethodBody $scheme 'MainTabs_SelectionChanged'

$pickerRegion = [regex]::Match($xaml, '(?s)x:Name="SchemePicker".*?</StackPanel>').Value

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
  $scheme.Contains('void CreateSchemeFromCurrentState(') -and
  $scheme.Contains('void BtnSaveScheme_Click(')
) 'sp.handlers'

Check (
  ($refreshBody.Contains('new MarkedName(NameKind.NoScheme, "-")') -or $refreshBody.Contains('new MarkedName(NameKind.NoScheme, "-"))')) -and
  ($refreshBody.Contains('new MarkedName(NameKind.CreateScheme, PickerCreateText)') -or $refreshBody.Contains('new MarkedName(NameKind.CreateScheme, PickerCreateText))')) -and
  $refreshBody.Contains('NameMarks.SchemeName(') -and
  $refreshBody.Contains('SchemeStore.LoadAll()') -and
  $settings.Contains('None,')
) 'sp.itemsOrder'

Check (
  $refreshBody.Contains('NameMarks.SchemeName(') -and
  ($scheme.Contains('NameMarks.Strip(NameMarks.Scheme,') -or $selBody.Contains('NameMarks.Strip(NameMarks.Scheme,')) -and
  $settings.Contains('public const string Scheme = "\u25A4 "')
) 'sp.markInPicker'

Check (
  $markIcon.Contains('case NameKind.None: return null;')
) 'sp.noneHasNoIcon'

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
  $saveBody.Contains('RawSchemeName(SchemePicker.SelectedItem)') -and
  $saveBody.Contains('allowExisting: false') -and
  $saveBody.Contains('SchemeStore.LoadAll()') -and
  $saveBody.Contains('MessageBoxButton.YesNo') -and
  -not ($saveBody.Contains('allowExisting: true'))
) 'sp.saveSelectedScheme'

Check (
  -not ($pickerRegion.Contains('x:Name="BtnRenameScheme"')) -and
  -not ($pickerRegion.Contains('<Button')) -and
  -not ($scheme.Contains('void BtnRenameScheme_Click('))
) 'sp.noExtraButtons'

Check (
  $xaml.Contains('x:Key="SchemePickerContextMenu"') -and
  $xaml.Contains('SchemeContextMenu_Opened') -and
  $xaml.Contains('Click="BtnSchemeRename_Click"') -and
  $xaml.Contains('Click="BtnSchemeDuplicate_Click"') -and
  $xaml.Contains('Click="BtnSchemeDelete_Click"')
) 'sp.contextMenu'

Check (
  $scheme.Contains('void SchemeContextMenu_Opened(') -and
  $scheme.Contains('void BtnSchemeRename_Click(') -and
  $scheme.Contains('void BtnSchemeDuplicate_Click(') -and
  $scheme.Contains('void BtnSchemeDelete_Click(') -and
  $scheme.Contains('SchemeContextMenu_Opened')
) 'sp.contextHandlers'

Check (
  $nameFromMenuBody.Contains('mark.Kind != NameKind.Scheme') -and
  -not ($nameFromMenuBody.Contains('"-"')) -and
  -not ($nameFromMenuBody.Contains('PickerCreateText')) -and
  $menuBody.Contains('IsEnabled') -and
  $scheme.Contains('PlacementTarget')
) 'sp.contextGuards'

Check (
  $menuRenameBody.Contains('SchemeStore.Rename(') -and
  $menuDupBody.Contains('SchemeStore.Save(') -and
  $menuDupBody.Contains('SchemeLayout.SaveConfig(') -and
  $menuDelBody.Contains('SchemeStore.Delete(')
) 'sp.contextActions'

Check (
  $store.Contains('public static void Delete(') -and
  $store.Contains('".scheme.json"') -and
  $store.Contains('".cfg"') -and
  $store.Contains('".png"') -and
  $store.Contains('".shot.txt"')
) 'sp.storeDelete'

Check (
  [regex]::Matches($createBody + $menuRenameBody, 'prefix:\s*NameMarks\.Scheme').Count -ge 2
) 'sp.nameMarkInDialog'

# A ComboBox selection change bubbles to the TabControl; without this guard
# MainTabs_SelectionChanged re-enters RefreshSchemePicker and overflows the stack.
Check ($tabBody -match 'e\.OriginalSource\s*!=\s*MainTabs') 'sp.tabGuard'

# ContextMenu must not resolve to DependencyProperty.UnsetValue when the picker
# is right-clicked. A forward StaticResource reference inside a style trigger and
# a shared ContextMenu instance are both red-capable causes of that crash.
Check (
  -not ($xaml.Contains('Property="ContextMenu" Value="{x:Null}"'))
) 'sp.noNullContextMenu'

$styleAt = $xaml.IndexOf('<Style x:Key="PresetPickerItemStyle"')
$itemMenuAt = $xaml.IndexOf('x:Key="SchemePickerContextMenu"')
$boxMenuAt = $xaml.IndexOf('x:Key="SchemePickerBoxContextMenu"')
Check (
  $styleAt -ge 0 -and $itemMenuAt -ge 0 -and $boxMenuAt -ge 0 -and
  $itemMenuAt -lt $styleAt -and $boxMenuAt -lt $styleAt
) 'sp.contextMenuResourceOrder'

Check (
  $xaml.Contains('Value="{StaticResource SchemePickerContextMenu}"') -and
  $xaml.Contains('ContextMenu="{StaticResource SchemePickerBoxContextMenu}"')
) 'sp.contextMenuNotShared'

Finalize
