. "$PSScriptRoot\Verify-Lib.ps1"

function ReadIf($name) {
  $p = Join-Path (Join-Path (Get-Location) 'Desktop Schematics') $name
  if (Test-Path -LiteralPath $p) { return [System.IO.File]::ReadAllText($p, [System.Text.Encoding]::UTF8) }
  return ''
}

$app = ReadIf 'App.xaml.cs'
$mon = ReadIf 'Services.Monitors.cs'
$prev = ReadIf 'PreviewHelper.cs'
$compat = ReadIf 'Profiles.Compatibility.cs'
$prof = ReadIf 'MainWindow.Profiles.cs'
$schemeTab = ReadIf 'MainWindow.Scheme.cs'
$shot = ReadIf 'ShotViewer.cs'
$shotCmp = ReadIf 'ShotViewer.Compare.cs'
$dlg = ReadIf 'ProfileDialog.xaml.cs'

Check ($app.Contains('SchemeStore.LoadAll()') -and $app.Contains('SchemeLayout') -and -not $app.Contains('PresetStore.LoadAll()')) 'scheme.app'
Check ($mon.Contains('ApplyScheme(Scheme s)') -and -not $mon.Contains('PresetStore') -and -not $mon.Contains('Preset pr')) 'scheme.monitors'
Check ($prev.Contains('RenderMonitors(Canvas canvas, Scheme scheme,') -and $prev.Contains('SchemeLayout.Load(scheme)')) 'scheme.preview'
Check ($compat.Contains('SchemeStore.LoadAll()') -and -not $compat.Contains('PresetStore')) 'scheme.compat'
Check ($prof.Contains('SchemeStore.LoadAll()') -and $prof.Contains('SchemeLayout.Load') -and -not $prof.Contains('PresetStore')) 'scheme.profiles'
Check ($schemeTab.Contains('SchemeStore') -and $schemeTab.Contains('SchemeLayout') -and -not $schemeTab.Contains('SaveSchemeToPreset')) 'scheme.schemeTab'
Check (($shot.Contains('SchemeStore') -or $shotCmp.Contains('SchemeStore')) -and -not $shot.Contains('PresetStore')) 'scheme.shot'
Check ($dlg.Contains('SchemeStore.LoadAll()') -and -not $dlg.Contains('PresetStore') -and -not $dlg.Contains('Preset pr')) 'scheme.dialog'
# Accept any safe missing-scheme guard: old null comparison, explicit
# "if (pr != null) ... SchemeLayout.Load(pr)", or "?? new Scheme" fallback.
$safeMissing = [regex]::IsMatch($prof, 'FirstOrDefault\([^)]*\)\s*==\s*null') -or
  [regex]::IsMatch($prof, 'if\s*\(\s*pr\s*!=\s*null\s*\)\s*[^\r\n]*SchemeLayout\.Load\(\s*pr\s*\)') -or
  $prof.Contains('?? new Scheme')
Check ($prev.Contains('SchemeLayout.Load(scheme)') -and $safeMissing) 'scheme.missingSchemeSafe'

Finalize
