# RED/GREEN harness: scheme picker width follows the longest scheme name.
# Pure ASCII; Russian strings are assembled by U() when needed.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0
$xaml = try { Src 'MainWindow.xaml' } catch { '' }
$code = try { Src 'MainWindow.Scheme.cs' } catch { '' }

$pickerStart = $xaml.IndexOf('x:Name="SchemePicker"')
$pickerEnd = $xaml.IndexOf('>', $pickerStart)
$picker = if ($pickerStart -ge 0 -and $pickerEnd -gt $pickerStart) { $xaml.Substring($pickerStart, $pickerEnd - $pickerStart) } else { '' }

Check ($picker -match 'MinWidth="130"') 'autofit.minWidth'
Check ($picker -match 'MaxWidth="360"') 'autofit.maxWidth'
Check ($picker -notmatch '\bWidth="130"') 'autofit.noFixedWidth'

Check ($code -match 'void\s+UpdateSchemePickerWidth\(\)') 'autofit.helper'
$start = $code.IndexOf('void RefreshSchemePicker()')
$end = $code.IndexOf('void SchemePicker_SelectionChanged', $start)
$refresh = if ($start -ge 0 -and $end -gt $start) { $code.Substring($start, $end - $start) } else { '' }
Check ($refresh -match 'UpdateSchemePickerWidth\(\);') 'autofit.call'
Check ($code -match 'new\s+FormattedText') 'autofit.formattedText'
Check ($code -match 'Math\.Max\(130') 'autofit.lowerClamp'
Check ($code -match 'Math\.Min\([^,]+,\s*360\)') 'autofit.upperClamp'

Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
