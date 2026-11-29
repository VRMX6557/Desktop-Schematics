# RED/GREEN harness: profile toolbar gaps are equal, button and frame width stay put.
# Pure ASCII; Russian strings are assembled by U() when needed.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$fail = 0

$xaml = Src 'MainWindow.xaml'
$applyPos = $xaml.IndexOf('x:Name="BtnProfileApply"')
$gridEnd = $xaml.IndexOf('</Grid>', $applyPos)
$frag = $xaml.Substring($applyPos, $gridEnd - $applyPos + 7)

Check ($xaml -match 'BorderBrush="\{StaticResource Accent\}" BorderThickness="1"\s+CornerRadius="3" Padding="6,6,0,6"') 'toolbar.noRightPadding'
Check ($xaml.Contains('Height="700" Width="1010"')) 'toolbar.windowWidthUnchanged'
Check ($xaml.Contains('<ColumnDefinition Width="100"/>')) 'toolbar.applyColumnKept'
Check ($frag -match 'x:Name="BtnProfileApply"[^>]*Width="100"[^>]*HorizontalAlignment="Left"') 'toolbar.applyButtonUnmoved'
Check (([regex]::Matches($frag, '<ColumnDefinition Width="\*"/>')).Count -eq 2) 'toolbar.twoEqualSpacerColumns'
Check (([regex]::Matches($frag, '<ColumnDefinition Width="8"/>')).Count -eq 4) 'toolbar.fourFixedGapColumns'
Check (([regex]::Matches($frag, '<ColumnDefinition Width="30"/>')).Count -eq 5) 'toolbar.fiveIconColumns'
Check (([regex]::Matches($frag, 'Grid.Column="\d+"[^>]*x:Name="Profile')).Count -eq 5) 'toolbar.iconsInGridColumns'
Check (([regex]::Matches($frag, 'x:Name="Profile(Scheme|Icons|Windows|Brightness|Dimming)Toggle"[^>]*Margin="0"')).Count -eq 5) 'toolbar.noPerIconGaps'
Check (-not $frag.Contains('Orientation="Horizontal"')) 'toolbar.noStackPanel'
Check ($frag -match 'Grid.Column="1"[^>]*x:Name="ProfileBrightnessToggle"' -and
       $frag -match 'Grid.Column="3"[^>]*x:Name="ProfileDimmingToggle"' -and
       $frag -match 'Grid.Column="5"[^>]*x:Name="ProfileSchemeToggle"' -and
       $frag -match 'Grid.Column="7"[^>]*x:Name="ProfileIconsToggle"' -and
       $frag -match 'Grid.Column="9"[^>]*x:Name="ProfileWindowsToggle"') 'toolbar.brightnessDimmingFirst'
Check ($xaml.Contains('<Setter Property="Margin" Value="0,0,6,0"/>')) 'toolbar.sharedStylesUntouched'
Check ($xaml -match 'BtnApplyScheme[\s\S]{0,200}Margin="0,0,6,0"') 'toolbar.schemePanelUntouched'

Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
