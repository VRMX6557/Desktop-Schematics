# RED/GREEN harness: profile flags must deserialize without reflection ambiguity.
# Pure ASCII; Russian strings are assembled by U() when needed.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0

$exe = Join-Path (Split-Path -Parent $PSScriptRoot) 'Desktop Schematics\bin\Desktop Schematics.exe'
Add-Type -AssemblyName System.Web.Extensions
$asm = [System.Reflection.Assembly]::LoadFrom($exe)
$type = $asm.GetType('MonitorPresets.ProfileBinding')
$arrayType = $type.MakeArrayType()
$json = '[{"name":"probe","scheme":"-","icons":"-","windows":"-","applyScheme":true,"applyIcons":true,"applyWindows":true,"applyBrightness":true,"applyDimming":false}]'

$deserialized = $false
$errorText = ''
try {
  $js = New-Object System.Web.Script.Serialization.JavaScriptSerializer
  $list = $js.Deserialize($json, $arrayType)
  $deserialized = ($list.Length -eq 1)
}
catch { $errorText = $_.Exception.Message }

Check $deserialized ('flags_deserialize.profileBinding (' + $errorText + ')')
Check ($errorText -eq '') 'flags_deserialize.noAmbiguousMatch'

$profiles = Src 'Profiles.cs'
Check ($profiles -match 'public\s+bool\?\s+applyBrightness\s*;') 'flags_deserialize.brightnessField'
Check ($profiles -match 'public\s+bool\?\s+applyDimming\s*;') 'flags_deserialize.dimmingField'
Check ($profiles -notmatch 'public\s+bool\?\s+applyBrightness\s*\{\s*get;') 'flags_deserialize.noBrightnessPropertyCollision'
Check ($profiles -notmatch 'public\s+bool\?\s+applyDimming\s*\{\s*get;') 'flags_deserialize.noDimmingPropertyCollision'

Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
