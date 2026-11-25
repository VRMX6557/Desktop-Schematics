# Умное расписание Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** добавить в события типа «Расписание» три режима повтора (каждый день / выбранные дни недели / один раз в дату) без изменения формата `param`.

**Architecture:** в `EventBinding` добавляются необязательные поля `scheduleMode`, `scheduleDays`, `scheduleDate`; `ScheduleTrigger` после проверки `HH:MM` ограничивает срабатывание днём недели или датой; `EventDialog` показывает одну строку «Повтор» сразу после ввода времени; старые правила без новых полей работают как раньше. GUI-приложение без `AttachConsole`, поэтому CLI не добавляется.

**Tech Stack:** WPF / C# 5 / .NET Framework 4.8, классический MSBuild, JavaScriptSerializer, PowerShell-харнесы.

**Spec:** `docs/superpowers/specs/2026-11-25-smart-schedule-design.md`, макет `docs/prototypes/smart_schedule_mockup.png`.

## Global Constraints

- Язык интерфейса и ответов — только русский; русские строки в `.ps1` — через `U()`; `.ps1` только ASCII, без `Format-Table`.
- C# 5: никаких `nameof`, интерполяции строк, expression-bodied members; копия имени в замыкания (`string picked = n;`).
- `userdata\`, `app.*.json`, `events\`, `hotkeys\` — только через `Tools.*`; эталон `tests\presets_before_icon.txt` не трогать.
- Не нажимать «Применить», не перестраивать мониторы.
- Харнесы — `tests\verify_*.ps1`; агрегатор `tests\run_verify_all.ps1` ожидает `TOTAL=93` — новые харнесы НЕ создавать, RED-проверки добавлять в существующие файлы.
- Успех сборки = `MSBUILD_EXIT=0`; допустимы MSB3644/MSB3270/MSB3247/CS0219/CS0197/CS0414/CS0169.
- Публикация CLOSED: только приватный репозиторий; `publish_public.ps1`, `gh release`, публичный remote — запрещены.

## Review Focus

- Старое правило без новых полей: должно срабатывать каждый день — RED-тест дефолтов в `verify_new_triggers_model.ps1`.
- `weekly` с днями `1,3,5` в понедельник/среду/пятницу: срабатывает; во вторник — нет — RED-тест `ScheduleTrigger.IsTrue` там же.
- `once` с прошедшей датой: не срабатывает; с сегодняшней — срабатывает в заданное время — RED-тест там же.
- Пустой список дней при `weekly`: валидация отклоняет; некорректная дата: валидация отклоняет — RED-тест там же.
- Новая строка «Повтор» не ломает порядок существующих полей диалога и карточки события — RED-тесты `verify_new_triggers_ui.ps1` и `verify_event_card_condition.ps1`.

---

### Task 1: RED-харнесы расписания

**Files:**
- Modify: `tests/verify_new_triggers_model.ps1`
- Modify: `tests/verify_new_triggers_ui.ps1`
- Modify: `tests/verify_event_card_condition.ps1`
- Modify: `tests/verify_events_manager.ps1`

**Interfaces:**
- Consumes: существующие функции харнесов `U()`, `Src()`, `Check()`, `ReadText()`.
- Produces: имена проверок `schedule.mode.*`, `schedule.trigger.*`, `schedule.validate.*`, `schedule.ui.*`, `schedule.card.*`, `schedule.history.*`.

- [ ] **Step 1: добавить RED-проверки модели и триггера** в `verify_new_triggers_model.ps1`: поля `scheduleMode/scheduleDays/scheduleDate` и дефолт `daily`; `ScheduleTrigger` содержит проверки дней и даты; `Validate` проверяет дни/дату ПОСЛЕ существующего блока времени; точные строки существующей проверки времени не изменять.
- [ ] **Step 2: добавить RED-проверки UI** в `verify_new_triggers_ui.ps1`: `RepeatCombo`, `WeekdaysPanel`, `Day1Check…Day7Check`, `OnceDatePicker` в `SchedulePanel` до `TimeList`; локализация подписей в `Settings.cs`.
- [ ] **Step 3: добавить RED-проверки карточки и истории** в `verify_event_card_condition.ps1` и `verify_events_manager.ps1`: читаемая деталь повтора после точной строки `if (!string.IsNullOrEmpty(param)) parts.Add(ConditionText(type, param));`; `EventRecord.Param` включает деталь.
- [ ] **Step 4: прогнать RED** — `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_new_triggers_model.ps1'` и остальные три; ожидать `FAIL` по новым проверкам.
- [ ] **Step 5: commit** — `git add tests/verify_new_triggers_model.ps1 tests/verify_new_triggers_ui.ps1 tests/verify_event_card_condition.ps1 tests/verify_events_manager.ps1`; коммит «Test: smart schedule harnesses (RED).»

### Task 2: GREEN — модель, триггер, валидация, описание

**Files:**
- Modify: `Desktop Schematics/Events.cs:15–83`, `:310–398`
- Modify: `Desktop Schematics/EventTriggers.Schedule.cs:10–28`

**Interfaces:**
- Consumes: `EventBinding`, `EventStore.Validate`, `ScheduleTrigger.IsTrue(EventBinding b)`.
- Produces: стабильные имена и значения полей `scheduleMode` (`daily`/`weekly`/`once`), `scheduleDays` (`1..7` через запятую, 1=Пн), `scheduleDate` (`yyyy-MM-dd`).

- [ ] **Step 1: добавить поля и дефолты в `EventBinding`** — три свойства с типами `string`, конструктор задаёт `scheduleMode = "daily"`, `scheduleDays = ""`, `scheduleDate = ""`.
- [ ] **Step 2: расширить `ScheduleTrigger.IsTrue`** — после существующей проверки `HH:MM` для `weekly` сверять `(int)DateTime.Now.DayOfWeek` с набором из `scheduleDays` (1=Пн), для `once` сверять `DateTime.Now.ToString("yyyy-MM-dd")` с `scheduleDate`; `daily`/пусто не ограничивают.
- [ ] **Step 3: расширить `EventStore.Validate`** — после существующего блока времени проверить непустые дни для `weekly` и корректную дату `yyyy-MM-dd` для `once`, сообщения через `Loc.T`.
- [ ] **Step 4: расширить `EventBinding.Description`** — отдельной строкой после точной строки с `ConditionText` добавить «повтор: Пн, Ср» либо «один раз: 01.12.2026»; порядок param < delay < preset < icon сохранить.
- [ ] **Step 5: зелёные проверки модели** — прогнать `verify_new_triggers_model.ps1` и `verify_event_card_condition.ps1`; ожидать `FAIL=0`.
- [ ] **Step 6: commit** — коммит «Feat: smart schedule model and trigger (GREEN).»

### Task 3: GREEN — диалог, локализация, история

**Files:**
- Modify: `Desktop Schematics/EventDialog.xaml:44–55`
- Modify: `Desktop Schematics/EventDialog.xaml.cs:152–158, 270–303, 511–544`
- Modify: `Desktop Schematics/Settings.cs`
- Modify: `Desktop Schematics/App.xaml.cs` (только запись детали в `EventRecord.Param`)

**Interfaces:**
- Consumes: поля из Task 2.
- Produces: контролы `RepeatCombo`, `WeekdaysPanel`, `Day1Check…Day7Check`, `OnceDatePicker`; методы восстановления/сборки в `EventDialog.xaml.cs`.

- [ ] **Step 1: добавить controls в `SchedulePanel`** — одну строку сразу после ввода времени и до `TimeList`: `Повтор: [RepeatCombo] · [WeekdaysPanel|OnceDatePicker]`, скрытие неактивного через `Visibility`.
- [ ] **Step 2: восстановление и сборка в `EventDialog.xaml.cs`** — в конструкторе читать новые поля, в `BuildBinding()` писать их; `BuildParam()` оставить без изменений.
- [ ] **Step 3: локализация** — новые ключи в `Settings.cs` (`Повтор`, `Каждый день`, `Выбрать дни`, `Один раз`, дни недели, сообщения валидации).
- [ ] **Step 4: история** — в колбэке `EventManager.Init` добавлять деталь повтора к `EventRecord.Param`, не ломая подавление дубликатов.
- [ ] **Step 5: зелёные проверки UI/истории** — `verify_new_triggers_ui.ps1`, `verify_events_manager.ps1`, `verify_localization.ps1`; ожидать `FAIL=0`.
- [ ] **Step 6: commit** — коммит «Feat: smart schedule dialog and history (GREEN).»

### Task 4: Релиз 0.0.15b и проверки

**Files:**
- Modify: `build/version.txt`, `installer/DesktopSchematics.iss`, `README_DesktopSchematics.txt`, `docs/superpowers/specs/2026-11-21-data-policy-and-release.md`, `tests/verify_app_version.ps1`, `tests/verify_installer.ps1`, `tests/verify_independent_types_compat.ps1`, `docs/superpowers/ROADMAP.md`

**Interfaces:**
- Consumes: зелёные харнесы Tasks 1–3.
- Produces: `DS_0.0.15b_setup.exe`, тег `v0.0.15b`.

- [ ] **Step 1: версия** — `VERSION=0.0.15`, `SUFFIX=b`, `DATE=25.11.2026`, `ASSEMBLY=0.0.15`; `build\set_version.ps1`; заменить `0.0.14.9` → `0.0.15` во всех перечисленных файлах.
- [ ] **Step 2: сборка и проверки** — `build\build_task12.ps1`, затем `tests\run_verify_all.ps1`; ожидать `MSBUILD_EXIT=0`, `HARNESS_FAIL=2` (только принятые расхождения пользовательских данных), `TOTAL=93`.
- [ ] **Step 3: деплой и установщик** — `build\deploy_restart.ps1` (`hash match: True`), `build\build_installer.ps1` (`SETUP_EXIT=0`).
- [ ] **Step 4: граф и коммит** — пересобрать граф uv-инструментом, записать штамм последним, выборочный коммит (без пользовательских данных), annotated-тег `v0.0.15b`.
- [ ] **Step 5: GUI-проверка** — после всей работы, по уже данному разрешению: открыть «Создать» → «Событие» → тип «По расписанию», проверить строку «Повтор» и появление дней/даты; ничего не сохранять и не применять; честно сообщить, что удалось увидеть.
