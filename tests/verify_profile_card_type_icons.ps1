# RED/GREEN harness: type icons in profile category rows.
# Pure ASCII .ps1; Russian strings are assembled by U() when needed.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0

$code = try { Src 'MainWindow.Profiles.cs' } catch { '' }
$conv = try { Src 'SchemeIconBrushConverter.cs' } catch { '' }
$xaml = try { Src 'MainWindow.xaml' } catch { '' }

$cardStart = $xaml.IndexOf('x:Name="ProfileCard"')
$cardEnd = if ($cardStart -ge 0) { $xaml.IndexOf('</DataTemplate>', $cardStart) } else { -1 }
$card = if ($cardStart -ge 0 -and $cardEnd -gt $cardStart) { $xaml.Substring($cardStart, $cardEnd - $cardStart) } else { '' }

Check ($code -match 'class ProfileCategoryItem') 'model.categoryClass'
Check ($code -match 'MarkedName Name') 'model.nameProp'
Check ($code -match 'NameKind Kind') 'model.kindProp'
Check ($code -match 'Brush Brush') 'model.brushProp'
Check ($code -match 'double IconWidth') 'model.widthProp'
Check ($code -match 'double Opacity') 'model.opacityProp'
Check ($code -match 'List<ProfileCategoryItem> Categories') 'model.categoriesProp'
Check ([regex]::Matches($code, 'new ProfileCategoryItem').Count -ge 3) 'model.threeCategories'
Check ($code -match 'ProfileStore\.SchemeOf\(') 'model.schemeName'
Check ($code -match 'ProfileStore\.IconsOf\(') 'model.iconsName'
Check ($code -match 'ProfileStore\.WindowsOf\(') 'model.windowsName'
Check ($code -match 'SchemeOfProfile\(') 'model.schemeLookup'
Check ($code -match 'NameMarks\.SchemeName\(') 'model.schemeMarkedName'
Check ($code -match 'NameMarks\.IconName\(') 'model.iconsMarkedName'
Check ($code -match 'NameMarks\.WindowName\(') 'model.windowsMarkedName'
Check ($code -match 'HasBrightnessData') 'model.schemeBrightness'
Check ($code -match 'HasDimmingData') 'model.schemeDimming'
Check ($code -match 'sc\.HasBrightnessData && p\.ApplyBrightness') 'model.brightnessIntersection'
Check ($code -match 'sc\.HasDimmingData && p\.ApplyDimming') 'model.dimmingIntersection'
Check ($code -match 'NameMarks\.SchemeName\(scheme, hasBrightness, hasDimming\)') 'model.selectedFlags'
Check ($code -match 'new SchemeIconBrushConverter\(\)\.Convert') 'model.schemeBrush'
Check ($code -match 'FgDimStrong') 'model.fallbackBrush'
Check ($code -match 'Convert\(marked, typeof\(Brush\), "profileCard"') 'model.profileCardScope'
Check ($conv -match '"profileCard"') 'converter.profileCardScope'
Check ($conv -match 'FgDimStrong') 'converter.neutralBrush'
Check ($code -match 'Opacity = .*1\.0') 'model.opacityOn'
Check ($code -match 'Opacity = .*0\.55') 'model.opacityOff'
$empty = U @(0x041D,0x0435,0x0442,0x0020,0x043F,0x0440,0x0438,0x043C,0x0435,0x043D,0x0451,0x043D,0x043D,0x044B,0x0445,0x0020,0x043A,0x0430,0x0442,0x0435,0x0433,0x043E,0x0440,0x0438,0x0439)
Check ($code.Contains($empty)) 'model.emptyMessage'
Check ($code -match 'public string Info') 'model.infoKept'

# WPF bindings resolve CLR properties, not fields: every bound member must be a property.
Check ($code -match 'public MarkedName Name \{ get; set; \}') 'binding.nameProperty'
Check ($code -match 'public NameKind Kind \{ get; set; \}') 'binding.kindProperty'
Check ($code -match 'public Brush Brush \{ get; set; \}') 'binding.brushProperty'
Check ($code -match 'public double IconWidth \{ get; set; \}') 'binding.widthProperty'
Check ($code -match 'public double Opacity \{ get; set; \}') 'binding.opacityProperty'
Check ($code -match 'public List<ProfileCategoryItem> Categories \{ get; set; \}') 'binding.categoriesProperty'

Check ($xaml -match 'ItemsSource="\{Binding Categories\}"') 'xaml.itemsControl'
Check ($xaml -match 'Data="\{Binding Kind, Converter=\{StaticResource MarkIcon\}\}"') 'xaml.pathData'
Check ($xaml -match 'Stroke="\{Binding Brush\}"') 'xaml.pathStroke'
Check ($xaml -match 'Width="\{Binding IconWidth\}"') 'xaml.pathWidth'
Check ($xaml -match 'Opacity="\{Binding Opacity\}"') 'xaml.pathOpacity'
Check ($xaml -match 'Text="\{Binding Name\}"') 'xaml.categoryName'
Check ($card -match 'Margin="0,0,2,0"') 'xaml.gapIconText'
Check ($card -match 'Margin="0,0,6,0"') 'xaml.gapCategories'
Check ($card -match 'Foreground="\{StaticResource FgDimStrong\}"') 'xaml.strongText'
Check ($card -match 'Margin="0,1,0,0"') 'xaml.verticalMarginKept'

Check (-not ($card -match 'Text="\{Binding Info\}"')) 'xaml.plainInfoRemoved'

Write-Output ('HARNESS_FAIL=' + $fail)
exit $(if ($fail -eq 0) { 0 } else { 1 })
