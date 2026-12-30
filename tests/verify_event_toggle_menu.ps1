$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'SilentlyContinue'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$root = (Join-Path $repo 'Desktop Schematics')
$xaml = Get-Content -LiteralPath (Join-Path $root 'MainWindow.xaml') -Raw -Encoding UTF8
$fail = 0
function Check($cond, $name) {
  if ($cond) { Write-Output ('PASS ' + $name) }
  else { Write-Output ('FAIL ' + $name); $script:fail++ }
}
$n = ([regex]::Matches($xaml, 'Click="EventEnabled_Click"')).Count
Check ($n -eq 1) 'toggle.menuRemoved'
Check ($n -eq 1) 'toggle.checkboxKept'
Write-Output ('MATCHES=' + $n)
Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
exit $fail
