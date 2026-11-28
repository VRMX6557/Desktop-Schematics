# Profile Apply Icons Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Заменить текстовые Apply-флаги «Схема/Значки/Окна» во вкладке «Профили» на синие иконки и адаптировать включённые иконки яркости/затемнения под тёмную тему.

**Architecture:** Кисти иконок объявляются в темах, стили переключателей в `MainWindow.xaml` используют `DynamicResource`; обработчики в `MainWindow.Profiles.cs` пишут те же поля `ProfileBinding`, формат данных не меняется.

**Tech Stack:** WPF / C# 5 / .NET Framework 4.8, классический MSBuild, PowerShell-харнесы.

**Spec:** `docs/superpowers/specs/2026-11-28-profile-apply-icons-design.md`

## Global Constraints

- Ответы и UI только на русском; C# 5, AnyCPU, `Prefer32Bit=false`.
- Не трогать `userdata\`, `app.*.json`; коммитить только свои файлы.
- `.ps1` — только ASCII, русские строки через `U()`, без `Format-Table`.
- Версия `0.0.17.1b`, `ASSEMBLY=0.0.17.1`, установщик `DS_0.0.17.1b_setup.exe`.
- Деплой только после `HARNESS_FAIL=0` и `MSBUILD_EXIT=0`, успех = `hash match: True`.

## Review Focus

- Старые профили без новых полей: `null` должен читаться как «включено» → проверка в `verify_display_flags_model.ps1`.
- Выключенная иконка не должна менять значение монитора → проверки `verify_display_flags_*`.
- Обе темы: тёмная и светлая кисти должны существовать и не подменять тёмную светлыми плашками → новый харнес.
- Харнесы, ожидавшие старые имена CheckBox, должны быть обновлены без потери проверки сохранения флагов → `verify_display_flags_profiles_ui.ps1`.
- GUI-проверка требует отдельного разрешения; «Применить» не нажимать.

---

### Task 1: Кисти иконок и адаптация солнца/луны

**Files:**
- Modify: `Desktop Schematics/Themes/Dark.xaml`
- Modify: `Desktop Schematics/Themes/Light.xaml`
- Modify: `Desktop Schematics/MainWindow.xaml:15-60`
- Test: `tests/verify_profile_apply_icons.ps1`

**Interfaces:**
- Produces: DynamicResource-кисти `DisplaySunBg/DisplaySunBorder/DisplaySunGlyph`, `DisplayMoonBg/DisplayMoonBorder/DisplayMoonGlyph`, `ApplyIconBg/ApplyIconBorder/ApplyIconGlyph`; стили `DisplayIconToggle`, `DisplayMoonIconToggle`, `ProfileApplyIconToggle`.

- [ ] **Step 1: Write the failing test**

Харнес проверяет наличие всех девяти кистей в каждой теме, их hex-значения и отсутствие StaticResource Display* в стилях.

- [ ] **Step 2: Run test to verify it fails**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_profile_apply_icons.ps1'`
Expected: `HARNESS_FAIL>0`.

- [ ] **Step 3: Implement brushes**

Добавить кисти в обе темы, перевести стили в `MainWindow.xaml` на `DynamicResource`, удалить статические определения из Window.Resources.

- [ ] **Step 4: Run test to verify it passes**

Expected: `HARNESS_FAIL=0`.

- [ ] **Step 5: Commit**

`git add` только свои файлы; commit `feat: theme-aware apply icon brushes`.

### Task 2: Иконки вместо чекбоксов в профилях

**Files:**
- Modify: `Desktop Schematics/MainWindow.xaml:301-337`
- Modify: `Desktop Schematics/MainWindow.Profiles.cs:48-111`
- Modify: `tests/verify_display_flags_profiles_ui.ps1`
- Test: `tests/verify_profile_apply_icons.ps1`

**Interfaces:**
- Consumes: кисти и стили из Task 1.
- Produces: ToggleButton `ProfileSchemeToggle`, `ProfileIconsToggle`, `ProfileWindowsToggle`; обработчик `ProfileApplyFlag_Changed` для трёх новых иконок; поля `ProfileBinding` без изменений.

- [ ] **Step 1: Extend the failing test**

Харнес проверяет три ToggleButton, PathGeometry для монитора/сетки/окон, русские ToolTip, отсутствие ApplySchemeCheck/ApplyIconsCheck/ApplyWindowsCheck в apply-рамке.

- [ ] **Step 2: Run test to verify it fails**

Expected: `HARNESS_FAIL>0`.

- [ ] **Step 3: Implement XAML and handlers**

Заменить second-row CheckBox на три ToggleButton в первом ряду; обновить `ProfilesList_SelectionChanged` и `ProfileApplyFlag_Changed`; сохранить копирование флагов в дубликате и редактировании.

- [ ] **Step 4: Run both harnesses**

`verify_profile_apply_icons.ps1` и `verify_display_flags_profiles_ui.ps1` → `HARNESS_FAIL=0` у обоих; сборка `MSBUILD_EXIT=0`.

- [ ] **Step 5: Commit**

commit `feat: icon toggles for profile apply flags`.

### Task 3: Версия и релиз

**Files:**
- Modify: `build/version.txt`, `installer/DesktopSchematics.iss`, `README_DesktopSchematics.txt`, spec релиза, `tests/verify_app_version.ps1`, `tests/verify_installer.ps1`, `tests/verify_independent_types_compat.ps1`, `tests/run_verify_all.ps1`
- Test: `tests/run_verify_all.ps1`

- [ ] **Step 1: Update version expectations to 0.0.17.1b / 0.0.17.1 / DATE=28.11.2026**

- [ ] **Step 2: Run set_version and build**

`MSBUILD_EXIT=0`.

- [ ] **Step 3: Run full harnesses**

`HARNESS_FAIL=0`, `TOTAL=99`, `FILES=19`, `PRESETS_IDENTICAL=True`.

- [ ] **Step 4: Build installer, deploy, rebuild graph, restamp hash**

`DS_0.0.17.1b_setup.exe`, `hash match: True`, граф свежий.

- [ ] **Step 5: Commit**

commit `chore: release 0.0.17.1b`.
