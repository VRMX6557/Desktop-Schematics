# RED/GREEN harness: scheme brightness/dimming sliders use distinct theme colors.
# Pure ASCII; Russian strings are assembled by U() when needed.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0

$common = try { Src 'Themes/Common.xaml' } catch { '' }
$dark = try { Src 'Themes/Dark.xaml' } catch { '' }
$light = try { Src 'Themes/Light.xaml' } catch { '' }

function StyleBody([string]$src, [string]$key) {
  $start = $src.IndexOf('<Style x:Key="' + $key + '"')
  if ($start -lt 0) { return '' }
  $end = $src.IndexOf('</Style>', $start)
  if ($end -le $start) { return '' }
  return $src.Substring($start, $end - $start)
}

function GlobalSliderBody([string]$src) {
  $start = $src.IndexOf('<Style TargetType="Slider">')
  if ($start -lt 0) { return '' }
  $end = $src.IndexOf('</Style>', $start)
  if ($end -le $start) { return '' }
  return $src.Substring($start, $end - $start)
}

# --- Task 1: parameterized template and named styles ---
Check ($common -ne '') 'common.file'
$base = GlobalSliderBody $common
Check ($base -match '<Setter Property="Tag" Value="\{DynamicResource Accent\}"\s*/>') 'style.tagDefault'
Check ($base -match 'Background="\{Binding Tag, RelativeSource=\{RelativeSource AncestorType=\{x:Type Slider\}\}\}"') 'style.fillFromTag'
Check ($base -match 'Value="\{Binding Tag, RelativeSource=\{RelativeSource AncestorType=\{x:Type Slider\}\}\}"') 'style.hoverFromTag'
Check ($base -match 'Height" Value="18"' -and $base -match 'Background="\{DynamicResource BtnBg\}"' -and $base -match '<Setter Property="Opacity" Value="0.45"/>') 'style.globalAccentKept'
$bright = StyleBody $common 'SchemeBrightnessSlider'
$dim = StyleBody $common 'SchemeDimmingSlider'
Check ($bright -match 'BasedOn="\{StaticResource \{x:Type Slider\}\}"' -and $bright -match 'Value="\{DynamicResource DisplaySunBorder\}"') 'style.brightness'
Check ($dim -match 'BasedOn="\{StaticResource \{x:Type Slider\}\}"' -and $dim -match 'Value="\{DynamicResource DisplayMoonBorder\}"') 'style.dimming'
Check ($dark -match 'x:Key="DisplaySunBorder" Color="#FFB98A22"' -and $dark -match 'x:Key="DisplayMoonBorder" Color="#FF8B62D6"' -and $light -match 'x:Key="DisplaySunBorder" Color="#FFE9B824"' -and $light -match 'x:Key="DisplayMoonBorder" Color="#FF8B62D6"') 'theme.brushes'

Write-Output ("HARNESS_FAIL=" + $fail)
Finalize
