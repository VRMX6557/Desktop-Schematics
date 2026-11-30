$repo = Split-Path -Parent $PSScriptRoot
$root = Join-Path $repo 'Desktop Schematics'
$ErrorActionPreference = 'Stop'
$script:fail = 0
function Check([bool]$ok, [string]$name) {
  if ($ok) { Write-Output ('PASS ' + $name) }
  else { Write-Output ('FAIL ' + $name); $script:fail++ }
}
function ReadText([string]$p) { return [System.IO.File]::ReadAllText($p, [System.Text.Encoding]::UTF8) }
function U([int[]]$codes) {
  $sb = New-Object System.Text.StringBuilder
  foreach ($c in $codes) { [void]$sb.Append([char]$c) }
  return $sb.ToString()
}
function MethodBody([string]$text, [string]$sig) {
  $m = [regex]::Match($text, '\b' + $sig + '\([^)]*\)\s*\{([\s\S]*?)\n        \}')
  if ($m.Success) { return $m.Groups[1].Value }
  return ''
}

$src = ReadText (Join-Path $root 'MainWindow.Scheme.cs')
$ready = U @(0x0413,0x043E,0x0442,0x043E,0x0432,0x043E,0x002E)
$schemeStatus = U @(0x0421,0x0445,0x0435,0x043C,0x0430,0x0020,0x043E,0x0431,0x043D,0x043E,0x0432,0x043B,0x0435,0x043D,0x0430,0x0020,0x0028)

$tabs = MethodBody $src 'void MainTabs_SelectionChanged'
Check ($src.Contains('void MainTabs_SelectionChanged(object sender, SelectionChangedEventArgs e)')) 'status.handler'
Check ($tabs.Contains('e.OriginalSource != MainTabs')) 'status.tabGuard'
Check ($tabs.Contains('MainTabs.SelectedIndex != 1')) 'status.leaveBranch'

$leave = [regex]::Match($tabs, 'if \(MainTabs\.SelectedIndex != 1\)\s*\{([\s\S]*?)\n            \}')
$leaveBody = if ($leave.Success) { $leave.Groups[1].Value } else { '' }
Check ($leaveBody.Contains('suppressNextSchemeAutoRefresh = false')) 'status.leaveSuppress'
Check (($leaveBody.Contains('SetStatus("' + $ready + '")')) -or ($leaveBody.Contains('SetStatus(Loc.T("' + $ready + '"))'))) 'status.leaveReset'
Check ($leaveBody.Contains('return;')) 'status.leaveReturn'

$refresh = MethodBody $src 'void BtnRefreshScheme_Click'
Check (($refresh.Contains('SetStatus("' + $schemeStatus + '"')) -or ($refresh.Contains('SetStatus(Loc.T("' + $schemeStatus + '")'))) 'status.schemeMessageKept'

Write-Output ('STATUS_RESET_FAIL=' + $script:fail)
exit $script:fail
