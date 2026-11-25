$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
# RED/GREEN harness: new event-rule model (param, delay, six types, validation).
# Pure ASCII: Russian keys are assembled from Unicode code points by U().
$root = (Join-Path $repo 'Desktop Schematics')
$fail = 0
function Check([bool]$ok, [string]$name) {
    if ($ok) { Write-Output ('PASS ' + $name) }
    else { Write-Output ('FAIL ' + $name); $script:fail++ }
}
function ReadText([string]$name) {
    $p = Join-Path $root $name
    if (Test-Path -LiteralPath $p) { return (Get-Content -LiteralPath $p -Raw -Encoding UTF8) }
    return ''
}
function U([int[]]$codes) {
    $sb = New-Object System.Text.StringBuilder
    foreach ($c in $codes) { [void]$sb.Append([char]$c) }
    return $sb.ToString()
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
        elseif ($c -eq '}') {
            $depth--
            if ($depth -eq 0) { return $text.Substring($open + 1, $j - $open - 1) }
        }
    }
    return ''
}

$events = ReadText 'Events.cs'

# --- EventBinding: new fields, defaults, using ---
Check ($events.Contains('public string param { get; set; }')) 'model.paramProperty'
Check ($events.Contains('public int delay { get; set; }')) 'model.delayProperty'
Check ([regex]::IsMatch($events, '(?s)EventBinding\(\)\s*\{.*?param\s*=\s*"";')) 'model.paramDefault'
Check ([regex]::IsMatch($events, '(?s)EventBinding\(\)\s*\{.*?delay\s*=\s*0;')) 'model.delayDefault'
Check ([regex]::IsMatch($events, '(?s)EventBinding\(\)\s*\{.*?enabled\s*=\s*true;')) 'model.enabledKept'
Check ($events.Contains('using System.Text.RegularExpressions;')) 'model.regexUsing'

# --- Description: param and delay shown in the card ---
Check ($events.Contains('if (!string.IsNullOrEmpty(param)) parts.Add(ConditionText(type, param));')) 'model.descriptionParam'
$sec = U @(0x0020,0x0441,0x0435,0x043A)
Check ($events.Contains('if (type != "schedule" && delay > 0) parts.Add(delay + Loc.T("' + $sec + '"));')) 'model.descriptionDelay'

# --- EventStore.Types: exactly six new ids, none of the old ones ---
$typesBody = ''
$tm = [regex]::Match($events, '(?s)Types\s*=\s*new string\[\]\s*\{([^}]*)\}')
if ($tm.Success) { $typesBody = $tm.Groups[1].Value }
Check ($tm.Success) 'model.typesInitializer'
$ids = @('schedule','idle','power','monitor','foreground','process','voice')
foreach ($t in $ids) { Check ($typesBody.Contains('"' + $t + '"')) ('model.type.' + $t) }
Check (-not $typesBody.Contains('"device"')) 'model.noDevice'
Check ([regex]::Matches($typesBody, '"[a-z-]+"').Count -eq 7) 'model.typesCount'
foreach ($old in @('display-change','unlock','device-change','process-start','device')) {
    Check (-not $typesBody.Contains('"' + $old + '"')) ('model.noOld.' + $old)
}

# --- TypeName: seven cases, seven Russian keys, raw type as default ---
$tn = ''
$nm = [regex]::Match($events, '(?s)public static string TypeName\(string type\)\s*\{(.*?)public static string Validate')
if ($nm.Success) { $tn = $nm.Groups[1].Value }
Check ($nm.Success) 'model.typeNamePresent'
Check ($tn.Contains('switch (type)')) 'model.typeNameSwitch'
$typeNames = @{
    'schedule'   = @(0x041F,0x043E,0x0020,0x0440,0x0430,0x0441,0x043F,0x0438,0x0441,0x0430,0x043D,0x0438,0x044E);
    'idle'       = @(0x0411,0x0435,0x0437,0x0434,0x0435,0x0439,0x0441,0x0442,0x0432,0x0438,0x0435);
    'power'      = @(0x041F,0x0438,0x0442,0x0430,0x043D,0x0438,0x0435);
    'monitor'    = @(0x041F,0x043E,0x0434,0x043A,0x043B,0x044E,0x0447,0x0435,0x043D,0x0438,0x0435,0x0020,0x043C,0x043E,0x043D,0x0438,0x0442,0x043E,0x0440,0x0430);
    'foreground' = @(0x0417,0x0430,0x043F,0x0443,0x0441,0x043A,0x0020,0x043F,0x0440,0x0438,0x043B,0x043E,0x0436,0x0435,0x043D,0x0438,0x044F);
    'process'    = @(0x041F,0x0440,0x043E,0x0446,0x0435,0x0441,0x0441);
    'voice'      = @(0x0413,0x043E,0x043B,0x043E,0x0441,0x043E,0x0432,0x0430,0x044F,0x0020,0x043A,0x043E,0x043C,0x0430,0x043D,0x0434,0x0430)
}
foreach ($t in $ids) {
    Check ($tn.Contains('case "' + $t + '":')) ('model.typeName.case.' + $t)
    Check ($tn.Contains('Loc.T("' + (U $typeNames[$t]) + '")')) ('model.typeName.loc.' + $t)
}
Check (-not $tn.Contains('case "device":')) 'model.typeName.noDevice'
Check ($tn.Contains('default: return type ?? "";')) 'model.typeName.default'

# --- Validate: new checks come after preset/icon checks ---
$v = ''
$vm = [regex]::Match($events, '(?s)Validate\(EventBinding b,\s*ICollection<string> presetNames,\s*ICollection<string> iconNames,\s*ICollection<string> windowNames\)\s*\{(.*?)public class EventStoreData')
if ($vm.Success) { $v = $vm.Groups[1].Value }
Check ($vm.Success) 'model.validatePresent'
Check ([regex]::IsMatch($v, '(?s)iconNames\.Contains\(icons\).*?b\.delay\s*<\s*0')) 'model.validate.order'
Check ($v.Contains('if (b.delay < 0) return Loc.T("' + (U @(0x0417,0x0430,0x0434,0x0435,0x0440,0x0436,0x043A,0x0430,0x0020,0x043D,0x0435,0x0020,0x043C,0x043E,0x0436,0x0435,0x0442,0x0020,0x0431,0x044B,0x0442,0x044C,0x0020,0x043E,0x0442,0x0440,0x0438,0x0446,0x0430,0x0442,0x0435,0x043B,0x044C,0x043D,0x043E,0x0439)) + '");')) 'model.validate.delay'
Check ($v.Contains('case "schedule":')) 'model.validate.scheduleCase'
Check ([regex]::IsMatch($v, "b\.param\.Split\(','\)")) 'model.validate.scheduleSplit'
Check ($v.Contains('@"^(\d{1,2}):(\d{2})$"')) 'model.validate.scheduleRegex'
Check ($v.Contains('hour > 23') -and $v.Contains('minute > 59')) 'model.validate.scheduleBounds'
$timeMsg = U @(0x0423,0x043A,0x0430,0x0436,0x0438,0x0442,0x0435,0x0020,0x0432,0x0440,0x0435,0x043C,0x044F,0x0020,0x0432,0x0020,0x0444,0x043E,0x0440,0x043C,0x0430,0x0442,0x0435,0x0020,0x0427,0x0427,0x003A,0x041C,0x041C)
Check ($v.Contains('Loc.T("' + $timeMsg + '")')) 'model.validate.scheduleMessage'
# At-least-one semantics: accumulate success, no early error return inside the loop.
$schedule = ''
$sc = [regex]::Match($v, '(?s)case "schedule":(.*?)case "idle":')
if ($sc.Success) { $schedule = $sc.Groups[1].Value }
$loopBody = BlockAfter $schedule "foreach (string part in b.param.Split(','))"
Check ($schedule.Contains('bool anyTime = false;') -and $schedule.Contains('anyTime = true;')) 'model.validate.scheduleAccumulate'
Check ($schedule.Contains('if (!anyTime) return Loc.T("' + $timeMsg + '");')) 'model.validate.scheduleAtLeastOne'
Check ($loopBody -ne '' -and -not $loopBody.Contains('return Loc.T(')) 'model.validate.scheduleNoEarlyReturn'
Check ($loopBody.Contains('continue;')) 'model.validate.scheduleSkipBad'
Check ($v.Contains('case "idle":') -and $v.Contains('int.TryParse') -and $v.Contains('1440')) 'model.validate.idle'
Check ($v.Contains('Loc.T("' + (U @(0x0423,0x043A,0x0430,0x0436,0x0438,0x0442,0x0435,0x0020,0x043F,0x0440,0x043E,0x0441,0x0442,0x043E,0x0439,0x0020,0x043E,0x0442,0x0020,0x0031,0x0020,0x0434,0x043E,0x0020,0x0031,0x0034,0x0034,0x0030,0x0020,0x043C,0x0438,0x043D,0x0443,0x0442)) + '")')) 'model.validate.idleMessage'
Check ($v.Contains('case "power":') -and $v.Contains('"ac"')) 'model.validate.powerCase'
Check ($v.Contains('"below:"') -and $v.Contains('"above:"') -and $v.Contains('100')) 'model.validate.powerModes'
Check ($v.Contains('Loc.T("' + (U @(0x041D,0x0435,0x043A,0x043E,0x0440,0x0440,0x0435,0x043A,0x0442,0x043D,0x044B,0x0435,0x0020,0x043D,0x0430,0x0441,0x0442,0x0440,0x043E,0x0439,0x043A,0x0438,0x0020,0x043F,0x0438,0x0442,0x0430,0x043D,0x0438,0x044F)) + '")')) 'model.validate.powerMessage'
Check ($v.Contains('case "monitor":') -and $v.Contains('Loc.T("' + (U @(0x0412,0x044B,0x0431,0x0435,0x0440,0x0438,0x0442,0x0435,0x0020,0x043C,0x043E,0x043D,0x0438,0x0442,0x043E,0x0440)) + '")')) 'model.validate.monitor'
Check ($v.Contains('case "foreground":') -and $v.Contains('ForegroundTrigger.ParseParam') -and $v.Contains('Loc.T("' + (U @(0x0423,0x043A,0x0430,0x0436,0x0438,0x0442,0x0435,0x0020,0x0438,0x043C,0x044F,0x0020,0x043F,0x0440,0x043E,0x0446,0x0435,0x0441,0x0441,0x0430)) + '")')) 'model.validate.foreground'
Check (-not $v.Contains('case "device":')) 'model.validate.noDevice'
Check ($v.Contains('b.param')) 'model.validate.param'
Check ($v.Contains('return null;')) 'model.validate.ok'

# Smart schedule: separate optional fields on EventBinding (approach A).
Check ($events.Contains('public string scheduleMode { get; set; }') -and
       $events.Contains('public string scheduleDays { get; set; }') -and
       $events.Contains('public string scheduleDate { get; set; }')) 'schedule.mode.fields'
$ctor = BlockAfter $events 'public EventBinding()'
Check ($ctor.Contains('scheduleMode = "daily";') -and
       $ctor.Contains('scheduleDays = "";') -and
       $ctor.Contains('scheduleDate = "";')) 'schedule.mode.default'
$trig = ReadText 'EventTriggers.Schedule.cs'
Check ($trig.Contains('scheduleMode') -and $trig.Contains('scheduleDays') -and
       $trig.Contains('scheduleDate') -and $trig.Contains('DayOfWeek') -and
       $trig.Contains('yyyy-MM-dd')) 'schedule.trigger.restrictions'
Check ($schedule.Contains('scheduleMode') -and $schedule.Contains('scheduleDays') -and
       $schedule.Contains('scheduleDate')) 'schedule.validate.restrictions'

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
exit $(if ($fail -eq 0) { 0 } else { 1 })
