. "$PSScriptRoot\Verify-Lib.ps1"

# Profile preview independence, clickable shot and icon screenshot refresh (ASCII-only .ps1).
$xaml = Src 'MainWindow.xaml'
$profiles = Src 'MainWindow.Profiles.cs'
$icons = Src 'MainWindow.Icons.cs'

function MethodBody([string]$src, [string]$sig) {
  $m = [regex]::Match($src, '\b' + $sig + '\([^)]*\)\s*\{([\s\S]*?)\n        \}')
  if ($m.Success) { return $m.Groups[1].Value }
  return ''
}

$panelPos = $xaml.IndexOf('x:Name="PreviewOnlyPanel"')
$canvasPos = $xaml.IndexOf('x:Name="ProfilePreviewCanvas"')
$imagePos = $xaml.IndexOf('x:Name="ProfilePreviewImage"')
$between = ''
if ($panelPos -ge 0 -and $canvasPos -gt $panelPos) {
  $between = $xaml.Substring($panelPos, $canvasPos - $panelPos)
}
$canvasTag = [regex]::Match($xaml, '<Canvas[^>]*x:Name="ProfilePreviewCanvas"[^>]*>').Value
$imageTag = [regex]::Match($xaml, '<Image[^>]*x:Name="ProfilePreviewImage"[^>]*>').Value

# 1. Preview-only checkboxes live in a row above the preview field.
$rowOk = $panelPos -ge 0 -and $canvasPos -gt $panelPos -and $imagePos -gt $panelPos -and
  $xaml.Contains('<RowDefinition Height="Auto"/>') -and
  $xaml.Contains('<RowDefinition Height="*"/>') -and
  $between.Contains('x:Name="PreviewSchemeCheck"') -and
  $between.Contains('x:Name="PreviewIconsCheck"') -and
  $between.Contains('x:Name="PreviewWindowsCheck"') -and
  -not $between.Contains('Panel.ZIndex="1"')
Check $rowOk 'preview.checkboxRow'

# 2. Preview uses raw profile fields; Apply flags only affect Apply.
$helper = MethodBody $profiles 'ProfilePreviewName'
$path = MethodBody $profiles 'ProfilePreviewPath'
$render = MethodBody $profiles 'RenderProfilePreview'
$click = MethodBody $profiles 'ProfilePreview_Click'
$apply = MethodBody $profiles 'ProfileApplyFlag_Changed'
$independent = $helper.Contains('p.scheme') -and $helper.Contains('p.icons') -and
  $helper.Contains('p.windows') -and $helper.Contains('ProfileStore.None') -and
  $path.Contains('ProfilePreviewName(p)') -and $render.Contains('ProfilePreviewName(p)') -and
  $click.Contains('ProfilePreviewName(p)') -and
  -not $path.Contains('SchemeOf(') -and -not $path.Contains('IconsOf(') -and
  -not $path.Contains('WindowsOf(') -and -not $render.Contains('SchemeOf(') -and
  -not $click.Contains('SchemeOf(') -and
  -not $apply.Contains('RenderProfilePreview(')
Check $independent 'preview.applyFlagsIndependent'

# 3. A click on the shot falls through to the Canvas handler.
$clickOk = $canvasTag.Contains('Cursor="Hand"') -and
  $canvasTag.Contains('MouseLeftButtonUp="ProfilePreview_Click"') -and
  $imageTag.Contains('IsHitTestVisible="False"')
Check $clickOk 'preview.shotClickable'

# 4. Icon screenshot preview is rebuilt after save and on selection.
$iconSel = MethodBody $icons 'IconList_SelectionChanged'
$iconSave = MethodBody $icons 'BtnIconSaveCurrent_Click'
$iconOk = $iconSel.Contains('RenderIconPreview()') -and
  $iconSave.Contains('RenderIconPreview()') -and
  $iconSave.Contains('currentShotPath = null') -and
  ($iconSave.Contains('currentShotImage = null') -or $iconSave.Contains('PreviewHelper.ReleaseShot(ref currentShotImage)'))
Check $iconOk 'icons.previewRefreshed'

# 5. ProfilePreview_Click loads schemes once and keeps the shot preview path.
$clickLoads = [regex]::Matches($click, [regex]::Escape('SchemeStore.LoadAll()')).Count
$clickSingleLoad = $clickLoads -eq 1 -and $click.Contains('FirstOrDefault') -and
  $click.Contains('SchemeLayout.Load') -and $click.Contains('PreviewHelper.OpenShot')
Check $clickSingleLoad 'preview.clickSingleSchemeLoad'

Finalize
