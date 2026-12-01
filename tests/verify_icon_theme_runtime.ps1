# Runtime harness for icon theme art: exercises the real compiled assembly.
# Pure ASCII; no Russian literals are needed here.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0
Add-Type -AssemblyName System.Drawing

$exe = Join-Path $PSScriptRoot '..\Desktop Schematics\bin\Desktop Schematics.exe'
$asm = $null
try { $asm = [System.Reflection.Assembly]::LoadFrom($exe) } catch { }
Check ($null -ne $asm) 'runtime.assemblyLoaded'

if ($null -ne $asm) {
  $art = $null
  try { $art = $asm.GetType('MonitorPresets.IconThemeArt', $true) } catch { }
  Check ($null -ne $art) 'runtime.artType'

  if ($null -ne $art) {
    $split = $null
    try { $split = $art.GetMethod('SplitIconLocation', [System.Reflection.BindingFlags]'Public,Static') } catch { }
    Check ($null -ne $split) 'runtime.splitMethod'
    if ($null -ne $split) {
      $args = @('C:\Icons\Sample.ico,3', $null, 0)
      try { [void]$split.Invoke($null, $args) } catch { }
      Check ($args[1] -eq 'C:\Icons\Sample.ico') 'runtime.splitPath'
      Check ($args[2] -eq 3) 'runtime.splitIndex'
    }

    $entryType = $null
    try { $entryType = $asm.GetType('MonitorPresets.IconThemeEntry', $true) } catch { }
    Check ($null -ne $entryType) 'runtime.entryType'

    if ($null -ne $entryType) {
      $theme = [Activator]::CreateInstance($entryType)
      $entryType.GetProperty('Accent').SetValue($theme, '#FFFF0000')
      $entryType.GetProperty('Secondary').SetValue($theme, '#FF0000FF')
      $entryType.GetProperty('Gradient').SetValue($theme, $false)
      $entryType.GetProperty('CornerRadius').SetValue($theme, 8)
      $entryType.GetProperty('Background').SetValue($theme, '')
      $entryType.GetProperty('Transparency').SetValue($theme, 100)

      $source = New-Object System.Drawing.Bitmap 32, 32
      for ($x = 0; $x -lt 32; $x++) {
        for ($y = 0; $y -lt 32; $y++) {
          $source.SetPixel($x, $y, [System.Drawing.Color]::FromArgb(255, 128, 128, 128))
        }
      }

      $tint = $null
      try { $tint = $art.GetMethod('Tint', [System.Reflection.BindingFlags]'Public,Static') } catch { }
      Check ($null -ne $tint) 'runtime.tintMethod'
      $result = $null
      if ($null -ne $tint) {
        try {
          $tintArgs = New-Object 'object[]' 2
          $tintArgs[0] = $source.PSObject.BaseObject
          $tintArgs[1] = $theme.PSObject.BaseObject
          $result = $tint.Invoke($null, $tintArgs)
        } catch { }
        Check ($null -ne $result) 'runtime.tintResult'
      }
      if ($null -ne $result) {
        $center = $result.GetPixel(16, 16)
        $corner = $result.GetPixel(0, 0)
        Check ($center.A -gt 0) 'runtime.tintAlpha'
        Check ($center.R -gt $center.G -and $center.R -gt $center.B) 'runtime.tintColor'
        Check ($corner.A -eq 0) 'runtime.tintRoundedMask'
      }

      $write = $null
      try { $write = $art.GetMethod('WriteIco', [System.Reflection.BindingFlags]'Public,Static') } catch { }
      if ($write -eq $null) {
        $icons = $asm.GetType('MonitorPresets.ShortcutIcons', $true)
        try { $write = $icons.GetMethod('WriteIco', [System.Reflection.BindingFlags]'Public,Static') } catch { }
      }
      Check ($null -ne $write) 'runtime.writeIcoMethod'
      if ($null -ne $write -and $null -ne $result) {
        $path = Join-Path $env:TEMP 'ds-icon-theme-runtime.ico'
        try {
          $writeArgs = New-Object 'object[]' 2
          $writeArgs[0] = $result.PSObject.BaseObject
          $writeArgs[1] = $path.PSObject.BaseObject
          [void]$write.Invoke($null, $writeArgs)
          $bytes = [System.IO.File]::ReadAllBytes($path)
          $ok = ($bytes.Length -gt 22 -and $bytes[0] -eq 0 -and $bytes[1] -eq 0 -and
                 $bytes[2] -eq 1 -and $bytes[3] -eq 0 -and $bytes[4] -eq 4 -and $bytes[5] -eq 0 -and
                 $bytes[6] -eq 16 -and $bytes[7] -eq 16 -and $bytes[18] -eq 70 -and
                 $bytes[19] -eq 0 -and $bytes[20] -eq 0 -and $bytes[21] -eq 0)
          Check $ok 'runtime.writeIcoHeader'
          [System.IO.File]::Delete($path)
        } catch { Check $false 'runtime.writeIcoHeader' }
      }
      $source.Dispose()
      if ($null -ne $result) { $result.Dispose() }
    }
  }
}

Finalize
