# RED/GREEN harness: profile dialog combo items use a DataTemplate instead of a shared UIElement.
# Pure ASCII .ps1; Russian strings are assembled by U() when needed.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$xaml = try { Src 'ProfileDialog.xaml' } catch { '' }
$code = try { Src 'ProfileDialog.xaml.cs' } catch { '' }

$s = $code.IndexOf('static void Fill(')
$e = if ($s -ge 0) { $code.IndexOf('static string Pick(', $s) } else { -1 }
$fill = if ($s -ge 0 -and $e -gt $s) { $code.Substring($s, $e - $s) } else { '' }

Check ($xaml -match 'MarkIconConverter') 'xaml.converter'
Check ($xaml -match 'DataTemplate') 'xaml.template'
Check ($xaml -match 'Converter=\{StaticResource MarkIcon\}') 'xaml.markBinding'
Check ($fill -match 'new MarkedName\(') 'code.markedName'
Check ($fill -match 'ContentTemplate') 'code.contentTemplate'
Check ($fill -notmatch 'box\.ItemTemplate') 'code.noItemTemplate'
Check ([regex]::Matches($fill, 'ContentTemplate').Count -ge 2) 'code.templateBothItems'
Check ($fill -match 'Foreground = dim') 'code.categoryDim'
Check ($fill -notmatch 'MarkVisual\.Label') 'code.noLabel'
Check ($fill -match 'Tag = ProfileStore\.None') 'code.tagPreserved'

Finalize
