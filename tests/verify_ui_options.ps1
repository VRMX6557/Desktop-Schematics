$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference='Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$script:fail=0
function Check([bool]$ok,[string]$name) {
  if ($ok) { Write-Output ("PASS " + $name) } else { Write-Output ("FAIL " + $name); $script:fail++ }
}
function ReadText([string]$p) { return [System.IO.File]::ReadAllText($p, [System.Text.Encoding]::UTF8) }
function U([int[]]$codes) {
  $sb = New-Object System.Text.StringBuilder
  foreach ($c in $codes) { [void]$sb.Append([char]$c) }
  return $sb.ToString()
}
$root=(Join-Path $repo 'Desktop Schematics')
$xaml=ReadText (Join-Path $root 'MainWindow.xaml')
$mw=((Get-ChildItem -LiteralPath (Join-Path $repo 'Desktop Schematics') -Filter 'MainWindow*.cs' | Sort-Object Name | ForEach-Object { [System.IO.File]::ReadAllText($_.FullName, [System.Text.Encoding]::UTF8) }) -join "`n")
$app=ReadText (Join-Path $root 'App.xaml.cs')
$set=ReadText (Join-Path $root 'Settings.cs')
$sBg=(U @(0x0420,0x0430,0x0431,0x043E,0x0442,0x0430,0x0442,0x044C,0x20,0x0432,0x20,0x0444,0x043E,0x043D,0x0435))

# Standard window title bar
Check (-not $xaml.Contains('WindowStyle="None"')) 'title.noCustomStyle'
Check (-not $xaml.Contains('xmlns:shell')) 'title.noShellNs'
Check (-not $xaml.Contains('WindowChrome')) 'title.noWindowChrome'
Check (-not $xaml.Contains('x:Name="TitleBar"')) 'title.noCustomBar'
Check (-not $xaml.Contains('TitleVersionText')) 'title.noCustomVersion'
Check (-not $xaml.Contains('TitleMinButton')) 'title.noCustomMin'
Check (-not $xaml.Contains('TitleMaxButton')) 'title.noCustomMax'
Check (-not $xaml.Contains('TitleCloseButton')) 'title.noCustomClose'
Check ($xaml.Contains('x:Name="MainTabs" Grid.Row="0"')) 'title.tabsRow'
Check ($xaml.Contains('<Border Grid.Row="1" Background="{StaticResource PanelBg}"')) 'title.statusRow'
Check (-not $mw.Contains('TitleBar_MouseLeftButtonDown')) 'title.noDragHandler'
Check (-not $mw.Contains('TitleCloseButton_Click')) 'title.noCloseHandler'

# Background mode option
Check ($set.Contains('RunInBackground')) 'bg.property'
Check ($set.Contains('Get("background", "true")')) 'bg.defaultTrue'
Check ($xaml.Contains('Content="' + $sBg + '"')) 'bg.checkbox'
Check ($mw.Contains('baseBackground')) 'bg.baseField'
Check ($mw.Contains('selBackground')) 'bg.selField'
Check ($mw.Contains('SettingsBackground_Changed')) 'bg.changeHandler'
Check ($app.Contains('SetRunInBackground')) 'bg.appMethod'
Check ($app.Contains('OnMainWindowClose')) 'bg.shutdownMode'
Check ($app.Contains('tray.Visible = false')) 'bg.trayHidden'
Check ($app.Contains('EventManager.Dispose()')) 'bg.eventsStop'
Check ($app.Contains('HotkeyManager.Dispose()')) 'bg.hotkeysStop'

Write-Output ("RESULT=" + $(if ($script:fail -eq 0) { 'PASS' } else { 'FAIL' }))
Write-Output ("FAIL=" + $script:fail)
Finalize
