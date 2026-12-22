# Drag of a scheme monitor must keep the box under the cursor when the view is panned.
# RenderScheme() adds schemePanX/Y to the box position; SchemeBorder_MouseMove()
# must use the very same formula, otherwise the box jumps off the cursor.
$repo = Split-Path -Parent $PSScriptRoot
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$fail = 0

$src = Src 'MainWindow.Scheme.cs'

function MethodBody([string]$text, [string]$from, [string]$to) {
  $i = $text.IndexOf($from)
  if ($i -lt 0) { return '' }
  $j = $text.IndexOf($to, $i)
  if ($j -lt 0) { return $text.Substring($i) }
  return $text.Substring($i, $j - $i)
}

$render = MethodBody $src 'void RenderScheme()' '// --- drag ---'
$move   = MethodBody $src 'void SchemeBorder_MouseMove' 'void SchemeBorder_MouseLeftButtonUp'

Check ($render.Contains('(em.X - minX) * scale + SchemeZoomPadding + schemePanX')) 'dragPan.renderFormulaX'
Check ($render.Contains('(em.Y - minY) * scale + SchemeZoomPadding + schemePanY')) 'dragPan.renderFormulaY'

Check ($move.Contains('(nx - dragMinX) * scale + SchemeZoomPadding + schemePanX')) 'dragPan.moveFormulaX'
Check ($move.Contains('(ny - dragMinY) * scale + SchemeZoomPadding + schemePanY')) 'dragPan.moveFormulaY'
Check (-not $move.Contains('* scale + 20')) 'dragPan.noStaleLiteral'

Check ($move.Contains('(p.X - dragStart.X) / scale')) 'dragPan.cursorDeltaX'
Check ($move.Contains('(p.Y - dragStart.Y) / scale')) 'dragPan.cursorDeltaY'

Finalize
