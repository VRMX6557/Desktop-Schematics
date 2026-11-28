# Отдельное применение яркости и затемнения — план реализации

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Применять расположение мониторов всегда, а яркость и затемнение — по двум независимым флагам схемы/профиля.

**Architecture:** Флаги `bool?` в `Scheme` и `ProfileBinding` (`null` = применять), значения остаются в `MonitorRef`. Единый путь применения в `App` получает оба флага и вызывает `DisplayService` / `DimOverlayManager` только для включённых. UI — общий стиль ToggleButton-иконок в двух темах.

**Tech Stack:** WPF / C# 5 / .NET Framework 4.8, classical MSBuild, PowerShell-харнесы.

**Spec:** `docs/superpowers/specs/2026-11-28-display-apply-flags-design.md`

## Global Constraints

- Только русский язык интерфейса; `.ps1` — ASCII, без `Format-Table`, русские строки через `U()`.
- C# 5, AnyCPU, `Prefer32Bit=false`; успех сборки = `MSBUILD_EXIT=0`.
- Не трогать `userdata\`, `app.settings.json`, `app.events.json`, не нажимать «Применить» при проверках.
- Старые схемы/профили без новых полей читаются как «применять оба».
- Успех харнесов: `HARNESS_FAIL=0`, все `*_FAIL=0`; деплой только после зелёных харнесов и сборки.

## Review Focus

- Старый профиль без `applyBrightness`/`applyDimming`: яркость и затемнение применяются.
- Выключенная иконка не сбрасывает текущее затемнение/яркость монитора.
- Схема без `brightness`/`dimming` (старый файл): не применять мусорные значения.
- Применение профиля из трея/события/горячей клавиши учитывает флаги профиля.
- Светлая и тёмная темы: иконки видимы и различаются по состоянию.

---

### Task 1: Модель и хранение флагов

**Files:**
- Modify: `Desktop Schematics/Scheme.cs`
- Modify: `Desktop Schematics/SchemeStore.cs:46-68,117-151`
- Modify: `Desktop Schematics/Profiles.cs:11-30`
- Test: `tests/verify_display_flags_model.ps1`

**Interfaces:**
- Produces: `Scheme.applyBrightness`, `Scheme.applyDimming` (`bool?`), `Scheme.ApplyBrightness`, `Scheme.ApplyDimming` (`bool`), `ProfileBinding.applyBrightness`, `ProfileBinding.applyDimming` (`bool?`).

- [ ] **Step 1: Write the failing test** — `tests/verify_display_flags_model.ps1` проверяет: nullable-поля в `Scheme` и `ProfileBinding` (`applyBrightness`, `applyDimming`), хелперы `ApplyBrightness`/`ApplyDimming` с `[ScriptIgnore]`, запись `brightness`/`dimming` и флагов схемы в `SchemeStore.Save`, чтение их в `FromJson` через `TryGetValue`. Русские сообщения через `U()`.
- [ ] **Step 2: Run it** — `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_display_flags_model.ps1'`; ожидается `HARNESS_FAIL>0`.
- [ ] **Step 3: Implement model/storage** — добавить поля и хелперы; в `Save` писать `md["brightness"]`/`md["dimming"]` только при `HasValue`, `d["applyBrightness"]`/`d["applyDimming"]` только при `HasValue`; в `FromJson` разбирать `Convert.ToInt32` и `Convert.ToBoolean`.
- [ ] **Step 4: Run it** — ожидается `HARNESS_FAIL=0`.
- [ ] **Step 5: Commit** — только свои файлы модели/харнесс.

### Task 2: Логика применения в фоне

**Files:**
- Modify: `Desktop Schematics/App.xaml.cs:300-468`
- Modify: `Desktop Schematics/App.xaml.cs:170-235` (горячие клавиши и события)
- Modify: `Desktop Schematics/App.xaml.cs:726-754` (трей-профиль)
- Test: `tests/verify_display_flags_apply.ps1`

**Interfaces:**
- Consumes: флаги из Task 1.
- Produces: `App.ApplyBinding(string,string,string,bool,bool,string,Action<string>)`, `App.ApplySchemeInBackground(Scheme,string,bool,string,string,bool,bool,Action<string>)`, `App.ProfileDisplayFlags(string profileName, out bool brightness, out bool dimming)`.

- [ ] **Step 1: Write the failing test** — харнесс проверяет: новые перегрузки с `applyBrightness`/`applyDimming`, старые перегрузки делегируют `true,true`, копирование `brightness`/`dimming` в рабочую `Scheme`, вызов `DisplayService.SetBrightness` и `DimOverlayManager.Show` внутриConditional, `Dispatcher.Invoke` для overlay, `ProfileDisplayFlags` читает `ProfileStore.Load()` и возвращает `true,true` для отсутствующего/старого профиля.
- [ ] **Step 2: Run it** — ожидается провал.
- [ ] **Step 3: Implement** — добавить перегрузки; в фоновом `Task` после `MonitorService.ApplyScheme(ap)` сопоставить `ap.monitors` с `MonitorService.GetMonitors()` по `monitorId`→`name`→`shortId`; при `applyBrightness` вызывать `DisplayService.SetBrightness(mi, ClampDisplayValue(v))`, при `applyDimming` — `DimOverlayManager.Show(mi, v)` через `Dispatcher.Invoke` (если `Application.Current != null`), затем `UpdateFocused()`. В обработчиках клавиш/событий при `profileMode` брать флаги через `ProfileDisplayFlags`, иначе `true,true`. Для профиля из трея брать флаги из найденного `ProfileBinding`.
- [ ] **Step 4: Run it** — ожидается `HARNESS_FAIL=0`.
- [ ] **Step 5: Commit**.

### Task 3: Переключатели во вкладке «Схемы»

**Files:**
- Modify: `Desktop Schematics/MainWindow.xaml:351-362` (строка применения) и `Window.Resources`
- Modify: `Desktop Schematics/Themes\Dark.xaml`, `Themes\Light.xaml` (кисти выключенного состояния)
- Modify: `Desktop Schematics/MainWindow.Scheme.cs:317-395,1426-1482,1485-1599`
- Test: `tests/verify_display_flags_schemes_ui.ps1`

**Interfaces:**
- Consumes: `Scheme.ApplyBrightness` / `ApplyDimming`.
- Produces: `ToggleButton` `SchemeBrightnessToggle`, `SchemeDimmingToggle`; поля `applyBrightness` / `applyDimming` в `MainWindow`.

- [ ] **Step 1: Write the failing test** — харнесс проверяет наличие двух `ToggleButton` с нужными именами и ToolTip, стиль иконок с `Path`/`CornerRadius`/`IsChecked`-триггерами, кисти в обеих темах, чтение флагов в `OpenSchemeInEditor`, запись в `SaveScheme`, Conditional `DisplayService.SetBrightness` / `DimOverlayManager.Show` в `BtnApplyScheme_Click`, безусловный `UpdateFocused`.
- [ ] **Step 2: Run it** — ожидается провал.
- [ ] **Step 3: Implement** — стиль `DisplayIconToggle` в `Window.Resources` с геометрией солнца/луны и триггерами `IsChecked`/`IsMouseOver`; зеркально в темы добавить `DisplayOffBg/DisplayOffBorder/DisplayOffGlyph`; в `OpenSchemeInEditor` ставить флаги из `s`, в `SaveScheme` — в `target`, обработчики иконок обновляют поля; в `BtnApplyScheme_Click` обернуть цикл яркости и `Show` в проверки флагов, добавить честный статус о не применённых значениях.
- [ ] **Step 4: Run it** — ожидается `HARNESS_FAIL=0`.
- [ ] **Step 5: Commit**.

### Task 4: Переключатели в профилях

**Files:**
- Modify: `Desktop Schematics/MainWindow.xaml:227-248`
- Modify: `Desktop Schematics/ProfileDialog.xaml(.cs)`
- Modify: `Desktop Schematics/MainWindow.Profiles.cs:46-87,215-227,273-299`
- Test: `tests/verify_display_flags_profiles_ui.ps1`

**Interfaces:**
- Consumes: `ProfileBinding.applyBrightness` / `applyDimming`, иконки из Task 3.
- Produces: `ToggleButton` `ProfileBrightnessToggle`, `ProfileDimmingToggle`, чекбоксы диалога `ApplyBrightnessCheck` / `ApplyDimmingCheck`, `ProfileDialog.Result.ApplyBrightness` / `ApplyDimming`.

- [ ] **Step 1: Write the failing test** — харнесс проверяет: две иконки рядом с `BtnProfileApply`, второй ряд чекбоксов в той же рамке, новые поля в `Result`, копирование в `EditProfile` и дубликате, обновление флагов в `ProfileApplyFlag_Changed`, передачу флагов в `App.ApplyBinding` из `ApplyProfile`.
- [ ] **Step 2: Run it** — ожидается провал.
- [ ] **Step 3: Implement** — XAML и обработчики; при выборе профиля ставить `IsChecked` из `p.ApplyBrightness`/`p.ApplyDimming`; в диалоге инициализировать из редактируемого профиля (для нового — `true`); в `ApplyProfile` вызывать перегрузку `ApplyBinding` с флагами.
- [ ] **Step 4: Run it** — ожидается `HARNESS_FAIL=0`.
- [ ] **Step 5: Commit**.

### Task 5: Версия, проверки и релиз

**Files:**
- Modify: `build\version.txt`, `build\version_info.iss` (или актуальный `.iss`), `README_DesktopSchematics.txt`, `docs/superpowers/specs/2026-11-21-data-policy-and-release.md`, ожидания харнесов версии/установщика, `tests\run_verify_all.ps1`, `docs/superpowers/ROADMAP.md`, `docs/superpowers/HANDOFF.md`.
- Test: `tests\run_verify_all.ps1`

- [ ] **Step 1: Update version expectations** — поднять версию по правилам проекта (новая функция → третий компонент `0.0.17b`, `ASSEMBLY=0.0.17`), обновить все ожидания.
- [ ] **Step 2: Run all harnesses** — `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\run_verify_all.ps1'`; ожидается `HARNESS_FAIL=0`, все `*_FAIL=0`.
- [ ] **Step 3: Build and installer** — `build\build_task12.ps1`, `build\build_installer.ps1`; ожидается `MSBUILD_EXIT=0`.
- [ ] **Step 4: Deploy** — `build\deploy_restart.ps1`; ожидается `hash match: True`.
- [ ] **Step 5: Graph and commit** — обновить Граф через uv-tool, сделать коммит своих файлов без пользовательских данных.
