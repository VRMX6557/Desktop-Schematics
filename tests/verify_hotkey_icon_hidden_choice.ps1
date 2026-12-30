# RED/GREEN harness: hide duplicate bold "Znachki" item in HotkeyDialog icon combo.
# Pure ASCII; Russian via U().
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0

$h = Src 'HotkeyDialog.xaml.cs'
$e = Src 'EventDialog.xaml.cs'
$word = U @(0x0417,0x043D,0x0430,0x0447,0x043A,0x0438)

Check (-not $h.Contains('AddChoice(IconCombo, Loc.T("' + $word + '"), HotkeyStore.FromPreset')) 'hotkey.noVisibleFromPreset'
Check ($h.Contains('AddHiddenChoice(IconCombo, Loc.T("' + $word + '"), HotkeyStore.FromPreset);')) 'hotkey.hiddenFromPreset'
Check ([regex]::IsMatch($h, '(?s)static void AddHiddenChoice\(ComboBox combo, string text, string tag\)\s*\{\s*var item = new ComboBoxItem \{ Content = text, Tag = tag, Visibility = Visibility\.Collapsed \};')) 'hotkey.hiddenHelper'
Check ($h.Contains('iconsFromPreset') -and
       $h.Contains('return icons == HotkeyStore.None && iconsFromPreset ? HotkeyStore.FromPreset : icons;')) 'hotkey.fromPresetFlag'
Check ($e.Contains('AddHiddenChoice(IconCombo, Loc.T("' + $word + '"), EventStore.FromPreset);')) 'event.hiddenFromPreset'

Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
