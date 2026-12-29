# RED/GREEN harness: item 8 localization (flow E).
# Pure ASCII; Russian strings are assembled by U() from Unicode code points.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0
$root = Split-Path -Parent $PSScriptRoot
$dir = Join-Path $root 'Desktop Schematics'

$colors = ReadText (Join-Path $dir 'TrayColors.cs')
Check ($colors.Contains('class TrayMenuRenderer : ToolStripProfessionalRenderer')) 'arrows.renderer'
Check ([regex]::IsMatch($colors, 'protected\s+override\s+void\s+OnRenderArrow\s*\(\s*ToolStripArrowRenderEventArgs\s+e\s*\)')) 'arrows.override'
Check ($colors.Contains('e.ArrowColor = e.Item != null ? e.Item.ForeColor : System.Drawing.SystemColors.ControlText;')) 'arrows.foreColor'
Check ($colors.Contains('base.OnRenderArrow(e);')) 'arrows.baseCall'
$posArrow = $colors.IndexOf('OnRenderArrow(')
$posBase = -1
if ($posArrow -ge 0) { $posBase = $colors.IndexOf('base.OnRenderArrow(e)', $posArrow) }
Check ($posArrow -ge 0 -and $posBase -gt $posArrow) 'arrows.order'
Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
