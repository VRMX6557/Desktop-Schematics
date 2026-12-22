. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$fail = 0

# Stage 125 / decision 9A: readable error badge; event type and editor stay in sync.
$hk = Src 'HotkeyDialog.xaml'
$ev = Src 'EventDialog.xaml'
$hkCs = Src 'HotkeyDialog.xaml.cs'
$evCs = Src 'EventDialog.xaml.cs'

Check ($hk.Contains('x:Name="ErrorBadge"') -and $ev.Contains('x:Name="ErrorBadge"')) 'badge.xaml'
Check ($hk.Contains('x:Name="ErrorText"') -and $ev.Contains('x:Name="ErrorText"')) 'badge.text'
Check ($hkCs.Contains('ErrorBadge.Visibility = string.IsNullOrEmpty(ErrorText.Text)') -and $evCs.Contains('ErrorBadge.Visibility = string.IsNullOrEmpty(ErrorText.Text)')) 'badge.code'
Check ($evCs.Contains('void TypeCombo_SelectionChanged') -and $evCs.Contains('UpdateEditorVisibility();')) 'type.handler'
Check ($evCs.Contains('string type = SelectedTag(TypeCombo);')) 'type.panelUsesSelection'

Write-Output ('HARNESS_FAIL=' + $fail)
exit $fail
