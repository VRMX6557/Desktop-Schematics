# RED/GREEN harness: item 8 localization (flow E).
# Pure ASCII; Russian strings are assembled by U() from Unicode code points.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0
$root = Split-Path -Parent $PSScriptRoot
$dir = Join-Path $root 'Desktop Schematics'

$src = ''
try { $src = ReadText (Join-Path $dir 'App.xaml.cs') } catch { }
$colors = ''
try { $colors = ReadText (Join-Path $dir 'TrayColors.cs') } catch { }

$labels = @((U(@(0x041E,0x0442,0x043A,0x0440,0x044B,0x0442,0x044C))), (U(@(0x041F,0x0440,0x043E,0x0444,0x0438,0x043B,0x0438))), (U(@(0x0421,0x0445,0x0435,0x043C,0x044B))), (U(@(0x0417,0x043D,0x0430,0x0447,0x043A,0x0438))), (U(@(0x041E,0x043A,0x043D,0x0430))), (U(@(0x0412,0x044B,0x0445,0x043E,0x0434))), (U(@(0x0422,0x0435,0x043C,0x0430))), (U(@(0x042F,0x0437,0x044B,0x043A))))
foreach ($k in $labels) {
  Check ($src.Contains('Loc.T("' + $k + '")')) ('tray.loc.' + $k.Length)
}
Check (-not [regex]::IsMatch($src, 'MakeItem\("' + (U(@(0x0422,0x0435,0x043C,0x0430))))) 'tray.noRawTheme'
Check (-not [regex]::IsMatch($src, 'MakeItem\("' + (U(@(0x042F,0x0437,0x044B,0x043A))))) 'tray.noRawLang'
foreach ($k in @((U(@(0x0044,0x0065,0x0073,0x006B,0x0074,0x006F,0x0070,0x004F,0x004B,0x0020,0x0069,0x0063,0x006F,0x006E,0x0073,0x003A,0x0020))), (U(@(0x0057,0x0069,0x006E,0x0064,0x006F,0x0077,0x0073,0x003A,0x0020))), (U(@(0x041E,0x0428,0x0418,0x0411,0x041A,0x0410,0x003A,0x0020))), (U(@(0x041F,0x0440,0x043E,0x0444,0x0438,0x043B,0x044C,0x0020,0x0028,0x0442,0x0440,0x0435,0x0439,0x0029,0x003A,0x0020))))) {
  Check ($src.Contains('Loc.T("' + $k + '")')) ('tray.locStatus.' + $k.Length)
  Check (-not (($src.Split([string[]]@('Loc.T("' + $k + '")'), [System.StringSplitOptions]::None) -join '').Contains('"' + $k + '"'))) ('tray.noRawStatus.' + $k.Length)
}
$plain = [regex]::Matches($src, '(?<!Themed)MessageBox\.Show\(')
Check ($plain.Count -eq 0) 'tray.noPlainMessageBox'
Check (([regex]::Matches($src, 'ThemedMessageBox\.Show\(')).Count -ge 3) 'tray.themedMessageBoxCount'

Check ($colors.Contains('OnRenderArrow(ToolStripArrowRenderEventArgs e)')) 'tray.arrow.override'
Check ($colors.Contains('e.ArrowColor = e.Item != null ? e.Item.ForeColor : System.Drawing.SystemColors.ControlText;')) 'tray.arrow.color'
Check ($colors.Contains('base.OnRenderArrow(e)')) 'tray.arrow.base'
Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
