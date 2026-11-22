# Голосовые команды Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans (inline, зафиксировано в AGENTS.md) для реализации task-by-task. Steps используют checkbox (`- [ ]`).

**Goal:** Добавить 7-й тип события «Голосовая команда» с wake-word и режимом непрерывного прослушивания, выбором микрофона и разрешением записи.

**Architecture:** `EventBinding` расширяется полями `voiceMode`/`wakeWord`; фраза команды хранится в `param`. `VoiceTriggerService` использует `Microsoft.Speech.Recognition` (Speech Platform 11, ru-RU доступен через `SR_MS_ru-RU_TELE_11.0`) с двумя грамматиками (wake → command) или одной грамматикой команд в continuous-режиме. Успешное распознавание вызывает `EventManager.NotifyVoice(phrase)`, ведущий в существующий `ApplyBinding(...)`. Глобальные настройки хранятся в `app.voice.json`.

**Tech Stack:** WPF / C# 5 / .NET Framework 4.8, `Microsoft.Speech` (Speech Platform 11, `Microsoft.Speech.dll` из GAC), winmm (`waveInGetNumDevs`, `waveInGetDevCaps`), PowerShell-харнесы, JavaScriptSerializer.

**Spec:** `docs/superpowers/specs/2026-11-22-voice-commands-design.md`

## Global Constraints

- C# 5, классический `MonitorPresets.csproj`, `Prefer32Bit=false`; никакого C# 6+.
- `.ps1` — только ASCII; русские строки через `U()`; без `Format-Table` и `Remove-Item -Recurse`.
- `app.voice.json` — пользовательские данные: только через `Tools.*`, в `.gitignore`, в DATA-политике и бэкапе, не коммитить.
- Версия после реализации — **0.0.9b** (крупное изменение, третий компонент).
- Релизный цикл: MSBuild → deploy → installer → HANDOFF-хэши → штамп Графа → `run_verify_all.ps1` → один коммит.
- GUI-проверка только по отдельному разрешению пользователя.

## Review Focus

- Отсутствие ru-RU пакета распознавания: сервис отключается с понятным статусом, без падения — Task 2.
- `allowRecording = false`: микрофон не открывается, список устройств неактивен — Task 3.
- Wake-режим: фраза без wake-word не должна запускать команду — Task 2.
- Continuous-режим: срабатывает только точная фраза команды, без wake-word — Task 2.
- Повторный вход во время применения (`applying`): `NotifyVoice` не должен рекурсивно запускать применение — Task 4.

---

### Task 1: Модель, данные и тип события

**Files:**
- Create: `Desktop Schematics\Voice.cs`
- Modify: `Desktop Schematics\Events.cs`
- Test: `tests\verify_voice_model.ps1`, `tests\UnitTests\Program.cs`

**Interfaces:**
- Consumes: `Tools.Root`, `Tools.WriteTextAtomic(string,string,Encoding)`, `EventStore.Types`, `EventStore.Validate`.
- Produces: `VoiceSettings` (`bool allowRecording = true`, `int deviceIndex = -1`, `string language`, `int timeoutMs = 5000`), `VoiceStore.Load()` / `VoiceStore.Save(VoiceSettings)`, `EventBinding.voiceMode` (`"wake"|"continuous"`), `EventBinding.wakeWord`, 7-й тип `"voice"`.

- [ ] **Step 1: Write the failing harness**

`tests\verify_voice_model.ps1` проверяет: наличие `VoiceStore.Load/Save`, путь `app.voice.json`, поля `allowRecording/deviceIndex/language/timeoutMs`, `voiceMode` и `wakeWord` в `EventBinding`, `"voice"` в `Types`, `case "voice"` в `TypeName` и `Validate`, сообщения валидации для пустой команды и пустого wake-word.

- [ ] **Step 2: Run it to verify it fails**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_voice_model.ps1'`
Expected: FAIL по всем новым проверкам.

- [ ] **Step 3: Implement model**

Создать `Voice.cs`: `VoiceSettings`, `VoiceStore` (JavaScriptSerializer + `Tools.WriteTextAtomic`, UTF-8 без BOM). В `Events.cs` добавить поля, 7-й тип, `TypeName`, валидацию.

- [ ] **Step 4: Update hardcoded type lists**

В `verify_events_model.ps1`, `verify_no_old_triggers.ps1`, `verify_new_triggers_model.ps1`, `verify_triggers_dispatch.ps1` заменить 6 на 7 и добавить `voice`.

- [ ] **Step 5: Run harnesses to verify they pass**

Run: `tests\verify_voice_model.ps1` и четыре обновлённых харнесса. Expected: PASS / `*_FAIL=0`.

---

### Task 2: Служба распознавания и подключение к EventManager

**Files:**
- Create: `Desktop Schematics\Services.Voice.cs`
- Modify: `Desktop Schematics\Events.cs`, `Desktop Schematics\MonitorPresets.csproj`
- Test: `tests\verify_voice_service.ps1`

**Interfaces:**
- Consumes: `VoiceSettings`, `EventBinding.voiceMode/wakeWord/param`, `EventManager.Fire`.
- Produces: `VoiceTriggerService.Instance`, `Start()`, `Stop()`, `ApplySettings(VoiceSettings,IEnumerable<EventBinding>)`, `List<string> ListInputDevices()`, `bool IsListening`, `event Action<string> CommandRecognized`, `EventManager.NotifyVoice(string phrase)`.

- [ ] **Step 1: Write the failing harness**

`tests\verify_voice_service.ps1` проверяет: `Microsoft.Speech` reference в csproj, `SpeechRecognitionEngine`, `SetInputToDefaultAudioDevice`, `SetInputToAudioStream`, `RequestRecognizerUpdate`, `GrammarBuilder`, `Choices`, `Confidence`, таймаут, `ListInputDevices` через `waveInGetNumDevs`/`waveInGetDevCaps`, `NotifyVoice` в `EventManager`.

- [ ] **Step 2: Run it to verify it fails**

Expected: FAIL.

- [ ] **Step 3: Implement `VoiceTriggerService`**

Две грамматики; в `wake` сначала wake-word, затем команда; в `continuous` сразу команда. Проверка `InstalledRecognizers()` для ru-RU/en-US; при отсутствии нужного — `Stop()` + статус. `CommandRecognized` → `EventManager.NotifyVoice`.

- [ ] **Step 4: Implement `EventManager.NotifyVoice`**

Находит включённое правило `type=="voice"` с совпадающей фразой в `param` и вызывает существующий `Fire(b)`; если `applying` — пропустить с записью в лог.

- [ ] **Step 5: Run harness to verify it passes**

Expected: PASS.

---

### Task 3: UI — тип события и настройки микрофона

**Files:**
- Modify: `Desktop Schematics\EventDialog.xaml(.cs)`, `Desktop Schematics\MainWindow.xaml`, `Desktop Schematics\MainWindow.Settings.cs`, `Desktop Schematics\Settings.cs`
- Test: `tests\verify_voice_ui.ps1`, обновить `tests\verify_settings_italic.ps1`

**Interfaces:**
- Consumes: `EventStore.Types`, `VoiceTriggerService.ListInputDevices()`, `VoiceStore`.
- Produces: `VoicePanel`, `VoiceModeCombo`, `WakeWordBox`, `CommandBox`; в «Настройки» → группа «Система»: `VoiceDeviceCombo`, `VoiceAllowRecording`.

- [ ] **Step 1: Write the failing harness**

`tests\verify_voice_ui.ps1`: проверяет 7-й пункт «Голосовая команда», `VoicePanel`, два режима в `VoiceModeCombo`, поля wake-word и команды, `VoiceDeviceCombo` с первым пунктом «Устройство по умолчанию», чекбокс `VoiceAllowRecording` по умолчанию включён, блокировку списка устройств при выключенном чекбоксе, размещение в группе «Система».

- [ ] **Step 2: Run it to verify it fails**

Expected: FAIL.

- [ ] **Step 3: Implement EventDialog changes**

При выборе `voice` показывать `VoicePanel`; в `BuildParam` писать команду в `param`; сохранять `voiceMode` и `wakeWord`; валидация через `EventStore.Validate`.

- [ ] **Step 4: Implement Settings changes**

Добавить пары `sel/base` для голоса (разрешение, устройство, язык, таймаут) в отложенное применение; `SetItalic` для новых элементов; первым пунктом списка — «Устройство по умолчанию»; `IsEnabled` списка привязан к чекбоксу; сохранение через `VoiceStore.Save`.

- [ ] **Step 5: Add En-keys and run harnesses**

`Settings.cs`: локализация новых подписей. Expected: `verify_voice_ui.ps1` PASS, `verify_settings_italic.ps1` PASS.

---

### Task 4: Жизненный цикл и интеграция

**Files:**
- Modify: `Desktop Schematics\App.xaml.cs`
- Test: `tests\verify_voice_integration.ps1`

**Interfaces:**
- Consumes: `VoiceTriggerService`, `EventManager.NotifyVoice`, `ApplyPendingSettings`.
- Produces: запуск/остановка сервиса вместе с приложением, подписка на `CommandRecognized`, обновление настроек после «Применить», индикация в трее.

- [ ] **Step 1: Write the failing harness**

Проверяет `VoiceTriggerService.Instance.Start()` при старте, `Stop()` при выходе, подписку/отписку, вызов `ApplySettings` из ApplyPendingSettings, вызов `NotifyVoice` из колбэка.

- [ ] **Step 2: Run it to verify it fails**

Expected: FAIL.

- [ ] **Step 3: Implement lifecycle**

Старт только при `allowRecording == true` и наличии распознавателя; остановка в `OnExit`; обновление грамматик после применения настроек; статус в трее.

- [ ] **Step 4: Run harness**

Expected: PASS.

---

### Task 5: DATA-политика, бэкап, харнесы и релиз 0.0.9b

**Files:**
- Modify: `.gitignore`, `docs/superpowers/specs/2026-11-21-data-policy-and-release.md`, `Services.Backup.cs`, `CHANGELOG.md`, `README_DesktopSchematics.txt`, `build/version.txt`, `tests/verify_*`, `docs/superpowers/HANDOFF.md`
- Test: `tests\run_verify_all.ps1`

**Interfaces:**
- Consumes: все предыдущие задачи.
- Produces: `VERSION=0.0.9`, suffix `b`, installer `DS_0.0.9b_setup.exe`, обновлённый штамп Графа, один коммит.

- [ ] **Step 1: Write/extend harnesses**

`verify_no_user_data_in_git.ps1` — `app.voice.json` в ignore; `verify_backup_package.ps1` — файл в manifest v2; обновить ожидания версии.

- [ ] **Step 2: Update docs and version**

DATA-политика, CHANGELOG, README, version.txt, `set_version.ps1`, `.iss`, spec, HANDOFF.

- [ ] **Step 3: Full release cycle**

MSBuild → deploy → installer → HANDOFF-хэши → штамп Графа → `run_verify_all.ps1` → коммит.

- [ ] **Step 4: GUI check (отдельное разрешение)**

После сборки спросить разрешение и визуально подтвердить: 7-й тип события, поле wake-word/команды, список устройств и чекбокс в группе «Система».

---

## Self-review

- Каждый раздел одобренного design-doc покрыт Task 1–5.
- Сигнатуры (`VoiceStore.Load/Save`, `VoiceTriggerService.*`, `NotifyVoice`) использованы согласованно.
- Review Focus закреплён в Task 2–4 соответствующими харнесами.
- GUI-проверка не запускается без отдельного разрешения (Task 5 step 4).
