# Scheme card + inner label must show effective size; rotated 90/270 must not be
# swapped twice. Windows already reports dmPelsWidth/dmPelsHeight rotation-swapped
# (dmDisplayOrientation=1 -> 1080x1920) and orientation separately, so SchemeSizeOf
# must undo the captured rotation first, then apply the editable OrientIndex once.
# Pure ASCII; no GUI; no Apply.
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

$size = MethodBody $src 'static Size SchemeSizeOf(EditableMonitor em)' 'double CurrentScale()'
$render = MethodBody $src 'void RenderScheme()' '// --- drag ---'

# SchemeSizeOf contract preserved.
Check ($src.Contains('static Size SchemeSizeOf(EditableMonitor em)')) 'rot.helperKept'
Check ($size.Contains('em.OrientIndex == 1 || em.OrientIndex == 3')) 'rot.editableSwap'
Check ($size.Contains('em.Info.Width') -and $size.Contains('em.Info.Height')) 'rot.readsInfoSize'
Check ($size.Contains('new Size(0, 0)')) 'rot.nullGuard'

# Root-cause fix: do not double-swap an already rotated em.Info; undo captured orientation first.
Check ($size.Contains('em.Info.OrientIndex')) 'rot.undoCapturedRotation'
Check (($size.Split('em.OrientIndex == 1 || em.OrientIndex == 3').Count - 1) -ge 1) 'rot.applyEditableOnce'

# Monitor data must not be mutated.
Check (-not $size.Contains('em.Info.Width = ') -and -not $size.Contains('em.Info.Height = ')) 'rot.noMutation'

# Rendering uses effective size for both the card and the inner label.
Check ($render.Contains('SchemeSizeOf(em)')) 'rot.renderUsesHelper'
Check ($render.Contains('emSize.Width * scale')) 'rot.cardWidth'
Check ($render.Contains('emSize.Height * scale')) 'rot.cardHeight'
Check ($render.Contains('emSize.Width + "x" + emSize.Height')) 'rot.labelEffective'
Check (-not $render.Contains('em.Info.Width * scale') -and -not $render.Contains('em.Info.Height * scale')) 'rot.noRawSize'

# Editor resolution stays unswapped; apply path untouched.
Check ($src.Contains('string curRes = em.Info.Width + "' + [char]0x00D7 + '" + em.Info.Height')) 'rot.editorResolutionRaw'
Check ($src.Contains('emLocal.OrientIndex = cbo.SelectedIndex; RenderScheme();')) 'rot.comboRedraw'

Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
