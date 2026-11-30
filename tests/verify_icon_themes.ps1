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

Finalize
