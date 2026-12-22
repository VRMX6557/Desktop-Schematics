# Empty-catch logging harness. ASCII only.
$ErrorActionPreference = 'Stop'
$fail = 0

function Check([bool]$ok, [string]$name) {
  if ($ok) { Write-Output ('PASS ' + $name) }
  else { Write-Output ('FAIL ' + $name); $script:fail++ }
}

$marker = 'intentional-logger-swallow'
$root = Split-Path -Parent $PSScriptRoot
$app = Join-Path $root 'Desktop Schematics'
$bad = @()
foreach ($f in (Get-ChildItem -LiteralPath $app -Filter '*.cs' -File)) {
  $text = [System.IO.File]::ReadAllText($f.FullName, [System.Text.Encoding]::UTF8)
  $lines = $text -split "`r?`n"
  for ($i = 0; $i -lt $lines.Length; $i++) {
    $line = $lines[$i]
    if ($line -notmatch 'catch\s*\{\s*\}') { continue }
    # The logger itself has two documented, deliberately silent catch blocks.
    if ($line.Contains($marker)) { continue }
    $bad += ($f.Name + ':' + ($i + 1) + ' ' + $line.Trim())
  }
}
foreach ($b in $bad) { Write-Output ('BAD ' + $b) }
Check ($bad.Count -eq 0) ('catch.noSilentExceptLogger (' + $bad.Count + ')')
$logger = [System.IO.File]::ReadAllText((Join-Path $app 'Services.cs'), [System.Text.Encoding]::UTF8)
Check (([regex]::Matches($logger, [regex]::Escape($marker))).Count -eq 2) 'catch.loggerHasTwoDocumented'

Write-Output ('HARNESS_FAIL=' + $fail)
exit $fail
