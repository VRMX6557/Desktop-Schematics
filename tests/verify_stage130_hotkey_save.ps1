$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
# Stage 130: save scheme/icons/windows/profile from a hotkey. Pure ASCII.
$fail = 0

$hk = Src 'Hotkeys.cs'
$app = Src 'App.xaml.cs'
$xaml = Src 'HotkeyDialog.xaml'
$dlg = Src 'HotkeyDialog.xaml.cs'
$win = Src 'Services.Windows.cs'
$sch = Src 'MainWindow.Scheme.cs'
$aggPath = Join-Path $PSScriptRoot 'run_verify_all.ps1'
$agg = if (Test-Path -LiteralPath $aggPath) { (Get-Content -LiteralPath $aggPath -Raw -Encoding UTF8) } else { '' }

# Model + tokens
foreach($f in @('saveMode','saveProfile','saveScheme','saveIcons','saveWindows','saveProfileTemplate','saveSchemeTemplate','saveIconsTemplate','saveWindowsTemplate')){
  Check ($hk.Contains('public ') -and $hk.Contains($f)) ('model.' + $f)
}
Check ($hk.Contains('ExpandNameTemplate(')) 'model.expandTemplate'
foreach($t in @('[N]','[date]','[time]','[datetime]','[scheme]','[mon]')){
  Check ($hk.Contains($t)) ('token.' + $t.Trim('[]'))
}
Check ($hk.Contains('@new')) 'model.newMarker'

# Dispatch
Check ($app.Contains('if (h.saveMode)')) 'dispatch.saveMode'
Check ($app.Contains('ApplySaveBinding(')) 'dispatch.applySaveBinding'

# Capture helpers
Check ($win.Contains('public static WindowLayout CaptureCurrent(')) 'capture.windows'
Check ($sch.Contains('CaptureCurrentScheme(')) 'capture.scheme'

# Dialog: two segments in one row, 4 states, conditional name boxes
foreach($n in @('ActionApplyButton','ActionSaveButton','ObjectProfileButton','ObjectLayoutsButton','SaveProfilePanel','SaveLayoutsPanel','SaveProfileCombo','SaveProfileNameBox','SaveSchemeCombo','SaveIconsCombo','SaveWindowsCombo','SaveSchemeNameBox','SaveIconsNameBox','SaveWindowsNameBox','SaveProfileTokenHint','SaveLayoutTokenHint')){
  Check ($xaml.Contains('x:Name="' + $n + '"')) ('ui.' + $n)
}
Check ([regex]::IsMatch($dlg, 'void ActionSegment_Checked|ActionApplyButton_Checked')) 'ui.actionHandler'
Check ($dlg.Contains('Visibility.Collapsed')) 'ui.visibilityToggle'
Check ($dlg.Contains('TokenHintText(')) 'ui.tokenHint'
Check ($dlg.Contains('saveMode =')) 'ui.saveModeAssigned'
# UI polish (approved mockup .tmp-mockups/hotkey-dialog-improvements.png)
$act = U @(1044,1077,1081,1089,1090,1074,1080,1077)
$obj = U @(1054,1073,1098,1077,1082,1090)
Check (($xaml.Contains('Text="' + $act + ':"') -or $xaml.Contains('Content="' + $act + ':"')) -and
       ($xaml.Contains('Text="' + $obj + '"') -or $xaml.Contains('Content="' + $obj + '"'))) 'polish.groupCaptions'
Check (-not $xaml.Contains('SummaryText')) 'polish.summaryRemoved'
Check ([regex]::IsMatch($dlg, 'PopulateSaveCombo\(SaveProfileCombo[\s\S]{0,160}?NameKind\.Profile')) 'polish.saveProfileIcon'
Check ([regex]::IsMatch($dlg, 'PopulateSaveCombo\(SaveSchemeCombo[\s\S]{0,160}?NameKind\.Scheme')) 'polish.saveSchemeIcon'
Check ([regex]::IsMatch($dlg, 'PopulateSaveCombo\(SaveIconsCombo[\s\S]{0,160}?NameKind\.Icon')) 'polish.saveIconsIcon'
Check ([regex]::IsMatch($dlg, 'PopulateSaveCombo\(SaveWindowsCombo[\s\S]{0,160}?NameKind\.Window')) 'polish.saveWindowsIcon'
Check ($dlg.Contains('ApplyGrid.ColumnDefinitions[1].Width = new GridLength(0)')) 'polish.applyNoLeftGap'
Check ($xaml.Contains('x:Name="SchemeOverwriteHint"') -and $xaml.Contains('x:Name="ProfileOverwriteHint"')) 'polish.namedOverwrite'
Check ($dlg.Contains('RefreshTokenHints(')) 'polish.tokenHints'
Check (-not $dlg.Contains('UpdateSummary(')) 'polish.summaryCodeRemoved'
foreach($n in @('SaveProfileSchemeCheck','SaveProfileIconsCheck','SaveProfileWindowsCheck')){
  Check ($xaml.Contains('x:Name="' + $n + '"')) ('saveProfile.' + $n)
}
Check ($hk.Contains('public static string ValidateCombo(')) 'fix.validateCombo'
Check ($hk.Contains('@"(\d+)\s*\z"')) 'fix.nextToken'
Check ($dlg.Contains('Grid.SetRow(ApplyGrid, 4)')) 'fix.applyGridRow'
Check ($dlg.Contains('PresetLabel') -and $dlg.Contains('WindowLabel')) 'fix.hideApplyLabels'
Check ($dlg.Contains('GridUnitType.Star')) 'polish.fullWidthCombos'
Check ($dlg.Contains('HorizontalAlignment.Stretch')) 'polish.stretchCombos'
Check ($agg.Contains("'verify_stage130_hotkey_save.ps1'")) 'agg.entry'
Check (-not ($hk -match '\$"')) 'csharp5.noInterpolation'
Check (-not ($dlg.Contains('?.'))) 'csharp5.noNullCond'

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
Write-Output ('HARNESS_FAIL=' + $fail)
exit $(if ($fail -eq 0) { 0 } else { 1 })
