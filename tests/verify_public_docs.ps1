$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$script:fail = 0
function Check([bool]$ok, [string]$name) {
  if ($ok) { Write-Output ('PASS ' + $name) }
  else { Write-Output ('FAIL ' + $name); $script:fail++ }
}
# Assembled so this harness never matches its own pattern during a snapshot scan.
$bs = [string][char]92
$bb = $bs + $bs
$badPattern = 'C:' + $bb + 'Users' + $bb + '|%TEMP%' + $bb + 'opencode|sdd-' + 'new-' + 'triggers|\.graphify' + '_python'

$readme = Join-Path $repo 'README.md'
$license = Join-Path $repo 'LICENSE'
$gattr = Join-Path $repo '.gitattributes'
$gitTpl = Join-Path $repo 'build\public.gitignore.template'
$runbook = Join-Path $repo 'Tools\superpowers\PUBLISHING.md'
$agents = Join-Path $repo 'AGENTS.md'
$handoff = Join-Path $repo 'Tools\superpowers\HANDOFF.md'

Check (Test-Path -LiteralPath $readme) 'docs.readme.exists'
if (Test-Path -LiteralPath $readme) {
  $r = ReadText $readme
  Check ($r.Contains('.NET Framework 4.8')) 'docs.readme.stack'
  Check ($r.Contains('Win32') -and -not $r.Contains('MultiMonitorTool.exe') -and -not $r.Contains('DesktopOK.exe')) 'docs.readme.tools'
  Check ($r.Contains('run_verify_all.ps1')) 'docs.readme.verify'
  Check ($r.Contains('Releases')) 'docs.readme.releases'
  Check ($r.Contains('MIT')) 'docs.readme.license'
  Check (@([regex]::Matches($r, '(?m)^## ')).Count -ge 5) 'docs.readme.sections'
}

Check (Test-Path -LiteralPath $license) 'docs.license.exists'
if (Test-Path -LiteralPath $license) {
  $l = ReadText $license
  Check ($l.Contains('MIT License')) 'docs.license.mit'
  Check ($l.Contains('Copyright (c) 2026 Desktop Schematics contributors')) 'docs.license.holder'
}

Check (Test-Path -LiteralPath $gattr) 'docs.gitattributes.exists'
if (Test-Path -LiteralPath $gattr) {
  $g = ReadText $gattr
  Check ($g.Contains('* text=auto')) 'docs.gitattributes.auto'
  Check ($g.Contains('*.ps1 text eol=crlf')) 'docs.gitattributes.ps1'
}

Check (Test-Path -LiteralPath $gitTpl) 'docs.gitignoreTemplate.exists'
if (Test-Path -LiteralPath $gitTpl) {
  $t = ReadText $gitTpl
  foreach ($e in @('/userdata/', '/app.settings.json', '/installer/Output/*.exe', 'Tools/graphify-out/', 'refs/')) {
    Check ($t.Contains($e)) ('docs.gitignoreTemplate.' + $e)
  }
}

Check (Test-Path -LiteralPath $runbook) 'docs.runbook.exists'
if (Test-Path -LiteralPath $runbook) {
  $p = ReadText $runbook
  Check ($p.Contains('(CLOSED)') -and $p.Contains('(OPEN)')) 'docs.runbook.twoPaths'
  foreach ($e in @('gh repo create', 'publish_public.ps1', 'gh release create', 'run_verify_all.ps1', 'build\version.txt', 'userdata\', 'git push')) {
    Check ($p.Contains($e)) ('docs.runbook.' + $e)
  }
  Check (-not ($p -match $badPattern)) 'docs.runbook.noLocalPaths'
  Check ($p.Contains('-PublicUrl')) 'docs.runbook.publicUrl'
  Check (-not $p.Contains('git remote add public')) 'docs.runbook.noRemoteAdd'
}

Check ((ReadText $agents).Contains('PUBLISHING.md')) 'docs.agents.pointer'
Check ((ReadText $handoff).Contains('PUBLISHING.md')) 'docs.handoff.pointer'

$publicTexts = @($readme, $license, $gattr, $gitTpl)
foreach ($p in $publicTexts) {
  if (Test-Path -LiteralPath $p) {
    Check (-not ((ReadText $p) -match $badPattern)) ('docs.noLocalPath.' + (Split-Path -Leaf $p))
  }
}

Write-Output ('RESULT=' + $(if ($script:fail -eq 0) { 'PASS' } else { 'FAIL' }))
Write-Output ('FAIL=' + $script:fail)
Finalize
