# RED/GREEN harness: closed log frame and aligned settings footer.
# Pure ASCII; Russian strings are assembled by U() when needed.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0

$xaml = try { Src 'MainWindow.xaml' } catch { '' }

$footerStart = $xaml.IndexOf('<DockPanel Grid.Row="1"')
$footerEnd = if ($footerStart -ge 0) { $xaml.IndexOf('</DockPanel>', $footerStart) } else { -1 }
$footer = ''
if ($footerStart -ge 0 -and $footerEnd -gt $footerStart) {
  $footer = $xaml.Substring($footerStart, $footerEnd - $footerStart + 12)
}

Check ($xaml -match '<Grid Margin="0,10,0,0" Height="120">') 'frame.logHeightCompact'
Check (-not ($xaml -match 'Height="360"')) 'frame.noTallLog'
Check ($xaml -match 'x:Name="SettingsScroll"') 'frame.scrollNamed'
Check ($xaml -match 'x:Name="LogBox"') 'frame.logBoxKept'
Check ($footer -match 'Value="16,6,16,10"') 'frame.footerBaseMargin'
Check ($footer -match 'Value="16,6,20\.5,10"') 'frame.footerScrollbarMargin'
Check ($footer -match 'ComputedVerticalScrollBarVisibility' -and $footer -match 'Value="Visible"') 'frame.scrollbarTrigger'

Finalize
