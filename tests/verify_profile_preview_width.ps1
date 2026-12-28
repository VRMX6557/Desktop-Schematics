. "$PSScriptRoot\Verify-Lib.ps1"

# Width-based profile preview: source-level harness (ASCII-only .ps1).
$helper = Src 'PreviewHelper.cs'
$xaml = Src 'MainWindow.xaml'
$profiles = Src 'MainWindow.Profiles.cs'

function MethodBody([string]$src, [string]$sig) {
  $m = [regex]::Match($src, '\b' + $sig + '\([^)]*\)\s*\{([\s\S]*?)\n        \}')
  if ($m.Success) { return $m.Groups[1].Value }
  return ''
}

$render = MethodBody $helper 'RenderMonitors'

Check ($render.Contains('double scale = (cw - 30) / Math.Max(1, maxX - minX)') -and
       -not $render.Contains('Math.Min((cw - 30)')) 'preview.widthScale'
Check ($render.Contains('canvas.Height = Math.Max(ch, (maxY - minY) * scale + 30)')) 'preview.canvasHeight'
Check ($render.Contains('double cw = canvas.ActualWidth > 10 ? canvas.ActualWidth : (canvas.Width > 10 ? canvas.Width : 520)')) 'preview.widthFallback'

$sv = '<ScrollViewer x:Name="ProfilePreviewScroll" VerticalScrollBarVisibility="Auto" HorizontalScrollBarVisibility="Disabled" SizeChanged="ProfilePreviewScroll_SizeChanged">'
Check ($xaml.Contains($sv) -and
       $xaml.IndexOf('ProfilePreviewScroll') -lt $xaml.IndexOf('x:Name="ProfilePreviewCanvas"') -and
       [regex]::IsMatch($xaml, '(?s)x:Name="ProfilePreviewCanvas"[^>]*Width="\{Binding ActualWidth, ElementName=ProfilePreviewScroll\}"[^>]*Cursor="Hand"[^>]*MouseLeftButtonUp="ProfilePreview_Click"') -and
       [regex]::IsMatch($xaml, '(?s)x:Name="ProfilePreviewImage"[^>]*IsHitTestVisible="False"')) 'preview.scrollHost'

# The preview is first rendered before layout measures the ScrollViewer; redraw
# after its size is known so the scale uses the real panel width.
$sizeChanged = MethodBody $profiles 'ProfilePreviewScroll_SizeChanged'
Check ($profiles.Contains('bool previewResizing') -and
       $sizeChanged.Contains('RenderProfilePreview()') -and
       $sizeChanged.Contains('previewResizing')) 'preview.realWidth'

Finalize
