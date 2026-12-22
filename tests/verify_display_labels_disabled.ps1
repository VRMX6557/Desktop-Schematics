# RED/GREEN harness: display labels and info icons dim with their sliders.
# Pure ASCII; Russian strings are assembled by U() when needed.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0
$root = Split-Path -Parent $PSScriptRoot
$src = Src 'MainWindow.Scheme.cs'
$dark = ReadText (Join-Path $root 'Desktop Schematics\Themes\Dark.xaml')

$i = $src.IndexOf('StackPanel BuildDisplayControl(')
$j = if ($i -ge 0) { $src.IndexOf('List<MonitorInfo> CaptureAllMonitors()', $i) } else { -1 }
$body = if ($i -ge 0 -and $j -gt $i) { $src.Substring($i, $j - $i) } else { '' }

Check ($body.Length -gt 0) 'labels.methodFound'
Check ($body -notmatch '0x6F') 'labels.hardcodedGrayRemoved'
Check (([regex]::Matches($body, 'enabled\s*&&\s*localOn')).Count -ge 2) 'labels.enabledAndLocalOnUsed'
Check ($body -match 'FindResource\("Fg"\)') 'labels.fgBrushUsed'
Check ($body -match 'FindResource\("FgDim"\)') 'labels.fgDimBrushUsed'
$labelColors = [regex]::Matches($body, '(?s)Foreground\s*=\s*[^;]*\benabled\s*&&\s*localOn')
Check ($labelColors.Count -ge 2) 'labels.bothForegroundAssignmentsUseRule'
Check ($body -match 'label\.Click\s*\+=\s*delegate') 'labels.clickHandlerKept'
Check ($body -match 'box\.IsEnabled\s*=\s*localOn') 'labels.valueBoxFollowsToggle'
Check ($body -match 'slider\.IsEnabled\s*=\s*localOn') 'labels.sliderFollowsToggle'

Check ($dark -match 'x:Key="Fg"\s+Color="#FFE1E1E1"') 'labels.darkFgColor'
Check ($dark -match 'x:Key="FgDim"\s+Color="#FF9A9A9A"') 'labels.darkFgDimColor'

$xaml = Src 'MainWindow.xaml'
$i = $xaml.IndexOf('<Style x:Key="SchemeValueToggle"')
$j = if ($i -ge 0) { $xaml.IndexOf('</Style>', $i) } else { -1 }
$style = if ($i -ge 0 -and $j -gt $i) { $xaml.Substring($i, $j - $i) } else { '' }
Check ($style.Length -gt 0) 'labels.toggleStyleFound'
Check (-not ($style -match 'IsMouseOver|IsKeyboardFocused')) 'labels.noUnconditionalAccentTrigger'

Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
