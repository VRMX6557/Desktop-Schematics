$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
# 2026-12-24: verify icon positions and bounded retry on layout restore. Pure ASCII.
$fail = 0

$ic = Src 'DesktopIcons.cs'
$aggPath = Join-Path $PSScriptRoot 'run_verify_all.ps1'
$agg = if (Test-Path -LiteralPath $aggPath) { (Get-Content -LiteralPath $aggPath -Raw -Encoding UTF8) } else { '' }

Check ($ic.Contains('const int RestorePasses = 3;')) 'restore.passes'
Check ($ic.Contains('const int RestoreSettleMs = 200;')) 'restore.settle'
Check ($ic.Contains('for (int pass = 0; pass < RestorePasses; pass++)')) 'restore.loop'
Check ([regex]::IsMatch($ic, 'public static bool RestoreIcons\([\s\S]{0,1800}?for \(int pass = 0; pass < RestorePasses; pass\+\+\)[\s\S]{0,900}?CaptureIcons\(\)')) 'restore.recapture'
Check ($ic.Contains('static bool ApplyPositions(IntPtr list, List<DokEntry> current, Dictionary<string, DokEntry> wanted, out int applied)')) 'restore.applyHelper'
Check ($ic.Contains('static bool PositionsMatch(List<DokEntry> actual, Dictionary<string, DokEntry> wanted)')) 'restore.verifyHelper'
Check ([regex]::IsMatch($ic, 'PositionsMatch\(CaptureIcons\(\), wanted\)')) 'restore.verifyAfterSettle'
Check ($ic.Contains('LVM_SETITEMPOSITION')) 'restore.setMessageKept'
Check ($ic.Contains('set icon pos rejected')) 'restore.rejectLogKept'
Check ($ic.Contains('restore icon positions applied=')) 'restore.summaryLogKept'
Check ([regex]::IsMatch($ic, 'SHChangeNotify\(SHCNE_ASSOCCHANGED, SHCNF_FLUSH, IntPtr\.Zero, IntPtr\.Zero\);[\s\S]{0,200}?RestoreIcons\(entries\)')) 'load.assocBeforeRestore'
Check ([regex]::IsMatch($ic, 'RestoreIcons\(entries\);[\s\S]{0,200}?SHChangeNotify\(SHCNE_UPDATEITEM, SHCNF_FLUSH, IntPtr\.Zero, IntPtr\.Zero\)')) 'load.updateAfterRestore'
Check ($agg.Contains("'verify_icon_layout_restore_retry.ps1'")) 'agg.entry'
Check (-not ($ic -match '\$"')) 'csharp5.noInterpolation'
Check (-not ($ic.Contains('nameof('))) 'csharp5.noNameof'
Check (-not ($ic.Contains('?.'))) 'csharp5.noNullCond'
Check (-not ($ic.Contains('??='))) 'csharp5.noCoalesceAssign'
Check (-not ($ic.Contains('out var '))) 'csharp5.noOutVar'

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
Write-Output ('HARNESS_FAIL=' + $fail)
exit $(if ($fail -eq 0) { 0 } else { 1 })
