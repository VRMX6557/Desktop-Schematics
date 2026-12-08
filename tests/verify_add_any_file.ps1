$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
# Stage 123 RED/GREEN: "Add" button accepts any file; data files open via ShellExecute. Pure ASCII.
$root = Join-Path $repo 'Desktop Schematics'
$fail = 0
function Check([bool]$ok, [string]$name) {
    if ($ok) { Write-Output ('PASS ' + $name) }
    else { Write-Output ('FAIL ' + $name); $script:fail++ }
}
function ReadText([string]$path) {
    if (Test-Path -LiteralPath $path) { return (Get-Content -LiteralPath $path -Raw -Encoding UTF8) }
    return ''
}

$dlg = ReadText (Join-Path $root 'WindowPickerDialog.xaml.cs')
$xaml = ReadText (Join-Path $root 'WindowPickerDialog.xaml')
$svc = ReadText (Join-Path $root 'Services.Windows.cs')
$shortcut = ReadText (Join-Path $root 'Services.ShortcutLink.cs')
$main = ReadText (Join-Path $root 'MainWindow.xaml.cs')
$settings = ReadText (Join-Path $root 'Settings.cs')
$aggPath = Join-Path $repo 'tests\run_verify_all.ps1'
$agg = ReadText $aggPath

# --- Add button / any file ---
Check ($dlg.Contains('AddButton_Click')) 'add.buttonClick'
Check ($dlg.Contains('AddConfirmButton_Click')) 'add.confirmClick'
Check ($dlg.Contains('IsAllowedAddExtension')) 'add.isAllowedAddExtension'
# any file: not only known extensions
Check ($dlg.Contains('return true;')) 'add.anyFile'
# safe launchable list preserved separately
foreach ($ext in @('.exe', '.bat', '.cmd', '.ps1', '.lnk')) {
    Check ($dlg.Contains('"' + $ext + '"')) ('add.keepExt.' + $ext)
    Check ($svc.Contains('"' + $ext + '"')) ('svc.keepExt.' + $ext)
}
# existing XAML localization keys not removed
Check ($xaml.Contains('x:Name="AddButton"')) 'xaml.addButton'
Check ($xaml.Contains('x:Name="AddPanel"')) 'xaml.addPanel'
Check ($xaml.Contains('x:Name="AddPathBox"')) 'xaml.addPathBox'
Check ($xaml.Contains('x:Name="AddDropZone"')) 'xaml.addDropZone'
Check ($xaml.Contains('x:Name="AddConfirmButton"')) 'xaml.addConfirmButton'
Check ($xaml.Contains('x:Name="AddBrowseButton"')) 'xaml.addBrowseButton'
Check ($dlg.Contains('Loc.T')) 'add.locT'
Check ($dlg.Contains('Localizer.Apply(this);')) 'add.localizerApply'
# filter keeps original + adds all files
Check ($dlg.Contains('AddFileFilter')) 'add.fileFilterConst'
Check ($dlg.Contains('*.*')) 'add.allFilesFilter'
Check ($dlg.Contains('.Filter =') -or $dlg.Contains('.Filter=')) 'add.filterAssigned'
# path safety in AddProcessFromPath
Check ($dlg.Contains('System.IO.Path.GetFullPath')) 'add.fullPath'
Check ($dlg.Contains('System.IO.File.Exists') -or $dlg.Contains('File.Exists')) 'add.fileExists'
Check ($dlg.Contains('System.IO.Path.GetFileNameWithoutExtension')) 'add.procFromFileName'
Check ($dlg.Contains('System.IO.Path.GetFileName')) 'add.titleFromFileName'
Check ($dlg.Contains('SourcePath')) 'add.sourcePath'
Check ($dlg.Contains('X = 0') -and $dlg.Contains('Y = 0') -and $dlg.Contains('Width = 0') -and $dlg.Contains('Height = 0')) 'add.zeroRect'
# drag and drop not broken
Check ($dlg.Contains('DataFormats.FileDrop')) 'add.fileDrop'
Check ($dlg.Contains('System.IO.File.Exists(f)')) 'add.dropFileExists'

# --- data files open via ShellExecute like shortcuts; not executed as scripts ---
Check ($svc.Contains('UseShellExecute = true') -or $svc.Contains('UseShellExecute=true')) 'open.shellExecuteTrue'
Check ($svc.Contains('Verb')) 'open.verb'
Check ($svc.Contains('"open"')) 'open.verbOpen'
Check ($svc.Contains('ProcessStartInfo')) 'open.processStartInfo'
Check ($svc.Contains('Process.Start(psi)')) 'open.processStartPsi'
Check ($svc.Contains('IsSafeOpenPath')) 'open.isSafeOpenPath'
Check ($svc.Contains('.txt') -or $svc.Contains('AnyFile') -or $svc.Contains('data')) 'open.anyFileComment'
# safe open path checks
Check ($svc.Contains('uri.IsUnc')) 'open.rejectUnc'
Check ($svc.Contains('Uri.UriSchemeFile')) 'open.rejectNonFileScheme'
Check ($svc.Contains('System.IO.Path.IsPathRooted')) 'open.requireRooted'
Check ($svc.Contains('System.IO.Path.GetFullPath')) 'open.normalizePath'
Check ($svc.Contains('File.Exists(full)')) 'open.mustExist'
Check ($svc.Contains('*') -and $svc.Contains('?')) 'open.rejectWildcards'
# dangerous scripts/executables blocked for data opening; safe launch list preserved
Check ($svc.Contains('IsDangerousOpenExtension')) 'open.dangerousBlocked'
Check ($svc.Contains('.vbs')) 'open.blockVbs'
Check ($svc.Contains('.js')) 'open.blockJs'
Check ($svc.Contains('.reg')) 'open.blockReg'
Check ($svc.Contains('.msi')) 'open.blockMsi'
Check ($svc.Contains('.scr')) 'open.blockScr'
Check ($svc.Contains('.url')) 'open.blockUrl'
Check ($svc.Contains('.py')) 'open.blockPy'
Check ($svc.Contains('.pyw')) 'open.blockPyw'
Check ($svc.Contains('IsSafeShortcutTargetPath')) 'open.shortcutTargetChecks'
Check ($svc.Contains('unsafe shortcut target')) 'open.shortcutTargetRejected'
Check ($svc.Contains('IsSafeLaunchPath')) 'open.safeLaunchPreserved'
Check ($svc.Contains('IsSafeLaunchableExtension')) 'open.safeLaunchableExt'
# existing exe launch kept
Check ($svc.Contains('Process.Start(path)')) 'open.exeProcessStartPathKept'
# existing safe checks preserved
Check ($svc.Contains('window launch rejected')) 'open.rejectLog'
Check ($svc.Contains('UseShellExecute')) 'open.useShellExecute'
Check ($svc.Contains('ResolveShortcutTarget')) 'open.resolveShortcutTarget'
Check ($svc.Contains('IShellLinkW')) 'open.shellLink'
Check ($svc.Contains('link.GetPath(sb, sb.Capacity, IntPtr.Zero, 0);')) 'open.shortcutNoFindDataOverflow'
Check (-not $shortcut.Contains('out IntPtr pfd')) 'open.shortcutNoOutIntPtrPfd'
Check (-not $svc.Contains('out pfd')) 'open.shortcutNoOutPfd'
Check ($shortcut.Contains('IntPtr pfd')) 'open.shortcutIntPtrPfd'
# format not changed
Check ($svc.Contains('public string SourcePath;')) 'format.sourcePath'
Check ($svc.Contains('public string sourcePath { get; set; }')) 'format.dtoSourcePath'
Check (-not ($svc.Contains('public string AnyFile;'))) 'format.noNewRequiredField'
# own app files: quoted explorer root
Check ($main.Contains('Process.Start("explorer.exe", "\"" + Tools.Root + "\"")')) 'own.explorerQuotedRoot'
Check ($main.Contains('Tools.Root')) 'own.toolsRoot'
# C#5
Check (-not ($dlg -match '\$"')) 'csharp5.noInterpolationDialog'
Check (-not ($svc -match '\$"')) 'csharp5.noInterpolationSvc'
Check (-not ($dlg.Contains('nameof('))) 'csharp5.noNameofDialog'
Check (-not ($svc.Contains('nameof('))) 'csharp5.noNameofSvc'
Check (-not ($dlg.Contains('?.'))) 'csharp5.noNullCondDialog'
Check (-not ($svc.Contains('?.'))) 'csharp5.noNullCondSvc'
Check (-not ($dlg.Contains('out var '))) 'csharp5.noOutVarDialog'
Check (-not ($svc.Contains('out var '))) 'csharp5.noOutVarSvc'
# aggregator
Check ($agg.Contains("'verify_add_any_file.ps1'")) 'agg.entry'
Check ($agg.Contains("'verify_add_process.ps1'")) 'agg.keepAddProcess'

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
Write-Output ('HARNESS_FAIL=' + $fail)
exit $(if ($fail -eq 0) { 0 } else { 1 })
