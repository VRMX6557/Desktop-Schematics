# RED/GREEN harness: Vosk dictation engine must serialize all native calls.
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

$classAt = $src.IndexOf('sealed class VoskDictationEngine', [System.StringComparison]::Ordinal)
$classBody = if ($classAt -ge 0) { MethodBody $src ('sealed class VoskDictationEngine') } else { '' }
Check ($classBody.Length -gt 0) 'vosk.classPresent'

$syncField = $classBody -match 'readonly\s+object\s+\w*Sync\w*'
Check $syncField 'vosk.syncField'

$start = MethodBody $classBody 'public void Start()'
$feed = MethodBody $classBody 'public void Feed(byte[] chunk)'
$finish = MethodBody $classBody 'public string Finish()'
$dispose = MethodBody $classBody 'public void Dispose()'

Check ($start -match 'lock\s*\(\s*\w*Sync\w*\s*\)') 'vosk.startLocked'
Check (($feed -match 'lock\s*\(\s*\w*Sync\w*\s*\)') -and ($feed -match 'AcceptWaveform')) 'vosk.feedLocked'
Check (($finish -match 'lock\s*\(\s*\w*Sync\w*\s*\)') -and ($finish -match 'FinalResult')) 'vosk.finishLocked'
Check (($dispose -match 'lock\s*\(\s*\w*Sync\w*\s*\)') -and ($dispose -match '\.Dispose\(')) 'vosk.disposeLocked'
Check ($finish -match 'recognizer\s*=\s*null') 'vosk.finishClearsRecognizer'
Check ($dispose -match 'recognizer\s*=\s*null') 'vosk.disposeClearsRecognizer'

Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
