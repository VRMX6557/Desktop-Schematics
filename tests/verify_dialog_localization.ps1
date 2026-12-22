# RED/GREEN harness: item 8 localization (flow E).
# Pure ASCII; Russian strings are assembled by U() from Unicode code points.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0
$root = Split-Path -Parent $PSScriptRoot
$dir = Join-Path $root 'Desktop Schematics'

$dialogs = @('AboutDialog.xaml.cs', 'ProfileDialog.xaml.cs',
             'WindowPickerDialog.xaml.cs', 'EventDialog.xaml.cs',
             'HotkeyDialog.xaml.cs')
foreach ($f in $dialogs) {
  $txt = ''
  try { $txt = ReadText (Join-Path $dir $f) } catch { }
  Check ($txt.Contains('Localizer.Apply(this)')) ('dialog.apply.' + $f)
}
$xamls = @('AboutDialog.xaml', 'ProfileDialog.xaml',
           'WindowPickerDialog.xaml', 'EventDialog.xaml', 'HotkeyDialog.xaml')
$settings = ReadText (Join-Path $dir 'Settings.cs')
function HasLoc([string]$k) {
  return ($settings.Contains('{ "' + $k + '"') -or $settings.Contains('En["' + $k + '"]'))
}
# Every Russian XAML label must have an En key, otherwise Localizer.Apply leaves it Russian.
foreach ($f in $xamls) {
  $txt = ''
  try { $txt = ReadText (Join-Path $dir $f) } catch { }
  $missing = 0
  foreach ($m in [regex]::Matches($txt, '(?:Content|Text|Title|ToolTip)="([^"]+)"')) {
    $v = $m.Groups[1].Value
    if ([regex]::IsMatch($v, '[\u0400-\u04FF]') -and -not (HasLoc $v)) {
      $missing++
    }
  }
  Check ($missing -eq 0) ('dialog.xamlKeys.' + $f)
}
# Closed ComboBox lists are not in the visual tree: Localizer must walk Items explicitly.
Check ($settings.Contains('ComboBoxItem')) 'dialog.comboBoxItemAware'
Check ($settings.Contains('ItemsControl')) 'dialog.itemsControlWalk'
Check ([regex]::IsMatch($settings, 'ComboBoxItem[\s\S]{0,120}Loc\.T')) 'dialog.comboBoxItemLocT'

# Dialog C# literals that used to be raw are now passed through Loc.T.
$about = ReadText (Join-Path $dir 'AboutDialog.xaml.cs')
foreach ($k in @((U(@(0x041F,0x0440,0x043E,0x0433,0x0440,0x0430,0x043C,0x043C,0x0430))), (U(@(0x0420,0x0430,0x0437,0x0440,0x0430,0x0431,0x043E,0x0442,0x0447,0x0438,0x043A))), (U(@(0x0412,0x0435,0x0440,0x0441,0x0438,0x044F))), (U(@(0x0414,0x0430,0x0442,0x0430,0x0020,0x0441,0x0431,0x043E,0x0440,0x043A,0x0438))), (U(@(0x041F,0x0443,0x0442,0x044C,0x0020,0x043F,0x0440,0x043E,0x0433,0x0440,0x0430,0x043C,0x043C,0x044B))), (U(@(0x041F,0x0443,0x0442,0x044C,0x0020,0x0436,0x0443,0x0440,0x043D,0x0430,0x043B,0x0430))))) {
  Check ($about.Contains('Loc.T("' + $k + '")')) ('dialog.about.' + $k.Length)
}
$profile = ReadText (Join-Path $dir 'ProfileDialog.xaml.cs')
Check ($profile.Contains('Loc.T("' + (U(@(0x041F,0x0440,0x043E,0x0444,0x0438,0x043B,0x044C))) + '")')) 'dialog.profile.title'
Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
