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
Check ($common.Contains('M1.5,3') -and $common.Contains('M5,7.75') -and $common.Contains('M1,1.5') -and $common.Contains('M4.5,1')) 'icons.geometryFigures'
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
Check ($main.Contains('{Binding DisplayName.Text}') -and -not $main.Contains('x:Name="SettingsMarks"')) 'icons.listTextAndToggle'
Check ($main.Contains('x:Name="ProfilePreviewCaptionIcon"') -and $main.Contains('x:Name="ProfilePreviewCaptionText"')) 'icons.previewCaption'
Check ($scheme.Contains('public MarkedName DisplayName') -and $mainCode.Contains('public MarkedName DisplayName') -and $profiles.Contains('public MarkedName DisplayName')) 'icons.displayNameType'
Check ($profiles.Contains('ProfilePreviewCaptionIcon.Data') -and $profiles.Contains('ProfilePreviewCaptionText.Text')) 'icons.previewCode'

# Task 3: dialogs, settings label, status and shot viewer all use typed marks.
$eventDlg = Src 'EventDialog.xaml.cs'
$hotkeyDlg = Src 'HotkeyDialog.xaml.cs'
$profileDlg = Src 'ProfileDialog.xaml.cs'
$renameDlg = Src 'RenameDialog.cs'
$eventXaml = Src 'EventDialog.xaml'
$hotkeyXaml = Src 'HotkeyDialog.xaml'
Check ($eventDlg.Contains('MarkedNameTemplate') -and $hotkeyDlg.Contains('MarkedNameTemplate') -and
       $eventXaml.Contains('MarkIconConverter') -and $hotkeyXaml.Contains('MarkIconConverter') -and
       $profileDlg.Contains('MarkVisual.GeometryFor') -and $renameDlg.Contains('MarkVisual.GeometryFor')) 'icons.dialogIcons'
$marksLabel = [string]::Concat([char]0x041C, [char]0x0435, [char]0x0442, [char]0x043A, [char]0x0438)
Check (-not $main.Contains('x:Name="SettingsMarks"')) 'icons.settingsLabel'
Check ($main.Contains('x:Name="StatusMark"') -and $main.Contains('x:Name="StatusLabel"') -and [regex]::IsMatch($mainCode, 'SetStatus\(string s,\s*NameKind\? kind') -and $mainCode.Contains('StatusMark.Data')) 'icons.statusIcon'
$compare = Src 'ShotViewer.Compare.cs'
$viewer = Src 'ShotViewer.cs'
Check ($compare.Contains('MarkVisual.Label') -and $compare.Contains('public MarkedName DisplayName') -and $viewer.Contains('static MarkedName DisplayOf')) 'icons.shotViewerIcons'

# Review Focus: five behavior classes named by the plan, pinned with their ids.
Check ($settings.Contains('ProfileName(string name) { return new MarkedName(NameKind.Profile, name); }') -and $settings.Contains('SchemeName(string name) { return new MarkedName(NameKind.Scheme, name); }') -and $settings.Contains('IconName(string name) { return new MarkedName(NameKind.Icon, name); }') -and $settings.Contains('WindowName(string name) { return new MarkedName(NameKind.Window, name); }')) 'icons.distinctKinds'
Check (([regex]::IsMatch($settings, '(?s)public static bool Marks\s*\{\s*get\s*\{\s*Get\("marks", "true"\);\s*return true;')) -and -not $main.Contains('x:Name="SettingsMarks"')) 'icons.marksToggle'
$testsDir = Split-Path -Parent $PSCommandPath
$legacyFiles = @('verify_compare_menu.ps1','verify_profile_marks.ps1','verify_windows_model.ps1','verify_scheme_picker.ps1','verify_settings_marks_label.ps1')
$legacy = ''
foreach ($f in $legacyFiles) { $lp = Join-Path $testsDir $f; if (Test-Path $lp) { $legacy += [System.IO.File]::ReadAllText($lp) } }
Check ($legacy.Contains('MarkedName') -and $legacy.Contains('DisplayName.Text')) 'icons.legacyHarnesses'
Check ($settings.Contains('public override string ToString() { return Text; }') -and $settings.Contains('public static MarkedName ProfileName(string name)')) 'icons.noMarksInData'
Check ($dark.Contains('#FF58B6FF') -and $light.Contains('#FF0E6FAE') -and $common.Contains('ProfileMarkGeometry') -and $common.Contains('WindowMarkGeometry')) 'icons.themeResources'

# Bug 1: the converter passes a null owner, so GeometryOf must resolve resources
# through Application.Current instead of returning null immediately.
Check ($converter.Contains('GeometryOf(null,') -and -not $converter.Contains('if (owner == null || !kind.HasValue) return null;')) 'icons.converterReturnsGeometry'

# Bug 2: Description is computed and serialized into app.profiles.json; on load
# JavaScriptSerializer tries to assign the read-only property and throws.
$profilesModel = Src 'Profiles.cs'
Check ([regex]::IsMatch($profilesModel, '(?s)\[ScriptIgnore\]\s*public string Description')) 'icons.profileDescriptionIgnored'

Write-Output ('HARNESS_FAIL=' + $fail)
exit $fail
