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

$icons = try { Src 'Services.ShortcutIcons.cs' } catch { '' }

Check ($icons.Contains('class ShortcutIcons')) 'icons.classFound'
Check ($icons.Contains('public static string Ensure(ShortcutEntry entry)')) 'icons.ensureSignature'
Check ($icons.Contains('public static string GlyphFor(string category)')) 'icons.glyphSignature'
Check ($icons.Contains('public static string[] SchemeColors(ShortcutEntry entry)')) 'icons.colorsSignature'
Check ($icons.Contains('\u25A3') -and $icons.Contains('\u25A4') -and $icons.Contains('\u25C6') -and $icons.Contains('\u25E7')) 'icons.categoryGlyphs'
Check ($icons.Contains('HasBrightnessData && HasDimmingData')) 'icons.schemeBothFlags'
Check ($icons.Contains('HasBrightnessData')) 'icons.schemeSunFlag'
Check ($icons.Contains('HasDimmingData')) 'icons.schemeMoonFlag'
Check ($icons.Contains('#FFD35C') -and $icons.Contains('#FFC9AEFF') -and $icons.Contains('#FFC8C8CE') -and $icons.Contains('#FF58B6FF')) 'icons.themeColors'
Check ($icons.Contains('Clear(Color.Transparent)') -or ($icons.Contains('PixelFormat.Format32bppArgb') -and $icons.Contains('MakeTransparent'))) 'icons.transparentBackground'
Check ($icons.Contains('class ShortcutIcons') -and -not $icons.Contains('ApplyIconBg')) 'icons.noApplyIconBackplate'
Check ($icons.Contains('Tools.SafeName(entry.Id)')) 'icons.icoNamedById'

Finalize
