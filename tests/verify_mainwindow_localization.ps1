# RED/GREEN harness: MainWindow partials must not pass raw Russian literals to UI.
# Pure ASCII; Russian strings are assembled by U() when needed.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0
$src = try { Src 'MainWindow' } catch { '' }
if (-not $src) { $src = '' }

# Quote-aware extraction of a call argument or assignment expression.
function ExtractRegion([string]$text, [int]$start) {
  $len = $text.Length
  $i = $start
  $depth = 0
  $inStr = $false
  $esc = $false
  while ($i -lt $len) {
    $ch = $text[$i]
    if ($inStr) {
      if ($esc) { $esc = $false }
      elseif ($ch -eq '\') { $esc = $true }
      elseif ($ch -eq '"') { $inStr = $false }
      $i++
      continue
    }
    if ($ch -eq '"') { $inStr = $true; $i++; continue }
    if ($ch -eq '(') { $depth++ }
    elseif ($ch -eq ')') {
      $depth--
      if ($depth -le 0) { return $text.Substring($start, $i - $start + 1) }
    }
    elseif ($ch -eq ';' -and $depth -eq 0) { return $text.Substring($start, $i - $start) }
    $i++
  }
  return $text.Substring($start)
}

$markers = @(
  'SetStatus\s*\(',
  'Warn\s*\(',
  'LogUi\s*\(',
  '(?:Themed)?MessageBox\.Show\s*\(',
  '(?:SchemeHint|IconPreviewHint|WindowDetails|IconDetails|WindowPreviewHint|SchemeZoomLabel|ProfilePreviewCaptionText)\.Text\s*=',
  '\bTitle\s*=',
  '\bToolTip\s*=',
  '\bContent\s*=',
  '\bHeader\s*=',
  '\bText\s*='
)

$raw = @()
foreach ($pattern in $markers) {
  foreach ($m in [regex]::Matches($src, $pattern)) {
    $open = $m.Index
    if ($m.Value.EndsWith('(')) {
      $open = $m.Index + $m.Value.Length - 1
    }
    $region = ExtractRegion $src $open
    foreach ($lit in [regex]::Matches($region, '"((?:[^"\\]|\\.)*)"')) {
      $value = $lit.Groups[1].Value
      if ($value -notmatch '[\u0400-\u04FF]') { continue }
      $before = $region.Substring(0, $lit.Index)
      if ($before -match '(Loc\.(T|Msg)\(\s*)$') { continue }
      $raw += $value
    }
  }
}

Check ($raw.Count -eq 0) ('localization.noRawUiLiterals (found ' + $raw.Count + ')')
if ($raw.Count -gt 0) {
  $uniq = @($raw | Sort-Object -Unique | Select-Object -First 12)
  foreach ($s in $uniq) { Write-Output ('RAW ' + $s) }
}

$plain = [regex]::Matches($src, '(?<!Themed)(?<!Windows\.)MessageBox\.Show\(').Count
$themed = [regex]::Matches($src, 'ThemedMessageBox\.Show\(').Count
Check ($plain -eq 0) ('localization.noPlainMessageBox (found ' + $plain + ')')
Check ($themed -ge 17) ('localization.themedMessageBoxCalls (' + $themed + ')')

$choose = U (1042,1099,1073,1077,1088,1080,1090,1077,32,1087,1088,1086,1092,1080,1083,1100,46)
$ready = U (1043,1086,1090,1086,1074,1086,46)
$updated = U (1057,1093,1077,1084,1072,32,1086,1073,1085,1086,1074,1083,1077,1085,1072,32,40)
$chooseCalls = [regex]::Matches($src, [regex]::Escape('Warn(Loc.T("' + $choose + '"))')).Count
Check ($chooseCalls -ge 5) ('localization.profileChooseWrapped (' + $chooseCalls + ')')
$readyCalls = [regex]::Matches($src, [regex]::Escape('Loc.T("' + $ready + '")')).Count
Check ($readyCalls -ge 3) ('localization.readyWrapped (' + $readyCalls + ')')
Check ($src.Contains('Loc.T("' + $updated + '")')) 'localization.schemeUpdatedWrapped'

Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
