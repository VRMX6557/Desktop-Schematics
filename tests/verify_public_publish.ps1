$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$script:fail = 0
function Check([bool]$ok, [string]$name) {
  if ($ok) { Write-Output ('PASS ' + $name) }
  else { Write-Output ('FAIL ' + $name); $script:fail++ }
}

# Fragments keep this harness from matching its own pattern in the snapshot.
$bs = [string][char]92
$bb = $bs + $bs
$badPattern = 'C:' + $bb + 'Users' + $bb + '|%TEMP%' + $bb + 'opencode|sdd-' + 'new-' + 'triggers|\.graphify' + '_python'
$pushToken = 'git ' + 'push'

$scriptPath = Join-Path $repo 'build\publish_public.ps1'
Check (Test-Path -LiteralPath $scriptPath) 'publish.script.exists'

$stage = Join-Path $env:TEMP ('ds-public-harness-' + [guid]::NewGuid().ToString('N'))
$out = @()
if (Test-Path -LiteralPath $scriptPath) {
  $out = @(& powershell.exe -NoProfile -ExecutionPolicy Bypass -File $scriptPath -Staging $stage 2>&1)
  $text = ($out | ForEach-Object { [string]$_ }) -join "`n"

  $vtext = ReadText (Join-Path $repo 'build\version.txt')
  $version = ''
  $suffix = ''
  foreach ($line in ($vtext -split "`r?`n")) {
    if ($line.StartsWith('VERSION=')) { $version = $line.Substring('VERSION='.Length).Trim() }
    if ($line.StartsWith('SUFFIX=')) { $suffix = $line.Substring('SUFFIX='.Length).Trim() }
  }
  $expectedTag = 'TAG=v' + $version + $suffix

  Check ($text.Contains($expectedTag)) ('publish.tag.' + $expectedTag)
  Check ($text.Contains('PUSH=SKIPPED')) 'publish.pushSkipped'
  Check ($text.Contains('STAGING=')) 'publish.stagingLine'
  Check ($text.Contains('FILES=')) 'publish.filesLine'

  $required = @(
    'README.md', 'LICENSE', 'CHANGELOG.md', '.gitattributes', '.gitignore',
    'build\build_task12.ps1', 'build\build_installer.ps1', 'build\set_version.ps1',
    'build\version.txt', 'build\publish_public.ps1',
    'Desktop Schematics\MainWindow.xaml.cs', 'Desktop Schematics\Themes\Dark.xaml',
    'installer\DesktopSchematics.iss', 'installer\templates\monitors.template.cfg',
    'tests\run_verify_all.ps1', 'tests\verify_public_docs.ps1',
    'tests\verify_public_publish.ps1', 'tests\UnitTests\Program.cs',
    'tests\UnitTests\presetlogic.tests.csproj', '.github\workflows\verify.yml'
  )
  foreach ($rel in $required) {
    Check (Test-Path -LiteralPath (Join-Path $stage $rel)) ('publish.has.' + $rel)
  }

  $forbidden = @(
    'AGENTS.md', 'docs', 'docs\superpowers\HANDOFF.md', 'docs\superpowers\PUBLISHING.md',
    'graphify-out', 'graphify-local', '.superpowers',
    'userdata', 'schemes', 'windows', 'presets', 'events', 'hotkeys',
    'app.settings.json', 'app.events.json', 'app.profiles.json', 'app.voice.json',
    'app.windows.json', 'presets.settings.json', 'icon2.png', 'monitors.cfg',
    'DesktopOK.ini', 'MultiMonitorTool.cfg', 'query',
    'Desktop Schematics.exe', 'MultiMonitorTool.exe', 'DesktopOK.exe',
    'Desktop Schematics\refs', 'installer\Output',
    'tests\UnitTests\bin', 'tests\UnitTests\obj', 'tests\presets_before_icon.txt',
    'build\deploy_restart.ps1', 'README_DesktopSchematics.txt'
  )
  foreach ($rel in $forbidden) {
    Check (-not (Test-Path -LiteralPath (Join-Path $stage $rel))) ('publish.absent.' + $rel)
  }

  $exts = @('.ps1', '.md', '.cs', '.xaml', '.csproj', '.json', '.yml', '.txt', '.iss', '.cfg', '.ini')
  $scanFiles = @(Get-ChildItem -LiteralPath $stage -Recurse -File -Force | Where-Object {
    $full = $_.FullName
    if ($full -like ('*' + $bs + '.git' + $bs + '*')) { return $false }
    $name = $_.Name
    return (($exts -contains $_.Extension.ToLowerInvariant()) -or $name -eq '.gitignore' -or $name -eq 'LICENSE')
  })
  $leaks = @()
  foreach ($f in $scanFiles) {
    $content = [System.IO.File]::ReadAllText($f.FullName, [System.Text.Encoding]::UTF8)
    if ($content -match $badPattern) { $leaks += $f.FullName.Substring($stage.Length + 1) }
  }
  Check ($leaks.Count -eq 0) 'publish.noLocalPaths'
  foreach ($leak in $leaks) { Write-Output ('  LEAK ' + $leak) }

  # Every C# source listed in the project must exist in the published snapshot.
  $proj = Join-Path $stage 'Desktop Schematics\MonitorPresets.csproj'
  $missingCompile = @()
  if (Test-Path -LiteralPath $proj) {
    $projText = [System.IO.File]::ReadAllText($proj, [System.Text.Encoding]::UTF8)
    foreach ($m in [regex]::Matches($projText, '<Compile Include="([^"]+)"')) {
      $rel = 'Desktop Schematics\' + $m.Groups[1].Value.Replace('/', $bs)
      if (-not (Test-Path -LiteralPath (Join-Path $stage $rel))) { $missingCompile += $rel }
    }
  } else {
    $missingCompile += 'Desktop Schematics\MonitorPresets.csproj'
  }
  Check ($missingCompile.Count -eq 0) 'publish.compileIncludesPresent'
  foreach ($rel in $missingCompile) { Write-Output ('  MISSING_SOURCE ' + $rel) }

  $srcLines = @(Get-Content -LiteralPath $scriptPath)
  $guard = -1
  for ($i = 0; $i -lt $srcLines.Count; $i++) {
    if ($srcLines[$i].Contains('if ($Push)')) { $guard = $i; break }
  }
  Check ($guard -ge 0) 'publish.pushGuardPresent'
  $early = @()
  for ($i = 0; $i -lt $srcLines.Count; $i++) {
    if ($srcLines[$i].Contains($pushToken) -and $guard -ge 0 -and $i -le $guard) { $early += ($i + 1) }
  }
  Check ($early.Count -eq 0) 'publish.noPushBeforeGuard'
  $forcedBranchPush = $false
  for ($i = $guard + 1; $i -lt $srcLines.Count; $i++) {
    if ($srcLines[$i].Contains($pushToken + ' --force')) { $forcedBranchPush = $true; break }
  }
  Check ($forcedBranchPush) 'publish.branchPushForced'

  # The snapshot's CI runs only harnesses that do not need private artifacts.
  $aggPath = Join-Path $stage 'tests\run_verify_all.ps1'
  $privateOnly = @(
    'verify_no_user_data_in_git.ps1', 'verify_build_artifacts.ps1',
    'verify_backup_runtime.ps1', 'verify_csharp_unit.ps1',
    'verify_userdata_folder.ps1', 'verify_public_docs.ps1',
    'verify_public_publish.ps1', 'verify_installer.ps1',
    'verify_presets_unchanged.ps1'
  )
  $portable = $true
  if (Test-Path -LiteralPath $aggPath) {
    $aggText = ReadText $aggPath
    foreach ($h in $privateOnly) { if ($aggText.Contains($h)) { $portable = $false } }
  } else {
    $portable = $false
  }
  Check ($portable) 'publish.publicAggregatorPortable'

  if (Test-Path -LiteralPath (Join-Path $stage '.git')) {
    $tags = @(& git -C $stage tag 2>&1)
    Check (($tags | ForEach-Object { [string]$_ }) -contains ('v' + $version + $suffix)) 'publish.tagCreated'
  } else {
    Check $false 'publish.tagCreated'
  }

  # The public snapshot has no private graph artifacts: its CI must stay green.
  $graphHarness = Join-Path $stage 'tests\verify_graph_extractor.ps1'
  if (Test-Path -LiteralPath $graphHarness) {
    $gOut = @(& powershell.exe -NoProfile -ExecutionPolicy Bypass -File $graphHarness 2>&1)
    $gText = ($gOut | ForEach-Object { [string]$_ }) -join "`n"
    Check ($gText.Contains('HARNESS_FAIL=0') -and -not ($gText -match '(?m)^FAIL ')) 'publish.publicGraphHarnessGreen'
  } else {
    Check $false 'publish.publicGraphHarnessGreen'
  }
}

# Git may briefly keep handles in the fresh snapshot; retry the cleanup.
function Remove-Tree([string]$p) {
  if (-not (Test-Path -LiteralPath $p)) { return }
  for ($attempt = 0; $attempt -lt 10; $attempt++) {
    try {
      foreach ($f in @(Get-ChildItem -LiteralPath $p -Recurse -File -Force)) {
        if ($f.IsReadOnly) { $f.IsReadOnly = $false }
      }
      [System.IO.Directory]::Delete($p, $true)
      return
    } catch {
      [System.Threading.Thread]::Sleep(200)
    }
  }
  throw ('Could not delete ' + $p)
}
Remove-Tree $stage

Write-Output ('RESULT=' + $(if ($script:fail -eq 0) { 'PASS' } else { 'FAIL' }))
Write-Output ('FAIL=' + $script:fail)
Finalize
