# Исправление голосовых команд (этап 49) — план реализации

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** заставить голосовые привязки надёжно срабатывать: все команды слышны, continuous-правила работают при наличии wake-правил, wake-окно не залипает, срабатывают все совпадающие активные правила.

**Architecture:** три чистые функции собирают фразы/правила из переданного списка без диска и UI; `VoiceTriggerService` строит грамматику по состоянию wake-окна и управляет окном таймером; `EventManager.NotifyVoice` вызывает `Fire` для каждого совпадающего правила. Форматы данных и интерфейс не меняются.

**Tech Stack:** C# 5 / .NET Framework 4.8, WPF, классический MSBuild, Microsoft Speech Platform 11, PowerShell-харнесы и C# smoke-тесты.

**Spec:** `docs/superpowers/specs/2026-11-24-voice-commands-fix-design.md`

## Global Constraints

- Ответы и интерфейс — только на русском; логи и имена файлов остаются на русском.
- C# 5 (никакого синтаксиса 6+), AnyCPU, `Prefer32Bit=false`, классический MSBuild.
- `.ps1` — только ASCII, без `Format-Table`; русские строки через `U()`; tools-gate блокирует подстроку `format`.
- Не трогать `userdata\`, `app.settings.json`, `app.events.json`, `app.voice.json`, `presets.settings.json`, `events\`, `hotkeys\`; не коммитить чужие untracked (`docs/prototypes/`, PNG в screenshots, `graphify-out/.vocab.txt`, `schemes/`, `installer/Output/*.exe`).
- Форматы `app.voice.json` и `app.events.json`, модель `EventBinding`, `VoiceSettings` — без изменений.
- Версию, установщик, граф и коммит делать **только по отдельной явной просьбе**; релиз 0.0.14.2b уже закрыт.
- Успех полных проверок: `HARNESS_FAIL=0`, `FILES=19`, `PRESETS_IDENTICAL=True`, `MSBUILD_EXIT=0`.

## Review Focus

- Две активные voice-привязки с одной командой → должны сработать обе: тест `voiceRules.allMatches` в Task 2.
- Wake-слово совпадает с чужим `param` → не должно срабатывать: тест `voiceRules.wakeNotCommand` в Task 2 и `voiceContinuous.wakeIsNotCommand` в Task 1.
- Continuous-правило при наличии wake-правила → срабатывает без wake: тест `voiceContinuous.yes` в Task 1 и `voiceFix.continuousIndependent` в Task 3.
- Тишина после wake → окно закрывается по таймеру, грамматика возвращается в полную: тесты `voiceFix.wakeTimerField`, `voiceFix.timerArmed`, `voiceFix.timerDisposed`, `voiceFix.grammarByState` в Task 3.
- Отключённая привязка и запись без `param` → не попадают в грамматику и не срабатывают: тесты `voicePhrases.disabledSkipped`, `voicePhrases.emptySkipped` в Task 1 и `voiceRules.disabledSkipped` в Task 2.

---

### Task 1: Чистые функции подбора фраз в `Services.Voice.cs`

**Files:**
- Modify: `Desktop Schematics/Services.Voice.cs:49–75` (удалить `expectedPhrase`), `:156–171` (пока оставить, обновится в Task 3)
- Test: `tests/UnitTests/Program.cs`

**Interfaces:**
- Consumes: `EventBinding` (`type`, `enabled`, `voiceMode`, `wakeWord`, `param`), `EventStore.IsEnabled(EventBinding)`.
- Produces:
  - `public static List<string> VoiceTriggerService.CollectVoicePhrases(IEnumerable<EventBinding> bindings, bool includeWakeWords)`
  - `public static bool VoiceTriggerService.IsContinuousCommand(IEnumerable<EventBinding> bindings, string phrase)`

- [ ] **Step 1: Write the failing C# tests**

Добавить `using System.Collections.Generic;` и в `Main()` перед `Console.WriteLine("CSHARP_TESTS_FAIL=" + failures);` тесты (фразы намеренно ASCII, чтобы source оставался ASCII):

```csharp
static EventBinding Voice(string mode, string wake, string command)
{
    EventBinding b = new EventBinding();
    b.type = "voice"; b.enabled = true;
    b.voiceMode = mode; b.wakeWord = wake; b.param = command;
    return b;
}
```

```csharp
EventBinding[] bindings = new EventBinding[] {
    Voice("wake", "wakeword", "cmd one"),
    Voice("continuous", "", "cmd two")
};
List<string> commands = VoiceTriggerService.CollectVoicePhrases(bindings, false);
Check(commands.Count == 2, "voicePhrases.commandsOnly");
Check(commands.Contains("cmd one") && commands.Contains("cmd two"), "voicePhrases.allCommands");
Check(!commands.Contains("wakeword"), "voicePhrases.noWake");
List<string> all = VoiceTriggerService.CollectVoicePhrases(bindings, true);
Check(all.Count == 3 && all.Contains("wakeword"), "voicePhrases.withWake");
EventBinding[] dup = new EventBinding[] { Voice("continuous", "", "cmd one"), Voice("wake", "", "CMD ONE") };
Check(VoiceTriggerService.CollectVoicePhrases(dup, false).Count == 1, "voicePhrases.caseInsensitiveDedup");
EventBinding off = Voice("continuous", "", "off cmd"); off.enabled = false;
EventBinding empty = Voice("continuous", "", "   ");
EventBinding[] filtered = new EventBinding[] { off, empty, Voice("continuous", "", "ok cmd") };
List<string> filteredPhrases = VoiceTriggerService.CollectVoicePhrases(filtered, false);
Check(filteredPhrases.Count == 1 && filteredPhrases.Contains("ok cmd"), "voicePhrases.disabledSkipped");
Check(filteredPhrases.Count == 1, "voicePhrases.emptySkipped");
Check(VoiceTriggerService.IsContinuousCommand(bindings, "cmd two"), "voiceContinuous.yes");
Check(!VoiceTriggerService.IsContinuousCommand(bindings, "cmd one"), "voiceContinuous.no");
Check(!VoiceTriggerService.IsContinuousCommand(bindings, "wakeword"), "voiceContinuous.wakeIsNotCommand");
```

- [ ] **Step 2: Run tests to verify they fail**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'build\build_task12.ps1' | Select-String 'MSBUILD_EXIT='`, затем `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_csharp_unit.ps1' | Select-Object -Last 3`
Expected: `MSBUILD_EXIT=0`; UNITTESTS-проект не компилируется (`CollectVoicePhrases`/`IsContinuousCommand` не определены), `HARNESS_FAIL=1`.

- [ ] **Step 3: Implement the two helpers**

В `Services.Voice.cs` удалить поле `expectedPhrase` и его присваивания в `ApplySettings`; оставить `rules` как есть. Добавить публичные статические методы с точными сигнатурами из Interfaces. Сборка: только активные voice-привязки; `param` и `wakeWord` обрезаются; пустые пропускаются; уникальность — `StringComparer.OrdinalIgnoreCase`; `wakeWord` добавляется только при `includeWakeWords`. `IsContinuousCommand` — активная voice-привязка с `voiceMode != "wake"` и `param`, равным фразе (`OrdinalIgnoreCase`).

- [ ] **Step 4: Run tests to verify they pass**

Run: те же команды, что в Step 2.
Expected: `MSBUILD_EXIT=0`, все новые `PASS ...`, `CSHARP_TESTS_FAIL=0`, `HARNESS_FAIL=0`.

- [ ] **Step 5: Commit**

```bash
git add "Desktop Schematics/Services.Voice.cs" tests/UnitTests/Program.cs
git commit -m "voice: collect all command phrases and detect continuous rules"
```
(ref. §29–30 Global Constraints — коммит только по отдельной просьбе пользователя.)

### Task 2: `EventManager.FindVoiceRules` и вызов всех совпадающих правил

**Files:**
- Modify: `Desktop Schematics/Events.cs:564–585`
- Test: `tests/UnitTests/Program.cs`

**Interfaces:**
- Consumes: `EventManager.IsEnabled(EventBinding)`, `EventBinding.param/type/enabled`, хелпер `Voice(...)` из Task 1.
- Produces: `public static List<EventBinding> EventManager.FindVoiceRules(IEnumerable<EventBinding> rules, string phrase)`.

- [ ] **Step 1: Write the failing C# tests**

```csharp
EventBinding b1 = Voice("wake", "wakeword", "go");
EventBinding b2 = Voice("continuous", "", "go");
EventBinding b3 = Voice("continuous", "", "other");
EventBinding off = Voice("continuous", "", "go"); off.enabled = false;
EventBinding foreign = new EventBinding(); foreign.type = "hotkey"; foreign.param = "go";
EventBinding[] all = new EventBinding[] { b1, b2, b3, off, foreign };
Check(EventManager.FindVoiceRules(all, " GO ").Count == 2, "voiceRules.allMatches");
Check(EventManager.FindVoiceRules(all, "wakeword").Count == 0, "voiceRules.wakeNotCommand");
Check(EventManager.FindVoiceRules(all, "missing").Count == 0, "voiceRules.noMatch");
Check(EventManager.FindVoiceRules(all, "").Count == 0, "voiceRules.emptyPhrase");
```

- [ ] **Step 2: Run tests to verify they fail**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'build\build_task12.ps1' | Select-String 'MSBUILD_EXIT='`, затем `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_csharp_unit.ps1' | Select-Object -Last 3`
Expected: UNITTESTS-проект не компилируется (`FindVoiceRules` не определён), `HARNESS_FAIL=1`.

- [ ] **Step 3: Implement `FindVoiceRules` and rewire `NotifyVoice`**

`FindVoiceRules`: пустой результат для null/пустой фразы; обрезать `phrase` и `param`; пропускать `b == null`, `!IsEnabled(b)`, `b.type != "voice"`, пустой `param`; добавлять при `StringComparison.OrdinalIgnoreCase`-равенстве; **никакого сравнения с `wakeWord`**.

`NotifyVoice`: оставить guard `applying`, заменить цикл на:

```csharp
List<EventBinding> found = FindVoiceRules(rules, phrase);
foreach (EventBinding match in found)
{
    EventBinding fired = match;
    if (timer != null && timer.Dispatcher != null)
        timer.Dispatcher.BeginInvoke(new Action(delegate { Fire(fired); }));
    else Fire(fired);
}
if (found.Count == 0) Log.Write("voice command has no matching rule: " + phrase);
```

Раннего `return` после `Fire` больше нет.

- [ ] **Step 4: Run tests to verify they pass**

Run: те же команды, что в Step 2.
Expected: `CSHARP_TESTS_FAIL=0`, `HARNESS_FAIL=0`.

- [ ] **Step 5: Commit**

```bash
git add "Desktop Schematics/Events.cs" tests/UnitTests/Program.cs
git commit -m "voice: fire every matching rule and never treat wake word as command"
```

### Task 3: Конечный автомат wake-окна, грамматика по состоянию и харнес

**Files:**
- Modify: `Desktop Schematics/Services.Voice.cs:77–206`
- Create: `tests/verify_voice_commands_fix.ps1`
- Modify: `tests/run_verify_all.ps1:12` (добавить харнес после `verify_voice_integration.ps1`)

**Interfaces:**
- Consumes: `CollectVoicePhrases(rules, !wakeArmed)`, `IsContinuousCommand(rules, text)` из Task 1; `CommandRecognized` (событие), `EventBinding.voiceMode/wakeWord/param`.
- Produces: внутренние `void BuildGrammar()`, `void OnWakeTimeout(object state)`, поле `System.Threading.Timer wakeTimer`; внешний контракт не меняется.

- [ ] **Step 1: Write the failing harness**

`tests/verify_voice_commands_fix.ps1` (только ASCII):

```powershell
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$fail = 0
$voice = Src 'Services.Voice.cs'
$events = Src 'Events.cs'

Check (!$voice.Contains('expectedPhrase')) 'voiceFix.noExpectedPhrase'
Check ($voice.Contains('CollectVoicePhrases(rules, !wakeArmed)')) 'voiceFix.grammarByState'
Check ($voice.Contains('IsContinuousCommand(rules, text)')) 'voiceFix.continuousIndependent'
Check (!$voice.Contains('HasWakeRules()) return')) 'voiceFix.noWakeFilter'
Check ($voice.Contains('System.Threading.Timer wakeTimer')) 'voiceFix.wakeTimerField'
Check ($voice.Contains('void OnWakeTimeout(object state)')) 'voiceFix.timerCallback'
Check ($voice.Contains('wakeTimer.Change(')) 'voiceFix.timerArmed'
Check ($voice.Contains('wakeTimer.Dispose()')) 'voiceFix.timerDisposed'
Check ($voice.Contains('wakeArmed = false;')) 'voiceFix.disarmsOnCommand'
Finalize
```

Добавить в `tests\run_verify_all.ps1` в список `'verify_voice_commands_fix.ps1',` сразу после `'verify_voice_integration.ps1',`.

- [ ] **Step 2: Run harness to verify it fails**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_voice_commands_fix.ps1' | Select-Object -Last 4`
Expected: несколько `FAIL voiceFix.*`, `EXIT=1`.

- [ ] **Step 3: Implement the state machine**

В `Services.Voice.cs`:
- поле `System.Threading.Timer wakeTimer`;
- `Start()`: после `ConfigureInput()`/`BuildGrammar()` создать `wakeTimer = new System.Threading.Timer(OnWakeTimeout, null, System.Threading.Timeout.Infinite, System.Threading.Timeout.Infinite);` (при `recognizer == null` не создавать);
- `Stop()`: `if (wakeTimer != null) { wakeTimer.Dispose(); wakeTimer = null; }`;
- `BuildGrammar()`() без аргументов: `Choices choices = new Choices(); foreach (string p in CollectVoicePhrases(rules, !wakeArmed)) choices.Add(p); if (choices.Get... == 0) return;` — проверку пустоты сделать через `List<string> phrases = ...; if (phrases.Count == 0) return;`; затем `GrammarBuilder builder = new GrammarBuilder(new Choices(phrases.ToArray())); engine.LoadGrammar(new Grammar(builder));` (C# 5: `new Choices(phrases.ToArray())`).
- `OnWakeTimeout(object state)`: `lock (sync) { if (!wakeArmed) return; wakeArmed = false; wakeTime = DateTime.MinValue; BuildGrammar(); if (engine != null) engine.RequestRecognizerUpdate(); Log.Write("voice command window expired by timer"); }`.
- `OnRecognized(...)`: оставить проверки `e.Result`/`Confidence`/пустоты, затем весь остальной код обернуть в `lock (sync)` и реализовать таблицу из spec:
  1. если `wakeArmed` и таймаут истёк — разоружить, перестроить грамматику, лог `voice command window expired`, **не возвращаться**;
  2. если не вооружён — искать совпадение `text` с `wakeWord` активных wake-правил; при совпадении: `wakeArmed = true; wakeTime = DateTime.Now;`, перестроить грамматику, `wakeTimer.Change(timeoutMs < 0 ? Timeout.Infinite : timeoutMs, Timeout.Infinite)`, лог `voice wake word accepted`, `return`;
  3. если не вооружён, есть wake-правила, но `!IsContinuousCommand(rules, text)` — проигнорировать с логом `voice command requires wake word`, `return`;
  4. иначе вызвать `CommandRecognized(text)`; если `wakeArmed` — разоружить, `wakeTimer.Change(Timeout.Infinite, Timeout.Infinite)`, перестроить грамматику.
- Удалить `HasWakeRules()` или оставить неиспользуемой (харнес требует отсутствия `HasWakeRules()) return`).

- [ ] **Step 4: Run harness to verify it passes**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_voice_commands_fix.ps1' | Select-Object -Last 4`
Expected: все `PASS voiceFix.*`, `EXIT=0`.

- [ ] **Step 5: Full verification and commit**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'build\build_task12.ps1' | Select-String 'MSBUILD_EXIT='`, затем `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\run_verify_all.ps1' | Select-Object -Last 4`, затем `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_presets_unchanged.ps1' | Select-String 'FILES=|PRESETS_IDENTICAL='`.
Expected: `MSBUILD_EXIT=0`, `HARNESS_FAIL=0`, `EXIT=0`, `FILES=19`, `PRESETS_IDENTICAL=True`.

```bash
git add "Desktop Schematics/Services.Voice.cs" tests/verify_voice_commands_fix.ps1 tests/run_verify_all.ps1
git commit -m "voice: rebuild grammar by wake state and expire wake window with timer"
```

## Self-review (выполняется автором плана)

- Все требования spec покрыты: сбор всех фраз (Task 1/3), wake vs command (Task 1/2/3), все совпадающие правила (Task 2), continuous без wake (Task 1/3), таймер и возврат грамматики (Task 3), неизменность форматов и UI (Global Constraints).
- Сигнатуры согласованы: `CollectVoicePhrases`, `IsContinuousCommand`, `FindVoiceRules` используются в Task 3 и UnitTests в тех же именах.
- Ни один шаг не описывает готовое тело функции там, где достаточно сигнатуры и теста; исключения — точные фрагменты `NotifyVoice` и харнес (они фиксируют контракт).
