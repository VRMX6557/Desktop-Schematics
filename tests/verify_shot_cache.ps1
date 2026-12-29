. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')

# ShotCache harness (ASCII-only .ps1).
$fail = 0
$srcPath = Join-Path (Split-Path -Parent $PSScriptRoot) 'Desktop Schematics\ShotCache.cs'
$src = if (Test-Path -LiteralPath $srcPath) { ReadText $srcPath } else { '' }
$proj = Src 'MonitorPresets.csproj'

Check ($src.Length -gt 0) 'shotcache.fileExists'
Check ($proj.Contains('<Compile Include="ShotCache.cs" />')) 'shotcache.inCsproj'
Check ($src.Contains('static BitmapImage Get(string path)')) 'shotcache.get'
Check ($src.Contains('static void Release(string path)')) 'shotcache.release'
Check ($src.Contains('static string PathOf(BitmapImage image)')) 'shotcache.pathOf'
Check ($src.Contains('static int Count')) 'shotcache.count'
Check ($src.Contains('CacheOption.OnLoad')) 'shotcache.onLoad'
Check ($src.Contains('Freeze()')) 'shotcache.freeze'
Check ($src.Contains('File.Exists')) 'shotcache.fileExistsCheck'
Check ($src.Contains('Log.Write')) 'shotcache.log'
Check (-not $src.Contains('DecodePixelWidth')) 'shotcache.noDecodeWidth'
Check (-not $src.Contains('DecodePixelHeight')) 'shotcache.noDecodeHeight'

# Task 2: tabs and viewer must share the cache, never decode on their own.
$preview = Src 'PreviewHelper.cs'
$viewer = Src 'ShotViewer.cs'
function Body([string]$text, [string]$startMarker, [string]$endMarker) {
  $a = $text.IndexOf($startMarker)
  if ($a -lt 0) { return '' }
  $b = $text.IndexOf($endMarker, $a)
  if ($b -le $a) { return '' }
  return $text.Substring($a, $b - $a)
}
$loadShot = Body $preview 'public static BitmapImage LoadShot' 'public static'
$loadBitmap = Body $viewer 'static BitmapImage LoadBitmap' 'catch'
$openShot = Body $preview 'public static void OpenShot' 'preview shot open'
Check ($preview.Contains('ShotCache.Get(path)')) 'shotcache.previewUsesCache'
Check ($preview.Contains('public static void ReleaseShot(ref BitmapImage cache)')) 'shotcache.releaseShotApi'
Check (-not $loadShot.Contains('new BitmapImage')) 'shotcache.noLocalDecode'
Check (-not $preview.Contains('ConditionalWeakTable')) 'shotcache.noWeakTable'
Check ($viewer.Contains('ShotCache.Get(path)')) 'shotcache.viewerUsesCache'
Check (-not $loadBitmap.Contains('new BitmapImage')) 'shotcache.viewerNoLocalDecode'
Check ($openShot.Contains('ShotCache.Release(path)')) 'shotcache.viewerRelease'

# Task 3: release cached frames when leaving a tab or overwriting a shot.
$main = Src 'MainWindow'
$icons = Src 'MainWindow.Icons.cs'
$tabChanged = Body $main 'void MainTabs_SelectionChanged' 'BtnRefreshScheme_Click'
Check ($main.Contains('_lastMainTabIndex')) 'shotcache.tabTrackingField'
Check ($tabChanged.Contains('ReleaseShot(ref profileShotImage)')) 'shotcache.releaseProfileOnTabChange'
Check ($tabChanged.Contains('ReleaseShot(ref currentShotImage)')) 'shotcache.releaseSchemeOnTabChange'
Check ($tabChanged.Contains('ReleaseShot(ref currentWindowShotImage)')) 'shotcache.releaseWindowsOnTabChange'
Check (-not $icons.Contains('currentShotImage = null')) 'shotcache.noRawIconCacheReset'
Check (([regex]::Matches($icons, 'PreviewHelper\.ReleaseShot\(ref currentShotImage\)')).Count -eq 2) 'shotcache.iconReleaseTwice'

Finalize
