# RED/GREEN harness: icon tint engine (iOS "Tinted" style).
# Pure ASCII; Russian strings are assembled by U().
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0

$dir = Join-Path (Split-Path -Parent $PSScriptRoot) 'Desktop Schematics'
$colorUtilsPath = Join-Path $dir 'ColorUtils.cs'
$tintOptionsPath = Join-Path $dir 'TintOptions.cs'
$iconTinterPath = Join-Path $dir 'IconTinter.cs'

Check ((Test-Path -LiteralPath $colorUtilsPath)) 'tint.files.colorUtils'
Check ((Test-Path -LiteralPath $tintOptionsPath)) 'tint.files.tintOptions'
Check ((Test-Path -LiteralPath $iconTinterPath)) 'tint.files.iconTinter'

$colorUtils = if (Test-Path -LiteralPath $colorUtilsPath) { (ReadText $colorUtilsPath) } else { '' }
$tintOptions = if (Test-Path -LiteralPath $tintOptionsPath) { (ReadText $tintOptionsPath) } else { '' }
$iconTinter = if (Test-Path -LiteralPath $iconTinterPath) { (ReadText $iconTinterPath) } else { '' }

Check ($colorUtils.Contains('RgbToHsl')) 'tint.colorUtils.rgbToHsl'
Check ($colorUtils.Contains('HslToRgb')) 'tint.colorUtils.hslToRgb'
Check ($colorUtils.Contains('static double Luma')) 'tint.colorUtils.luma'
Check ($colorUtils.Contains('Clamp01')) 'tint.colorUtils.clamp01'

Check ($tintOptions.Contains('Color1')) 'tint.options.color1'
Check ($tintOptions.Contains('Color2')) 'tint.options.color2'
Check ($tintOptions.Contains('GradientMode')) 'tint.options.gradientMode'
Check ($tintOptions.Contains('GradientAngle')) 'tint.options.gradientAngle'
Check ($tintOptions.Contains('Saturation')) 'tint.options.saturation'
Check ($tintOptions.Contains('Opacity')) 'tint.options.opacity'
Check ($tintOptions.Contains('BackgroundColor')) 'tint.options.backgroundColor'

Check ($iconTinter.Contains('public static BitmapSource Tint(BitmapSource source, TintOptions options)')) 'tint.engine.tintMethod'
Check ($iconTinter.Contains('WriteableBitmap')) 'tint.engine.writeableBitmap'
Check ($iconTinter.Contains('source.CopyPixels')) 'tint.engine.copyPixels'
Check ($iconTinter.Contains('Parallel.For')) 'tint.engine.parallelFor'
Check ($iconTinter.Contains('public static BitmapSource TintByPath')) 'tint.engine.tintByPath'

Finalize
