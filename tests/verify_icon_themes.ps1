# RED/GREEN harness for icon theme core.
# Pure ASCII; Russian strings are assembled by U().
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0

$code = try { Src 'Services.IconThemes.cs' } catch { '' }
$defaultName = U @(1055,1086,32,1091,1084,1086,1083,1095,1072,1085,1080,1102)

# Task 1: theme store and model.
Check ($code.Contains('public sealed class IconThemeEntry')) 'store.entryType'
Check ($code.Contains('public sealed class IconThemeState')) 'store.stateType'
Check ($code.Contains('public sealed class IconOriginalRecord')) 'store.originalType'
Check ($code.Contains('public string Id { get; set; }') -and $code.Contains('public string Name { get; set; }')) 'store.entryProperties'
Check ($code.Contains('public string Accent { get; set; }') -and $code.Contains('public string Secondary { get; set; }')) 'store.templateColors'
Check ($code.Contains('public bool Gradient { get; set; }') -and $code.Contains('public int CornerRadius { get; set; }')) 'store.templateShape'
Check ($code.Contains('public string Background { get; set; }') -and $code.Contains('public int Transparency { get; set; }')) 'store.templateSurface'
Check ($code.Contains('public bool BuiltIn { get; set; }')) 'store.builtInFlag'
Check ($code.Contains('public string ActiveId;') -and $code.Contains('public bool AskOnCreate;')) 'store.stateFields'
Check ($code.Contains('public string LinkPath;') -and $code.Contains('public string IconPath;') -and $code.Contains('public int IconIndex;')) 'store.originalFields'
Check ($code.Contains('public const string DefaultId = "default"')) 'store.defaultId'
Check ($code.Contains($defaultName)) 'store.defaultName'
Check ($code.Contains('app.icon_themes.json')) 'store.path'
Check ($code.Contains('app.icon_theme_originals.json')) 'store.originalsPath'
Check ($code.Contains('public static IconThemeState Load()')) 'store.load'
Check ($code.Contains('public static void Save(IconThemeState state)')) 'store.save'
Check ($code.Contains('public static IconThemeEntry EnsureDefault(IconThemeState state)')) 'store.ensureDefault'
Check ($code.Contains('public static IconThemeEntry Find(string id)')) 'store.find'
Check ($code.Contains('public static IconThemeEntry Add(string name)')) 'store.add'
Check ($code.Contains('public static IconThemeEntry Duplicate(string id)')) 'store.duplicate'
Check ($code.Contains('public static bool Rename(string id, string name)')) 'store.rename'
Check ($code.Contains('public static bool Remove(string id)')) 'store.remove'
Check ($code.Contains('public static bool SetActive(string id)')) 'store.setActive'
Check ($code.Contains('public static void SetAskOnCreate(bool value)')) 'store.setAsk'
Check ($code.Contains('public static List<IconOriginalRecord> LoadOriginals()')) 'store.loadOriginals'
Check ($code.Contains('public static void SaveOriginals(List<IconOriginalRecord> records)')) 'store.saveOriginals'
Check ($code.Contains('public static void RememberOriginal(string linkPath, string iconPath, int iconIndex)')) 'store.rememberOriginal'
Check ($code.Contains('Guid.NewGuid().ToString("N")')) 'store.guidIds'
Check ($code.Contains('Tools.WriteTextAtomic')) 'store.atomicWrites'
Check ($code.Contains('static bool IsDefault(string id)')) 'store.isDefaultHelper'
$boolGuards = ([regex]::Matches($code, 'if \(IsDefault\(id\)\) return false;')).Count
$entryGuards = ([regex]::Matches($code, 'if \(IsDefault\(id\)\) return null;')).Count
Check ($boolGuards -ge 2 -and $entryGuards -ge 1) 'store.defaultImmutable'
Check ($code.Contains('state.ActiveId = DefaultId;')) 'store.removeActiveFallsBack'

# Task 2: icon extraction, tint and COM icon location.
$art = try { Src 'Services.IconThemeArt.cs' } catch { '' }
$link = try { Src 'Services.ShortcutLink.cs' } catch { '' }
$icons = try { Src 'Services.ShortcutIcons.cs' } catch { '' }
$proj = try { Src 'MonitorPresets.csproj' } catch { '' }
Check ($art.Contains('public static class IconThemeArt')) 'art.type'
Check ($art.Contains('public static void SplitIconLocation(string location, out string path, out int index)')) 'art.splitSignature'
Check ($art.Contains('public static Bitmap Extract(string location)')) 'art.extractSignature'
Check ($art.Contains('public static Bitmap Tint(Bitmap source, IconThemeEntry theme)')) 'art.tintSignature'
Check ($art.Contains('public static string CachePath(IconThemeEntry theme, string sourceLocation)')) 'art.cacheSignature'
Check ($art.Contains('ExtractIconEx')) 'art.extractIconEx'
Check ($art.Contains('CornerRadius') -and $art.Contains('Transparency')) 'art.templateShape'
Check ($art.Contains('MD5.Create()') -and $art.Contains('icon-theme-cache')) 'art.cacheHash'
Check ($link.Contains('public static void GetIconLocation(string linkPath, out string path, out int index)')) 'com.getSignature'
Check ($link.Contains('public static void SetIconLocation(string linkPath, string path, int index)')) 'com.setSignature'
Check ($link.Contains('file.Load(') -and $link.Contains('file.Save(')) 'com.persistLoadSave'
Check ($icons.Contains('public static void WriteIco(Bitmap bitmap, string path)')) 'icons.writeIcoPublic'
Check ($proj.Contains('<Compile Include="Services.IconThemeArt.cs" />')) 'csproj.compile'

# Task 3: apply and restore service.
$service = try { Src 'Services.IconThemeService.cs' } catch { '' }
Check ($service.Contains('public static class IconThemeService')) 'apply.serviceType'
Check ($service.Contains('public static List<string> DesktopLinks()')) 'apply.desktopLinks'
Check ($service.Contains('public static void ApplyAll()')) 'apply.applyAll'
Check ($service.Contains('public static void RestoreAll()')) 'apply.restoreAll'
Check ($service.Contains('public static void ApplyTo(string linkPath)')) 'apply.applyTo'
Check ($service.Contains('public static void Restore(string linkPath)')) 'apply.restore'
Check ($service.Contains('public static IconThemeEntry ActiveTheme()')) 'apply.activeTheme'
Check ($service.Contains('public static void ApplyNewShortcut(ShortcutEntry entry, string linkPath)')) 'apply.applyNew'
Check ($service.Contains('foreach (string linkPath in DesktopLinks())')) 'apply.loopsDesktop'
Check ($service.Contains('IconThemeStore.IsDefault(theme.Id)') -and $service.Contains('RestoreCore(linkPath);')) 'apply.defaultRestores'
Check ($code.Contains('if (string.Equals(record.LinkPath') -and $code.Contains('return;')) 'apply.rememberOnce'
Check ($service.Contains('IconThemeArt.Extract(') -and $service.Contains('IconThemeArt.Tint(')) 'apply.usesArt'
Check ($service.Contains('ShortcutIcons.WriteIco(') -and $service.Contains('ShortcutLink.SetIconLocation(')) 'apply.writesLink'
Check ($service.Contains('Directory.CreateDirectory(')) 'apply.cacheDir'
Check ($service.Contains('string.IsNullOrEmpty(location)') -and $service.Contains('return;')) 'apply.emptyLocationFallback'
Check ($service.Contains('records.RemoveAll(') -and $service.Contains('IconThemeStore.SaveOriginals(records);')) 'apply.restoreClearsRecord'
Check ($service.Contains('Log.Write(')) 'apply.logsErrors'
Check (-not $service.Contains('userdata')) 'apply.noUserData'
Check ($proj.Contains('<Compile Include="Services.IconThemeService.cs" />')) 'apply.csprojCompile'

# Task 4: theme subtab UI and creation prompt.
$xaml = try { Src 'MainWindow.xaml' } catch { '' }
$ui = try { Src 'MainWindow.IconThemes.cs' } catch { '' }
$shortcuts = try { Src 'MainWindow.Shortcuts.cs' } catch { '' }
$settings = try { Src 'Settings.cs' } catch { '' }
$codeBehind = try { Src 'MainWindow.xaml.cs' } catch { '' }
Check ($xaml.Contains('x:Name="ThemeList"')) 'ui.themeList'
Check ($xaml.Contains('x:Name="BtnIconThemeNew"')) 'ui.createButton'
Check ($xaml.Contains('IconThemeEdit_Click') -and $xaml.Contains('IconThemeDuplicate_Click') -and $xaml.Contains('IconThemeDelete_Click')) 'ui.contextMenu'
Check ($xaml.Contains('x:Name="ThemeAccent"') -and $xaml.Contains('x:Name="ThemeSecondary"') -and $xaml.Contains('x:Name="ThemeGradient"')) 'ui.colors'
Check ($xaml.Contains('x:Name="ThemeCornerRadius"') -and $xaml.Contains('x:Name="ThemeBackground"') -and $xaml.Contains('x:Name="ThemeTransparency"')) 'ui.surface'
Check ($xaml.Contains('x:Name="ThemeAskNew"')) 'ui.askNew'
Check ($xaml.Contains('x:Name="BtnThemeApply"') -and $xaml.Contains('x:Name="BtnThemeRestore"')) 'ui.actionButtons'
Check ($xaml.Contains('x:Name="ThemePreviewTitle"') -and $xaml.Contains('x:Name="ThemePreviewHint"')) 'ui.preview'
Check ($xaml.Contains('Opened="ThemeContextMenu_Opened"')) 'ui.builtInMenuDisabled'
Check ($ui.Contains('public partial class MainWindow : Window')) 'ui.partial'
Check ($ui.Contains('void RefreshIconThemes()')) 'ui.refresh'
Check ($ui.Contains('IconThemeEntry SelectedIconTheme')) 'ui.selectedProperty'
Check ($ui.Contains('void BtnIconThemeNew_Click') -and $ui.Contains('void IconThemeEdit_Click') -and $ui.Contains('void IconThemeDuplicate_Click') -and $ui.Contains('void IconThemeDelete_Click')) 'ui.itemHandlers'
Check ($ui.Contains('void BtnThemeApply_Click') -and $ui.Contains('void BtnThemeRestore_Click')) 'ui.applyHandlers'
Check ($ui.Contains('void ThemeAskNew_Changed') -and $ui.Contains('void ThemeField_Changed')) 'ui.fieldHandlers'
Check ($ui.Contains('IconThemeService.ApplyAll()') -and $ui.Contains('IconThemeService.RestoreAll()')) 'ui.serviceCalls'
Check ($ui.Contains('IconThemeStore.SetActive(')) 'ui.setActive'
Check ($codeBehind.Contains('RefreshIconThemes();')) 'ui.refreshOnLoad'
Check ($shortcuts.Contains('IconThemeService.ApplyNewShortcut(') -and $shortcuts.Contains('Loc.T(')) 'ui.promptHook'
Check ($proj.Contains('<Compile Include="MainWindow.IconThemes.cs" />')) 'ui.csprojCompile'
$locKeys = @('"Apply current theme?"', '"Default"', '"Built-in"', '"Theme template"', '"Accent color"', '"Secondary color"', '"Gradient"', '"Corner radius"', '"Background"', '"Transparency"', '"Ask when creating a new .lnk"', '"Apply to all .lnk"', '"Restore standard icons"')
foreach ($key in $locKeys) { Check ($settings.Contains($key)) ('loc.' + $key.Replace('"', '').Replace(' ', '_')) }
$locStart = $settings.IndexOf('static readonly Dictionary<string, string> En')
$locEnd = $settings.IndexOf("`n        };", $locStart)
$locBlock = $settings.Substring($locStart, $locEnd - $locStart)
$locSeen = New-Object 'System.Collections.Generic.HashSet[string]' ([System.StringComparer]::Ordinal)
$locDup = $false
foreach ($m in [regex]::Matches($locBlock, '\{\s*"([^"]+)"\s*,')) { if (-not $locSeen.Add($m.Groups[1].Value)) { $locDup = $true } }
Check (-not $locDup) 'loc.noDuplicateKeys'

# Task 5: PlateGlyph mode (core + shell); RED until implementation lands.
Check ($code.Contains('public const string ModePlateGlyph = "PlateGlyph"')) 'plate.modeConst'
Check ($code.Contains('public string Mode { get; set; }')) 'plate.modeProperty'
Check ($code.Contains('public string PlateColor1 { get; set; }') -and $code.Contains('public string PlateColor2 { get; set; }')) 'plate.colors'
Check ($code.Contains('public string GlyphColor { get; set; }')) 'plate.glyphColor'
Check ($code.Contains('public bool PlateGradient { get; set; }') -and $code.Contains('public int PlateAngle { get; set; }')) 'plate.gradient'
Check ($code.Contains('public int PlateOpacity { get; set; }') -and $code.Contains('public int GlyphOpacity { get; set; }')) 'plate.opacity'
Check ($code.Contains('public int PlateRadiusPercent { get; set; }') -and $code.Contains('public int MaskThreshold { get; set; }')) 'plate.radiusThreshold'
Check ($code.Contains('PlateOpacity = 100') -and $code.Contains('GlyphOpacity = 100')) 'plate.intDefaults'
Check ($code.Contains('PlateRadiusPercent = 22') -and $code.Contains('PlateAngle = 160')) 'plate.defaults'
Check ($art.Contains('public static Bitmap PlateTint(Bitmap source, IconThemeEntry theme)')) 'plate.algorithm'
Check ($art.Contains('AlphaMask') -and $art.Contains('luminance')) 'plate.mask'
Check ($art.Contains('InsideRounded') -and $art.Contains('PlateRadiusPercent')) 'plate.plateShape'
Check ($icons.Contains('new System.Drawing.Size(sizes[i], sizes[i])') -and $icons.Contains('int[] sizes = new int[] { 16, 32, 48, 256 }')) 'plate.icoSizes'
Check ($service.Contains('SHChangeNotify') -and $service.Contains('SHCNE_ASSOCCHANGED')) 'shell.notify'
Check ($service.Contains('ApplyToCore(') -and $service.Contains('RestoreCore(')) 'shell.singleNotify'

Check ($ui.Contains('void BtnThemeEdit_Click') -and $ui.Contains('void BtnThemeRename_Click') -and $ui.Contains('void BtnThemeSave_Click')) 'ui.editActions'
Check ($ui.Contains('void ShowThemeForm(') -and $ui.Contains('void HideThemeForm()')) 'ui.formToggle'
Check ($xaml.Contains('x:Name="ThemeFormPanel"') -and $xaml.Contains('x:Name="ThemePreviewPanel"')) 'ui.formPanels'
Check ($xaml.Contains('x:Name="ThemeName"') -and $xaml.Contains('x:Name="ThemeModeCombo"') -and $xaml.Contains('x:Name="ThemePlateColor1"')) 'ui.formFields'
Check ($xaml.Contains('x:Name="BtnThemeEdit"') -and $xaml.Contains('x:Name="BtnThemeRename"') -and $xaml.Contains('x:Name="BtnThemeSave"')) 'ui.formButtons'
Check ($xaml.Contains('x:Name="ThemeMeta"') -and $xaml.Contains('Converter={StaticResource ThemeColor}')) 'ui.cardMeta'
Check ($proj.Contains('<Compile Include="MainWindow.Converters.cs" />')) 'ui.converterCompile'

Finalize
