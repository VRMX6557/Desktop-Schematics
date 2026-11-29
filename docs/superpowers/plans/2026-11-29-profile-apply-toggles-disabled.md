# Профили: неактивные тогглы для невыбранных категорий — план реализации

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans (inline, по правилу проекта) для выполнения задач по очереди. Шаги отмечены чекбоксами `- [ ]`.

**Goal:** Для профиля без категории (например «Окна») corresponding toggle рядом с «Применить» снят и неактивен; для профиля «Все три» без изменений.

**Architecture:** Логика в `RefreshProfileDataToggles(ProfileBinding p)`; вызов уже идёт внутри `_suppress`, поэтому дополнительного флага не требуется. XAML не меняется.

**Tech Stack:** WPF / C# 5 / .NET Framework 4.8, классический MSBuild; харнесы `tests\verify_*.ps1` на PowerShell.

**Spec:** `docs/superpowers/specs/2026-11-29-profile-apply-toggles-disabled-design.md`, макет `docs/prototypes/profile-apply-toggles-disabled-mockup.png`.

## Global Constraints

- C# 5, AnyCPU, `Prefer32Bit=false`; сборка через `build\build_task12.ps1`, успех = `MSBUILD_EXIT=0`.
- `.ps1` — только ASCII; русские строки через `U()`.
- `userdata\`, `app.settings.json`, `app.events.json`, `presets.settings.json` не трогать; «Применить» не нажимать.
- Версия релиза: `0.0.19.11b`.
- GUI-проверку не проводить без явной команды `GUI` / `GUI N`.

---

### Task 1: Тогглы невыбранных категорий сняты и неактивны

**Files:**
- Modify: `Desktop Schematics\MainWindow.Profiles.cs:151-159`
- Test: `tests\verify_profile_apply_toggles.ps1` (новый)
- Modify: `tests\run_verify_all.ps1` (регистрация харнеса)

**Interfaces:**
- Consumes: `ProfileStore.SchemeOf/IconsOf/WindowsOf(p)`, `ProfileStore.None`, флаги `p.applyScheme/applyIcons/applyWindows`.
- Produces: `ProfileSchemeToggle/ProfileIconsToggle/ProfileWindowsToggle` получают `IsEnabled` и `IsChecked` по наличию категории.

- [ ] **Step 1: RED — создать харнес**

Создать `tests\verify_profile_apply_toggles.ps1` (ASCII, Verify-Lib, Finalize) с проверками: `model.schemeOf`, `model.iconsOf`, `model.windowsOf`, `model.none`, `toggle.schemeEnabled`, `toggle.iconsEnabled`, `toggle.windowsEnabled`, `toggle.schemeChecked`, `toggle.iconsChecked`, `toggle.windowsChecked`, `save.schemeGuard`, `save.iconsGuard`, `save.windowsGuard`. Зарегистрировать в `tests\run_verify_all.ps1` рядом с `verify_monitor_data_pills.ps1`.

- [ ] **Step 2: подтвердить RED**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_profile_apply_toggles.ps1'`
Expected: `HARNESS_FAIL>0`, падения только по новым проверкам.

- [ ] **Step 3: реализовать**

В `RefreshProfileDataToggles(ProfileBinding p)` после现有的 brightness/dimming-логики добавить для трёх категорийных тогглов:
`bool hasScheme = ProfileStore.SchemeOf(p) != ProfileStore.None;` (аналогично icons/windows), затем `ProfileSchemeToggle.IsEnabled = hasScheme; ProfileSchemeToggle.IsChecked = hasScheme && p != null && p.applyScheme;` и т.д. В `ProfileApplyFlag_Changed` сохранять флаг категории только если соответствующий тоггл `IsEnabled`.

- [ ] **Step 4: GREEN и проверки**

Run: `tests\verify_profile_apply_toggles.ps1` → `HARNESS_FAIL=0`.
Run: `build\build_task12.ps1` → `MSBUILD_EXIT=0`.
Run: `tests\verify_csharp_unit.ps1` → `CSHARP_TESTS_FAIL=0`.
Run: `tests\run_verify_all.ps1` → только известные внешние красные до релиза.

- [ ] **Step 5: коммит Task 1**

Коммит 4 файлов: `MainWindow.Profiles.cs`, новый харнес, `run_verify_all.ps1`, spec/план. Сообщение: `feat: disable apply toggles for missing profile categories`.

### Task 2: Релиз `0.0.19.11b`

**Files:** версионные файлы, CHANGELOG, spec.

- [ ] UTF8-замена `0.0.19.10b`→`0.0.19.11b` и `0.0.19.10`→`0.0.19.11`; новая секция CHANGELOG; `build\set_version.ps1`.
- [ ] Сборка, деплой `hash match: True`, установщик `DS_0.0.19.11b_setup.exe`, удалить `DS_0.0.19.10b_setup.exe`.
- [ ] Граф uv-tool python, чистый hash, удалить service-файлы.
- [ ] Финальные проверки и коммит `release: 0.0.19.11b and profile apply toggles`, task-done.
