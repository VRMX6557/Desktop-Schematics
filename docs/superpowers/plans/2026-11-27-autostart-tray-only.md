# Запуск только в трее при автозапуске — план реализации

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** При запуске системы по записи `HKCU\...\Run` приложение поднимает трей/фоновые менеджеры, но не показывает окно; ручной запуск по-прежнему показывает окно.

**Architecture:** В запись автозапуска добавляется флаг `--tray`. `App_Startup` различает запуск с флагом и без него: при флаге не вызывает `ShowMain()`, а при необходимости включает фоновый режим только на текущую сессию. Все существующие пути открытия окна идут через прежний `ShowMain()`.

**Tech Stack:** WPF / C# 5 / .NET Framework 4.8, классический MSBuild; PowerShell-харнесы; Inno Setup.

**Spec:** `docs/superpowers/specs/2026-11-27-autostart-tray-only-design.md`

## Global Constraints

- C# 5, AnyCPU, `Prefer32Bit=false`, классический MSBuild (не SDK-стиль); без синтаксиса C# 6+.
- Язык ответов и интерфейса — русский; логи/имена файлов остаются на русском.
- `.ps1` только ASCII, без `Format-Table`; русские строки — через `U()`.
- Не трогать `userdata\`, `app.settings.json`, `app.events.json`, `presets.settings.json` напрямую.
- GUI-проверку работающего приложения не заявлять без отдельного разрешения пользователя.
- Визуальных изменений нет — макет «до/после» не требуется.
- Режим inline: `executing-plans` + TDD RED→GREEN, без подагентов.
- Успех проверок: `HARNESS_FAIL=0`, `TOTAL>=100`, `CSHARP_TESTS_FAIL=0`, `FILES=13`, `PRESETS_IDENTICAL=True`.
- Версия релиза: `0.0.16.23b`; установщик `DS_0.0.16.23b_setup.exe`.
- Коммит — явным списком файлов, не `git add -A`; пользовательские данные не коммитить.
- Штамп Графа `graphify-out\graph_source_hash.txt` писать ПОСЛЕДНИМ; временные `.txt`/`.json` в корне удалять перед записью штампа.

## Review Focus

- **Уже включённый автозапуск без флага.** Пользователь не переключал галку → старая запись `Run` должна сама переписаться с `--tray`. Тест: `autostart.legacy.upgrade` в задаче 2.
- **Ручной запуск exe/ярлыка.** Должен открывать окно, как сейчас. Тест: `autostart.manual.window` в задаче 3.
- **«Работать в фоне» выключен.** При трей-старте не должно появиться невидимое приложение без иконки; настройка не должна сохраняться. Тесты: `autostart.force.session`, `autostart.no.persist` в задаче 3.
- **Открытие окна после трей-старта.** Двойной клик по трею, пункт «Открыть», сигнал `wake` от второго экземпляра должны продолжать работать. Тест: `autostart.existing.open.paths` в задаче 3.
- **Явное выключение фона пользователем во время сессии.** Должно сбрасывать принуждение и останавливать менеджеры. Тест: `autostart.explicit.toggle.wins` в задаче 3.
- **Повторное включение автозапуска через UI.** В реестре должен оказаться флаг. Тест: `autostart.command.flag` в задаче 2.

---

### Task 1: RED — харнес автозапуска

**Files:**
- Create: `tests/verify_autostart_tray.ps1`
- Modify: `tests/run_verify_all.ps1:6-106`

**Interfaces:**
- Consumes: исходники `Desktop Schematics\Services.Store.cs`, `Desktop Schematics\App.xaml.cs`.
- Produces: `AUTOSTART_FAIL=N`, подключение харнеса в агрегаторе.

- [ ] **Step 1: Создать харнес `tests/verify_autostart_tray.ps1` (ASCII, `Check`, `MethodBody`) с проверками:**
  - `autostart.flag.const`: store-исходец содержит `TrayArg = "--tray"`.
  - `autostart.command.flag`: в `Set` пишется `TrayArg` в значении реестра (`" + TrayArg` в строке `SetValue`).
  - `autostart.legacy.upgrade`: есть `UpgradeLegacyCommand()`, сравнение с `Assembly.GetExecutingAssembly().Location` и `StringComparison.OrdinalIgnoreCase`, вызов `Set(true)` только после совпадения.
  - `autostart.args.helper`: есть `IsTrayLaunch(string[] args)`.
  - `autostart.startup.detect`: тело `App_Startup` содержит `AutoStart.IsTrayLaunch(e.Args)` и `AutoStart.UpgradeLegacyCommand()`.
  - `autostart.manual.window`: тело `App_Startup` содержит ровно `if (!trayLaunch) ShowMain();`.
  - `autostart.force.session`: есть `ForceBackgroundSession` и `BackgroundActive`, `StartBackgroundManagers()` вызван под `if (BackgroundActive)`.
  - `autostart.no.persist`: в теле `App_Startup` нет `AppUiSettings.RunInBackground = true`.
  - `autostart.explicit.toggle.wins`: в `SetRunInBackground` есть `ForceBackgroundSession = false;`.
  - `autostart.rebuild.shutdown`: в `RebuildUi` для `ShutdownMode` используется `BackgroundActive`.
  - `autostart.existing.open.paths`: в `App.xaml.cs` есть `tray.DoubleClick += delegate { ShowMain(); };` и `Dispatcher.Invoke(delegate { ShowMain(); })`.
  - `autostart.exit.no.save`: в `OnExit` сохранение `AppUiSettings.RunInBackground = w.SelectedRunInBackground` остаётся под `if (w != null)`.
  - Харнес заканчивается `Write-Output ('AUTOSTART_FAIL=' + $script:fail); exit $script:fail`.

- [ ] **Step 2: Добавить `'verify_autostart_tray.ps1',` в список `$harnesses` в `tests\run_verify_all.ps1` рядом с `verify_tray_layouts.ps1`.**

- [ ] **Step 3: Запустить харнес и убедиться в провале.**

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_autostart_tray.ps1'
```

Ожидаемо: `AUTOSTART_FAIL>0`, большинство проверок `FAIL` (RED).

### Task 2: GREEN — флаг и self-heal в `AutoStart`

**Files:**
- Modify: `Desktop Schematics\Services.Store.cs:149-179`

**Interfaces:**
- Consumes: `Microsoft.Win32.Registry.CurrentUser`, `Log.Write`.
- Produces: `AutoStart.TrayArg` (const string), `AutoStart.IsTrayLaunch(string[] args) -> bool`, `AutoStart.UpgradeLegacyCommand() -> void`; `Set(bool)` теперь пишет путь с флагом.

- [ ] **Step 1: Добавить `public const string TrayArg = "--tray";` в класс `AutoStart`.**

- [ ] **Step 2: Добавить `static string Command()` — чтение значения `Val` из `HKCU\...\Run` через `OpenSubKey(Key, false)`, `null` при отсутствии/ошибке (catch с `Log.Write`).**

- [ ] **Step 3: Добавить `public static bool IsTrayLaunch(string[] args)` — `string.Equals(a, TrayArg, StringComparison.OrdinalIgnoreCase)` по всем аргументам; `null` → `false`.**

- [ ] **Step 4: Добавить `public static void UpgradeLegacyCommand()` — если `Command()` непусто, не содержит `TrayArg` и совпадает (OrdinalIgnoreCase) с `Assembly.GetExecutingAssembly().Location` или с тем же путём в кавычках, вызвать `Set(true)` и записать в лог; иначе ничего не делать.**

- [ ] **Step 5: В `Set(true)` заменить строку `k.SetValue(Val, "\"" + System.Reflection.Assembly.GetExecutingAssembly().Location + "\"");` на `k.SetValue(Val, "\"" + System.Reflection.Assembly.GetExecutingAssembly().Location + "\" " + TrayArg);`. `Set(false)` оставить без изменений.**

- [ ] **Step 6: Проверить, что проверки `autostart.flag.const`, `autostart.command.flag`, `autostart.legacy.upgrade`, `autostart.args.helper` стали PASS.**

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_autostart_tray.ps1'
```

Ожидаемо: `AUTOSTART_FAIL=8` (остальные проверки про `App.xaml.cs` ещё RED).

### Task 3: GREEN — запуск без окна и session-only фон в `App`

**Files:**
- Modify: `Desktop Schematics\App.xaml.cs:23-40, 105-121, 508-532, 774-810`

**Interfaces:**
- Consumes: `AutoStart.IsTrayLaunch`, `AutoStart.UpgradeLegacyCommand`, `AppUiSettings.RunInBackground`.
- Produces: `App.ForceBackgroundSession` (static bool), `App.BackgroundActive` (static bool property), изменённый `App_Startup`.

- [ ] **Step 1: Добавить после объявления `trayApplying`:**
  `public static bool ForceBackgroundSession;` и `public static bool BackgroundActive { get { return AppUiSettings.RunInBackground || ForceBackgroundSession; } }` с комментариями, что это только текущая сессия.

- [ ] **Step 2: В `App_Startup` сразу после `Log.Write("=== app started ===");` добавить:** `bool trayLaunch = AutoStart.IsTrayLaunch(e.Args); if (trayLaunch) AutoStart.UpgradeLegacyCommand(); if (trayLaunch && !AppUiSettings.RunInBackground) ForceBackgroundSession = true;`

- [ ] **Step 3: Заменить `if (AppUiSettings.RunInBackground)` в `App_Startup` на `if (BackgroundActive)`; заменить безусловный `ShowMain();` на `if (!trayLaunch) ShowMain();`.**

- [ ] **Step 4: В `RebuildUi()` в `finally` заменить `AppUiSettings.RunInBackground` на `BackgroundActive` при выборе `ShutdownMode`.**

- [ ] **Step 5: В начале `SetRunInBackground(bool on)` добавить `ForceBackgroundSession = false;` (явное действие пользователя сбрасывает принуждение). Остальной код метода не менять.**

- [ ] **Step 6: Проверить, что все проверки харнеса PASS.**

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_autostart_tray.ps1'
```

Ожидаемо: `AUTOSTART_FAIL=0`.

- [ ] **Step 7: Проверить смежные харнесы на регрессию.**

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_background_checkbox.ps1'
powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_tray_layouts.ps1'
powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_single_instance_retry.ps1'
powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_catch_logging.ps1'
```

Ожидаемо: все `*_FAIL=0`.

### Task 4: Проверки всего проекта

**Files:** нет исходных изменений.

- [ ] **Step 1: Сборка.**

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'build\build_task12.ps1'
```

Ожидаемо: `MSBUILD_EXIT=0` (допустимы MSB3644/MSB3270/CS0414).

- [ ] **Step 2: Полный прогон харнесов.**

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\run_verify_all.ps1'
```

Ожидаемо: `HARNESS_FAIL=0`, `TOTAL>=100`, `CSHARP_TESTS_FAIL=0`, `FILES=13`, `PRESETS_IDENTICAL=True`, `AUTOSTART_FAIL=0`.

### Task 5: Релиз `0.0.16.23b`

**Files:**
- Modify: `build\version.txt`, `README_DesktopSchematics.txt`, `installer\DesktopSchematics.iss`, `tests\verify_app_version.ps1`, `tests\verify_installer.ps1`, `tests\verify_independent_types_compat.ps1`, `docs\superpowers\specs\2026-11-21-data-policy-and-release.md`, `docs\superpowers\HANDOFF.md`, `CHANGELOG.md`, `Desktop Schematics\AssemblyInfo.cs`.

- [ ] **Step 1: Заменить `0.0.16.22` → `0.0.16.23` во всех перечисленных файлах (в `.iss` — `SetupSuffix`/версия, в README — все вхождения).**

- [ ] **Step 2: Добавить запись CHANGELOG `## 0.0.16.23b — 27.11.2026` с описанием трей-старта и self-heal записи `Run`.**

- [ ] **Step 3: Выполнить `build\set_version.ps1`.** Ожидаемо: `VERSION=0.0.16.23b`, `ASSEMBLY=0.0.16.23`.

- [ ] **Step 4: Пересобрать Граф.**

```powershell
& 'C:\Users\VRMX\AppData\Roaming\uv\tools\graphifyy\Scripts\python.exe' 'graphify-local\run.py' update '<root>' --force
```

Обновить числа узлов/связей/сообществ в `HANDOFF.md` по `graphify-out\GRAPH_REPORT.md`.

- [ ] **Step 5: Удалить служебные файлы Графа** (`.graphify_build_state.json`, `.graphify_labels.json.sig`, `.graphify_labels.pending.json`) и любые временные `.txt`/`.json` в корне workspace через `[System.IO.File]::Delete`.

- [ ] **Step 6: Пересобрать exe и деплой.**

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'build\build_task12.ps1'
powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'build\deploy_restart.ps1'
powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'build\build_installer.ps1'
```

Ожидаемо: `MSBUILD_EXIT=0`, `hash match: True`, `SETUP_NAME=DS_0.0.16.23b_setup.exe`. Обновить SHA установщика и hash деплоя в `HANDOFF.md`.

- [ ] **Step 7: Записать штамп Графа ПОСЛЕДНИМ** (`tests\graph_source_hash.ps1` → `graphify-out\graph_source_hash.txt`) и повторить `run_verify_all.ps1`, убедившись в `HARNESS_FAIL=0`.

- [ ] **Step 8: Закоммитить явным списком файлов** (исходники, харнес, агрегатор, версии, docs, граф, exe, `.iss`), не добавляя `userdata\`, `app.*.json`, временные файлы и мусор untracked. Сообщение: `Запуск только в трее при автозапуске; релиз 0.0.16.23b.`

- [ ] **Step 9: Проверить `git status --short` и `git log -1 --oneline`; GUI-проверку не заявлять без отдельного разрешения.**
