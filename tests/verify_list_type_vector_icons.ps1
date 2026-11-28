. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0

$settings = Src 'Settings.cs'
$common = Src 'Themes/Common.xaml'
$dark = Src 'Themes/Dark.xaml'
$light = Src 'Themes/Light.xaml'
$codeDir = Join-Path (Split-Path -Parent $PSScriptRoot) 'Desktop Schematics'
$converterPath = Join-Path $codeDir 'MarkIconConverter.cs'
$converter = if ([System.IO.File]::Exists($converterPath)) { ReadText $converterPath } else { '' }

Check ($settings.Contains('public enum NameKind') -and $settings.Contains('Profile') -and $settings.Contains('Scheme') -and $settings.Contains('Icon') -and $settings.Contains('Window')) 'icons.nameKind'
Check ($settings.Contains('class MarkedName') -and $settings.Contains('public NameKind Kind') -and $settings.Contains('public string Name') -and $settings.Contains('public string Text')) 'icons.markedName'
Check ($settings.Contains('public static MarkedName ProfileName') -and $settings.Contains('public static MarkedName SchemeName') -and $settings.Contains('public static MarkedName IconName') -and $settings.Contains('public static MarkedName WindowName')) 'icons.factoryReturnsType'
Check ($common.Contains('x:Key="ProfileMarkGeometry"') -and $common.Contains('x:Key="SchemeMarkGeometry"') -and $common.Contains('x:Key="IconMarkGeometry"') -and $common.Contains('x:Key="WindowMarkGeometry"')) 'icons.geometryKeys'
Check ($converter.Contains('IValueConverter') -and $converter.Contains('ProfileMarkGeometry') -and $converter.Contains('WindowMarkGeometry')) 'icons.converter'
Check ($common.Contains('x:Key="ListMarkIcon"') -and $common.Contains('Setter Property="Stroke" Value="{DynamicResource ApplyIconGlyph}"') -and $common.Contains('Setter Property="StrokeThickness" Value="1.2"')) 'icons.style'
Check ($dark.Contains('x:Key="ApplyIconGlyph"') -and $light.Contains('x:Key="ApplyIconGlyph"')) 'icons.themeToken'
Check ($common.Contains('M1.2,2.2') -and $common.Contains('M4.6,4.6') -and $common.Contains('M1,1.5') -and $common.Contains('M4.5,1')) 'icons.geometryFigures'
Check ([regex]::IsMatch($settings, '(?s)public override string ToString\(\)\s*\{\s*return Text;\s*\}')) 'icons.plainToString'
Check ([regex]::IsMatch($settings, '(?s)public string Text\s*\{\s*get\s*\{\s*return Name \?\? "";\s*\}\s*\}')) 'icons.textProperty'

# Task 2: typed names feed icon+text templates in the three main lists and preview.
$main = Src 'MainWindow.xaml'
$mainCode = Src 'MainWindow.xaml.cs'
$profiles = Src 'MainWindow.Profiles.cs'
$scheme = Src 'Scheme.cs'
Check ($main.Contains('local:MarkIconConverter') -and $main.Contains('x:Key="MarkIcon"')) 'icons.converterResource'
Check ($main.Contains('BooleanToVisibilityConverter') -and $main.Contains('x:Key="MarksVisible"')) 'icons.visibilityResource'
Check ([regex]::Matches($main, [regex]::Escape('{Binding DisplayName.Kind, Converter={StaticResource MarkIcon}}')).Count -ge 3) 'icons.threeListIcons'
Check ($main.Contains('{Binding DisplayName.Text}') -and $main.Contains('Source={x:Static local:AppUiSettings.Marks}')) 'icons.listTextAndToggle'
Check ($main.Contains('x:Name="ProfilePreviewCaptionIcon"') -and $main.Contains('x:Name="ProfilePreviewCaptionText"')) 'icons.previewCaption'
Check ($scheme.Contains('public MarkedName DisplayName') -and $mainCode.Contains('public MarkedName DisplayName') -and $profiles.Contains('public MarkedName DisplayName')) 'icons.displayNameType'
Check ($profiles.Contains('ProfilePreviewCaptionIcon.Data') -and $profiles.Contains('ProfilePreviewCaptionText.Text')) 'icons.previewCode'

Write-Output ('HARNESS_FAIL=' + $fail)
exit $fail
