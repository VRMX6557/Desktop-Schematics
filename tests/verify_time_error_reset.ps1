$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')

# RED/GREEN harness: time validation error must clear on every input change.
# Pure ASCII: Russian literals are assembled from Unicode code points by U().
$fail = 0
function Check([bool]$ok, [string]$name) {
  if ($ok) { Write-Output ('PASS ' + $name) }
  else { Write-Output ('FAIL ' + $name); $script:fail++ }
}
function ReadText([string]$name) {
  $p = Join-Path (Join-Path $repo 'Desktop Schematics') $name
  if (Test-Path -LiteralPath $p) { return (Get-Content -LiteralPath $p -Raw -Encoding UTF8) }
  return ''
}
function U([int[]]$codes) {
  $sb = New-Object System.Text.StringBuilder
  foreach ($c in $codes) { [void]$sb.Append([char]$c) }
  return $sb.ToString()
}
function BlockAfter([string]$text, [string]$marker) {
  $i = $text.IndexOf($marker)
  if ($i -lt 0) { return '' }
  $open = $text.IndexOf('{', $i)
  if ($open -lt 0) { return '' }
  $depth = 0
  for ($j = $open; $j -lt $text.Length; $j++) {
    $c = $text[$j]
    if ($c -eq '{') { $depth++ }
    elseif ($c -eq '}') {
      $depth--
      if ($depth -eq 0) { return $text.Substring($open + 1, $j - $open - 1) }
    }
  }
  return ''
}

$code = ReadText 'EventDialog.xaml.cs'
$settings = ReadText 'Settings.cs'

# Russian strings from code points (no non-ASCII bytes in this file).
$oldText = U @(0x041D,0x0435,0x0434,0x043E,0x043F,0x0443,0x0441,0x0442,0x0438,0x043C,0x044B,0x0439,0x0020,0x0444,0x043E,0x0440,0x043C,0x0430,0x0442,0x0020,0x0432,0x0440,0x0435,0x043C,0x0435,0x043D,0x0438)
$newHint = U @(0x0412,0x0440,0x0435,0x043C,0x044F,0x0020,0x0427,0x0427,0x003A,0x041C,0x041C,0x003A,0x0020,0x0447,0x0430,0x0441,0x0020,0x0030,0x2013,0x0032,0x0033,0x002C,0x0020,0x043C,0x0438,0x043D,0x0443,0x0442,0x044B,0x0020,0x0030,0x2013,0x0035,0x0039)

# --- 1. ClearTimeError() exists, is private, and clears both labels ---
$clear = BlockAfter $code 'void ClearTimeError()'
Check ($code.Contains('void ClearTimeError()')) 'timeReset.method.declared'
Check (-not [regex]::IsMatch($code, '(public|protected|internal)\s+void ClearTimeError')) 'timeReset.method.private'
Check ($clear.Contains('TimeErrorText.Visibility = Visibility.Collapsed')) 'timeReset.method.collapse'
Check ($clear.Contains('TimeErrorText.Text = "";')) 'timeReset.method.textCleared'
Check ($clear.Contains('SetError("");')) 'timeReset.method.setError'

# --- 2. Every schedule input resets the error; the repeat guard stays intact ---
$hour = BlockAfter $code 'void HourCombo_TextChanged'
$minute = BlockAfter $code 'void MinuteCombo_TextChanged'
Check ($hour.Contains('ClearTimeError();')) 'timeReset.hourTextChanged'
Check ($minute.Contains('ClearTimeError();')) 'timeReset.minuteTextChanged'
Check ($code.Contains('HourCombo.TextChanged += HourCombo_TextChanged;') -and
       $code.Contains('MinuteCombo.TextChanged += MinuteCombo_TextChanged;')) 'timeReset.textChangedSubscribed'
$doubleClick = BlockAfter $code 'void TimeList_MouseDoubleClick'
Check ($doubleClick.Contains('ClearTimeError();')) 'timeReset.timeListDoubleClick'
$repeat = BlockAfter $code 'void RepeatCombo_SelectionChanged'
Check ($repeat.Contains('ClearTimeError();')) 'timeReset.repeatChanged'
$mode = BlockAfter $code 'void ModeCombo_SelectionChanged'
Check ($mode.Contains('ClearTimeError();')) 'timeReset.modeChanged'
$once = BlockAfter $code 'void OnceDatePicker_SelectedDateChanged'
Check ($once.Contains('ClearTimeError();')) 'timeReset.onceDateChanged'
Check ($code.Contains('if (WeekdaysPanel == null || OnceDatePicker == null || RepeatCombo == null || OnceHint == null) return;')) 'timeReset.repeatGuard'

# --- 3. Localization: new hint added, old key retained ---
Check ($settings.Contains('En["' + $newHint + '"]')) 'timeReset.loc.newHint'
Check ($settings.Contains('En["' + $oldText + '"]')) 'timeReset.loc.oldKept'

# --- 4. Displayed message uses the hint, not the sticky legacy text ---
Check ($code.Contains('Loc.T("' + $newHint + '")')) 'timeReset.message.hintUsed'
$add = BlockAfter $code 'void AddTimeButton_Click'
Check (-not $add.Contains('Loc.T("' + $oldText + '")')) 'timeReset.message.noLegacyInAdd'
Check ($add.Contains('TimeErrorText.Visibility = Visibility.Visible') -and
       $add.Contains('TimeErrorText.Visibility = Visibility.Collapsed')) 'timeReset.message.addToggle'
Check ($code.Contains('Loc.T("' + $oldText + '")')) 'timeReset.message.legacyCallKept'

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
exit $(if ($fail -eq 0) { 0 } else { 1 })
