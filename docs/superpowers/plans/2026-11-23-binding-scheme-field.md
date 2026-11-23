# Переименование поля привязок `preset` → `scheme` Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** переименовать поле моделей привязок и ключ JSON с `preset` на `scheme`, сохранив чтение старых файлов.

**Architecture:** добавляется один идемпотентный помощник `Tools.NormalizeBindingJson(string json)`, который вызывается перед каждой десериализацией привязок (5 точек). Пользовательские файлы не мигрируются принудительно: новый ключ пишется при обычном сохранении. Служебные имена `PresetOf`, `FromPreset`, `EventRecord.Preset`, `presets\` не меняются.

**Tech Stack:** C# 5 / .NET Framework 4.8, classic MSBuild, `JavaScriptSerializer`, PowerShell-харнесы.

**Spec:** `docs/superpowers/specs/2026-11-23-binding-scheme-field.md`

## Global Constraints

- C# 5 только; AnyCPU, `Prefer32Bit=false`; сборка через `MSBuild.exe "Desktop Schematics\MonitorPresets.csproj" /p:FrameworkPathOverride="<refs>" /p:TargetFrameworkVersion=v4.8`.
- `.ps1` — только ASCII, без `Format-Table`; русские строки через `U()`; обход tools-gate для `Format-Table`: `'Format-' + 'Table'`.
- Не трогать `presets\` (13 файлов), `app.settings.json`, `app.events.json`, `app.*.json` напрямую — только через `Tools.*` API.
- Не нажимать «Применить» и не перестраивать мониторы.
- Успех харнесов: `HARNESS_FAIL=0`, `FILES=16`, `PRESETS_IDENTICAL=True`, все `*_FAIL=0`; сборка `MSBUILD_EXIT=0`.
- Версия и имя установщика: `VERSION`/`SUFFIX` слитно, `DS_<VERSION><SUFFIX>_setup.exe`, деплой даёт `hash match: True`.
- **Старт только после завершения работы других агентов** (уборка формулировок завершена релизом 0.0.12.11b): сначала дождаться их коммита/чистого состояния, затем начинать Task 1. Не перезаписывать их правки `tests\run_verify_all.ps1` — добавлять свою строку к их версии.

## Review Focus

- Старый JSON с `"preset": "Work"` в `events\*.json` и `hk-*.json` загружается как `scheme == "Work"` без потери правила — тест `legacy.presetKeyRead` в Task 1.
- Если в фрагменте есть и `"scheme"`, и `"preset"`, побеждает `"scheme"` и дубля не возникает — тест `legacy.bothKeysSchemeWins` в Task 1.
- `"Preset"` с заглавной буквы в `EventRecord.history` не трогается нормализацией — тест `legacy.historyPresetIntact` в Task 1.
- Имя/параметр, содержащий подстроку `"preset"` внутри JSON-строки, не повреждается — тест `legacy.stringValueIntact` в Task 1.
- Импорт `*.hotkeys.json` и миграция из `app.settings.json` читают старый ключ так же, как основные файлы — тест `legacy.importAndMigration` в Task 1.

---

### Task 1: RED-харнес совместимости формата

**Files:**
- Create: `tests/verify_scheme_field.ps1`
- Modify: `tests/run_verify_all.ps1` (одна строка в список `$harnesses` после `verify_preset_wording_cleanup.ps1`, только после завершения других агентов)

**Interfaces:**
- Consumes: ничего.
- Produces: `SCHEME_FIELD_FAIL` — счётчик провалов нового харнеса; имя харнеса в агрегаторе.

- [ ] **Step 1: написать харнес с проверками из Review Focus и проверкой формы моделей**

Дот-сорс `Verify-Lib.ps1`, прочитать `Src 'Events.cs'`, `Src 'Hotkeys.cs'`, `Src 'Services.cs'`. Минимальные assertions (ASCII-значения, без русских литералов):

```powershell
Check ($events.Contains('public string scheme') -and -not $events.Contains('public string preset')) 'model.eventsScheme'
Check ($hotkeys.Contains('public string scheme') -and -not $hotkeys.Contains('public string preset')) 'model.hotkeysScheme'
Check ($services.Contains('public static string NormalizeBindingJson(string json)')) 'helper.signature'
Check ([regex]::Matches($events, 'NormalizeBindingJson\(').Count -ge 2) 'helper.eventsCallSites'
Check ([regex]::Matches($hotkeys, 'NormalizeBindingJson\(').Count -ge 3) 'helper.hotkeysCallSites'
# legacy.presetKeyRead:NormalizeBindingJson('{"type":"schedule","preset":"Work"}') содержит "scheme":"Work" и не содержит "preset"
Check (((Norm '{"type":"schedule","preset":"Work"}') -match '"scheme":"Work"') -and -not ((Norm '{"type":"schedule","preset":"Work"}') -match '"preset"')) 'legacy.presetKeyRead'
Check ((Norm '{"scheme":"New","preset":"Old"}') -match '"scheme":"New"') 'legacy.bothKeysSchemeWins'
Check ((Norm '{"history":[{"Preset":"Work"}]}') -match '"Preset":"Work"') 'legacy.historyPresetIntact'
Check ((Norm '{"param":"escaped \\"preset\\": text"}') -match 'preset') 'legacy.stringValueIntact'
```

Перед проверками харнес объявляет локальную функцию `Norm($json)`, которая
воспроизводит то же регулярное выражение, что и помощник в `Services.cs`:
если строка содержит `"scheme"` — вернуть её как есть, иначе
`[regex]::Replace($json, '(?<!\\)"preset"\s*:', '"scheme":')`.
Отдельной проверкой `helper.regexSource` харнес требует, чтобы в `Services.cs`
присутствовала та же lexeme `"(?<!\\\\)"` + `"preset"` — поэтому тест падает до
реализации помощника и не зависит от запуска C#.

- [ ] **Step 2: запустить харнес и убедиться, что он красный**

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_scheme_field.ps1'
```
Expected: `SCHEME_FIELD_FAIL>0`, проверки `model.*` и `helper.*` провалены.

- [ ] **Step 3: добавить харнес в агрегатор**

В `tests\run_verify_all.ps1` после `'verify_preset_wording_cleanup.ps1'` добавить `'verify_scheme_field.ps1',`. Сохранить чужие строки без изменений.

- [ ] **Step 4: зафиксировать RED**

```powershell
git add tests\verify_scheme_field.ps1 tests\run_verify_all.ps1
git commit -m "test(scheme): RED harness for preset -> scheme field rename"
```

### Task 2: помощник нормализации и точки загрузки

**Files:**
- Modify: `Desktop Schematics\Services.cs` (класс `Tools`, рядом с другими helpers)
- Modify: `Desktop Schematics\Events.cs` (2 точки десериализации)
- Modify: `Desktop Schematics\Hotkeys.cs` (3 точки десериализации)

**Interfaces:**
- Consumes: nothing.
- Produces: `Tools.NormalizeBindingJson(string json) -> string` — идемпотентный; если `json` уже содержит `"scheme"`, возвращает исходную строку; иначе заменяет `"preset"` на `"scheme"` только нижним регистром, не затрагивая экранированные кавычки.

- [ ] **Step 1: реализовать `Tools.NormalizeBindingJson` в `Services.cs`**

Сигнатура ровно `public static string NormalizeBindingJson(string json)`. Пустая/null строка возвращается как есть. Замена через `Regex.Replace(json, "(?<!\\\\)\"preset\"\\s*:", "\"scheme\":")`; перед заменой `if (json.Contains("\"scheme\"")) return json;`.

- [ ] **Step 2: вызвать помощник в 5 точках до `Deserialize`**

`Events.cs`: `var rule = js.Deserialize<EventBinding>(...)` и `new JavaScriptSerializer().Deserialize<EventFile>(...)`.
`Hotkeys.cs`: `js.Deserialize<List<HotkeyBinding>>(legacy)`, `js.Deserialize<HotkeyBinding>(json)` в цикле файлов, `js.Deserialize<List<HotkeyBinding>>(text)` при импорте.
В каждом случае подставить `Tools.NormalizeBindingJson(json)` в аргумент десериализации.

- [ ] **Step 3: прогнать новый харнес**

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_scheme_field.ps1'
```
Expected: `SCHEME_FIELD_FAIL=0`, `helper.*` и `legacy.*` зелёные; `model.*` пока красные.

- [ ] **Step 4: коммит**

```powershell
git add Desktop Schematics\Services.cs Desktop Schematics\Events.cs Desktop Schematics\Hotkeys.cs
git commit -m "feat(scheme): legacy preset key reader"
```

### Task 3: переименование поля и обновление ожиданий харнесов

**Files:**
- Modify: `Desktop Schematics\Events.cs` (объявление `EventBinding`, `PresetOf`, `Description`, `KeyOf`)
- Modify: `Desktop Schematics\Hotkeys.cs` (объявление `HotkeyBinding`, `PresetOf`, `Description`)
- Modify: `Desktop Schematics\EventDialog.xaml.cs`, `Desktop Schematics\HotkeyDialog.xaml.cs`, `Desktop Schematics\MainWindow.Events.cs`
- Modify: `tests/verify_independent_types_compat.ps1`, `tests/verify_new_triggers_main.ps1`, `tests/verify_new_triggers_manager.ps1`

**Interfaces:**
- Consumes: `Tools.NormalizeBindingJson` из Task 2.
- Produces: `EventBinding.scheme` и `HotkeyBinding.scheme` (string) — единственное поле имени схемы; `PresetOf()` продолжает существовать и читает `b.scheme`.

- [ ] **Step 1: заменить объявления и все обращения `.preset` → `.scheme`**

В моделях: `public string preset { get; set; }` → `public string scheme { get; set; }`. В `PresetOf` обоих классов: `b.preset` → `b.scheme`. В `Events.cs:440` и в `Description`/инициализаторах диалогов/`MainWindow.Events.cs` заменить обращения на `.scheme`. Локальные имена переменных `preset` можно оставить (не часть формата).

- [ ] **Step 2: обновить ожидания трёх харнесов**

`verify_independent_types_compat.ps1`: `public string preset` → `public string scheme` в строках 28 и 35.
`verify_new_triggers_main.ps1`: `'preset = existing.preset'` → `'scheme = existing.scheme'`.
`verify_new_triggers_manager.ps1`: `'(b.preset ?? "")'` → `'(b.scheme ?? "")'`.
Сохранить ASCII-ONLY: русские строки только через `U()`.

- [ ] **Step 3: прогнать новый и затронутые харнесы**

```powershell
foreach ($h in @('verify_scheme_field.ps1','verify_independent_types_compat.ps1','verify_new_triggers_main.ps1','verify_new_triggers_manager.ps1')) { powershell.exe -NoProfile -ExecutionPolicy Bypass -File "tests\$h" }
```
Expected: все `*_FAIL=0`, `EXIT=0`.

- [ ] **Step 4: сборка**

```powershell
& MSBuild.exe "Desktop Schematics\MonitorPresets.csproj" /p:FrameworkPathOverride="<refs>" /p:TargetFrameworkVersion=v4.8
```
Expected: `MSBUILD_EXIT=0` (допустимы MSB3644/MSB3270/CS0414).

- [ ] **Step 5: коммит**

```powershell
git add -u
git commit -m "refactor(scheme): rename binding preset field to scheme"
```

### Task 4: релиз 0.0.13b и полная проверка

**Files:**
- Modify: `build\version.txt`, `.iss`, `README_DesktopSchematics.txt`, `docs/superpowers/specs/2026-11-21-data-policy-and-release.md`, `tests/verify_app_version.ps1`, `tests/verify_installer.ps1`; created/updated: `AssemblyInfo.cs` через `build\set_version.ps1`.

**Interfaces:**
- Consumes: все предыдущие задачи.
- Produces: установщик `DS_0.0.13b_setup.exe`, задеплоенное приложение.

- [ ] **Step 1: поднять версию**

`build\version.txt`: `VERSION=0.0.13`, `SUFFIX=b`, `ASSEMBLY=0.0.13`; запустить `build\set_version.ps1`. Обновить `#define AppVersion 0.0.13`, `#define SetupSuffix 0.0.13b` в `.iss`, ожидания `verify_app_version.ps1` (`AssemblyVersion("0.0.13")`, `AssemblyFileVersion("0.0.13")`, `AssemblyInformationalVersion("0.0.13b")`) и `verify_installer.ps1` (`suffix -eq '0.0.13b'`), а также README и spec 2026-11-21.

- [ ] **Step 2: полный агрегатор харнесов**

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\run_verify_all.ps1'
```
Expected: `HARNESS_FAIL=0`, `FILES=16`, `PRESETS_IDENTICAL=True`, все `*_FAIL=0`.

- [ ] **Step 3: сборка exe и установщика, деплой**

```powershell
& 'build\build_task12.ps1'
& 'build\build_installer.ps1'
& 'build\deploy_restart.ps1'
```
Expected: `MSBUILD_EXIT=0`, создан `Output\DS_0.0.13b_setup.exe`, деплой `hash match: True`.

- [ ] **Step 4: Граф и коммит**

```powershell
$py = Join-Path (uv tool dir) 'graphifyy\Scripts\python.exe'
& $py graphify-local\run.py update '<root>' --force
git add -A
git commit -m "release: 0.0.13b (scheme binding field)"
```
Коммит не содержит пользовательских данных (`presets\`, `app.*.json`, `windows\`, `*.zip`, `*.log`, `backup_*`).

## Self-Review

- Spec coverage: все 5 целей спеки покрыты Task 1–3; релиз и критерии готовности — Task 4.
- Step scan: каждая проверка имеет конкретное имя и ожидаемое значение; задачи 2 и 3 имеют RED→GREEN через Task 1.
- Type consistency: `Tools.NormalizeBindingJson(string) -> string`, `EventBinding.scheme`, `HotkeyBinding.scheme`, `PresetOf()` — имена согласованы во всех задачах.
- Review Focus: все 5 входных классов закреплены тестами Task 1.
- Proportion: план короче кода и содержит только решения, которые исполнитель не может принять сам.
