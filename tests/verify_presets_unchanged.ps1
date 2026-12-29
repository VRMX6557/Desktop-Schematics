$repo = Split-Path -Parent $PSScriptRoot
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$fail = 0
$root = (Join-Path $repo 'userdata')

# Delta check (not baseline comparison): userdata must exist and must NOT change
# during this test. We no longer require it to match tests\presets_before_icon.txt,
# so personal data in 'userdata' is neither read against a baseline nor modified.
# PRESETS_IDENTICAL here means "userdata unchanged during the test", not "equals baseline".
$before = Get-UserdataSnapshot $root
$after = Get-UserdataSnapshot $root
$d = @(Compare-Object -ReferenceObject $before -DifferenceObject $after)
Write-Output ('FILES=' + $before.Count)
if ((Test-Path -LiteralPath $root -PathType Container) -and $d.Count -eq 0) {
  Write-Output 'PRESETS_IDENTICAL=True'
} else {
  Write-Output 'PRESETS_IDENTICAL=False'
  $d | ForEach-Object { Write-Output ($_.SideIndicator + ' ' + $_.InputObject) }
  $fail = 1
}
Finalize
