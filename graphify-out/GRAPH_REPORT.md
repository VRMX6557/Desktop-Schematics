# Graph Report - Desktop Schematics  (2026-11-22)

## Corpus Check
- 148 files · ~103,602 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 30 file(s) not represented in the graph (top: .dll 23, .exe 4, (none) 2)

## Summary
- 1702 nodes · 3953 edges · 145 communities (67 shown, 78 thin omitted)
- Extraction: 91% EXTRACTED · 9% INFERRED · 0% AMBIGUOUS · INFERRED: 359 edges (avg confidence: 0.9)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `9bfbdde4`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- IntPtr
- PresetDialog
- MainWindow.xaml.cs
- List
- Hotkey docs: dialog and icons
- Window
- [General]
- HotkeyDialog
- WindowPickerDialog
- WindowLayout
- EventBinding
- Loc.T
- App
- MainWindow.Warn
- Tools
- Tasks 4–9: шесть изолированных детекторов (параллельная фаза)
- Dark.xaml
- Light.xaml
- DesktopCapture
- EventTriggers.IsTrue
- Hotkey design docs
- Scheme and snap docs
- Window
- EventManager
- TextBlock
- BackupService
- Deferred settings docs
- Settings tab docs
- DesktopCapture.PhysicalMonitorRects
- HotkeyManager
- [Monitor0]
- PresetDialog.BtnSave_Click
- PreviewCanvas
- ResourceDictionary
- [Setup]
- AppUiSettings
- Новые триггеры событий — дизайн
- Ellipse
- Review Focus
- ShotViewer
- run.py
- Решение
- MainWindow.BuildEditorPanel
- EventDialog
- MainTabs
- EventDialog.BuildParam
- ImportDialog.ImportDialog
- Удаление существующих триггеров событий — короткий дизайн
- Решение
- EventRecord
- PresetStore
- Border
- Дизайн: единицы простоя и отступы редакторов событий
- AGENTS.md — проект Desktop Schematics
- EventDialog.DigitOnly_PreviewTextInput
- IconPreviewImage
- CheckBox
- MainWindow
- Подменю «Пресеты» в трее — короткий дизайн
- AddTimeButton
- EnabledCheck
- ComboBox
- Localizer.Apply
- TimeList
- Дизайн: колонка «События» (вкладка «Сценарии»)
- LogBox
- MainWindow.ApplyPendingSettings
- IconLayoutStore
- HotkeyBinding
- ListBox
- События и карточки сценариев: Implementation Plan
- Log.Write
- DelayLabel
- Preset
- NameMarks.PresetName
- WindowEntryDto
- Verify-Lib.ps1
- AppSettings
- ErrorText
- [DesktopOK]
- Type
- Review Focus
- DetailsPanel
- Автоматическое восстановление касания мониторов — короткий дизайн
- Вертикальные разграничители колонок в диалоге «Выбор окон»
- Автоматическое восстановление касания мониторов — план реализации
- EnumWindowsProc

## God Nodes (most connected - your core abstractions)
1. `MainWindow` - 184 edges
2. `Window` - 104 edges
3. `EventBinding` - 45 edges
4. `ShotViewer` - 44 edges
5. `BackupService` - 41 edges
6. `WindowLayoutStore` - 41 edges
7. `Preset` - 40 edges
8. `App` - 37 edges
9. `MonitorPresets` - 36 edges
10. `MonitorService` - 36 edges

## Surprising Connections (you probably didn't know these)
- `Task 3: Каркас вычислителя условий и регистрация файлов в csproj` --references--> `EventBinding`  [INFERRED]
  docs/superpowers/plans/2026-11-20-new-event-triggers.md → Desktop Schematics/Events.cs
- `Не делаем` --references--> `DesktopCapture`  [INFERRED]
  docs/superpowers/specs/2026-11-21-screenshot-settings-design.md → Desktop Schematics/Services.Capture.cs
- `Task 2: Модель и хранилище событий` --references--> `EventBinding`  [INFERRED]
  docs/superpowers/plans/2026-11-20-events-hybrid.md → Desktop Schematics/Events.cs
- `Task 3: UI колонки «События» и диалог` --references--> `EventBinding`  [INFERRED]
  docs/superpowers/plans/2026-11-20-events-hybrid.md → Desktop Schematics/Events.cs
- `Task 4: EventManager и общий путь применения` --references--> `EventBinding`  [INFERRED]
  docs/superpowers/plans/2026-11-20-events-hybrid.md → Desktop Schematics/Events.cs

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **Deferred settings apply flow** — docs_superpowers_plans_2026_11_20_settings_apply_pending_state, docs_superpowers_plans_2026_11_20_settings_apply_has_pending_changes, docs_superpowers_plans_2026_11_20_settings_apply_update_pending_markers, docs_superpowers_plans_2026_11_20_settings_apply_apply_pending_settings, docs_superpowers_plans_2026_11_20_settings_apply_dirty_markers [EXTRACTED 1.00]
- **Hotkey binding application flow** — docs_superpowers_plans_2026_11_19_hotkeys_hotkey_binding, docs_superpowers_plans_2026_11_19_hotkeys_hotkey_store, docs_superpowers_plans_2026_11_19_hotkeys_hotkey_manager, docs_superpowers_specs_2026_11_19_hotkeys_design_apply_preset_in_background, docs_superpowers_plans_2026_11_19_hotkeys_hotkey_dialog [EXTRACTED 1.00]
- **Icon operations in the Presets tab** — docs_superpowers_plans_2026_11_19_icon_buttons_btn_icons_apply, docs_superpowers_specs_2026_11_19_icon_buttons_design_btn_icons_load, docs_superpowers_plans_2026_11_19_icon_buttons_icon_layout_store, docs_superpowers_specs_2026_11_19_icon_buttons_design_icon_sidecars [EXTRACTED 1.00]

## Communities (145 total, 78 thin omitted)

### Community 1 - "IntPtr"
Cohesion: 0.15
Nodes (8): WindowInfo, WindowLayoutStore, Dir, MonitorInfo, NativePoint, NativeRect, Path, WindowPlacement

### Community 2 - "PresetDialog"
Cohesion: 0.13
Nodes (15): ImportDialog, Selected, BtnCancel, BtnSave, DesktopOkBox, ExtendFirstBox, MonList, NameBox (+7 more)

### Community 4 - "List"
Cohesion: 0.07
Nodes (24): MonitorInfo, Header, OrientIndex, Summary, MonitorService, StateCheck, CfgMonitor, PresetLayout (+16 more)

### Community 5 - "Hotkey docs: dialog and icons"
Cohesion: 0.08
Nodes (31): FromPreset / None constants, IconCombo, IconLayoutStore.List, verify_hotkey_dialog_two_choices.ps1, BtnIconsApply_Click, DesktopOkLoad, IconLayoutStore, Icon library (IconList) (+23 more)

### Community 6 - "Window"
Cohesion: 0.07
Nodes (48): EventTypeName, HotkeyTooltip, DisplayName, enabled, Info, IsMouseOver, Preset, Result (+40 more)

### Community 7 - "[General]"
Cohesion: 0.09
Nodes (22): AlwaysOnTop, AlwaysOnTopMonitorPreview, AutoRefresh, CopySetMonitorsMode, DrawCursorPreview, HideInactiveMonitors, LoadConfigUseMonitorID, LoadConfigUseSerialNumber (+14 more)

### Community 8 - "HotkeyDialog"
Cohesion: 0.09
Nodes (15): BtnCancel, BtnOk, ComboText, ErrorText, IconCombo, PresetCombo, Window, HotkeyDialog (+7 more)

### Community 9 - "WindowPickerDialog"
Cohesion: 0.07
Nodes (25): Monitor, Proc, Selected, Title, bd, BtnCancel, BtnOk, ModeCombo (+17 more)

### Community 10 - "WindowLayout"
Cohesion: 0.13
Nodes (9): WindowDataDto, layouts, WindowEntry, WindowLayout, WindowLayoutDto, mode, name, savedAt (+1 more)

### Community 11 - "EventBinding"
Cohesion: 0.18
Nodes (9): EventBinding, delay, Description, enabled, icons, param, preset, type (+1 more)

### Community 12 - "Loc.T"
Cohesion: 0.14
Nodes (4): PickerCreateText, RenameDialog, Result, UI — вкладка «Сценарии», правая колонка (`MainWindow.xaml` 466-476)

### Community 13 - "App"
Cohesion: 0.06
Nodes (16): Application, App, Global Constraints, Self-Review (заполняется автором плана), Подменю «Значки» и «Окна» в меню трея — план реализации, Global Constraints, Review Focus, Task 1: RED-харнесс для подменю «Пресеты» (+8 more)

### Community 15 - "Tools"
Cohesion: 0.13
Nodes (9): Tools, Dok, EventsDir, HotkeysDir, Mmt, PresetFilesDir, PresetsDir, SettingsPath (+1 more)

### Community 16 - "Tasks 4–9: шесть изолированных детекторов (параллельная фаза)"
Cohesion: 0.16
Nodes (10): IdleTrigger, LASTINPUTINFO, Task 10: Общая верификация фазы детекторов, Task 4: `EventTriggers.Schedule.cs` — расписание, Task 5: `EventTriggers.Idle.cs` — простой, Task 6: `EventTriggers.Power.cs` — питание, Task 7: `EventTriggers.Monitor.cs` — конкретный монитор, Task 8: `EventTriggers.Foreground.cs` — приложение в фокусе (+2 more)

### Community 19 - "DesktopCapture"
Cohesion: 0.14
Nodes (4): Структура, DesktopCapture, EnumMonitorProc, EnumWindowsProc

### Community 20 - "EventTriggers.IsTrue"
Cohesion: 0.19
Nodes (5): ForegroundTrigger, MonitorTrigger, EventTriggers, PowerTrigger, ScheduleTrigger

### Community 21 - "Hotkey design docs"
Cohesion: 0.25
Nodes (11): AppSettings.Hotkeys, HotkeyBinding, HotkeyDialog, HotkeyManager, HotkeyStore, MOD_NOREPEAT / WM_HOTKEY dedupe, Scenarios tab (Сценарии), app.settings.json hotkeys key (+3 more)

### Community 22 - "Scheme and snap docs"
Cohesion: 0.22
Nodes (11): RenderScheme, SchemeCanvas, Scheme panning, schemePanX / schemePanY, FinishDrag, No gaps / no overlaps invariant, RectFits, SnapToggle (+3 more)

### Community 23 - "Window"
Cohesion: 0.17
Nodes (19): DelayPanel, ForegroundCombo, ForegroundModeCombo, ForegroundPanel, IconCombo, IdlePanel, MonitorCombo, MonitorPanel (+11 more)

### Community 24 - "EventManager"
Cohesion: 0.24
Nodes (3): EventManager, Task 11: `EventManager` — таймер, состояния, задержка B, гейтирование, `Events.cs`

### Community 25 - "TextBlock"
Cohesion: 0.17
Nodes (13): Description, EventText, HotkeyText, IconDetails, IconPreviewHint, LogLabel, PreviewHint, SchemeHint (+5 more)

### Community 26 - "BackupService"
Cohesion: 0.06
Nodes (22): BackupService, BackupManifest, checksums, created, events, hotkeys, presets, settings (+14 more)

### Community 27 - "Deferred settings docs"
Cohesion: 0.31
Nodes (9): ApplyPendingSettings, BtnSettingsApply, Dirty markers (Accent), HasPendingChanges, Pending settings state, RebuildUiPublic, SettingsThemeCombo / SettingsLangCombo, UpdatePendingMarkers (+1 more)

### Community 28 - "Settings tab docs"
Cohesion: 0.32
Nodes (8): AppUiSettings, Loc.En localization, NameMarks / Marks, RebuildUi tab restoration, ShowLog, app.ui.settings.json, NameMarks, Settings tab (fifth tab)

### Community 29 - "DesktopCapture.PhysicalMonitorRects"
Cohesion: 0.16
Nodes (8): DesktopRect, Height, Width, DisplayDevices, DisplayModes, NativeDisplay, DEVMODE, DISPLAY_DEVICE

### Community 30 - "HotkeyManager"
Cohesion: 0.18
Nodes (7): HotkeyManager, Task 4: EventManager и общий путь применения, Локализация, Модель и хранилище — новый файл `Events.cs`, Общий путь применения, Решение: как это строится, Слушатель событий — новый файл `Events.cs` / `EventManager.cs`

### Community 31 - "[Monitor0]"
Cohesion: 0.15
Nodes (12): BitsPerPixel, DisplayFlags, DisplayFrequency, DisplayOrientation, Height, MonitorID, Name, PositionX (+4 more)

### Community 33 - "PreviewCanvas"
Cohesion: 0.67
Nodes (3): PreviewCanvas, SchemeCanvas, Canvas

### Community 34 - "ResourceDictionary"
Cohesion: 0.09
Nodes (25): HasItems, IsDropDownOpen, IsReadOnly, IsSubmenuOpen, ViewportSize, arrow, bd, box (+17 more)

### Community 35 - "[Setup]"
Cohesion: 0.08
Nodes (23): if CurPageID, if CurUninstallStep, [Code], [Dirs], [Files], [Icons], [Setup], [Tasks] (+15 more)

### Community 36 - "AppUiSettings"
Cohesion: 0.14
Nodes (15): AppUiSettings, ForbidScreenshots, Marks, RunInBackground, ShowLog, Global Constraints, Настройки скриншотов Implementation Plan, Намерение (+7 more)

### Community 37 - "Новые триггеры событий — дизайн"
Cohesion: 0.14
Nodes (13): Антицели, Архитектура детекции, Намерение, Не цели, Новые триггеры событий — дизайн, Ограничения, Подходы, Почему (+5 more)

### Community 38 - "Ellipse"
Cohesion: 0.13
Nodes (15): AutostartApplied, AutostartDirty, BackgroundApplied, BackgroundDirty, ForbidScreenshotsApplied, ForbidScreenshotsDirty, LangApplied, LangDirty (+7 more)

### Community 39 - "Review Focus"
Cohesion: 0.22
Nodes (8): Global Constraints, Review Focus, Task 14: История — поле `Param` в записи и дедупликация, Task 15: Интеграция, полный прогон, деплой, Task 1: Модель правила — `param`, `delay`, шесть типов, валидация, Task 2: Локализация новых типов и редакторов, Task 3: Каркас вычислителя условий и регистрация файлов в csproj, Новые триггеры событий — Implementation Plan

### Community 40 - "ShotViewer"
Cohesion: 0.08
Nodes (8): ShotViewer, CompareShot, Category, DisplayName, Name, Path, MonitorColumn, ColumnDefinition

### Community 42 - "Решение"
Cohesion: 0.29
Nodes (7): UI (`EventDialog.xaml`, `EventDialog.xaml.cs`), Вычислитель условий (новый файл `EventTriggers.cs`, добавить в `csproj`), Главное окно (`MainWindow.xaml.cs`), Локализация (`Settings.cs`), Менеджер (`Events.cs`, `EventManager`), Решение, Харнессы (`Temp\opencode`)

### Community 43 - "MainWindow.BuildEditorPanel"
Cohesion: 0.16
Nodes (7): EditableMonitor, Review Focus, Task 1: RED-харнесс проверки связности схемы, Task 2: GREEN — реализация автоисправления, Task 3: Проверки и деплой, Решение, Что найдено в коде

### Community 46 - "EventDialog.BuildParam"
Cohesion: 0.16
Nodes (12): Global Constraints, Review Focus, Task 1: UI «Простого» и отступы редакторов, Task 2: Локализация новых подписей, Task 3: Полная верификация, Единицы простоя и отступы редакторов — Implementation Plan, Task 12: Диалог правила — типизированные редакторы и задержка, Code-behind (`EventDialog.xaml.cs`) (+4 more)

### Community 47 - "ImportDialog.ImportDialog"
Cohesion: 0.50
Nodes (3): LogRow, PreviewRow, RowDefinition

### Community 48 - "Удаление существующих триггеров событий — короткий дизайн"
Cohesion: 0.14
Nodes (13): `EventDialog.xaml.cs`, `MainWindow.xaml.cs`, `Settings.cs`, Антицели, Намерение, Не цели, Ограничения, Подходы (+5 more)

### Community 50 - "Решение"
Cohesion: 0.18
Nodes (10): 1. Граница данных, 2. Версия, 3. Свежесть бинарников, 4. Харнессы в репозитории, 5. Локализация и XAML, Намерение, Ограничения, Политика данных и релиз (+2 more)

### Community 51 - "EventRecord"
Cohesion: 0.12
Nodes (15): EventRecord, Param, Preset, Result, Time, Type, EventStore, EventFile (+7 more)

### Community 53 - "Border"
Cohesion: 0.50
Nodes (4): bd, CardBorder, DetailsBorder, Border

### Community 54 - "Дизайн: единицы простоя и отступы редакторов событий"
Cohesion: 0.22
Nodes (8): Approaches, Goals, Non-goals, Дизайн: единицы простоя и отступы редакторов событий, Намерение, Ограничения, Текущее состояние, Что остаётся исполнителю

### Community 55 - "AGENTS.md — проект Desktop Schematics"
Cohesion: 0.25
Nodes (7): AGENTS.md — проект Desktop Schematics, Жёсткие запреты, Полезные детали, Рабочий процесс (важно), Сборка, Что это, Язык

### Community 56 - "EventDialog.DigitOnly_PreviewTextInput"
Cohesion: 0.32
Nodes (6): DelayBox, HourCombo, IdleTextBox, MinuteCombo, PowerPercentBox, TextBox

### Community 57 - "IconPreviewImage"
Cohesion: 0.67
Nodes (3): IconPreviewImage, WindowPreviewImage, Image

### Community 58 - "CheckBox"
Cohesion: 0.22
Nodes (9): ApplyWithIconsCheck, SettingsAutostart, SettingsBackground, SettingsForbidScreenshots, SettingsMarks, SettingsShowLog, ShowLabelsCheck, SnapToggle (+1 more)

### Community 59 - "MainWindow"
Cohesion: 0.07
Nodes (8): MainWindow, SelectedEvent, SelectedHotkey, SelectedIcon, PreviewLabels, Selected, SelectedWindow, SelectedRunInBackground

### Community 60 - "Подменю «Пресеты» в трее — короткий дизайн"
Cohesion: 0.25
Nodes (7): Намерение, Не делаем, Ограничения, Подменю «Пресеты» в трее — короткий дизайн, Подход, Проверка, Цели

### Community 61 - "AddTimeButton"
Cohesion: 0.40
Nodes (4): AddTimeButton, BtnCancel, BtnOk, Button

### Community 63 - "ComboBox"
Cohesion: 0.40
Nodes (5): IconPresetPicker, PresetPicker, SettingsLangCombo, SettingsThemeCombo, ComboBox

### Community 64 - "Localizer.Apply"
Cohesion: 0.09
Nodes (20): EventItemTemplateSelector, CreateTemplate, EntryTemplate, HistoryTemplate, HotkeyCreateMarker, HotkeyItemTemplateSelector, CreateTemplate, EntryTemplate (+12 more)

### Community 66 - "Дизайн: колонка «События» (вкладка «Сценарии»)"
Cohesion: 0.20
Nodes (9): Анти-цели, Дизайн: колонка «События» (вкладка «Сценарии»), Мои решения (можно поправить), Намерение и почему, Не-цели, Ограничения, Подходы (рассмотрены), Цели (+1 more)

### Community 68 - "MainWindow.ApplyPendingSettings"
Cohesion: 0.20
Nodes (11): Review Focus, Task 1: RED-харнесс и регистрация, Task 2: GREEN — модель, UI, guards, удаление, Task 3: проверки и деплой, Global Constraints, Review Focus, Task 1: RED-харнесс, Task 2: GREEN-реализация и проверки (+3 more)

### Community 71 - "HotkeyBinding"
Cohesion: 0.16
Nodes (8): HotkeyBinding, combo, Description, enabled, icons, preset, HotkeyStore, Marker

### Community 72 - "ListBox"
Cohesion: 0.33
Nodes (6): EventList, HotkeyList, IconList, PresetList, WindowList, ListBox

### Community 73 - "События и карточки сценариев: Implementation Plan"
Cohesion: 0.25
Nodes (7): EventCreateMarker, Global Constraints, Review Focus, Task 1: Общий стиль карточки привязки, Task 3: UI колонки «События» и диалог, Task 5: Локализация и итоговая проверка, События и карточки сценариев: Implementation Plan

### Community 76 - "Preset"
Cohesion: 0.18
Nodes (11): Preset, created, desktopok, DisplayName, extendFirst, iconLayout, iconsSaved, Info (+3 more)

### Community 77 - "NameMarks.PresetName"
Cohesion: 0.20
Nodes (10): IconItem, DisplayName, Name, Saved, WindowItem, DisplayName, Name, Saved (+2 more)

### Community 78 - "WindowEntryDto"
Cohesion: 0.18
Nodes (11): WindowEntryDto, height, maximized, minimized, monitor, path, proc, title (+3 more)

### Community 92 - "AppSettings"
Cohesion: 0.31
Nodes (7): AppSettings, EffectiveLang, EffectiveTheme, English, Hotkeys, Lang, Theme

### Community 108 - "ErrorText"
Cohesion: 0.67
Nodes (3): ErrorText, TimeErrorText, TextBlock

### Community 135 - "Review Focus"
Cohesion: 0.29
Nodes (6): Global Constraints, Review Focus, Task 1: RED-харнесс разграничителей, Task 2: GREEN — XAML, Task 3: проверки, деплой, Граф, коммит, Разграничители колонок в «Выборе окон» Implementation Plan

### Community 136 - "DetailsPanel"
Cohesion: 0.67
Nodes (3): DetailsPanel, EditorList, StackPanel

### Community 137 - "Автоматическое восстановление касания мониторов — короткий дизайн"
Cohesion: 0.33
Nodes (5): Автоматическое восстановление касания мониторов — короткий дизайн, Намерение, Оговорки, Подход, Проверка

### Community 138 - "Вертикальные разграничители колонок в диалоге «Выбор окон»"
Cohesion: 0.33
Nodes (5): Вертикальные разграничители колонок в диалоге «Выбор окон», Намерение, Ограничения, Подходы, Решение

## Knowledge Gaps
- **170 isolated node(s):** `ListBox`, `Label`, `CheckBox`, `Binding`, `type` (+165 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 614 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **78 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `MainWindow` connect `MainWindow` to `RoutedEventArgs`, `PresetDialog`, `MainWindow.xaml.cs`, `ShotViewer.ShotViewer`, `List`, `Window`, `HotkeyDialog`, `EventBinding`, `Loc.T`, `App`, `MainWindow.Warn`, `Tools`, `HotkeyManager`, `PresetDialog.BtnSave_Click`, `ShotViewer`, `MainWindow.BuildEditorPanel`, `EventDialog`, `MainWindow.ApplyPendingSettings`, `HotkeyBinding`, `Preset`, `NameMarks.PresetName`?**
  _High betweenness centrality (0.204) - this node is a cross-community bridge._
- **Are the 5 inferred relationships involving `MainWindow` (e.g. with `App.ShowMain()` and `Task 4: EventManager и общий путь применения`) actually correct?**
  _`MainWindow` has 5 INFERRED edges - model-reasoned connections that need verification._
- **What connects `ListBox`, `Label`, `CheckBox` to the rest of the system?**
  _170 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `RoutedEventArgs` be split into smaller, more focused modules?**
  _Cohesion score 0.1380952380952381 - nodes in this community are weakly interconnected._
- **Why does `Window` connect `Window` to `RoutedEventArgs`, `PreviewCanvas`, `LogBox`, `Ellipse`, `DetailsPanel`, `ListBox`, `MainTabs`, `ImportDialog.ImportDialog`, `Border`, `TextBlock`, `CheckBox`, `MainWindow`, `IconPreviewImage`, `ComboBox`?**
  _High betweenness centrality (0.106) - this node is a cross-community bridge._
- **Should `IntPtr` be split into smaller, more focused modules?**
  _Cohesion score 0.14761904761904762 - nodes in this community are weakly interconnected._
- **Why does `EventDialog` connect `EventDialog` to `RoutedEventArgs`, `TimeList`, `PresetDialog`, `MainWindow.xaml.cs`, `List`, `EventBinding`, `EventDialog.BuildParam`, `Window`, `EventDialog.DigitOnly_PreviewTextInput`, `AddTimeButton`?**
  _High betweenness centrality (0.070) - this node is a cross-community bridge._