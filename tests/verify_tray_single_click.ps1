$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$script:fail = 0

$app = [System.IO.File]::ReadAllText((Join-Path $repo 'Desktop Schematics\App.xaml.cs'), [System.Text.Encoding]::UTF8)
$tray = [System.IO.File]::ReadAllText((Join-Path $repo 'Desktop Schematics\TrayMonitors.cs'), [System.Text.Encoding]::UTF8)

Check ($app.Contains('private ContextMenuStrip trayBrightnessMenu;')) 'tray.brightnessField'
Check ($app.Contains('tray.Click += delegate(object sender, EventArgs e)')) 'tray.clickHandler'
Check ($app.Contains('e.Button != System.Windows.Forms.MouseButtons.Left') -or
       $app.Contains('e.Button != MouseButtons.Left')) 'tray.leftButtonOnly'
Check ($app.Contains('TrayMonitorMenu.FillItems(')) 'tray.buildBrightnessMenu'
Check (-not ($app.IndexOf('tray.Click += delegate') -lt $app.IndexOf('TrayMonitorMenu.Build(') -and
             $app.IndexOf('TrayMonitorMenu.Build(') -lt $app.IndexOf('trayBrightnessMenu.Show('))) 'tray.noNestedSubmenu'
Check ($app.Contains('CloseTrayBrightness()')) 'tray.closeMethod'
Check ($tray.Contains('public static ToolStripMenuItem Build(ContextMenuStrip menu, bool light, Action<string> log)')) 'tray.monitorMenuApi'
Check ($app.Contains('tray.DoubleClick += delegate { ShowMain(); };')) 'tray.doubleClickKept'
$showIdx = $app.IndexOf('public void ShowMain()')
$showBody = $app.Substring($showIdx, [Math]::Min(600, $app.Length - $showIdx))
Check ($showBody.Contains('CloseTrayBrightness()')) 'tray.closeOnShowMain'
$disposeIdx = $app.IndexOf('void DisposeTray()')
$disposeBody = $app.Substring($disposeIdx, [Math]::Min(900, $app.Length - $disposeIdx))
Check ($disposeBody.Contains('CloseTrayBrightness()')) 'tray.closeOnDispose'

Write-Output ('HARNESS_FAIL=' + $script:fail)
Finalize
