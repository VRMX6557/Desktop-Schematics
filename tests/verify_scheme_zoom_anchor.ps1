. "$PSScriptRoot\Verify-Lib.ps1"

# Cursor-anchored scheme zoom: source-level harness (ASCII-only .ps1).
$scheme = Src 'MainWindow.Scheme.cs'

function MethodBody([string]$src, [string]$sig) {
  $m = [regex]::Match($src, '\b' + $sig + '\([^)]*\)\s*\{([\s\S]*?)\n        \}')
  if ($m.Success) { return $m.Groups[1].Value }
  return ''
}

$wheel = MethodBody $scheme 'SchemeCanvas_MouseWheel'
$open = MethodBody $scheme 'OpenSchemeInEditor'
$current = MethodBody $scheme 'CurrentScale'
$render = MethodBody $scheme 'RenderScheme'
$refresh = MethodBody $scheme 'BtnRefreshScheme_Click'

# 1. Anchor the point under the cursor: oldScale before, pan after, shared padding.
$anchorOk = $scheme.Contains('const double SchemeZoomPadding = 20') -and
  $wheel.Contains('oldScale = CurrentScale()') -and
  $wheel.Contains('oldScale <= 0.000001') -and
  $wheel.Contains('wx = (p.X - SchemeZoomPadding - schemePanX) / oldScale') -and
  $wheel.Contains('wy = (p.Y - SchemeZoomPadding - schemePanY) / oldScale') -and
  $wheel.Contains('newScale = CurrentScale()') -and
  $wheel.Contains('schemePanX = p.X - SchemeZoomPadding - wx * newScale') -and
  $wheel.Contains('schemePanY = p.Y - SchemeZoomPadding - wy * newScale') -and
  ($wheel.IndexOf('oldScale = CurrentScale()') -lt $wheel.IndexOf('newScale = CurrentScale()')) -and
  $current.Contains('SchemeZoomPadding * 2') -and
  $render.Contains('SchemeZoomPadding')
Check $anchorOk 'zoom.anchor'

# 2. Normalized wheel step and preserved zoom range.
$deltaOk = $wheel.Contains('Math.Pow(1.12,') -and
  $wheel.Contains('e.Delta / 120.0') -and
  $wheel.Contains('Math.Max(-2.0, Math.Min(2.0,') -and
  $wheel.Contains('Math.Max(0.15, Math.Min(8.0, schemeZoomFactor * k))')
Check $deltaOk 'zoom.wheelDelta'

# 3. Reset view on scheme load, but not on the Current button.
$resetPos = $open.IndexOf('schemeZoomFactor = 1.0')
$renderPos = $open.IndexOf('RenderScheme()')
$resetOk = $resetPos -ge 0 -and $renderPos -ge 0 -and $resetPos -lt $renderPos -and
  $open.Contains('schemePanX = 0') -and $open.Contains('schemePanY = 0') -and
  -not $refresh.Contains('schemeZoomFactor = 1.0')
Check $resetOk 'zoom.resetOnLoad'

Finalize
