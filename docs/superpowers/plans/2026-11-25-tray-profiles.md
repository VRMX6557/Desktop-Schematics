# Профили в меню трея Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Добавить в меню трея подменю «Профили», применяющее профиль с учётом Apply-флагов без открытия окна.

**Architecture:** Статический помощник `App.ApplyProfileFromTray(name)` разрешает категории профиля через `ProfileStore.*Of` и вызывает существующий `App.ApplyBinding`. Подменю строится тем же `MakeLayoutSubmenu`, что и остальные, и вставляется первым в динамическую группу пунктов. Совместимость проверяется логом без модального диалога.

**Tech Stack:** WPF / C# 5 / .NET Framework 4.8, классический MSBuild; проверки — PowerShell-харнесы.

**Spec:** `docs/superpowers/specs/2026-11-25-tray-profiles-design.md`

## Global Constraints

- Ответы и интерфейс — только на русском.
- C# 5, AnyCPU, `Prefer32Bit=false`; без синтаксиса C# 6+.
- Не трогать `userdata\`, `app.settings.json`, `app.events.json`, эталон `tests\presets_before_icon.txt`.
- `.ps1` — только ASCII, без `Format-Table`; русские строки через `U()`.
- GUI-проверка — только после отдельного разрешения пользователя.
- Публикация CLOSED: приватный репозиторий, без `publish_public.ps1` и публичного remote.
- Успех харнесов: `HARNESS_FAIL=0`, все `*_FAIL=0`; успех сборки: `MSBUILD_EXIT=0`.

## Review Focus

- Профиль с выключенными Apply-флагами: применяются только включённые категории — тест `tray.profiles.resolve`.
- Профиль, у которого все категории выключены: отказ с логом, не вызов `ApplyBinding` — тест `tray.profiles.none`.
- Несовместимая раскладка мониторов: пропуск с логом, без модального окна — тест `tray.profiles.compat`.
- Фоновый режим без открытого окна: ни одного обращения к `MainWindow` — тест `tray.profiles.noWindow`.
- Повторное открытие меню: пункты не копятся, пустой список показывает «(нет профилей)» — тесты `tray.dropdown.cleanup` и `tray.profiles.loc`.
- Параллельное применение: шлагбаум внутри `ApplyBinding`, второй захват не делается — тест `tray.profiles.apply`.

---

### Task 1: RED-проверки подменю «Профили»

**Files:**
- Modify: `tests\verify_tray_layouts.ps1`
- Test: `tests\verify_tray_layouts.ps1`

**Interfaces:**
- Consumes: существующий харнес, функции `Check`, `U`, `ReadText`, `MethodBody`.
- Produces: ожидаемые проверки для Task 2.

- [ ] **Step 1: Добавить проверки в конец харнеса до `Write-Output`**

Добавить (`$profiles = U @(0x041F,0x0440,0x043E,0x0444,0x0438,0x043B,0x0438)` and `$emptyProfilesRu = U @(0x28,0x043D,0x0435,0x0442,0x20,0x043F,0x0440,0x043E,0x0444,0x0438,0x043B,0x0435,0x0439,0x29)`):

- `tray.profiles.submenu`: `App.xaml.cs` содержит `MakeLayoutSubmenu(Loc.T("<профили>"), profileNames, ApplyProfileFromTray, Loc.T("<пусто>"))`.
- `tray.profiles.order`: индекс `MakeLayoutSubmenu(Loc.T("<профили>")` меньше индекса `MakeLayoutSubmenu(Loc.T("<схемы>")`.
- `tray.profiles.load`: тело `ApplyProfileFromTray` содержит `ProfileStore.Load()`.
- `tray.profiles.resolve`: тело содержит `ProfileStore.SchemeOf(`, `ProfileStore.IconsOf(`, `ProfileStore.WindowsOf(`.
- `tray.profiles.none`: тело содержит `ProfileStore.None`.
- `tray.profiles.compat`: тело содержит `ProfileCompatibility.Check(` и не содержит `MessageBox.Show`.
- `tray.profiles.apply`: тело содержит `ApplyBinding(scheme, icons, windows` и не содержит `TryBeginApply`.
- `tray.profiles.noWindow`: тело не содержит `new MainWindow()` и `MainWindow.`.
- `tray.profiles.loc`: `Settings.cs` содержит `<профили>` с `(no profiles)` и `<пусто>` с `(no profiles)`; `App.xaml.cs` содержит `Loc.T("<пусто>")`.

- [ ] **Step 2: Запустить харнес и убедиться в RED**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_tray_layouts.ps1'`
Expected: `LAYOUTS_FAIL` больше нуля, новые проверки `FAIL`, старые — `PASS`.

### Task 2: GREEN — локализация, подменю и помощник

**Files:**
- Modify: `Desktop Schematics\Settings.cs` (словарь `Loc.En`, рядом со строками «Схемы»)
- Modify: `Desktop Schematics\App.xaml.cs` (`CreateTray`, около строки 580; новый метод рядом с `ApplySchemeFromTray`, около строки 650)

**Interfaces:**
- Consumes: `ProfileStore.Load/SchemeOf/IconsOf/WindowsOf/None`, `ProfileCompatibility.Check`, `App.ApplyBinding`, `MakeLayoutSubmenu`.
- Produces: `App.ApplyProfileFromTray(string name)` — статический `void`, вызываемый из пункта меню.

- [ ] **Step 1: Добавить локализацию**

В `Settings.cs` в `Loc.En` добавить `{ "Профили", "Profiles" }, { "(нет профилей)", "(no profiles)" },`.

- [ ] **Step 2: Вставить подменю первым**

В `CreateTray` в блоке `Opening` перед `MakeLayoutSubmenu(Loc.T("Схемы"), …)` получить
`List<string> profileNames` из `ProfileStore.Load()` (только `name`) и вставить
`MakeLayoutSubmenu(Loc.T("Профили"), profileNames, ApplyProfileFromTray, Loc.T("(нет профилей)"))`
через тот же счётчик `idx++`. Порядок: Профили, Схемы, Значки, Окна.

- [ ] **Step 3: Реализовать помощник**

Добавить `static void ApplyProfileFromTray(string name)` в `App.xaml.cs`:
найти профиль в `ProfileStore.Load()` по имени; если не найден — лог и возврат;
получить `scheme`, `icons`, `windows` через `ProfileStore.*Of`;
если все `ProfileStore.None` — лог и возврат;
вызвать `ProfileCompatibility.Check`, при `!Ok` — лог и возврат, при `Warning` — лог;
вызвать `ApplyBinding(scheme, icons, windows, "Профиль (трей): " + name, delegate(string s) { Log.Write(s); })`;
результат записать в лог. Не использовать `MainWindow`, `MessageBox` и `TryBeginApply`.

- [ ] **Step 4: Прогнать харнес**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_tray_layouts.ps1'`
Expected: `LAYOUTS_FAIL=0`, все проверки `PASS`.

- [ ] **Step 5: Сборка и полный прогон**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'build\build_task12.ps1'`, затем `tests\run_verify_all.ps1`.
Expected: `MSBUILD_EXIT=0`, `HARNESS_FAIL=0`, все `*_FAIL=0`.

### Task 3: Релиз 0.0.14.9b (CLOSED)

**Files:**
- Modify: `build\version.txt`, `installer\DesktopSchematics.iss`, `README_DesktopSchematics.txt`,
  `docs\superpowers\specs\2026-11-21-data-policy-and-release.md`,
  `tests\verify_app_version.ps1`, `tests\verify_installer.ps1`
- Generate: `installer\Output\DS_0.0.14.9b_setup.exe`, `graphify-out\graph_source_hash.txt`

**Interfaces:**
- Consumes: зелёные проверки Task 2.
- Produces: задеплоенный exe, установщик, тег `v0.0.14.9b`.

- [ ] **Step 1: Поднять версию**

Записать `VERSION=0.0.14.9`, `SUFFIX=b`, `DATE=25.11.2026`, `ASSEMBLY=0.0.14.9` в `build\version.txt`;
запустить `build\set_version.ps1`; обновить ожидания в `.iss`, README, release-spec и харнесах.

- [ ] **Step 2: Прогнать проверки, сборку, деплой и установщик**

Run: `tests\run_verify_all.ps1` → `build\build_task12.ps1` → `build\deploy_restart.ps1` → `build\build_installer.ps1`.
Expected: FAIL=0, `MSBUILD_EXIT=0`, `hash match: True`, `SETUP_NAME=DS_0.0.14.9b_setup.exe`.

- [ ] **Step 3: Пересобрать Граф и зафиксировать**

Обновить граф через uv-tool, пересчитать штамм последним, сделать выборочный коммит (без пользовательских данных) и тег `v0.0.14.9b`.
Expected: `graph.fresh` зелёный, чистое дерево, тег создан.
