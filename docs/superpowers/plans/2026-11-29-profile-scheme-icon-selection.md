# Знак схемы по выбранным яркости/затемнению — план реализации

> **For agentic workers:** REQUIRED SUB-SKILL: использовать superpowers:executing-plans (inline, по правилу проекта). Шаги отмечены `- [ ]`.

**Goal:** знак схемы в карточке профиля отражает выбранные флажки яркости/затемнения, ограниченные данными схемы; релиз `0.0.19.6b` после завершения параллельного релиза `0.0.19.3b`.

**Architecture:** в `BuildCategories` вычисляются `hasBrightness`/`hasDimming` как пересечение `HasBrightnessData`/`HasDimmingData` схемы и `ApplyBrightness`/`ApplyDimming` профиля; `SchemeIconBrushConverter` не меняется.

**Tech Stack:** WPF / C# 5 / .NET Framework 4.8, классический MSBuild; харнесы `tests\verify_*.ps1`.

**Spec:** `docs/superpowers/specs/2026-11-29-profile-scheme-icon-selection-design.md`; макет `docs/prototypes/profile-scheme-icon-selection-mockup.png`.

## Global Constraints

- C# 5, AnyCPU, `Prefer32Bit=false`; успех сборки = `MSBUILD_EXIT=0` (допустимы MSB3644/MSB3270/CS0414).
- `.ps1` только ASCII; русские строки через `U()`; без `Format-Table`; tools-gate блокирует подстроку `format`.
- `userdata\`, `app.settings.json`, `app.events.json`, `presets.settings.json` не трогать; «Применить» не нажимать.
- **Параллельная сессия готовит `0.0.19.3b`**: до её завершения не трогать версионные файлы, сборку, деплой, установщик, граф и коммит. Наш релиз — `0.0.19.6b`.
- GUI-проверку не делать без явной команды `GUI` / `GUI N`.

## Review Focus

- Профиль с одинарным выбором: знак жёлтый или фиолетовый, а не градиент → RED/GREEN харнес.
- Профиль без выбора: знак нейтральный `FgDimStrong` → харнес.
- Старый профиль с `null`: `ApplyBrightness`/`ApplyDimming` дают `true`, поведение «оба» сохраняется → регрессионные проверки остаются зелёными.
- Пикер схем и диалог профиля не затронуты: конвертер и `ProfileDialog` не меняются.

---

### Task 1: Исправить знак в карточке профиля

**Files:**
- Modify: `Desktop Schematics\MainWindow.Profiles.cs:85-89`
- Test: `tests\verify_profile_card_type_icons.ps1`

- [ ] **Step 1: RED — расширить харнес**

В `tests\verify_profile_card_type_icons.ps1` после строк с `model.schemeBrightness`/`model.schemeDimming` добавить ASCII-проверки:
  - `Check ($code -match 'sc\.HasBrightnessData && p\.ApplyBrightness') 'model.brightnessIntersection'`
  - `Check ($code -match 'sc\.HasDimmingData && p\.ApplyDimming') 'model.dimmingIntersection'`
  - `Check ($code -match 'NameMarks\.SchemeName\(scheme, hasBrightness, hasDimming\)') 'model.selectedFlags'`

- [ ] **Step 2: подтвердить RED**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_profile_card_type_icons.ps1'`
Expected: `HARNESS_FAIL=3`, падения только по `model.brightnessIntersection`, `model.dimmingIntersection`, `model.selectedFlags`.

- [ ] **Step 3: GREEN — минимальная правка**

В `BuildCategories` заменить computation `MarkedName marked = ...` на:
```csharp
bool hasBrightness = sc != null && sc.HasBrightnessData && p.ApplyBrightness;
bool hasDimming = sc != null && sc.HasDimmingData && p.ApplyDimming;
MarkedName marked = sc != null ? NameMarks.SchemeName(scheme, hasBrightness, hasDimming) : new MarkedName(NameKind.Scheme, scheme);
```
Остальное (`fallback`, вызов конвертера с `"profileCard"`, XAML) не трогать.

- [ ] **Step 4: GREEN и проверки**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_profile_card_type_icons.ps1'` → `HARNESS_FAIL=0`.
Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'build\build_task12.ps1'` → `MSBUILD_EXIT=0`.
Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_csharp_unit.ps1'` → `CSHARP_TESTS_FAIL=0`, `HARNESS_FAIL=0`.

- [ ] **Step 5: отложенный коммит**

Не коммитить до завершения параллельной сессии. После её коммита: `git add "Desktop Schematics/MainWindow.Profiles.cs" tests/verify_profile_card_type_icons.ps1 docs/superpowers/specs/2026-11-29-profile-scheme-icon-selection-design.md docs/superpowers/plans/2026-11-29-profile-scheme-icon-selection.md`, `git commit -m "fix: profile scheme icon follows selected brightness and dimming"`.

### Task 2: Релиз `0.0.19.6b` (после параллельной сессии)

**Files:** версионные файлы из списка предыдущего релиза: `build\version.txt`, `Desktop Schematics\AssemblyInfo.cs`, `installer\DesktopSchematics.iss`, `README_DesktopSchematics.txt`, `docs\superpowers\ROADMAP.md`, `docs\superpowers\specs\2026-11-21-data-policy-and-release.md`, `docs\superpowers\specs\2026-11-29-profile-scheme-icon-selection-design.md`, `tests\verify_app_version.ps1`, `tests\verify_installer.ps1`, `tests\verify_independent_types_compat.ps1`.

- [ ] **Step 1: версии**

`build\version.txt` → `VERSION=0.0.19.6`, `SUFFIX=b`, `ASSEMBLY=0.0.19.6`, `DATE=29.11.2026`; `build\set_version.ps1` → `VERSION=0.0.19.6b`, `ASSEMBLY=0.0.19.6`, `PATCHED=3+1`. Заменить `0.0.19.3b`→`0.0.19.6b`, `0.0.19.3`→`0.0.19.6` в перечисленных файлах (исторические спеки не трогать). Добавить в spec раздел «Итог реализации (0.0.19.6b)».

- [ ] **Step 2: сборка, деплой, установщик**

`build\build_task12.ps1` → `MSBUILD_EXIT=0`; `build\deploy_restart.ps1` → `hash match: True`; `build\build_installer.ps1` → `DS_0.0.19.6b_setup.exe`; удалить старый `DS_0.0.19.3b_setup.exe` через `[System.IO.File]::Delete`; `tests\verify_installer.ps1` → `FAIL=0`.

- [ ] **Step 3: граф и финальные проверки**

Обновить граф через uv-tool python, записать свежий `GRAPH_SOURCE_HASH`, удалить `.graphify_build_state.json` и `.graphify_labels.json.sig`; `tests\verify_graph_extractor.ps1` → `HARNESS_FAIL=0`; `tests\verify_app_version.ps1` → `FAIL=0`; `tests\run_verify_all.ps1` → только известные внешние красные `presets_unchanged`/`userdata.hashesMatch`.

- [ ] **Step 4: коммит**

`git add -u` + явный add новых доков; `git commit -m "release: 0.0.19.6b and profile scheme icon selection"`. В коммит не попадают пользовательские данные.
