$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
# RED/GREEN harness (2026-12-03): counter "Vybrano N iz M" on the button row (Grid.Row=4)
# + CheckBox "Otkryvat' prilozheniya" instead of ComboBox ModeCombo in WindowPickerDialog.
# Approved layout docs\prototypes\2026-12-03-counter-row-open-apps-after-v2 (Russian name in repo).
# Pure ASCII; every Russian literal is assembled from Unicode code points by U().
# Source-level checks only; no GUI, no build, no Apply, no process launching. C# 5 only.
# No table-rendering cmdlets. Does not touch userdata / app.*.json / themes.
$fail = 0

# --- Russian literals via U() (ASCII-only source) ---
# phrase "Otkryvat' prilozheniya" (Open apps)
$openApps   = U @(0x041E,0x0442,0x043A,0x0440,0x044B,0x0432,0x0430,0x0442,0x044C,0x0020,0x043F,0x0440,0x0438,0x043B,0x043E,0x0436,0x0435,0x043D,0x0438,0x044F)
# phrase "Sohranit' vybrannye" (Save selected)
$saveSel    = U @(0x0421,0x043E,0x0445,0x0440,0x0430,0x043D,0x0438,0x0442,0x044C,0x0020,0x0432,0x044B,0x0431,0x0440,0x0430,0x043D,0x043D,0x044B,0x0435)
# word "Otmena" (Cancel)
$cancel     = U @(0x041E,0x0442,0x043C,0x0435,0x043D,0x0430)
# word "Dobavit'" (Add)
$addBtn     = U @(0x0414,0x043E,0x0431,0x0430,0x0432,0x0438,0x0442,0x044C)
# phrase "Vybrat' vse" (Select all)
$selectAll  = U @(0x0412,0x044B,0x0431,0x0440,0x0430,0x0442,0x044C,0x0020,0x0432,0x0441,0x0435)
# phrase "Zapomnit' svernutye" (Remember minimized)
$rememberMn = U @(0x0417,0x0430,0x043F,0x043E,0x043C,0x043D,0x0438,0x0442,0x044C,0x0020,0x0441,0x0432,0x0435,0x0440,0x043D,0x0443,0x0442,0x044B,0x0435)
# removed combo labels (must NOT be in dialog XAML anymore)
$modeOpen   = U @(0x041E,0x0442,0x043A,0x0440,0x044B,0x0442,0x044C,0x0020,0x0438,0x0020,0x043F,0x0435,0x0440,0x0435,0x043C,0x0435,0x0441,0x0442,0x0438,0x0442,0x044C)
$modeMove   = U @(0x0422,0x043E,0x043B,0x044C,0x043A,0x043E,0x0020,0x043F,0x0435,0x0440,0x0435,0x043C,0x0435,0x0441,0x0442,0x0438,0x0442,0x044C)

$xaml     = Src 'WindowPickerDialog.xaml'
$code     = Src 'WindowPickerDialog.xaml.cs'
$settings = Src 'Settings.cs'
$svc      = Src 'Services.Windows.cs'
$mainWin  = Src 'MainWindow.Windows.cs'
$aggPath  = Join-Path (Split-Path -Parent $PSScriptRoot) 'tests\run_verify_all.ps1'
$agg      = if (Test-Path -LiteralPath $aggPath) { ReadText $aggPath } else { '' }

# ================= 1. CounterText on button row Grid.Row=4, not in toolbar =================
Check ($xaml.Contains('x:Name="CounterText"')) 'counter.nameKept'
$iRow1 = $xaml.IndexOf('Grid.Row="1"')
$iRow2 = $xaml.IndexOf('Grid.Row="2"')
$iRow4 = $xaml.IndexOf('Grid.Row="4"')
$iCnt  = $xaml.IndexOf('x:Name="CounterText"')
$toolbar = ''
if ($iRow1 -ge 0 -and $iRow2 -gt $iRow1) { $toolbar = $xaml.Substring($iRow1, $iRow2 - $iRow1) }
$row4 = ''
if ($iRow4 -ge 0) { $row4 = $xaml.Substring($iRow4) }
Check ($iCnt -ge 0 -and $iRow4 -ge 0 -and $iCnt -gt $iRow4) 'counter.onButtonRow4'
Check ($iCnt -ge 0 -and -not $toolbar.Contains('CounterText')) 'counter.notInToolbar'
Check ($row4.Contains('CounterText')) 'counter.insideRow4'
# counter tag: FgDim + centered + column 0, not pinned to toolbar row/column
$cntMatch = [regex]::Match($xaml, '<TextBlock[^>]*x:Name="CounterText"[^>]*>')
$cntTag = if ($cntMatch.Success) { $cntMatch.Value } else { '' }
Check ($cntTag.Contains('Foreground="{DynamicResource FgDim}"')) 'counter.fgDim'
Check ($cntTag.Contains('VerticalAlignment="Center"')) 'counter.verticalCenter'
Check (-not ($cntTag -match 'Grid.Row="1"')) 'counter.notToolbarRow'
Check ($cntTag -match 'Grid.Column="0"') 'counter.column0'
# buttons stay on the right; unchanged widths / margins / names
Check ($row4.Contains('Width="160"')) 'buttons.width160'
Check ($row4.Contains('Width="90"')) 'buttons.width90'
Check ($row4.Contains('x:Name="BtnOk"')) 'buttons.btnOk'
Check ($row4.Contains('x:Name="BtnCancel"')) 'buttons.btnCancel'
Check ($row4.Contains('Content="' + $saveSel + '"')) 'buttons.saveSelectedLabel'
Check ($row4.Contains('Content="' + $cancel + '"')) 'buttons.cancelLabel'
Check ($row4.Contains('Margin="0,8,0,0"')) 'buttons.rowMargin'
Check ($row4.Contains('Grid.Column="1"')) 'buttons.column1Right'
Check ($xaml.Contains('Grid.Row="4"')) 'buttons.gridRow4Kept'
# counter logic untouched in essence
Check ($code.Contains('void UpdateCounter')) 'code.updateCounterKept'
Check ($code.Contains('void RecalcSelectAll')) 'code.recalcSelectAllKept'
Check ($code.Contains('UpdateCounter(total, selected);')) 'code.updateCounterCallKept'

# ================= 2. ModeCombo removed; OpenAppsCheck added =================
Check (-not $xaml.Contains('x:Name="ModeCombo"')) 'modeCombo.xamlRemoved'
Check (-not $xaml.Contains('ModeCombo')) 'modeCombo.xamlGone'
Check (-not $code.Contains('ModeCombo')) 'modeCombo.codeGone'
Check (-not $code.Contains('ModeCombo.SelectedIndex')) 'modeCombo.selectedIndexGone'
Check (-not $xaml.Contains($modeOpen)) 'modeCombo.openLabelRemoved'
Check (-not $xaml.Contains($modeMove)) 'modeCombo.moveLabelRemoved'
# CheckBox x:Name="OpenAppsCheck" Content="Otkryvat' prilozheniya" IsChecked="True"
$openMatch = [regex]::Match($xaml, '<CheckBox[^>]*x:Name="OpenAppsCheck"[^>]*>')
$openTag = if ($openMatch.Success) { $openMatch.Value } else { '' }
Check $openMatch.Success 'openApps.exists'
Check (-not $openMatch.Success -or $openTag -notmatch '^<ComboBox') 'openApps.notComboBox'
Check ($openTag.Contains('Content="' + $openApps + '"')) 'openApps.content'
Check ($openTag -match 'IsChecked="True"') 'openApps.defaultChecked'
Check ($xaml.Contains('x:Name="OpenAppsCheck"')) 'openApps.name'
# swap with "Dobavit'" (approved v2): OpenAppsCheck in left group, AddButton in last column, margin 12
$iOpen = $xaml.IndexOf('x:Name="OpenAppsCheck"')
$iAdd  = $xaml.IndexOf('x:Name="AddButton"')
Check ($iOpen -ge 0 -and $iAdd -ge 0 -and $iAdd -gt $iOpen) 'openApps.swapWithAdd'
Check ($openTag.Contains('Margin="12,0,0,0"')) 'openApps.margin12'
$addMatch = [regex]::Match($xaml, '<Button[^>]*x:Name="AddButton"[^>]*>')
$addTag = if ($addMatch.Success) { $addMatch.Value } else { '' }
Check ($addTag.Contains('Content="' + $addBtn + '"')) 'addButton.labelKept'
Check ($addTag.Contains('Margin="12,0,0,0"')) 'addButton.margin12'
Check ($addTag.Contains('Grid.Column="2"')) 'addButton.lastColumn'
Check (-not $toolbar.Contains('x:Name="ModeCombo"')) 'modeCombo.notInToolbar'
# nothing else invented: existing controls preserved
Check ($xaml.Contains('x:Name="SelectAllCheck"')) 'keep.selectAll'
Check ($xaml.Contains('Content="' + $selectAll + '"')) 'keep.selectAllLabel'
Check ($xaml.Contains('x:Name="RememberMinimizedCheck"')) 'keep.rememberMinimized'
Check ($xaml.Contains('Content="' + $rememberMn + '"')) 'keep.rememberMinimizedLabel'
Check ($xaml.Contains('x:Name="AddButton"')) 'keep.addButton'
Check ($xaml.Contains('x:Name="MonitorColumn"')) 'keep.monitorColumn'
Check ($xaml.Contains('x:Name="selBar"')) 'keep.selBar'
Check ($xaml.Contains('Grid.Row="2"')) 'keep.gridRow2'
Check ($xaml.Contains('Grid.IsSharedSizeScope="True"')) 'keep.sharedSizeScope'
Check (-not $xaml.Contains('x:Key="MonitorChipStyle"')) 'keep.monitorChipStyleRemoved'
Check (-not $xaml.Contains('x:Name="ChipsPanel"')) 'keep.chipsPanelRemoved'
Check ($xaml.Contains('DynamicResource')) 'keep.dynamicResource'
Check (-not $xaml.Contains('#FF')) 'keep.noHardcodedColors'

# ================= 3. Mapping + Mode saving (BtnOk / Save) =================
Check ($code.Contains('OpenAppsCheck.IsChecked == true')) 'mode.readsIsChecked'
# checked -> OpenAndMove ; unchecked -> MoveOnly
Check ([regex]::IsMatch($code, 'OpenAppsCheck\.IsChecked\s*==\s*true\s*\?\s*"OpenAndMove"\s*:\s*"MoveOnly"')) 'mode.mapping'
Check ($code.Contains('"OpenAndMove"')) 'mode.openAndMove'
Check ($code.Contains('"MoveOnly"')) 'mode.moveOnly'
Check ($code.Contains('string mode =')) 'mode.local'
Check ($code.Contains('Mode = mode;')) 'mode.assigned'
Check ($code.Contains('public string Mode { get; private set; }')) 'mode.property'
Check ($code.Contains('void BtnOk_Click')) 'ok.handler'
Check ($code.Contains('DialogResult = true')) 'ok.dialogResult'
# Save / Ok chain keeps Mode (existing code untouched)
Check ($mainWin.Contains('Mode = picker.Mode')) 'save.modeFromPicker'
Check ($mainWin.Contains('WindowLayoutStore.Save(layout)')) 'save.windowLayoutStoreSave'
Check ($svc.Contains('public static void Save(WindowLayout layout)')) 'save.method'
Check ($svc.Contains('d.mode = string.IsNullOrEmpty(l.Mode) ? "MoveOnly" : l.Mode;')) 'save.dtoMode'
Check ($svc.Contains('public string Mode;')) 'save.modeField'
# RememberMinimized / stage 116 untouched
Check ($code.Contains('RememberMinimizedCheck.IsChecked')) 'keep.rememberMinimizedRead'
Check ($svc.Contains('pendingRememberMinimized')) 'keep.pendingRememberMinimized'

# ================= 4. Localization =================
Check ($settings.Contains('En["' + $openApps + '"] = "Open apps";')) 'loc.openAppsKey'
Check (-not $settings.Contains('Loc.En["lang"')) 'loc.langUntouched'
Check ($settings.Contains('Get("lang", "system")')) 'loc.langDefaultSystem'
Check ($settings.Contains('Get("theme", "system")')) 'loc.themeDefaultSystem'

# ================= 5. C# 5 =================
Check (-not ($code -match '\$"')) 'csharp5.noInterpolation'
Check (-not ($code.Contains('nameof('))) 'csharp5.noNameof'
Check (-not ($code.Contains('?.'))) 'csharp5.noNullConditional'
Check (-not ($code.Contains('??='))) 'csharp5.noCoalesceAssign'
Check (-not ($code.Contains('out var '))) 'csharp5.noOutVar'
Check (-not ($xaml.Contains('${'))) 'csharp5.xamlNoInterpolation'

# ================= aggregator =================
Check ($agg.Contains("'verify_layout_mode.ps1',")) 'agg.entry'

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
Write-Output ('FAIL=' + $fail)
Write-Output ('HARNESS_FAIL=' + $fail)
Write-Output ('LAYOUT_MODE_FAIL=' + $fail)
Finalize
