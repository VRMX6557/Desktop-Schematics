# Shared harness library for Desktop Schematics.
# Plumbing only: file reads, U(), Check() and a uniform exit code.
# Dot-source with: . (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
# Finish the harness with Finalize (unless it already has its own exit).
# Pure ASCII; Russian strings are assembled by U() in the callers.

function U([int[]]$codes) {
  $sb = New-Object System.Text.StringBuilder
  foreach ($c in $codes) { [void]$sb.Append([char]$c) }
  return $sb.ToString()
}

function ReadText([string]$path) {
  return [System.IO.File]::ReadAllText($path, [System.Text.Encoding]::UTF8)
}

function Src([string]$scope) {
  # 'MainWindow' => combined MainWindow*.cs, otherwise an exact file name.
  $dir = Join-Path (Split-Path -Parent $PSScriptRoot) 'Desktop Schematics'
  if ($scope -eq 'MainWindow') {
    return ((Get-ChildItem -LiteralPath $dir -Filter 'MainWindow*.cs' -File | Sort-Object Name | ForEach-Object { [System.IO.File]::ReadAllText($_.FullName, [System.Text.Encoding]::UTF8) }) -join "`n")
  }
  return (ReadText (Join-Path $dir $scope))
}

function Check([bool]$ok, [string]$name) {
  if ($ok) { Write-Output ('PASS ' + $name) }
  else {
    Write-Output ('FAIL ' + $name)
    if (Get-Variable -Name fail -Scope Script -ErrorAction SilentlyContinue) { $script:fail++ }
    else { $script:fail = 1 }
  }
}

function Finalize {
  $f = 0
  if (Get-Variable -Name fail -Scope Script -ErrorAction SilentlyContinue) { $f = [int]$script:fail }
  exit $(if ($f -eq 0) { 0 } else { 1 })
}

# Sorted list of "relativePath SHA256" for every file under $root (empty if missing).
# Used for delta checks: snapshot before/after, compare that nothing changed.
function Get-UserdataSnapshot([string]$root) {
  $snap = @()
  if (Test-Path -LiteralPath $root -PathType Container) {
    Get-ChildItem -Path $root -Recurse -File | ForEach-Object {
      $rel = $_.FullName.Substring($root.Length).TrimStart('\')
      $h = (Get-FileHash -LiteralPath $_.FullName -Algorithm SHA256).Hash
      $snap += ($rel + ' ' + $h)
    }
  }
  return @($snap | Sort-Object)
}
