# RED/GREEN harness: saved display values are marked in the scheme picker list.
# Pure ASCII; Russian strings are assembled by U() when needed.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0
$settings = try { Src 'Settings.cs' } catch { '' }
$common = try { Src 'Themes/Common.xaml' } catch { '' }
$xaml = try { Src 'MainWindow.xaml' } catch { '' }
$code = try { Src 'MainWindow.Scheme.cs' } catch { '' }

Check ($settings -match 'public\s+bool\s+HasBrightness\s*\{\s*get;\s*private\s+set;\s*\}') 'marks.hasBrightnessProperty'
Check ($settings -match 'public\s+bool\s+HasDimming\s*\{\s*get;\s*private\s+set;\s*\}') 'marks.hasDimmingProperty'
Check ($settings -match 'public\s+MarkedName\(NameKind kind, string name, bool hasBrightness, bool hasDimming\)') 'marks.fourArgConstructor'
Check ($settings -match 'public\s+MarkedName\(NameKind kind, string name\)') 'marks.twoArgConstructorKept'
Check ($settings -match 'static\s+MarkedName\s+SchemeName\(string name, bool hasBrightness, bool hasDimming\)') 'marks.schemeNameOverload'

$eqStart = $settings.IndexOf('public override bool Equals')
$eqEnd = $settings.IndexOf('public static class NameMarks', $eqStart)
$eq = if ($eqStart -ge 0 -and $eqEnd -gt $eqStart) { $settings.Substring($eqStart, $eqEnd - $eqStart) } else { '' }
Check ($eq -notmatch 'HasBrightness|HasDimming') 'marks.equalityIgnoresNewFields'
Check ($eq -match 'other\.Kind == Kind') 'marks.equalityByKind'
Check ($eq -match 'string\.Equals\(other\.Name, Name') 'marks.equalityByName'

Check ($code -match 'NameMarks\.SchemeName\(sc\.name, sc\.HasBrightnessData, sc\.HasDimmingData\)') 'marks.refreshUsesData'

Check ($common -match 'PathGeometry x:Key="SunMarkGeometry"') 'marks.sunGeometry'
Check ($common -match 'PathGeometry x:Key="MoonMarkGeometry"') 'marks.moonGeometry'

$pickerStart = $xaml.IndexOf('x:Name="SchemePicker"')
$pickerEnd = $xaml.IndexOf('</ComboBox>', $pickerStart)
$picker = if ($pickerStart -ge 0 -and $pickerEnd -gt $pickerStart) { $xaml.Substring($pickerStart, $pickerEnd - $pickerStart) } else { '' }
Check ($picker -match 'Data="\{StaticResource SunMarkGeometry\}"') 'marks.sunPath'
Check ($picker -match 'Data="\{StaticResource MoonMarkGeometry\}"') 'marks.moonPath'
Check ($picker -match 'Visibility="\{Binding HasBrightness') 'marks.sunVisibility'
Check ($picker -match 'Visibility="\{Binding HasDimming') 'marks.moonVisibility'
Check ($picker -match 'Source=\{x:Static local:AppUiSettings\.Marks\}') 'marks.respectMarksSetting'
Check ($picker -match 'DisplaySunGlyph') 'marks.sunBrush'
Check ($picker -match 'DisplayMoonGlyph') 'marks.moonBrush'
Check ($picker -match 'Width="12"[\s\S]{0,160}Height="12"') 'marks.iconSize'

Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
