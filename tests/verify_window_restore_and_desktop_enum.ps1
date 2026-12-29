$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
# 2026-12-24: per-window restore + windows on other virtual desktops. Pure ASCII.
$fail = 0

$vds = Src 'VirtualDesktopService.cs'
$win = Src 'Services.Windows.cs'
$mwWin = Src 'MainWindow.Windows.cs'
$mwProf = Src 'MainWindow.Profiles.cs'
$app = Src 'App.xaml.cs'

# 1. Virtual desktop membership check
Check ($vds.Contains('public static bool IsOnAnotherVirtualDesktop(IntPtr hwnd)')) 'vd.method'
Check ($vds.Contains('vdm.IsWindowOnCurrentVirtualDesktop(')) 'vd.onCurrent'
Check ($vds.Contains('vdm.GetWindowDesktopId(')) 'vd.desktopId'
Check ($vds.Contains('id != Guid.Empty')) 'vd.nonEmptyGuid'
Check ($vds.Contains('virtual desktop check:')) 'vd.errorLog'

# 2. Picker enumeration keeps real other-desktop windows, default stays cloaked-excluded
Check ($win.Contains('EnumerateCore(bool includePaths, bool includeMonitor, bool includeCloaked, bool includeOtherDesktops)')) 'enum.core'
Check ($win.Contains('public static List<WindowInfo> EnumerateForPicker(bool includePaths, bool includeMonitor)')) 'enum.pickerSignature'
Check ($win.Contains('return EnumerateCore(includePaths, includeMonitor, false, true);')) 'enum.pickerCall'
Check ($win.Contains('return Enumerate(includePaths, includeMonitor, false);')) 'enum.defaultExcludesCloaked'
Check ($win.Contains('VirtualDesktopService.IsOnAnotherVirtualDesktop(h)')) 'enum.otherDesktopCheck'
Check ($win.Contains('!onOtherDesktop && !includeCloaked && IsCloaked(h)')) 'enum.cloakedCondition'
Check (([regex]::Matches($mwWin, 'EnumerateForPicker\(true, true\)')).Count -eq 2) 'enum.pickerCallersMain'
Check ($mwProf.Contains('EnumerateForPicker(false, false)')) 'enum.pickerCallerProfiles'

# 3. Per-window readiness with shared budget, no all-or-nothing wait
Check ($win.Contains('WaitForReadyWindow(WindowEntry e, HashSet<IntPtr> used, int timeoutMs, ref int waited)')) 'restore.perWindowWait'
Check (-not $win.Contains('WaitForReadyWindows(')) 'restore.noAllOrNothingWait'
Check ($win.Contains('ReadyTimeoutMs - waited')) 'restore.sharedBudget'
Check ($win.Contains('window ready fallback: timeout, moving best match')) 'restore.fallbackLog'
Check ($win.Contains('Thread.Sleep(200)')) 'restore.poll200Kept'
Check ($win.Contains('ReadyStablePolls')) 'restore.stablePollsKept'

# 4. Placement reapplied after desktop move
Check ($win.Contains('ApplyPlacement(IntPtr hwnd, WindowEntry e, WindowLayout layout)')) 'restore.placementHelper'
Check ([regex]::IsMatch($win, 'VirtualDesktopService\.MoveToDesktop\(found\.Hwnd, e\.Desktop\)[\s\S]{0,700}?ApplyPlacement\(')) 'restore.reapplyAfterMove'
Check ($win.Contains('VirtualDesktopService.MoveToDesktop(found.Hwnd, e.Desktop)')) 'restore.moveAfterPlace'
Check ($win.Contains('SetPlacementRetries')) 'restore.retriesKept'
Check ($win.Contains('string.Equals(info.Proc, e.Proc')) 'restore.procMatch'
Check ($win.Contains('string.Equals(info.Title, e.Title')) 'restore.titleMatch'

# 5. HotkeyStatus marshals to UI thread
Check ([regex]::IsMatch($app, 'public static void HotkeyStatus\(string message\)[\s\S]{0,600}?Dispatcher\.BeginInvoke')) 'status.dispatcher'

# 6. Data format & C# 5
Check ($win.Contains('public int Desktop;')) 'format.desktopKept'
Check ($win.Contains('public int desktop { get; set; }')) 'format.desktopDtoKept'
Check (-not ($win -match '\$"')) 'csharp5.noInterpolation'
Check (-not ($win.Contains('nameof('))) 'csharp5.noNameof'
Check (-not ($win.Contains('?.'))) 'csharp5.noNullCond'
Check (-not ($win.Contains('??='))) 'csharp5.noCoalesceAssign'
Check (-not ($win.Contains('out var '))) 'csharp5.noOutVar'
Check (-not ($vds.Contains('?.'))) 'csharp5.vdsNoNullCond'

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
Write-Output ('HARNESS_FAIL=' + $fail)
exit $(if ($fail -eq 0) { 0 } else { 1 })
