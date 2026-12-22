$ErrorActionPreference = 'Continue'
# Portable aggregator for GitHub Actions. Uses the harness list from
# run_verify_all.ps1 but skips checks that need private, non-committed files:
# userdata, a locally built installer, the Graph stamp and local config files.
$fail = 0
$dir = $PSScriptRoot
$agg = Join-Path $dir 'run_verify_all.ps1'
$skip = @(
  'verify_no_user_data_in_git.ps1',
  'verify_installer.ps1',
  'verify_build_artifacts.ps1',
  'verify_presets_unchanged.ps1',
  'verify_graph_extractor.ps1',
  'verify_userdata_folder.ps1'
)
if (-not (Test-Path -LiteralPath $agg -PathType Leaf)) {
  Write-Output ('=== ' + $agg + ' MISSING')
  Write-Output 'HARNESS_FAIL=1'
  exit 1
}
foreach ($line in @(Get-Content -LiteralPath $agg)) {
  if ($line -match "^\s*'([^']+\.ps1)'\s*,?\s*$") {
    $h = $Matches[1]
    if ($skip -contains $h) { continue }
    $p = Join-Path $dir $h
    if (-not (Test-Path -LiteralPath $p -PathType Leaf)) {
      Write-Output ('=== ' + $h + ' MISSING')
      Write-Output 'EXIT=1'
      $fail++
      continue
    }
    Write-Output ('=== ' + $h)
    $out = & powershell.exe -NoProfile -ExecutionPolicy Bypass -File $p 2>&1
    $out | ForEach-Object { Write-Output $_ }
    $code = $LASTEXITCODE
    Write-Output ('EXIT=' + $code)
    if ($code -ne 0) { $fail++ }
  }
}
Write-Output ('HARNESS_FAIL=' + $fail)
exit $fail
