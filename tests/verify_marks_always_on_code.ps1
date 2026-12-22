# RED/GREEN harness (stream C): old "marks" key is read but marks are always on.
# Pure ASCII; Russian strings are assembled by U().
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0
$root = Split-Path -Parent $PSScriptRoot
$settings = ReadText (Join-Path $root 'Desktop Schematics\Settings.cs')
$mw = Src 'MainWindow'

# No checkbox handler, no pending-value comparisons, no writes of the old setting.
Check (-not $mw.Contains('SettingsMarks_Changed')) 'marks.noHandler'
Check (-not $mw.Contains('selMarks')) 'marks.noSelectedValue'
Check (-not $mw.Contains('baseMarks')) 'marks.noBaseValue'
Check (-not $mw.Contains('AppUiSettings.Marks =')) 'marks.noWrite'
Check (-not $mw.Contains('SettingsMarks.IsChecked')) 'marks.noCheckboxSync'

# Backward compatibility: the legacy key is still read safely, but has no effect.
Check ($settings.Contains('Get("marks", "true")')) 'marks.legacyKeyRead'
$prop = [regex]::Match($settings, '(?s)public static bool Marks\s*\{\s*get\s*\{(?<body>.*?)\}\s*\}')
$body = if ($prop.Success) { $prop.Groups['body'].Value } else { '' }
Check ($body.Length -gt 0) 'marks.propertyFound'
Check ($body.Contains('return true;')) 'marks.alwaysTrue'
Check (-not $body.Contains('return Get("marks"')) 'marks.keyHasNoEffect'

# NameMarks.With must not depend on the legacy flag.
$with = [regex]::Match($settings, '(?s)public static string With\(string mark, string name\)\s*\{(?<body>.*?)\}')
$withBody = if ($with.Success) { $with.Groups['body'].Value } else { '' }
Check ($withBody.Length -gt 0) 'marks.withFound'
Check (-not $withBody.Contains('AppUiSettings.Marks')) 'marks.withAlwaysOn'

Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
