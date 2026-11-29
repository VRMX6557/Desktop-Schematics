# RED/GREEN harness: profile apply toggles for missing categories.
# Pure ASCII .ps1; Russian strings are assembled by U() when needed.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$code = try { Src 'MainWindow.Profiles.cs' } catch { '' }

Check ($code -match 'ProfileStore\.SchemeOf\(') 'model.schemeOf'
Check ($code -match 'ProfileStore\.IconsOf\(') 'model.iconsOf'
Check ($code -match 'ProfileStore\.WindowsOf\(') 'model.windowsOf'
Check ($code -match 'ProfileStore\.None') 'model.none'

Check ($code -match 'ProfileSchemeToggle\.IsEnabled\s*=') 'toggle.schemeEnabled'
Check ($code -match 'ProfileIconsToggle\.IsEnabled\s*=') 'toggle.iconsEnabled'
Check ($code -match 'ProfileWindowsToggle\.IsEnabled\s*=') 'toggle.windowsEnabled'
Check ($code -match 'ProfileSchemeToggle\.IsChecked\s*=') 'toggle.schemeChecked'
Check ($code -match 'ProfileIconsToggle\.IsChecked\s*=') 'toggle.iconsChecked'
Check ($code -match 'ProfileWindowsToggle\.IsChecked\s*=') 'toggle.windowsChecked'

Check ($code -match 'ProfileSchemeToggle\.IsEnabled \?') 'save.schemeGuard'
Check ($code -match 'ProfileIconsToggle\.IsEnabled \?') 'save.iconsGuard'
Check ($code -match 'ProfileWindowsToggle\.IsEnabled \?') 'save.windowsGuard'

Finalize
