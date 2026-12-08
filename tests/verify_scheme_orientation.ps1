# A rotated monitor must be drawn with swapped axes on the scheme.
# Effective size is taken from the editable OrientIndex, not from saved data.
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
$scale = MethodBody $src 'double CurrentScale()' 'void SchemeCanvas_MouseWheel'

Check ($src.Contains('static Size SchemeSizeOf(EditableMonitor em)')) 'orientation.helper'
Check ($src.Contains('em.OrientIndex == 1 || em.OrientIndex == 3')) 'orientation.helperAxes'
$ci = $src.IndexOf('cbo.SelectionChanged')
$combo = if ($ci -lt 0) { '' } else { $src.Substring($ci, [Math]::Min(200, $src.Length - $ci)) }

Check ($render.Contains('SchemeSizeOf(em)')) 'orientation.renderUsesHelper'
Check (-not $render.Contains('em.Info.Width * scale')) 'orientation.noRawWidth'
Check (-not $render.Contains('em.Info.Height * scale')) 'orientation.noRawHeight'
Check ($scale.Contains('SchemeSizeOf(m).Width')) 'orientation.scaleUsesHelperX'
Check ($scale.Contains('SchemeSizeOf(m).Height')) 'orientation.scaleUsesHelperY'
Check (-not $src.Contains('DisplayOrientation = em.OrientIndex')) 'orientation.noDataChange'

# Task 2: unapplied rotation redraws immediately, and a gray edge-corner marker is drawn.
Check ($combo.Contains('RenderScheme()')) 'orientation.comboRedraw'
Check ($render.Contains('System.Windows.Shapes.Path')) 'orientation.markerShape'
Check ($render.Contains('Stroke = new SolidColorBrush(Colors.Gray)')) 'orientation.markerColor'
Check (-not $render.Contains('Fill = new SolidColorBrush(Colors.Gray)')) 'orientation.markerNoFill'
Check ($render.Contains('StrokeThickness = 2')) 'orientation.markerStroke'
Check ($render.Contains('PenLineCap.Round')) 'orientation.markerCaps'
Check ($render.Contains('PenLineJoin.Round')) 'orientation.markerJoin'
Check ($render.Contains('M0,6 L6,0 L12,6')) 'orientation.markerTop'
Check ($render.Contains('M6,0 L12,6 L6,12')) 'orientation.markerRight'
Check ($render.Contains('M0,6 L6,12 L12,6')) 'orientation.markerBottom'
Check ($render.Contains('M6,0 L0,6 L6,12')) 'orientation.markerLeft'
Check ($render.Contains('Margin = new Thickness(3)')) 'orientation.markerInset'
Check (-not $render.Contains('" + em.OrientIndex')) 'orientation.noAngleText'

Finalize
