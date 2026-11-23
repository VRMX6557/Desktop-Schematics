$ErrorActionPreference = 'Stop'
# Task A: no user data or new archives in the git index.
# Pure ASCII; Russian text is not needed here.
$repo = Split-Path -Parent $PSScriptRoot
$fail = 0
function Check([bool]$ok, [string]$name) {
  if ($ok) { Write-Output ('PASS ' + $name) }
  else { Write-Output ('FAIL ' + $name); $script:fail++ }
}

$tracked = @(git -C $repo ls-files)
Write-Output ('TRACKED=' + $tracked.Count)

$badPatterns = @(
  '(^|/)userdata/',
  '(^|/)windows/',
  '(^|/)events/',
  '(^|/)hotkeys/',
  '(^|/)(app\.settings\.json|app\.events\.json|app\.ui\.settings\.json|app\.windows\.json|app\.voice\.json|app\.profiles\.json|presets\.settings\.json|icon2\.png)$',
  '\.(zip|mppack|log)$',
  '(^|/)backup_[^/]*',
  '(^|/)(monitors\.cfg|DesktopOK\.ini|MultiMonitorTool\.cfg|query)$'
)
$bad = @()
foreach ($f in $tracked) {
  foreach ($p in $badPatterns) {
    if ($f -match $p) { $bad += ($f + ' [' + $p + ']'); break }
  }
}
Check ($bad.Count -eq 0) 'index.noUserData'
foreach ($b in $bad) { Write-Output ('LEAK=' + $b) }

# Originals must stay on disk but must not be tracked anymore.
foreach ($n in @('monitors.cfg','DesktopOK.ini','MultiMonitorTool.cfg','query')) {
  Check (Test-Path -LiteralPath (Join-Path $repo $n)) ('disk.' + $n)
  $hit = @($tracked | Where-Object { $_ -eq $n })
  Check ($hit.Count -eq 0) ('index.' + $n + '.removed')
}

# Generic templates must be tracked instead.
foreach ($n in @(
    'installer/templates/monitors.template.cfg',
    'installer/templates/DesktopOK.template.ini',
    'installer/templates/MultiMonitorTool.template.cfg',
    'installer/templates/app.ui.settings.template.json')) {
  $p = Join-Path $repo $n
  Check (Test-Path -LiteralPath $p) ('template.' + $n + '.exists')
}

# Templates must not contain serials or hardware IDs.
foreach ($n in @('monitors.template.cfg','DesktopOK.template.ini','MultiMonitorTool.template.cfg')) {
  $t = [System.IO.File]::ReadAllText((Join-Path $repo ('installer\templates\' + $n)))
  Check (-not ($t -match '(?i)serial\s*=\s*[^\s]')) ('template.' + $n + '.noSerial')
  Check (-not ($t -match '(?i)monitor\s*id\s*=\s*MONITOR\\')) ('template.' + $n + '.noHardwareId')
}

# .gitignore must contain all required ignore entries.
$gi = [System.IO.File]::ReadAllText((Join-Path $repo '.gitignore'))
foreach ($e in @('/*.zip','/*.mppack','/backup_*/','/*.log','/query','/monitors.cfg','/DesktopOK.ini','/MultiMonitorTool.cfg','/app.voice.json','/app.profiles.json')) {
  Check ($gi.Contains($e)) ('gitignore.' + $e)
}

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
Write-Output ('FAIL=' + $fail)
exit $(if ($fail -eq 0) { 0 } else { 1 })
