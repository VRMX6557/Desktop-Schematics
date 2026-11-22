$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$script:fail = 0
function Check([bool]$ok, [string]$name) {
  if ($ok) { Write-Output ("PASS " + $name) } else { Write-Output ("FAIL " + $name); $script:fail++ }
}
function ReadText([string]$p) { return [System.IO.File]::ReadAllText($p, [System.Text.Encoding]::UTF8) }
function MethodBody([string]$src, [string]$sig) {
  $m = [regex]::Match($src, '\b' + $sig + '\([^)]*\)\s*\{([\s\S]*?)\n        \}')
  if ($m.Success) { return $m.Groups[1].Value }
  return ''
}
$root = Join-Path $repo 'Desktop Schematics'
$xamlCs = ReadText (Join-Path $root 'MainWindow.xaml.cs')
$scheme = ReadText (Join-Path $root 'MainWindow.Scheme.cs')
$presets = ReadText (Join-Path $root 'MainWindow.Presets.cs')
$all = $xamlCs + $scheme + $presets

Check ($xamlCs.Contains('bool suppressNextSchemeAutoRefresh;')) 'suppression.field'
Check ($xamlCs.Contains('bool showingPresetScheme;')) 'persistent.field'
$tabBody = MethodBody $scheme 'MainTabs_SelectionChanged'
Check ($tabBody.Contains('if (showingPresetScheme)') -and $tabBody.Contains('RenderScheme();') -and $tabBody.Contains('BuildEditorPanel();')) 'persistent.skipAutoRefreshOnReturn'
Check (-not ($tabBody -match 'showingPresetScheme\s*=\s*false;')) 'persistent.keepOnLeaving'
Check ($tabBody.Contains('if (MainTabs.SelectedIndex != 2)') -and $tabBody.Contains('suppressNextSchemeAutoRefresh = false;')) 'suppression.clearOnLeaving'
Check ($tabBody.Contains('if (suppressNextSchemeAutoRefresh)') -and $tabBody.Contains('suppressNextSchemeAutoRefresh = false;')) 'suppression.oneShotConsumed'
$resetAt = $tabBody.IndexOf('suppressNextSchemeAutoRefresh = false;')
$returnAt = $tabBody.IndexOf('return;', $resetAt)
$refreshAt = $tabBody.IndexOf('BtnRefreshScheme_Click(this, null);')
Check ($resetAt -ge 0 -and $returnAt -gt $resetAt -and ($refreshAt -lt 0 -or $refreshAt -gt $returnAt)) 'suppression.noRefreshWhenConsumed'
$refreshBody = MethodBody $scheme 'BtnRefreshScheme_Click'
Check ($refreshBody.Contains('suppressNextSchemeAutoRefresh = false;')) 'suppression.manualRefreshClears'
Check ($refreshBody.Contains('showingPresetScheme = false;')) 'persistent.manualRefreshClears'
$openBody = MethodBody $presets 'OpenPresetScheme'
Check ($openBody.Contains('suppressNextSchemeAutoRefresh = true;')) 'suppression.setBeforeTabSwitch'
Check ($openBody.Contains('showingPresetScheme = true;')) 'persistent.setWhenLoadingPreset'
Check ($openBody.Contains('MainTabs.SelectedIndex = 2;')) 'suppression.tabSwitchKept'
Check (-not ($openBody -match 'suppressNextSchemeAutoRefresh\s*=\s*false;')) 'suppression.noImmediateReset'
Check (-not $all.Contains('DIAG ')) 'diagnostics.removed'

Write-Output ('SCHEME_PRESET_FAIL=' + $script:fail)
exit $script:fail
