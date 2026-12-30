# RED/GREEN harness: stage 58 accent color and list density (variant A).
# Pure ASCII; Russian strings are assembled by U() from Unicode code points.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0
$settings = try { Src 'Settings.cs' } catch { '' }
$app = try { Src 'App.xaml.cs' } catch { '' }
$common = try { Src 'Themes\Common.xaml' } catch { '' }
$picker = try { Src 'WindowPickerDialog.xaml' } catch { '' }
$xaml = try { Src 'MainWindow.xaml' } catch { '' }
$settingsCode = try { Src 'MainWindow.Settings.cs' } catch { '' }
$mainCode = try { Src 'MainWindow.xaml.cs' } catch { '' }
$aggPath = Join-Path $PSScriptRoot 'run_verify_all.ps1'
$agg = if (Test-Path -LiteralPath $aggPath) { ReadText $aggPath } else { '' }

# 1. AppSettings keys, defaults and validation.
Check ($settings.Contains('public static string Accent')) 'settings.accentProperty'
Check ($settings.Contains('public static string ListDensity')) 'settings.densityProperty'
Check ($settings.Contains('Get("accent", "blue")') -and $settings.Contains('Set("accent"')) 'settings.accentKey'
Check ($settings.Contains('Get("listDensity", "spacious")') -and $settings.Contains('Set("listDensity"')) 'settings.densityKey'
Check ($settings.Contains('NormalizeAccent')) 'settings.normalizeAccent'
Check ($settings.Contains('NormalizeDensity')) 'settings.normalizeDensity'
foreach ($k in @('teal', 'green', 'amber', 'red', 'graphite')) {
    Check ($settings.Contains('case "' + $k + '": return "' + $k + '";')) ('settings.accentAllowed.' + $k)
}
Check ($settings.Contains('? "compact" : "spacious"')) 'settings.densityValidation'
Check ($settings.Contains('return "blue";')) 'settings.accentDefault'
Check ($settings.Contains('return "spacious";')) 'settings.densityDefault'

# 2. Palette table: dark/light accent and list selection for all six keys.
$hex = @(
    '0E8CD5', '0E4D77', '0E75BC', 'CDE6F7',
    '0FA3A3', '0D5555', '0B7F7F', 'C7E9E9',
    '2E9E56', '1F5B34', '1E7B40', 'CDEBD6',
    'C9891A', '5D3F0E', 'A86B0E', 'F4E4C7',
    'C64545', '5A1E1E', 'A83232', 'F1D1D1',
    '6A6A75', '3A3A40', '4E525A', 'DCDCE0'
)
foreach ($h in $hex) {
    Check ($settings.Contains('"' + $h + '"')) ('palette.' + $h)
}
Check ($settings.Contains('public static string AccentColor(')) 'palette.accentHelper'
Check ($settings.Contains('public static string ListSelColor(')) 'palette.listSelHelper'

# 3. App.ApplyResources applies theme + overrides dictionary.
Check ($app.Contains('AppSettings.EffectiveTheme == "light"') -or $app.Contains('bool light = AppSettings.EffectiveTheme == "light"')) 'apply.lightFlag'
Check ($app.Contains('AppSettings.Accent')) 'apply.readsAccent'
Check ($app.Contains('AppSettings.ListDensity')) 'apply.readsDensity'
Check ($app.Contains('AppSettings.AccentColor(')) 'apply.accentColor'
Check ($app.Contains('AppSettings.ListSelColor(')) 'apply.listSelColor'
Check ($app.Contains('overrides["Accent"]')) 'apply.overrideAccent'
Check ($app.Contains('overrides["ListSel"]')) 'apply.overrideListSel'
Check ($app.Contains('overrides["ListItemPadding"]')) 'apply.overridePadding'
Check ($app.Contains('overrides["ListItemMargin"]')) 'apply.overrideMargin'
Check ($app.Contains('new Thickness(8, 3, 8, 3)')) 'apply.compactPadding'
Check ($app.Contains('new Thickness(8, 6, 8, 6)')) 'apply.spaciousPadding'
Check ($app.Contains('new Thickness(0, 0, 0, 1)')) 'apply.listItemMargin'
Check ($app.Contains('app.Resources.MergedDictionaries.Add(overrides)')) 'apply.addOverrides'

# 4. Density resources used in shared ListBoxItem style and local list templates.
Check ($common.Contains('x:Key="AppListItemStyle"')) 'common.sharedStyle'
Check ($common.Contains('Padding="{DynamicResource ListItemPadding}"')) 'common.dynamicPadding'
Check ($common.Contains('Margin="{DynamicResource ListItemMargin}"')) 'common.dynamicMargin'
Check ($common.Contains('ItemContainerStyle" Value="{StaticResource AppListItemStyle}"')) 'common.listUsesSharedStyle'
Check ($picker.Contains('Padding="{DynamicResource ListItemPadding}"')) 'picker.dynamicPadding'
Check ($picker.Contains('Margin="{DynamicResource ListItemMargin}"')) 'picker.dynamicMargin'
Check (([regex]::Matches($xaml, 'BasedOn="\{StaticResource AppListItemStyle\}"')).Count -ge 3) 'xaml.localStylesUseShared'
Check ($xaml.Contains('Padding="{DynamicResource ListItemPadding}"')) 'xaml.pickerDensityPadding'
Check ($settingsCode.Contains('ApplyAccentSwatch(')) 'swatch.themePalette'
# The base themes stay untouched (blue/spacious look preserved).
$dark = try { Src 'Themes\Dark.xaml' } catch { '' }
$light = try { Src 'Themes\Light.xaml' } catch { '' }
Check ($dark.Contains('x:Key="Accent"') -and $dark.Contains('Color="#FF0E8CD5"')) 'theme.darkBlueKept'
Check ($light.Contains('x:Key="Accent"') -and $light.Contains('Color="#FF0E75BC"')) 'theme.lightBlueKept'

# 5. Settings UI: six accent swatches, density segment, preview card.
$swatches = @('Blue', 'Teal', 'Green', 'Amber', 'Red', 'Graphite')
$tags = @('blue', 'teal', 'green', 'amber', 'red', 'graphite')
for ($i = 0; $i -lt $swatches.Count; $i++) {
    Check ($xaml.Contains('x:Name="SettingsAccent' + $swatches[$i] + '"')) ('ui.accent.' + $tags[$i])
    Check ($xaml.Contains('Tag="' + $tags[$i] + '"')) ('ui.accentTag.' + $tags[$i])
}
Check (([regex]::Matches($xaml, 'Checked="SettingsAccent_Changed"')).Count -ge 6) 'ui.accentHandler'
Check ($xaml.Contains('x:Name="SettingsDensityCompact"') -and $xaml.Contains('Tag="compact"')) 'ui.densityCompact'
Check ($xaml.Contains('x:Name="SettingsDensitySpacious"') -and $xaml.Contains('Tag="spacious"')) 'ui.densitySpacious'
Check ($xaml.Contains('Checked="SettingsDensity_Changed"')) 'ui.densityHandler'
Check ($xaml.Contains('x:Name="AccentLabel"')) 'ui.accentLabel'
Check ($xaml.Contains('x:Name="DensityLabel"')) 'ui.densityLabel'
Check ($xaml.Contains('x:Name="SettingsAppearancePreview"')) 'ui.previewCard'
$pvStart = $xaml.IndexOf('x:Name="SettingsAppearancePreview"')
$pvEnd = if ($pvStart -ge 0) { $xaml.IndexOf('<!-- ' + [char]0x0421 + [char]0x0438 + [char]0x0441 + [char]0x0442 + [char]0x0435 + [char]0x043C + [char]0x0430, $pvStart) } else { -1 }
$preview = if ($pvStart -ge 0 -and $pvEnd -gt $pvStart) { $xaml.Substring($pvStart, $pvEnd - $pvStart) } else { '' }
Check (([regex]::Matches($preview, '<ListBoxItem')).Count -ge 2) 'ui.previewRows'
Check (([regex]::Matches($preview, '<Button ')).Count -ge 2) 'ui.previewButtons'
Check (-not $preview.Contains('Click=')) 'ui.previewNoHandlers'
Check ($xaml.Contains('x:Key="AccentSwatchStyle"')) 'ui.swatchStyle'

# 6. MainWindow fields, initialization, pending logic and apply path.
Check ($mainCode.Contains('string baseAccent;') -and $mainCode.Contains('string selAccent;')) 'code.accentFields'
Check ($mainCode.Contains('string baseDensity;') -and $mainCode.Contains('string selDensity;')) 'code.densityFields'
Check ($mainCode.Contains('baseAccent = AppSettings.Accent;') -and $mainCode.Contains('selAccent = baseAccent;')) 'code.accentInit'
Check ($mainCode.Contains('baseDensity = AppSettings.ListDensity;') -and $mainCode.Contains('selDensity = baseDensity;')) 'code.densityInit'
Check ($settingsCode.Contains('void SettingsAccent_Changed(')) 'code.accentHandler'
Check ($settingsCode.Contains('void SettingsDensity_Changed(')) 'code.densityHandler'
Check ($settingsCode.Contains('SettingsAccentBlue.IsChecked = selAccent == "blue";')) 'code.refreshAccent'
Check ($settingsCode.Contains('SettingsDensityCompact.IsChecked = selDensity == "compact";')) 'code.refreshDensity'
Check ($settingsCode.Contains('selAccent != baseAccent') -and $settingsCode.Contains('selDensity != baseDensity')) 'code.hasPending'
Check ($settingsCode.Contains('SetItalic(AccentLabel, selAccent != baseAccent);')) 'code.italicAccent'
Check ($settingsCode.Contains('SetItalic(DensityLabel, selDensity != baseDensity);')) 'code.italicDensity'
Check ($settingsCode.Contains('AppSettings.Accent = selAccent;')) 'code.saveAccent'
Check ($settingsCode.Contains('AppSettings.ListDensity = selDensity;')) 'code.saveDensity'
Check ($settingsCode.Contains('App.AppliedSettings.Add("accent");')) 'code.appliedAccent'
Check ($settingsCode.Contains('App.AppliedSettings.Add("density");')) 'code.appliedDensity'
Check ($settingsCode.Contains('bool appearanceChanged = accentChanged || densityChanged;')) 'code.appearanceChanged'
Check ($settingsCode.Contains('if (themeChanged || langChanged || appearanceChanged)')) 'code.rebuildBranch'
Check ($settingsCode.Contains('if (themeChanged || appearanceChanged)')) 'code.applyResourcesBranch'
Check ($settingsCode.Contains('App.ApplyResources();')) 'code.applyResourcesCall'
Check ($settingsCode.Contains('RebuildUiPublic();')) 'code.rebuildCall'
Check ($settingsCode.Contains('if (DemoMode.Enabled)')) 'code.demoGuard'

# 7. Localization: all visible Russian XAML strings have keys and translations are non-Cyrillic.
$keys = @{}
foreach ($m in [regex]::Matches($settings, '\{\s*"((?:[^"\\]|\\.)*)"\s*,')) { $keys[$m.Groups[1].Value] = $true }
foreach ($m in [regex]::Matches($settings, 'En\[\s*"((?:[^"\\]|\\.)*)"\s*\]')) { $keys[$m.Groups[1].Value] = $true }
$visible = @{}
foreach ($m in [regex]::Matches($xaml, '(?:Text|Content|Header|ToolTip|Title|Value)="([^"\r\n]*)"')) {
    $v = $m.Groups[1].Value
    if ($v -match '[\u0400-\u04FF]') { $visible[$v] = $true }
}
$missing = @()
foreach ($v in $visible.Keys) { if (-not $keys.ContainsKey($v)) { $missing += $v } }
Check ($missing.Count -eq 0) ('loc.xamlVisibleHaveKeys (missing ' + $missing.Count + ')')
$map = @{}
foreach ($p in [regex]::Matches($settings, '\{\s*"((?:[^"\\]|\\.)*)"\s*,\s*"((?:[^"\\]|\\.)*)"\s*\}')) {
    $k = [regex]::Unescape($p.Groups[1].Value)
    $v = [regex]::Unescape($p.Groups[2].Value)
    $map[$k] = $v
}
foreach ($p in [regex]::Matches($settings, 'En\["((?:[^"\\]|\\.)*)"\]\s*=\s*"((?:[^"\\]|\\.)*)"\s*;')) {
    $k = [regex]::Unescape($p.Groups[1].Value)
    $v = [regex]::Unescape($p.Groups[2].Value)
    $map[$k] = $v
}
$accentLbl = U @(1040,1082,1094,1077,1085,1090,1085,1099,1081,32,1094,1074,1077,1090,58)
$densityLbl = U @(1055,1083,1086,1090,1085,1086,1089,1090,1100,32,1089,1087,1080,1089,1082,1086,1074,58)
$blue = U @(1057,1080,1085,1080,1081)
$teal = U @(1041,1080,1088,1102,1079,1086,1074,1099,1081)
$green = U @(1047,1077,1083,1105,1085,1099,1081)
$amber = U @(1071,1085,1090,1072,1088,1085,1099,1081)
$red = U @(1050,1088,1072,1089,1085,1099,1081)
$graphite = U @(1043,1088,1072,1092,1080,1090)
$compact = U @(1050,1086,1084,1087,1072,1082,1090,1085,1086)
$spacious = U @(1055,1088,1086,1089,1090,1086,1088,1085,1086)
$previewLbl = U @(1055,1088,1077,1076,1087,1088,1086,1089,1084,1086,1090,1088)
$previewSub = U @(1057,1087,1080,1089,1086,1082,32,1080,32,1075,1083,1072,1074,1085,1072,1103,32,1082,1085,1086,1087,1082,1072)
$office = U @(1054,1092,1080,1089)
$homeWord = U @(1044,1086,1084)
$study = U @(1059,1095,1105,1073,1072)
$sub1 = U @(1057,1093,1077,1084,1072,32,183,32,1047,1085,1072,1095,1082,1080,32,183,32,1054,1082,1085,1072)
$sub2 = U @(1057,1093,1077,1084,1072,32,183,32,1047,1085,1072,1095,1082,1080)
$md = [string][char]0x00B7
$sub1En = 'Layout ' + $md + ' Icons ' + $md + ' Windows'
$sub2En = 'Layout ' + $md + ' Icons'
$locPairs = @(
    @($accentLbl, 'Accent color:'),
    @($densityLbl, 'List density:'),
    @($blue, 'Blue'),
    @($teal, 'Teal'),
    @($green, 'Green'),
    @($amber, 'Amber'),
    @($red, 'Red'),
    @($graphite, 'Graphite'),
    @($compact, 'Compact'),
    @($spacious, 'Spacious'),
    @($previewLbl, 'Preview'),
    @($previewSub, 'List and primary button'),
    @($office, 'Office'),
    @($homeWord, 'Home'),
    @($study, 'Study'),
    @($sub1, $sub1En),
    @($sub2, $sub2En)
)
foreach ($pair in $locPairs) {
    $k = [string]$pair[0]
    $en = [string]$pair[1]
    Check ($map.ContainsKey($k)) ('loc.key.' + ($en -replace '[^A-Za-z]', ''))
    Check ($map.ContainsKey($k) -and $map[$k] -ceq $en) ('loc.en.' + ($en -replace '[^A-Za-z]', ''))
}

# 8. Aggregator entry.
Check ($agg.Contains("'verify_stage58_appearance.ps1'")) 'agg.entry'

# 9. C# 5 syntax guard on modified sources.
foreach ($pair in @(@('Settings.cs', $settings), @('App.xaml.cs', $app), @('MainWindow.Settings.cs', $settingsCode), @('MainWindow.xaml.cs', $mainCode))) {
    $name = [string]$pair[0]
    $text = [string]$pair[1]
    Check (-not ($text -match '\$"')) ('csharp5.noInterpolation.' + $name)
    Check (-not $text.Contains('?.')) ('csharp5.noNullCond.' + $name)
    Check (-not $text.Contains('nameof(')) ('csharp5.noNameof.' + $name)
    Check (-not $text.Contains('out var ')) ('csharp5.noOutVar.' + $name)
}

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
Write-Output ('HARNESS_FAIL=' + $fail)
exit $(if ($fail -eq 0) { 0 } else { 1 })
