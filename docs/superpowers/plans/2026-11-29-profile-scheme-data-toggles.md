# Профили: яркость/затемнение зависят от переключателя схемы — план реализации

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans (inline, по правилу проекта) для выполнения задач по очереди. Шаги отмечены чекбоксами `- [ ]`.

**Goal:** Сделать ⚙/☾ неактивными при выключенной схеме профиля и активными в последнем выбранном состоянии при включённой.

**Architecture:** `SchemeDataAvailability.Apply` получает флаг `schemeEnabled` через новую перегрузку; `RefreshProfileDataToggles` и `ProfileApplyFlag_Changed` передают состояние тоггла схемы. Старый трёхпараметровый вызов сохраняется для вкладки «Схемы».

**Tech Stack:** WPF / C# 5 / .NET Framework 4.8, классический MSBuild; харнесы `tests\verify_*.ps1` на PowerShell.

**Spec:** `docs/superpowers/specs/2026-11-29-profile-scheme-data-toggles-design.md`; макет `docs/prototypes/profile-scheme-data-toggles-mockup.png`.

## Global Constraints

- C# 5, AnyCPU, `Prefer32Bit=false`; сборка через `build\build_task12.ps1`, успех = `MSBUILD_EXIT=0` (допустимы MSB3644/MSB3270/CS0414/CS0169/CS0618).
- `.ps1` только ASCII; русские строки через `U()`; без `Format-Table`.
- `userdata\`, `app.settings.json`, `app.events.json`, `presets.settings.json` не трогать; формат данных не менять.
- Релиз: `0.0.19.14b`, `ASSEMBLY=0.0.19.14`, `DATE=29.11.2026`; установщик `DS_0.0.19.14b_setup.exe`.
- GUI-проверку не проводить без явной команды `GUI` / `GUI N`; «Применить» не нажимать.

## Review Focus

- Профиль со схемой, в схеме есть яркость/затемнение, схема выключена → ⚙/☾ приглушены и неактивны, но сохраняют галочки → харнес `avail.enabledGate`, `refresh.schemeGate`, `handler.refresh`.
- Повторное включение схемы → ⚙/☾ активны и в последнем выбранном состоянии → `IsChecked = hasData && savedFlag` без сброса.
- Схема без данных яркости/затемнения → ⚙/☾ по-прежнему недоступны и сняты → старые проверки availability остаются зелёными.
- Переключатели ▦/⧉ не зависят от схемы → только ⚙/☾ получают `schemeOn`.
- Вкладка «Схемы» использует старый вызов `ApplyForScheme`; трёхпараметровая перегрузка сохранена → регрессий нет.

---

### Task 1: Зависимость данных от схемы

**Files:**
- Modify: `Desktop Schematics\SchemeDataAvailability.cs:6-13`
- Modify: `Desktop Schematics\MainWindow.Profiles.cs:151-177,204-226`
- Test: `tests\verify_profile_apply_toggles.ps1` (уже зарегистрирован в `tests\run_verify_all.ps1`)

**Interfaces:**
- Consumes: `ProfileSchemeToggle`, `ProfileBrightnessToggle`, `ProfileDimmingToggle`, `Scheme.HasBrightnessData/HasDimmingData`, `p.ApplyBrightness/ApplyDimming`.
- Produces: `SchemeDataAvailability.Apply(ToggleButton, bool, bool, bool)`; `RefreshProfileDataToggles` передаёт `schemeOn`.

- [ ] **Step 1: RED — расширить харнес**

В `tests\verify_profile_apply_toggles.ps1` (ASCII) добавить `$avail = try { Src 'SchemeDataAvailability.cs' } catch { '' }`;fragment handler от `void ProfileApplyFlag_Changed(` до `void ProfileBrightnessToggle_Click(`; проверить:
  - `Check ($avail -match 'Apply\(ToggleButton toggle, bool hasData, bool savedFlag, bool schemeEnabled\)') 'avail.overload'`
  - `Check ($avail -match 'IsEnabled = hasData && schemeEnabled') 'avail.enabledGate'`
  - `Check ($refresh -match 'bool schemeOn = ') 'refresh.schemeGate'`
  - `Check ($refresh -match 'Apply\(ProfileBrightnessToggle,.*schemeOn\)') 'refresh.brightnessGate'`
  - `Check ($refresh -match 'Apply\(ProfileDimmingToggle,.*schemeOn\)') 'refresh.dimmingGate'`
  - `Check ($handler -match 'RefreshProfileDataToggles\(p\)') 'handler.refresh'`

- [ ] **Step 2: подтвердить RED**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_profile_apply_toggles.ps1'`
Expected: ровно 6 новых падений; старые проверки остаются зелёными.

- [ ] **Step 3: реализовать перегрузку и передачу флага**

В `SchemeDataAvailability.cs`: оставить трёхпараметровый `Apply`, добавить четырёхпараметровый с `schemeEnabled`; `IsEnabled = hasData && schemeEnabled`, `IsChecked = hasData && savedFlag`.

В `MainWindow.Profiles.cs`: в `RefreshProfileDataToggles` вычислить `bool schemeOn = ProfileSchemeToggle == null || (ProfileSchemeToggle.IsEnabled && ProfileSchemeToggle.IsChecked == true);` и передать его четвёртым аргументом в оба `Apply`. В `ProfileApplyFlag_Changed` после обновления флагов вызвать `RefreshProfileDataToggles(p);`.

- [ ] **Step 4: GREEN и полные проверки**

Run: `tests\verify_profile_apply_toggles.ps1` → `HARNESS_FAIL=0`; `build\build_task12.ps1` → `MSBUILD_EXIT=0`; `tests\verify_csharp_unit.ps1` → `CSHARP_TESTS_FAIL=0`.

- [ ] **Step 5: коммит Task 1**

```bash
git add "Desktop Schematics/SchemeDataAvailability.cs" "Desktop Schematics/MainWindow.Profiles.cs" tests/verify_profile_apply_toggles.ps1 docs/superpowers/specs/2026-11-29-profile-scheme-data-toggles-design.md docs/superpowers/plans/2026-11-29-profile-scheme-data-toggles.md
git commit -m "feat: gate profile data toggles by scheme selection"
```

### Task 2: Релиз `0.0.19.14b`

**Files:** версии, CHANGELOG, установщик, граф.

- [ ] **Step 1: версии** — заменить `0.0.19.13b`→`0.0.19.14b` и `0.0.19.13`→`0.0.19.14` в version.txt, README, .iss, verify_app_version.ps1, verify_installer.ps1, verify_independent_types_compat.ps1, ROADMAP, spec 2026-11-21; добавить новую секцию CHANGELOG перед 0.0.19.13b; `build\set_version.ps1` → VERSION=0.0.19.14b, ASSEMBLY=0.0.19.14, PATCHED=3+1.
- [ ] **Step 2: сборка/деплой/установщик** — build MSBUILD_EXIT=0; deploy `hash match: True`; installer `DS_0.0.19.14b_setup.exe`; удалить `DS_0.0.19.13b_setup.exe`; verify_installer FAIL=0.
- [ ] **Step 3: граф** — uv-tool python `graphify-local\run.py update '<root>' --force`; записать чистый hex в `graphify-out\graph_source_hash.txt`; удалить service-файлы; verify_graph_extractor HARNESS_FAIL=0.
- [ ] **Step 4: финальные проверки и коммит** — verify_app_version FAIL=0; агрегатор только два известных внешних красных; коммит `release: 0.0.19.14b and scheme-gated profile data toggles`; task-done.

## Completion contract

- RED→GREEN подтверждён; все `Expected:` проверки прочитаны.
- Коммиты Task 1 и Task 2 созданы; ledger обновлён через task-done.
- GUI-проверка не conducted без явной команды; «Применить» не нажимать; пользовательские данные не трогать.
