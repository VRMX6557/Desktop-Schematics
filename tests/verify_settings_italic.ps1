$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$fail = 0
function Check([bool]$ok, [string]$name) {
    if ($ok) { Write-Output ('PASS ' + $name) }
    else { Write-Output ('FAIL ' + $name); $script:fail++ }
}

$root = Join-Path $repo 'Desktop Schematics'
$xaml = ReadText (Join-Path $root 'MainWindow.xaml')
$code = ReadText (Join-Path $root 'MainWindow.Settings.cs')

$names = @('Theme','Lang','Autostart','Marks','ShowLog','Background','ForbidScreenshots')
foreach ($n in $names) {
    Check (-not $xaml.Contains('x:Name="' + $n + 'Dirty"')) ('xaml.noDirty.' + $n)
    Check (-not $xaml.Contains('x:Name="' + $n + 'Applied"')) ('xaml.noApplied.' + $n)
}
Check ($xaml.Contains('x:Name="ThemeLabel"')) 'xaml.themeLabelNamed'
Check ($xaml.Contains('x:Name="LangLabel"')) 'xaml.langLabelNamed'
Check ($xaml.Contains('<CheckBox x:Name="SettingsShowLog"')) 'xaml.checkBoxesNamed'
Check ($code.Contains('static void SetItalic(') -or $code.Contains('void SetItalic(')) 'code.setItalicHelper'
Check ($code.Contains('FontStyles.Italic')) 'code.fontItalic'
Check ($code.Contains('FontStyles.Normal')) 'code.fontNormal'
Check (-not ([regex]::IsMatch($code, '[A-Za-z]+Dirty\.Visibility'))) 'code.noDirtyVisibility'
Check (-not ([regex]::IsMatch($code, '[A-Za-z]+Applied\.Visibility'))) 'code.noAppliedVisibility'
Check (-not $code.Contains('UpdateAppliedMarkers')) 'code.noAppliedMarkers'
Check ($code.Contains('BtnSettingsApply.IsEnabled = HasPendingChanges();')) 'code.applyStillEnabled'
foreach ($n in $names) {
    Check ([regex]::IsMatch($code, 'SetItalic\((Settings)?' + $n + '(Label)?,\s*sel' + $n + '\s*!=\s*base' + $n + '\);')) ('code.italic.' + $n)
}
Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
exit $(if ($fail -eq 0) { 0 } else { 1 })
