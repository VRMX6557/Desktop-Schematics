# RED/GREEN harness: stage 57 status bar info chips with setting (variant C).
# Pure ASCII; Russian strings are assembled by U() from Unicode code points.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0

$settings = try { Src 'Settings.cs' } catch { '' }
$xaml = try { Src 'MainWindow.xaml' } catch { '' }
$main = try { Src 'MainWindow.xaml.cs' } catch { '' }
$settingsCode = try { Src 'MainWindow.Settings.cs' } catch { '' }
$statusCode = try { Src 'MainWindow.StatusBar.cs' } catch { '' }
$proj = try { Src 'MonitorPresets.csproj' } catch { '' }
$aggPath = Join-Path $PSScriptRoot 'run_verify_all.ps1'
$agg = if (Test-Path -LiteralPath $aggPath) { ReadText $aggPath } else { '' }
$mainAll = try { Src 'MainWindow' } catch { '' }

$showBarRu = U @(1055,1086,1082,1072,1079,1099,1074,1072,1090,1100,32,1089,1090,1088,1086,1082,1091,32,1089,1086,1089,1090,1086,1103,1085,1080,1103)
$todayRu = U @(1057,1077,1075,1086,1076,1085,1103)
$profileRu = U @(1055,1088,1086,1092,1080,1083,1100)
$schemeRu = U @(1057,1093,1077,1084,1072)

# 1. AppSettings key, values and default.
Check ($settings.Contains('public static bool ShowStatusBar')) 'settings.property'
Check ($settings.Contains('Get("statusBar", "true")') -and $settings.Contains('Set("statusBar"')) 'settings.key'
Check ($settings.Contains('value ? "true" : "false"')) 'settings.values'
Check ($settings.Contains('StringComparison.OrdinalIgnoreCase')) 'settings.caseInsensitive'

# 2. Settings tab checkbox in Appearance card.
Check ($xaml.Contains('x:Name="SettingsShowStatusBar"')) 'ui.checkbox'
Check ($xaml.Contains('Content="' + $showBarRu + '"')) 'ui.checkboxLabel'
Check ($xaml.Contains('Checked="SettingsShowStatusBar_Changed"') -and $xaml.Contains('Unchecked="SettingsShowStatusBar_Changed"')) 'ui.checkboxHandlers'
$langPos = $xaml.IndexOf('x:Name="SettingsLangCombo"')
$chkPos = $xaml.IndexOf('x:Name="SettingsShowStatusBar"')
$accentPos = $xaml.IndexOf('x:Name="AccentLabel"')
Check ($langPos -ge 0 -and $chkPos -gt $langPos -and $accentPos -gt $chkPos) 'ui.checkboxBelowLanguage'
Check ($xaml.Contains('x:Name="SettingsAppearancePreview"')) 'ui.previewCardKept'

# 3. Fields, constructor defaults and AppliedState wiring.
Check ($main.Contains('bool baseShowStatusBar;') -and $main.Contains('bool selShowStatusBar;')) 'code.fields'
Check ($main.Contains('baseShowStatusBar = AppSettings.ShowStatusBar;')) 'code.baseInit'
Check ($main.Contains('selShowStatusBar = baseShowStatusBar;')) 'code.selInit'
Check ($main.Contains('RefreshStatusInfo();')) 'code.ctorRefresh'
Check ($main.Contains('AppliedState.Changed += AppliedState_Changed;')) 'code.subscribe'
Check ($main.Contains('AppliedState.Changed -= AppliedState_Changed;')) 'code.unsubscribe'
Check ($main.Contains('void AppliedState_Changed()')) 'code.handler'
Check ($main.Contains('Dispatcher.CheckAccess()') -and $main.Contains('Dispatcher.BeginInvoke')) 'code.dispatcher'
$hStart = $main.IndexOf('void AppliedState_Changed()')
$hBody = if ($hStart -ge 0) { $main.Substring($hStart, [Math]::Min(400, $main.Length - $hStart)) } else { '' }
Check ($hBody.Contains('RefreshStatusInfo();')) 'code.handlerCallsRefresh'

# 4. Pending settings logic.
Check ($settingsCode.Contains('void SettingsShowStatusBar_Changed(')) 'code.changeHandler'
Check ($settingsCode.Contains('SettingsShowStatusBar.IsChecked = selShowStatusBar;')) 'code.refreshUi'
Check ($settingsCode.Contains('selShowStatusBar = SettingsShowStatusBar.IsChecked == true;')) 'code.changeAssign'
Check ($settingsCode.Contains('selShowStatusBar != baseShowStatusBar')) 'code.hasPending'
Check ($settingsCode.Contains('SetItalic(SettingsShowStatusBar, selShowStatusBar != baseShowStatusBar);')) 'code.italic'
Check ($settingsCode.Contains('AppSettings.ShowStatusBar = selShowStatusBar;')) 'code.save'
Check ($settingsCode.Contains('App.AppliedSettings.Add("statusbar");')) 'code.appliedKey'
Check ($settingsCode.Contains('baseShowStatusBar = selShowStatusBar;')) 'code.baseUpdate'
Check ($settingsCode.Contains('RefreshStatusInfo();')) 'code.applyRefresh'
$savePos = $settingsCode.IndexOf('AppSettings.ShowStatusBar = selShowStatusBar;')
$rebuildPos = $settingsCode.IndexOf('RebuildUiPublic();')
Check ($savePos -ge 0 -and $rebuildPos -gt $savePos) 'code.saveBeforeRebuild'
Check ($settingsCode.Contains('if (DemoMode.Enabled)')) 'code.demoGuard'

# 5. Status bar XAML chips and order.
Check ($xaml.Contains('x:Name="StatusInfoPanel"')) 'xaml.panel'
Check ($xaml.Contains('DockPanel.Dock="Right"') -and $xaml.Contains('Visibility="Collapsed"')) 'xaml.panelHidden'
Check ($xaml.Contains('x:Name="StatusProfileChip"')) 'xaml.profileChip'
Check ($xaml.Contains('x:Name="StatusTimeChip"')) 'xaml.timeChip'
Check ($xaml.Contains('x:Name="StatusKindText"')) 'xaml.kindText'
Check ($xaml.Contains('x:Name="StatusNameText"')) 'xaml.nameText'
Check ($xaml.Contains('x:Name="StatusTimeText"')) 'xaml.timeText'
Check ($xaml.Contains('BorderBrush="{DynamicResource Accent}"')) 'xaml.profileAccentBorder'
Check ($xaml.Contains('Fill="{DynamicResource Accent}"')) 'xaml.accentDot'
Check ($xaml.Contains('BorderBrush="{DynamicResource BorderCol}"')) 'xaml.timeBorder'
Check ($xaml.Contains('Background="{DynamicResource WindowBg}"')) 'xaml.chipBackground'
$undoPos = $xaml.IndexOf('x:Name="BtnUndo"')
$panelPos = $xaml.IndexOf('x:Name="StatusInfoPanel"')
Check ($undoPos -ge 0 -and $panelPos -gt $undoPos) 'xaml.panelAfterUndo'

# 6. Status bar partial and csproj registration.
Check ($statusCode.Contains('namespace MonitorPresets')) 'bar.namespace'
Check ($statusCode.Contains('public partial class MainWindow')) 'bar.partial'
Check ($statusCode.Contains('void RefreshStatusInfo()')) 'bar.refresh'
Check ($statusCode.Contains('if (!AppSettings.ShowStatusBar)')) 'bar.settingGuard'
Check ($statusCode.Contains('StatusInfoPanel.Visibility = Visibility.Collapsed;')) 'bar.hideWhenOffOrEmpty'
Check ($statusCode.Contains('AppliedState.LastKind') -and $statusCode.Contains('AppliedState.LastTargetName') -and $statusCode.Contains('AppliedState.LastAppliedAt')) 'bar.state'
Check ($statusCode.Contains('LastKind != null') -and $statusCode.Contains('string.IsNullOrEmpty(AppliedState.LastTargetName)')) 'bar.profileGuard'
Check ($statusCode.Contains('Loc.T("' + $profileRu + '")') -and $statusCode.Contains('Loc.T("' + $schemeRu + '")')) 'bar.kindLabels'
Check ($statusCode.Contains('Loc.T("' + $todayRu + '")')) 'bar.todayLabel'
Check ($statusCode.Contains('dt.ToString("HH:mm")')) 'bar.timeFormat'
Check ($statusCode.Contains('dt.ToString("dd.MM.yyyy, HH:mm")')) 'bar.dateFormat'
Check ($statusCode.Contains('DateTime.Today')) 'bar.todayCheck'
Check ($statusCode.Contains('StatusProfileChip.Visibility') -and $statusCode.Contains('StatusTimeChip.Visibility')) 'bar.chipVisibility'
Check ($statusCode.Contains('StatusInfoPanel.Visibility = (showProfile || showTime)')) 'bar.panelVisibility'
Check ($statusCode.Contains('DispatcherTimer statusClockTimer')) 'bar.statusClockTimer'
Check ($statusCode.Contains('void StartStatusClock()')) 'bar.statusClockStart'
Check ($statusCode.Contains('void StopStatusClock()')) 'bar.statusClockStop'
Check ($main.Contains('StartStatusClock();')) 'code.statusClockStart'
Check ($proj.Contains('<Compile Include="MainWindow.StatusBar.cs" />')) 'csproj.compile'
$iSet = $proj.IndexOf('<Compile Include="MainWindow.Settings.cs" />')
$iBar = $proj.IndexOf('<Compile Include="MainWindow.StatusBar.cs" />')
$iScheme = $proj.IndexOf('<Compile Include="MainWindow.Scheme.cs" />')
Check ($iSet -ge 0 -and $iBar -gt $iSet -and $iScheme -gt $iBar) 'csproj.order'

# 7. Localization entries.
Check ($settings.Contains('"' + $showBarRu + '", "Show status bar"')) 'loc.showBar'
Check ($settings.Contains('"' + $todayRu + '", "Today"')) 'loc.today'
$map = @{}
foreach ($p in [regex]::Matches($settings, '\{\s*"((?:[^"\\]|\\.)*)"\s*,\s*"((?:[^"\\]|\\.)*)"\s*\}')) {
    $map[[regex]::Unescape($p.Groups[1].Value)] = [regex]::Unescape($p.Groups[2].Value)
}
foreach ($p in [regex]::Matches($settings, 'En\["((?:[^"\\]|\\.)*)"\]\s*=\s*"((?:[^"\\]|\\.)*)"\s*;')) {
    $map[[regex]::Unescape($p.Groups[1].Value)] = [regex]::Unescape($p.Groups[2].Value)
}
Check ($map.ContainsKey($showBarRu) -and $map[$showBarRu] -ceq 'Show status bar') 'loc.mapShowBar'
Check ($map.ContainsKey($todayRu) -and $map[$todayRu] -ceq 'Today') 'loc.mapToday'
Check ($map.ContainsKey($profileRu)) 'loc.profile'
Check ($map.ContainsKey($schemeRu)) 'loc.scheme'

# 8. Aggregator entry and C# 5 syntax guard.
Check ($agg.Contains("'verify_stage57_status_bar.ps1'")) 'agg.entry'
foreach ($pair in @(
    @('Settings.cs', $settings), @('MainWindow.Settings.cs', $settingsCode),
    @('MainWindow.xaml.cs', $main), @('MainWindow.StatusBar.cs', $statusCode))) {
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
