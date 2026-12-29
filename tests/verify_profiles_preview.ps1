$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$fail = 0
$dir = Join-Path (Split-Path -Parent $PSScriptRoot) 'Desktop Schematics'
function ReadText([string]$path) {
  if (Test-Path -LiteralPath $path) { return [System.IO.File]::ReadAllText($path, [System.Text.Encoding]::UTF8) }
  return ''
}
$helper = ReadText (Join-Path $dir 'PreviewHelper.cs')
$presets = ReadText (Join-Path $dir 'MainWindow.Profiles.cs')
$icons = ReadText (Join-Path $dir 'MainWindow.xaml.cs')
$windows = ReadText (Join-Path $dir 'MainWindow.Windows.cs')
$code = $presets + "`n" + $icons + "`n" + $windows

Check ($helper -ne '') 'preview.helperExists'
Check ($helper.Contains('public static class PreviewHelper')) 'preview.helperClass'
Check ($helper.Contains('public static BitmapImage LoadShot(string path, ref BitmapImage cache)')) 'preview.loadShot'
Check ($helper.Contains('public static string RenderMonitors(')) 'preview.renderMonitors'
Check ($helper.Contains('public static void OpenShot(')) 'preview.openShot'
Check ($presets.Contains('PreviewHelper.RenderMonitors(')) 'preview.presetsUsesHelper'
Check ($presets.Contains('PreviewHelper.OpenShot(')) 'preview.presetsUsesHelper'
Check ($icons.Contains('PreviewHelper.LoadShot(')) 'preview.iconsUsesHelper'
Check ($icons.Contains('PreviewHelper.OpenShot(')) 'preview.iconsUsesHelper'
Check ($windows.Contains('PreviewHelper.LoadShot(')) 'preview.windowsUsesHelper'
Check ($windows.Contains('PreviewHelper.OpenShot(')) 'preview.windowsUsesHelper'
Check (-not $code.Contains('new BitmapImage()')) 'preview.noDuplicateShotLoader'
Check (-not $code.Contains('BitmapCacheOption.OnLoad')) 'preview.noDuplicateShotCache'
Check (-not $code.Contains('new FileStream(')) 'preview.noDuplicateStream'
Finalize
