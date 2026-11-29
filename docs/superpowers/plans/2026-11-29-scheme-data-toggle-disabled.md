# Отключение переключателей данных схемы Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans (inline) to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Сделать переключатели яркости/затемнения выключенными и неактивными, когда у выбранной схемы нет соответствующих данных, в редакторе схемы, диалоге профиля и на вкладке «Профили».

**Architecture:** Один статический помощник `SchemeDataAvailability` вычисляет доступность из `Scheme.HasBrightnessData`/`HasDimmingData` и выставляет `IsEnabled`/`IsChecked`, не меняя сохранённые флаги. Три поверхности вызывают его в точках выбора схемы; стили добавляют приглушённое состояние `IsEnabled=False`.

**Tech Stack:** WPF, C# 5, .NET Framework 4.8, классический MSBuild, PowerShell-харнесы.

**Spec:** `docs/superpowers/specs/2026-11-29-scheme-data-toggle-disabled-design.md` (утверждено пользователем 29.11.2026), макет `docs/prototypes/scheme-data-toggle-disabled-mockup.png` (утверждён).

## Global Constraints

- C# 5, AnyCPU, `Prefer32Bit=false`, классический MSBuild (не SDK-стиль); синтаксис C# 6+ запрещён.
- Ответы и интерфейс — только на русском; `.ps1` — только ASCII, русские строки через `U()`, без `Format-Table`.
- Не трогать `userdata\`, `app.settings.json`, `app.events.json`, `presets.settings.json`, `events\`, `hotkeys\`; коммит не включает пользовательские данные.
- Не нажимать «Применить» и не перестраивать мониторы во время проверок.
- Харнесы: `tests\verify_*.ps1`, успех — `HARNESS_FAIL=0`; общий прогон допускает только внешние red'ы по userdata.
- Релиз: версия минимум из трёх чисел через точку; мелкая правка увеличивает четвёртый компонент (`0.0.17.26b` → `0.0.17.27b`), `VERSION`/`SUFFIX` слитно, имя установщика `DS_<VERSION><SUFFIX>_setup.exe`.
- После крупных изменений автоматически: версия → сборка → установщик → деплой → граф → коммит. Деплой только после `HARNESS_FAIL=0` и `MSBUILD_EXIT=0`; успех — `hash match: True`.
- `build_installer.ps1` читает версию из корневого `Desktop Schematics.exe`, поэтому запускать **после** деплоя.
- GUI-проверка — только по явной команде `GUI 3`: ровно 3 субагента, навык `impeccable` в Operate, только скриншоты/код, без «Применить», без изменения пользовательских данных.

## Review Focus

- Схема без чисел: оба переключателя выключены и неактивны — проверки `editor.noDataBrightness/noDataDimming`, `dialog.noDataBrightness/noDataDimming`, `profileTab.noDataBrightness/noDataDimming`.
- Схема только с яркостью: ☀ активен, ☾ неактивен — проверки `editor.onlyBrightness*` и `dialog.onlyBrightness*` по коду помощника и вызовов.
- Отсутствие данных не записывается как пользовательский `false` — проверки `editor.noFalseOnNoData`, `dialog.preserveOnNoData`, `profileTab.noFalseOnNoData`.
- Пустой пункт пикера / профиль без схемы: оба переключателя неактивны — проверки `editor.emptySlot`, `dialog.noScheme`, `profileTab.noScheme`.
- Клик по неактивному переключателю не меняет сохранённый флаг — проверки `profileTab.disabledClickIgnored`, `dialog.disabledGuard`, `editor.disabledClickNoWrite`.
- Активные цвета и режим `AppUiSettings.Marks` не меняются — проверки `styles.activeColorsKept`, `styles.disabledTrigger`.

---

### Task 1: Помощник доступности и редактор схемы

**Files:**
- Create: `Desktop Schematics/SchemeDataAvailability.cs`
- Modify: `Desktop Schematics/MainWindow.Scheme.cs` (строки 25–38, 225–271, 355–437, 561–569, 614–628, 1626–1664), `Desktop Schematics/MainWindow.xaml.cs` (конструктор, строки 81–131), `Desktop Schematics/MainWindow.xaml` (стили `DisplayIconToggle`, `DisplayMoonIconToggle`, строки 30–93)
- Test: `tests/verify_scheme_data_toggles.ps1` (создать, первая группа проверок)

**Interfaces:**
- Consumes: `Scheme.HasBrightnessData`, `Scheme.HasDimmingData`, `Scheme.ApplyBrightness`, `Scheme.ApplyDimming` (`Scheme.cs`); `ToggleButton` (`System.Windows.Controls.Primitives`).
- Produces:
  - `public static void SchemeDataAvailability.Apply(ToggleButton toggle, bool hasData, bool savedFlag)` — выставляет `toggle.IsEnabled = hasData`, `toggle.IsChecked = hasData && savedFlag`; не трогает поля `schemeApplyBrightness`/`schemeApplyDimming`.
  - `public static void SchemeDataAvailability.ApplyForScheme(Scheme s, ToggleButton brightness, ToggleButton dimming)` — при `s == null` вызывает `Apply(..., false, true)` для обоих; иначе передаёт `s.HasBrightnessData`/`s.ApplyBrightness` и `s.HasDimmingData`/`s.ApplyDimming`.

- [ ] **Step 1: RED-харнес первой группы**

Создать `tests/verify_scheme_data_toggles.ps1` по образцу `tests/verify_scheme_picker_service_icons.ps1` (ASCII, `Verify-Lib.ps1`, `Src`, `Check`, `Finalize`). Проверки:
`helper.file`, `helper.applySignature` (`static void Apply(ToggleButton toggle, bool hasData, bool savedFlag)`), `helper.applyEnabled`, `helper.applyChecked`, `helper.applyForSchemeSignature`, `helper.nullSchemeDisablesBoth`, `helper.usesSchemeDataFlags`, `editor.constructorInitial`, `editor.openScheme`, `editor.refreshCapture`, `editor.rename`, `editor.duplicate`, `editor.save`, `editor.noFalseOnNoData` (в `Apply` нет присваиваний `schemeApplyBrightness`/`schemeApplyDimming`), `styles.darkSunDisabledTrigger`, `styles.darkMoonDisabledTrigger`, `styles.disabledOpacity` (`Opacity" Value="0.45`), `styles.activeColorsKept` (`DisplaySunBg`, `DisplayMoonBg` на месте).

- [ ] **Step 2: Запустить RED**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_scheme_data_toggles.ps1'`
Expected: `HARNESS_FAIL=15` (минимум — все `helper.*` и `editor.*` красные; `styles.activeColorsKept` зелёный).

- [ ] **Step 3: Реализовать помощника**

Создать `SchemeDataAvailability.cs` с двумя методами точных сигнатур из Interfaces; `using System.Windows.Controls.Primitives;`. Тело определять только из сигнатур и проверок: `IsEnabled`/`IsChecked` в `Apply`, `s == null` → два вызова с `false, true`, иначе — с флагами схемы.

- [ ] **Step 4: Подключить редактор**

В конструкторе `MainWindow()` после `Localizer.Apply(this)` вызвать `ApplyForScheme(null, SchemeBrightnessToggle, SchemeDimmingToggle)`. В `OpenSchemeInEditor` заменить строки 423–424 на `SchemeDataAvailability.ApplyForScheme(s, SchemeBrightnessToggle, SchemeDimmingToggle);` (поля `schemeApplyBrightness/Dimming` из `s.ApplyBrightness/ApplyDimming` оставить). В `BtnRefreshScheme_Click` после очистки `editingScheme = null` вызвать `ApplyForScheme(null, ...)`. В `BtnSchemeRename_Click` и `BtnSchemeDuplicate_Click` после выбора реального item через `IndexOf(saved)` вызвать `ApplyForScheme(sc, ...)` / `ApplyForScheme(copy, ...)`. В `BtnSaveScheme_Click` после `editingScheme = target` вызвать `ApplyForScheme(target, ...)`.

- [ ] **Step 5: Добавить стили неактивного состояния**

В `DisplayIconToggle` и `DisplayMoonIconToggle` (`MainWindow.xaml`) в `ControlTemplate.Triggers` добавить `<Trigger Property="IsEnabled" Value="False"><Setter TargetName="iconBd" Property="Opacity" Value="0.45"/></Trigger>`, не меняя существующие триггеры и цвета.

- [ ] **Step 6: GREEN и коммит**

Run: тот же харнес → `HARNESS_FAIL=0`. Затем:
`git add 'Desktop Schematics/SchemeDataAvailability.cs' 'Desktop Schematics/MainWindow.Scheme.cs' 'Desktop Schematics/MainWindow.xaml.cs' 'Desktop Schematics/MainWindow.xaml' tests/verify_scheme_data_toggles.ps1`
`git commit -m "feat: disable scheme data toggles when data absent (editor)"`

---

### Task 2: Диалог профиля

**Files:**
- Modify: `Desktop Schematics/ProfileDialog.xaml.cs` (строки 24–58, 99–122), `Desktop Schematics/ProfileDialog.xaml` (стили `DisplaySmallSunIconToggle`, `DisplaySmallMoonIconToggle`, строки 11–66); Test: `tests/verify_scheme_data_toggles.ps1` (вторая группа).

**Interfaces:**
- Consumes: `SchemeDataAvailability.Apply(ToggleButton, bool hasData, bool savedFlag)` из Task 1 для схемы с данными; `ApplyForScheme(null, …)` — только для пустой схемы; `SchemeStore.LoadAll()`; `Pick(SchemeList)`; `ProfileStore.None`.
- Produces: приватные поля `bool savedBrightness`, `bool savedDimming` в `ProfileDialog`; приватный `Scheme SchemeFor(string name)`; `ApplyDataToggles()` — доступность из схемы, сохранённый флаг из профиля.

- [ ] **Step 1: RED-проверки второй группы**

Дописать в харнес: `dialog.savedFlagsFields`, `dialog.schemeLookup`, `dialog.applyCall`, `dialog.schemeSelectionChanged`, `dialog.okGuard` (`ApplyBrightnessIcon.IsEnabled`), `dialog.dimmingGuard`, `dialog.noScheme`, `dialog.stylesSunDisabledTrigger`, `dialog.stylesMoonDisabledTrigger`, `dialog.stylesActiveColorsKept`, а после fix-pass — `dialog.usesProfileSavedBrightness`, `dialog.usesProfileSavedDimming`, `dialog.noSchemeFlagOverwrite`, `dialog.savedBrightnessUpdatedOnClick`, `dialog.savedDimmingUpdatedOnClick`.

- [ ] **Step 2: Запустить RED**

Run: тот же харнес → `HARNESS_FAIL=10` (минимум).

- [ ] **Step 3: Реализовать пересчёт в диалоге**

После `List<Scheme> allSchemes = SchemeStore.LoadAll();` сохранить их в приватное поле `Dictionary<string, Scheme>`; добавить `savedBrightness`/`savedDimming`, проинициализировать из `editing` (по умолчанию `true`). После `Fill(SchemeList, ...)` вызвать `ApplyDataToggles()`; подписаться на `SchemeList.SelectionChanged` вторым обработчиком, который тоже вызывает `ApplyDataToggles()`. В `ApplyDataToggles()` для схемы с данными вызывать `SchemeDataAvailability.Apply(ApplyBrightnessIcon, s.HasBrightnessData, savedBrightness)` и `Apply(ApplyDimmingIcon, s.HasDimmingData, savedDimming)` — флаг берётся из профиля, не из схемы. Подписаться на `Click` активных переключателей и обновлять `savedBrightness/savedDimming`, чтобы осознанный выбор сохранялся при смене схемы. В `OkButton_Click` для `ApplyBrightness`/`ApplyDimming` брать `IsChecked == true` только если `IsEnabled`, иначе сохранять `savedBrightness`/`savedDimming`.

- [ ] **Step 4: Добавить стили неактивного состояния диалога**

В оба стиля `ProfileDialog.xaml` добавить такой же `IsEnabled=False`-триггер с `Opacity=0.45`, активные триггеры не трогать.

- [ ] **Step 5: GREEN и коммит**

Run: харнес → `HARNESS_FAIL=0`; `git add 'Desktop Schematics/ProfileDialog.xaml.cs' 'Desktop Schematics/ProfileDialog.xaml' tests/verify_scheme_data_toggles.ps1`; `git commit -m "feat: respect scheme data in profile dialog"`.

---

### Task 3: Вкладка «Профили», релиз и GUI 3

**Files:**
- Modify: `Desktop Schematics/MainWindow.Profiles.cs` (строки 46–61, 80–120), `docs/superpowers/specs/2026-11-29-scheme-data-toggle-disabled-design.md`, `docs/superpowers/ROADMAP.md`, `build/version.txt`, `Desktop Schematics/AssemblyInfo.cs`, `installer/DesktopSchematics.iss`, `README_DesktopSchematics.txt`, харнесы версии/установщика, `.superpowers/sdd/<workspace>/progress.md`.
- Test: `tests/verify_scheme_data_toggles.ps1` (третья группа) + `tests\run_verify_all.ps1`.

**Interfaces:**
- Consumes: `SchemeDataAvailability.Apply` с флагами профиля (Task 1), `ApplyForScheme(null, …)` только для отсутствующей схемы; `ProfileStore.SchemeOf(p)` (`Profiles.cs:90`); `SchemeStore.LoadAll()`.
- Produces: private helper `Scheme SchemeOfProfile(ProfileBinding p)` в `MainWindow.Profiles.cs`; `RefreshProfileDataToggles(ProfileBinding p)` — доступность из схемы, IsChecked из флагов профиля; вызывается также при возврате на вкладку «Профили».

- [ ] **Step 1: RED-проверки третьей группы**

Дописать: `profileTab.schemeLookup`, `profileTab.applyCall`, `profileTab.selectionChanged`, `profileTab.disabledClickIgnored`, `profileTab.noFalseOnNoData`, `profileTab.noScheme`, а после fix-pass — `profileTab.refreshOnTabSwitch`, `profileTab.usesProfileSavedBrightness`, `profileTab.usesProfileSavedDimming`, `profileTab.noSchemeFlagOverwrite`, `profileTab.noSchemeGuard` (вместо `profileTab.applyCall`/`profileTab.noScheme`, закреплявших старый вызов).

- [ ] **Step 2: Запустить RED**

Run: харнес → `HARNESS_FAIL=6` (минимум).

- [ ] **Step 3: Реализовать вкладку**

В `ProfilesList_SelectionChanged` внутри `_suppress` блока после присваивания `IsChecked` вызвать `RefreshProfileDataToggles(p)`. Добавить `SchemeOfProfile` (`ProfileStore.SchemeOf(p)`, `SchemeStore.LoadAll().FirstOrDefault(x => x.name == name)`) и `RefreshProfileDataToggles` (вызов `SchemeDataAvailability.Apply(ProfileBrightnessToggle, s != null && s.HasBrightnessData, p != null && p.ApplyBrightness)` и аналогично для затемнения). В `MainTabs_SelectionChanged` при `SelectedIndex == 0` вызвать `RefreshProfileDataToggles(SelectedProfile)`, чтобы устранить рассинхрон после изменения схемы в редакторе. В `ProfileBrightnessToggle_Click`, `ProfileDimmingToggle_Click` и в ветке brightness/dimming обработчика `ProfileApplyFlag_Changed` добавить проверку `IsEnabled` перед записью в `p.applyBrightness/applyDimming`; остальные сохранения (`ProfileStore.Save`) оставить.

- [ ] **Step 4: GREEN и полный прогон**

Run: `tests\verify_scheme_data_toggles.ps1` → `HARNESS_FAIL=0`; `tests\run_verify_all.ps1` → только ожидаемые внешние userdata red'ы, `FILES=19`, `SETUP_NAME=DS_0.0.17.27b_setup.exe`.

- [ ] **Step 5: Версия и релиз**

`0.0.17.26b` → `0.0.17.27b`, `ASSEMBLY=0.0.17.27`, BUILD_DATE=29.11.2026 во всех 11 файлах; `build\set_version.ps1`; `build\build_task12.ps1` → `MSBUILD_EXIT=0`; `build\deploy_restart.ps1` → `hash match: True`; затем `build\build_installer.ps1` → `SETUP_EXIT=0`, `DS_0.0.17.27b_setup.exe`; удалить stale-установщик через `[System.IO.File]::Delete`; граф через uv-tool python → `GRAPH_EXIT=0`, записать чистый хэш в `graphify-out/graph_source_hash.txt`, служебные файлы удалить.

- [ ] **Step 6: Коммит и GUI 3**

Коммит без пользовательских данных. Затем по уже данной команде `GUI 3`: снять свежие скриншоты трёх поверхностей (editor, profile dialog, profiles tab) через `System.Drawing.CopyFromScreen`, запустить ровно 3 субагентов с `impeccable`/Operate (визуальная точность по макету; содержимое/логика; доступность), без «Применить», без изменения данных. Свести findings в леджер workspace; P0 исправить до принятия.

## Self-Review

- Spec coverage: все три поверхности, источник истины, сохранение флагов, стили, макет и ограничения покрыты задачами 1–3.
- Review Focus: каждый из пяти рисков закреплён проверкой в задаче, владеющей кодом.
- Типы/сигнатуры: `Apply`/`ApplyForScheme`, `SchemeOfProfile`, `RefreshProfileDataToggles`, `savedBrightness`/`savedDimming` определены в Interfaces и используются те же имена в шагах.
- Пропорция: план короче кода, тела методов не переписаны, только сигнатуры и точки вызова.
