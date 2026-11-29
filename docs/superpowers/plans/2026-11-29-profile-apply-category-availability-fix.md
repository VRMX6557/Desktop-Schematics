# Профили: доступность категории по наличию данных — план реализации

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans (inline, по правилу проекта) для выполнения задач по очереди. Шаги отмечены чекбоксами `- [ ]`.

**Goal:** Исправить ложную недоступность тогглов рядом с «Применить»: категория со сохранёнными данными, но с выключенным apply-флагом, должна оставаться активной.

**Architecture:** `RefreshProfileDataToggles` проверяет сырые поля профиля `scheme`/`icons`/`windows` на пустоту и `ProfileStore.None`, а не результат `ProfileStore.*Of`, который учитывает apply-флаги. Apply-флаги по-прежнему управляют только `IsChecked`.

**Tech Stack:** WPF / C# 5 / .NET Framework 4.8, классический MSBuild; харнесы PowerShell.

**Spec:** `docs/superpowers/specs/2026-11-29-profile-apply-category-availability-fix-design.md`.

## Global Constraints

- C# 5, AnyCPU, `Prefer32Bit=false`; сборка через `build\build_task12.ps1`, успех = `MSBUILD_EXIT=0`.
- `.ps1` — только ASCII; русские строки через `U()`; без `Format-Table`; tools-gate блокирует подстроку `format`.
- `userdata\`, `app.settings.json`, `app.events.json`, `presets.settings.json` не трогать; формат данных не менять.
- Кнопку «Применить» не нажимать; GUI-проверку не делать без явной команды `GUI` / `GUI N`.
- Релиз: `0.0.19.13b`, `ASSEMBLY=0.0.19.13`, `DATE=29.11.2026`; установщик `DS_0.0.19.13b_setup.exe`.

## Review Focus

- Профиль «Все три» со схемой и значками, но `applyScheme=false`, `applyIcons=false`: тогглы должны быть активны, галочки сняты → харнес `availability.*`.
- Профиль без категории (`scheme="-"` / `icons="-"` / `windows="-"`): тоггл по-прежнему неактивен и снят.
- Apply-флаг включён, данные есть: тоггл активен и отмечен.
- Смена профиля обновляет доступность через `_suppress`, без сохранения в `app.profiles.json`.
- Старый формат профилей совместим: `null` apply-флаги трактуются как включённые.

---

### Task 1: Исправить проверку доступности категорий

**Files:**
- Modify: `Desktop Schematics\MainWindow.Profiles.cs:159-161`
- Test: `tests\verify_profile_apply_toggles.ps1`

- [ ] **Step 1: RED-харнес уже готов**

В `tests\verify_profile_apply_toggles.ps1` добавлены проверки на фрагменте `RefreshProfileDataToggles`: `availability.schemeRaw`, `availability.iconsRaw`, `availability.windowsRaw`, `availability.schemeField`, `availability.iconsField`, `availability.windowsField`.

- [ ] **Step 2: подтвердить RED**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_profile_apply_toggles.ps1'`
Expected: ровно 6 FAIL по новым проверкам.

- [ ] **Step 3: минимальная правка**

В `RefreshProfileDataToggles` заменить вычисление `hasScheme/hasIcons/hasWindows` через `ProfileStore.*Of` на проверки сырых полей:
`bool hasScheme = p != null && !string.IsNullOrEmpty(p.scheme) && p.scheme != ProfileStore.None;`
Аналогично `p.icons` и `p.windows`.

- [ ] **Step 4: GREEN и проверки**

Run харнес → `HARNESS_FAIL=0`.
Run `build\build_task12.ps1` → `MSBUILD_EXIT=0`.
Run `tests\verify_csharp_unit.ps1` → `CSHARP_TESTS_FAIL=0`, `HARNESS_FAIL=0`.

- [ ] **Step 5: коммит**

```bash
git add "Desktop Schematics/MainWindow.Profiles.cs" tests/verify_profile_apply_toggles.ps1 docs/superpowers/specs/2026-11-29-profile-apply-category-availability-fix-design.md docs/superpowers/plans/2026-11-29-profile-apply-category-availability-fix.md
git commit -m "fix: keep profile apply toggles available when category data exists"
```

### Task 2: Релиз `0.0.19.13b`

**Files:** version.txt, AssemblyInfo.cs, .iss, README, ROADMAP, spec 2026-11-21, CHANGELOG, версионные харнесы.

- [ ] **Step 1: версии**

Замена `0.0.19.12b`→`0.0.19.13b`, `0.0.19.12`→`0.0.19.13` UTF8-безопасно.
Новая секция CHANGELOG перед `0.0.19.12b`.
Run `build\set_version.ps1` → `VERSION=0.0.19.13b`, `ASSEMBLY=0.0.19.13`, `PATCHED=3+1`.

- [ ] **Step 2: сборка и публикация**

Run `build\build_task12.ps1` → `MSBUILD_EXIT=0`.
Run `build\deploy_restart.ps1` → `hash match: True`.
Run `build\build_installer.ps1` → `DS_0.0.19.13b_setup.exe`.
Удалить `DS_0.0.19.12b_setup.exe` через `[System.IO.File]::Delete`.
Run `tests\verify_installer.ps1` → `FAIL=0`.

- [ ] **Step 3: граф и проверки**

Пересобрать граф uv-tool python, записать чистый hex в `graphify-out\graph_source_hash.txt`, удалить service-файлы.
Run `verify_graph_extractor.ps1`, `verify_app_version.ps1`, `run_verify_all.ps1` (только известные внешние красные).

- [ ] **Step 4: коммит**

`git add -u` + явный add новых доков, НЕ `git add -A`.
`git commit -m "release: 0.0.19.13b and profile category availability fix"`.
`task-done`.
