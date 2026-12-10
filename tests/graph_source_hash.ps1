# Computes a stable SHA-256 over the graph's input corpus (source + docs + configs).
# ASCII only. Prints GRAPH_SOURCE_HASH=<hex>. Used by verify_graph_extractor.ps1
# and by the release step that re-stamps the graph.
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$include = @('.cs', '.xaml', '.ps1', '.py', '.md', '.json', '.ini', '.cfg', '.iss', '.txt')
$excludeDirs = @('.git', '.superpowers', 'graphify-out', 'Tools/graphify-out', 'Tools/.superpowers', 'bin', 'obj', 'userdata', 'events', 'hotkeys', 'Output', '__pycache__')
$files = @(Get-ChildItem -LiteralPath $root -Recurse -File -Force | Where-Object {
  $full = $_.FullName
  $skip = $false
  foreach ($d in $excludeDirs) {
    if ($full.Contains([IO.Path]::DirectorySeparatorChar + $d + [IO.Path]::DirectorySeparatorChar)) { $skip = $true; break }
  }
  if ($skip) { return $false }
  $name = $_.Name
  if ($name -like 'app.*.json' -or $name -like 'presets.settings.json' -or $name -like '*.log') { return $false }
  return ($include -contains $_.Extension.ToLowerInvariant())
})
$rel = @($files | ForEach-Object { $_.FullName.Substring($root.Length + 1).Replace('\', '/') } | Sort-Object -CaseSensitive)
$sha = [System.Security.Cryptography.SHA256]::Create()
$utf8 = New-Object System.Text.UTF8Encoding $false
foreach ($r in $rel) {
  $bytes = $utf8.GetBytes($r + "`n")
  [void]$sha.TransformBlock($bytes, 0, $bytes.Length, $null, 0)
  $full = [IO.Path]::Combine($root, $r.Replace('/', [IO.Path]::DirectorySeparatorChar))
  $data = [IO.File]::ReadAllBytes($full)
  [void]$sha.TransformBlock($data, 0, $data.Length, $null, 0)
}
$tail = $utf8.GetBytes("end`n")
[void]$sha.TransformFinalBlock($tail, 0, $tail.Length)
$hex = ([System.BitConverter]::ToString($sha.Hash)).Replace('-', '').ToLowerInvariant()
$sha.Dispose()
Write-Output ('GRAPH_SOURCE_HASH=' + $hex)
