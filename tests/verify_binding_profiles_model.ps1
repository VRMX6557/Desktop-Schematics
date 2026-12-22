$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$fail = 0
$h = Src 'Hotkeys.cs'
$e = Src 'Events.cs'
$pp = Join-Path (Split-Path -Parent $PSScriptRoot) 'Desktop Schematics\BindingProfiles.cs'
$p = if (Test-Path -LiteralPath $pp) { ReadText $pp } else { '' }

$fields = @('public bool profileMode', 'public string profile', 'public bool profileScheme', 'public bool profileIcons', 'public bool profileWindows')
foreach ($src in @($h, $e)) {
  foreach ($f in $fields) { Check ($src.Contains($f)) 'profileFields' }
  Check ($src.Contains('profileMode = false')) 'legacyDefaults'
  Check ($src.Contains('profile = "-"')) 'legacyDefaults'
  Check ($src.Contains('profileScheme = true')) 'legacyDefaults'
  Check ($src.Contains('profileIcons = true')) 'legacyDefaults'
  Check ($src.Contains('profileWindows = true')) 'legacyDefaults'
  Check ($src.Contains('if (b.profileMode)')) 'legacyDefaults'
}
Check ($p.Contains('static class BindingProfiles')) 'helperResolve'
Check ($p.Contains('Resolve(')) 'helperResolve'
Check ($p.Contains('Validate(')) 'helperResolve'
Check ($p.Contains('Description(')) 'helperResolve'
Check ($p.Contains('CountProfiles(')) 'helperResolve'
Check ($p.Contains('ProfileStore.SchemeOf(') -and $p.Contains('ProfileStore.IconsOf(') -and $p.Contains('ProfileStore.WindowsOf(')) 'helperResolve'
Check ($p.Contains('if (!profileScheme)')) 'respectProfileApplyFlags'
Check ($p.Contains('if (!profileIcons)')) 'respectProfileApplyFlags'
Check ($p.Contains('if (!profileWindows)')) 'respectProfileApplyFlags'
Check (([regex]::Matches($p, [regex]::Escape('ProfileStore.None'))).Count -ge 3) 'respectProfileApplyFlags'
Check ($p.Contains('profile == ProfileStore.None')) 'validateProfileMode'
Check ($p.Contains('!scheme && !icons && !windows')) 'validateProfileMode'
Check ($p.Contains('NameMarks.ProfileName(')) 'descriptionMark'
Finalize
