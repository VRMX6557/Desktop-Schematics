$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
# RED/GREEN harness: button "Dobavit'" own process by path in window picker.
# Approved layout docs\prototypes\2026-12-03-dobavit-process-po-exe-v2.png/.html (v2).
# Pure ASCII; every Russian literal is assembled from Unicode code points by U().
# No table-rendering cmdlets. Source-level checks; no GUI, no build, no Apply,
# no process launching. C# 5 only. Does not touch userdata / app.*.json.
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

# --- Russian literals via U() (ASCII-only source) ---
# "Dobavit'"
$addBtn      = U @(0x0414,0x043E,0x0431,0x0430,0x0432,0x0438,0x0442,0x044C)
# "Put k programme/scenarii (.exe/.bat/.cmd/.ps1)"
$pathLabel   = U @(0x041F,0x0443,0x0442,0x044C,0x0020,0x043A,0x0020,0x043F,0x0440,0x043E,0x0433,0x0440,0x0430,0x043C,0x043C,0x0435,0x002F,0x0441,0x0446,0x0435,0x043D,0x0430,0x0440,0x0438,0x044E,0x0020,0x0028,0x002E,0x0065,0x0078,0x0065,0x002F,0x002E,0x0062,0x0061,0x0074,0x002F,0x002E,0x0063,0x006D,0x0064,0x002F,0x002E,0x0070,0x0073,0x0031,0x0029)
# "Obzor..." (U+2026)
$browse      = U @(0x041E,0x0431,0x0437,0x043E,0x0440,0x2026)
# "Primer: C:\Tools\MyTool.exe"
$example     = U @(0x041F,0x0440,0x0438,0x043C,0x0435,0x0440,0x003A,0x0020,0x0043,0x003A,0x005C,0x0054,0x006F,0x006F,0x006C,0x0073,0x005C,0x004D,0x0079,0x0054,0x006F,0x006F,0x006C,0x002E,0x0065,0x0078,0x0065)
# "Ispolnyaemye i scenarii (*.exe;*.bat;*.cmd;*.ps1;*.lnk)|*.exe;*.bat;*.cmd;*.ps1;*.lnk"
$fileFilter  = U @(0x0418,0x0441,0x043F,0x043E,0x043B,0x043D,0x044F,0x0435,0x043C,0x044B,0x0435,0x0020,0x0438,0x0020,0x0441,0x0446,0x0435,0x043D,0x0430,0x0440,0x0438,0x0438,0x0020,0x0028,0x002A,0x002E,0x0065,0x0078,0x0065,0x003B,0x002A,0x002E,0x0062,0x0061,0x0074,0x003B,0x002A,0x002E,0x0063,0x006D,0x0064,0x003B,0x002A,0x002E,0x0070,0x0073,0x0031,0x003B,0x002A,0x002E,0x006C,0x006E,0x006B,0x0029,0x007C,0x002A,0x002E,0x0065,0x0078,0x0065,0x003B,0x002A,0x002E,0x0062,0x0061,0x0074,0x003B,0x002A,0x002E,0x0063,0x006D,0x0064,0x003B,0x002A,0x002E,0x0070,0x0073,0x0031,0x003B,0x002A,0x002E,0x006C,0x006E,0x006B)
# "Ispolnyaemye i scenarii"
$filterTitle = U @(0x0418,0x0441,0x043F,0x043E,0x043B,0x043D,0x044F,0x0435,0x043C,0x044B,0x0435,0x0020,0x0438,0x0020,0x0441,0x0446,0x0435,0x043D,0x0430,0x0440,0x0438,0x0438)
# "Otmena"
$cancel      = U @(0x041E,0x0442,0x043C,0x0435,0x043D,0x0430)
# "Ili peretaschite syuda yarlyk (.lnk), .exe, .bat, .cmd ili .ps1"
$dropText    = U @(0x0418,0x043B,0x0438,0x0020,0x043F,0x0435,0x0440,0x0435,0x0442,0x0430,0x0449,0x0438,0x0442,0x0435,0x0020,0x0441,0x044E,0x0434,0x0430,0x0020,0x044F,0x0440,0x043B,0x044B,0x043A,0x0020,0x0028,0x002E,0x006C,0x006E,0x006B,0x0029,0x002C,0x0020,0x002E,0x0065,0x0078,0x0065,0x002C,0x0020,0x002E,0x0062,0x0061,0x0074,0x002C,0x0020,0x002E,0x0063,0x006D,0x0064,0x0020,0x0438,0x043B,0x0438,0x0020,0x002E,0x0070,0x0073,0x0031)
# em dash U+2014 (Monitor value for added rows)
$emDash      = U @(0x2014)
# "Dobavit' svoy process po puti k programme/scenarii (.exe/.bat/.cmd/.ps1; yarlyk .lnk)"
$addTip      = U @(0x0414,0x043E,0x0431,0x0430,0x0432,0x0438,0x0442,0x044C,0x0020,0x0441,0x0432,0x043E,0x0439,0x0020,0x043F,0x0440,0x043E,0x0446,0x0435,0x0441,0x0441,0x0020,0x043F,0x043E,0x0020,0x043F,0x0443,0x0442,0x0438,0x0020,0x043A,0x0020,0x043F,0x0440,0x043E,0x0433,0x0440,0x0430,0x043C,0x043C,0x0435,0x002F,0x0441,0x0446,0x0435,0x043D,0x0430,0x0440,0x0438,0x044E,0x0020,0x0028,0x002E,0x0065,0x0078,0x0065,0x002F,0x002E,0x0062,0x0061,0x0074,0x002F,0x002E,0x0063,0x006D,0x0064,0x002F,0x002E,0x0070,0x0073,0x0031,0x003B,0x0020,0x044F,0x0440,0x043B,0x044B,0x043A,0x0020,0x002E,0x006C,0x006E,0x006B,0x0029)
# "Dobavit' process po puti k programme/scenarii"
$panelName   = U @(0x0414,0x043E,0x0431,0x0430,0x0432,0x0438,0x0442,0x044C,0x0020,0x043F,0x0440,0x043E,0x0446,0x0435,0x0441,0x0441,0x0020,0x043F,0x043E,0x0020,0x043F,0x0443,0x0442,0x0438,0x0020,0x043A,0x0020,0x043F,0x0440,0x043E,0x0433,0x0440,0x0430,0x043C,0x043C,0x0435,0x002F,0x0441,0x0446,0x0435,0x043D,0x0430,0x0440,0x0438,0x044E)

$xaml     = ReadText 'WindowPickerDialog.xaml'
$code     = ReadText 'WindowPickerDialog.xaml.cs'
$svc      = ReadText 'Services.Windows.cs'
$settings = ReadText 'Settings.cs'
$aggPath  = Join-Path $repo 'tests\run_verify_all.ps1'
$agg      = if (Test-Path -LiteralPath $aggPath) { (Get-Content -LiteralPath $aggPath -Raw -Encoding UTF8) } else { '' }

function HasLoc([string]$k) {
    return ($settings.Contains('{ "' + $k + '"') -or $settings.Contains('En["' + $k + '"]'))
}

# ================= XAML: controls =================
Check ($xaml.Contains('x:Name="AddButton"')) 'xaml.addButton'
Check ($xaml.Contains('Content="' + $addBtn + '"')) 'xaml.addButtonLabel'
# button next to select-all / remember-minimized / counter / open-apps, AFTER open-apps (v2 swap)
Check ($xaml.Contains('x:Name="RememberMinimizedCheck"')) 'xaml.rememberMinimizedKept'
Check ($xaml.Contains('x:Name="OpenAppsCheck"')) 'xaml.openAppsCheckKept'
$iAdd  = $xaml.IndexOf('x:Name="AddButton"')
$iOpen = $xaml.IndexOf('x:Name="OpenAppsCheck"')
$iRem  = $xaml.IndexOf('x:Name="RememberMinimizedCheck"')
Check ($iOpen -ge 0 -and $iAdd -gt $iOpen) 'xaml.addAfterOpenApps'
Check ($iRem -ge 0 -and $iAdd -gt $iRem) 'xaml.addAfterRememberMinimized'
Check ($xaml.Contains('x:Name="CounterText"')) 'xaml.counterKept'
Check (-not $xaml.Contains('x:Name="ChipsPanel"')) 'xaml.chipsRemoved'
Check ($xaml.Contains('x:Name="SelectAllCheck"')) 'xaml.selectAllKept'

# embedded panel
Check ($xaml.Contains('x:Name="AddPanel"')) 'xaml.addPanel'
Check ($xaml.Contains('x:Name="AddPathBox"')) 'xaml.addPathBox'
Check ([regex]::IsMatch($xaml, '<TextBox[^>]*x:Name="AddPathBox"')) 'xaml.addPathBoxIsTextBox'
Check ($xaml.Contains('x:Name="AddPathLabel"')) 'xaml.addPathLabelName'
Check ($xaml.Contains($pathLabel)) 'xaml.addPathLabelText'
Check ($xaml.Contains('x:Name="AddBrowseButton"')) 'xaml.addBrowseButton'
Check ($xaml.Contains('Content="' + $browse + '"')) 'xaml.addBrowseLabel'
# italic hint
Check ($xaml.Contains('x:Name="AddHint"')) 'xaml.addHintName'
Check ($xaml.Contains($example) -or $code.Contains('MyTool.exe')) 'xaml.addHintText'
$hintMatch = [regex]::Match($xaml, '<TextBlock[^>]*x:Name="AddHint"[^>]*/>')
$hintTag = if ($hintMatch.Success) { $hintMatch.Value } else { '' }
Check ($hintTag -match 'FontStyle="Italic"') 'xaml.addHintItalic'
Check ($xaml.Contains('{DynamicResource FgDim}')) 'xaml.fgDimToken'
# drag-and-drop zone
Check ($xaml.Contains('x:Name="AddDropZone"')) 'xaml.addDropZone'
Check ($xaml.Contains('AllowDrop="True"')) 'xaml.allowDrop'
Check ($xaml.Contains('Drop="AddDropZone_Drop"')) 'xaml.dropHandler'
Check ($xaml.Contains('DragOver="AddDropZone_DragOver"')) 'xaml.dragOverHandler'
Check ($xaml.Contains('DragLeave="AddDropZone_DragLeave"')) 'xaml.dragLeaveHandler'
Check ($xaml.Contains($dropText)) 'xaml.dropZoneText'
foreach ($ext in @('.lnk', '.exe', '.bat', '.cmd', '.ps1')) { Check ($xaml.Contains($ext)) ('xaml.dropExt.' + $ext) }
# confirm + cancel
Check ($xaml.Contains('x:Name="AddConfirmButton"')) 'xaml.addConfirmButton'
Check ($xaml.Contains('x:Name="AddCancelButton"')) 'xaml.addCancelButton'
$confMatch = [regex]::Match($xaml, '<Button[^>]*x:Name="AddConfirmButton"[^>]*>')
$confTag = if ($confMatch.Success) { $confMatch.Value } else { '' }
Check ($confTag.Contains('Content="' + $addBtn + '"')) 'xaml.addConfirmLabel'
Check ($confTag.Contains('IsEnabled="False"')) 'xaml.addConfirmDisabledWhenEmpty'
Check ($xaml.Contains('Content="' + $cancel + '"')) 'xaml.addCancelLabel'

# --- structure preserved (neighbor harnesses) ---
Check ($xaml.Contains('Grid.Row="2"')) 'xaml.gridRow2Kept'
Check (-not $xaml.Contains('<WrapPanel')) 'xaml.wrapPanelRemoved'
Check ($xaml.Contains('DynamicResource')) 'xaml.dynamicResource'
Check (-not $xaml.Contains('#FF')) 'xaml.noHardcodedColors'

# ================= C# code-behind =================
# file dialog + filter + types
Check ($code.Contains('Microsoft.Win32')) 'code.microsoftWin32'
Check ($code.Contains('OpenFileDialog')) 'code.openFileDialog'
Check ($code.Contains('Filter')) 'code.filterProperty'
Check ($code.Contains($fileFilter)) 'code.fileFilterExact'
Check ($code.Contains($filterTitle)) 'code.filterTitle'
Check ($code.Contains('.Filter =') -or $code.Contains('.Filter=')) 'code.filterAssigned'
foreach ($ext in @('.exe', '.bat', '.cmd', '.ps1', '.lnk')) { Check ($code.Contains('"' + $ext + '"')) ('code.allowedExt.' + $ext) }
Check ($code.Contains('OrdinalIgnoreCase')) 'code.ordinalIgnoreCase'
# handlers
Check ($code.Contains('AddButton_Click')) 'code.addButtonClick'
Check ($code.Contains('AddConfirmButton_Click')) 'code.addConfirmButtonClick'
Check ($code.Contains('AddCancelButton_Click')) 'code.addCancelButtonClick'
Check ($code.Contains('AddBrowseButton_Click')) 'code.addBrowseButtonClick'
Check ($code.Contains('AddPathBox_TextChanged')) 'code.addPathTextChanged'
Check ($code.Contains('AddDropZone_Drop')) 'code.addDropZoneDrop'
Check ($code.Contains('AddDropZone_DragOver')) 'code.addDropZoneDragOver'
Check ($code.Contains('AddDropZone_DragLeave')) 'code.addDropZoneDragLeave'
# drag-and-drop plumbing
Check ($code.Contains('DataFormats.FileDrop')) 'code.fileDrop'
Check ($code.Contains('DragDropEffects')) 'code.dragDropEffects'
Check ($code.Contains('DragDropEffects.Copy')) 'code.dragCopy'
Check ($code.Contains('e.Data')) 'code.dragData'
# confirm enable/disable on empty
Check ($code.Contains('AddConfirmButton')) 'code.confirmButtonRef'
Check ($code.Contains('IsEnabled')) 'code.confirmIsEnabled'
Check ([regex]::IsMatch($code, 'IsNullOrWhiteSpace|IsNullOrEmpty')) 'code.emptyCheck'
Check ($code.Contains('AddPanel')) 'code.addPanelRef'
# name / title calculation
Check ($code.Contains('GetFileNameWithoutExtension')) 'code.procFromFileName'
Check ($code.Contains('GetFileName')) 'code.titleFromFileName'
Check ($code.Contains('GetFullPath')) 'code.fullPath'
Check ($code.Contains('System.IO.Path')) 'code.systemIoPath'
# monitor em dash
Check ($code.Contains('Monitor = "' + $emDash + '"')) 'code.monitorDash'
Check ($code.Contains('Monitor = ')) 'code.monitorAssigned'
# full path stored for launching
Check ($code.Contains('Path = ')) 'code.pathStored'
Check ($code.Contains('SourcePath')) 'code.sourcePathStored'
# row state
Check ($code.Contains('Selected = true')) 'code.selectedTrue'
Check ($code.Contains('Added')) 'code.addedFlag'
Check ($code.Contains('Hwnd = IntPtr.Zero')) 'code.hwndZero'
Check ($code.Contains('Minimized = false')) 'code.minimizedFalse'
Check ($code.Contains('Maximized = false')) 'code.maximizedFalse'
Check ($code.Contains('rows.Add')) 'code.rowsAdd'
Check ($code.Contains('new WindowEntry')) 'code.newWindowEntry'
Check ($code.Contains('Result')) 'code.resultFilled'
Check ($code.Contains('RecalcSelectAll')) 'code.recalcSelectAll'
Check (-not $code.Contains('BuildChips')) 'code.buildChipsRemoved'
# no monitor chips to update for added rows
Check (-not $code.Contains('ChipsPanel')) 'code.noChipsPanel'
# localization
Check ($code.Contains('Loc.T')) 'code.locT'
Check ($code.Contains('Localizer.Apply(this);')) 'code.localizerApply'
Check (-not $code.Contains('using System.Windows.Controls.Primitives;')) 'code.primitivesRemoved'

# ================= Services.Windows.cs =================
# optional backward-compatible SourcePath field + JSON
Check ($svc.Contains('public string SourcePath;')) 'svc.sourcePathField'
Check ($svc.Contains('public string sourcePath { get; set; }')) 'svc.dtoSourcePath'
Check ($svc.Contains('SourcePath = w.sourcePath ?? ""')) 'svc.fromDtoSourcePath'
Check ($svc.Contains('sourcePath = w.SourcePath ?? ""')) 'svc.toDtoSourcePath'
Check ($svc.Contains('Path = w.path ?? ""')) 'svc.pathStillRead'
Check ($svc.Contains('public string Path;')) 'svc.pathFieldKept'
Check ($svc.Contains('public string path { get; set; }')) 'svc.dtoPathKept'
Check ($svc.Contains('public bool? rememberMinimized { get; set; }')) 'svc.rememberMinimizedKept'
Check ($svc.Contains('public bool RememberMinimized;')) 'svc.rememberMinimizedFieldKept'
# existing launching safety preserved
Check ($svc.Contains('static bool IsSafeLaunchPath(string path)')) 'svc.guardDefined'
Check ($svc.Contains('if (!IsSafeLaunchPath(path))')) 'svc.guardUsed'
Check ($svc.Contains('uri.IsUnc')) 'svc.rejectUnc'
Check ($svc.Contains('Uri.UriSchemeFile')) 'svc.rejectNonFileScheme'
Check ($svc.Contains('System.IO.Path.IsPathRooted(path)')) 'svc.requireRootedPath'
Check ($svc.Contains('System.IO.Path.GetFullPath(path)')) 'svc.normalizePath'
Check ($svc.Contains('System.IO.Path.GetExtension(full), ".exe"')) 'svc.exeCheckKept'
Check ($svc.Contains('File.Exists(full)')) 'svc.mustExist'
Check ($svc.Contains('Process.Start(path)')) 'svc.processStartPathKept'
Check ($svc.Contains('OpenAndMove')) 'svc.openAndMove'
Check ($svc.Contains('SetWindowPlacement')) 'svc.setPlacement'
Check ($svc.Contains('Thread.Sleep(200)')) 'svc.waitWindow'
# allowed launch types
foreach ($ext in @('.exe', '.bat', '.cmd', '.ps1', '.lnk')) { Check ($svc.Contains('"' + $ext + '"')) ('svc.launchExt.' + $ext) }
# launch routing: exe direct / cmd /c / powershell -File / ShellExecute
Check ($svc.Contains('cmd') -or $svc.Contains('CMD')) 'svc.cmdExecutable'
Check ($svc.Contains('/c')) 'svc.cmdSlashC'
Check ($svc.Contains('powershell') -or $svc.Contains('PowerShell')) 'svc.powershellExecutable'
Check ($svc.Contains('-File')) 'svc.powershellFile'
Check ($svc.Contains('UseShellExecute')) 'svc.useShellExecute'
Check ($svc.Contains('UseShellExecute = true') -or $svc.Contains('UseShellExecute=true')) 'svc.shellExecuteTrue'
Check ($svc.Contains('ResolveShortcutTarget')) 'svc.resolveShortcutTarget'
Check ($svc.Contains('IShellLinkW')) 'svc.shellLink'
Check ($svc.Contains('ShellExecute') -or $svc.Contains('UseShellExecute')) 'svc.shellExecute'
# safe quoting of path/args
Check ([regex]::IsMatch($svc, 'Quote(Arg|CmdArg)')) 'svc.quoteArgs'

# ================= localization keys (Settings.cs, additive only) =================
Check (HasLoc $addBtn) 'loc.addBtn'
Check (HasLoc $cancel) 'loc.cancel'
Check (HasLoc $pathLabel) 'loc.pathLabel'
Check (HasLoc $browse) 'loc.browse'
$exampleOk = HasLoc $example
if (-not $exampleOk) {
    $exampleOk = $settings.Contains($example.Substring(0,6)) -and $settings.Contains('MyTool.exe')
}
Check $exampleOk 'loc.example'
Check (HasLoc $dropText) 'loc.dropText'
Check (HasLoc $addTip) 'loc.addTooltip'
Check (HasLoc $fileFilter) 'loc.fileFilter'
Check (HasLoc $panelName) 'loc.panelName'
Check ($settings.Contains('"' + $emDash + '"')) 'loc.emDashValue'
# defaults untouched
Check ($settings.Contains('Get("lang", "system")')) 'loc.langDefaultSystem'
Check ($settings.Contains('Get("theme", "system")')) 'loc.themeDefaultSystem'
# filter keyword in Russian
Check ($settings.Contains($filterTitle)) 'loc.filterTitleKey'

# ================= C# 5 =================
$appSrc = $xaml + $code + $svc + $settings
Check (-not ($code -match '\$"')) 'csharp5.noInterpolationDialog'
Check (-not ($svc -match '\$"')) 'csharp5.noInterpolationSvc'
Check (-not ($code.Contains('nameof('))) 'csharp5.noNameofDialog'
Check (-not ($svc.Contains('nameof('))) 'csharp5.noNameofSvc'
Check (-not ($code.Contains('?.'))) 'csharp5.noNullCondDialog'
Check (-not ($svc.Contains('??='))) 'csharp5.noCoalesceAssign'
Check (-not ($code.Contains('out var '))) 'csharp5.noOutVarDialog'
Check (-not ($svc.Contains('out var '))) 'csharp5.noOutVarSvc'

# ================= aggregator =================
Check ($agg.Contains("'verify_add_process.ps1'")) 'agg.entry'
Check ($agg.Contains("'verify_windows_picker.ps1'")) 'agg.neighborWindowsPicker'
Check ($agg.Contains("'verify_monitor_connect_mode.ps1'")) 'agg.keepMonitorConnectMode'
Check ($agg.Contains("'verify_window_picker_chips.ps1'")) 'agg.keepChips'
Check ($agg.Contains("'verify_remember_minimized.ps1'")) 'agg.keepRememberMinimized'

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
Write-Output ('FAIL=' + $fail)
Write-Output ('HARNESS_FAIL=' + $fail)
Write-Output ('ADD_PROCESS_FAIL=' + $fail)
Finalize
