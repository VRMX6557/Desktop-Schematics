$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference='Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$script:fail=0
function Check([bool]$ok,[string]$name) {
  if ($ok) { Write-Output ("PASS " + $name) } else { Write-Output ("FAIL " + $name); $script:fail++ }
}
function ReadText([string]$p) { return [System.IO.File]::ReadAllText($p, [System.Text.Encoding]::UTF8) }
function U([int[]]$codes) {
  $sb = New-Object System.Text.StringBuilder
  foreach ($c in $codes) { [void]$sb.Append([char]$c) }
  return $sb.ToString()
}
$root=(Join-Path $repo 'Desktop Schematics')
# ShotViewer was split into three partial files (flow B); inspect all of them.
$sv=(ReadText (Join-Path $root 'ShotViewer.cs')) +
    (ReadText (Join-Path $root 'ShotViewer.Compare.cs')) +
    (ReadText (Join-Path $root 'ShotViewer.Bounds.cs'))
$st=ReadText (Join-Path $root 'Settings.cs')
$sWindows=U @(0x041E,0x043A,0x043D,0x0430)

# Task 1: model, marks and the Windows group
Check ($sv.Contains('public MarkedName DisplayName')) 'compare.displayNameProp'
Check ($sv.Contains('NameMarks.SchemeName(')) 'compare.markPreset'
Check ($sv.Contains('NameMarks.IconName(')) 'compare.markIcon'
Check ($sv.Contains('NameMarks.WindowName(')) 'compare.markWindow'
Check ($sv.Contains('BuildCompareGroup(Loc.T("' + $sWindows + '"), WindowShots())')) 'compare.groupWindows'
Check ($sv.Contains('static List<CompareShot> WindowShots()')) 'compare.windowShotsMethod'
Check ($sv.Contains('WindowLayoutStore.List()')) 'compare.windowList'
Check ($sv.Contains('WindowLayoutStore.ShotPathOf(name)')) 'compare.windowShotPath'
Check ($sv.Contains('string.IsNullOrEmpty(s.DisplayName.Text)')) 'compare.groupHeaderDisplay'
Check ($sv.Contains('IsEnabled = false')) 'compare.emptyGroup'

# Task 2: original category, caption and date
Check ($sv.Contains('WindowLayoutStore.Dir')) 'compare.categoryWindow'
Check ($sv.Contains('IconLayoutStore.Dir')) 'compare.categoryIcon'
Check ($sv.Contains('static MarkedName DisplayOf(')) 'compare.displayOf'
Check ($sv.Contains('originalDisplayName')) 'compare.captionDisplay'
# Window-layout date now comes from the saved layout timestamp, not the shared
# app.windows.json file modification time (idea #7).
Check ($sv.Contains('WindowLayoutStore.Load(name)') -and $sv.Contains('SavedAt')) 'compare.modifiedWindow'

# Task 3: localized tooltip
Check ($sv.Contains('ToolTip = Loc.T(')) 'compare.tooltipLocalized'
Check ($st.Contains('window layout screenshot to compare')) 'compare.tooltipKeyEn'

# Все схемы в меню сравнения: схемы без снимка показываются недоступными,
# жёсткая ширина, равная ширине кнопки, убрана (иначе имена обрезаются).
Check (!$sv.Contains('Width = compareMenuWidth')) 'compare.noFixedWidth'
Check ($sv.Contains('IsEnabled = File.Exists(path)')) 'compare.allSchemesListed'
# Оба списка (_меню и подменю) авторазмера по своим элементам, с запасом по краям.
Check ($sv.Contains('Width = double.NaN')) 'compare.autoWidth'
Check ($sv.Contains('Padding = new Thickness(12, 4, 24, 4)')) 'compare.itemPadding'
Check ($sv.Contains('HorizontalContentAlignment = HorizontalAlignment.Stretch')) 'compare.horizontalStretch'
Write-Output ("RESULT=" + $(if ($script:fail -eq 0) { 'PASS' } else { 'FAIL' }))
Write-Output ("FAIL=" + $script:fail)
Finalize
