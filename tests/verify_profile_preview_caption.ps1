. "$PSScriptRoot\Verify-Lib.ps1"

# Profile preview caption placement: source-level harness (ASCII-only .ps1).
$xaml = Src 'MainWindow.xaml'
$profiles = Src 'MainWindow.Profiles.cs'

$borderPos = $xaml.IndexOf('<Border Grid.Row="1"')
$capPos = $xaml.IndexOf('x:Name="ProfilePreviewCaption"')
if ($borderPos -ge 0) { $beforeField = $xaml.Substring(0, $borderPos) } else { $beforeField = $xaml }
$inField = $borderPos -ge 0 -and $capPos -gt $borderPos

$capTag = ''
$m = [regex]::Match($xaml, '(?s)<StackPanel x:Name="ProfilePreviewCaption".*?</StackPanel>')
if ($m.Success) { $capTag = $m.Value }

$placementOk = $inField -and -not $beforeField.Contains('ProfilePreviewCaption') -and
  $capTag.Contains('HorizontalAlignment="Left"') -and
  $capTag.Contains('VerticalAlignment="Top"') -and
  $capTag.Contains('Margin="6,4,0,0"') -and
  $capTag.Contains('x:Name="ProfilePreviewCaptionIcon"') -and
  $capTag.Contains('x:Name="ProfilePreviewCaptionText"') -and
  $capTag.Contains('Foreground="#8B8B95"') -and
  $capTag.Contains('IsHitTestVisible="False"')
Check $placementOk 'caption.inFieldTopLeft'

$checksOk = $beforeField.Contains('x:Name="PreviewSchemeCheck"') -and
  $beforeField.Contains('x:Name="PreviewIconsCheck"') -and
  $beforeField.Contains('x:Name="PreviewWindowsCheck"')
Check $checksOk 'caption.checkboxRowIntact'

$hintOk = -not $xaml.Contains('x:Name="ProfilePreviewHint"') -and
  -not $profiles.Contains('ProfilePreviewHint')
Check $hintOk 'caption.hintRemoved'

Finalize
