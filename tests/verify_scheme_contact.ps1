$repo = Split-Path -Parent $PSScriptRoot
$root = Join-Path $repo 'Desktop Schematics'
$ErrorActionPreference = 'Stop'
$script:fail = 0
function Check([bool]$ok, [string]$name) {
  if ($ok) { Write-Output ('PASS ' + $name) }
  else { Write-Output ('FAIL ' + $name); $script:fail++ }
}
function ReadText([string]$p) { return [System.IO.File]::ReadAllText($p, [System.Text.Encoding]::UTF8) }
function U([int[]]$codes) {
  $sb = New-Object System.Text.StringBuilder
  foreach ($c in $codes) { [void]$sb.Append([char]$c) }
  return $sb.ToString()
}
function MethodBody([string]$text, [string]$sig) {
  $m = [regex]::Match($text, '\b' + $sig + '\([^)]*\)\s*\{([\s\S]*?)\n        \}')
  if ($m.Success) { return $m.Groups[1].Value }
  return ''
}

$src = ReadText (Join-Path $root 'MainWindow.Scheme.cs')
$settings = ReadText (Join-Path $root 'Settings.cs')
$status = U @(0x041F,0x0440,0x0438,0x0442,0x044F,0x043D,0x0443,0x0442,0x043E,0x0020,0x0434,0x043B,0x044F,0x0020,0x043A,0x0430,0x0441,0x0430,0x043D,0x0438,0x044F,0x003A,0x0020)

$touch = MethodBody $src 'bool AreTouching'
Check ($src.Contains('bool AreTouching(EditableMonitor a, EditableMonitor b)')) 'scheme.touchMethod'
Check ($touch.Contains('a.X == b.X + bw') -and $touch.Contains('b.X == a.X + aw') -and
       $touch.Contains('a.Y == b.Y + bh') -and $touch.Contains('b.Y == a.Y + ah') -and
       $touch.Contains('ovY > 0') -and $touch.Contains('ovX > 0')) 'scheme.touchEdge'

$contact = MethodBody $src 'int\[\] NearestContact'
Check ($src.Contains('int[] NearestContact(EditableMonitor em, List<EditableMonitor> monitors = null)')) 'scheme.contactMethod'
Check ($contact.Contains('RectFits(x, y, w, h, em, monitors)')) 'scheme.contactNoOverlap'

$ensure = MethodBody $src 'bool EnsureAllMonitorsTouch'
Check ($src.Contains('bool EnsureAllMonitorsTouch(List<EditableMonitor> monitors = null)')) 'scheme.ensureMethod'
Check ($ensure.Contains('enabled.Count') -and $ensure.Contains('for (')) 'scheme.ensureBounded'

$drag = MethodBody $src 'void FinishDrag'
Check ($drag.Contains('EnsureAllMonitorsTouch()')) 'scheme.call.finishDrag'
$keys = MethodBody $src 'void Scheme_PreviewKeyDown'
Check ($keys.Contains('EnsureAllMonitorsTouch()')) 'scheme.call.arrowKeys'
# Fix pass (review Important 1/2): targeted position refresh instead of rebuilding
# the whole editor, and precise assertions inside the actual handlers.
Check ($src.Contains('List<EditableMonitor> lastAutoFixedMonitors') -and
       $ensure.Contains('lastAutoFixedMonitors.Add(')) 'scheme.autofixList'

$refresh = MethodBody $src 'bool RefreshEditorPositions'
Check ($src.Contains('bool RefreshEditorPositions(List<EditableMonitor> monitors)') -and
       $refresh.Contains('editorPosBoxes.TryGetValue(') -and
       $refresh.Contains('.Text = ')) 'scheme.refreshHelper'

Check ($keys.Contains('RefreshEditorPositions(lastAutoFixedMonitors)') -and
       -not $keys.Contains('if (chainFixed) BuildEditorPanel();')) 'scheme.call.arrowFixed'

$xLost = [regex]::Match($src, 'xBox\.LostFocus \+= delegate\s*\{([\s\S]*?)\n                \};')
$yLost = [regex]::Match($src, 'yBox\.LostFocus \+= delegate\s*\{([\s\S]*?)\n                \};')
$xBody = if ($xLost.Success) { $xLost.Groups[1].Value } else { '' }
$yBody = if ($yLost.Success) { $yLost.Groups[1].Value } else { '' }
Check ($xBody.Contains('RefreshEditorPositions(lastAutoFixedMonitors)') -and
       $yBody.Contains('RefreshEditorPositions(lastAutoFixedMonitors)') -and
       -not $xBody.Contains('BuildEditorPanel(); return;') -and
       -not $yBody.Contains('BuildEditorPanel(); return;')) 'scheme.call.positionFixed'

Check ($src.Contains($status) -and $settings.Contains($status)) 'scheme.statusLocalized'

Write-Output ('CONTACT_FAIL=' + $script:fail)
exit $script:fail
