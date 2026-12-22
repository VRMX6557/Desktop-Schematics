# RED/GREEN harness: unified settings spacing and visible log border.
# Pure ASCII; Russian strings are assembled by U() when needed.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0

$xaml = try { Src 'MainWindow.xaml' } catch { '' }

$theme = $xaml.IndexOf('x:Name="ThemeLabel"')
$auto = $xaml.IndexOf('x:Name="SettingsAutostart"')
$log = $xaml.IndexOf('x:Name="BtnSettingsOpenLog"')
$apply = $xaml.IndexOf('x:Name="BtnSettingsApply"')

$appearanceStart = if ($theme -ge 0) { [Math]::Max(0, $theme - 400) } else { -1 }
$appearance = if ($appearanceStart -ge 0 -and $auto -gt $appearanceStart) { $xaml.Substring($appearanceStart, $auto - $appearanceStart) } else { '' }
$system = if ($auto -ge 0 -and $log -gt $auto) { $xaml.Substring($auto, $log - $auto) } else { '' }
$journalStart = if ($log -ge 0) { [Math]::Max(0, $log - 200) } else { -1 }
$journal = if ($journalStart -ge 0 -and $apply -gt $journalStart) { $xaml.Substring($journalStart, $apply - $journalStart) } else { '' }
$footerStart = $xaml.IndexOf('<DockPanel Grid.Row="1"')
$footerEnd = if ($footerStart -ge 0) { $xaml.IndexOf('</DockPanel>', $footerStart) } else { -1 }
$footer = if ($footerStart -ge 0 -and $footerEnd -gt $footerStart) { $xaml.Substring($footerStart, $footerEnd - $footerStart + 12) } else { '' }

Check ($appearance -match 'Padding="12"') 'spacing.appearancePadding'
Check (-not ($appearance -match 'Padding="12,12,12,8"')) 'spacing.noTightPadding'
Check ([regex]::Matches($xaml, 'Margin="12,0,0,8"').Count -ge 3) 'spacing.headingsAligned'
Check ([regex]::Matches($system, 'Width="150"').Count -eq 4) 'spacing.systemButtonsFixed'
Check ([regex]::Matches($system, 'Margin="0,0,8,0"').Count -eq 3) 'spacing.systemButtonGaps'
Check (-not ($system -match 'Margin="8,0,0,0"')) 'spacing.systemNoOddGap'
Check ($journal -match 'Margin="0,0,0,0"[\s\S]*x:Name="BtnSettingsClearLog"') 'spacing.logButtonsNoGap'
Check ($journal -match 'Margin="0,10,0,0"') 'spacing.logSingleGap'
Check ($journal -match 'Height="120"') 'spacing.logHeight'
Check ($footer -match 'Value="16,6,16,10"') 'spacing.footerAligned'
Check ([regex]::Matches($xaml, '<TextBlock[^>]{0,200}Margin="12,0,0,8"').Count -eq 3) 'layout.threeHeadings'
Check ([regex]::Matches($xaml, 'Margin="12,0,0,8"/>\s*<Border[^>]{0,300}Padding="12"[^>]{0,200}Margin="0,0,0,12"').Count -eq 3) 'layout.panelsFollow'

Finalize
