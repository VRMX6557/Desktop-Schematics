$repo = Split-Path -Parent $PSScriptRoot
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
# A public source snapshot intentionally excludes Tools\graphify-out\ and graphify-local\.
# This harness only makes sense in the private development repository.
if (-not (Test-Path -LiteralPath (Join-Path $repo 'Tools\graphify-out\graph.json'))) {
  Write-Output 'SKIP graph.externalArtifactsAbsent'
  Write-Output 'HARNESS_FAIL=0'
  exit 0
}
# TDD harness for idea #7: project-local INI/ISS extractor for the Graph.
# Pure ASCII .ps1; Russian strings are assembled from Unicode code points by U().
# RED before the wrapper is implemented / before the graph rebuild.
$fail = 0
# Resolve the uv-installed graphify tool dynamically: no user-specific paths.
$uvCmd = Get-Command uv -ErrorAction SilentlyContinue
if ($null -eq $uvCmd) {
  Write-Output 'UV_NOT_FOUND'
  Check $false 'tool.uvAvailable'
  Write-Output ('HARNESS_FAIL=' + $fail)
  exit 1
}
$toolsDir = (& uv tool dir).Trim()
$py = ''
$upstream = ''
foreach ($tool in (Get-ChildItem -LiteralPath $toolsDir -Directory -ErrorAction SilentlyContinue)) {
  $candidatePy = Join-Path $tool.FullName 'Scripts\python.exe'
  $candidateExtract = Join-Path $tool.FullName 'Lib\site-packages\graphify\extract.py'
  if ((Test-Path -LiteralPath $candidatePy) -and (Test-Path -LiteralPath $candidateExtract)) {
    $py = $candidatePy
    $upstream = $candidateExtract
    break
  }
}
Check (Test-Path -LiteralPath $py) 'tool.pythonFound'
Check (Test-Path -LiteralPath $upstream) 'tool.extractFound'
if ((-not (Test-Path -LiteralPath $py)) -or (-not (Test-Path -LiteralPath $upstream))) {
  Write-Output ('HARNESS_FAIL=' + $fail)
  exit 1
}
function Get-ActivePatterns([string]$path) {
    $res = @()
    if (-not (Test-Path -LiteralPath $path)) { return $res }
    foreach ($line in (Get-Content -LiteralPath $path)) {
        $t = $line.Trim()
        if ($t.Length -eq 0 -or $t.StartsWith('#')) { continue }
        $res += $t
    }
    return $res
}

Write-Output (U @(0x041F, 0x0440, 0x043E, 0x0432, 0x0435, 0x0440, 0x043A, 0x0430, 0x0020, 0x0438, 0x0437, 0x0432, 0x043B, 0x0435, 0x043A, 0x0430, 0x0442, 0x043E, 0x0440, 0x0430) + ': graph extractor (ini/cfg/iss)')

$wrapper = Join-Path $repo 'graphify-local\run.py'
Check (Test-Path -LiteralPath $wrapper) 'wrapper.run_py_exists'
if (-not (Test-Path -LiteralPath $wrapper)) {
    Write-Output ('HARNESS_FAIL=' + $fail)
    exit $fail
}
$src = Get-Content -LiteralPath $wrapper -Raw
Check ($src.Contains('# graphify-local: ini/iss extractor registration')) 'wrapper.marker_present'
Check ($src.Contains('PYTHONHASHSEED') -and $src.Contains('subprocess.run')) 'wrapper.pins_hash_seed'
Check ($src.Contains('_DISPATCH[".cfg"] = extract_ini')) 'wrapper.registers_cfg'
Check ($src.Contains('_DISPATCH[".ini"] = extract_ini')) 'wrapper.registers_ini'
Check ($src.Contains('_DISPATCH[".iss"] = extract_ini')) 'wrapper.registers_iss'
Check ($src.Contains('GRAPHIFY_MAX_WORKERS') -and $src.Contains('"1"')) 'wrapper.forces_sequential_workers'
Check ($src.Contains('detect.CODE_EXTENSIONS.update')) 'wrapper.reclassifies_config_extensions'

$up = Get-Content -LiteralPath $upstream -Raw
Check (-not $up.Contains('graphify-local INI extractor')) 'upstream.extract_py_unpatched'

$ignorePatterns = @(Get-ActivePatterns (Join-Path $repo '.graphifyignore'))
Check ($ignorePatterns.Count -eq 1) 'exclusions.exactly_one_active_pattern'
Check ($ignorePatterns -contains 'Desktop Schematics/TrayColors.cs') 'exclusions.tray_colors_only'
$buildPath = Join-Path $repo 'Tools\graphify-out\.graphify_build.json'
$build = Get-Content -LiteralPath $buildPath -Raw -Encoding UTF8 | ConvertFrom-Json
Check (@($build.excludes).Count -eq 0) 'exclusions.no_cli_excludes'

$code = @"
import json, re, sys
p = r"$repo\Tools\graphify-out\graph.json"
with open(p, encoding="utf-8") as f:
    d = json.load(f)
labels = set(str(n.get("label", "")) for n in d.get("nodes", []))
print("GRAPH_NODES=" + str(len(d.get("nodes", []))))
print("GRAPH_LINKS=" + str(len(d.get("links", []))))
for name in ("monitors.template.cfg", "DesktopSchematics.iss", "[Setup]", "[General]", "[Monitor0]"):
    print("LABEL_" + name + "=" + str(1 if name in labels else 0))
# no-3rd: DesktopOK.template.ini and MultiMonitorTool.template.cfg were removed
# from installer\templates. Emit their keys only if a removed label leaked into
# the graph; a missing key is the no-3rd PASS condition below.
for name in ("DesktopOK.template.ini", "MultiMonitorTool.template.cfg"):
    if name in labels:
        print("LABEL_" + name + "=1")
r = r"$repo\Tools\graphify-out\GRAPH_REPORT.md"
with open(r, encoding="utf-8") as f:
    report = f.read()
m = re.search(r"WARNING: (\d+) of (\d+) files seen \((\d+)%\)", report)
print("WARN_COUNT=" + (m.group(1) if m else "0"))
print("WARN_PCT=" + (m.group(3) if m else "0"))
m2 = re.search(r"(\d+)\s+communities", report)
print("COMMUNITIES=" + (m2.group(1) if m2 else "-1"))
m3 = re.search(r"Built from commit:\D+([0-9a-fA-F]{8})", report)
print("GRAPH_COMMIT=" + (m3.group(1) if m3 else "-"))
"@
$tmpPy = Join-Path $env:TEMP 'verify_graph_extractor_probe.py'
[IO.File]::WriteAllText($tmpPy, $code, (New-Object System.Text.UTF8Encoding $false))
$probe = & $py $tmpPy 2>&1
Remove-Item -LiteralPath $tmpPy -Force -ErrorAction SilentlyContinue
foreach ($line in $probe) { Write-Output $line }
$facts = @{}
foreach ($line in $probe) {
    $s = [string]$line
    if ($s.Contains('=')) {
        $i = $s.IndexOf('=')
        $facts[$s.Substring(0, $i)] = $s.Substring($i + 1)
    }
}
foreach ($k in @('monitors.template.cfg', 'DesktopSchematics.iss', '[Setup]', '[General]', '[Monitor0]')) {
    $key = 'LABEL_' + $k
    Check ($facts.ContainsKey($key) -and $facts[$key] -eq '1') ('graph.has_label_' + $k)
}
# no-3rd: the probe prints these keys only when a removed template label is
# actually present in the graph. The check fails if such a label reappears;
# other label/growth/freshness/cleanup checks are unchanged.
foreach ($k in @('DesktopOK.template.ini', 'MultiMonitorTool.template.cfg')) {
    $key = 'LABEL_' + $k
    Check (-not $facts.ContainsKey($key)) ('no3rd.graph_no_label_' + $k)
}
$nodes = 0
$links = 0
if ($facts.ContainsKey('GRAPH_NODES')) { $nodes = [int]$facts['GRAPH_NODES'] }
if ($facts.ContainsKey('GRAPH_LINKS')) { $links = [int]$facts['GRAPH_LINKS'] }
Check ($nodes -gt 1328) 'graph.nodes_grew'
Check ($links -gt 3453) 'graph.links_grew'
# No WARNING line in the report means every file was classified: 0 unsupported.
$pct = 0
$cnt = 0
if ($facts.ContainsKey('WARN_PCT')) { $pct = [int]$facts['WARN_PCT'] }
if ($facts.ContainsKey('WARN_COUNT')) { $cnt = [int]$facts['WARN_COUNT'] }
Check ($pct -lt 33) 'graph.unsupported_share_dropped'
# Absolute count tracks the number of tracked binary artifacts (old installers,
# images, DLLs) which cannot be extracted. The share check above is the real
# regression guard; this ceiling only catches a jump in unclassified files.
Check ($cnt -lt 100) 'graph.unsupported_count_dropped'
Check ($facts.ContainsKey('COMMUNITIES')) 'graph.communities_reported'

# Freshness: the graph must be stamped with a hash of its input corpus.
# The stamp is written after the graph rebuild, so it survives the release commit.
$graphCommit = '-'
if ($facts.ContainsKey('GRAPH_COMMIT')) { $graphCommit = $facts['GRAPH_COMMIT'] }
Check ($graphCommit -ne '-' -and $graphCommit.Length -ge 8) 'graph.commit_stamped'
$stampPath = Join-Path $repo 'Tools\graphify-out\graph_source_hash.txt'
$stamp = ''
if (Test-Path -LiteralPath $stampPath) {
  $stamp = ([System.IO.File]::ReadAllText($stampPath, [System.Text.Encoding]::UTF8)).Trim().ToLowerInvariant()
}
Check ($stamp -match '^[0-9a-f]{64}$') 'graph.sourceStampPresent'
$hashOut = & powershell.exe -NoProfile -ExecutionPolicy Bypass -File (Join-Path $PSScriptRoot 'graph_source_hash.ps1') 2>&1
$current = ''
foreach ($line in $hashOut) {
  $s = [string]$line
  if ($s.StartsWith('GRAPH_SOURCE_HASH=')) { $current = $s.Substring('GRAPH_SOURCE_HASH='.Length).Trim() }
}
Check ($current -match '^[0-9a-f]{64}$') 'graph.sourceHashComputed'
if ($current -eq $stamp -and $stamp -ne '') {
  Check $true 'graph.fresh'
} else {
  Check $false ('graph.fresh (stamp=' + $stamp + ' current=' + $current + ')')
}

Check (-not (Test-Path -LiteralPath (Join-Path $repo 'Tools\graphify-out\.graphify_build_state.json'))) 'cleanup.no_build_state'
Check (-not (Test-Path -LiteralPath (Join-Path $repo 'Tools\graphify-out\.graphify_labels.json.sig'))) 'cleanup.no_labels_sig'
Check (-not (Test-Path -LiteralPath (Join-Path $repo 'Tools\graphify-out\2026-11-21'))) 'cleanup.no_backup_dir'

Write-Output ('GRAPH_NODES=' + $nodes + ' GRAPH_LINKS=' + $links + ' WARN=' + $cnt + '/' + $pct + '% COMMUNITIES=' + $facts['COMMUNITIES'])
Write-Output ('HARNESS_FAIL=' + $fail)
exit $fail
