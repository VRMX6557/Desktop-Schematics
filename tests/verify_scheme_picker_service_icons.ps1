# RED/GREEN harness: service items of the scheme picker have their own icons.
# Pure ASCII; Russian strings are assembled by U() when needed.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0

$settings = try { Src 'Settings.cs' } catch { '' }
$common = try { Src 'Themes\Common.xaml' } catch { '' }
$dark = try { Src 'Themes\Dark.xaml' } catch { '' }
$light = try { Src 'Themes\Light.xaml' } catch { '' }
$mark = try { Src 'MarkIconConverter.cs' } catch { '' }
$brush = try { Src 'SchemeIconBrushConverter.cs' } catch { '' }
$mw = try { Src 'MainWindow.xaml' } catch { '' }
$scheme = try { Src 'MainWindow.Scheme.cs' } catch { '' }

$itemStart = $mw.IndexOf('<ComboBox.ItemTemplate>')
$itemEnd = $mw.IndexOf('</ComboBox.ItemTemplate>', $itemStart)
$item = if ($itemStart -ge 0 -and $itemEnd -gt $itemStart) { $mw.Substring($itemStart, $itemEnd - $itemStart) } else { '' }

function MethodBody([string]$src, [string]$sig) {
  $m = [regex]::Match($src, '\b' + $sig + '\([^)]*\)\s*\{([\s\S]*?)\n        \}')
  if ($m.Success) { return $m.Groups[1].Value }
  return ''
}

$enumStart = $settings.IndexOf('public enum NameKind')
$enumEnd = $settings.IndexOf('}', $enumStart)
$enum = if ($enumStart -ge 0 -and $enumEnd -gt $enumStart) { $settings.Substring($enumStart, $enumEnd - $enumStart) } else { '' }
Check ($enum -match '\bNoScheme\b') 'service.enumNoScheme'
Check ($enum -match '\bCreateScheme\b') 'service.enumCreateScheme'

Check ($common -match 'CreateMarkGeometry') 'service.geometryCreate'
Check ($common -match 'M6,1 L6,11 M1,6 L11,6') 'service.geometryCreateFigures'

Check ($dark -match 'x:Key="EmptySchemeIconBrush"\s+Color="#FFC8C8CE"') 'service.darkEmptyBrush'
Check ($dark -match 'x:Key="CreateSchemeIconBrush"\s+Color="#FF0E8CD5"') 'service.darkCreateBrush'
Check ($light -match 'x:Key="EmptySchemeIconBrush"\s+Color="#FF404048"') 'service.lightEmptyBrush'
Check ($light -match 'x:Key="CreateSchemeIconBrush"\s+Color="#FF0E75BC"') 'service.lightCreateBrush'

Check ($mark -match 'case\s+NameKind\.NoScheme:\s*return app\.TryFindResource\("SchemeMarkGeometry"\) as Geometry;') 'service.markNoScheme'
Check ($mark -match 'case\s+NameKind\.CreateScheme:\s*return app\.TryFindResource\("CreateMarkGeometry"\) as Geometry;') 'service.markCreate'
Check ($mark -match 'case\s+NameKind\.None:\s*return null;') 'service.noneStillNull'

Check ($brush -match 'item\.Kind == NameKind\.NoScheme\)\s*return app\.TryFindResource\("EmptySchemeIconBrush"\) as Brush;') 'service.brushNoScheme'
Check ($brush -match 'item\.Kind == NameKind\.CreateScheme\)\s*return app\.TryFindResource\("CreateSchemeIconBrush"\) as Brush;') 'service.brushCreate'
Check ($brush -match 'SchemeDataSunBrush') 'service.oldBranchesKept'
Check ($brush -match 'SchemeDataMoonBrush') 'service.oldBranchesKeptMoon'

Check ($scheme -match 'new MarkedName\(NameKind\.NoScheme, "-"\)') 'service.emptyNameKept'
Check ($scheme -match 'new MarkedName\(NameKind\.CreateScheme, PickerCreateText\)') 'service.createNameKept'
Check ($item -match '<TextBlock Text="\{Binding Text\}"') 'service.textBindingKept'
Check ($item -match 'DataTrigger Binding="\{Binding Kind\}"\s+Value="\{x:Static local:NameKind\.NoScheme\}"') 'service.textHiddenForEmpty'
Check ($item -match 'Value="Collapsed"') 'service.textHiddenForEmptyCollapsed'
Check ($mw -match 'MinWidth="130"') 'service.autofitMinWidthKept'
Check ($mw -match 'MaxWidth="360"') 'service.autofitMaxWidthKept'
Check ($scheme -match 'UpdateSchemePickerWidth\(\);') 'service.autofitCallKept'

$scheme = try { Src 'MainWindow' } catch { '' }
Check ($scheme -match 'static NameKind SelectedNameKind\(object selected\)') 'service.selectedKindHelper'
Check ($scheme -match 'NameKind kind = SelectedNameKind\(selected\);') 'service.selectionKindBranch'
Check ($scheme -match 'kind == NameKind\.CreateScheme') 'service.selectionCreateByKind'
Check ($scheme -match 'kind == NameKind\.NoScheme') 'service.selectionEmptyByKind'
Check ($scheme -match 'NameKind kind = SelectedNameKind\(SchemePicker\.SelectedItem\);') 'service.saveKindBranch'
Check ($scheme -match 'kind == NameKind\.NoScheme \|\| kind == NameKind\.CreateScheme') 'service.saveServiceByKind'
Check ($scheme -match 'NameMarks\.SchemeName\(editingScheme\.name, editingScheme\.HasBrightnessData, editingScheme\.HasDimmingData\)') 'service.refreshSelectedFlags'
Check ($scheme -match 'IndexOf\(saved\)') 'service.savedSelectedFromItems'

# Остатки name-based логики: служебные пункты отличаются только Kind.
$allScheme = Src 'MainWindow.Scheme.cs'
$menuBody = MethodBody $allScheme 'SchemeNameFromMenu'
$tabBody = MethodBody $allScheme 'MainTabs_SelectionChanged'
$createdBody = MethodBody $allScheme 'CreateSchemeFromCurrentState'
$renamedBody = MethodBody $allScheme 'BtnSchemeRename_Click'
$dupBody = MethodBody $allScheme 'BtnSchemeDuplicate_Click'
Check ($menuBody.Contains('mark.Kind != NameKind.Scheme')) 'service.menuKindOnly'
Check (-not ($menuBody -match 'raw\s*==\s*"-"')) 'service.menuNoDashNameCheck'
Check (-not ($menuBody.Contains('PickerCreateText'))) 'service.menuNoCreateNameCheck'
Check ($tabBody.Contains('SelectedNameKind(SchemePicker.SelectedItem) == NameKind.NoScheme')) 'service.tabEmptyByKind'
Check (-not ($tabBody -match 'RawSchemeName\(SchemePicker\.SelectedItem\)\s*==\s*"-"')) 'service.tabNoDashNameCheck'
Check ($createdBody.Contains('IndexOf(saved)') -and $createdBody.Contains('HasBrightnessData') -and $createdBody.Contains('HasDimmingData')) 'service.createdItemFlags'
Check ($renamedBody.Contains('IndexOf(saved)') -and $renamedBody.Contains('HasBrightnessData') -and $renamedBody.Contains('HasDimmingData')) 'service.renamedItemFlags'
Check ($dupBody.Contains('IndexOf(saved)') -and $dupBody.Contains('HasBrightnessData') -and $dupBody.Contains('HasDimmingData')) 'service.duplicatedItemFlags'

Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
