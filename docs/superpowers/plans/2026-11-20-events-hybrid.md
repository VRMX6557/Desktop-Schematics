# События и карточки сценариев: Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Наполнить колонку «События» правилами «системное событие → пресет» и историей срабатываний (вариант А: один список), а карточки двух колонок сделать единообразными через общий стиль.

**Architecture:** Создаётся модель `EventBinding`/`EventRecord` и хранилище `EventStore` в новом `app.events.json`; `EventManager` слушает системные события и через общий `App.ApplyBinding` применяет пресет. UI использует один общий стиль карточки привязки для горячих клавиш и событий; история показывается в том же `ListBox` под правилами.

**Tech Stack:** C# 5, WPF, .NET Framework 4.8, классический MSBuild, AnyCPU, Prefer32Bit=false.

**Spec:**
- `docs/superpowers/specs/2026-11-20-events-hybrid-design.md`
- `docs/superpowers/specs/2026-11-20-hotkey-cards-design.md`

## Global Constraints

- C# 5 / WPF / .NET Framework 4.8 / классический MSBuild, AnyCPU, Prefer32Bit=false.
- `.ps1` только ASCII, без `Format-Table`; для рекурсивного удаления — отдельный `.ps1` с `[System.IO.Directory]::Delete`.
- Не трогать `presets\` (13 файлов), не подписывать скриншоты, не запускать `label_shots.ps1`.
- Не очищать и не перезаписывать `app.settings.json` (там `theme/lang="system"` и реальные привязки; `HotkeyStore.None="-"`, `FromPreset="fromPreset"`).
- Тесты не нажимают «Применить» и не перестраивают мониторы.
- Ответы и UI только на русском; метки ▣/◆ только в UI.
- Сборка: `& 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\MSBuild.exe' 'C:\Users\VRMX\Documents\OpenCode projects\Desktop Schematics\Desktop Schematics\MonitorPresets.csproj' /p:Configuration=Debug /p:Platform=AnyCPU /v:minimal /nologo`.
- `git` в среде нет: вместо commit делать snapshot изменённых файлов в `C:\Users\VRMX\AppData\Local\Temp\opencode\snapshots\<task>\`.

## Review Focus

1. **Цикл «применил → мониторы изменились → событие → применил»** — ожидается подавление event-ов на время применения. Тест в Task 4: `mgr.suppression` проверяет `EventManager.SetApplying(true/false)` и проверку флага в обработчике.
2. **Событие без включённого правила или с чужим типом** — ожидается, что ничего не применяется. Тест в Task 2: `model.enabledFilter`.
3. **Отсутствующий/битый `app.events.json`** — ожидается пустой список без исключения и без записи файла. Тест в Task 2: `store.missingFile`.
4. **Правило ссылается на несуществующий пресет или раскладку** — ожидается пропуск с записью в журнал, без падения. Тест в Task 4: `mgr.unknownPreset`.
5. **Горячая клавиша и событие срабатывают одновременно** — ожидается общий `busy`-guard `ApplyPresetInBackground`. Тест в Task 4: `mgr.sharedApply`.

---

### Task 1: Общий стиль карточки привязки

**Files:**
- Modify: `MonitorPresetsApp/MainWindow.xaml:40-83` (`HotkeyEntryTemplate`, ресурсы)
- Test: `C:\Users\VRMX\AppData\Local\Temp\opencode\verify_card_style.ps1`

**Interfaces:**
- Consumes: текущий `HotkeyEntryTemplate` с `Border x:Name="CardBorder"`, `CheckBox` и `TextBlock x:Name="HotkeyText"`.
- Produces: `x:Key="BindingCardStyle"` (Style TargetType="Border") с триггерами `IsMouseOver` и `enabled=False`; `HotkeyEntryTemplate` использует его через `Style="{StaticResource BindingCardStyle}"`.

- [ ] **Step 1: Write the failing test**

`verify_card_style.ps1` (ASCII, читает `$xaml` из `MainWindow.xaml`):
```powershell
Check ([regex]::IsMatch($xaml, 'x:Key="BindingCardStyle"')) 'style.defined'
Check ([regex]::IsMatch($xaml, 'Style="\{StaticResource BindingCardStyle\}"')) 'style.hotkeyUses'
Check ([regex]::IsMatch($xaml, 'Path=IsMouseOver')) 'style.hoverKept'
Check ([regex]::IsMatch($xaml, 'Binding enabled\}" Value="False"')) 'style.enabledDim'
Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
```

- [ ] **Step 2: Run test to verify it fails**
Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'C:\Users\VRMX\AppData\Local\Temp\opencode\verify_card_style.ps1'`
Expected: FAIL по `style.defined`, `style.hotkeyUses`.

- [ ] **Step 3: Extract the shared Border style**
В `Window.Resources` добавить `Style x:Key="BindingCardStyle" TargetType="Border"` с текущими значениями `Background/BorderBrush/BorderThickness/CornerRadius/Padding/Margin` и единственным `Style.Triggers`-правилом: `DataTrigger Binding="{Binding RelativeSource={RelativeSource AncestorType={x:Type ListBoxItem}}, Path=IsMouseOver}" Value="True"` → `Setter Property="Background" Value="{StaticResource BtnHover}"` (без `TargetName` — в Style он недоступен). `DataTrigger Binding="{Binding enabled}" Value="False"` с `TargetName="HotkeyText"` остаётся в `DataTemplate.Triggers` карточки. В `HotkeyEntryTemplate` заменить набор свойств `Border` на `Style="{StaticResource BindingCardStyle}"`, сохранив `x:Name="CardBorder"`, `CheckBox Click="HotkeyEnabled_Click"` и `HotkeyTooltip`.

- [ ] **Step 4: Run test and build**
Run: тот же харнесс; затем MSBuild из Global Constraints.
Expected: `RESULT=PASS`, `MSBUILD_EXIT=0`.

- [ ] **Step 5: Snapshot**
Скопировать `MainWindow.xaml` в `...\snapshots\task1\`.

---

### Task 2: Модель и хранилище событий

**Files:**
- Create: `MonitorPresetsApp/Events.cs`
- Modify: `MonitorPresetsApp/MonitorPresets.csproj` (добавить `<Compile Include="Events.cs" />`)
- Test: `C:\Users\VRMX\AppData\Local\Temp\opencode\verify_events_model.ps1`

**Interfaces:**
- Consumes: `NameMarks.PresetName`/`IconName`, `Loc.T`, `Tools.WriteTextAtomic`, `Log.Write`.
- Produces:
  - `public class EventBinding { public string type { get; set; } public string preset { get; set; } public string icons { get; set; } public bool enabled { get; set; } [ScriptIgnore] public string Description { get; } }`
  - `public class EventRecord { public string Time { get; set; } public string Type { get; set; } public string Preset { get; set; } public string Result { get; set; } }`
  - `public static class EventStore` с `public const string None="-"`, `FromPreset="fromPreset"`, `public static readonly string[] Types = {"display-change","wake","unlock","device-change","process-start"}`, `Load()`, `Save(List<EventBinding>, List<EventRecord>)`, `Path` (`Tools.Root\app.events.json`), `PresetOf`, `IconOf`, `IsEnabled`, `Validate`.

- [ ] **Step 1: Write the failing test**
```powershell
Check ([regex]::IsMatch($code, 'class EventBinding')) 'model.binding'
Check ([regex]::IsMatch($code, 'class EventRecord')) 'model.record'
Check ([regex]::IsMatch($code, 'class EventStore')) 'model.store'
Check ([regex]::IsMatch($code, 'display-change')) 'model.types'
Check ([regex]::IsMatch($code, 'app\.events\.json')) 'model.separateFile'
Check ([regex]::IsMatch($code, 'Path = Tools\.Root')) 'model.root'
Check ([regex]::IsMatch($code, 'bool IsEnabled\(')) 'model.enabledFilter'
Check ([regex]::IsMatch($code, 'if \(!File\.Exists\(') -and [regex]::IsMatch($code, 'return result')) 'store.missingFile'
Check (-not [regex]::IsMatch($code, 'app\.settings\.json')) 'model.noSettingsWrite'
Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
```
`$code` = содержимое `Events.cs`.

- [ ] **Step 2: Run test to verify it fails**
Expected: FAIL по всем `model.*`.

- [ ] **Step 3: Implement the model**
Реализовать `EventBinding` по образцу `HotkeyBinding` (конструктор задаёт `enabled=true`; `Description` = локальное имя типа + ` · ` + пресет/значки через `NameMarks`). `EventStore.Load()` читает `{rules,history}` через `JavaScriptSerializer`, при отсутствии файла или ошибке возвращает пустые списки; `Save()` пишет через `Tools.WriteTextAtomic` UTF-8 без BOM, history урезается до 20 записей. В `csproj` добавить `<Compile Include="Events.cs" />` сразу после `Services.Store.cs`.

- [ ] **Step 4: Run test and build**
Expected: `RESULT=PASS`, `MSBUILD_EXIT=0`.

- [ ] **Step 5: Snapshot**
Скопировать `Events.cs` и `MonitorPresets.csproj` в `...\snapshots\task2\`.

---

### Task 3: UI колонки «События» и диалог

**Files:**
- Modify: `MonitorPresetsApp/MainWindow.xaml:466-476` (ListBox), `MainWindow.xaml.cs:793-831` (аналог RefreshHotkeys и меню)
- Create: `MonitorPresetsApp/EventDialog.xaml`, `EventDialog.xaml.cs`
- Modify: `MonitorPresetsApp/MainWindow.xaml.cs` (marker class, selector)
- Test: `C:\Users\VRMX\AppData\Local\Temp\opencode\verify_events_ui.ps1`

**Interfaces:**
- Consumes: `BindingCardStyle` (Task 1), `EventBinding`/`EventStore` (Task 2), `Loc.T`, `NameMarks`.
- Produces: `EventCreateMarker`, `EventItemTemplateSelector` (`EntryTemplate`, `HistoryTemplate`, `CreateTemplate`), `RefreshEvents()`, `EventList_PreviewMouseRightButtonUp`, `EventEnabled_Click`, `EventMenuCreate/Edit/Duplicate/Delete_Click`, `EventClearHistory_Click`, `public partial class EventDialog : Window` с `public EventBinding Binding { get; }` и конструктором `EventDialog(EventBinding binding)`.

- [ ] **Step 1: Write the failing test**
```powershell
Check ([regex]::IsMatch($xaml, 'x:Name="EventList"')) 'ui.list'
Check ([regex]::IsMatch($xaml, 'BindingCardStyle')) 'ui.cardStyle'
Check ([regex]::IsMatch($xaml, 'EventCreateTemplate')) 'ui.createTemplate'
Check ([regex]::IsMatch($xaml, 'EventHistoryTemplate')) 'ui.historyTemplate'
Check ([regex]::IsMatch($code, 'void RefreshEvents\(')) 'ui.refresh'
Check ([regex]::IsMatch($code, 'EventList_PreviewMouseRightButtonUp')) 'ui.contextMenu'
Check ([regex]::IsMatch($dialog, 'class EventDialog')) 'ui.dialog'
Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
```

- [ ] **Step 2: Run test to verify it fails**
Expected: FAIL по всем `ui.*`.

- [ ] **Step 3: Implement the UI**
Правая колонка получает `ListBox x:Name="EventList"` с тем же `ItemContainerStyle`, что у `HotkeyList`; `ItemTemplateSelector` выбирает карточку правила (`BindingCardStyle`), строку истории и кнопку «Создать». В `MainWindow.xaml.cs` добавить `EventCreateMarker`, селектор и `RefreshEvents()` (правила + разделитель + до 20 записей истории + маркер). Меню: по правилу — Дублировать/Изменить/Удалить/Включить-Выключить; по пустому месту — Создать/Очистить историю. `EventDialog` создаётся по образцу `HotkeyDialog` (тип события, пресет, значки, чекбокс «Включено», ОК/Отмена, валидация через `EventStore.Validate`). Добавить оба файла диалога в `csproj`.

- [ ] **Step 4: Run test and build**
Expected: `RESULT=PASS`, `MSBUILD_EXIT=0`.

- [ ] **Step 5: Snapshot**
Скопировать `MainWindow.xaml`, `MainWindow.xaml.cs`, `EventDialog.*`, `csproj` в `...\snapshots\task3\`.

---

### Task 4: EventManager и общий путь применения

**Files:**
- Modify: `MonitorPresetsApp/Events.cs` (добавить `EventManager`)
- Modify: `MonitorPresetsApp/App.xaml.cs:54-97` (выделить `ApplyBinding`), `:31-122` (Init/Dispose)
- Test: `C:\Users\VRMX\AppData\Local\Temp\opencode\verify_events_manager.ps1`

**Interfaces:**
- Consumes: `EventBinding`, `EventStore`, `App.ApplyPresetInBackground`, `HotkeyStatus`.
- Produces:
  - `public static bool App.ApplyBinding(string preset, string icons, string sourceLabel, Action<string> status)` — ищет пресет, проверяет раскладку, вызывает `ApplyPresetInBackground`, пишет статус; `false` при неизвестном пресете/раскладке или занятом применении.
  - `public static class EventManager` с `Init(Action<EventBinding> onFired)`, `Reload()`, `Dispose()`, `SetApplying(bool value)`; message-only окно `DesktopSchematics_Events`.

- [ ] **Step 1: Write the failing test**
```powershell
Check ([regex]::IsMatch($code, 'bool ApplyBinding\(')) 'mgr.sharedApply'
Check ([regex]::IsMatch($mgr, 'class EventManager')) 'mgr.class'
Check ([regex]::IsMatch($mgr, 'DesktopSchematics_Events')) 'mgr.hwnd'
Check ([regex]::IsMatch($mgr, 'SetApplying\(')) 'mgr.suppression'
Check ([regex]::IsMatch($mgr, 'WM_DISPLAYCHANGE')) 'mgr.display'
Check ([regex]::IsMatch($mgr, 'PowerModeChanged')) 'mgr.power'
Check ([regex]::IsMatch($mgr, 'SessionSwitch')) 'mgr.session'
Check ([regex]::IsMatch($mgr, 'Process\.GetProcesses\(')) 'mgr.processPoll'
Check ([regex]::IsMatch($mgr, 'IsEnabled')) 'mgr.enabledFilter'
Check ([regex]::IsMatch($mgr, 'Preset not found|Пресет не найден')) 'mgr.unknownPreset'
```

- [ ] **Step 2: Run test to verify it fails**
Expected: FAIL по всем `mgr.*`.

- [ ] **Step 3: Implement the manager**
Выделить из делегата `HotkeyManager.Init` (`App.xaml.cs:54-97`) метод `ApplyBinding` с сигнатурой выше; делегат клавиши вызывает его с `HotkeyStatus`. `EventManager`: message-only `HwndSource` для `WM_DISPLAYCHANGE`/`WM_DEVICECHANGE`, подписки `SystemEvents.DisplaySettingsChanged`, `PowerModeChanged` (только Wake), `SessionSwitch` (только SessionUnlock), `DispatcherTimer` раз в 2 с с `Process.GetProcesses()` для `process-start`. Дебаунс 2 с на тип; `SetApplying(true)` выставляется на время `ApplyPreset` (в `App`/`MainWindow`) и гасит все event-ы. При срабатывании менеджер фильтрует правила по `Type` и `IsEnabled` и вызывает `onFired(b)`; в `App_Startup` делегат вызывает `ApplyBinding(...)`, добавляет `EventRecord` в историю, сохраняет `EventStore` и обновляет `RefreshEvents()`. `Init` в `App_Startup`, `Dispose` в `App_Exit`.

- [ ] **Step 4: Run test and build**
Expected: `RESULT=PASS`, `MSBUILD_EXIT=0`.

- [ ] **Step 5: Snapshot**
Скопировать `Events.cs`, `App.xaml.cs`, `MainWindow.xaml.cs` в `...\snapshots\task4\`.

---

### Task 5: Локализация и итоговая проверка

**Files:**
- Modify: `MonitorPresetsApp/Settings.cs` (словарь `Loc.En`)
- Test: `C:\Users\VRMX\AppData\Local\Temp\opencode\verify_events_localization.ps1`

**Interfaces:**
- Consumes: все предыдущие задачи.
- Produces: ключи `Loc.En` для «Правила», «История», «Очистить историю», «Создать», «Изменить», «Дублировать», «Удалить», «Смена мониторов», «Выход из сна», «Разблокировка», «Устройство», «Запуск процесса».

- [ ] **Step 1: Write the failing test**
```powershell
foreach ($key in @('Правила','История','Очистить историю','Создать','Изменить','Дублировать','Удалить','Смена мониторов','Выход из сна','Разблокировка','Устройство','Запуск процесса')) {
  Check ([regex]::IsMatch($settings, [regex]::Escape('{ "' + $key + '"'))) ('loc.' + $key)
}
Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
```

- [ ] **Step 2: Run test to verify it fails**
Expected: FAIL по缺失 ключам.

- [ ] **Step 3: Add translations**
Добавить пары в `Loc.En` в `Settings.cs` рядом с «Сценарии»/«События»; «Создать»/«Изменить»/«Удалить» переиспользовать, если уже есть.

- [ ] **Step 4: Run all harnesses and build**
Run: `verify_card_style.ps1`, `verify_events_model.ps1`, `verify_events_ui.ps1`, `verify_events_manager.ps1`, `verify_events_localization.ps1`, `verify_hotkey_cards.ps1`, `verify_services_refactor.ps1`, `verify_card_align.ps1`, `verify_presets_unchanged.ps1`, хэш `app.settings.json`, MSBuild.
Expected: все `RESULT=PASS`; `FILES=13`, `PRESETS_IDENTICAL=True`; `MSBUILD_EXIT=0`; hotkeys-привязки в `app.settings.json` прежние.

- [ ] **Step 5: Snapshot and visual check**
Скопировать `Settings.cs` в `...\snapshots\task5\`; деплой `deploy_restart.ps1`, снимок вкладки «Сценарии» через ASCII-скрипт, проверить, что обе колонки отображают карточки и что «Применить» не нажимался.
