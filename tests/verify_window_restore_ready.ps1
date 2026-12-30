$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
# Stage 123 RED/GREEN: wait for fully-opened window before moving. Pure ASCII.
$root = Join-Path $repo 'Desktop Schematics'
$fail = 0
function Check([bool]$ok, [string]$name) {
    if ($ok) { Write-Output ('PASS ' + $name) }
    else { Write-Output ('FAIL ' + $name); $script:fail++ }
}
function ReadText([string]$name) {
    $p = Join-Path $root $name
    if (Test-Path -LiteralPath $p) { return (Get-Content -LiteralPath $p -Raw -Encoding UTF8) }
    return ''
}

$svc = ReadText 'Services.Windows.cs'
$aggPath = Join-Path $repo 'tests\run_verify_all.ps1'
$agg = if (Test-Path -LiteralPath $aggPath) { (Get-Content -LiteralPath $aggPath -Raw -Encoding UTF8) } else { '' }

# restore contract preserved
Check ($svc.Contains('public static int Restore(WindowLayout layout)')) 'restore.signature'
Check ($svc.Contains('OpenAndMove')) 'restore.openAndMove'
Check ($svc.Contains('MoveOnly')) 'restore.moveOnlyKept'
Check ($svc.Contains('SetWindowPlacement')) 'restore.setPlacement'
Check ($svc.Contains('Thread.Sleep(200)')) 'restore.sleep200Kept'
# readiness constants
Check ($svc.Contains('ReadyTimeoutMs')) 'ready.timeoutConst'
Check ($svc.Contains('15000')) 'ready.timeout15s'
Check ($svc.Contains('ReadyPollMs')) 'ready.pollConst'
Check ($svc.Contains('ReadyStablePolls')) 'ready.stablePolls'
Check ($svc.Contains('SetPlacementRetries')) 'retry.setPlacementRetries'
Check ($svc.Contains('SetPlacementRetryMs')) 'retry.setPlacementRetryMs'
Check ($svc.Contains('150')) 'retry.ms150'
# readiness criteria: not just Proc
Check ($svc.Contains('info.Title') -or $svc.Contains('w.Title') -or $svc.Contains('.Title ==') -or $svc.Contains('string.Equals(info.Title')) 'ready.titleMatch'
Check ($svc.Contains('e.Title')) 'ready.entryTitle'
Check ($svc.Contains('IsNullOrWhiteSpace') -or $svc.Contains('IsNullOrEmpty')) 'ready.nonEmptyTitle'
Check ($svc.Contains('Width > 0') -or $svc.Contains('Width>0') -or $svc.Contains('w > 0') -or $svc.Contains('ht > 0') -or $svc.Contains('w.Width <= 0') -or $svc.Contains('Width <= 0')) 'ready.nonZeroSize'
Check ($svc.Contains('Height > 0') -or $svc.Contains('Height>0') -or $svc.Contains('ht > 0') -or $svc.Contains('w.Height <= 0') -or $svc.Contains('Height <= 0')) 'ready.nonZeroHeight'
Check ($svc.Contains('IsCloaked')) 'ready.notCloaked'
Check ($svc.Contains('IsWindowVisible')) 'ready.visible'
Check ($svc.Contains('splash') -or $svc.Contains('Splash')) 'ready.notSplash'
# stable rect
Check ($svc.Contains('rcNormalPosition') -or $svc.Contains('X ==') -or $svc.Contains('rect') -or $svc.Contains('Rect')) 'ready.rectStable'
Check ($svc.Contains('used.Contains') -or $svc.Contains('used')) 'ready.notUsed'
# fallback + logging
Check ($svc.Contains('fallback') -or $svc.Contains('Fallback') -or $svc.Contains('best')) 'ready.softFallback'
Check ($svc.Contains('Log.Write')) 'ready.log'
# move matching preserved
Check ($svc.Contains('string.Equals(info.Proc, e.Proc')) 'move.procMatch'
Check ($svc.Contains('string.Equals(info.Title, e.Title')) 'move.titleMatch'
Check ($svc.Contains('SW_SHOWMINIMIZED')) 'move.minimizedKept'
Check ($svc.Contains('SW_SHOWMAXIMIZED')) 'move.maximizedKept'
Check ($svc.Contains('layout.RememberMinimized')) 'move.rememberMinimized'
Check ($svc.Contains('e.Maximized')) 'move.eMaximized'
# format not changed
Check ($svc.Contains('public string SourcePath;')) 'format.sourcePath'
Check ($svc.Contains('public bool RememberMinimized;')) 'format.rememberMinimized'
Check ($svc.Contains('public string sourcePath { get; set; }')) 'format.dtoSourcePath'
Check ($svc.Contains('public bool? rememberMinimized { get; set; }')) 'format.dtoRememberMinimized'
Check ($svc.Contains('w.sourcePath ?? ""')) 'format.readSourcePath'
Check ($svc.Contains('w.SourcePath ?? ""')) 'format.writeSourcePath'
# C#5
Check (-not ($svc -match '\$"')) 'csharp5.noInterpolation'
Check (-not ($svc.Contains('nameof('))) 'csharp5.noNameof'
Check (-not ($svc.Contains('?.'))) 'csharp5.noNullCond'
Check (-not ($svc.Contains('??='))) 'csharp5.noCoalesceAssign'
Check (-not ($svc.Contains('out var '))) 'csharp5.noOutVar'

# ---- hang: async restore + lightweight enumeration ----
$mw = ReadText 'MainWindow.Windows.cs'
$app = ReadText 'App.xaml.cs'
Check ($svc.Contains('public static Task<int> RestoreAsync(WindowLayout layout)')) 'restore.asyncSignature'
Check ([regex]::IsMatch($svc, 'RestoreAsync\s*\(WindowLayout layout\)[\s\S]{0,300}?Task\.Run')) 'restore.asyncTaskRun'
Check ($svc.Contains('public static List<WindowInfo> Enumerate()') -and $svc.Contains('public static List<WindowInfo> Enumerate(bool includePaths, bool includeMonitor)')) 'enumerate.fullAndLightSignatures'
Check ($svc.Contains('Enumerate(false, false, true)')) 'enumerate.restoreLight'
Check (([regex]::Matches($svc, 'Enumerate\(false, false, true\)')).Count -ge 2) 'enumerate.waitLight'
Check ([regex]::IsMatch($svc, 'if\s*\(includePaths\)[\s\S]{0,300}?MainModule\.FileName')) 'enumerate.mainModuleOnlyWhenRequested'
Check ([regex]::IsMatch($svc, 'process path read error') -and [regex]::IsMatch($svc, 'if\s*\(includePaths\)[\s\S]{0,1200}?process path read error')) 'enumerate.pathErrorsOnlyWhenRequested'
Check ([regex]::IsMatch($svc, 'if\s*\(includeMonitor\)[\s\S]{0,120}?MonitorOf')) 'enumerate.monitorOnlyWhenRequested'
Check ($svc.Contains('!onOtherDesktop && !includeCloaked && IsCloaked(h)')) 'enumerate.cloakedRestoreOnly'
Check ($svc.Contains('return Enumerate(includePaths, includeMonitor, false);')) 'enumerate.defaultCloakedExcluded'
Check ($svc.Contains('public static List<WindowInfo> Enumerate(bool includePaths, bool includeMonitor, bool includeCloaked)')) 'enumerate.includeCloakedSignature'
Check ([regex]::IsMatch($mw, 'async void BtnWindowLoad_Click') -and $mw.Contains('await WindowLayoutStore.RestoreAsync(layout);')) 'restore.uiMainAsync'
Check (-not [regex]::IsMatch($mw, 'int moved = WindowLayoutStore\.Restore\(layout\);')) 'restore.uiMainNoSyncRestore'
Check ([regex]::IsMatch($app, 'async void ApplyWindowLayoutFromTray') -and $app.Contains('await WindowLayoutStore.RestoreAsync(layout);')) 'restore.uiTrayAsync'
Check (-not [regex]::IsMatch($app, 'ApplyWindowLayoutFromTray[\s\S]{0,900}?int moved = WindowLayoutStore\.Restore\(layout\);')) 'restore.uiTrayNoSyncRestore'
Check (-not $mw.Contains('.GetAwaiter().GetResult()') -and -not $app.Contains('.GetAwaiter().GetResult()')) 'restore.noSyncOverAsync'
Check (-not [regex]::IsMatch($mw + $app, 'RestoreAsync\([^\n]*\)\.(Wait|Result)')) 'restore.noWaitResult'

# aggregator
Check ($agg.Contains("'verify_window_restore_ready.ps1'")) 'agg.entry'

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
Write-Output ('HARNESS_FAIL=' + $fail)
exit $(if ($fail -eq 0) { 0 } else { 1 })
