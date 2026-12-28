$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
# Window layout editing: rename + composition + saved-only preservation. Pure ASCII.

$root = Join-Path $repo 'Desktop Schematics'
$fail = 0
function Check([bool]$ok, [string]$name) {
    if ($ok) { Write-Output ('PASS ' + $name) }
    else { Write-Output ('FAIL ' + $name); $script:fail++ }
}
function U([int[]]$codes) {
    $sb = New-Object System.Text.StringBuilder
    foreach ($c in $codes) { [void]$sb.Append([char]$c) }
    return $sb.ToString()
}
function ReadText([string]$name) {
    $p = Join-Path $root $name
    if (Test-Path -LiteralPath $p) { return (Get-Content -LiteralPath $p -Raw -Encoding UTF8) }
    return ''
}
function Slice([string]$text, [string]$from, [string]$to) {
    if ([string]::IsNullOrEmpty($text)) { return '' }
    $i = $text.IndexOf($from)
    if ($i -lt 0) { return '' }
    if ([string]::IsNullOrEmpty($to)) { return $text.Substring($i) }
    $j = $text.IndexOf($to, $i + $from.Length)
    if ($j -le $i) { return $text.Substring($i) }
    return $text.Substring($i, $j - $i)
}

$mw = ReadText 'MainWindow.Windows.cs'
$pickerXaml = ReadText 'WindowPickerDialog.xaml'
$pickerCs = ReadText 'WindowPickerDialog.xaml.cs'
$win = ReadText 'Services.Windows.cs'
$nameLabel = U @(0x0418,0x043C,0x044F,0x0020,0x0440,0x0430,0x0441,0x043A,0x043B,0x0430,0x0434,0x043A,0x0438)
$oldPrompt = U @(0x041E,0x0442,0x043C,0x0435,0x0442,0x044C,0x0020,0x043E,0x043A,0x043D,0x0430,0x002C,0x0020,0x043A,0x043E,0x0442,0x043E,0x0440,0x044B,0x0435,0x0020,0x043D,0x0443,0x0436,0x043D,0x043E,0x0020,0x0441,0x043E,0x0445,0x0440,0x0430,0x043D,0x0438,0x0442,0x044C,0x003A)

$edit = Slice $mw 'void BtnWindowRename_Click' 'void BtnWindowDelete_Click'
$saveNew = Slice $mw 'void BtnWindowSaveCurrent_Click' 'void BtnWindowRename_Click'
$saveOnly = Slice $mw 'void BtnWindowSaveCurrent_Click' 'void BtnWindowNew_Click'
$ok = Slice $pickerCs 'void BtnOk_Click' 'void BtnCancel_Click'

# Button stays wired; not rename-only.
Check ($mw.Contains('void BtnWindowRename_Click')) 'edit.handlerKept'
Check ($mw.Contains('BtnWindowRename_Click')) 'edit.buttonKept'
Check ($edit.Contains('new WindowPickerDialog(infos, saved)')) 'edit.usesPicker'
Check (-not $edit.Contains('new RenameDialog')) 'edit.notRenameOnly'
Check ($edit.Contains('WindowLayoutStore.Load(old)')) 'edit.loadsExisting'
Check ($edit.Contains('WindowLayoutStore.EnumerateForPicker(true, true)')) 'edit.mergesOpenWindows'
Check ($edit.Contains('existing.Windows == null ? new List<WindowEntry>() : existing.Windows')) 'edit.savedOnlySource'
Check ($edit.Contains('WindowLayoutStore.Rename(old, name);')) 'edit.rename'
Check ($edit.Contains('WindowLayoutStore.Save(updated);')) 'edit.save'
Check ($edit.Contains('SyncShortcutRename(ShortcutStore.Windows, old, name);')) 'edit.shortcutRename'
Check ($edit.Contains('Mode = picker.Mode')) 'edit.mode'
Check ($edit.Contains('Windows = picker.Result == null ? new List<WindowEntry>() : picker.Result')) 'edit.windows'
Check ($edit.Contains('RememberMinimized = picker.RememberMinimized')) 'edit.rememberMinimized'
Check ($edit.Contains('SavedAt = existing.SavedAt ?? ""')) 'edit.savedAt'
Check ($edit.Contains('Name = name')) 'edit.name'
Check ($edit.Contains('renamed = !string.Equals(old, name, StringComparison.OrdinalIgnoreCase)')) 'edit.renamedDetection'
Check ($edit.Contains('WindowLayoutStore.List().Any(x => string.Equals(x, name, StringComparison.OrdinalIgnoreCase))')) 'edit.duplicateCheck'
Check ($edit.Contains('name.IndexOfAny(System.IO.Path.GetInvalidFileNameChars()) >= 0')) 'edit.invalidFileName'
Check ($edit.Contains('name.Length == 0')) 'edit.emptyName'
Check ($edit.Contains('if (picker.ShowDialog() != true) return;')) 'edit.cancelNoChange'
Check ($edit.Contains('picker.OpenAppsCheck.IsChecked = string.Equals(existing.Mode, "OpenAndMove", StringComparison.OrdinalIgnoreCase);')) 'edit.modePrefill'
Check ($edit.Contains('picker.RememberMinimizedCheck.IsChecked = existing.RememberMinimized;')) 'edit.rememberMinimizedPrefill'
Check ($edit.Contains('picker.NameBox.Text = old;')) 'edit.namePrefill'
Check ($edit.Contains('existing.Mode')) 'edit.existingMode'
Check ($edit.Contains('existing.RememberMinimized')) 'edit.existingRememberMinimized'
Check ($edit.Contains('existing.SavedAt')) 'edit.existingSavedAt'
Check ($edit.Contains('existing.Windows')) 'edit.existingWindows'
Check ($edit.Contains('existing.Name') -or $edit.Contains('old')) 'edit.existingName'

# Shared picker has name field; no checkbox lost; existing saved-only rows are injected.
Check ($pickerXaml.Contains('x:Name="NameBox"')) 'picker.nameBox'
Check ($pickerXaml.Contains($nameLabel)) 'picker.nameLabel'
Check ($pickerXaml.Contains('Grid.Row="0"')) 'picker.nameGridRow0'
Check (-not $pickerXaml.Contains($oldPrompt)) 'picker.oldPromptRemoved'
Check ($pickerCs.Contains('public WindowEntry Original;')) 'picker.original'
Check ($pickerCs.Contains('public bool SavedOnly;')) 'picker.savedOnly'
Check ($pickerCs.Contains('static PickerRow FindRow(IEnumerable<PickerRow> list, string proc, string title)')) 'picker.findRow'
Check ($pickerCs.Contains('string.Equals(r.Info.Proc, p, StringComparison.OrdinalIgnoreCase)')) 'picker.procMatch'
Check ($pickerCs.Contains('string.Equals(r.Info.Title, t, StringComparison.OrdinalIgnoreCase)')) 'picker.titleMatch'
Check ($pickerCs.Contains('match.Selected = true;')) 'picker.existingStillSelected'
Check ($pickerCs.Contains('match.Desktop = s.Desktop;')) 'picker.existingDesktopPreserved'
Check ($pickerCs.Contains('Selected = true,') -and $pickerCs.Contains('SavedOnly = true')) 'picker.savedOnlySelected'
Check ($pickerCs.Contains('Original = CopyWindowEntry(s)')) 'picker.originalCopied'
Check ($pickerCs.Contains('SavedToWindowInfo(s)')) 'picker.savedToInfo'
Check ($pickerCs.Contains('windows != null')) 'picker.openWindowsKept'

# saved-only output preserves all fields; only Desktop can change. Unselected saved-only disappears.
Check ($pickerCs.Contains('if (!r.Selected) continue;')) 'output.unselectedSkipped'
Check ($pickerCs.Contains('if (r.SavedOnly && r.Original != null)')) 'output.savedOnly'
Check ($pickerCs.Contains('WindowEntry copy = CopyWindowEntry(r.Original);')) 'output.copy'
Check ($pickerCs.Contains('copy.Desktop = r.Desktop;')) 'output.savedOnlyDesktop'
Check ($pickerCs.Contains('copy.Desktop') -and -not $pickerCs.Contains('copy.X =')) 'output.savedOnlyNoResetX'
foreach ($field in @('Proc','Path','Title','Monitor','X','Y','Width','Height','Minimized','Maximized','SourcePath','Desktop')) {
    Check ([regex]::IsMatch($pickerCs, 'static WindowEntry CopyWindowEntry[\s\S]*?' + [regex]::Escape($field) + '\s*=')) ('copy.field.' + $field)
}
Check ($pickerCs.Contains('Proc = s.Proc ?? ""')) 'copy.proc'
Check ($pickerCs.Contains('Path = s.Path ?? ""')) 'copy.path'
Check ($pickerCs.Contains('Title = s.Title ?? ""')) 'copy.title'
Check ($pickerCs.Contains('Monitor = s.Monitor ?? ""')) 'copy.monitor'
Check ($pickerCs.Contains('SourcePath = s.SourcePath ?? ""')) 'copy.sourcePath'
Check ($pickerCs.Contains('Desktop = s.Desktop')) 'copy.desktop'
Check ($pickerCs.Contains('SourcePath = r.Added ? (w.Path ?? "") : (r.Original == null ? "" : (r.Original.SourcePath ?? ""))')) 'output.openSourcePathPreserved'

# Currently open + added windows keep original behavior; modes / minimized retained.
Check ($saveOnly.Contains('picker.NameBox.Text')) 'saveNew.nameInside'
Check (-not $saveOnly.Contains('AskWindowName')) 'saveNew.noSeparateNameDialog'
Check ($ok.Contains('string mode = OpenAppsCheck.IsChecked == true ? "OpenAndMove" : "MoveOnly";')) 'mode.openAndMove'
Check ($ok.Contains('Mode = mode;')) 'mode.result'
Check ($ok.Contains('RememberMinimized = RememberMinimizedCheck.IsChecked == true;')) 'minimized.result'
Check ($ok.Contains('Desktop = r.Desktop')) 'desktop.result'
Check ($ok.Contains('SourcePath = r.Added')) 'added.sourcePath'
Check ($ok.Contains('if (Result.Count > 0) WindowLayoutStore.pendingRememberMinimized = RememberMinimized;')) 'minimized.pending'
Check ($win.Contains('public int Desktop;')) 'data.desktopKept'
Check ($win.Contains('public string SourcePath;')) 'data.sourcePathKept'
Check ($win.Contains('Desktop = w.desktop < 0 ? 0 : w.desktop')) 'data.desktopCompat'
Check ($win.Contains('d.rememberMinimized.HasValue ? d.rememberMinimized.Value : true')) 'data.rememberMinimizedCompat'

# C#5 safety in edited picker code (project restriction).
Check (-not ($pickerCs -match '\$"')) 'csharp5.noInterpolation'
Check (-not $pickerCs.Contains('nameof(')) 'csharp5.noNameof'
Check (-not $pickerCs.Contains('?.')) 'csharp5.noNullCond'
Check (-not $pickerCs.Contains('??=')) 'csharp5.noCoalesceAssign'

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
Write-Output ('HARNESS_FAIL=' + $fail)
exit $fail
