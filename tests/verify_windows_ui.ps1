$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
# RED/GREEN harness: Task 32 / Task 4 - "Windows" tab in main window.
# Pure ASCII: every Russian literal is assembled from Unicode code points by U().
$root = (Join-Path $repo 'Desktop Schematics')
$fail = 0
function Check([bool]$ok, [string]$name) {
    if ($ok) { Write-Output ('PASS ' + $name) }
    else { Write-Output ('FAIL ' + $name); $script:fail++ }
}
function ReadText([string]$name) {
    $p = Join-Path $root $name
    if (Test-Path -LiteralPath $p) { return (Get-Content -LiteralPath $p -Raw -Encoding UTF8) }
    return ''
}
function U([int[]]$codes) {
    $sb = New-Object System.Text.StringBuilder
    foreach ($c in $codes) { [void]$sb.Append([char]$c) }
    return $sb.ToString()
}

$tabWindows = U @(0x041E,0x043A,0x043D,0x0430)
$moved      = U @(0x041F,0x0435,0x0440,0x0435,0x043C,0x0435,0x0449,0x0435,0x043D,0x043E)
$apply      = U @(0x041F,0x0440,0x0438,0x043C,0x0435,0x043D,0x0438,0x0442,0x044C)

$xaml = ReadText 'MainWindow.xaml'
$code = ((Get-ChildItem -LiteralPath (Join-Path $repo 'Desktop Schematics') -Filter 'MainWindow*.cs' | Sort-Object Name | ForEach-Object { [System.IO.File]::ReadAllText($_.FullName, [System.Text.Encoding]::UTF8) }) -join "`n")

Check ($xaml.Contains('Header="' + $tabWindows + '"')) 'ui.tabWindows'
Check ($xaml.Contains('x:Name="WindowList"')) 'ui.windowList'
Check ($xaml.Contains('x:Name="BtnWindowNew"')) 'ui.btnNew'
Check ($xaml.Contains('x:Name="BtnWindowLoad"') -and $xaml.Contains('x:Name="BtnWindowLoad" Content="' + $apply + '"')) 'ui.btnLoadLabel'
Check (-not $xaml.Contains('x:Name="BtnWindowSaveCurrent"') -and -not $xaml.Contains('x:Name="BtnWindowRename"') -and -not $xaml.Contains('x:Name="BtnWindowDelete"')) 'ui.noLegacyButtons'
Check ($xaml.Contains('x:Name="WindowPreviewImage"')) 'ui.previewImage'
Check ($xaml.Contains('x:Name="WindowPreviewHint"')) 'ui.previewHint'

Check ($code.Contains('RefreshWindowLibrary()')) 'ui.refresh'
$ctor = [regex]::Match($code, '(?s)public MainWindow\(\)\s*\{.*?\n        \}')
Check ($ctor.Success -and $ctor.Value.Contains('RefreshWindowLibrary();')) 'ui.refreshOnStartup'
Check ($code.Contains('NameMarks.WindowName')) 'ui.mark'
Check ($code.Contains('new WindowPickerDialog(')) 'ui.picker'
Check ($code.Contains('SaveSelectedWindows')) 'ui.capture'
Check ($code.Contains('WindowLayoutStore.Load')) 'ui.load'
Check ($code.Contains('WindowLayoutStore.Restore')) 'ui.restore'
Check ($code.Contains('PreviewHelper.OpenShot(')) 'ui.shotViewer'
Check ($code.Contains('WindowInteropHelper')) 'ui.interop'
Check ($code.Contains('Task.Run')) 'ui.task'
Check ($code.Contains('WindowLayoutStore.Enumerate')) 'ui.enumerate'
Check ($code.Contains('ShotPathOf')) 'ui.shotPath'
Check ($code.Contains('HasShot')) 'ui.hasShot'
Check ($code.Contains('WindowPreview_Click')) 'ui.previewClick'
Check ($code.Contains('class WindowItem')) 'ui.itemClass'
Check ($code.Contains('SelectedWindow')) 'ui.selectedProp'
Check ($code.Contains('Loc.T("' + $moved + '")')) 'ui.movedLabel'

$save = ''
$sm = [regex]::Match($code, '(?s)void BtnWindowSaveCurrent_Click\(.*?\n        \}\r?\n')
if ($sm.Success) { $save = $sm.Value }
Check ($save.Contains('Result.Count == 0')) 'ui.emptyDraftBlocked'
Check ($save.Contains('keep')) 'ui.keepSelected'
Check ($save.Contains('picker.Mode')) 'ui.pickerMode'
Check ($save.Contains('Mode = picker.Mode')) 'ui.layoutModePassed'

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
Write-Output ('FAIL=' + $fail)
Finalize
