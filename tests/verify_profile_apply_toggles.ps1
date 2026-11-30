# RED/GREEN harness: profile apply toggles for missing categories.
# Pure ASCII .ps1; Russian strings are assembled by U() when needed.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$code = try { Src 'MainWindow.Profiles.cs' } catch { '' }
$xaml = try { Src 'MainWindow.xaml' } catch { '' }
$avail = try { Src 'SchemeDataAvailability.cs' } catch { '' }

$start = $xaml.IndexOf('x:Key="ProfileApplyIconToggle"')
$end = if ($start -ge 0) { $xaml.IndexOf('x:Key="ProfileSchemeIconToggle"', $start) } else { -1 }
$style = if ($start -ge 0 -and $end -gt $start) { $xaml.Substring($start, $end - $start) } else { '' }

$rs = $code.IndexOf('void RefreshProfileDataToggles(')
$re = if ($rs -ge 0) { $code.IndexOf('void ProfilesList_PreviewMouseRightButtonUp(', $rs) } else { -1 }
$refresh = if ($rs -ge 0 -and $re -gt $rs) { $code.Substring($rs, $re - $rs) } else { '' }

$hs = $code.IndexOf('void ProfileApplyFlag_Changed(')
$he = if ($hs -ge 0) { $code.IndexOf('void ProfileBrightnessToggle_Click(', $hs) } else { -1 }
$handler = if ($hs -ge 0 -and $he -gt $hs) { $code.Substring($hs, $he - $hs) } else { '' }

Check ($code -match 'ProfileStore\.SchemeOf\(') 'model.schemeOf'
Check ($code -match 'ProfileStore\.IconsOf\(') 'model.iconsOf'
Check ($code -match 'ProfileStore\.WindowsOf\(') 'model.windowsOf'
Check ($code -match 'ProfileStore\.None') 'model.none'

Check ($code -match 'ProfileSchemeToggle\.IsEnabled\s*=') 'toggle.schemeEnabled'
Check ($code -match 'ProfileIconsToggle\.IsEnabled\s*=') 'toggle.iconsEnabled'
Check ($code -match 'ProfileWindowsToggle\.IsEnabled\s*=') 'toggle.windowsEnabled'
Check ($code -match 'ProfileSchemeToggle\.IsChecked\s*=') 'toggle.schemeChecked'
Check ($code -match 'ProfileIconsToggle\.IsChecked\s*=') 'toggle.iconsChecked'
Check ($code -match 'ProfileWindowsToggle\.IsChecked\s*=') 'toggle.windowsChecked'

Check ($code -match 'ProfileSchemeToggle\.IsEnabled \?') 'save.schemeGuard'
Check ($code -match 'ProfileIconsToggle\.IsEnabled \?') 'save.iconsGuard'
Check ($code -match 'ProfileWindowsToggle\.IsEnabled \?') 'save.windowsGuard'

Check ($style -match 'Trigger Property="IsEnabled" Value="False"') 'style.disabledTrigger'
Check ($style -match 'TargetName="iconBd" Property="Opacity"') 'style.disabledTarget'
Check ($style -match 'Opacity" Value="0\.45"') 'style.disabledOpacity'

Check ($refresh -notmatch 'ProfileStore\.SchemeOf\(') 'availability.schemeRaw'
Check ($refresh -notmatch 'ProfileStore\.IconsOf\(') 'availability.iconsRaw'
Check ($refresh -notmatch 'ProfileStore\.WindowsOf\(') 'availability.windowsRaw'
Check ($refresh -match 'p\.scheme != ProfileStore\.None') 'availability.schemeField'
Check ($refresh -match 'p\.icons != ProfileStore\.None') 'availability.iconsField'
Check ($refresh -match 'p\.windows != ProfileStore\.None') 'availability.windowsField'

Check ($avail -match 'Apply\(ToggleButton toggle, bool hasData, bool savedFlag, bool schemeEnabled\)') 'avail.overload'
Check ($avail -match 'IsEnabled = hasData && schemeEnabled') 'avail.enabledGate'
Check ($refresh -match 'bool schemeOn = ') 'refresh.schemeGate'
Check ($refresh -match 'Apply\(ProfileBrightnessToggle,.*schemeOn\)') 'refresh.brightnessGate'
Check ($refresh -match 'Apply\(ProfileDimmingToggle,.*schemeOn\)') 'refresh.dimmingGate'
Check ($handler -match 'RefreshProfileDataToggles\(p\)') 'handler.refresh'

Finalize
