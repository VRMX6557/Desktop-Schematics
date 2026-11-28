$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$fail = 0
$dir = Join-Path (Split-Path -Parent $PSScriptRoot) 'Desktop Schematics'
function ReadText([string]$path) {
  if (Test-Path -LiteralPath $path) { return [System.IO.File]::ReadAllText($path, [System.Text.Encoding]::UTF8) }
  return ''
}
$settings = ReadText (Join-Path $dir 'Settings.cs')
$all = ''
foreach ($n in @('Events.cs', 'Hotkeys.cs', 'MainWindow.Presets.cs', 'MainWindow.xaml.cs', 'Profiles.cs')) {
  $all += "`n" + (ReadText (Join-Path $dir $n))
}
$profileGlyph = U @(0x25A3)
$schemeGlyph = U @(0x25A4)

Check ($settings.Contains('public const string Profile = "\u25A3 "')) 'marks.profileSquare'
Check ($settings.Contains('public const string Scheme = "\u25A4 "')) 'marks.schemeGlyph'
Check ($settings.Contains('public static MarkedName ProfileName(string name)')) 'marks.profileNameHelper'
Check ($settings.Contains('public static MarkedName SchemeName(string name)')) 'marks.schemeNameHelper'
Check (!$all.Contains('NameMarks.PresetName(')) 'marks.presetUsesScheme'
Check ($all.Contains('NameMarks.SchemeName(')) 'marks.schemeHelperUsed'
Check (!$all.Contains($profileGlyph)) 'marks.noProfileGlyphInData'
Check (!$all.Contains($schemeGlyph)) 'marks.noSchemeGlyphInData'
Finalize
