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
Check ($icons.Contains('public static Geometry GeometryFor(string category)')) 'icons.geometrySignature'
Check ($icons.Contains('public static string[] SchemeColors(ShortcutEntry entry)')) 'icons.colorsSignature'
Check ($icons.Contains('ProfileMarkGeometry') -and $icons.Contains('SchemeMarkGeometry') -and $icons.Contains('IconMarkGeometry') -and $icons.Contains('WindowMarkGeometry')) 'icons.categoryGeometries'
Check ($icons.Contains('HasBrightnessData && HasDimmingData')) 'icons.schemeBothFlags'
Check ($icons.Contains('HasBrightnessData')) 'icons.schemeSunFlag'
Check ($icons.Contains('HasDimmingData')) 'icons.schemeMoonFlag'
Check ($icons.Contains('#FFD35C') -and $icons.Contains('#FFC9AEFF') -and $icons.Contains('#FFC8C8CE') -and $icons.Contains('#FF58B6FF')) 'icons.themeColors'
Check ($icons.Contains('PixelFormats.Pbgra32') -and $icons.Contains('TransparentBackground')) 'icons.transparentBackground'
Check ($icons.Contains('class ShortcutIcons') -and -not $icons.Contains('ApplyIconBg')) 'icons.noApplyIconBackplate'
Check ($icons.Contains('Tools.SafeName(entry.Id)')) 'icons.icoNamedById'

$link = try { Src 'Services.ShortcutLink.cs' } catch { '' }
$menu = try { Src 'MainWindow.xaml' } catch { '' }
$actions = try { Src 'MainWindow.Shortcuts.cs' } catch { '' }

Check ($link.Contains('class ShortcutLink')) 'link.classFound'
Check ($link.Contains('IShellLinkW') -and $link.Contains('IPersistFile')) 'link.comInterfaces'
Check ($link.Contains('--shortcut ')) 'link.argument'
Check ($link.Contains('public static string FileName(ShortcutEntry entry, List<ShortcutEntry> all)')) 'link.fileNameSignature'
Check ($link.Contains('public static void Create(ShortcutEntry entry, List<ShortcutEntry> all, string iconPath)')) 'link.createSignature'
Check ($link.Contains('public static void Rename(ShortcutEntry entry, string newName, List<ShortcutEntry> all, string iconPath)')) 'link.renameSignature'
Check ($link.Contains('public static void Remove(ShortcutEntry entry, List<ShortcutEntry> all)')) 'link.removeSignature'
Check ($link.Contains('Environment.SpecialFolder.DesktopDirectory')) 'link.desktopFolder'
Check ($link.Contains('catch') -and $link.Contains('File.Delete')) 'link.rollback'
Check ($link.Contains('all.Any(') -and $link.Contains('Category != entry.Category')) 'link.conflictSuffix'
Check ($menu.Contains('x:Key="ShortcutLabel"') -and $menu.Contains('MethodName="T"')) 'menu.labelProvider'
Check ($menu.Contains('Click="ProfileShortcut_Click"') -and $menu.Contains('Click="SchemeShortcut_Click"') -and $menu.Contains('Click="IconShortcut_Click"') -and $menu.Contains('Click="WindowShortcut_Click"')) 'menu.fourHandlers'
foreach ($h in @('ProfileShortcut_Click','SchemeShortcut_Click','IconShortcut_Click','WindowShortcut_Click')) {
  $i = $menu.IndexOf('Click="' + $h + '"')
  $near = ''
  if ($i -ge 0) {
    $from = [Math]::Max(0, $i - 500)
    $len = [Math]::Min(800, $menu.Length - $from)
    $near = $menu.Substring($from, $len)
  }
  Check ($near.Contains('ShortcutLabel') -and -not $near.Contains('<Separator')) ('menu.noSeparator.' + $h)
}
Check ($actions.Contains('void CreateShortcut(string category, string name)')) 'handlers.createSignature'
Check ($actions.Contains('void ProfileShortcut_Click(object sender, RoutedEventArgs e)') -and $actions.Contains('void SchemeShortcut_Click(object sender, RoutedEventArgs e)') -and $actions.Contains('void IconShortcut_Click(object sender, RoutedEventArgs e)') -and $actions.Contains('void WindowShortcut_Click(object sender, RoutedEventArgs e)')) 'handlers.clickSignatures'
Check ($actions.Contains('ShortcutStore.Add') -and $actions.Contains('ShortcutIcons.Ensure') -and $actions.Contains('ShortcutLink.Create')) 'handlers.wiring'
Check ($actions.Contains('ShortcutStore.Remove(') -and $actions.Contains('ThemedMessageBox')) 'handlers.rollback'
Check ($actions.Contains('ProfileItem item = ProfilesList.SelectedItem as ProfileItem') -and $actions.Contains('item.Profile.name')) 'handlers.profileUsesProfileItem'
Check ($actions.Contains('IconItem item = IconList.SelectedItem as IconItem') -and $actions.Contains('item.Name')) 'handlers.iconUsesIconItem'
Check ($actions.Contains('WindowItem item = WindowList.SelectedItem as WindowItem') -and $actions.Contains('item.Name')) 'handlers.windowUsesWindowItem'
Check ($actions.Contains('SchemeNameFromMenu(sender)')) 'handlers.schemeMenu'

$app = try { Src 'App.xaml.cs' } catch { '' }
$appStore = try { Src 'Services.Store.cs' } catch { '' }

Check ($store.Contains('public const string ShortcutName = "DesktopSchematics_Shortcut"')) 'ipc.shortcutName'
Check ($appStore.Contains('public static bool IsShortcutLaunch(string[] args, out string id)')) 'ipc.argParser'
Check ($store.Contains('class ShortcutTask')) 'ipc.taskClass'
Check ($store.Contains('public static void Write(string id)') -and $store.Contains('public static bool TryRead(out string id)') -and $store.Contains('public static void Clear()')) 'ipc.taskSignatures'
Check ($store.Contains('task.json')) 'ipc.taskFile'
Check ($store.Contains('class ShortcutTask') -and $store.Contains('Tools.WriteTextAtomic')) 'ipc.atomicTask'
Check ($app.Contains('WaitHandle.WaitAny(') -and $app.Contains('wake') -and $app.Contains('shortcut')) 'ipc.waitAny'
Check ($app.Contains('void ProcessShortcutTask()')) 'ipc.processMethod'
Check ($app.Contains('shortcutPending')) 'ipc.pendingFlag'
Check ($app.Contains('ShortcutTask.Write(')) 'ipc.writeTask'
$i = $app.IndexOf('if (shortcutLaunch)')
$branch = ''
if ($i -ge 0) { $branch = $app.Substring($i, [Math]::Min(1200, $app.Length - $i)) }
$j = $branch.IndexOf('Shutdown()')
if ($j -ge 0) { $branch = $branch.Substring(0, $j) }
Check ($branch.Contains('ShortcutTask.Write(') -and -not $branch.Contains('SignalWake')) 'ipc.noWakeInShortcutBranch'
$k = $app.IndexOf('void ProcessShortcutTask()')
$proc = ''
if ($k -ge 0) { $proc = $app.Substring($k, [Math]::Min(3500, $app.Length - $k)) }
Check ($proc.Contains('ApplyProfileFromTray') -and $proc.Contains('ApplySchemeFromTray') -and $proc.Contains('ApplyIconLayoutFromTray') -and $proc.Contains('ApplyWindowLayoutFromTray')) 'ipc.fourApplyCalls'
Check ($proc.Contains('void ProcessShortcutTask()') -and -not $proc.Contains('ShowMain()')) 'ipc.noShowMain'
Check ($proc.Contains('ShortcutTask.Clear()')) 'ipc.clearTask'
$i2 = $app.IndexOf('if (shortcutLaunch)', $i + 1)
$closingBranch = ''
if ($i2 -ge 0) {
  $closingBranch = $app.Substring($i2, [Math]::Min(2200, $app.Length - $i2))
  $k2 = $closingBranch.IndexOf('Shutdown()')
  if ($k2 -ge 0) { $closingBranch = $closingBranch.Substring(0, $k2) }
}
Check ($i2 -ge 0 -and $closingBranch.Contains('ShortcutTask.Write(') -and $closingBranch.Contains('ev.Set();') -and -not $closingBranch.Contains('SignalWake')) 'ipc.closingRace'

$syncCode = try { Src 'MainWindow.Shortcuts.cs' } catch { '' }
$scheme = try { Src 'MainWindow.Scheme.cs' } catch { '' }
$profiles = try { Src 'MainWindow.Profiles.cs' } catch { '' }
$iconsCode = try { Src 'MainWindow.Icons.cs' } catch { '' }
$windows = try { Src 'MainWindow.Windows.cs' } catch { '' }
$start = $syncCode.IndexOf('void SyncShortcutRename(')
$renameBody = ''
if ($start -ge 0) { $renameBody = $syncCode.Substring($start, [Math]::Min(1600, $syncCode.Length - $start)) }
$start2 = $syncCode.IndexOf('void SyncShortcutRemove(')
$removeBody = ''
if ($start2 -ge 0) { $removeBody = $syncCode.Substring($start2, [Math]::Min(1200, $syncCode.Length - $start2)) }

Check ($syncCode.Contains('class MainWindow')) 'sync.sourceLoaded'
Check ($syncCode.Contains('void SyncShortcutRename(string category, string oldName, string newName)')) 'sync.renameHelper'
Check ($syncCode.Contains('void SyncShortcutRemove(string category, string name)')) 'sync.removeHelper'
Check ($syncCode.Contains('void RefreshSchemeShortcutIcons()')) 'sync.schemeIconsHelper'
Check ($renameBody.Contains('ShortcutStore.Find(') -and $renameBody.Contains('ShortcutStore.Rename(') -and $renameBody.Contains('ShortcutLink.Rename(')) 'sync.renameWiring'
$storeRenameStart = $store.IndexOf('public static bool Rename(')
$storeRenameBody = ''
if ($storeRenameStart -ge 0) { $storeRenameBody = $store.Substring($storeRenameStart, [Math]::Min(900, $store.Length - $storeRenameStart)) }
Check ($storeRenameBody.Contains('e.Name = newName;') -and -not $storeRenameBody.Contains('e.Id =')) 'sync.renameKeepsId'
Check ($removeBody.Contains('ShortcutStore.Find(') -and $removeBody.Contains('ShortcutStore.Remove(') -and $removeBody.Contains('ShortcutLink.Remove(')) 'sync.removeWiring'
Check ($scheme.Contains('SyncShortcutRename(ShortcutStore.Scheme') -and $scheme.Contains('SyncShortcutRemove(ShortcutStore.Scheme')) 'sync.schemeHooks'
Check ($profiles.Contains('SyncShortcutRename(ShortcutStore.Profile') -and $profiles.Contains('SyncShortcutRemove(ShortcutStore.Profile')) 'sync.profileHooks'
Check ($iconsCode.Contains('SyncShortcutRename(ShortcutStore.Icons') -and $iconsCode.Contains('SyncShortcutRemove(ShortcutStore.Icons')) 'sync.iconsHooks'
Check ($windows.Contains('SyncShortcutRename(ShortcutStore.Windows') -and $windows.Contains('SyncShortcutRemove(ShortcutStore.Windows')) 'sync.windowsHooks'
Check ($scheme.Contains('RefreshSchemeShortcutIcons()')) 'sync.schemeIconRefresh'

# Review fixes: runtime color parsing, closing-instance race, icon refresh,
# idempotent bindings and data-policy boundaries.
$root = Split-Path $PSScriptRoot -Parent
$gitIgnore = try { [System.IO.File]::ReadAllText((Join-Path $root '.gitignore')) } catch { '' }
$policy = try { [System.IO.File]::ReadAllText((Join-Path $root 'docs\superpowers\specs\2026-11-21-data-policy-and-release.md')) } catch { '' }
$settingsUi = try { Src 'MainWindow.Settings.cs' } catch { '' }

Check ($icons.Contains('public static Color ColorFor(string hex)') -and $icons.Contains('ColorTranslator.FromHtml(hex)')) 'review.colorParsing'
Check (-not $icons.Contains('"#FF" + hex.Substring(1)')) 'review.noBadArgbPrefix'
Check ($icons.Contains('public static string Ensure(ShortcutEntry entry, bool force)') -and $icons.Contains('!force')) 'review.forceEnsure'
Check ($icons.Contains('public static Bitmap BuildIcon(ShortcutEntry entry)')) 'review.buildIcon'
Check ($icons.Contains('public static void InvalidateAll()')) 'review.invalidateAll'
Check ($actions.Contains('ShortcutIcons.Ensure(entry, true)')) 'review.schemeIconsForce'
Check ($actions.Contains('ShortcutStore.RemoveById(')) 'review.rollbackById'
Check ($store.Contains('public static bool RemoveById(string id)')) 'review.removeByIdApi'
Check ($store.Contains('ShortcutEntry existing = Find(category, name);')) 'review.addIdempotent'
$sr = $store.IndexOf('public static bool Rename(')
$renameStore = ''
if ($sr -ge 0) { $renameStore = $store.Substring($sr, [Math]::Min(900, $store.Length - $sr)) }
$rr = $store.IndexOf('public static bool Remove(')
$removeStore = ''
if ($rr -ge 0) { $removeStore = $store.Substring($rr, [Math]::Min(700, $store.Length - $rr)) }
Check ($renameStore.Contains('foreach (ShortcutEntry e in entries)')) 'review.renameAllMatches'
Check ($removeStore.Contains('foreach (ShortcutEntry e in entries)')) 'review.removeAllMatches'
Check ($renameBody.Contains('try') -and $renameBody.Contains('catch')) 'review.syncRenameGuarded'
Check ($removeBody.Contains('try') -and $removeBody.Contains('catch')) 'review.syncRemoveGuarded'
Check ($renameBody.Contains('ShortcutStore.Rename(category, newName, oldName)')) 'review.renameRollback'
Check ($removeBody.IndexOf('ShortcutStore.Load()') -lt $removeBody.IndexOf('ShortcutStore.Remove(') -and $removeBody.Contains('ShortcutLink.Remove(entry, all)')) 'review.removeUsesPreList'
Check ($closingBranch.Contains('ClosingName') -and $closingBranch.Contains('mutex.WaitOne(') -and $closingBranch.Contains('shortcutPending = true')) 'review.closeRaceHandled'
Check ($app.Contains('ShortcutIcons.InvalidateAll()')) 'review.themeShortcutInvalidate'
Check ($settingsUi.Contains('ShortcutIcons.InvalidateAll()')) 'review.settingsThemeInvalidate'
Check ($gitIgnore.Contains('/app.shortcuts.json') -and $gitIgnore.Contains('/shortcut-icons/')) 'review.dataIgnore'
Check ($policy.Contains('app.shortcuts.json') -and $policy.Contains('shortcut-icons')) 'review.dataPolicy'
Check (Test-Path (Join-Path $PSScriptRoot 'verify_shortcut_runtime.ps1')) 'review.runtimeHarnessExists'

# Shortcut icons must reuse the application's vector category marks,
# not text glyphs from the approved mockup.
Check ($icons.Contains('MarkVisual.GeometryFor(') -and $icons.Contains('Geometry.Parse(')) 'vector.geometryApi'
Check ($icons.Contains('NameKind.Profile') -and $icons.Contains('ProfileMarkGeometry')) 'vector.profileMark'
Check ($icons.Contains('NameKind.Scheme') -and $icons.Contains('SchemeMarkGeometry')) 'vector.schemeMark'
Check ($icons.Contains('NameKind.Icon') -and $icons.Contains('IconMarkGeometry')) 'vector.iconMark'
Check ($icons.Contains('NameKind.Window') -and $icons.Contains('WindowMarkGeometry')) 'vector.windowMark'
Check (-not $icons.Contains('GlyphFor(') -and -not $icons.Contains('Segoe UI Symbol') -and -not $icons.Contains('DrawString(')) 'vector.noTextGlyph'
Check ($icons.Contains('ApplyIconGlyph') -and $icons.Contains('SchemeIconBrushConverter')) 'vector.themeBrushes'
Check ($icons.Contains('RenderTargetBitmap') -and $icons.Contains('DrawingContext')) 'vector.wpfRender'
Check ($icons.Contains('Transparent') -and $icons.Contains('PixelFormats.Pbgra32')) 'vector.transparent'

Finalize
