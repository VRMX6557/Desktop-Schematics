. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$fail = 0

# Stage 125 / decision 6B with unchanged 518px dialog: apply flags become icon pills
# to the right of the profile picker.
$common = Src 'Themes/Common.xaml'
$hk = Src 'HotkeyDialog.xaml'
$ev = Src 'EventDialog.xaml'

Check ($common.Contains('x:Key="DialogApplyIconToggle"')) 'pills.sharedStyle'
function Slice([string]$text, [string]$from, [string]$to) {
  $i = $text.IndexOf($from)
  if ($i -lt 0) { return '' }
  $j = $text.IndexOf($to, $i)
  if ($j -lt 0) { return '' }
  return $text.Substring($i, $j - $i)
}
$hkRow = Slice $hk '<Grid Grid.Row="3"' 'x:Name="ProfilePanel"'
$evRow = Slice $ev '<Grid Grid.Row="10"' 'x:Name="ProfilePanel"'
Check ($hkRow.Length -gt 0 -and $evRow.Length -gt 0 -and $hk.Contains('x:Name="ProfilePanel" Grid.Column="6"') -and $ev.Contains('x:Name="ProfilePanel" Grid.Column="6"')) 'pills.inModeRow'

foreach ($n in @('ProfileSchemeCheck','ProfileIconsCheck','ProfileWindowsCheck')) {
  Check ($hk.Contains('x:Name="' + $n + '"') -and $ev.Contains('x:Name="' + $n + '"')) ('pills.' + $n)
}
Check (([regex]::Matches($hk, [regex]::Escape('Style="{StaticResource DialogApplyIconToggle}"'))).Count -ge 3 -and ([regex]::Matches($ev, [regex]::Escape('Style="{StaticResource DialogApplyIconToggle}"'))).Count -ge 3) 'pills.style'
Check (([regex]::Matches($hk, [regex]::Escape('Tag="{StaticResource SchemeMarkGeometry}"'))).Count -ge 1 -and $hk.Contains('Tag="{StaticResource IconMarkGeometry}"') -and $hk.Contains('Tag="{StaticResource WindowMarkGeometry}"')) 'pills.tagsHotkey'
Check (([regex]::Matches($ev, [regex]::Escape('Tag="{StaticResource SchemeMarkGeometry}"'))).Count -ge 1 -and $ev.Contains('Tag="{StaticResource IconMarkGeometry}"') -and $ev.Contains('Tag="{StaticResource WindowMarkGeometry}"')) 'pills.tagsEvent'
Check ($hk.Contains('Width="518" SizeToContent="Height"') -and $ev.Contains('Width="518" SizeToContent="Height"')) 'pills.width518'
Check (-not $hk.Contains('<CheckBox x:Name="ProfileSchemeCheck"') -and -not $ev.Contains('<CheckBox x:Name="ProfileSchemeCheck"')) 'pills.notCheckBox'

Write-Output ('HARNESS_FAIL=' + $fail)
exit $fail
