$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$fail = 0
$dir = Join-Path (Split-Path -Parent $PSScriptRoot) 'Desktop Schematics'
function ReadText([string]$path) {
  if (Test-Path -LiteralPath $path) { return [System.IO.File]::ReadAllText($path, [System.Text.Encoding]::UTF8) }
  return ''
}
$src = ReadText (Join-Path $dir 'Profiles.cs')

Check ($src -ne '') 'profiles.fileExists'
Check ($src.Contains('class ProfileBinding')) 'profiles.modelFields'
Check ($src.Contains('public string name { get; set; }')) 'profiles.modelFields'
Check ($src.Contains('public string scheme { get; set; }')) 'profiles.modelFields'
Check ($src.Contains('public string icons { get; set; }')) 'profiles.modelFields'
Check ($src.Contains('public string windows { get; set; }')) 'profiles.modelFields'
Check ($src.Contains('public bool applyScheme { get; set; }')) 'profiles.modelFields'
Check ($src.Contains('public bool applyIcons { get; set; }')) 'profiles.modelFields'
Check ($src.Contains('public bool applyWindows { get; set; }')) 'profiles.modelFields'
Check ([regex]::IsMatch($src, '(?s)ProfileBinding\(\)\s*\{.*?scheme\s*=\s*"-";.*?icons\s*=\s*"-";.*?windows\s*=\s*"-";')) 'profiles.defaultNone'
Check ([regex]::IsMatch($src, '(?s)ProfileBinding\(\)\s*\{.*?applyScheme\s*=\s*true;.*?applyIcons\s*=\s*true;.*?applyWindows\s*=\s*true;')) 'profiles.defaultApply'
Check ($src.Contains('class ProfileStore')) 'profiles.storeClass'
Check ($src.Contains('app.profiles.json')) 'profiles.storeFile'
Check ($src.Contains('WriteTextAtomic')) 'profiles.storeAtomicWrite'
Check ($src.Contains('JavaScriptSerializer')) 'profiles.storeSerializer'
Check ($src.Contains('Tools.Root')) 'profiles.storeRoot'
Check ([regex]::IsMatch($src, '(?s)public static List<ProfileBinding> Load\(\).*?if \(!File.Exists\(path\)\).*?return new List<ProfileBinding>\(\);')) 'profiles.emptyStore'
Check ($src.Contains('public static void Save(List<ProfileBinding>')) 'profiles.storeSave'
Check ([regex]::IsMatch($src, '(?s)public static string SchemeOf\(ProfileBinding p\).*?return "-";')) 'profiles.missingComponentScheme'
Check ([regex]::IsMatch($src, '(?s)public static string IconsOf\(ProfileBinding p\).*?return "-";')) 'profiles.missingComponentIcons'
Check ([regex]::IsMatch($src, '(?s)public static string WindowsOf\(ProfileBinding p\).*?return "-";')) 'profiles.missingComponentWindows'
Check ($src.Contains('public static string Validate(ProfileBinding p)')) 'profiles.validation'
Finalize
