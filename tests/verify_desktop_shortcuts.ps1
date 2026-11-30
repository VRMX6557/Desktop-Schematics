# RED/GREEN harness: desktop shortcut bindings, glyph icons, link creation,
# running-instance dispatch and rename/delete sync.
# Pure ASCII; Russian strings are assembled by U() in the callers.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0

$store = try { Src 'Services.Shortcuts.cs' } catch { '' }

Check ($store.Contains('class ShortcutStore')) 'store.classFound'
Check ($store.Contains('public sealed class ShortcutEntry')) 'store.entryType'
Check ($store.Contains('public string Id;') -and $store.Contains('public string Category;') -and $store.Contains('public string Name;')) 'store.entryFields'
Check ($store.Contains('public const string Profile = "profile"') -and $store.Contains('public const string Scheme = "scheme"') -and $store.Contains('public const string Icons = "icons"') -and $store.Contains('public const string Windows = "windows"')) 'store.categoryConstants'
Check ($store.Contains('public static List<ShortcutEntry> Load()')) 'store.loadSignature'
Check ($store.Contains('public static void Save(List<ShortcutEntry> entries)')) 'store.saveSignature'
Check ($store.Contains('public static ShortcutEntry Add(string category, string name)')) 'store.addSignature'
Check ($store.Contains('public static ShortcutEntry Find(string id)')) 'store.findIdSignature'
Check ($store.Contains('public static ShortcutEntry Find(string category, string name)')) 'store.findCategorySignature'
Check ($store.Contains('public static bool Rename(string category, string oldName, string newName)')) 'store.renameSignature'
Check ($store.Contains('public static bool Remove(string category, string name)')) 'store.removeSignature'
Check ($store.Contains('app.shortcuts.json')) 'store.fileName'
Check ($store.Contains('Tools.WriteTextAtomic')) 'store.atomicWrite'
Check ($store.Contains('Guid.NewGuid().ToString("N")')) 'store.guidId'
Check ($store.Contains('catch') -and $store.Contains('new List<ShortcutEntry>()')) 'store.corruptFile'

Finalize
