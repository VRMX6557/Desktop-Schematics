# RED/GREEN harness: item 8 localization (flow E).
# Pure ASCII; Russian strings are assembled by U() from Unicode code points.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0
$root = Split-Path -Parent $PSScriptRoot
$dir = Join-Path $root 'Desktop Schematics'

$file = Join-Path $dir 'ThemedMessageBox.cs'
Check (Test-Path -LiteralPath $file) 'tmb.fileExists'
$src = ''
if (Test-Path -LiteralPath $file) { $src = ReadText $file }
Check ($src.Contains('public sealed class ThemedMessageBox : Window')) 'tmb.sealedWindow'
Check ($src.Contains('SetResourceReference(Window.BackgroundProperty')) 'tmb.themeBackground'
Check ($src.Contains('"WindowBg"')) 'tmb.windowBgKey'
Check ($src.Contains('Localizer.Apply(this)')) 'tmb.localizer'
Check ($src.Contains('SizeToContent = SizeToContent.WidthAndHeight')) 'tmb.sizeToContent'
Check ($src.Contains('ResizeMode = ResizeMode.NoResize')) 'tmb.noResize'
Check ($src.Contains('ShowInTaskbar = false')) 'tmb.noTaskbar'
Check ([regex]::IsMatch($src, 'static\s+\w+\s+Show\s*\(\s*Window\s+owner\s*,\s*string\s+message\s*,\s*string\s+title\s*,\s*MessageBoxButton\s+buttons\s*,\s*MessageBoxImage\s+image')) 'tmb.showOwner'
Check ([regex]::IsMatch($src, 'static\s+\w+\s+Show\s*\(\s*string\s+message\s*,\s*string\s+title\s*,\s*MessageBoxButton\s+buttons\s*,\s*MessageBoxImage\s+image')) 'tmb.showNoOwner'
foreach ($b in @('MessageBoxButton.OK', 'MessageBoxButton.OKCancel', 'MessageBoxButton.YesNo', 'MessageBoxButton.YesNoCancel')) {
  Check ($src.Contains($b)) ('tmb.button.' + $b)
}
foreach ($k in @((U(@(0x041E,0x041A))), (U(@(0x041E,0x0442,0x043C,0x0435,0x043D,0x0430))), (U(@(0x0414,0x0430))), (U(@(0x041D,0x0435,0x0442))))) {
  Check ($src.Contains('Loc.T(' + '"' + $k + '"' + ')')) ('tmb.caption.' + $k.Length)
}
# Enter must never pick a destructive answer: safe button is the default one.
$no = U(@(0x041D,0x0435,0x0442))
$yes = U(@(0x0414,0x0430))
$cancel = U(@(0x041E,0x0442,0x043C,0x0435,0x043D,0x0430))
Check ($src.Contains('MakeButton(Loc.T("' + $no + '"), MessageBoxResult.No, true, true)')) 'tmb.safeDefaultYesNo'
Check ($src.Contains('MakeButton(Loc.T("' + $yes + '"), MessageBoxResult.Yes, false, false)')) 'tmb.destructiveNotDefault'
Check ($src.Contains('MakeButton(Loc.T("' + $cancel + '"), MessageBoxResult.Cancel, false, true)') -or $src.Contains('MakeButton(Loc.T("' + $cancel + '"), MessageBoxResult.Cancel, true, true)')) 'tmb.safeDefaultCancel'
$csproj = ReadText (Join-Path $dir 'MonitorPresets.csproj')
Check ($csproj.Contains('<Compile Include="ThemedMessageBox.cs" />')) 'tmb.compiled'

# E-owned files: no bare MessageBox.Show( (ThemedMessageBox.Show contains the substring).
$owned = @('App.xaml.cs', 'Events.cs', 'AboutDialog.xaml.cs', 'EventDialog.xaml.cs',
           'HotkeyDialog.xaml.cs', 'ProfileDialog.xaml.cs', 'WindowPickerDialog.xaml.cs',
           'RenameDialog.cs', 'ShotViewer.cs', 'ShotViewer.Compare.cs')
$total = 0
foreach ($f in $owned) {
  $t = ''
  try { $t = ReadText (Join-Path $dir $f) } catch { }
  $plain = [regex]::Matches($t, '(?<!Themed)MessageBox\.Show\(')
  Check ($plain.Count -eq 0) ('tmb.noPlain.' + $f)
  $total += ([regex]::Matches($t, 'ThemedMessageBox\.Show\(')).Count
}
Check ($total -ge 9) 'tmb.convertedAtLeastNine'
Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
