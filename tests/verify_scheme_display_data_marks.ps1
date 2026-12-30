# RED/GREEN harness: scheme icon encodes saved display values; picker has no fixed width.
# Pure ASCII; Russian strings are assembled by U() when needed.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0
$settings = try { Src 'Settings.cs' } catch { '' }
$common = try { Src 'Themes/Common.xaml' } catch { '' }
$xaml = try { Src 'MainWindow.xaml' } catch { '' }
$code = try { Src 'MainWindow.Scheme.cs' } catch { '' }
$converter = try { Src 'SchemeIconBrushConverter.cs' } catch { '' }
$dark = try { Src 'Themes/Dark.xaml' } catch { '' }
$light = try { Src 'Themes/Light.xaml' } catch { '' }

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

$pickerStart = $xaml.IndexOf('x:Name="SchemePicker"')
$pickerEnd = $xaml.IndexOf('</ComboBox>', $pickerStart)
$picker = if ($pickerStart -ge 0 -and $pickerEnd -gt $pickerStart) { $xaml.Substring($pickerStart, $pickerEnd - $pickerStart) } else { '' }

Check ($converter -match 'class\s+SchemeIconBrushConverter\s*:\s*IValueConverter') 'colors.converterClass'
Check ($converter -match '\.HasBrightness') 'colors.hasBrightnessRead'
Check ($converter -match '\.HasDimming') 'colors.hasDimmingRead'
Check ($converter -match 'NameKind\.None') 'colors.noneIsBase'
Check ($converter -match 'ApplyIconGlyph') 'colors.noneIsBaseBrush'
Check ($converter -match 'if\s*\([^\)]*HasBrightness[^\)]*\)' -and $converter -match 'if\s*\([^\)]*HasDimming[^\)]*\)') 'colors.singleFlagBranches'
Check ($converter -match 'LinearGradientBrush' -and $converter -match '0\.5') 'colors.twoToneHardStop'
Check ($converter -match 'StartPoint' -and $converter -match 'EndPoint') 'colors.twoToneDirection'
Check ($converter -match 'SchemeDataSunBrush' -and $converter -match 'SchemeDataMoonBrush') 'colors.converterUsesThemeBrushes'
Check ($picker -notmatch 'SunMarkGeometry|MoonMarkGeometry') 'colors.separateSunMoonGlyphsRemoved'
Check ($picker -notmatch 'AppUiSettings\.Marks') 'colors.iconIgnoresMarksSetting'
Check ($picker -match 'Stroke="\{Binding Converter=\{StaticResource SchemeIconBrush\}\}"') 'colors.iconBrushBinding'
Check ($picker -match '<TextBlock[^>]*Text="\{Binding Text\}"') 'colors.schemeNameVisible'
Check ($dark -match 'SchemeDataSunBrush' -and $dark -match 'SchemeDataMoonBrush') 'colors.themeKeysDark'
Check ($light -match 'SchemeDataSunBrush' -and $light -match 'SchemeDataMoonBrush') 'colors.themeKeysLight'
Check ($light -match '#FF995F00' -and $light -match '#FF6A3FB0') 'colors.lightThemeBrushes'

Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
