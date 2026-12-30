$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
# 2026-12-24: clip icon layer to physical monitors so DWM gap artifacts stay black. Pure ASCII.
$fail = 0

$cap = Src 'Services.Capture.cs'
$aggPath = Join-Path $PSScriptRoot 'run_verify_all.ps1'
$agg = if (Test-Path -LiteralPath $aggPath) { (Get-Content -LiteralPath $aggPath -Raw -Encoding UTF8) } else { '' }

Check ($cap.Contains('g.Clear(System.Drawing.Color.Transparent)')) 'shot.transparentBase'
Check ($cap.Contains('MakeBlackTransparent(icons)')) 'shot.makeTransparentKept'
Check ($cap.Contains('px[i] < 12')) 'shot.blackThresholdKept'
Check ($cap.Contains('using (var clip = new System.Drawing.Region(')) 'shot.clipRegion'
Check ($cap.Contains('new System.Drawing.Rectangle(mons[0].Left - minX, mons[0].Top - minY, mons[0].Width, mons[0].Height)')) 'shot.clipFirstMonitor'
Check ([regex]::IsMatch($cap, 'clip\.Union\(\s*new System\.Drawing\.Rectangle\(r\.Left - minX, r\.Top - minY, r\.Width, r\.Height\)\s*\)')) 'shot.clipUnionMonitors'
Check ([regex]::IsMatch($cap, 'g\.Clip = clip;[\s\S]{0,1400}?g\.DrawImage\(icons, 0, 0\);[\s\S]{0,80}?g\.ResetClip\(\);')) 'shot.clipAppliedToIcons'
Check ([regex]::IsMatch($cap, 'g\.Clip = clip;[\s\S]{0,200}?DrawWallpaper\(')) 'shot.clipAppliedToWallpaper'
Check ($agg.Contains("'verify_desktop_shot_gap_mask.ps1'")) 'agg.entry'
Check (-not ($cap -match '\$"')) 'csharp5.noInterpolation'
Check (-not ($cap.Contains('nameof('))) 'csharp5.noNameof'
Check (-not ($cap.Contains('?.'))) 'csharp5.noNullCond'
Check (-not ($cap.Contains('??='))) 'csharp5.noCoalesceAssign'
Check (-not ($cap.Contains('out var '))) 'csharp5.noOutVar'

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
Write-Output ('HARNESS_FAIL=' + $fail)
exit $(if ($fail -eq 0) { 0 } else { 1 })
