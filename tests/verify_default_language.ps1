# RED/GREEN harness: default language is "system" when the key is absent.
# Pure ASCII; Russian values are assembled by U().
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0

$settings = Src 'Settings.cs'
$root = Split-Path -Parent $PSScriptRoot
$template = ReadText (Join-Path $root 'installer\templates\app.settings.template.json')

Check ($settings.Contains('Get("lang", "system")')) 'lang.codeDefaultSystem'
Check ($settings.Contains('Get("theme", "system")')) 'theme.codeDefaultSystem'
Check ($settings.Contains('if (Lang != "system") return Lang;')) 'lang.effectiveSystem'
Check ($settings.Contains('if (Theme != "system") return Theme;')) 'theme.effectiveSystem'
Check ($template.Contains('"lang":"system"')) 'lang.installerTemplate'
Check ($template.Contains('"theme":"system"')) 'theme.installerTemplate'

Finalize
