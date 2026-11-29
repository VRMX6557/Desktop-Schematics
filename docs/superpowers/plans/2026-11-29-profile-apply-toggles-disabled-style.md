# Профили: disabled-вид недоступных тогглов рядом с «Применить» — план реализации

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans (inline, по правилу проекта) для выполнения задач по очереди. Шаги отмечены чекбоксами `- [ ]`.

**Goal:** Привести недоступные тогглы категорий к тому же приглушённому виду, что у недоступных Яркости/Затемнения (Opacity 0.45).

**Architecture:** Добавить триггер `IsEnabled=False` в базовый стиль `ProfileApplyIconToggle`; производные стили наследуют его через `BasedOn`. Харнес проверяет наличие триггера и значения в фрагменте базового стиля.

**Tech Stack:** WPF / C# 5 / .NET Framework 4.8, классический MSBuild; харнесы `tests\verify_*.ps1`.

**Spec:** `docs/superpowers/specs/2026-11-29-profile-apply-toggles-disabled-style-design.md`, макет `docs/prototypes/profile-apply-toggles-disabled-style-mockup.png`.

## Global Constraints

- C# 5, AnyCPU, `Prefer32Bit=false`; сборка через `build\build_task12.ps1`, успех = `MSBUILD_EXIT=0`.
- `.ps1` только ASCII; русские строки через `U()`; без `Format-Table`; tools-gate блокирует подстроку `format`.
- `userdata\`, `app.settings.json`, `app.events.json`, `presets.settings.json` не трогать; формат данных не менять.
- Версия релиза `0.0.19.12b`, `ASSEMBLY=0.0.19.12`, `DATE=29.11.2026`; установщик `DS_0.0.19.12b_setup.exe`.
- GUI-проверку не проводить без явной команды `GUI` / `GUI N`.

## Review Focus

- Профиль «Стриминг» без Значков/Окон: тогглы сняты и приглушены 0.45 → проверки `style.disabledTrigger`, `style.disabledOpacity`.
- Профиль «Все три»: все тогглы доступны, вид не меняется → существующие проверки `toggle.*Enabled` остаются зелёными.
- Схема без данных яркости/заметнения: ⚙/☾ уже приглушены; триггер категорий не должен влиять на них → харнес стиля ограничены фрагментом `ProfileApplyIconToggle`.
- Светлая тема: `Opacity=0.45` работает одинаково → отдельная проверка не требуется.

---

### Task 1: Триггер disabled-стиля

**Files:**
- Modify: `Desktop Schematics\MainWindow.xaml:129-163`
- Test: `tests\verify_profile_apply_toggles.ps1` (уже зарегистрирован в `tests\run_verify_all.ps1`)

**Interfaces:**
- Consumes: стиль `ProfileApplyIconToggle` и производные стили.category toggles.
- Produces: при `IsEnabled=False` иконка `iconBd` имеет `Opacity=0.45`.

- [ ] **Step 1: RED — расширить харнес**

В `tests\verify_profile_apply_toggles.ps1` добавить `$xaml = try { Src 'MainWindow.xaml' } catch { '' }`, выделить фрагмент от `x:Key="ProfileApplyIconToggle"` до `x:Key="ProfileSchemeIconToggle"` и проверки:
  - `Check ($style -match 'Trigger Property="IsEnabled" Value="False"') 'style.disabledTrigger'`
  - `Check ($style -match 'TargetName="iconBd" Property="Opacity"') 'style.disabledTarget'`
  - `Check ($style -match 'Opacity" Value="0\.45"') 'style.disabledOpacity'`

- [ ] **Step 2: подтвердить RED**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_profile_apply_toggles.ps1'`
Expected: `HARNESS_FAIL=3` ровно по трём новым проверкам.

- [ ] **Step 3: добавить триггер**

В `MainWindow.xaml` внутри `<ControlTemplate.Triggers>` стиля `ProfileApplyIconToggle` после триггера `IsChecked=True` добавить:
```
<Trigger Property="IsEnabled" Value="False">
    <Setter TargetName="iconBd" Property="Opacity" Value="0.45"/>
</Trigger>
```

- [ ] **Step 4: GREEN и проверки**

Run: харнес → `HARNESS_FAIL=0`; `build\build_task12.ps1` → `MSBUILD_EXIT=0`; `tests\verify_csharp_unit.ps1` → `CSHARP_TESTS_FAIL=0`.

- [ ] **Step 5: коммит Task 1**

```bash
git add "Desktop Schematics/MainWindow.xaml" tests/verify_profile_apply_toggles.ps1 docs/superpowers/specs/2026-11-29-profile-apply-toggles-disabled-style-design.md docs/superpowers/plans/2026-11-29-profile-apply-toggles-disabled-style.md
git commit -m "feat: dim unavailable profile apply toggles"
```

### Task 2: Релиз `0.0.19.12b`

- [ ] **Step 1: версии**

UTF8-замена `0.0.19.11b`→`0.0.19.12b` и `0.0.19.11`→`0.0.19.12` в `build\version.txt`, `README_DesktopSchematics.txt`, `installer\DesktopSchematics.iss`, `tests\verify_app_version.ps1`, `tests\verify_installer.ps1`, `tests\verify_independent_types_compat.ps1`, `docs\superpowers\ROADMAP.md`, `docs\superpowers\specs\2026-11-21-data-policy-and-release.md`. Новая секция CHANGELOG перед `0.0.19.11b`. `build\set_version.ps1` → `VERSION=0.0.19.12b`, `ASSEMBLY=0.0.19.12`, `PATCHED=3+1`.

- [ ] **Step 2: сборка и деплой**

`build\build_task12.ps1` → `MSBUILD_EXIT=0`; `build\deploy_restart.ps1` → `hash match: True`; `build\build_installer.ps1` → `DS_0.0.19.12b_setup.exe`; удалить `DS_0.0.19.11b_setup.exe` через `[System.IO.File]::Delete`; `tests\verify_installer.ps1` → `FAIL=0`.

- [ ] **Step 3: граф и финальные проверки**

`graphify-local\run.py update '<root>' --force` через uv-tool python; записать чистый hex из `tests\graph_source_hash.ps1` в `graphify-out\graph_source_hash.txt`; удалить service-файлы; `verify_graph_extractor.ps1` → `HARNESS_FAIL=0`; `verify_app_version.ps1` → `FAIL=0`; агрегатор → только два известных внешних красных.

- [ ] **Step 4: коммит**

`git add -u` + явный add новых доков (НЕ `git add -A`); коммит `release: 0.0.19.12b and disabled profile apply toggle style`; `task-done`.
