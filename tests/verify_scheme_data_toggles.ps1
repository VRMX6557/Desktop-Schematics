# RED/GREEN harness: scheme data toggles are disabled when the scheme has no data.
# Pure ASCII; Russian strings are assembled by U() when needed.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0

$mw = try { Src 'MainWindow.xaml' } catch { '' }
$mwcs = try { Src 'MainWindow' } catch { '' }
$scheme = try { Src 'MainWindow.Scheme.cs' } catch { '' }
$helper = try { Src 'SchemeDataAvailability.cs' } catch { '' }
$csproj = try { Src 'MonitorPresets.csproj' } catch { '' }
$dialog = try { Src 'ProfileDialog.xaml.cs' } catch { '' }
$dialogXaml = try { Src 'ProfileDialog.xaml' } catch { '' }
$profile = try { Src 'MainWindow.Profiles.cs' } catch { '' }

function MethodBody([string]$src, [string]$sig) {
  $m = [regex]::Match($src, '\b' + $sig + '\([^)]*\)\s*\{([\s\S]*?)\n        \}')
  if ($m.Success) { return $m.Groups[1].Value }
  return ''
}

function StyleBody([string]$src, [string]$key) {
  $start = $src.IndexOf('<Style x:Key="' + $key + '"')
  if ($start -lt 0) { return '' }
  $end = $src.IndexOf('</Style>', $start)
  if ($end -le $start) { return '' }
  return $src.Substring($start, $end - $start)
}

function CountOf([string]$hay, [string]$needle) {
  return ([regex]::Matches($hay, [regex]::Escape($needle))).Count
}

# --- Task 1: helper and editor ---
Check ($helper -ne '') 'helper.file'
Check ($csproj -match '<Compile Include="SchemeDataAvailability.cs" />') 'helper.csprojIncluded'
Check ($helper -match 'static void Apply\(ToggleButton toggle, bool hasData, bool savedFlag\)') 'helper.applySignature'
Check ($helper -match 'toggle\.IsEnabled\s*=\s*hasData') 'helper.applyEnabled'
Check ($helper -match 'toggle\.IsChecked\s*=\s*hasData\s*&&\s*savedFlag') 'helper.applyChecked'
Check ($helper -match 'static void ApplyForScheme\(Scheme s, ToggleButton brightness, ToggleButton dimming\)') 'helper.applyForSchemeSignature'
Check ($helper -match 's == null' -and $helper -match 'Apply\(brightness, false, true\)' -and $helper -match 'Apply\(dimming, false, true\)') 'helper.nullSchemeDisablesBoth'
Check ($helper -match 's\.HasBrightnessData' -and $helper -match 's\.ApplyBrightness' -and $helper -match 's\.HasDimmingData' -and $helper -match 's\.ApplyDimming') 'helper.usesSchemeDataFlags'
Check ($mwcs -match 'ApplyForScheme\(null, SchemeBrightnessToggle, SchemeDimmingToggle\)') 'editor.constructorInitial'
Check ($mwcs -match 'ApplyForScheme\(s, SchemeBrightnessToggle, SchemeDimmingToggle\)') 'editor.openScheme'
Check ((CountOf $mwcs 'ApplyForScheme(null, SchemeBrightnessToggle, SchemeDimmingToggle)') -ge 2) 'editor.refreshCapture'
$renameBody = MethodBody $scheme 'BtnSchemeRename_Click'
$dupBody = MethodBody $scheme 'BtnSchemeDuplicate_Click'
$saveBody = MethodBody $scheme 'BtnSaveScheme_Click'
Check ($renameBody.Contains('ApplyForScheme(sc, SchemeBrightnessToggle, SchemeDimmingToggle)')) 'editor.rename'
Check ($dupBody.Contains('ApplyForScheme(copy, SchemeBrightnessToggle, SchemeDimmingToggle)')) 'editor.duplicate'
Check ($saveBody.Contains('ApplyForScheme(target, SchemeBrightnessToggle, SchemeDimmingToggle)')) 'editor.save'
Check (-not ($helper -match 'schemeApplyBrightness\s*=') -and -not ($helper -match 'schemeApplyDimming\s*=')) 'editor.noFalseOnNoData'

$sunStyle = StyleBody $mw 'DisplayIconToggle'
$moonStyle = StyleBody $mw 'DisplayMoonIconToggle'
Check ($sunStyle -match 'Property="IsEnabled" Value="False"') 'styles.darkSunDisabledTrigger'
Check ($moonStyle -match 'Property="IsEnabled" Value="False"') 'styles.darkMoonDisabledTrigger'
Check ($sunStyle -match 'Opacity" Value="0.45"' -and $moonStyle -match 'Opacity" Value="0.45"') 'styles.disabledOpacity'
Check ($sunStyle -match 'DisplaySunBg' -and $moonStyle -match 'DisplayMoonBg') 'styles.activeColorsKept'

# --- Task 2: profile dialog ---
$dialogStyleSun = StyleBody $dialogXaml 'DisplaySmallSunIconToggle'
$dialogStyleMoon = StyleBody $dialogXaml 'DisplaySmallMoonIconToggle'
Check ($dialog -match 'bool savedBrightness' -and $dialog -match 'bool savedDimming') 'dialog.savedFlagsFields'
Check ($dialog -match 'Scheme SchemeFor\(') 'dialog.schemeLookup'
Check ($dialog -match 'ApplyForScheme\(') 'dialog.applyCall'
Check ($dialog -match 'SchemeList\.SelectionChanged') 'dialog.schemeSelectionChanged'
Check ($dialog -match 'ApplyBrightnessIcon\.IsEnabled') 'dialog.okGuard'
Check ($dialog -match 'ApplyDimmingIcon\.IsEnabled') 'dialog.dimmingGuard'
Check ($dialog -match 'ApplyForScheme\(null, ApplyBrightnessIcon, ApplyDimmingIcon\)') 'dialog.noScheme'
$dialogApply = MethodBody $dialog 'ApplyDataToggles'
Check ($dialogApply.Contains('SchemeDataAvailability.Apply(ApplyBrightnessIcon') -and $dialogApply.Contains('s.HasBrightnessData') -and $dialogApply.Contains('savedBrightness')) 'dialog.usesProfileSavedBrightness'
Check ($dialogApply.Contains('SchemeDataAvailability.Apply(ApplyDimmingIcon') -and $dialogApply.Contains('s.HasDimmingData') -and $dialogApply.Contains('savedDimming')) 'dialog.usesProfileSavedDimming'
Check (-not ($dialogApply.Contains('ApplyForScheme(s, ApplyBrightnessIcon'))) 'dialog.noSchemeFlagOverwrite'
Check ($dialog -match 'ApplyBrightnessIcon\.Click') 'dialog.savedBrightnessUpdatedOnClick'
Check ($dialog -match 'ApplyDimmingIcon\.Click') 'dialog.savedDimmingUpdatedOnClick'
Check ($dialogStyleSun -match 'Property="IsEnabled" Value="False"') 'dialog.stylesSunDisabledTrigger'
Check ($dialogStyleMoon -match 'Property="IsEnabled" Value="False"') 'dialog.stylesMoonDisabledTrigger'
Check ($dialogStyleSun -match 'DisplaySunBg' -and $dialogStyleMoon -match 'DisplayMoonBg') 'dialog.stylesActiveColorsKept'

# --- Task 3: profiles tab ---
Check ($profile -match 'Scheme SchemeOfProfile\(ProfileBinding p\)') 'profileTab.schemeLookup'
Check ((MethodBody $profile 'ProfilesList_SelectionChanged').Contains('RefreshProfileDataToggles')) 'profileTab.selectionChanged'
Check ((MethodBody $scheme 'MainTabs_SelectionChanged').Contains('RefreshProfileDataToggles(SelectedProfile)')) 'profileTab.refreshOnTabSwitch'
$refreshBody = MethodBody $profile 'RefreshProfileDataToggles'
Check ($refreshBody.Contains('SchemeDataAvailability.Apply(ProfileBrightnessToggle') -and $refreshBody.Contains('p.ApplyBrightness') -and $refreshBody.Contains('s.HasBrightnessData')) 'profileTab.usesProfileSavedBrightness'
Check ($refreshBody.Contains('SchemeDataAvailability.Apply(ProfileDimmingToggle') -and $refreshBody.Contains('p.ApplyDimming') -and $refreshBody.Contains('s.HasDimmingData')) 'profileTab.usesProfileSavedDimming'
Check (-not ($refreshBody.Contains('ApplyForScheme(s, ProfileBrightnessToggle'))) 'profileTab.noSchemeFlagOverwrite'
Check ($refreshBody.Contains('s == null') -or $refreshBody.Contains('s != null')) 'profileTab.noSchemeGuard'
$disabledGuard = ($profile -match 'if \(!ProfileBrightnessToggle\.IsEnabled\) return;') -and ($profile -match 'if \(!ProfileDimmingToggle\.IsEnabled\) return;')
Check $disabledGuard 'profileTab.disabledClickIgnored'
Check (-not ($profile -match 'applyBrightness\s*=\s*false') -and -not ($profile -match 'applyDimming\s*=\s*false')) 'profileTab.noFalseOnNoData'

Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
