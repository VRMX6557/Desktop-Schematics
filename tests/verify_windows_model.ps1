$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
# RED/GREEN harness: Task 32 / Task 1 - window layout model, store, name mark.
# Pure ASCII: every Russian literal is assembled from Unicode code points by U().
$root = (Join-Path $repo 'Desktop Schematics')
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
function U([int[]]$codes) {
    $sb = New-Object System.Text.StringBuilder
    foreach ($c in $codes) { [void]$sb.Append([char]$c) }
    return $sb.ToString()
}
function LocKey([string]$ru) { return '{ "' + $ru + '",' }

$win = ReadText 'Services.Windows.cs'
$settings = ReadText 'Settings.cs'
$csproj = ReadText 'MonitorPresets.csproj'

# --- new source file / store ---
Check (Test-Path -LiteralPath (Join-Path $root 'Services.Windows.cs')) 'model.file'
Check ($win.Contains('class WindowLayoutStore')) 'model.storeClass'
Check ($win.Contains('app.windows.json')) 'model.jsonName'
Check ($win.Contains('Path.Combine(Tools.PresetsDir, "windows_data", "windows")')) 'model.dir'
Check ($win.Contains('public static string Dir')) 'model.dirProperty'
Check ($win.Contains('public static string Path')) 'model.pathProperty'

# --- Win32 enumeration / restore ---
Check ($win.Contains('EnumWindows')) 'model.enumWindows'
Check ($win.Contains('IsWindowVisible')) 'model.isWindowVisible'
Check ($win.Contains('GetWindowText')) 'model.getWindowText'
Check ($win.Contains('GetClassName')) 'model.getClassName'
Check ($win.Contains('GetWindowThreadProcessId')) 'model.getPid'
Check ($win.Contains('GetWindowRect')) 'model.getRect'
Check ($win.Contains('GetWindowPlacement')) 'model.getPlacement'
Check ($win.Contains('SetWindowPlacement')) 'model.setPlacement'
Check ($win.Contains('ShowWindow')) 'model.showWindow'
Check ($win.Contains('MonitorFromWindow')) 'model.monitorFromWindow'

# --- model types ---
Check ($win.Contains('class WindowEntry')) 'model.entryClass'
Check ($win.Contains('class WindowLayout')) 'model.layoutClass'
Check ($win.Contains('class WindowInfo')) 'model.infoClass'
Check ($win.Contains('List<WindowEntry>')) 'model.entryList'
Check ($win.Contains('public string Proc')) 'model.entryProc'
Check ($win.Contains('public string Title')) 'model.entryTitle'
Check ($win.Contains('public string Monitor')) 'model.entryMonitor'
Check ($win.Contains('public int X')) 'model.entryX'
Check ($win.Contains('public int Y')) 'model.entryY'
Check ($win.Contains('public int Width')) 'model.entryWidth'
Check ($win.Contains('public int Height')) 'model.entryHeight'
Check ([regex]::IsMatch($win, 'public static int Restore\(')) 'model.restoreInt'
Check ([regex]::IsMatch($win, 'public static List<WindowInfo> Enumerate\(')) 'model.enumerate'
Check ($win.Contains('SW_SHOWMINIMIZED')) 'model.showMinimizedConst'
Check ($win.Contains('SW_SHOWMAXIMIZED')) 'model.showMaximizedConst'
Check ($win.Contains('public bool Maximized')) 'model.entryMaximized'
Check ([regex]::IsMatch($win, 'wp\.showCmd\s*==\s*SW_SHOWMINIMIZED')) 'model.minimizedDetection'
Check ([regex]::IsMatch($win, 'e\.Maximized\s*\?\s*SW_SHOWMAXIMIZED')) 'model.maximizedRestore'

# --- store API ---
foreach ($m in @('List()', 'Load(string', 'Save(WindowLayout', 'Rename(string', 'Delete(string', 'ShotPathOf(string', 'MetaPathOf(string', 'HasShot(string')) {
    Check ($win.Contains($m)) ('model.api.' + $m)
}

# --- name mark: U+25E7, UI only ---
Check ($settings.Contains('public const string Window = "\u25E7 "')) 'mark.char'
Check ((U @(0x25E7)).Length -eq 1) 'mark.codepoint'
Check ($settings.Contains('public static MarkedName WindowName(string name)')) 'mark.windowName'
Check ($settings.Contains('return new MarkedName(NameKind.Window, name);')) 'mark.usesWith'

# --- localization keys ---
$okna       = U @(0x041E,0x043A,0x043D,0x0430)
$selectAll  = U @(0x0412,0x044B,0x0431,0x0440,0x0430,0x0442,0x044C,0x0020,0x0432,0x0441,0x0435)
$saveCur    = U @(0x0421,0x043E,0x0445,0x0440,0x0430,0x043D,0x0438,0x0442,0x044C,0x0020,0x0442,0x0435,0x043A,0x0443,0x0449,0x0438,0x0435)
$choose     = U @(0x0412,0x044B,0x0431,0x0440,0x0430,0x0442,0x044C,0x0020,0x043E,0x043A,0x043D,0x0430)
$moved      = U @(0x041F,0x0435,0x0440,0x0435,0x043C,0x0435,0x0449,0x0435,0x043D,0x043E)
$layoutWin  = U @(0x0420,0x0430,0x0441,0x043A,0x043B,0x0430,0x0434,0x043A,0x0430,0x0020,0x043E,0x043A,0x043E,0x043D)
$noShot     = U @(0x0421,0x043D,0x0438,0x043C,0x043E,0x043A,0x0020,0x0440,0x0430,0x0441,0x043A,0x043B,0x0430,0x0434,0x043A,0x0438,0x0020,0x043D,0x0435,0x0020,0x043D,0x0430,0x0439,0x0434,0x0435,0x043D)
$locPairs = @(
    @($okna, 'loc.windows'),
    @($selectAll, 'loc.selectAll'),
    @($saveCur, 'loc.saveCurrent'),
    @($choose, 'loc.chooseWindows'),
    @($moved, 'loc.moved'),
    @($layoutWin, 'loc.windowLayout'),
    @($noShot, 'loc.noShot')
)
foreach ($p in $locPairs) { Check ($settings.Contains((LocKey $p[0]))) $p[1] }

# --- Task 33: mode, process launch, monitor labels ---
Check ($win.Contains('public string Path')) 'model.entryPath'
Check ($win.Contains('public string Mode')) 'model.layoutMode'
Check (([regex]::Matches($win, 'public string Path')).Count -ge 2) 'model.infoPath'
Check ($win.Contains('public string path { get; set; }')) 'model.dtoPath'
Check ($win.Contains('public string mode { get; set; }')) 'model.dtoMode'
Check ([regex]::IsMatch($win, 'd\.mode\s*[^;]{0,40}MoveOnly')) 'model.legacyModeDefault'
Check ($win.Contains('Process.Start(')) 'model.processStart'
Check ($win.Contains('OpenAndMove')) 'model.launchAndWait'
Check ($win.Contains('Thread.Sleep(200)')) 'model.waitWindow'
Check ($win.Contains('layout.Mode')) 'model.restoreUsesMode'
Check ($win.Contains('string.IsNullOrEmpty(path)')) 'model.launchMissingPath'
Check ($win.Contains('Tools.LoadNames()')) 'model.usesLoadNames'
Check ($win.Contains('MonitorService.GetMonitors()')) 'model.monitorsFromService'
Check ($win.Contains('ShortId')) 'model.monitorLabelShort'

# --- project registration ---
Check ($csproj.Contains('<Compile Include="Services.Windows.cs" />')) 'project.compile'

$pass = 0
foreach ($line in @($win, $settings, $csproj)) { if ($line) { $pass++ } }
Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }) + ' FAIL=' + $fail)
Finalize
