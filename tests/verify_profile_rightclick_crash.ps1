# RED/GREEN harness: right click on profile text must not throw on a Run inline.
# Pure ASCII .ps1; Russian strings are assembled by U() when needed.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0

$code = try { Src 'MainWindow.Profiles.cs' } catch { '' }

Check ($code -match 'using System\.Windows\.Documents;') 'crash.usingDocuments'
Check ($code -match 'TextElement') 'crash.textContent'
Check ($code -match 'ParentOf\(') 'crash.parentHelper'
Check ($code -match 'hit = ParentOf\(hit\)') 'crash.walkUsesHelper'
Check (-not ($code -match 'VisualTreeHelper\.GetParent\(hit\)')) 'crash.noDirectParent'

Finalize
