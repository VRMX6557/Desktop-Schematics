# RED/GREEN harness: per-monitor display write gate in the scheme editor.
# Pure ASCII; Russian strings are assembled by U() when needed.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0

$scheme = try { Src 'MainWindow.Scheme.cs' } catch { '' }
$services = try { Src 'Services.cs' } catch { '' }
$logic = try { Src 'SchemeDisplayToggles.cs' } catch { '' }
$csproj = try { Src 'MonitorPresets.csproj' } catch { '' }

function MethodBody([string]$src, [string]$sig) {
  $needle = $sig + '('
  $start = $src.IndexOf($needle)
  if ($start -lt 0) { return '' }
  $open = $src.IndexOf('{', $start)
  if ($open -lt 0) { return '' }
  $depth = 0
  for ($i = $open; $i -lt $src.Length; $i++) {
    if ($src[$i] -eq '{') { $depth++ }
    elseif ($src[$i] -eq '}') {
      $depth--
      if ($depth -eq 0) { return $src.Substring($open + 1, $i - $open - 1) }
    }
  }
  return ''
}

function CountOf([string]$hay, [string]$needle) {
  return ([regex]::Matches($hay, [regex]::Escape($needle))).Count
}

# --- gate logic (Task 1 interface) ---
Check ($logic -ne '') 'gate.file'
Check ($csproj -match '<Compile Include="SchemeDisplayToggles.cs" />') 'gate.csprojIncluded'
Check ($logic -match 'public static bool CanWrite\(bool globalGate, bool localToggle\)') 'gate.canWriteSignature'
Check ($logic -match 'return globalGate && localToggle;') 'gate.canWriteAnd'
Check ($logic -match 'public static int\? WriteValue\(bool globalGate, bool localToggle, int clampedValue\)') 'gate.writeValueSignature'
Check ($logic -match 'if \(!CanWrite\(globalGate, localToggle\)\) return null;') 'gate.writeValueNull'
Check ($logic -match 'public static bool LocalFromSaved\(int\? savedValue\)') 'gate.localFromSavedSignature'

# --- editor state ---
Check ($services -match 'public bool BrightnessOn = true;') 'editor.brightnessOnField'
Check ($services -match 'public bool DimmingOn = true;') 'editor.dimmingOnField'

$snapshot = MethodBody $scheme 'List<EditableMonitor> SchemeSnapshot'
Check ($snapshot.Contains('BrightnessOn = m.BrightnessOn')) 'snapshot.brightnessOn'
Check ($snapshot.Contains('DimmingOn = m.DimmingOn')) 'snapshot.dimmingOn'

$openBody = MethodBody $scheme 'void OpenSchemeInEditor'
Check ($openBody -match 'em\.BrightnessOn\s*=\s*SchemeDisplayToggles\.LocalFromSaved\(') 'open.localBrightnessFromSaved'
Check ($openBody -match 'em\.DimmingOn\s*=\s*SchemeDisplayToggles\.LocalFromSaved\(') 'open.localDimmingFromSaved'
Check ($openBody -match 'LocalFromSaved\(schemeRef == null \? null : schemeRef\.brightness\)') 'open.brightnessSource'
Check ($openBody -match 'LocalFromSaved\(schemeRef == null \? null : schemeRef\.dimming\)') 'open.dimmingSource'

$refreshBody = MethodBody $scheme 'void BtnRefreshScheme_Click'
Check ($refreshBody.Contains('em.BrightnessOn = true;')) 'refresh.brightnessOn'
Check ($refreshBody.Contains('em.DimmingOn = true;')) 'refresh.dimmingOn'

$saveBody = MethodBody $scheme 'void SaveScheme'
Check ($saveBody.Contains('SchemeDisplayToggles.WriteValue(schemeApplyBrightness, em.BrightnessOn, ClampDisplayValue(em.Brightness))')) 'save.brightness'
Check ($saveBody.Contains('SchemeDisplayToggles.WriteValue(schemeApplyDimming, em.DimmingOn, ClampDisplayValue(em.Dimming))')) 'save.dimming'

$applyBody = MethodBody $scheme 'void BtnApplyScheme_Click'
Check ((CountOf $applyBody 'SchemeDisplayToggles.CanWrite(schemeApplyBrightness, m.BrightnessOn)') -ge 1) 'apply.brightnessGate'
Check ((CountOf $applyBody 'SchemeDisplayToggles.CanWrite(schemeApplyDimming, m.DimmingOn)') -ge 1) 'apply.dimmingGate'

Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
