$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
# Stage 5: safe apply / undo. Pure ASCII.
$fail = 0

$undo = Src 'UndoStore.cs'
$app = Src 'App.xaml.cs'
$sch = Src 'MainWindow.Scheme.cs'
$ico = Src 'MainWindow.Icons.cs'
$win = Src 'MainWindow.Windows.cs'
$mw = Src 'MainWindow.xaml.cs'
$xaml = Src 'MainWindow.xaml'
$common = Src 'Themes\Common.xaml'
$icons = Src 'DesktopIcons.cs'
$wins = Src 'Services.Windows.cs'
$backup = Src 'Services.Backup.cs'
$csproj = Src 'MonitorPresets.csproj'

Check ($undo.Contains('public static class UndoStore')) 'store.class'
Check ($undo.Contains('MaxEntries = 5')) 'store.max5'
Check ($undo.Contains('app.undo.json')) 'store.file'
Check ($undo.Contains('public static event Action Changed')) 'store.changed'
Check ($undo.Contains('public static bool CanUndo')) 'store.canUndo'
Check ($undo.Contains('public static string TopLabel')) 'store.topLabel'
Check ($undo.Contains('public static UndoCapture Capture(')) 'store.capture'
Check ($undo.Contains('public static void Push(')) 'store.push'
Check ($undo.Contains('public static bool TryUndo(')) 'store.tryUndo'
Check ($undo.Contains('public static string LabelFor(')) 'store.labelFor'
Check ($undo.Contains('Tools.WriteTextAtomic(FilePath')) 'store.atomic'
Check ($undo.Contains('TryBeginApply("undo")')) 'store.barrier'
Check ($undo.Contains('MonitorService.ApplyScheme(s)')) 'restore.monitors'
Check ($undo.Contains('DesktopIcons.RestoreEntries(')) 'restore.icons'
Check ($undo.Contains('WindowLayoutStore.Restore(e.windows)')) 'restore.windows'
Check ($undo.Contains('DemoData.CloneMonitors')) 'restore.demo'
Check ($undo.Contains('entries.RemoveAt(entries.Count - 1)')) 'restore.pop'
Check ($undo.Contains('Loc.T(')) 'store.localized'

Check ($app.Contains('UndoStore.LabelFor(')) 'hook.applyLabel'
Check ($app.Contains('UndoStore.Capture(')) 'hook.applyCapture'
Check ($app.Contains('UndoStore.Push(undoCapture)')) 'hook.applyPush'
Check ($sch.Contains('UndoStore.Capture(undoLabel, true, false, false)')) 'hook.schemeCapture'
Check ($sch.Contains('UndoStore.Push(undoCapture)')) 'hook.schemePush'
Check ($ico.Contains('UndoStore.Capture(undoLabel, false, true, false)')) 'hook.iconsCapture'
Check ($ico.Contains('UndoStore.Push(undoCapture)')) 'hook.iconsPush'
Check ($win.Contains('UndoStore.Capture(undoLabel, false, false, true)')) 'hook.windowsCapture'
Check ($win.Contains('UndoStore.Push(undoCapture)')) 'hook.windowsPush'

Check ($icons.Contains('public static bool RestoreEntries(List<DokEntry> entries)')) 'icons.restoreEntries'
Check ($wins.Contains('public static WindowLayout CaptureSnapshot()')) 'windows.captureSnapshot'
Check ($csproj.Contains('Compile Include="UndoStore.cs"')) 'csproj.compile'

Check ($xaml.Contains('x:Name="BtnUndo"')) 'ui.btnUndo'
Check ($xaml.Contains('Style="{StaticResource UndoPillButton}"')) 'ui.pillStyle'
Check ($common.Contains('x:Key="UndoPillButton"')) 'ui.pillStyleDef'
Check ($mw.Contains('RefreshUndoUi(')) 'ui.refresh'
Check ($mw.Contains('UndoStore.Changed +=')) 'ui.subscribe'
Check ($mw.Contains('UndoStore.Changed -=')) 'ui.unsubscribe'
Check ($mw.Contains('void BtnUndo_Click(')) 'ui.click'
Check ($mw.Contains('void Undo_PreviewKeyDown(')) 'ui.keyHandler'
Check ($mw.Contains('Key.Z') -and $mw.Contains('ModifierKeys.Control')) 'ui.ctrlZ'
Check ($mw.Contains('UndoStore.TryUndo(')) 'ui.tryUndo'
Check (-not ($xaml -match 'Ctrl\+Z')) 'ui.noHintXaml'
Check (-not ($mw -match 'Ctrl\+Z')) 'ui.noHintCode'
Check (-not ($undo -match 'Ctrl\+Z')) 'ui.noHintStore'

$giPath = Join-Path (Split-Path -Parent $PSScriptRoot) '.gitignore'
if (Test-Path -LiteralPath $giPath) {
  $gi = ReadText $giPath
  Check ($gi.Contains('/app.undo.json')) 'policy.gitignore'
} else {
  Write-Output 'SKIP policy.gitignore (public snapshot has no .gitignore)'
}
Check ($backup.Contains('"app.undo.json"')) 'policy.backup'

$aggPath = Join-Path $PSScriptRoot 'run_verify_all.ps1'
$agg = if (Test-Path -LiteralPath $aggPath) { ReadText $aggPath } else { '' }
Check ($agg.Contains("'verify_stage5_undo.ps1'")) 'agg.entry'

Check (-not ($undo -match '\$"')) 'csharp5.noInterpolation'
Check (-not ($undo.Contains('?.'))) 'csharp5.noNullCond'

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
Write-Output ('HARNESS_FAIL=' + $fail)
exit $(if ($fail -eq 0) { 0 } else { 1 })
