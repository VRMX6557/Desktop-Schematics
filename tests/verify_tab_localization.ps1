# RED/GREEN harness: deferred localization on tab switch and scheme context menu.
# Pure ASCII; Russian strings are assembled by U() in callers when needed.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0

$scheme = ''
try { $scheme = Src 'MainWindow.Scheme.cs' } catch { }
Check ($scheme.Length -gt 0) 'tab.schemeFileRead'

# Extract a method body by matching braces, ignoring string and char literals.
function MethodBody([string]$text, [string]$signature) {
  $start = $text.IndexOf($signature)
  if ($start -lt 0) { return '' }
  $open = $text.IndexOf('{', $start)
  if ($open -lt 0) { return '' }
  $depth = 0
  $inStr = $false
  $inChar = $false
  $esc = $false
  for ($i = $open; $i -lt $text.Length; $i++) {
    $ch = $text[$i]
    if ($inStr) {
      if ($esc) { $esc = $false }
      elseif ($ch -eq '\') { $esc = $true }
      elseif ($ch -eq '"') { $inStr = $false }
      continue
    }
    if ($inChar) {
      if ($esc) { $esc = $false }
      elseif ($ch -eq '\') { $esc = $true }
      elseif ($ch -eq "'") { $inChar = $false }
      continue
    }
    if ($ch -eq '"') { $inStr = $true; continue }
    if ($ch -eq "'") { $inChar = $true; continue }
    if ($ch -eq '{') { $depth++ }
    elseif ($ch -eq '}') {
      $depth--
      if ($depth -eq 0) { return $text.Substring($open, $i - $open + 1) }
    }
  }
  return $text.Substring($open)
}

$tab = MethodBody $scheme 'void MainTabs_SelectionChanged('
Check ($tab.Length -gt 0) 'tab.methodFound'

# DispatcherPriority.Loaded needs this using in this particular source file.
Check ($scheme.Contains('using System.Windows.Threading;')) 'tab.threadingUsing'

# The deferred call must survive all early returns and run after the tab content
# has been realized in the visual tree.
$deferred = [regex]::IsMatch($tab,
  'Dispatcher\.BeginInvoke\s*\(\s*DispatcherPriority\.Loaded\s*,\s*new\s+Action\s*\(\s*delegate\s*\{\s*Localizer\.Apply\(this\)\s*;\s*\}\s*\)\s*\)')
Check $deferred 'tab.deferredApply'

$guard = $tab.IndexOf('e.OriginalSource != MainTabs')
$call = $tab.IndexOf('Dispatcher.BeginInvoke')
$guardReturn = $tab.IndexOf('return;', [Math]::Max($guard, 0))
$ret = $tab.IndexOf('return;', $guardReturn + 'return;'.Length)
Check ($guard -ge 0 -and $call -gt $guard) 'tab.afterBubbledGuard'
Check ($call -ge 0 -and ($ret -lt 0 -or $call -lt $ret)) 'tab.beforeEarlyReturns'

# Setter.Value translation must stay in the constructor of MainWindow.xaml.cs.
$xaml = ''
try { $xaml = Src 'MainWindow.xaml.cs' } catch { }
foreach ($list in @('ProfilesList', 'IconList', 'WindowList')) {
  Check ($xaml.Contains('LocalizeItemContainerToolTip(' + $list + ')')) ('tab.setterTooltip.' + $list)
}
Check ($xaml.Contains('setter.Value = Loc.T(')) 'tab.setterValueLocT'

# Context menu is a logical child: it is not in the visual tree before Opened.
$menu = MethodBody $scheme 'void SchemeContextMenu_Opened('
Check ($menu.Length -gt 0) 'tab.menuMethodFound'
Check ([regex]::IsMatch($menu, 'Localizer\.Apply\s*\(\s*menu\s*\)')) 'tab.menuApply'
$apply = $menu.IndexOf('Localizer.Apply(')
$measure = $menu.IndexOf('ContextMenu_Opened(')
Check ($apply -ge 0 -and $measure -ge 0 -and $apply -lt $measure) 'tab.menuApplyBeforeMeasure'

Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
