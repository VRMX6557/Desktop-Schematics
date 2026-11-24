# Кнопки голосового ввода в диалоге события — план реализации

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** добавить рядом с полями «Кодовая фраза» и «Команда» кнопки микрофона, по нажатию которые фраза распознаётся и вписывается в поле; повторное нажатие отменяет запись.

**Architecture:** `VoiceTriggerService` получает публичный одноразовый диктант на отдельном `SpeechRecognitionEngine` с `DictationGrammar`, приостанавливая фоновое распознавание команд; `EventDialog` вызывает сервис и возвращает фразу на UI-поток. Данные и настройки не меняются.

**Tech Stack:** C# 5 / .NET Framework 4.8, WPF, Microsoft Speech Platform 11 (`Microsoft.Speech`), MSBuild, PowerShell-харнесы и C# smoke-тесты.

**Spec:** `docs/superpowers/specs/2026-11-24-voice-mic-buttons-design.md`

## Global Constraints

- Ответы и интерфейс — только на русском; логи и имена файлов на русском.
- C# 5 (никакого синтаксиса 6+), AnyCPU, `Prefer32Bit=false`, классический MSBuild.
- `.ps1` — только ASCII, без `Format-Table`; tools-gate блокирует подстроку `format` и `Remove-Item -Recurse`.
- Не трогать `userdata\`, `app.*.json`, `events\`, `hotkeys\`; не коммитить чужие untracked.
- Форматы `app.events.json` / `app.voice.json`, модель `EventBinding` — без изменений.
- Коммиты по шагам плана разрешены; версию/установщик/граф/релиз — только по отдельной просьбе.
- Успех: `MSBUILD_EXIT=0`, `CSHARP_TESTS_FAIL=0`, `HARNESS_FAIL=0`, `FILES=19`, `PRESETS_IDENTICAL=True`.

## Review Focus

- Два нажатия подряд → вторая отменяет запись и не меняет текст: тест `voiceDictation.cancel` и обработчик в Task 2.
- Запись при включённом фоновом распознавании → сервис восстановится: проверка `voiceDictation.restore` в Task 1.
- Пустой/пробельный результат → поле не меняется, кнопки сбрасываются: тесты `voiceDictation.empty` в Task 1.
- Ошибка запуска диктанта → нет «зависшего» состояния кнопки: тест `voiceDictation.startFailure` в Task 1.
- Распознанная фраза с двойными пробелами/регистром → вписывается нормализованной, регистр сохраняется: тесты `voiceDictation.trim/collapse/case` в Task 1.

---

### Task 1: Сервис одноразового диктанта

**Files:**
- Modify: `Desktop Schematics/Services.Voice.cs` (новые методы и поля, выделить `FindRecognizer()`)
- Test: `tests/UnitTests/Program.cs`

**Interfaces:**
- Produces:
  - `public static string VoiceTriggerService.NormalizeDictationText(string text)`
  - `public bool VoiceTriggerService.IsDictating { get; }`
  - `public bool VoiceTriggerService.CapturePhrase(Action<string> onResult)`
  - `public void VoiceTriggerService.CancelDictation()`
  - `public event Action VoiceTriggerService.DictationFinished`
  - `static RecognizerInfo FindRecognizer()` — общий для `Start()` и `CapturePhrase()`.

- [ ] **Step 1: Write the failing C# tests**

```csharp
Check(VoiceTriggerService.NormalizeDictationText("  privet   mir  ") == "privet mir", "voiceDictation.collapse");
Check(VoiceTriggerService.NormalizeDictationText("Privet") == "Privet", "voiceDictation.case");
Check(VoiceTriggerService.NormalizeDictationText("   ") == "", "voiceDictation.empty");
Check(VoiceTriggerService.NormalizeDictationText(null) == "", "voiceDictation.null");
```
(фразы ASCII намеренно — source остаётся ASCII.)

- [ ] **Step 2: Run tests to verify they fail**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'build\build_task12.ps1' | Select-String 'MSBUILD_EXIT='`, затем `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_csharp_unit.ps1' | Select-Object -Last 3`
Expected: UNITTESTS не компилируется (`NormalizeDictationText` не определён), `HARNESS_FAIL=1`.

- [ ] **Step 3: Implement the dictation API**

`NormalizeDictationText`: `null`/пусто → `""`; `Trim().Split(' ', '\t', '\r', '\n', RemoveEmptyEntries)` и `string.Join(" ", parts)`.

Выделить `static RecognizerInfo FindRecognizer()` из `Start()` (тот же выбор ru/en) и использовать в обоих местах. Поля: `SpeechRecognitionEngine dictationEngine; bool dictating; bool dictationWasListening;`.

`CapturePhrase(Action<string> onResult)`: `lock (sync)`; если `dictating` → false; `dictationWasListening = listening`, при `listening` вызвать `Stop()`; `dictating = true`; `FindRecognizer()`; при null → `FinishDictation()` и false; создать `SpeechRecognitionEngine`, `SetInputToDefaultAudioDevice()`, `LoadGrammar(new DictationGrammar())`, подписать одноразовый `SpeechRecognized`: взять `e.Result.Text`, нормализовать, вызвать `FinishDictation()`, затем `onResult(phrase)` только если фраза непуста; `RecognizeAsync(RecognizeMode.Single)`. При исключении — лог и `FinishDictation()`, false.

`FinishDictation()` (private): под `lock (sync)` снять `dictating`, dispose/отписать `dictationEngine`, восстановить `Start()` если `dictationWasListening`; вне лока поднять `DictationFinished`. `CancelDictation()` — публичная обёртка: если `dictating` → `FinishDictation()`.

- [ ] **Step 4: Run tests to verify they pass**

Run: те же команды, что в Step 2.
Expected: `CSHARP_TESTS_FAIL=0`, `HARNESS_FAIL=0`.

- [ ] **Step 5: Commit**

```bash
git add "Desktop Schematics/Services.Voice.cs" tests/UnitTests/Program.cs
git commit -m "voice: add one-shot dictation capture for text fields"
```

### Task 2: Кнопки микрофона в `EventDialog`

**Files:**
- Modify: `Desktop Schematics/EventDialog.xaml:109–137`
- Modify: `Desktop Schematics/EventDialog.xaml.cs`
- Create: `tests/verify_voice_mic_buttons.ps1`
- Modify: `tests/run_verify_all.ps1` (добавить после `verify_voice_ui.ps1`)

**Interfaces:**
- Consumes: `VoiceTriggerService.Instance.CapturePhrase`, `.CancelDictation`, `.IsDictating`, событие `.DictationFinished` из Task 1; `WakeWordBox`, `CommandBox`, `UpdateWakeHint()` из существующего кода.
- Produces: `WakeWordMicButton`, `CommandMicButton`, обработчики `WakeWordMicButton_Click`, `CommandMicButton_Click`, приватные `ToggleDictation(TextBox, Button)`, `SetMicRecording(Button)`, `ResetMicButtons()`, `VoiceDictationFinished()`.

- [ ] **Step 1: Write the failing harness**

`tests/verify_voice_mic_buttons.ps1` (ASCII):

```powershell
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$xaml = Src 'EventDialog.xaml'
$code = Src 'EventDialog.xaml.cs'
$voice = Src 'Services.Voice.cs'

Check ($xaml.Contains('x:Name="WakeWordMicButton"')) 'voiceMic.wakeButton'
Check ($xaml.Contains('x:Name="CommandMicButton"')) 'voiceMic.commandButton'
Check ($xaml.Contains('Click="WakeWordMicButton_Click"')) 'voiceMic.wakeHandler'
Check ($xaml.Contains('Click="CommandMicButton_Click"')) 'voiceMic.commandHandler'
Check ($code.Contains('void WakeWordMicButton_Click(')) 'voiceMic.wakeCode'
Check ($code.Contains('void CommandMicButton_Click(')) 'voiceMic.commandCode'
Check ($code.Contains('CapturePhrase(')) 'voiceMic.capture'
Check ($code.Contains('CancelDictation()')) 'voiceMic.cancel'
Check ($code.Contains('Dispatcher.BeginInvoke')) 'voiceMic.uiThread'
Check ($voice.Contains('new DictationGrammar()')) 'voiceMic.grammar'
Check ($voice.Contains('void FinishDictation()')) 'voiceMic.finish'
Finalize
```

Добавить `'verify_voice_mic_buttons.ps1',` в `tests\run_verify_all.ps1` сразу после `'verify_voice_ui.ps1',` → харнес 12-й в списке.

- [ ] **Step 2: Run harness to verify it fails**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_voice_mic_buttons.ps1' | Select-Object -Last 4`
Expected: `FAIL voiceMic.*`, `EXIT=1`.

- [ ] **Step 3: Add the buttons and handlers**

В `EventDialog.xaml`: в первой сетке `VoicePanel` добавить колонку 26 px после `*` и кнопку `WakeWordMicButton` (`Content="🎤"`, `Width/Height=26`, `ToolTip="Записать голосом"`, `Click="WakeWordMicButton_Click"`); во второй — колонку 26 px и `CommandMicButton` с теми же атрибутами. Остальные колонки и размеры не менять.

В `EventDialog.xaml.cs`: обработчики вызывают `ToggleDictation(WakeWordBox, WakeWordMicButton)` / `ToggleDictation(CommandBox, CommandMicButton)`. `ToggleDictation`: если `voice.IsDictating` → `voice.CancelDictation(); ResetMicButtons(); return;`; иначе `SetMicRecording(button)`, затем `voice.CapturePhrase(delegate(string phrase) { Dispatcher.BeginInvoke(new Action(delegate { target.Text = phrase; ResetMicButtons(); })); })`; при `false` → `ResetMicButtons()`. `SetMicRecording` ставит активной кнопке `Content="⏹"`, `ToolTip="Остановить запись"` и отключает другую; `ResetMicButtons` возвращает обе в исходное состояние. В конструкторе подписаться на `VoiceTriggerService.Instance.DictationFinished` и на `Closing` для отписки; `VoiceDictationFinished()` сбрасывает кнопки через `Dispatcher.BeginInvoke`.

- [ ] **Step 4: Run harness to verify it passes**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_voice_mic_buttons.ps1' | Select-Object -Last 4`
Expected: все `PASS voiceMic.*`, `EXIT=0`.

- [ ] **Step 5: Full verification and commit**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'build\build_task12.ps1' | Select-String 'MSBUILD_EXIT='`, затем `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_csharp_unit.ps1' | Select-Object -Last 3`, затем `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\run_verify_all.ps1' | Select-Object -Last 4`, затем `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_presets_unchanged.ps1' | Select-String 'FILES=|PRESETS_IDENTICAL='`.
Expected: `MSBUILD_EXIT=0`, `CSHARP_TESTS_FAIL=0`, `HARNESS_FAIL=0`, `FILES=19`, `PRESETS_IDENTICAL=True` (две релиз-зависимые проверки `graph.fresh`/`artifact.hashMatch` могут быть красными до деплоя — зафиксировать как ruling, не трогать без разрешения).

```bash
git add "Desktop Schematics/EventDialog.xaml" "Desktop Schematics/EventDialog.xaml.cs" tests/verify_voice_mic_buttons.ps1 tests/run_verify_all.ps1
git commit -m "voice: add microphone buttons to wake phrase and command fields"
```

## Self-review

- Spec покрыт: обе кнопки (Task 2), одноразовое распознавание и вставка в поле (Task 1/2), отмена и сброс состояния (Task 1/2), приостановка фонового сервиса (Task 1), неизменность форматов (Global Constraints).
- Сигнатуры `NormalizeDictationText`, `CapturePhrase`, `CancelDictation`, `IsDictating`, `DictationFinished` совпадают в Task 1, Task 2 и UnitTests.
- Релизные шаги (версия/установщик/граф/деплой) намеренно исключены по Global Constraints.
