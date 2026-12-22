# RED/GREEN harness: task G1 - binding-safe Localizer.Apply.
# Pure ASCII; Russian strings are assembled by U() when needed.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0

function MethodBody([string]$text, [string]$signature) {
  $start = $text.IndexOf($signature)
  if ($start -lt 0) { return '' }
  $open = $text.IndexOf('{', $start)
  if ($open -lt 0) { return '' }
  $depth = 0
  for ($i = $open; $i -lt $text.Length; $i++) {
    if ($text[$i] -eq '{') { $depth++ }
    elseif ($text[$i] -eq '}') {
      $depth--
      if ($depth -eq 0) { return $text.Substring($open, $i - $open + 1) }
    }
  }
  return ''
}

$settings = Src 'Settings.cs'
$localizer = MethodBody $settings 'public static class Localizer'
$apply = MethodBody $settings 'public static void Apply(DependencyObject root)'
$translate = MethodBody $settings 'static void Translate(DependencyObject o)'

Check ($localizer.Length -gt 0) 'binding.localizerFound'
Check ($apply.Length -gt 0) 'binding.applyBodyFound'
Check ($translate.Length -gt 0) 'binding.translateBodyFound'
Check ($settings.Contains('public static void Apply(DependencyObject root)')) 'binding.applySignatureKept'

# Guard helper must consult BindingOperations before any localized assignment.
Check ($localizer.Contains('GetBindingExpression')) 'binding.usesBindingOperations'
Check ([regex]::IsMatch($localizer, 'HasBinding\s*\(\s*DependencyObject\s+\w+\s*,\s*DependencyProperty\s+\w+\s*\)')) 'binding.hasBindingHelper'

# Every localized string property is guarded, and the guard precedes the write.
$props = @(
  @('TextBlock.TextProperty', 'tb', 'tb.Text = Loc.T('),
  @('Run.TextProperty', 'run', 'run.Text = Loc.T('),
  @('Label.ContentProperty', 'label', 'label.Content = Loc.T('),
  @('Button.ContentProperty', 'btn', 'btn.Content = Loc.T('),
  @('CheckBox.ContentProperty', 'cb', 'cb.Content = Loc.T('),
  @('ComboBoxItem.ContentProperty', 'ci', 'ci.Content = Loc.T('),
  @('MenuItem.HeaderProperty', 'mi', 'mi.Header = Loc.T('),
  @('TabItem.HeaderProperty', 'ti', 'ti.Header = Loc.T('),
  @('Window.TitleProperty', 'win', 'win.Title = Loc.T('),
  @('ToolTip.ContentProperty', 'tt', 'tt.Content = Loc.T('),
  @('ContentPresenter.ContentProperty', 'cp', 'cp.Content = Loc.T(')
)
foreach ($p in $props) {
  $dp = $p[0]
  $var = $p[1]
  $assignAt = $translate.IndexOf($p[2])
  $pattern = '(?:HasBinding|GetBindingExpression)\s*\(\s*' + $var + '\s*,\s*' + [regex]::Escape($dp) + '\s*\)'
  $guard = [regex]::Match($translate, $pattern)
  Check ($assignAt -ge 0) ('binding.assign.' + $dp)
  Check ($guard.Success -and $assignAt -ge 0 -and $guard.Index -lt $assignAt) ('binding.guardBeforeAssign.' + $dp)
}

# ToolTipService string tooltips are set outside the visual tree as well.
Check ([regex]::IsMatch($translate, '(?:HasBinding|GetBindingExpression)\s*\(\s*o\s*,\s*ToolTipService\.ToolTipProperty\s*\)')) 'binding.guard.ToolTipService.ToolTipProperty'

# Visited set prevents cycles (ToolTip.Content <-> owner) and repeated walks.
Check ($apply.Contains('HashSet<DependencyObject>')) 'binding.visitedSet'
Check ([regex]::IsMatch($localizer, 'visited\.Add\(root\)')) 'binding.visitedRoot'
Check (([regex]::Matches($localizer, 'visited\.Add\(')).Count -ge 3) 'binding.visitedEverywhere'
Check (([regex]::Matches($localizer, ',\s*visited\s*\)')).Count -ge 3) 'binding.visitedRecursion'

# Localization still goes through Loc.T; the En map is untouched by G1.
$locCalls = ([regex]::Matches($translate, 'Loc\.T\(')).Count
Check ($locCalls -ge 10) ('binding.locTKept (' + $locCalls + ')')
Check ($settings.Contains('En[')) 'binding.enMapKept'

$inlinesDirect = [regex]::IsMatch($translate, 'foreach\s*\([^)]*\bInline\b[^)]*\bin\s+[^)]*tb\.Inlines')
Check (-not $inlinesDirect) 'localizer.inlinesSnapshotNoDirectForeach'
$inlinesSnapshot = [regex]::IsMatch($translate, 'new\s+List\s*<\s*Inline\s*>\s*\(\s*tb\.Inlines\s*\)') -or [regex]::IsMatch($translate, 'tb\.Inlines\.ToArray\s*\(')
Check ($inlinesSnapshot) 'localizer.inlinesMaterialized'
Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
