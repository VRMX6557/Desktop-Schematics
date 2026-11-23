# [Preset Wording Cleanup] Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Убрать слово «Пресет» из 18 видимых мест и вычистить мёртвые записи `Loc.En`, не трогая данные и служебные имена.

**Architecture:** Текстовые константы (+ хардкод XAML) заменяются точечно; валидационные ветки удаляются; новые формулировки получают английские ключи в `Settings.cs`. Проверка — два новых PowerShell-харнеса на точные строки, подключённых к общему агрегатору.

**Tech Stack:** WPF / C# 5 / .NET Framework 4.8, классический MSBuild, PowerShell 5.1 harnesses (ASCII + `U()`).

**Spec:** `docs/superpowers/specs/2026-11-23-preset-wording-cleanup.md`

## Global Constraints
- Ответы и UI — только на русском; файлы и логи — на русском.
- Не трогать `presets\`, `app.*.json`, `presets.settings.json`, формат данных, `FromPreset`/`PresetOf`/`EventRecord.Preset`, `presets\`, namespace `MonitorPresets`, `MonitorPresetsApp`, комментарии.
- C# 5, AnyCPU, `Prefer32Bit=false`; `.ps1` — только ASCII, без `Format-Table`, русские строки через `U()`.
- Успех харнесов: `HARNESS_FAIL=0`, `FILES=13`, `PRESETS_IDENTICAL=True`, все `*_FAIL=0`. Успех сборки: `MSBUILD_EXIT=0`.
- GUI-проверку не начинать без отдельного разрешения; кнопку «Применить» не нажимать.

## Review Focus
- Случаи, когда пользователь видит «Из пресета» в списке событий/горячих клавиш → должно быть «Значки», а не пустая строка.
- Валидация с тремя пустыми полями → должна говорить «Выберите схему, значки или окна».
- Удаление проверок «Пресет не найден» / «Сначала выберите пресет» не должно сломать проверку «Раскладка значков не найдена».
- Английский режим: новые русские ключи должны иметь переводы в `Loc.En`.
- `Loc.Msg`: удаляемый ключ не должен быть подстрокой живой composing-строки.

---

### Task 1: Харнесы на формулировки (RED)

**Files:**
- Create: `tests/verify_preset_wording.ps1`
- Create: `tests/verify_preset_wording_cleanup.ps1`
- Modify: `tests/run_verify_all.ps1` (список `$harnesses`)

**Interfaces:**
- Consumes: точные строки из спеки.
- Produces: `PRESET_WORDING_FAIL=0`, `PRESET_WORDING_CLEANUP_FAIL=0`.

- [ ] **Step 1: Написать `verify_preset_wording.ps1` (ASCII, `U()`)**

Проверки `Contains` по файлам:
  - `Events.cs`: есть `Loc.T("<Выберите схему, значки или окна>")`; нет `Loc.T("<Выберите пресет, значки или окна>")`, нет `<Пресет не найден>`, нет `<Сначала выберите пресет>`, нет `<Из пресета>`.
  - `Hotkeys.cs`: те же 4 проверки.
  - `EventDialog.xaml.cs` и `HotkeyDialog.xaml.cs`: нет `<Из пресета>`, есть `Loc.T("<Значки>")`.
  - `EventDialog.xaml`: есть `<При выбранном событии будет применена раскладка значков.>`, нет `<применён пресет и/или значки>`.
  - `ShotViewer.cs`: есть `<Для этой схемы нет данных о мониторах (.cfg)>` и `<Выбрать снимок раскладки значков или окон для сравнения>`, нет старых вариантов.
  - `MainWindow.xaml`: есть `<Применить схему из редактора к мониторам>` и `<Сохранить схему, не меняя расположение мониторов>`, нет `<в пресет>`.
  - `MainWindow.Scheme.cs`: нет `<Пресет НЕ будет изменён>`, `<Пресет не изменён.>`, `<пресет не изменён.>`; есть `<Схема применена (проверено).>`.

- [ ] **Step 2: Написать `verify_preset_wording_cleanup.ps1` (ASCII, `U()`)**

Проверки:
  - Для каждого нового ключа из `Settings.cs` есть запись `Loc.En`: `<Для этой схемы нет данных о мониторах (.cfg)>`, `<Выбрать снимок раскладки значков или окон для сравнения>`, `<Схема применена и проверена по текущему состоянию мониторов.>`, `<Схема применена (проверено).>`.
  - Удалённые ключи (`<Из пресета>`, `<Пресет не найден>`, `<Сначала выберите пресет>`, `<Для этого пресета нет данных о мониторах (.cfg)>`, `<Выбрать снимок пресета, раскладки значков или окон для сравнения>`, `<Схема применена (проверено); пресет не изменён.>`, `<При выбранном событии будет применён пресет и/или значки.>`, `<Применить схему из редактора к мониторам, не сохраняя её в пресет>`, `<Сохранить схему в текущий пресет, не меняя расположение мониторов>`) отсутствуют в `Settings.cs`.
  - Дополнительный список мёртвых ключей из рабочего процесса «Пресеты» формируется в Task 3; харнес должен проверять его через массив `$deadKeys`.

- [ ] **Step 3: Зарегистрировать оба харнеса в `run_verify_all.ps1` и запустить**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_preset_wording.ps1'` и cleanup-харнес.
Expected: оба FAIL (RED) — строки ещё старые.

- [ ] **Step 4: Commit**

`git add tests/verify_preset_wording.ps1 tests/verify_preset_wording_cleanup.ps1 tests/run_verify_all.ps1 && git commit -m "test: add preset wording harnesses"`

### Task 2: Правки live-текста

**Files:**
- Modify: `Desktop Schematics/Events.cs:73-80,324-335`
- Modify: `Desktop Schematics/Hotkeys.cs:50-56,264-275`
- Modify: `Desktop Schematics/EventDialog.xaml.cs:44`
- Modify: `Desktop Schematics/HotkeyDialog.xaml.cs:106`
- Modify: `Desktop Schematics/EventDialog.xaml:40`
- Modify: `Desktop Schematics/ShotViewer.cs:196,235`
- Modify: `Desktop Schematics/MainWindow.xaml:342,345`
- Modify: `Desktop Schematics/MainWindow.Scheme.cs:1206-1208,1277-1278`
- Modify: `Desktop Schematics/Settings.cs` (новые ключи перевода)

**Interfaces:**
- Consumes: проверки Task 1.
- Produces: `PRESET_WORDING_FAIL=0`.

- [ ] **Step 1: Заменить подпись варианта значков**

В четырёх точках `Loc.T("<Из пресета>")` → `Loc.T("<Значки>")`; строку `EventStore.FromPreset`/`HotkeyStore.FromPreset` как tag оставить.

- [ ] **Step 2: Починить валидацию**

В `Events.cs` и `Hotkeys.cs`: `<Выберите пресет, значки или окна>` → `<Выберите схему, значки или окна>`; ветки `<Пресет не найден>` и `<Сначала выберите пресет>` удалить целиком; соседние проверки значков/окон оставить.

- [ ] **Step 3: XAML, ShotViewer, MainWindow, Scheme**

Применить замены из спеки (п. 3–6). В MessageBox убрать второе предложение и `\\n`, оставив первый вопрос. В статусе/журнале оставить только часть до точки.

- [ ] **Step 4: Английские ключи**

Добавить в `Loc.En` переводы для `<Для этой схемы нет данных о мониторах (.cfg)>`, `<Выбрать снимок раскладки значков или окон для сравнения>`, `<Схема применена и проверена по текущему состоянию мониторов.>`, `<Схема применена (проверено).>`; ключ `<Выберите схему, значки или окна>` и `<Значки>` уже есть.

- [ ] **Step 5: Прогнать `verify_preset_wording.ps1`**

Expected: `PRESET_WORDING_FAIL=0`. Cleanup-харнес ещё красный — нормально.

- [ ] **Step 6: Commit**

`git commit -m "fix: remove preset wording from UI"`

### Task 3: Чистка мёртвых записей

**Files:**
- Modify: `Desktop Schematics/Settings.cs` (удаление ключей `Loc.En`)
- Modify: `Desktop Schematics/ImportDialog.cs`
- Modify: `Desktop Schematics/RenameDialog.cs:35-38`
- Modify: `tests/verify_preset_wording_cleanup.ps1` (дополнить `$deadKeys`)

**Interfaces:**
- Consumes: `PRESET_WORDING_FAIL=0`.
- Produces: `PRESET_WORDING_CLEANUP_FAIL=0`.

- [ ] **Step 1: Сформировать список всех мёртвых ключей**

Скриптом `uv run python` извлечь все ключи `Loc.En`, содержащие `пресет`, и оставить только те, для которых нет ни точного `Loc.T("ключ")`, ни вхождения ключа composing-строку `Loc.Msg`. Итог записать в `$deadKeys` харнеса. Перед удалением запустить cleanup-харнес и убедиться, что он красный.

- [ ] **Step 2: Удалить ключи и строки**

Удалить отобранные записи из `Settings.cs`, строку в `ImportDialog.cs`, заменить 4 дефолта `RenameDialog.cs` на нейтральные. Комментарии не трогать.

- [ ] **Step 3: Прогнать cleanup-харнес**

Expected: `PRESET_WORDING_CLEANUP_FAIL=0`.

- [ ] **Step 4: Полный прогон и сборка**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\run_verify_all.ps1'` → `HARNESS_FAIL=0`, `FILES=13`, `PRESETS_IDENTICAL=True`.
Run: `MSBuild.exe "Desktop Schematics\MonitorPresets.csproj" /p:FrameworkPathOverride="<папка>\refs" /p:TargetFrameworkVersion=v4.8` → `MSBUILD_EXIT=0`.

- [ ] **Step 5: Релиз по правилам проекта**

Версия `0.0.12.9b` → `.iss`, README, spec `2026-11-21-data-policy-and-release.md`, ожидания `verify_app_version.ps1` / `verify_installer.ps1`; собрать exe и `DS_0.0.12.9b_setup.exe`; `build\deploy_restart.ps1` (`hash match: True`); Граф; git-коммит без пользовательских данных.

- [ ] **Step 6: Commit**

`git commit -m "chore: release 0.0.12.9b"`
