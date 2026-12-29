# RED/GREEN harness: right-click hit-testing must survive Run text elements.
# Pure ASCII; Russian strings are assembled by U() when needed.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0

$shared = try { Src 'MainWindow.Shortcuts.cs' } catch { '' }
$profiles = try { Src 'MainWindow.Profiles.cs' } catch { '' }
$icons = try { Src 'MainWindow.Icons.cs' } catch { '' }
$windows = try { Src 'MainWindow.Windows.cs' } catch { '' }
$events = try { Src 'MainWindow.Events.cs' } catch { '' }
$hotkeys = try { Src 'MainWindow.Hotkeys.cs' } catch { '' }

Check ($shared.Contains('static DependencyObject ParentOf(DependencyObject obj)')) 'parent.helperFound'
Check ($shared.Contains('TextElement text = obj as TextElement')) 'parent.textElementBranch'
Check ($shared.Contains('if (text != null) return text.Parent;')) 'parent.textParent'
Check ($shared.Contains('obj is Visual || obj is Visual3D')) 'parent.visualBranch'

$profileHelpers = ([regex]::Matches($profiles, 'static DependencyObject ParentOf\(')).Count
Check ($profileHelpers -eq 0) 'parent.profilesDeduplicated'

$handlers = @(
  @{ name = 'icons'; src = $icons },
  @{ name = 'windows'; src = $windows },
  @{ name = 'profiles'; src = $profiles },
  @{ name = 'events'; src = $events },
  @{ name = 'hotkeys'; src = $hotkeys }
)
foreach ($h in $handlers) {
  Check ($h.src.Contains('hit = ParentOf(hit);')) ('parent.' + $h.name + 'UsesHelper')
  Check (-not $h.src.Contains('hit = VisualTreeHelper.GetParent(hit);')) ('parent.' + $h.name + 'NoDirectGetParent')
}

# Runtime proof: a Run is a TextElement, not a Visual. The old code threw here.
$runtimeOk = $false
try {
  Add-Type -AssemblyName PresentationCore -ErrorAction Stop | Out-Null
  Add-Type -AssemblyName PresentationFramework -ErrorAction Stop | Out-Null
  $exe = Join-Path $PSScriptRoot '..\Desktop Schematics\bin\Desktop Schematics.exe'
  if (Test-Path $exe) {
    $asm = [System.Reflection.Assembly]::LoadFrom((Resolve-Path $exe).Path)
    $type = $asm.GetType('MonitorPresets.MainWindow')
    $method = $type.GetMethod('ParentOf', [System.Reflection.BindingFlags]'NonPublic,Static')
    if ($method -ne $null) {
      $run = [System.Windows.Documents.Run]::new()
      $result = $method.Invoke($null, [object[]]@($run))
      $runtimeOk = ($result -eq $null)
    }
  }
} catch {
  $runtimeOk = $false
}
Check $runtimeOk 'parent.runtimeRunSafe'

Finalize $fail
