$repo = Split-Path -Parent $PSScriptRoot
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$fail = 0

$wf = Join-Path $repo '.github\workflows\verify.yml'
Check (Test-Path -LiteralPath $wf -PathType Leaf) 'ci.workflowExists'
if (Test-Path -LiteralPath $wf -PathType Leaf) {
  $text = ReadText $wf
  Check (-not $text.Contains('microsoft/setup-msbuild')) 'ci.noSetupMsbuild'
  Check ($text.Contains('build\set_version.ps1')) 'ci.syncVersionStep'
  Check ($text.Contains('tests\run_verify_ci.ps1')) 'ci.portableAggregatorStep'
}

$ci = Join-Path $PSScriptRoot 'run_verify_ci.ps1'
Check (Test-Path -LiteralPath $ci -PathType Leaf) 'ci.scriptExists'
if (Test-Path -LiteralPath $ci -PathType Leaf) {
  $ciText = ReadText $ci
  $bytes = [System.IO.File]::ReadAllBytes($ci)
  $nonAscii = @($bytes | Where-Object { $_ -gt 127 })
  Check ($nonAscii.Count -eq 0) 'ci.scriptAscii'
  Check ($ciText.Contains('run_verify_all.ps1')) 'ci.usesAggregatorList'
  foreach ($h in @(
      'verify_no_user_data_in_git.ps1',
      'verify_installer.ps1',
      'verify_build_artifacts.ps1',
      'verify_presets_unchanged.ps1',
      'verify_graph_extractor.ps1',
      'verify_userdata_folder.ps1'
    )) {
    Check ($ciText.Contains($h)) ('ci.skips.' + $h)
  }
}

Finalize
