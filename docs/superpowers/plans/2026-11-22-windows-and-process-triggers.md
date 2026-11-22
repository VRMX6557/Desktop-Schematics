# Окна и событие «Процесс» Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** добавить выбор раскладки окон в карточки событий и горячих клавиш и новый тип события «Процесс» с режимами Открытие/Закрытие.

**Architecture:** расширяем существующие модели `EventBinding`/`HotkeyBinding` необязательным полем `windows`, добавляем детектор `ProcessTrigger` и прокидываем имя раскладки через общий путь `ApplyBinding` → `ApplyPresetInBackground`. Диалоги получают третье поле в той же строке; планировщик событий не меняется.

**Tech Stack:** WPF / C# 5 / .NET Framework 4.8, классический MSBuild, PowerShell-харнессы.

**Spec:** `docs/superpowers/specs/2026-11-22-windows-and-process-triggers-design.md`

## Global Constraints
- C# 5 только; AnyCPU, `Prefer32Bit=false`; `.ps1` — ASCII, русские строки через `U()`.
- Харнессы: `tests\run_verify_all.ps1`; успех = `HARNESS_FAIL=0`, `FILES=13`, `PRESETS_IDENTICAL=True`, все `*_FAIL=0`.
- Сборка: MSBuild + `/p:FrameworkPathOverride=<refs> /p:TargetFrameworkVersion=v4.8`; успех = `MSBUILD_EXIT=0`.
- Деплой только после зелёных харнессов и сборки; после крупных изменений — версия, exe, установщик, Граф, один коммит.
- Не трогать `presets\`, `app.settings.json`, `app.events.json`, `presets.settings.json`.

## Review Focus
- Старый JSON без поля `windows` должен загружаться как `"-"` и не ломать карточки → тест в Task 1.
- Режим `close` не должен стрелять при старте, если процесс уже закрыт → тест в Task 2.
- Новая раскладка окон должна применяться и для события, и для горячей клавиши → тест в Task 4.
- «Из пресета» без пресета и несуществующая раскладка должны блокироваться → тест в Task 1.
- Три поля диалога должны быть равной ширины, «Окна» справа от «Значки» → тест в Task 3.

---

### Task 1: Модель и валидация

**Files:**
- Modify: `Desktop Schematics\Events.cs` (EventBinding, EventStore)
- Modify: `Desktop Schematics\Hotkeys.cs` (HotkeyBinding, HotkeyStore)
- Modify: `Desktop Schematics\Settings.cs` (Loc/En)
- Test: `tests\verify_window_binding_model.ps1`

**Interfaces:**
- Produces: `EventBinding.windows`, `HotkeyBinding.windows`, `EventStore.WindowOf(b)`, `HotkeyStore.WindowOf(b)`, `Validate(..., windowNames)`.

- [ ] **Step 1: RED-харнесс**

Создать `tests\verify_window_binding_model.ps1` (ASCII, `U()`): проверить, что `Events.cs` содержит `public string windows`, `EventStore.Types` содержит 6 идентификаторов включая `"process"`, `Hotkeys.cs` содержит `public string windows`, `Validate` tiene параметр `windowNames`, а `Description` использует `NameMarks.WindowName`. Зарегистрировать в `tests\run_verify_all.ps1`. Запустить — ожидать FAIL.

- [ ] **Step 2: реализовать модель**

Добавить поля и значения по умолчанию (`"-"`), `WindowOf`, четвёртый параметр `Validate` с проверкой имени, сообщение «Выберите пресет, значки или окна» и его английский перевод, метку `◧` в `Description`. Старые трёхаргументные `Validate` оставить delegating.

- [ ] **Step 3: GREEN**

Запустить новый харнесс и `tests\verify_events_model.ps1`; ожидать PASS.

- [ ] **Step 4: обновить харнессы жёсткого списка типов**

В `verify_events_model.ps1`, `verify_no_old_triggers.ps1`, `verify_triggers_dispatch.ps1`, `verify_new_triggers_model.ps1` добавить `"process"` в ожидаемые списки/массивы; запустить их — ожидать PASS.

### Task 2: Детектор «Процесс»

**Files:**
- Create: `Desktop Schematics\EventTriggers.Process.cs`
- Modify: `Desktop Schematics\EventTriggers.cs`
- Modify: `Desktop Schematics\MonitorPresets.csproj`
- Test: `tests\verify_trigger_process.ps1`

**Interfaces:**
- Produces: `ProcessTrigger.IsTrue(EventBinding)`, `ProcessTrigger.ParseParam(string, out string, out string)` с режимами `open`/`close`.

- [ ] **Step 1: RED-харнесс** — проверить наличие класса, `ParseParam`, режимов и negation для `close`; FAIL.
- [ ] **Step 2: реализовать детектор по образцу `ForegroundTrigger`, с `mode = "open"` по умолчанию и `return !running` для close; добавить `case "process"` в диспетчер и `<Compile Include>` в csproj; PASS.
- [ ] **Step 3: проверить, что существующий `EventManager` меняет состояние с false на true при закрытии процесса (логика уже есть); PASS.

### Task 3: Диалоги

**Files:**
- Modify: `Desktop Schematics\EventDialog.xaml`, `EventDialog.xaml.cs`
- Modify: `Desktop Schematics\HotkeyDialog.xaml`, `HotkeyDialog.xaml.cs`
- Test: `tests\verify_window_dialogs.ps1`

- [ ] **Step 1: RED-харнесс** — проверить третий `ComboBox x:Name="WindowCombo"`, подпись «Окна», `WindowLayoutStore.List()`, симметричные колонки и отсутствие «Пресет/Значки» только в двух колонках; FAIL.
- [ ] **Step 2: XAML** — ширина окна 600, три равные `ColumnDefinition Width="*"`, метки в строке 10, комбобоксы в строке 11 (`PresetCombo` col 0, `IconCombo` col 1, `WindowCombo` col 2), одинаковые отступы. В EventDialog добавить `ProcessPanel` в свободную строку 8 с `ProcessCombo`/`ProcessModeCombo`.
- [ ] **Step 3: code-behind** — заполнить `WindowCombo` из `WindowLayoutStore.List()`, подписи «Открытие/Закрытие» с тегами open/close, восстановление и сборка параметра `process`, передача `windowNames` в `Validate`; PASS.
- [ ] **Step 4: обновить `verify_new_triggers_ui.ps1`** под новую раскладку комбобоксов; PASS.

### Task 4: Применение раскладки окон

**Files:**
- Modify: `Desktop Schematics\App.xaml.cs`
- Test: `tests\verify_window_apply.ps1`

- [ ] **Step 1: RED-харнесс** — проверить сигнатуру `ApplyBinding(string preset, string icons, string windows, ...)`, вызов `WindowLayoutStore.Load` и `Restore` внутри `ApplyPresetInBackground`, передачу `WindowOf(b)` в обоих колбэках; FAIL.
- [ ] **Step 2: реализовать** — новая перегрузка `ApplyPresetInBackground` с `windowLayout`; разрешить применение, когда заданы только окна; добавить проверку существования имени; PASS.
- [ ] **Step 3: прогнать `tests\run_verify_all.ps1`** — ожидать `HARNESS_FAIL=0`.

### Task 5: Релиз

- [ ] Version 0.0.8 beta: `build\version.txt`, `build\set_version.ps1`, `.iss`, README, `CHANGELOG.md`, spec data-policy, `verify_app_version.ps1`, `verify_installer.ps1`, HANDOFF.
- [ ] Сборка, деплой (`hash match: True`), установщик, пересборка Графа, пересчёт `graph_source_hash.txt`, один коммит.
- [ ] Повторить список неисправленного из предыдущего аудита.
