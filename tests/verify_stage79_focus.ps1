. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$fail = 0

# Stage 79 / variant A: one 2px Accent focus ring everywhere and dialog focus return.
$common = Src 'Themes/Common.xaml'
$main = Src 'MainWindow.xaml'

Check ($common.Contains('x:Key="FocusVisualBorder"') -and $common.Contains('BorderBrush="{DynamicResource Accent}"') -and $common.Contains('BorderThickness="2"')) 'focus.ringDefinition'
Check (-not $main.Contains('FocusVisualStyle="{x:Null}"')) 'focus.noNullVisual'

function StyleBlock([string]$text, [string]$target) {
  $m = [regex]::Match($text, '(?s)<Style TargetType="' + [regex]::Escape($target) + '">(.*?)(?=\n    <Style |\z)')
  return $m.Groups[1].Value
}
foreach ($t in @('Button', 'CheckBox', 'TextBox', 'ComboBox', 'TabItem', 'MenuItem', 'Slider', '{x:Type DatePicker}')) {
  $block = StyleBlock $common $t
  Check ($block.Length -gt 0 -and $block.Contains('FocusVisualStyle')) ('focus.' + $t)
}

$helper = Join-Path (Split-Path -Parent $PSScriptRoot) 'Desktop Schematics\DialogFocus.cs'
Check (Test-Path -LiteralPath $helper) 'focus.helperExists'
$helperSrc = if (Test-Path -LiteralPath $helper) { ReadText $helper } else { '' }
Check ($helperSrc.Contains('class DialogFocus') -and $helperSrc.Contains('Keyboard.FocusedElement') -and $helperSrc.Contains('.Focus()')) 'focus.helperLogic'
Check ($helperSrc.Contains('public static void Init(Window window, FrameworkElement initial)')) 'focus.initialHelper'
Check ((Src 'HotkeyDialog.xaml.cs').Contains('DialogFocus.Init(this, ComboText);') -and (Src 'EventDialog.xaml.cs').Contains('DialogFocus.Init(this, TypeCombo);')) 'focus.initialCalls'

foreach ($d in @('HotkeyDialog.xaml.cs', 'EventDialog.xaml.cs', 'ProfileDialog.xaml.cs', 'RenameDialog.cs', 'WindowPickerDialog.xaml.cs', 'ImportDialog.cs', 'AboutDialog.xaml.cs', 'ShotViewer.cs')) {
  Check ((Src $d).Contains('DialogFocus.Remember(this)')) ('focus.dialog.' + $d)
}

Write-Output ('HARNESS_FAIL=' + $fail)
exit $fail
