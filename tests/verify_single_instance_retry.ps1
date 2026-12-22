$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')

# RED/GREEN harness: a second launch must wait for a closing instance.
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

$code = ReadText 'App.xaml.cs'
$settings = ReadText 'Settings.cs'
$startup = BlockAfter $code 'void App_Startup'

# Bounded wait constants (short enough for a double-click, long enough for shutdown).
Check ($code.Contains('const int MutexWaitStepMs = 400;')) 'singleInstance.waitStep'
Check ($code.Contains('const int MutexWaitAttempts = 25;')) 'singleInstance.waitAttempts'

# Mutex must be acquired with a bounded WaitOne instead of a one-shot owner request.
Check ($code.Contains('new Mutex(false, MutexName, out createdNew)')) 'singleInstance.mutexDeferred'
Check ($startup.Contains('for (int attempt = 0; attempt < MutexWaitAttempts; attempt++)')) 'singleInstance.retryLoop'
Check ($startup.Contains('if (mutex.WaitOne(MutexWaitStepMs))')) 'singleInstance.waitOne'
Check ($startup.Contains('catch (AbandonedMutexException)')) 'singleInstance.abandoned'
Check ($startup.Contains('bool acquired = false;')) 'singleInstance.acquiredFlag'
Check ($startup.Contains('if (!acquired)')) 'singleInstance.timeoutBranch'

# A closing flag distinguishes a normal second launch from the shutdown race.
Check ($code.Contains('const string ClosingName = "DesktopSchematics_Closing";')) 'singleInstance.closingFlagName'
Check ($code.Contains('private EventWaitHandle closingEvent;')) 'singleInstance.closingFlagField'
Check ($startup.Contains('new EventWaitHandle(false, EventResetMode.ManualReset, ClosingName)')) 'singleInstance.closingFlagCreated'
Check ($startup.Contains('instanceClosing = ev.WaitOne(0);')) 'singleInstance.closingFlagRead'
Check ($startup.Contains('if (!instanceClosing)')) 'singleInstance.normalWakeExit'
Check ($code.Contains('if (closingEvent != null) closingEvent.Set();')) 'singleInstance.closingFlagSet'

# Each attempt still asks the running instance to show its window.
Check ($startup.Contains('SignalWake();')) 'singleInstance.signalEachAttempt'
Check ($code.Contains('void SignalWake()')) 'singleInstance.signalHelper'

# Timeout must be visible instead of a silent exit.
Check ($startup.Contains('MessageBox.Show(')) 'singleInstance.timeoutMessage'
$timeout = BlockAfter $startup 'if (!acquired)'
Check ($timeout.Contains('Shutdown();') -and $timeout.Contains('return;')) 'singleInstance.timeoutShutdown'

# First instance keeps ownership; another instance must not steal the mutex.
Check ($startup.Contains('mutex.WaitOne(0)')) 'singleInstance.firstOwner'

# Localization keeps the old keys and adds a new one for the timeout message.
Check ($settings.Contains('Another application window is closing. Try again.')) 'singleInstance.messageLocalized'

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
if ($fail -ne 0) { exit 1 }
exit 0
