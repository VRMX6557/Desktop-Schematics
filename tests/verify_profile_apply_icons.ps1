. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0

$dark = Src 'Themes/Dark.xaml'
$light = Src 'Themes/Light.xaml'
$xaml = Src 'MainWindow.xaml'
$code = Src 'MainWindow.Profiles.cs'

# Task 1: dark theme: dark badges with bright glyphs.
Check ($dark.Contains('#FF3A3121') -and $dark.Contains('#FFB98A22') -and $dark.Contains('#FFFFD35C')) 'icons.darkSun'
Check ($dark.Contains('#FF2C2540') -and $dark.Contains('#FF8B62D6') -and $dark.Contains('#FFC9AEFF')) 'icons.darkMoon'
Check ($dark.Contains('#FF1B3446') -and $dark.Contains('#FF2A78AD') -and $dark.Contains('#FF58B6FF')) 'icons.darkApply'

# Task 1: light theme keeps the approved pastel badges, blue apply icons.
Check ($light.Contains('#FFFFF6D9') -and $light.Contains('#FFE9B824')) 'icons.lightSun'
Check ($light.Contains('#FFF1EAFB') -and $light.Contains('#FF8B62D6')) 'icons.lightMoon'
Check ($light.Contains('#FFE6F2FB') -and $light.Contains('#FF0E75BC') -and $light.Contains('#FF0E6FAE')) 'icons.lightApply'

# Task 1: theme brushes are dynamic, not baked into the window resources.
Check ($xaml.Contains('DynamicResource DisplaySunBg') -and $xaml.Contains('DynamicResource DisplaySunBorder') -and $xaml.Contains('DynamicResource DisplaySunGlyph')) 'icons.sunDynamic'
Check ($xaml.Contains('DynamicResource DisplayMoonBg') -and $xaml.Contains('DynamicResource DisplayMoonBorder') -and $xaml.Contains('DynamicResource DisplayMoonGlyph')) 'icons.moonDynamic'
Check (-not ($xaml.Contains('StaticResource DisplaySunBg') -or $xaml.Contains('StaticResource DisplayMoonBg'))) 'icons.noStaticBadges'
Check ($xaml.Contains('DynamicResource ApplyIconBg') -and $xaml.Contains('DynamicResource ApplyIconBorder') -and $xaml.Contains('DynamicResource ApplyIconGlyph')) 'icons.applyDynamic'
Check ($xaml.Contains('MonitorIconGeometry') -and $xaml.Contains('GridIconGeometry') -and $xaml.Contains('WindowsIconGeometry')) 'icons.pathGeometry'

# The approved mockup shows two overlapping windows (front top-right, back bottom-left),
# not two rectangles standing side by side.
Check ($xaml.Contains('Figures="M2,8 L2,21 L15,21 M6,2 L22,2 L22,15 L6,15 Z"')) 'icons.windowsOverlap'
Check (-not $xaml.Contains('Figures="M2,4 L10,4 L10,11 L2,11 Z M14,4 L22,4 L22,20 L14,20 Z"')) 'icons.noSideBySideWindows'

# Task 2: three icon toggles replace the text checkboxes in the Profiles apply frame.
Check ($xaml.Contains('ProfileSchemeToggle') -and $xaml.Contains('ProfileIconsToggle') -and $xaml.Contains('ProfileWindowsToggle')) 'icons.profileToggles'
Check (-not ($xaml.Contains('ApplySchemeCheck') -or $xaml.Contains('ApplyIconsCheck') -or $xaml.Contains('ApplyWindowsCheck'))) 'icons.noApplyChecks'
Check ($xaml.Contains('ProfileApplyFlag_Changed')) 'icons.sharedHandler'

# Task 2: code writes the same five ProfileBinding flags.
Check ($code.Contains('ProfileSchemeToggle.IsChecked') -and $code.Contains('ProfileIconsToggle.IsChecked') -and $code.Contains('ProfileWindowsToggle.IsChecked')) 'icons.selectionFlags'
Check ($code.Contains('p.applyScheme') -and $code.Contains('p.applyIcons') -and $code.Contains('p.applyWindows')) 'icons.savedFlags'
Check (-not ($code.Contains('ApplySchemeCheck') -or $code.Contains('ApplyIconsCheck') -or $code.Contains('ApplyWindowsCheck'))) 'icons.noOldHandlers'

Finalize $fail
Write-Output ('HARNESS_FAIL=' + $fail)
exit $fail
