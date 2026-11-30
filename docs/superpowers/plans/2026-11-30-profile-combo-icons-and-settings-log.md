# Профиль: значки в комбобоксе и компактные настройки журнала — план реализации

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Вернуть значки в комбобоксы диалога «Профиль», приглушить пункт-категорию, убрать пустое место в «Внешнем виде» и чекбокс журнала, поставить кнопки журнала в одну строку.

**Architecture:** В `ProfileDialog.Fill` шаблон элемента назначается через `ComboBoxItem.ContentTemplate`, поэтому WPF применяет его к готовым контейнерам. В настройках удаляется модель `showLog` из UI-кода, а XAML уплотняется до двух строк кнопок над всегда видимым журналом.

**Tech Stack:** WPF / C# 5 / .NET Framework 4.8, классический MSBuild; харнесы `tests\verify_*.ps1`.

**Spec:** `docs/superpowers/specs/2026-11-30-profile-combo-icons-and-settings-log-design.md`, макеты `docs/prototypes/profile-combo-icons-category-mockup.png`, `docs/prototypes/settings-log-compact-mockup.png`.

## Global Constraints

- C# 5, AnyCPU, `Prefer32Bit=false`; успех сборки = `MSBUILD_EXIT=0`.
- `.ps1` только ASCII; без `Format-Table`; русские строки через `U()` при необходимости.
- `userdata\`, `app.settings.json`, `app.events.json`, `presets.settings.json` не трогать.
- GUI-проверку не проводить без явной команды `GUI`/`GUI N`; кнопку «Применить» не нажимать.
- Текущая версия `0.0.20b`; релиз `0.0.20.1b` (`VERSION=0.0.20.1`, `ASSEMBLY=0.0.20.1`, `SUFFIX=b`).

## Review Focus

- В выпадающем списке у всех реальных названий видны знаки ▣/◆/◧ → `code.contentTemplate`, `xaml.markBinding`.
- Пункт-категория приглушён, но остаётся выбираемым; `Tag` равен `ProfileStore.None` → `code.tagPreserved`, `code.categoryDim`.
- При редактировании профиля выбранное значение не смещается и не дублируется → существующий `verify_profile_combo_items.ps1` и `verify_profile_dialog_compact.ps1`.
- Журнал виден даже если в старом конфиге `showLog=false` → `settings.noVisibilityToggle`.
- Кнопки журнала находятся в одной строке и не перекрывают поле → `settings.buttonsRow`.

---

### Task 1: Значки и приглушённая категория в комбобоксе профиля

**Files:**
- Modify: `Desktop Schematics\ProfileDialog.xaml.cs:107-131`
- Test: `tests\verify_profile_combo_items.ps1`

**Interfaces:**
- Consumes: `DataTemplate` `ProfileItemTemplate` из `ProfileDialog.xaml`, `MarkedName`, `ProfileStore.None`, `FgDim`.
- Produces: каждый `ComboBoxItem` имеет `ContentTemplate`; категория имеет приглушённый `Foreground`.

- [ ] **Step 1: RED — обновить харнес**

В `tests\verify_profile_combo_items.ps1` заменить `Check ($fill -match 'ItemTemplate') 'code.itemTemplate'` на:
```
Check ($fill -match 'ContentTemplate') 'code.contentTemplate'
Check ($fill -notmatch 'box\.ItemTemplate') 'code.noItemTemplate'
Check ($fill -match 'Foreground = dim') 'code.categoryDim'
```
Сохранить остальные проверки без изменений.

- [ ] **Step 2: подтвердить RED**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_profile_combo_items.ps1'`
Expected: `HARNESS_FAIL>0`, падения только по трём новым проверкам.

- [ ] **Step 3: implement**

В `ProfileDialog.Fill` удалить строку `box.ItemTemplate = box.FindResource("ProfileItemTemplate") as DataTemplate;`. Оба `box.Items.Add(...)` создают `ComboBoxItem` с `ContentTemplate = box.FindResource("ProfileItemTemplate") as DataTemplate`, тем же `Content`/`Tag`; у первого элемента сохранить `Foreground = dim`.

- [ ] **Step 4: GREEN и сборка**

Run: харнес → `HARNESS_FAIL=0`.
Run: `build\build_task12.ps1` → `MSBUILD_EXIT=0`.
Run: `tests\verify_csharp_unit.ps1` → `CSHARP_TESTS_FAIL=0`.
Run: `tests\verify_profile_dialog_compact.ps1` → `HARNESS_FAIL=0`.

- [ ] **Step 5: commit**

`git add "Desktop Schematics/ProfileDialog.xaml.cs" tests/verify_profile_combo_items.ps1 docs/superpowers/specs/2026-11-30-profile-combo-icons-and-settings-log-design.md docs/superpowers/plans/2026-11-30-profile-combo-icons-and-settings-log.md`
`git commit -m "fix: restore profile combo icons and dim category"`

### Task 2: Компактные настройки и журнал без чекбокса

**Files:**
- Modify: `Desktop Schematics\MainWindow.xaml:951-1041`
- Modify: `Desktop Schematics\MainWindow.Settings.cs:53-61,107-113,131-159,163-225`
- Modify: `Desktop Schematics\MainWindow.xaml.cs:45-51,102-108`
- Test: `tests\verify_settings_log_compact.ps1` (create, register in `tests\run_verify_all.ps1`)

**Interfaces:**
- Consumes: XAML-элементы `SettingsThemeCombo`, `SettingsLangCombo`, `BtnSettingsOpenLog`, `BtnSettingsClearLog`, `LogBox`.
- Produces: журнал всегда доступен без `SettingsShowLog`; кнопки в горизонтальном `StackPanel`.

- [ ] **Step 1: RED — создать харнес**

`tests\verify_settings_log_compact.ps1` (ASCII, `Verify-Lib`, `Finalize`) загружает `Src 'MainWindow.xaml'`, `Src 'MainWindow.Settings.cs'`, `Src 'MainWindow.xaml.cs'` и проверяет:
```
settings.noShowLogCheckbox  — нет 'SettingsShowLog' в XAML
settings.buttonsRow         — фрагмент от 'BtnSettingsOpenLog' до 'LogLabel' содержит Orientation="Horizontal"
settings.appearanceTight    — фрагмент 'Внешний вид' содержит Padding="12,12,12,8" и Margin="0,0,0,0"
settings.noVisibilityToggle — в .cs нет 'LogBox.Visibility' и 'LogRow.Height'
settings.noModelField       — в MainWindow.xaml.cs нет 'selShowLog'/'baseShowLog'
settings.noApplyWrite       — в MainWindow.Settings.cs нет 'AppUiSettings.ShowLog'
```
Зарегистрировать харнес в `tests\run_verify_all.ps1` рядом с `verify_profile_combo_items.ps1`.

- [ ] **Step 2: подтвердить RED**

Run: новый харнес. Expected: ровно шесть FAIL.

- [ ] **Step 3: XAML**

В блоке «Внешний вид»: `Padding="12,12,12,8"` у Border; у второй строки «Язык» `Margin="0,0,0,0"`. В блоке «Журнал» удалить `CheckBox SettingsShowLog`; обернуть две кнопки в `<StackPanel Orientation="Horizontal" Margin="0,0,0,10">`, первой задать `Margin="0,0,8,0"`, обеим оставить `Width="150"`.

- [ ] **Step 4: код**

Удалить обработчик `SettingsShowLog_Changed`, строки из `RefreshSettingsUi`, `HasPendingChanges`, `UpdatePendingMarkers`, `ApplyPendingSettings`, связанные с `selShowLog`/`baseShowLog`/`AppUiSettings.ShowLog`/видимостью журнала. Удалить поля `selShowLog`/`baseShowLog` и их инициализацию в `MainWindow.xaml.cs`.

- [ ] **Step 5: GREEN и сборка**

Run: харнес → `HARNESS_FAIL=0`; `build\build_task12.ps1` → `MSBUILD_EXIT=0`; `tests\verify_csharp_unit.ps1` → `CSHARP_TESTS_FAIL=0`; `tests\verify_settings_italic.ps1` → `HARNESS_FAIL=0` (при необходимости обновить ожидания под удалённый чекбокс).

- [ ] **Step 6: commit**

`git add "Desktop Schematics/MainWindow.xaml" "Desktop Schematics/MainWindow.Settings.cs" "Desktop Schematics/MainWindow.xaml.cs" tests/verify_settings_log_compact.ps1 tests/run_verify_all.ps1`
`git commit -m "feat: compact settings and always-on log"`

### Task 3: Релиз `0.0.20.1b`

**Files:** version.txt, AssemblyInfo.cs, .iss, README, ROADMAP, spec `2026-11-21-data-policy-and-release.md`, CHANGELOG.md, version-harnesses.

- [ ] **Step 1:** UTF8-безопасная замена `0.0.20b`→`0.0.20.1b` и `0.0.20`→`0.0.20.1` в перечисленных файлах; добавить новую секцию CHANGELOG перед `0.0.20b`.
- [ ] **Step 2:** `build\set_version.ps1` → `VERSION=0.0.20.1b`, `ASSEMBLY=0.0.20.1`, `PATCHED=3+1`; сборка → `MSBUILD_EXIT=0`.
- [ ] **Step 3:** деплой → `hash match: True`; установщик `DS_0.0.20.1b_setup.exe`; удалить `DS_0.0.20b_setup.exe`; `verify_installer.ps1` → `FAIL=0`.
- [ ] **Step 4:** граф через uv-tool python; записать чистый hex; удалить service-файлы; `verify_graph_extractor.ps1` → `HARNESS_FAIL=0`; `verify_app_version.ps1` → `FAIL=0`; агрегатор → только два известных внешних красных.
- [ ] **Step 5:** коммит `release: 0.0.20.1b and profile combo icons with compact settings`; `task-done`.
