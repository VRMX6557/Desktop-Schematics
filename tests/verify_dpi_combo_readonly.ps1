# dpiBox "Masshtab" read-only: shows FACTUAL per-monitor Windows scale, IsEnabled=false, not applied.
# Keeps substrings for existing harnesses; does NOT modify verify_monitor_dpi/verify_display_editor/etc.
# Combo does NOT set real Windows-DPI. No GUI. No Apply. Pure ASCII.
$repo = Split-Path -Parent $PSScriptRoot
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$fail = 0

$ms = Src 'MainWindow.Scheme.cs'
$svc = Src 'Services.cs'

# extract dpiBox block
$start = $ms.IndexOf('var dpiBox')
$end = $ms.IndexOf('dpiCol.Children.Add(dpiBox)', $start)
if ($start -lt 0 -or $end -lt 0) { $end = $ms.Length }
$block = $ms.Substring($start, $end - $start)

# read-only combo
Check ($block -match 'dpiBox\.IsEnabled\s*=\s*false') 'dpiReadonly.isEnabledFalse'
Check ($block -match 'dpiBox\s*=\s*new\s+ComboBox') 'dpiReadonly.comboKept'
Check ($block -match 'HorizontalAlignment\.Stretch') 'dpiReadonly.stretchKept'

# dpiValues kept and populated
Check ($block -match 'int\[\]\s+dpiValues\s*=\s*\{\s*100\s*,\s*125\s*,\s*150\s*,\s*175\s*,\s*200\s*\}') 'dpiReadonly.dpiValues'
Check ($block.Contains('dpiValues')) 'dpiReadonly.dpiValuesKept'
Check ($block -match 'dpiValues\[i\]\s*==') 'dpiReadonly.matchAgainstDpiValues'

# selection from FACTUAL emLocal.Info.DpiScale
Check ($block.Contains('emLocal.Info.DpiScale')) 'dpiReadonly.selActualInfoDpiScale'
Check ($block -match 'actualScale') 'dpiReadonly.actualScaleVar'

# fallback emLocal.DpiScale (app-stored), emLocal.DpiScale kept
Check ($block.Contains('emLocal.DpiScale')) 'dpiReadonly.emLocalDpiScaleKept'
Check ($block -match 'dpiValues\[i\]\s*==\s*emLocal\.DpiScale') 'dpiReadonly.fallbackEmLocalDpiScale'

# app-scheme write reverted: NOT active
Check (-not $block.Contains('emLocal.DpiScale = dpiValues[dpiBox.SelectedIndex]')) 'dpiReadonly.noEmLocalDpiScaleAssignFromCombo'
Check (-not $block.Contains('emLocal.DpiScale=dpiValues[dpiBox.SelectedIndex]')) 'dpiReadonly.noEmLocalDpiScaleAssignFromCombo2'

# Tools.SaveScale kept (substring + API), app-stored em.DpiScale kept; NOT active from read-only combo
Check ($ms.Contains('Tools.SaveScale')) 'dpiReadonly.saveScaleSubstringKept'
Check ($svc -match 'public\s+static\s+void\s+SaveScale\s*\(') 'dpiReadonly.saveScaleApiKept'
Check ($block -match 'if\s*\(!dpiBox\.IsEnabled\)\s*return;') 'dpiReadonly.disabledGuardNoOp'
Check ($ms.Contains('em.DpiScale = scales.ContainsKey(key) ? scales[key] : 100;')) 'dpiReadonly.emDpiScalePreserved'

# combo selection not applied; no real Windows-DPI claim
Check ($block -match 'dpiBox\.SelectedIndex\s*=\s*sel') 'dpiReadonly.selectedIndex'

# NOT add scale to /SetMonitors; apply contract untouched (substring guards elsewhere)
Check (-not $block.Contains('SetMonitors')) 'dpiReadonly.noSetMonitorsInCombo'

Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
