# Scheme Picker Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans (inline) to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Вернуть выпадающий список схем рядом с «Схема расположения:» (пункты: `-`, схемы, жирное «Создать»), создавать схему по имени из `RenameDialog`, добавить кнопку «Переименовать» и переименовать «Обновить» в «Текущее».

**Architecture:** Используется существующий стиль `PresetPickerItemStyle` и статическое свойство `PickerCreateText`. Логика пикера складывается в `MainWindow.Scheme.cs`: синхронизация списка через `SchemeStore.LoadAll()`, загрузка схемы в редактор через `SchemeLayout.Load()` (адаптация старого `OpenPresetScheme`), создание из текущих мониторов через `SchemeStore.Save()` + `SchemeLayout.SaveConfig()`. Формат данных не меняется.

**Tech Stack:** WPF / C# 5 / .NET Framework 4.8, классический MSBuild, PowerShell-харнесы.

**Spec:** `docs/superpowers/specs/2026-11-22-scheme-picker-design.md`

## Global Constraints

- C# 5, AnyCPU, `Prefer32Bit=false`; синтаксис C# 6+ запрещён.
- Ответы и UI — только на русском; логи и имена файлов остаются на русском.
- `.ps1` — только ASCII, русские строки через `U()`, без `Format-Table`; tools-gate блокирует подстроку `format` и `Remove-Item -Recurse`.
- Системный `python` битый → `uv run python`; Граф только через uv-tool python.
- GUI-проверка — только после отдельного разрешения пользователя.
- Не трогать `presets\`, `app.*.json`, `windows\`, `events\`, `hotkeys\`; коммит без пользовательских данных.
- Успех харнесов: `HARNESS_FAIL=0`, `FILES=13`, `PRESETS_IDENTICAL=True`, `CSHARP_TESTS_FAIL=0`, `BACKUP_V2_FAIL=0`.
- Мелкая правка версии: `0.0.12b.1`, `ASSEMBLY=0.0.12.1`, установщик `DS_0.0.12b.1_setup.exe`.
- stamp Графа пересчитывать ПОСЛЕДНИМ (после всех правок .cs/.ps1/.md/.iss/.txt).

## Review Focus

- Пустой `schemes\` — пикер содержит только `-` и «Создать», не падает → проверка в Task 1 (guard `LoadAll()`).
- Нет мониторов при выборе «Создать» — `Warn`, без записи файлов → проверка guard в Task 1.
- Пустое имя / дубликат при создании — `RenameDialog` не закрывается → проверка `allowExisting: false` в Task 1.
- Переименование в существующее имя — `Warn`, без порчи файлов → проверка `SchemeStore.Rename` + `IOException` в Task 1.
- Выбор схемы не применяет её к мониторам — в `OpenSchemeInEditor` нет вызова apply → проверка в Task 1.
- Рекурсия `SelectionChanged` — программная установка через `_pickerSync` → проверка в Task 1.
- Индекс вкладки «Схема» = 1 (не 2, как до удаления пресета) → проверка в Task 1.
- Метка `▣` в пунктах пикера — в файлы не пишется; при чтении `SelectedItem` метка снимается через `NameMarks.Strip` → проверка `sp.markInPicker` в Task 1.
- Переименование доступной схемы — диалог с текущим именем без метки, `SchemeStore.Rename` переносит `.cfg`/`.png`/`.shot.txt` → проверка `sp.renameGuards` в Task 1.
- Кнопка «Переименовать» неактивна при `-` и «Создать» (активна только для имени схемы) → проверка `sp.renameEnabled` в Task 1.

---

### Task 1: Харнес пикера (RED)

**Files:**
- Create: `tests/verify_scheme_picker.ps1`
- Modify: `tests/run_verify_all.ps1` (реестр)

**Interfaces:**
- Consumes: реализации из Task 2 и Task 3 (ещё не существуют).
- Produces: проверки `sp.*`, вызываемые полным прогоном.

- [ ] **Step 1: Написать харнес с проверками**

Использовать `. "$PSScriptRoot\Verify-Lib.ps1"`, `Src 'MainWindow.xaml'`, `Src 'MainWindow.Scheme.cs'`, `Src 'MainWindow.xaml.cs'`, `Src 'Settings.cs'`, `Src 'SchemeStore.cs'`. Проверки (примерные имена):
  - `sp.xamlPicker`: XAML содержит `x:Name="SchemePicker"`, `ItemContainerStyle="{StaticResource PresetPickerItemStyle}"`, `SelectionChanged="SchemePicker_SelectionChanged"`.
  - `sp.boldCreate`: XAML содержит `{x:Static local:MainWindow.PickerCreateText}`, а `Settings.cs` содержит `{ "Создать", "Create" }`.
  - `sp.currentLabel`: XAML содержит `Content="Текущее"` у `BtnRefreshScheme`, `Settings.cs` содержит `{ "Текущее", "Current" }`.
  - `sp.handlers`: `MainWindow.Scheme.cs` содержит `void SchemePicker_SelectionChanged`, `void RefreshSchemePicker`, `void OpenSchemeInEditor`, `void CreateSchemeFromCurrentState`.
  - `sp.itemsOrder`: код содержит `SchemePicker.Items.Add("-")` / `Items.Insert(0, "-")`, добавление `PickerCreateText` последним и `SchemeStore.LoadAll()`.
  - `sp.markInPicker`: `RefreshSchemePicker` содержит `NameMarks.SchemeName(` при добавлении пунктов и `NameMarks.Strip(NameMarks.Scheme,` при чтении выбранного имени; `Settings.cs` содержит `public const string Scheme = "\u25A4 "`.
  - `sp.loadNoApply`: `OpenSchemeInEditor` содержит `SchemeLayout.Load` и НЕ содержит `ApplySchemeInBackground` / `ApplyScheme`.
  - `sp.syncFlag`: `MainWindow.xaml.cs` содержит `_pickerSync`, Scheme-файл использует его вокруг программного `SelectedItem`.
  - `sp.tabIndexOne`: `OpenSchemeInEditor` содержит `MainTabs.SelectedIndex = 1`.
  - `sp.createGuards`: `CreateSchemeFromCurrentState` содержит `CaptureAllMonitors()`, проверку `Count == 0`, `new RenameDialog`, `allowExisting: false`, `NameMarks.Scheme`, `SchemeStore.Save` и `SchemeLayout.SaveConfig`.
  - `sp.renameButton`: XAML содержит `x:Name="BtnRenameScheme" Content="Переименовать" Click="BtnRenameScheme_Click"`; `MainWindow.Scheme.cs` содержит `void BtnRenameScheme_Click` и вызов `SchemeStore.Rename`.
  - `sp.renameGuards`: обработчик содержит проверку «не `-` и не `PickerCreateText`», `Warn` и `catch (IOException`.
  - `sp.renameEnabled`: XAML содержит `x:Name="BtnRenameScheme"` с `IsEnabled="False"`; `RefreshSchemePicker` и `SchemePicker_SelectionChanged` содержат `BtnRenameScheme.IsEnabled` с проверкой на `-` и `PickerCreateText`.
  - `sp.nameMarkInDialog`: `CreateSchemeFromCurrentState` и `BtnRenameScheme_Click` передают `prefix: NameMarks.Scheme` в `RenameDialog`.
  - Завершить `Finalize`.

- [ ] **Step 2: Зарегистрировать харнес и запустить RED**

Добавить вызов в `tests/run_verify_all.ps1` после `verify_scheme_picker` рядом с `verify_independent_types_compat.ps1`. Запустить:
`powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_scheme_picker.ps1'`
Expected: несколько `FAIL`, `EXIT=1`.

- [ ] **Step 3: Коммит RED-харнеса**

`git add tests/verify_scheme_picker.ps1 tests/run_verify_all.ps1 && git commit -m "Test: scheme picker harness (RED)."`  
(Коммит RED допустим по правилам проекта; при необходимости объединить с Task 2.)

---

### Task 2: XAML, локализация и переименование кнопки

**Files:**
- Modify: `Desktop Schematics/MainWindow.xaml:281-333` (DockPanel, подпись и кнопка)
- Modify: `Desktop Schematics/Settings.cs` (словарь локализации, рядом с `{ "Создать", "Create" }`)

**Interfaces:**
- Consumes: `PickerCreateText`, `_pickerSync` из `MainWindow.xaml.cs` (уже существуют).
- Produces: `SchemePicker` в XAML; подпись «Текущее».

- [ ] **Step 1: Добавить ComboBox в XAML**

В DockPanel рядом с `<TextBlock Text="Схема расположения:">` добавить `StackPanel DockPanel.Dock="Left" Orientation="Horizontal"` с `ComboBox x:Name="SchemePicker" Width="130" Margin="8,0,8,0" MaxDropDownHeight="320" ItemContainerStyle="{StaticResource PresetPickerItemStyle}" SelectionChanged="SchemePicker_SelectionChanged"` и русским ToolTip про загрузку схемы в-editor без применения; рядом — `Button x:Name="BtnRenameScheme" Content="Переименовать" Click="BtnRenameScheme_Click"`. Стиль `PresetPickerItemStyle` и `PickerCreateText` не менять.

- [ ] **Step 2: Переименовать кнопку и добавить локализацию**

`BtnRefreshScheme Content="Текущее"`. Добавить в `Settings.cs` пары `{ "Текущее", "Current" }`, `{ "Имя схемы", "Scheme name" }`, `{ "Новое имя схемы:", "New scheme name:" }`, `{ "Введите имя схемы.", "Enter a scheme name." }`, `{ "Схема с таким именем уже существует.", "A scheme with this name already exists." }` (если отсутствуют). «Переименовать» уже есть в словаре. Старый обработчик `BtnRefreshScheme_Click` не переименовывать.

- [ ] **Step 3: Проверить харнес (частично зелёный)**

`powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_scheme_picker.ps1'`
Expected: `sp.xamlPicker`, `sp.boldCreate`, `sp.currentLabel`, `sp.renameButton` — `PASS`; остальные — `FAIL`.

- [ ] **Step 4: Коммит**

`git commit -m "Scheme picker: XAML control and Current button label."`

---

### Task 3: Логика пикера

**Files:**
- Modify: `Desktop Schematics/MainWindow.Scheme.cs` (новые методы рядом с `BtnRefreshScheme_Click` / `SaveScheme`)
- Modify: `Desktop Schematics/MainWindow.xaml.cs` (если понадобится хелпер для `_pickerSync`)

**Interfaces:**
- Consumes: `SchemeStore.LoadAll()/Save()`, `SchemeLayout.Load()/SaveConfig()`, `CaptureAllMonitors()`, `EditableMonitor`, `CfgMonitor`, `_pickerSync`, `PickerCreateText` (все существуют).
- Produces: `RefreshSchemePicker()`, `SchemePicker_SelectionChanged`, `OpenSchemeInEditor(Scheme,bool)`, `CreateSchemeFromCurrentState()`.

- [ ] **Step 1: Реализовать `void RefreshSchemePicker()`**

Строит Items: `"-"`, `NameMarks.SchemeName(sc.name)` для каждой схемы из `SchemeStore.LoadAll()`, `PickerCreateText` последним. Устанавливает `SelectedItem` на `editingScheme == null ? "-" : NameMarks.SchemeName(editingScheme.name)` внутри `_pickerSync = true/false`. В конце — `SchemeHint` при необходимости.

- [ ] **Step 1.1: Добавить хелпер получения сырого имени**

`static string RawSchemeName(object selected)` в `MainWindow.Scheme.cs`: если `selected == null` — `null`; иначе `NameMarks.Strip(NameMarks.Scheme, selected.ToString())`. Использовать его во всех обработчиках пикера для получения имени для `SchemeStore.LoadAll()`.

- [ ] **Step 2: Реализовать `void SchemePicker_SelectionChanged(object sender, SelectionChangedEventArgs e)`**

Если `_pickerSync` — выйти. Для `PickerCreateText` — восстановить предыдущий `SelectedItem` и вызвать `CreateSchemeFromCurrentState()`. Для `"-"` — `BtnRefreshScheme_Click(this, null)`. Иначе — `RawSchemeName` → найти `Scheme` по имени через `SchemeStore.LoadAll()` и `OpenSchemeInEditor(sc, false)`.

- [ ] **Step 3: Реализовать `void OpenSchemeInEditor(Scheme s, bool edit)`**

Адаптировать старый `OpenPresetScheme`: `SchemeLayout.Load(s)` → `List<CfgMonitor>`; пустой список → `Warn` + выход; очистить `editorMonitors`, `editorBoxes`, `editorPrimaryBoxes`, `editorPosBoxes`; для каждого `CfgMonitor` создать `MonitorInfo`/`EditableMonitor` (X/Y/Freq/OrientIndex/Primary/Enabled, `CustomName` из `Tools.LoadNames()`); `selectedEm=null`; `RenderScheme()`; `BuildEditorPanel()`; `editingScheme = edit ? s : null`; `suppressNextSchemeAutoRefresh=true`; `showingPresetScheme=true`; `MainTabs.SelectedIndex = 1`. НЕ вызывать apply/изменение мониторов.

- [ ] **Step 4: Реализовать `void CreateSchemeFromCurrentState()`**

`CaptureAllMonitors()`; пусто → `Warn` + выход; `new RenameDialog("", SchemeStore.LoadAll().Select(x=>x.name), Loc.T("Имя схемы"), Loc.T("Новое имя схемы:"), Loc.T("Введите имя схемы."), Loc.T("Схема с таким именем уже существует."), Loc.T("Схема"), allowExisting: false, prefix: NameMarks.Scheme) { Owner = this }`; `ShowDialog() != true` → выход; `created=DateTime.Now.ToString("yyyy-MM-dd HH:mm")`; `order` = количеству существующих; заполнить `List<MonitorRef>` из захваченных мониторов (по образцу `SaveScheme`); `var scheme = new Scheme { name=dlg.Result, created=..., order=..., monitors=refs }`; `SchemeStore.Save(scheme)`; `SchemeLayout.SaveConfig(scheme, SchemeSnapshot())`; `RefreshSchemePicker()`; выбрать `NameMarks.SchemeName(dlg.Result)` внутри `_pickerSync`; `OpenSchemeInEditor(scheme, true)`; `SchemeHint`/`SetStatus`.

- [ ] **Step 5: Реализовать `void BtnRenameScheme_Click(object sender, RoutedEventArgs e)`**

Взять выбранный пункт пикера; если `null`, `"-"`, `PickerCreateText` — `Warn` + выход; `RawSchemeName` → найти `Scheme`; `new RenameDialog(sc.name, SchemeStore.LoadAll().Where(x=>x!=sc).Select(x=>x.name), Loc.T("Имя схемы"), Loc.T("Новое имя схемы:"), Loc.T("Введите имя схемы."), Loc.T("Схема с таким именем уже существует."), Loc.T("Схема"), prefix: NameMarks.Scheme) { Owner = this }`; `ShowDialog() != true` → выход; `SchemeStore.Rename(sc, dlg.Result)` в `try/catch (IOException)` с `Warn`; `RefreshSchemePicker()`; выбрать `NameMarks.SchemeName(dlg.Result)` внутри `_pickerSync`; `LogUi`/`SetStatus`.

- [ ] **Step 6: Вызвать `RefreshSchemePicker()` при входе на вкладку**

В `MainTabs_SelectionChanged` при `SelectedIndex == 1` вызвать `RefreshSchemePicker()` (в дополнение к существующему `BtnRefreshScheme_Click`, если флаги не установлены). Не трогать логику других вкладок.

- [ ] **Step 7: GREEN-проверка и сборка**

`powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_scheme_picker.ps1'` → все `sp.*` PASS, `EXIT=0`.  
`powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'build\build_task12.ps1'` → `MSBUILD_EXIT=0`.

- [ ] **Step 8: Коммит**

`git commit -m "Scheme picker: load, create, rename, sync."`

---

### Task 4: Релиз 0.0.12b.1

**Files:**
- Modify: `build/version.txt`, `CHANGELOG.md`, `HANDOFF.md`, `README_DesktopSchematics.txt`, `installer/DesktopSchematics.iss`, `tests/verify_app_version.ps1`, `tests/verify_installer.ps1`, spec `2026-11-21-data-policy-and-release.md`
- Modify: `docs/superpowers/specs/2026-11-22-scheme-picker-design.md` (если нужно)
- Test: `tests/run_verify_all.ps1`

**Interfaces:**
- Consumes: Task 1–3.
- Produces: релиз `0.0.12b.1`, установщик `DS_0.0.12b.1_setup.exe`.

- [ ] **Step 1: Поднять версию**

Литеральные `.Replace()` `0.0.12b`→`0.0.12b.1`, `0.0.12`→`0.0.12.1` в перечисленных файлах; `build/version.txt`: `VERSION=0.0.12.1`, `SUFFIX=b`, `DATE=22.11.2026`, `ASSEMBLY=0.0.12.1`. Обновить CHANGELOG/санкции: пикер схем, «Текущее». `build\set_version.ps1` — запустить.

- [ ] **Step 2: Сборка, деплой, установщик**

`build_task12.ps1` → `MSBUILD_EXIT=0`; `deploy_restart.ps1` → `hash match: True`; `build_installer.ps1` → `DS_0.0.12b.1_setup.exe`. Обновить SHA256 в HANDOFF.

- [ ] **Step 3: Граф и полный прогон**

Пересобрать Граф, удалить служебные файлы через .NET Delete, пересчитать stamp через `tests/graph_source_hash.ps1` → `graphify-out/graph_source_hash.txt`. Запустить `tests/run_verify_all.ps1`. Expected: `HARNESS_FAIL=0`, `FILES=13`, `PRESETS_IDENTICAL=True`, `SETUP_NAME=DS_0.0.12b.1_setup.exe`, `CSHARP_TESTS_FAIL=0`, `BACKUP_V2_FAIL=0`.

- [ ] **Step 4: Коммит**

`git commit -m "Scheme picker: release 0.0.12b.1, installer DS_0.0.12b.1_setup.exe."`
