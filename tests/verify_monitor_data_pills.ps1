# RED/GREEN harness: brightness/dimming pills on monitor rectangles.
# Pure ASCII .ps1; Russian strings are assembled by U() when needed.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0

$helper = try { Src 'MonitorDataPills.cs' } catch { '' }
$cfg = try { Src 'Services.Store.cs' } catch { '' }
$layout = try { Src 'SchemeLayout.cs' } catch { '' }
$preview = try { Src 'PreviewHelper.cs' } catch { '' }
$scheme = try { Src 'MainWindow.Scheme.cs' } catch { '' }

Check ($helper -match 'class MonitorDataPills') 'helper.class'
Check ($helper -match 'static StackPanel Build') 'helper.build'
Check (-not ($helper -match '0x2600|0x263D|glyph')) 'helper.noGlyph'
Check ($helper -match 'SchemeDataSunBrush') 'helper.sunBrush'
Check ($helper -match 'SchemeDataMoonBrush') 'helper.moonBrush'
Check ($helper -match 'FgDimStrong') 'helper.neutralBrush'
Check ($helper -match 'Text = textValue') 'helper.valueOnly'
Check ($helper -match 'Width = 22') 'helper.fixedWidth'
Check ($helper -match 'Height = 14') 'helper.fixedHeight'
Check ($helper -match 'HorizontalAlignment = HorizontalAlignment.Center') 'helper.centerText'
Check ($helper -match 'VerticalAlignment = VerticalAlignment.Center') 'helper.centerVertical'
Check ($helper -match 'Padding = new Thickness\(0\)') 'helper.noPadding'
Check ($helper -match 'HasBrightness') 'helper.brightness'
Check ($helper -match 'HasDimming') 'helper.dimming'
Check ($helper -match 'VerticalAlignment\.Top') 'helper.topRight'
Check ($cfg -match 'int\? Brightness') 'model.cfgBrightness'
Check ($cfg -match 'int\? Dimming') 'model.cfgDimming'
Check ($layout -match 'cm\.Brightness\s*=\s*mr\.brightness') 'layout.brightness'
Check ($layout -match 'cm\.Dimming\s*=\s*mr\.dimming') 'layout.dimming'
Check ($preview -match 'MonitorDataPills\.Build') 'preview.pills'
Check ($scheme -match 'MonitorDataPills\.Build') 'scheme.pills'

$f = 0
if (Get-Variable -Name fail -Scope Script -ErrorAction SilentlyContinue) { $f = [int]$script:fail }
'HARNESS_FAIL=' + $f
if ($f -gt 0) {
  exit 1
}
exit 0
