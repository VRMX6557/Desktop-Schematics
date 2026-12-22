# RED/GREEN harness: G3 localization of dialogs and dynamic create templates.
# Pure ASCII; Russian strings are assembled by U() from Unicode code points.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0
$root = Split-Path -Parent $PSScriptRoot
$dir = Join-Path $root 'Desktop Schematics'
$create = U (1057,1086,1079,1076,1072,1090,1100)

# Every dialog must re-apply the localizer after its template is realized.
$dialogs = @('ProfileDialog.xaml.cs', 'WindowPickerDialog.xaml.cs',
             'EventDialog.xaml.cs', 'AboutDialog.xaml.cs', 'HotkeyDialog.xaml.cs')
foreach ($f in $dialogs) {
  $txt = ''
  try { $txt = ReadText (Join-Path $dir $f) } catch { }
  Check ($txt.Contains('Localizer.Apply(this)')) ('dialog.apply.' + $f)
  Check ([regex]::IsMatch($txt, 'Loaded\s*\+=\s*delegate[\s\S]{0,240}Localizer\.Apply\(this\)')) ('dialog.loadedApply.' + $f)
}

# Dynamic create buttons appear after Loaded, so a literal would stay Russian.
# They must bind to Loc.T through a shared ObjectDataProvider instead.
$xaml = ReadText (Join-Path $dir 'MainWindow.xaml')
foreach ($key in @('HotkeyCreateTemplate', 'EventCreateTemplate')) {
  $m = [regex]::Match($xaml, '<DataTemplate x:Key="' + $key + '"[\s\S]*?</DataTemplate>')
  Check ($m.Success) ('xaml.template.' + $key)
  $block = [string]$m.Value
  Check (-not [regex]::IsMatch($block, '(?:Content|Header)="' + $create + '"')) ('xaml.noRawCreate.' + $key)
  Check ($block.Contains('{StaticResource CreateLabel}')) ('xaml.createBinding.' + $key)
}
Check ($xaml.Contains('ObjectType="{x:Type local:Loc}"')) 'xaml.locType'
Check ($xaml.Contains('MethodName="T"')) 'xaml.locTMethod'
Check ($xaml.Contains('<sys:String>' + $create + '</sys:String>')) 'xaml.locTParameter'

Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
