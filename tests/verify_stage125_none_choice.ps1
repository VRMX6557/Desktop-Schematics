. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$fail = 0

# Stage 125 (revised): the empty choice stays a plain "-" like the profile picker;
# no dash mark and no "do not change" label.
$settings = Src 'Settings.cs'
$hkDlg = Src 'HotkeyDialog.xaml.cs'
$evDlg = Src 'EventDialog.xaml.cs'

$none = U @(1085,1077,32,1084,1077,1085,1103,1090,1100)  # "ne menyat'"

Check (-not $settings.Contains('NoneChoice')) 'empty.noEnum'
Check (-not $settings.Contains($none)) 'empty.noLabel'
Check (-not $hkDlg.Contains('NoneChoice') -and -not $evDlg.Contains('NoneChoice')) 'empty.noDialogs'
Check ($hkDlg.Contains('AddChoice(PresetCombo, HotkeyStore.None, HotkeyStore.None, true, false);') -and $evDlg.Contains('AddChoice(PresetCombo, EventStore.None, EventStore.None, true);')) 'empty.plainItem'
Check ($hkDlg.Contains('SelectByTag(ProfileCombo, ProfileStore.None);') -and $evDlg.Contains('SelectByTag(ProfileCombo, ProfileStore.None);')) 'empty.profileDefault'

Write-Output ('HARNESS_FAIL=' + $fail)
exit $fail
