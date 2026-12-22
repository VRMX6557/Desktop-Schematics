# Applying a 90/270 rotation must send swapped Width/Height to native ChangeDisplaySettingsEx.
# The verification step must also compare the reported orientation, or a failed
# rotation is falsely reported as success.
$repo = Split-Path -Parent $PSScriptRoot
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$fail = 0

$src = Src 'Services.Monitors.cs'

function MethodBody([string]$text, [string]$from, [string]$to) {
  $i = $text.IndexOf($from)
  if ($i -lt 0) { return '' }
  $j = $text.IndexOf($to, $i)
  if ($j -lt 0) { return $text.Substring($i) }
  return $text.Substring($i, $j - $i)
}

$argsBody = MethodBody $src 'public static string BuildSetMonitorsArgs' '// Ta zhe proverka'
$layoutBody = MethodBody $src 'static bool LayoutOk' 'return true;'

Check ($src.Contains('public static string BuildSetMonitorsArgs(')) 'applyArg.method'
Check ($argsBody.Contains('if (orient == 1 || orient == 3)')) 'applyArg.swapCondition'
Check ($argsBody.Contains('width = height') -and $argsBody.Contains('height = t')) 'applyArg.swapAxes'
Check ($argsBody.Contains('Append(width)') -and $argsBody.Contains('Append(height)')) 'applyArg.swappedInArgs'
Check ($layoutBody.Contains('int.TryParse(mi.OrientIndex')) 'applyArg.layoutParseOrient'
Check ($layoutBody.Contains('gotOrient != wantOrient')) 'applyArg.layoutCompareOrient'
Check (-not $argsBody.Contains('mi.Width = ') -and -not $argsBody.Contains('mi.Height = ')) 'applyArg.noInfoMutation'
Check (-not $src.Contains('em.Info.Width = ') -and -not $src.Contains('em.Info.Height = ')) 'applyArg.noDataChange'

Finalize
