$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
# RED/GREEN harness: ROADMAP stage 111 - counter "Selected N of M", monitor chips removed,
# left color bar bound to PickerRow.Selected (not ListBoxItem.IsSelected).
# Pure ASCII: every Russian literal is assembled from Unicode code points by U().
# No table-rendering cmdlets. C# 5 only.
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

# --- Russian literals via U() (ASCII-only source) ---
# word "Vybrano" (selected)
$vybrano = U @(0x0412,0x044B,0x0431,0x0440,0x0430,0x043D,0x043E)
# word "iz" (of)
$iz      = U @(0x0438,0x0437)
# word "Vse" (all)
$vse     = U @(0x0412,0x0441,0x0435)
# phrase "Vybrat' vse" (select all)
$selAll  = U @(0x0412,0x044B,0x0431,0x0440,0x0430,0x0442,0x044C,0x0020,0x0432,0x0441,0x0435)

$xaml = ReadText 'WindowPickerDialog.xaml'
$code = ReadText 'WindowPickerDialog.xaml.cs'
$svc  = ReadText 'Services.Windows.cs'

# --- XAML: counter kept, monitor chips removed, rest intact ---
Check ($xaml.Contains('x:Name="CounterText"')) 'chips.counterText'
Check (-not $xaml.Contains('x:Name="ChipsPanel"')) 'chips.chipsPanel.removed'
Check (-not $xaml.Contains('<WrapPanel')) 'chips.wrapPanel.removed'
Check (-not $xaml.Contains('x:Key="MonitorChipStyle"')) 'chips.monitorChipStyle.removed'
Check (-not $xaml.Contains('TargetType="ToggleButton"')) 'chips.toggleButton.removed'
Check ($xaml.Contains('x:Name="SelectAllCheck"')) 'chips.selectAllCheckKept'
Check ($xaml.Contains('Content="' + $selAll + '"')) 'chips.selectAllLabelKept'
Check ($xaml.Contains('x:Name="OpenAppsCheck"')) 'chips.openAppsCheckKept'
Check ($xaml.Contains('x:Name="MonitorColumn"')) 'chips.monitorColumnKept'

# --- XAML: left color bar bound to PickerRow.Selected, NOT ListBoxItem.IsSelected ---
Check ($xaml.Contains('x:Name="selBar"')) 'bar.name'
Check ([regex]::IsMatch($xaml, 'x:Name="selBar"[^>]*Width="3"')) 'bar.width3'
Check ([regex]::IsMatch($xaml, 'x:Name="selBar"[^>]*HorizontalAlignment="Left"')) 'bar.left'
Check ([regex]::IsMatch($xaml, 'x:Name="selBar"[^>]*Background="\{DynamicResource Accent\}"')) 'bar.accentToken'
Check ([regex]::IsMatch($xaml, 'x:Name="selBar"[^>]*Visibility="Collapsed"')) 'bar.collapsed'
Check ($xaml.Contains('<DataTrigger Binding="{Binding Selected}" Value="True">')) 'bar.dataTriggerSelected'
Check (-not $xaml.Contains('<DataTrigger Binding="{Binding IsSelected}"')) 'bar.notBoundToListBoxIsSelected'
Check (-not $xaml.Contains('Property="IsChecked"')) 'chips.isChecked.removedWithChip'
Check (-not $code.Contains('tb.IsChecked')) 'chips.noChipIsCheckedBinding'
Check ($xaml.Contains('DynamicResource')) 'chips.dynamicResource'
Check (-not $xaml.Contains('#FF')) 'chips.noHardcodedColors'

# --- C#: C# 5, counter plumbing, chips removed ---
Check (-not $code.Contains('using System.Windows.Controls.Primitives;')) 'code.primitives.removed'
Check (-not $code.Contains('List<string> monitors')) 'code.monitorsList.removed'
Check ($code.Contains('OrdinalIgnoreCase')) 'code.ordinalIgnoreCase'
Check (-not $code.Contains('BuildChips')) 'code.buildChips.removed'
Check (-not $code.Contains('UpdateChips')) 'code.updateChips.removed'
Check (-not $code.Contains('ChipsPanel')) 'code.chipsPanel.removed'
Check (-not $code.Contains('MonitorChipStyle')) 'code.monitorChipStyle.removed'
Check ($code.Contains('UpdateCounter')) 'code.updateCounter'
Check ($code.Contains('SelectedCount')) 'code.selectedCount'
Check (-not $code.Contains('MonitorAllSelected')) 'code.monitorAllSelected.removed'
Check (-not $code.Contains('Chip_Click')) 'code.chipClick.removed'
Check (-not $code.Contains('RebuildMonitors')) 'code.rebuildMonitors.removed'
Check ($code.Contains('RecalcSelectAll')) 'code.recalcSelectAll'
Check ($code.Contains('PropertyChanged')) 'code.propertyChanged'
Check ($code.Contains('INotifyPropertyChanged')) 'code.inotifyPropertyChanged'

# --- C#: counter text word + {0} + word + {1} ---
Check ($code.Contains('string.Format("' + $vybrano + ' {0} ' + $iz + ' {1}' + '"')) 'code.counterFormat'

# --- C#: monitor names only via MonitorOf() ---
Check ($code.Contains('WindowLayoutStore.MonitorOf')) 'code.monitorOf'
Check ($code.Contains('MonitorOf(')) 'code.monitorOfCall'

# --- C#: mixed state of select-all (tri-state null) ---
Check ($code.Contains('IsChecked = null')) 'code.mixedStateNull'
Check ($code.Contains('AllChecked')) 'code.allChecked'

# --- C#: existing select-all handlers stay ---
Check ($code.Contains('SelectAllCheck_Checked')) 'code.checkedHandler'
Check ($code.Contains('SelectAllCheck_Unchecked')) 'code.uncheckedHandler'
Check ($code.Contains('WindowList_SelectionChanged')) 'code.selectionChanged'
Check ($code.Contains('RowCheck_Click')) 'code.rowCheckClick'

# --- Services.Windows.cs: MonitorOf exposed, naming scheme intact ---
Check ($svc.Contains('internal static string MonitorOf(IntPtr h)')) 'svc.monitorOfInternal'
Check ($svc.Contains('custom + " (" + shortId + ")"')) 'svc.monitorNaming'
Check ($svc.Contains('shortId = mon.ShortId.Length > 0 ? mon.ShortId : mon.Name;')) 'svc.shortId'

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
Write-Output ('FAIL=' + $fail)
Finalize
