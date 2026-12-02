# RED/GREEN harness: approved Icons/Theme tab layout (mirrors Icons/Layout rhythm).
# Pure ASCII; Russian values are read from XAML, never embedded as literals.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0

$xaml = Src 'MainWindow.xaml'
$code = Src 'MainWindow.IconThemes.cs'

$tabs = [regex]::Matches($xaml, '<TabItem Header="[^"]+">')
$subCtl = $xaml.IndexOf('<TabControl x:Name="IconSubTabs"')
$winList = $xaml.IndexOf('x:Name="WindowList"')
$iconsPos = -1
$windowsPos = -1
foreach ($m in $tabs) {
  if ($subCtl -ge 0 -and $m.Index -le $subCtl) { $iconsPos = $m.Index }
  if ($winList -ge 0 -and $m.Index -le $winList) { $windowsPos = $m.Index }
}
$region = ''
if ($iconsPos -ge 0 -and $windowsPos -gt $iconsPos) { $region = $xaml.Substring($iconsPos, $windowsPos - $iconsPos) }

$subs = [regex]::Matches($region, '<TabItem Header="([^"]+)">')
$layoutPart = ''
$themePart = ''
if ($subs.Count -ge 3) {
  $layoutPart = $region.Substring($subs[1].Index, $subs[2].Index - $subs[1].Index)
  $themePart = $region.Substring($subs[2].Index)
}

Check ($region.Length -gt 0) 'layout.regionFound'
Check ($themePart.Contains('x:Name="ThemeList"') -and $themePart.Contains('x:Name="BtnIconThemeNew"')) 'layout.leftListPreserved'
Check ($themePart.Contains('x:Name="ThemeAskNew"') -and $themePart.Contains('x:Name="BtnThemeApply"')) 'layout.leftApplyPreserved'

# Action buttons removed from markup; actions remain in the card context menu only.
$buttonIds = @('x:Name="BtnThemeEdit"','x:Name="BtnThemeDuplicate"','x:Name="BtnThemeRename"','x:Name="BtnThemeDelete"')
$noButtons = $true
foreach ($id in $buttonIds) { if ($themePart.Contains($id)) { $noButtons = $false } }
Check $noButtons 'layout.noActionButtons'

# Context menu must offer exactly Edit / Duplicate / Delete, bound to existing handlers.
$ctxStart = $themePart.IndexOf('<ListBox.ContextMenu>')
$ctxEnd = $themePart.IndexOf('</ListBox.ContextMenu>')
$ctx = ''
if ($ctxStart -ge 0 -and $ctxEnd -gt $ctxStart) { $ctx = $themePart.Substring($ctxStart, $ctxEnd - $ctxStart) }
Check ($ctx.Contains('Click="IconThemeEdit_Click"') -and $ctx.Contains('Click="IconThemeDuplicate_Click"') -and $ctx.Contains('Click="IconThemeDelete_Click"')) 'layout.actionsInContextMenu'
Check (-not $ctx.Contains('Rename')) 'layout.noRenameInMenu'

# Right side mirrors Layout: one title, one meta line, one hint, one large preview.
$title = ''
$tm = [regex]::Match($themePart, 'x:Name="ThemePreviewTitle"[^>]*Text="([^"]+)"')
if ($tm.Success) { $title = $tm.Groups[1].Value }
Check ($title.Length -gt 0 -and -not $title.Contains('{')) 'layout.staticThemeTitle'
Check ($themePart.Contains('x:Name="ThemeMeta"')) 'layout.singleMetaLine'
$hint = ''
$hm = [regex]::Match($themePart, 'x:Name="ThemePreviewHint"[^>]*Text="([^"]+)"')
if ($hm.Success) { $hint = $hm.Groups[1].Value }
Check ($hint.Contains('1') -eq $false -and $hint.Length -gt 20 -and $hint.Contains('.')) 'layout.singleHint'
Check ($themePart.Contains('x:Name="ThemePreviewImage"')) 'layout.previewPresent'
Check ($themePart.Contains('x:Name="ThemePreviewImage" Width="96" Height="96"')) 'layout.previewSizeCapped'
Check (-not $themePart.Contains('x:Name="ThemeAccent"') -and -not $themePart.Contains('x:Name="ThemeSecondary"')) 'layout.noInlineFields'

# Form stays available but hidden until Edit; restore button stays at the bottom.
Check ($themePart.Contains('x:Name="ThemeFormPanel"') -and $themePart.Contains('Visibility="Collapsed"')) 'layout.formHiddenUntilEdit'
Check ($themePart.Contains('x:Name="BtnThemeRestore"')) 'layout.restoreButtonPreserved'

# Code-behind must not reference removed buttons.
$deadRefs = @('BtnThemeEdit','BtnThemeDuplicate','BtnThemeRename','BtnThemeDelete')
$codeOk = $true
foreach ($id in $deadRefs) { if ($code.Contains($id)) { $codeOk = $false } }
Check $codeOk 'layout.noDeadButtonRefs'
Check ($code.Contains('ThemeEditItem.IsEnabled') -and $code.Contains('ThemeDuplicateItem.IsEnabled') -and $code.Contains('ThemeDeleteItem.IsEnabled')) 'layout.contextMenuStateSync'

Finalize
