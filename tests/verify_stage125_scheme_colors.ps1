. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$fail = 0

# Stage 125 / decision 2A: scheme marks in the dialogs carry brightness/dimming colors.
$conv = Src 'MarkIconConverter.cs'
$hkDlg = Src 'HotkeyDialog.xaml.cs'
$evDlg = Src 'EventDialog.xaml.cs'

Check ($conv.Contains('public static FrameworkElement Label(FrameworkElement owner, MarkedName name)')) 'colors.markedNameSignature'
Check ($conv.Contains('SchemeIconBrushConverter') -and $conv.Contains('NameKind.Scheme')) 'colors.schemeBrush'
$hkXaml = Src 'HotkeyDialog.xaml'
$evXaml = Src 'EventDialog.xaml'
Check ($hkDlg.Contains('MarkedNameTemplate') -and $evDlg.Contains('MarkedNameTemplate') -and
       $hkXaml.Contains('Converter={StaticResource SchemeIconBrush}') -and
       $evXaml.Contains('Converter={StaticResource SchemeIconBrush}')) 'colors.dialogCalls'
Check ($hkDlg.Contains('NameMarks.SchemeName(name, hasBrightness, hasDimming)') -and $evDlg.Contains('NameMarks.SchemeName(name, hasBrightness, hasDimming)')) 'colors.dialogSchemeData'
Check ($hkDlg.Contains('sc != null && sc.HasBrightnessData') -and $evDlg.Contains('sc != null && sc.HasDimmingData')) 'colors.schemeFlags'

Write-Output ('HARNESS_FAIL=' + $fail)
exit $fail
