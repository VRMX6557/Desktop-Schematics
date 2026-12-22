# Runtime harness for shortcut icons: exercises the real compiled assembly.
# Pure ASCII; no Russian literals are needed here.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0

$exe = Join-Path $PSScriptRoot '..\Desktop Schematics\bin\Desktop Schematics.exe'
$asm = $null
try { $asm = [System.Reflection.Assembly]::LoadFrom($exe) } catch { }
Check ($null -ne $asm) 'runtime.assemblyLoaded'

if ($null -ne $asm) {
  $type = $null
  try { $type = $asm.GetType('MonitorPresets.ShortcutIcons', $true) } catch { }
  Check ($null -ne $type) 'runtime.iconsType'

  if ($null -ne $type) {
    $colorMethod = $null
    try { $colorMethod = $type.GetMethod('ColorFor', [System.Reflection.BindingFlags]'Public,Static') } catch { }
    Check ($null -ne $colorMethod) 'runtime.colorForMethod'

    if ($null -ne $colorMethod) {
      $cases = @(
        @('#FF58B6FF', 255, 88, 182, 255),
        @('#FFD35C', 255, 255, 211, 92),
        @('#FFC9AEFF', 255, 201, 174, 255),
        @('#FFC8C8CE', 255, 200, 200, 206),
        @('#FF0E6FAE', 255, 14, 111, 174),
        @('#FF995F00', 255, 153, 95, 0),
        @('#FF6A3FB0', 255, 106, 63, 176),
        @('#FF404048', 255, 64, 64, 72)
      )
      foreach ($c in $cases) {
        $ok = $false
        try {
          $color = $colorMethod.Invoke($null, @($c[0]))
          $ok = ($color.A -eq $c[1] -and $color.R -eq $c[2] -and $color.G -eq $c[3] -and $color.B -eq $c[4])
        } catch { $ok = $false }
        Check $ok ('runtime.color.' + $c[0])
      }
    }

    $build = $null
    try { $build = $type.GetMethod('BuildIcon', [System.Reflection.BindingFlags]'Public,Static') } catch { }
    Check ($null -ne $build) 'runtime.buildIconMethod'

    if ($null -ne $build) {
      $entryType = $asm.GetType('MonitorPresets.ShortcutEntry', $true)
      $entry = [Activator]::CreateInstance($entryType)
      $entryType.GetField('Id').SetValue($entry, [Guid]::NewGuid().ToString('N'))
      $entryType.GetField('Category').SetValue($entry, 'profile')
      $entryType.GetField('Name').SetValue($entry, 'runtime-check')
      $bitmap = $null
      try { $bitmap = $build.Invoke($null, @($entry)) } catch { }
      $drawn = 0
      if ($null -ne $bitmap) {
        for ($x = 0; $x -lt 32; $x++) {
          for ($y = 0; $y -lt 32; $y++) {
            if ($bitmap.GetPixel($x, $y).A -gt 0) { $drawn++ }
          }
        }
        $bitmap.Dispose()
      }
      Check ($null -ne $bitmap -and $drawn -gt 0) 'runtime.iconHasGlyphPixels'
    }
  }
}

Finalize
