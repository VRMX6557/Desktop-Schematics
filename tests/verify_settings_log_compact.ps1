# RED/GREEN harness: compact settings and always-on log.
# Pure ASCII; Russian strings are assembled by U() when needed.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0

$xaml = try { Src 'MainWindow.xaml' } catch { '' }
$settings = try { Src 'MainWindow.Settings.cs' } catch { '' }
$main = try { Src 'MainWindow.xaml.cs' } catch { '' }

Check (-not $xaml.Contains('SettingsShowLog')) 'settings.noShowLogCheckbox'

$open = $xaml.IndexOf('x:Name="BtnSettingsOpenLog"')
$label = if ($open -ge 0) { $xaml.IndexOf('x:Name="LogLabel"', $open) } else { -1 }
$start = [Math]::Max(0, $open - 200)
$buttons = if ($open -ge 0 -and $label -gt $open) { $xaml.Substring($start, $label - $start) } else { '' }
Check ($buttons.Contains('Orientation="Horizontal"') -and $buttons.Contains('x:Name="BtnSettingsClearLog"')) 'settings.buttonsRow'

$appearanceWord = U(0x412,0x43D,0x435,0x448,0x43D,0x438,0x439,0x20,0x432,0x438,0x434)
$systemWord = U(0x421,0x438,0x441,0x442,0x435,0x43C,0x430)
$appearance = $xaml.IndexOf($appearanceWord)
$system = if ($appearance -ge 0) { $xaml.IndexOf($systemWord, $appearance) } else { -1 }
$appearancePart = if ($appearance -ge 0 -and $system -gt $appearance) { $xaml.Substring($appearance, $system - $appearance) } else { '' }
Check ($appearancePart.Contains('Padding="12,12,12,8"')) 'settings.appearancePadding'
Check ($appearancePart.Contains('Margin="0,0,0,0"')) 'settings.appearanceLastRow'
Check ($appearancePart -match 'Padding="12,12,12,8"[\s\S]*Margin="0,0,0,0"') 'settings.appearanceTight'

Check (-not $settings.Contains('LogBox.Visibility')) 'settings.noVisibilityToggle'
Check (-not $settings.Contains('LogRow.Height')) 'settings.noRowToggle'
Check (-not $main.Contains('selShowLog')) 'settings.noModelFieldSel'
Check (-not $main.Contains('baseShowLog')) 'settings.noModelFieldBase'
Check (-not $settings.Contains('AppUiSettings.ShowLog')) 'settings.noApplyWrite'

Finalize
