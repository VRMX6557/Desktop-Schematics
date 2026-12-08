# RED/GREEN harness: stage 119 - monitor event direction (connect/disconnect/both).
# Event "monitor" (Connect monitor): new optional EventBinding.monitorMode.
# Values: connect (default, legacy), disconnect, both. Pure ASCII; Russian via U().
# Source-level checks only. No Format-Table. C# 5.
$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$root = Join-Path $repo 'Desktop Schematics'
$fail = 0

# --- Russian keys (UCS-2 code points) ---
$navCaption   = U @(0x041D,0x0430,0x043F,0x0440,0x0430,0x0432,0x043B,0x0435,0x043D,0x0438,0x0435,0x003A)   # Napravlenie:
$connectRu    = U @(0x041F,0x043E,0x0434,0x043A,0x043B,0x044E,0x0447,0x0435,0x043D,0x0438,0x0435)          # Podklyuchenie
$disconnectRu = U @(0x041E,0x0442,0x043A,0x043B,0x044E,0x0447,0x0435,0x043D,0x0438,0x0435)                 # Otklyuchenie
$bothRu       = U @(0x041E,0x0431,0x0430)                                                                  # Oba
# lowercase forms used inside MonitorModeOf normalization
$connectRuLow    = U @(0x043F,0x043E,0x0434,0x043A,0x043B,0x044E,0x0447,0x0435,0x043D,0x0438,0x0435)        # podklyuchenie
$disconnectRuLow = U @(0x043E,0x0442,0x043A,0x043B,0x044E,0x0447,0x0435,0x043D,0x0438,0x0435)              # otklyuchenie
$bothRuLow       = U @(0x043E,0x0431,0x0430)                                                               # oba

function ReadText([string]$name) {
    $p = Join-Path $root $name
    if (Test-Path -LiteralPath $p) { return (Get-Content -LiteralPath $p -Raw -Encoding UTF8) }
    return ''
}
function BlockAfter([string]$text, [string]$marker) {
    $i = $text.IndexOf($marker)
    if ($i -lt 0) { return '' }
    $open = $text.IndexOf('{', $i)
    if ($open -lt 0) { return '' }
    $depth = 0
    for ($j = $open; $j -lt $text.Length; $j++) {
        $c = $text[$j]
        if ($c -eq '{') { $depth++ }
        elseif ($c -eq '}') { $depth--; if ($depth -eq 0) { return $text.Substring($open + 1, $j - $open - 1) } }
    }
    return ''
}

$events   = ReadText 'Events.cs'
$trigger  = ReadText 'EventTriggers.Monitor.cs'
$xaml     = ReadText 'EventDialog.xaml'
$dialog   = ReadText 'EventDialog.xaml.cs'
$settings = ReadText 'Settings.cs'

# =====================================================================
# 1. Model: optional field + default + normalized modes (Events.cs)
# =====================================================================
Check ($events.Contains('public string monitorMode { get; set; }')) 'mcm.model.field'
Check ($events.Contains('monitorMode = "connect";')) 'mcm.model.defaultConnect'

$ctor = BlockAfter $events 'public EventBinding()'
Check ($ctor.Contains('monitorMode = "connect";')) 'mcm.model.defaultInCtor'

Check ($events.Contains('public const string MonitorModeConnect = "connect";')) 'mcm.const.connect'
Check ($events.Contains('public const string MonitorModeDisconnect = "disconnect";')) 'mcm.const.disconnect'
Check ($events.Contains('public const string MonitorModeBoth = "both";')) 'mcm.const.both'

Check ($events.Contains('public static string MonitorModeOf(EventBinding b)')) 'mcm.modeOf.binding'
Check ($events.Contains('public static string MonitorModeOf(string raw)')) 'mcm.modeOf.raw'

$modeOf = BlockAfter $events 'public static string MonitorModeOf(string raw)'
Check ($modeOf.Length -gt 0) 'mcm.modeOf.body'
# Legacy / null / empty / unknown -> connect
Check ($modeOf.Contains('string.IsNullOrEmpty')) 'mcm.legacy.nullOrEmpty'
Check ($modeOf.Contains('return MonitorModeConnect;')) 'mcm.legacy.fallbackConnect'
Check ($modeOf.Contains('Trim')) 'mcm.legacy.trim'
Check ($modeOf.Contains('ToLowerInvariant')) 'mcm.legacy.caseInsensitive'
# Recognize both disconnect and both; connect is the default
Check ($modeOf.Contains('MonitorModeDisconnect')) 'mcm.modeOf.disconnect'
Check ($modeOf.Contains('MonitorModeBoth')) 'mcm.modeOf.both'
Check ($modeOf.Contains('MonitorModeDisconnect')) 'mcm.modeOf.disconnectToken'
Check ($modeOf.Contains('MonitorModeBoth')) 'mcm.modeOf.bothToken'
# Legacy Russian spellings are accepted too (optional but supported)
Check ($modeOf.Contains($disconnectRuLow)) 'mcm.modeOf.ruDisconnect'
Check ($modeOf.Contains($bothRuLow)) 'mcm.modeOf.ruBoth'
Check ($modeOf.Contains($connectRuLow)) 'mcm.modeOf.ruConnect'

$modeOfBinding = BlockAfter $events 'public static string MonitorModeOf(EventBinding b)'
Check ($modeOfBinding.Length -gt 0) 'mcm.modeOf.bindingBody'
Check ($modeOfBinding.Contains('monitorMode')) 'mcm.modeOf.readsField'
Check ($modeOfBinding.Contains('return MonitorModeOf(')) 'mcm.modeOf.delegatesRaw'

# =====================================================================
# 2. EventManager transitions honor direction (Events.cs)
# =====================================================================
$tick = BlockAfter $events 'static void Tick'
Check ($tick.Length -gt 0) 'mcm.tick.found'

# monitor-only direction; non-monitor rules unchanged (rise-only)
Check ($tick.Contains('b.type == "monitor"')) 'mcm.monitorOnly'
Check ($tick.Contains('EventStore.MonitorModeOf(b)')) 'mcm.modeRead'
Check ($tick.Contains('fireOnRise')) 'mcm.fireOnRise.present'
Check ($tick.Contains('fireOnFall')) 'mcm.fireOnFall.present'
Check ($tick.Contains('fireOnRise = monitorMode == EventStore.MonitorModeConnect || monitorMode == EventStore.MonitorModeBoth')) 'mcm.fireOnRise.expr'
Check ($tick.Contains('fireOnFall = monitorMode == EventStore.MonitorModeDisconnect || monitorMode == EventStore.MonitorModeBoth')) 'mcm.fireOnFall.expr'

# rising / falling transitions; first observation never fires
Check ($tick.Contains('!previous && now')) 'mcm.rising'
Check ($tick.Contains('previous && !now')) 'mcm.falling'
Check ($tick.Contains('!lastState.TryGetValue(key, out previous)')) 'mcm.firstObservation.guard'
Check ($tick.Contains('lastState[key] = now;')) 'mcm.firstObservation.store'
Check ([regex]::IsMatch($tick, '(?s)!lastState\.TryGetValue\(key, out previous\).*?continue;')) 'mcm.firstObservation.noFire'

# applying suppression for both directions; Fire still guards
Check ($tick.Contains('if (applying) { lastState[key] = now; continue; }')) 'mcm.applying.rise'
Check ([regex]::IsMatch($tick, '!applying')) 'mcm.applying.fall'
Check ($events.Contains('if (applying) return;')) 'mcm.fireGuard'

# delay: ScheduleOrFire + pending direction + cancel + recheck
Check ($events.Contains('void ScheduleOrFire(EventBinding b, string key, bool rising)')) 'mcm.scheduleOrFire.sig'
Check ($events.Contains('ScheduleOrFire(b, key, true)')) 'mcm.scheduleOrFire.rise'
Check ($events.Contains('ScheduleOrFire(b, key, false)')) 'mcm.scheduleOrFire.fall'
Check ($events.Contains('b.type == "schedule" || b.delay <= 0')) 'mcm.scheduleNoDelay'
Check ($events.Contains('AddSeconds(b.delay)')) 'mcm.delay.applied'
Check ($events.Contains('pendingOnRise')) 'mcm.pendingOnRise.decl'
Check ($events.Contains('pendingOnRise[key] = rising;')) 'mcm.pendingOnRise.set'
Check ($events.Contains('pending.Remove(key);')) 'mcm.pending.cancel'
Check ($events.Contains('pendingOnRise.Remove(key);')) 'mcm.pendingOnRise.cancel'
Check ($events.Contains('pendingOnRise.Remove(item.Key);')) 'mcm.pendingOnRise.removeDue'
Check ($events.Contains('pendingOnRise.TryGetValue(item.Key, out pendingRising)')) 'mcm.pendingOnRise.recheck'
Check ($events.Contains('pendingRising = true;')) 'mcm.pendingOnRise.defaultRise'
Check ($events.Contains('stillTriggered = pendingRising ? presentNow : !presentNow;')) 'mcm.pending.recheckDirection'
Check ($events.Contains('if (EventTriggers.IsTrue(b)) Fire(b);') -or $events.Contains('EventTriggers.IsTrue(b)')) 'mcm.pending.recheckTrue'

# KeyOf includes normalized monitorMode so two monitor rules don't share state
$keyOf = BlockAfter $events 'static string KeyOf'
Check ($keyOf.Contains('EventStore.MonitorModeOf(b)')) 'mcm.keyOf.mode'

# cleanup paths clear pendingOnRise too
Check ($events.Contains('pendingOnRise.Clear();')) 'mcm.pendingOnRise.clear'
Check ($events.Contains('pendingOnRise.Remove(key);')) 'mcm.pendingOnRise.removeStale'

# unchanged baselines kept
Check ($events.Contains('static void Fire(EventBinding b)')) 'mcm.fire.kept'
Check ($events.Contains('EventTriggers.IsTrue(b)')) 'mcm.isTrue'
Check ($events.Contains('pending.Clear();')) 'mcm.pending.clear'
Check ($events.Contains('lastState.Clear();')) 'mcm.lastState.clear'

# =====================================================================
# 3. Detector untouched: physical presence only (EventTriggers.Monitor.cs)
# =====================================================================
Check ($trigger.Contains('public static bool IsTrue(EventBinding b)')) 'mcm.detector.method'
Check ($trigger.Contains('MonitorService.GetMonitors()')) 'mcm.detector.source'
Check ($trigger.Contains('m.Active')) 'mcm.detector.active'
Check ($trigger.Contains('!m.Disconnected')) 'mcm.detector.notDisconnected'
Check ($trigger.Contains('if (string.IsNullOrEmpty(b.param)) return false;')) 'mcm.detector.emptyParam'
Check ($trigger.Contains('m.ShortId')) 'mcm.detector.shortId'
Check ($trigger.Contains('b.param')) 'mcm.detector.param'
Check ($trigger.Contains('StringComparison.OrdinalIgnoreCase')) 'mcm.detector.caseInsensitive'
Check ($trigger.Contains('try') -and $trigger.Contains('catch')) 'mcm.detector.tryCatch'
Check (-not $trigger.Contains('monitorMode')) 'mcm.detector.noModeInDetector'
Check (-not $trigger.Contains('MonitorModeOf')) 'mcm.detector.noModeOfInDetector'

# =====================================================================
# 4. Dialog XAML: MonitorModeCombo next to MonitorCombo
# =====================================================================
$monitorPanel = ''
$mp = [regex]::Match($xaml, '(?s)<StackPanel x:Name="MonitorPanel"(.*?)</StackPanel>')
if ($mp.Success) { $monitorPanel = $mp.Value }

Check ($monitorPanel.Contains('x:Name="MonitorCombo"')) 'xaml.monitorCombo.kept'
Check ($monitorPanel.Contains('x:Name="MonitorModeCombo"')) 'xaml.monitorModeCombo'
Check (-not $monitorPanel.Contains('Content="' + $navCaption + '"')) 'xaml.direction.caption.removed'
Check ($monitorPanel.Contains('Orientation="Horizontal"')) 'xaml.monitorPanel.horizontal'
Check ($xaml.Contains('x:Name="MonitorPanel"') -and $xaml.Contains('Grid.ColumnSpan="3"')) 'xaml.monitorPanel.colspan'
Check ([regex]::IsMatch($xaml, 'x:Name="MonitorPanel"[^>]*Visibility="Collapsed"')) 'xaml.monitorPanel.collapsed'
Check ([regex]::IsMatch($xaml, 'x:Name="MonitorPanel"[^>]*Margin="0,8,0,8"')) 'xaml.monitorPanel.margin'
Check ($monitorPanel.Contains('x:Name="MonitorModeCombo" Width="140" Height="26"')) 'xaml.monitorModeCombo.width'
Check ($monitorPanel.Contains('x:Name="MonitorCombo"')) 'xaml.order.monitorFirst'
$idxMon = $monitorPanel.IndexOf('x:Name="MonitorCombo"')
$idxMode = $monitorPanel.IndexOf('x:Name="MonitorModeCombo"')
Check ($idxMon -ge 0 -and $idxMode -gt $idxMon) 'xaml.order.modeAfterMonitor'

# =====================================================================
# 5. Dialog code-behind: populate + restore + save
# =====================================================================
# three localized choices with stable tags
Check (([regex]::Matches($dialog, 'AddChoice\(MonitorModeCombo')).Count -ge 3) 'xaml.populate.three'
Check ($dialog.Contains('AddChoice(MonitorModeCombo, Loc.T("' + $connectRu + '"), EventStore.MonitorModeConnect, false);')) 'xaml.populate.connect'
Check ($dialog.Contains('AddChoice(MonitorModeCombo, Loc.T("' + $disconnectRu + '"), EventStore.MonitorModeDisconnect, false);')) 'xaml.populate.disconnect'
Check ($dialog.Contains('AddChoice(MonitorModeCombo, Loc.T("' + $bothRu + '"), EventStore.MonitorModeBoth, false);')) 'xaml.populate.both'
Check ($dialog.Contains('SelectByTag(MonitorModeCombo, EventStore.MonitorModeConnect);')) 'xaml.default.connect'

# restore when editing inside case "monitor"
$monitorCase = ''
$mc = [regex]::Match($dialog, '(?s)case "monitor":(.*?)case "foreground":')
if ($mc.Success) { $monitorCase = $mc.Groups[1].Value }
Check ($monitorCase.Contains('SelectByTag(MonitorModeCombo, EventStore.MonitorModeOf(binding));')) 'xaml.restore.modeOf'

# save
$ok = BlockAfter $dialog 'void BtnOk_Click'
Check ($ok.Contains('b.monitorMode')) 'xaml.save.monitorMode'
Check ($ok.Contains('SelectedTag(MonitorModeCombo)')) 'xaml.save.selectedTag'
Check ($ok.Contains('EventStore.MonitorModeOf(')) 'xaml.save.normalized'

# localization keys (Settings.cs Loc.En)
Check (-not $settings.Contains('En["' + $navCaption + '"]')) 'loc.direction.removed'
Check ($settings.Contains('En["' + $connectRu + '"] = "Connect";')) 'loc.connect'
Check ($settings.Contains('En["' + $disconnectRu + '"] = "Disconnect";')) 'loc.disconnect'
Check ($settings.Contains('En["' + $bothRu + '"] = "Both";')) 'loc.both'

# =====================================================================
# 6. Backward compatibility / data format not broken
# =====================================================================
# Unknown key in JSON is ignored by JavaScriptSerializer; missing monitorMode keeps ctor default.
Check ($events.Contains('monitorMode = "connect";')) 'mcm.compat.defaultConnect'
Check ($events.Contains('js.Deserialize<EventBinding>')) 'mcm.compat.deserialize'
Check ($events.Contains('js.Serialize(')) 'mcm.compat.serialize'
Check ($events.Contains('Tools.NormalizeBindingJson')) 'mcm.compat.normalizeBindingKept'
# event type list unchanged: six types, "monitor" kept
Check ($events.Contains('"monitor"')) 'mcm.compat.monitorType'
Check ([regex]::IsMatch($events, 'Types\s*=\s*new string\[\]\s*\{\s*"schedule",\s*"idle",\s*"power",\s*"monitor",\s*"foreground",\s*"process"\s*\}')) 'mcm.compat.typesSix'

# C# 5 only in touched sources (no C#6+ obvious tokens in this harness scope is enforced by build; sanity grep)
foreach ($tok in @('=>', 'nameof(', '??=', '?.', 'string.Create')) {
    # '=>' allowed nowhere in these C#5 sources
    if ($tok -eq '=>') {
        Check (-not $events.Contains('=>') -and -not $dialog.Contains('=>') -and -not $trigger.Contains('=>')) 'mcm.csharp5.noArrow'
    }
}

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
