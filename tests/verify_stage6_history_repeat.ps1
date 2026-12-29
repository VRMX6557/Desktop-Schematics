$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
# Stage 6: history repeat button. Pure ASCII.
$fail = 0

$ev = Src 'Events.cs'
$app = Src 'App.xaml.cs'
$mw = Src 'MainWindow.Events.cs'
$xaml = Src 'MainWindow.xaml'
$st = Src 'Settings.cs'

foreach($f in @('Scheme','Icons','Windows','ApplyBrightness','ApplyDimming','ApplyLayout')){
  Check ($ev.Contains('public ') -and $ev.Contains($f)) ('record.' + $f)
}
Check ($ev.Contains('public bool CanRepeat')) 'record.canRepeat'
Check ($ev.Contains('ScriptIgnore')) 'record.scriptIgnore'
Check ($ev.Contains('Scheme = r.Scheme')) 'record.copy'
Check ($app.Contains('Scheme = schemeName == "-" ? null : schemeName')) 'record.fillEvent'
Check ($app.Contains('Icons = iconsName == "-" ? null : iconsName')) 'record.fillPhone'

Check ($xaml.Contains('EventHistoryRepeat_Click')) 'ui.handlerWired'
Check ($xaml.Contains('Content="' + (U @(0x41F,0x43E,0x432,0x442,0x43E,0x440,0x438,0x442,0x44C)) + '"')) 'ui.buttonLabel'
Check ($xaml.Contains('Converter={StaticResource MarksVisible}')) 'ui.visibility'
Check ($mw.Contains('void EventHistoryRepeat_Click(')) 'ui.handler'
Check ($mw.Contains('App.ApplyBinding(')) 'ui.callsApplyBinding'
Check ($mw.Contains('rec.Scheme') -and $mw.Contains('rec.Icons') -and $mw.Contains('rec.Windows')) 'ui.usesFields'
Check ($mw.Contains('failure = msg')) 'ui.errorShown'
Check ($st.Contains('En["' + (U @(0x41F,0x43E,0x432,0x442,0x43E,0x440,0x438,0x442,0x44C)) + '"]')) 'loc.repeat'

$aggPath = Join-Path $PSScriptRoot 'run_verify_all.ps1'
$agg = if (Test-Path -LiteralPath $aggPath) { ReadText $aggPath } else { '' }
Check ($agg.Contains("'verify_stage6_history_repeat.ps1'")) 'agg.entry'

Check (-not ($mw -match '\$"')) 'csharp5.noInterpolation'

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
Write-Output ('HARNESS_FAIL=' + $fail)
exit $(if ($fail -eq 0) { 0 } else { 1 })
