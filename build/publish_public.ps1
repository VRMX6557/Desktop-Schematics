# Prepares a clean public snapshot of Desktop Schematics and, on demand,
# publishes it to a separate public repository. ASCII only.
# The tag is always derived from build\version.txt; no version is hardcoded.
param(
  [string]$Remote = 'public',
  [string]$Branch = 'main',
  [string]$Staging = (Join-Path $env:TEMP 'desktop-schematics-public'),
  [string]$PublicUrl = '',
  [switch]$Push
)
$ErrorActionPreference = 'Continue'

$repo = Split-Path -Parent $PSScriptRoot
$bs = [string][char]92
$bb = $bs + $bs

# Read VERSION and SUFFIX without depending on the current release number.
$version = ''
$suffix = ''
$vtext = [System.IO.File]::ReadAllText((Join-Path $repo 'build\version.txt'), [System.Text.Encoding]::UTF8)
foreach ($line in ($vtext -split "`r?`n")) {
  if ($line.StartsWith('VERSION=')) { $version = $line.Substring('VERSION='.Length).Trim() }
  if ($line.StartsWith('SUFFIX=')) { $suffix = $line.Substring('SUFFIX='.Length).Trim() }
}
if ($version -eq '') { throw 'VERSION missing in build/version.txt' }
$tag = 'v' + $version + $suffix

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
Remove-Tree $Staging
[void][System.IO.Directory]::CreateDirectory($Staging)

function Copy-One([string]$from, [string]$rel) {
  if (-not (Test-Path -LiteralPath $from)) { throw ('Missing required file: ' + $rel) }
  $dst = Join-Path $Staging $rel
  $parent = Split-Path -Parent $dst
  if (-not (Test-Path -LiteralPath $parent)) { [void][System.IO.Directory]::CreateDirectory($parent) }
  [System.IO.File]::Copy($from, $dst, $true)
}

# --- Allowlist: only these files enter the public snapshot. ---
foreach ($n in @('README.md', 'LICENSE', 'CHANGELOG.md')) {
  Copy-One (Join-Path $repo $n) $n
}
# Public changelog keeps only the approved short notes for this release.
$pubNotes = Join-Path $repo 'build\public_notes.txt'
if (Test-Path -LiteralPath $pubNotes) {
  $clPath = Join-Path $Staging 'CHANGELOG.md'
  $cl = [System.IO.File]::ReadAllText($clPath, [System.Text.Encoding]::UTF8)
  $note = [System.IO.File]::ReadAllText($pubNotes, [System.Text.Encoding]::UTF8).Trim()
  $pat = '(?s)## ' + [regex]::Escape($version + $suffix) + '.*?(?=\r?\n## |\z)'
  $cl = [regex]::Replace($cl, $pat, $note + "`r`n`r`n", 1)
  [System.IO.File]::WriteAllText($clPath, $cl, (New-Object System.Text.UTF8Encoding($false)))
}
foreach ($n in @('build_installer.ps1', 'build_task12.ps1', 'set_version.ps1', 'version.txt', 'publish_public.ps1')) {
  Copy-One (Join-Path $repo ('build\' + $n)) ('build\' + $n)
}

$srcDir = Join-Path $repo 'Desktop Schematics'
Get-ChildItem -LiteralPath $srcDir -File | Where-Object {
  ($_.Extension -in @('.cs', '.xaml', '.csproj')) -or $_.Name -eq 'appicon.ico' -or $_.Name -eq 'appicon.png'
} | ForEach-Object { Copy-One $_.FullName ('Desktop Schematics\' + $_.Name) }
Get-ChildItem -LiteralPath (Join-Path $srcDir 'Themes') -File -Filter '*.xaml' | ForEach-Object {
  Copy-One $_.FullName ('Desktop Schematics\Themes\' + $_.Name)
}
$voskDir = Join-Path $srcDir 'Vosk'
if (Test-Path -LiteralPath $voskDir) {
  Get-ChildItem -LiteralPath $voskDir -File -Filter '*.cs' | ForEach-Object {
    Copy-One $_.FullName ('Desktop Schematics\Vosk\' + $_.Name)
  }
}

Copy-One (Join-Path $repo 'installer\DesktopSchematics.iss') 'installer\DesktopSchematics.iss'
Get-ChildItem -LiteralPath (Join-Path $repo 'installer\templates') -File | ForEach-Object {
  Copy-One $_.FullName ('installer\templates\' + $_.Name)
}

# Mobile app is still in development and is not part of the public snapshot;
# skip every harness that inspects Android sources so public CI stays clean.
$mobileHarnesses = @()
foreach ($t in (Get-ChildItem -LiteralPath (Join-Path $repo 'tests') -File -Filter '*.ps1')) {
  $body = [System.IO.File]::ReadAllText($t.FullName, [System.Text.Encoding]::UTF8)
  if ($body.Contains('android-phone-mvp') -or $t.Name -like '*mobile*') { $mobileHarnesses += $t.Name }
}
Get-ChildItem -LiteralPath (Join-Path $repo 'tests') -File -Filter '*.ps1' | Where-Object {
  $mobileHarnesses -notcontains $_.Name
} | ForEach-Object {
  Copy-One $_.FullName ('tests\' + $_.Name)
}
Copy-One (Join-Path $repo 'tests\UnitTests\Program.cs') 'tests\UnitTests\Program.cs'
Copy-One (Join-Path $repo 'tests\UnitTests\PresetLogic.Tests.csproj') 'tests\UnitTests\presetlogic.tests.csproj'
Copy-One (Join-Path $repo '.github\workflows\verify.yml') '.github\workflows\verify.yml'

# The snapshot has no private artifacts (userdata, exe, internal docs), so its
# CI must run only the portable harnesses. Filter the copied aggregator here.
$aggPath = Join-Path $Staging 'tests\run_verify_all.ps1'
$aggText = [System.IO.File]::ReadAllText($aggPath, [System.Text.Encoding]::UTF8)
foreach ($h in (@(
  'verify_no_user_data_in_git.ps1', 'verify_build_artifacts.ps1',
  'verify_backup_runtime.ps1', 'verify_csharp_unit.ps1',
  'verify_userdata_folder.ps1', 'verify_public_docs.ps1',
  'verify_public_publish.ps1', 'verify_installer.ps1',
  'verify_presets_unchanged.ps1'
) + $mobileHarnesses)) {
  $aggText = [regex]::Replace($aggText, '(?m)^[ \t]*''' + [regex]::Escape($h) + ''',?\r?\n', '')
}
[System.IO.File]::WriteAllText($aggPath, $aggText, [System.Text.Encoding]::UTF8)

# --- Leak guard: local paths must never reach the public repository. ---
# Patterns are assembled from fragments so this script cannot match itself.
$badPattern = 'C:' + $bb + 'Users' + $bb + '|%TEMP%' + $bb + 'opencode|sdd-' + 'new-' + 'triggers|\.graphify' + '_python'
$exts = @('.ps1', '.md', '.cs', '.xaml', '.csproj', '.json', '.yml', '.txt', '.iss', '.cfg', '.ini')
$scanFiles = @(Get-ChildItem -LiteralPath $Staging -Recurse -File -Force | Where-Object {
  $full = $_.FullName
  if ($full -like ('*' + $bs + '.git' + $bs + '*')) { return $false }
  $name = $_.Name
  return (($exts -contains $_.Extension.ToLowerInvariant()) -or $name -eq '.gitignore' -or $name -eq 'LICENSE')
})
foreach ($f in $scanFiles) {
  $content = [System.IO.File]::ReadAllText($f.FullName, [System.Text.Encoding]::UTF8)
  if ($content -match $badPattern) {
    throw ('Forbidden local path in public snapshot: ' + $f.FullName.Substring($Staging.Length + 1))
  }
}

$fileCount = @(Get-ChildItem -LiteralPath $Staging -Recurse -File -Force | Where-Object {
  -not $_.FullName.Contains($bs + '.git' + $bs)
}).Count

Push-Location $Staging
try {
  & git init 2>&1 | Out-Null
  if ($LASTEXITCODE -ne 0) { throw 'git init failed' }
  & git checkout -b $Branch 2>&1 | Out-Null
  if ($LASTEXITCODE -ne 0) { throw 'git checkout failed' }
  & git add -A 2>&1 | Out-Null
  if ($LASTEXITCODE -ne 0) { throw 'git add failed' }
  & git -c user.name='Desktop Schematics' -c user.email='release@example.invalid' commit -m ('Public release ' + $tag) 2>&1 | Out-Null
  if ($LASTEXITCODE -ne 0) { throw 'git commit failed' }
  & git tag $tag 2>&1 | Out-Null
  if ($LASTEXITCODE -ne 0) { throw 'git tag failed' }

  $pushState = 'PUSH=SKIPPED'
  if ($Push) {
    $remotes = @(& git remote 2>$null)
    if ($remotes -notcontains $Remote) {
      if ($PublicUrl -eq '') { throw 'PublicUrl is required when the remote is not configured' }
      & git remote add $Remote $PublicUrl 2>&1 | Out-Null
      if ($LASTEXITCODE -ne 0) { throw 'git remote add failed' }
    }
    # Each release is a fresh root commit: main is a movable pointer to the
    # current snapshot, while published tags are immutable.
    & git push --force -u $Remote $Branch 2>&1 | Out-Null
    if ($LASTEXITCODE -ne 0) { throw 'branch push failed' }
    & git push $Remote $tag 2>&1 | Out-Null
    if ($LASTEXITCODE -ne 0) { throw 'tag push failed' }
    $pushState = 'PUSH=PUSHED'
  }
} finally {
  Pop-Location
}

Write-Output ('STAGING=' + $Staging)
Write-Output ('TAG=' + $tag)
Write-Output ('FILES=' + $fileCount)
Write-Output $pushState
exit 0
