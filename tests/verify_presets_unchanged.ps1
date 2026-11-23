$repo = Split-Path -Parent $PSScriptRoot
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$fail = 0
$root = (Join-Path $repo 'userdata')
$baseline = (Join-Path $PSScriptRoot 'presets_before_icon.txt')
$now = @()
Get-ChildItem -Path $root -Recurse -File | ForEach-Object {
  $rel = $_.FullName.Substring($root.Length).TrimStart('\')
  $h = (Get-FileHash -LiteralPath $_.FullName -Algorithm SHA256).Hash
  $now += ($rel + ' ' + $h)
}
$now = @($now | Sort-Object)
$old = @(Get-Content -LiteralPath $baseline -Encoding UTF8 | Where-Object { $_.Trim().Length -gt 0 })
$d = @(Compare-Object -ReferenceObject $old -DifferenceObject $now)
Write-Output ('FILES=' + $now.Count)
if ($d.Count -eq 0) { Write-Output 'PRESETS_IDENTICAL=True' } else {
  Write-Output 'PRESETS_IDENTICAL=False'
  $d | ForEach-Object { Write-Output ($_.SideIndicator + ' ' + $_.InputObject) }
  $fail = 1
}
Finalize
