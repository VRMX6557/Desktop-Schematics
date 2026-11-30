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
Check ($code.Contains('public string Id;') -and $code.Contains('public string Name;')) 'store.entryFields'
Check ($code.Contains('public string Accent;') -and $code.Contains('public string Secondary;')) 'store.templateColors'
Check ($code.Contains('public bool Gradient;') -and $code.Contains('public int CornerRadius;')) 'store.templateShape'
Check ($code.Contains('public string Background;') -and $code.Contains('public int Transparency;')) 'store.templateSurface'
Check ($code.Contains('public bool BuiltIn;')) 'store.builtInFlag'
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
Check ($service.Contains('IconThemeStore.IsDefault(theme.Id)') -and $service.Contains('Restore(linkPath);')) 'apply.defaultRestores'
Check ($code.Contains('if (string.Equals(record.LinkPath') -and $code.Contains('return;')) 'apply.rememberOnce'
Check ($service.Contains('IconThemeArt.Extract(') -and $service.Contains('IconThemeArt.Tint(')) 'apply.usesArt'
Check ($service.Contains('ShortcutIcons.WriteIco(') -and $service.Contains('ShortcutLink.SetIconLocation(')) 'apply.writesLink'
Check ($service.Contains('Directory.CreateDirectory(')) 'apply.cacheDir'
Check ($service.Contains('string.IsNullOrEmpty(location)') -and $service.Contains('return;')) 'apply.emptyLocationFallback'
Check ($service.Contains('records.RemoveAll(') -and $service.Contains('IconThemeStore.SaveOriginals(records);')) 'apply.restoreClearsRecord'
Check ($service.Contains('Log.Write(')) 'apply.logsErrors'
Check (-not $service.Contains('userdata')) 'apply.noUserData'
Check ($proj.Contains('<Compile Include="Services.IconThemeService.cs" />')) 'apply.csprojCompile'

Finalize
