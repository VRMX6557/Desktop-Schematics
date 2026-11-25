# RED/GREEN harness: stopping background speech recognition must not block the UI thread.
# Pure ASCII; Russian strings are assembled by U() when needed.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0
$src = Src 'Services.Voice.cs'

function MethodBody([string]$text, [string]$signature) {
  $at = $text.IndexOf($signature, [System.StringComparison]::Ordinal)
  if ($at -lt 0) { return '' }
  $open = $text.IndexOf('{', $at)
  if ($open -lt 0) { return '' }
  $depth = 0
  for ($i = $open; $i -lt $text.Length; $i++) {
    if ($text[$i] -eq '{') { $depth++ }
    elseif ($text[$i] -eq '}') {
      $depth--
      if ($depth -eq 0) { return $text.Substring($open + 1, $i - $open - 1) }
    }
  }
  return ''
}

$classAt = $src.IndexOf('class VoiceTriggerService', [System.StringComparison]::Ordinal)
$classBody = if ($classAt -ge 0) { MethodBody $src 'class VoiceTriggerService' } else { '' }
Check ($classBody.Length -gt 0) 'stop.servicePresent'

$stop = MethodBody $classBody 'public void Stop()'
Check ($stop.Length -gt 0) 'stop.methodPresent'
Check ($stop -match 'engine\.') 'stop.engineReferenced'
Check ($stop -notmatch 'RecognizeAsyncStop') 'stop.noSyncStop'
Check ($stop -match 'RecognizeAsyncCancel') 'stop.asyncCancel'
Check (($stop -match 'RecognizeAsyncCancel') -and ($stop -notmatch 'RecognizeAsyncStop\s*\(\s*\)\s*;')) 'stop.noBlockingCall'
$cancelAt = $stop.IndexOf('RecognizeAsyncCancel')
$disposeAt = $stop.IndexOf('engine.Dispose')
Check (($cancelAt -ge 0) -and ($disposeAt -ge 0) -and ($cancelAt -lt $disposeAt)) 'stop.cancelBeforeDispose'
Check ($stop -match '(?i)non[- ]blocking|UI thread|deadlock') 'stop.reasonDocumented'

Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
