$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$fail = 0

$iconsTab  = U @(0x0417,0x043D,0x0430,0x0447,0x043A,0x0438)
$winTab    = U @(0x041E,0x043A,0x043D,0x0430)
$scenTab   = U @(0x0421,0x0446,0x0435,0x043D,0x0430,0x0440,0x0438,0x0438)
$create    = U @(0x0421,0x043E,0x0437,0x0434,0x0430,0x0442,0x044C)
$edit      = U @(0x0418,0x0437,0x043C,0x0435,0x043D,0x0438,0x0442,0x044C)
$duplicate = U @(0x0414,0x0443,0x0431,0x043B,0x0438,0x0440,0x043E,0x0432,0x0430,0x0442,0x044C)
$delete    = U @(0x0423,0x0434,0x0430,0x043B,0x0438,0x0442,0x044C)
$warn      = U @(0x0412,0x044B,0x0431,0x0435,0x0440,0x0438,0x0442,0x0435,0x0020,0x0440,0x0430,0x0441,0x043A,0x043B,0x0430,0x0434,0x043A,0x0443,0x0020,0x043E,0x043A,0x043E,0x043D,0x002E)

$xaml = Src 'MainWindow.xaml'
$code = Src 'MainWindow'

function Scope([string]$startMark, [string]$endMark) {
  $s = $xaml.IndexOf($startMark)
  if ($s -lt 0) { return '' }
  $e = $xaml.Length
  if ($endMark) { $p = $xaml.IndexOf($endMark, $s); if ($p -ge 0) { $e = $p } }
  return $xaml.Substring($s, $e - $s)
}
function MBody([string]$name) {
  $m = [regex]::Match($code, '(?s)void ' + $name + '\(.*?\n        \}')
  if ($m.Success) { return $m.Value }
  return ''
}
function NewFrag([string]$scope, [string]$name) {
  $p = $scope.IndexOf('x:Name="' + $name + '"')
  if ($p -lt 0) { return '' }
  return $scope.Substring($p, [Math]::Min(420, $scope.Length - $p))
}

$icons = Scope ('<TabItem Header="' + $iconsTab + '">') ('<TabItem Header="' + $winTab + '">')
$wins  = Scope ('<TabItem Header="' + $winTab + '">') ('<TabItem Header="' + $scenTab + '">')

$iNew = NewFrag $icons 'BtnIconNew'
$wNew = NewFrag $wins 'BtnWindowNew'
$iBody = MBody 'BtnIconNew_Click'
$wBody = MBody 'BtnWindowNew_Click'
$iMenuBody = MBody 'IconList_PreviewMouseRightButtonUp'
$wMenuBody = MBody 'WindowList_PreviewMouseRightButtonUp'
$dupBody = MBody 'BtnWindowDuplicate_Click'

Check ($icons.Contains('x:Name="BtnIconNew"') -and $icons.Contains('Content="' + $create + '"') -and $icons.Contains('Click="BtnIconNew_Click"')) 'create.iconNew'
Check ($wins.Contains('x:Name="BtnWindowNew"') -and $wins.Contains('Content="' + $create + '"') -and $wins.Contains('Click="BtnWindowNew_Click"')) 'create.windowNew'
Check ($iNew.Contains('HorizontalAlignment="Left"') -and $iNew.Contains('Margin="7,4,0,0"') -and $iNew.Contains('Background="{DynamicResource BtnBg}"') -and $iNew.Contains('Foreground="{DynamicResource Fg}"') -and $iNew.Contains('BorderBrush="{DynamicResource BorderCol}"') -and -not $iNew.Contains('Padding=') -and -not $iNew.Contains('FontSize=')) 'create.iconCreateStyle'
Check ($wNew.Contains('HorizontalAlignment="Left"') -and $wNew.Contains('Margin="7,4,0,0"') -and $wNew.Contains('Background="{DynamicResource BtnBg}"') -and $wNew.Contains('Foreground="{DynamicResource Fg}"') -and $wNew.Contains('BorderBrush="{DynamicResource BorderCol}"') -and -not $wNew.Contains('Padding=') -and -not $wNew.Contains('FontSize=')) 'create.windowCreateStyle'

$menuOpen = '<ContextMenu FlowDirection="LeftToRight" Placement="MousePoint" Opened="ContextMenu_Opened">'
Check ($icons.Contains('PreviewMouseRightButtonUp="IconList_PreviewMouseRightButtonUp"') -and $icons.Contains('<ListBox.ContextMenu>') -and $icons.Contains($menuOpen) -and $icons.Contains('Header="' + $edit + '" Click="BtnIconRename_Click"') -and $icons.Contains('Header="' + $duplicate + '" Click="BtnIconFromPreset_Click"') -and $icons.Contains('Header="' + $delete + '" Click="BtnIconDelete_Click"')) 'create.iconMenu'
Check ($wins.Contains('PreviewMouseRightButtonUp="WindowList_PreviewMouseRightButtonUp"') -and $wins.Contains('<ListBox.ContextMenu>') -and $wins.Contains($menuOpen) -and $wins.Contains('Header="' + $edit + '" Click="BtnWindowRename_Click"') -and $wins.Contains('Header="' + $duplicate + '" Click="BtnWindowDuplicate_Click"') -and $wins.Contains('Header="' + $delete + '" Click="BtnWindowDelete_Click"')) 'create.windowMenu'

$legacy = @('BtnIconSaveCurrent','BtnIconRename','BtnIconDelete','BtnWindowSaveCurrent','BtnWindowRename','BtnWindowDelete')
$legacyStill = $false
foreach ($n in $legacy) { if ($icons.Contains('x:Name="' + $n + '"') -or $wins.Contains('x:Name="' + $n + '"')) { $legacyStill = $true } }
Check (-not $legacyStill -and -not $code.Contains('BtnIconSaveCurrent.IsEnabled') -and -not $code.Contains('BtnWindowSaveCurrent.IsEnabled')) 'create.noLegacyButtons'
Check ($icons.Contains('x:Name="BtnIconLoad"') -and $wins.Contains('x:Name="BtnWindowLoad"')) 'create.loadersKept'
$applyLabel = U @(0x041F,0x0440,0x0438,0x043C,0x0435,0x043D,0x0438,0x0442,0x044C)
$hintApply = U @(0x043D,0x0430,0x0436,0x043C,0x0438,0x0442,0x0435,0x0020,0x00AB,0x041F,0x0440,0x0438,0x043C,0x0435,0x043D,0x0438,0x0442,0x044C,0x00BB)
Check ($icons.Contains('x:Name="BtnIconLoad" Content="' + $applyLabel + '"')) 'create.iconLoadLabel'
Check ($icons.Contains($hintApply)) 'create.iconHintLabel'

Check ($iBody.Contains('BtnIconSaveCurrent_Click(')) 'create.callsSave'
Check ($wBody.Contains('BtnWindowSaveCurrent_Click(')) 'create.callsSave'
Check ($icons.Contains('Click="BtnIconRename_Click"') -and $icons.Contains('Click="BtnIconFromPreset_Click"') -and $icons.Contains('Click="BtnIconDelete_Click"')) 'create.menuCalls'
Check ($wins.Contains('Click="BtnWindowRename_Click"') -and $wins.Contains('Click="BtnWindowDuplicate_Click"') -and $wins.Contains('Click="BtnWindowDelete_Click"')) 'create.menuCalls'
Check ($iMenuBody.Contains('SelectedIndex') -and $wMenuBody.Contains('SelectedIndex')) 'create.rightClickSelect'
Check ($dupBody.Contains('Loc.T("' + $warn + '")') -and $dupBody.Contains('AskWindowName(') -and $dupBody.Contains('WindowLayoutStore.Load(') -and $dupBody.Contains('WindowLayoutStore.Save(') -and $dupBody.Contains('new WindowLayout') -and $dupBody.Contains('Mode =') -and $dupBody.Contains('Windows =')) 'create.windowDuplicate'

Finalize
