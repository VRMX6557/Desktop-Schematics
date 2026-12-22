$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
# RED/GREEN harness: Task 34/35 - window picker dialog (ListBox-based rewrite).
# Pure ASCII: every Russian literal is assembled from Unicode code points by U().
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

$selectAll = U @(0x0412,0x044B,0x0431,0x0440,0x0430,0x0442,0x044C,0x0020,0x0432,0x0441,0x0435)
$colProc   = U @(0x041F,0x0440,0x043E,0x0446,0x0435,0x0441,0x0441)
$colTitle  = U @(0x0417,0x0430,0x0433,0x043E,0x043B,0x043E,0x0432,0x043E,0x043A)
$colMon    = U @(0x041C,0x043E,0x043D,0x0438,0x0442,0x043E,0x0440)
$modeOpen  = U @(0x041E,0x0442,0x043A,0x0440,0x044B,0x0442,0x044C,0x0020,0x0438,0x0020,0x043F,0x0435,0x0440,0x0435,0x043C,0x0435,0x0441,0x0442,0x0438,0x0442,0x044C)
$modeMove  = U @(0x0422,0x043E,0x043B,0x044C,0x043A,0x043E,0x0020,0x043F,0x0435,0x0440,0x0435,0x043C,0x0435,0x0441,0x0442,0x0438,0x0442,0x044C)
$nameLabel = U @(0x0418,0x043C,0x044F,0x0020,0x0440,0x0430,0x0441,0x043A,0x043B,0x0430,0x0434,0x043A,0x0438)
$oldPrompt = U @(0x041E,0x0442,0x043C,0x0435,0x0442,0x044C,0x0020,0x043E,0x043A,0x043D,0x0430,0x002C,0x0020,0x043A,0x043E,0x0442,0x043E,0x0440,0x044B,0x0435,0x0020,0x043D,0x0443,0x0436,0x043D,0x043E,0x0020,0x0441,0x043E,0x0445,0x0440,0x0430,0x043D,0x0438,0x0442,0x044C,0x003A)

Check (Test-Path -LiteralPath (Join-Path $root 'WindowPickerDialog.xaml')) 'picker.xamlExists'
Check (Test-Path -LiteralPath (Join-Path $root 'WindowPickerDialog.xaml.cs')) 'picker.codeExists'

$xaml = ReadText 'WindowPickerDialog.xaml'
$code = ReadText 'WindowPickerDialog.xaml.cs'
$proj = ReadText 'MonitorPresets.csproj'

# --- Structure (ListBox rewrite) ---
Check ($xaml.Contains('x:Name="SelectAllCheck"')) 'picker.selectAllCheck'
Check ($xaml.Contains('Content="' + $selectAll + '"')) 'picker.selectAllLabel'
Check ([regex]::IsMatch($xaml, '<ListBox\s[^>]*x:Name="WindowList"')) 'picker.windowList'
Check ($xaml.Contains('ItemContainerStyle="{StaticResource PickerRowStyle}"')) 'picker.itemContainerStyle'
Check (-not $xaml.Contains('GridView')) 'picker.noGridView'
Check ($xaml.Contains($colProc)) 'picker.colProc'
Check ($xaml.Contains($colTitle)) 'picker.colTitle'
Check ($xaml.Contains($colMon)) 'picker.colMonitor'
Check ($xaml.Contains('x:Name="BtnOk"')) 'picker.btnOk'
Check ($xaml.Contains('x:Name="BtnCancel"')) 'picker.btnCancel'
Check ($xaml.Contains('WindowStartupLocation="CenterOwner"')) 'picker.centerOwner'
Check ($xaml.Contains('Icon="appicon.ico"')) 'picker.icon'

# --- Code-behind handlers (must stay) ---
Check ($code.Contains('SelectAllCheck_Checked')) 'picker.checkedHandler'
Check ($code.Contains('SelectAllCheck_Unchecked')) 'picker.uncheckedHandler'
Check ($code.Contains('WindowList_SelectionChanged')) 'picker.selectionChanged'
Check ($code.Contains('AllChecked')) 'picker.allCheckedRecalc'
Check ($code.Contains('public List<WindowEntry> Result')) 'picker.resultProperty'
Check ($code.Contains('DialogResult = true')) 'picker.dialogResultTrue'
Check ($code.Contains('WindowPickerDialog(')) 'picker.constructor'
Check ($code.Contains('List<WindowInfo>')) 'picker.windowsParam'
Check ($code.Contains('new WindowEntry')) 'picker.buildsEntries'
Check ($code.Contains('IsChecked')) 'picker.checkState'

# --- csproj ---
Check ($proj.Contains('<Page Include="WindowPickerDialog.xaml"')) 'picker.csprojPage'
Check ($proj.Contains('<Compile Include="WindowPickerDialog.xaml.cs"')) 'picker.csprojCompile'
Check ($proj.Contains('<DependentUpon>WindowPickerDialog.xaml</DependentUpon>')) 'picker.csprojDependent'

# --- Open apps checkbox / columns / resize ---
Check (-not $xaml.Contains('x:Name="ModeCombo"')) 'picker.modeComboRemoved'
Check ($xaml.Contains('x:Name="OpenAppsCheck"')) 'picker.openAppsCheck'
Check ($xaml.Contains('IsChecked="True"')) 'picker.openAppsDefaultChecked'
Check (-not $xaml.Contains('Width="200"')) 'picker.noWide200'
Check ($xaml.Contains('SizeChanged="WindowList_SizeChanged"')) 'picker.listSizeChanged'
Check ($code.Contains('WindowList_SizeChanged')) 'picker.fillHandlerCode'
Check ($code.Contains('MonitorColumn.Width')) 'picker.fillColumnWidth'
Check ([regex]::IsMatch($xaml, '<ColumnDefinition[^>]*Width="142"[^>]*SharedSizeGroup="ProcCol"')) 'picker.procColumn142'
Check ([regex]::IsMatch($xaml, '<ColumnDefinition[^>]*Width="208"[^>]*SharedSizeGroup="TitleCol"')) 'picker.titleColumn208'
Check ([regex]::IsMatch($xaml, '<ColumnDefinition[^>]*x:Name="MonitorColumn"[^>]*Width="122"')) 'picker.monitorColumn122'
Check (-not $xaml.Contains('ProcCheck')) 'picker.noCheckboxColumn'
Check (-not $xaml.Contains('selBar')) 'picker.noSelectionBar'
Check (-not $code.Contains('RowCheck_Click')) 'picker.noRowCheckHandler'
Check ($xaml.Contains('MouseLeftButtonDown="RowProc_MouseLeftButtonDown"')) 'picker.procClickHandler'
Check ($code.Contains('RowProc_MouseLeftButtonDown') -and [regex]::IsMatch($code, 'row\.Selected\s*=\s*!\s*row\.Selected')) 'picker.procClickToggles'
Check ([regex]::IsMatch($xaml, 'Text="' + [regex]::Escape($colProc) + '"[\s\S]{0,160}?HorizontalAlignment="Left"[\s\S]{0,120}?Margin="6,0,6,0"[\s\S]{0,120}?TextTrimming="CharacterEllipsis"[\s\S]{0,120}?ToolTip="' + [regex]::Escape($colProc) + '"')) 'picker.headerProcLeftAligned'
Check ([regex]::IsMatch($xaml, 'Text="' + [regex]::Escape($colTitle) + '"[\s\S]{0,160}?HorizontalAlignment="Left"[\s\S]{0,120}?Margin="6,0,6,0"[\s\S]{0,120}?TextTrimming="CharacterEllipsis"[\s\S]{0,120}?ToolTip="' + [regex]::Escape($colTitle) + '"')) 'picker.headerTitleLeftAligned'
Check ($xaml.Contains('Content="' + $colMon + '"') -and $xaml.Contains('Grid.Row="2" Margin="7,0,17,0"')) 'picker.headerMonIndent'
Check ([regex]::IsMatch($xaml, '<Grid x:Name="ModeTogglePanel"[\s\S]*?<ColumnDefinition Width="\*"/>[\s\S]*?<ColumnDefinition Width="\*"/>')) 'picker.modeToggleEqualWidth'
Check ([regex]::IsMatch($xaml, 'x:Name="ModeTogglePanel"[\s\S]{0,200}?Margin="0,0,0,2"')) 'picker.modeToggleIndent'
Check ([regex]::IsMatch($xaml, 'x:Name="ModeTogglePanel"[\s\S]{0,200}?HorizontalAlignment="Stretch"')) 'picker.modeToggleColumnFill'
Check ($xaml.Contains('x:Name="NameBox"') -and $xaml.Contains($nameLabel)) 'picker.nameInside'
Check (-not $xaml.Contains($oldPrompt)) 'picker.oldTitleRemoved'
Check ($xaml.Contains('IsHitTestVisible="False" Margin="7,0,0,0"')) 'picker.separatorOverlayAligned'
Check ($code.Contains('headerGrid.ActualWidth - 142 - 208')) 'picker.monitorColumnFromHeader'
Check (-not $code.Contains('WindowList.ActualWidth - 4 - 142 - 208 - 17')) 'picker.noScrollbarReserve'
Check (-not $code.Contains('SelectedIndex')) 'picker.modeComboSelectedIndexGone'
Check ($code.Contains('"OpenAndMove"')) 'picker.modeOpenValue'
Check ($code.Contains('"MoveOnly"')) 'picker.modeMoveValue'
Check ($code.Contains('Path = w.Path')) 'picker.pathCaptured'
Check ($code.Contains('public string Mode')) 'picker.modeProperty'
Check ($code.Contains('Mode = mode')) 'picker.modeStored'
Check ($code.Contains('Maximized = w.Maximized')) 'picker.maximizedCaptured'

# --- Themes: no global ListView/GridView styles (Task 34) ---
foreach ($pair in @(@('Themes\Dark.xaml','dark'), @('Themes\Light.xaml','light'))) {
    $theme = ReadText $pair[0]
    $tag = $pair[1]
    Check (-not $theme.Contains('<Style TargetType="ListView"')) ('redesign.' + $tag + '.noGlobalListView')
    Check (-not $theme.Contains('<Style TargetType="ListViewItem"')) ('redesign.' + $tag + '.noGlobalListViewItem')
    Check (-not $theme.Contains('<Style TargetType="GridViewColumnHeader"')) ('redesign.' + $tag + '.noGlobalHeader')
}

# --- Local pattern: ListBox item container with Border "bd" triggers ---
Check ($xaml.Contains('<Window.Resources>')) 'redesign.windowResources'
$rowStyle = [regex]::Match($xaml, '(?s)<Style[^>]*TargetType="ListBoxItem".*?</Style>').Value
Check ($rowStyle.Contains('<ControlTemplate TargetType="ListBoxItem">')) 'redesign.rowControlTemplate'
Check ($rowStyle.Contains('x:Name="bd"')) 'redesign.rowBorderNamed'
Check ($rowStyle.Contains('IsMouseOver')) 'redesign.rowHoverSingle'
Check ($rowStyle.Contains('IsSelected')) 'redesign.rowSelected'
Check ($rowStyle.Contains('DynamicResource')) 'redesign.rowDynamic'
Check ($xaml.Contains('Grid.IsSharedSizeScope="True"')) 'redesign.sharedSizeScope'
Check ($xaml.Contains('Foreground="{DynamicResource FgDim}"')) 'redesign.headerDynamic'
Check (-not $xaml.Contains('#FF')) 'redesign.noHardcodedColors'

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
Write-Output ('FAIL=' + $fail)
Finalize
