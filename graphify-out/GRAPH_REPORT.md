# Graph Report - Tools  (2026-11-21)

## Corpus Check
- 76 files · ~70,356 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 31 file(s) not represented in the graph (top: .dll 23, .exe 4, (none) 3)
- WARNING: 31 of 110 files seen (28%) have no supported extractor and are missing from this graph entirely. It may look complete while representing only part of the codebase.

## Summary
- 1396 nodes · 3502 edges · 70 communities (51 shown, 19 thin omitted)
- Extraction: 93% EXTRACTED · 7% INFERRED · 0% AMBIGUOUS · INFERRED: 257 edges (avg confidence: 0.89)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `5f228ae2`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- MainWindow.MainWindow
- Log.Write
- PresetDialog
- MainWindow.xaml.cs
- List
- Hotkey docs: dialog and icons
- Window
- WindowLayoutStore
- HotkeyDialog
- WindowPickerDialog
- WindowEntryDto
- EventStore
- Loc.T
- App
- MainWindow.Warn
- Tasks 4–9: шесть изолированных детекторов (параллельная фаза)
- Dark.xaml
- Light.xaml
- DesktopCapture
- ForegroundTrigger
- Hotkey design docs
- Scheme and snap docs
- Window
- EventManager
- TextBlock
- BackupService
- Deferred settings docs
- Settings tab docs
- DesktopCapture.PhysicalMonitorRects
- [General]
- [Monitor0]
- EventBinding
- PreviewCanvas
- ResourceDictionary
- [Setup]
- MainWindow.BuildEditorPanel
- Новые триггеры событий — дизайн
- Ellipse
- Review Focus
- ShotViewer
- run.py
- HotkeyManager
- EventDialog
- MainTabs
- EventDialog.BuildParam
- ImportDialog.ImportDialog
- Удаление существующих триггеров событий — короткий дизайн
- Border
- EventRecord
- Дизайн: колонка «События» (вкладка «Сценарии»)
- DetailsPanel
- Дизайн: единицы простоя и отступы редакторов событий
- AGENTS.md — проект Desktop Schematics
- EventDialog.DigitOnly_PreviewTextInput
- [DesktopOK]
- CheckBox
- MainWindow
- AddTimeButton
- DelayLabel
- ComboBox
- ErrorText
- TimeList
- HotkeyBinding
- LogBox
- EnabledCheck
- Window
- События и карточки сценариев: Implementation Plan
- Решение

## God Nodes (most connected - your core abstractions)
1. `MainWindow` - 179 edges
2. `Window` - 105 edges
3. `EventBinding` - 45 edges
4. `ShotViewer` - 42 edges
5. `WindowLayoutStore` - 41 edges
6. `Preset` - 40 edges
7. `Button` - 37 edges
8. `MonitorService` - 35 edges
9. `MonitorPresets` - 34 edges
10. `HotkeyDialog` - 34 edges

## Surprising Connections (you probably didn't know these)
- `Task 3: Каркас вычислителя условий и регистрация файлов в csproj` --references--> `EventBinding`  [INFERRED]
  docs/superpowers/plans/2026-11-20-new-event-triggers.md → Desktop Schematics/Events.cs
- `Task 2: Модель и хранилище событий` --references--> `EventBinding`  [INFERRED]
  docs/superpowers/plans/2026-11-20-events-hybrid.md → Desktop Schematics/Events.cs
- `Task 3: UI колонки «События» и диалог` --references--> `EventBinding`  [INFERRED]
  docs/superpowers/plans/2026-11-20-events-hybrid.md → Desktop Schematics/Events.cs
- `Task 4: EventManager и общий путь применения` --references--> `EventBinding`  [INFERRED]
  docs/superpowers/plans/2026-11-20-events-hybrid.md → Desktop Schematics/Events.cs
- `События и карточки сценариев: Implementation Plan` --references--> `EventBinding`  [INFERRED]
  docs/superpowers/plans/2026-11-20-events-hybrid.md → Desktop Schematics/Events.cs

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **Deferred settings apply flow** — docs_superpowers_plans_2026_11_20_settings_apply_pending_state, docs_superpowers_plans_2026_11_20_settings_apply_has_pending_changes, docs_superpowers_plans_2026_11_20_settings_apply_update_pending_markers, docs_superpowers_plans_2026_11_20_settings_apply_apply_pending_settings, docs_superpowers_plans_2026_11_20_settings_apply_dirty_markers [EXTRACTED 1.00]
- **Hotkey binding application flow** — docs_superpowers_plans_2026_11_19_hotkeys_hotkey_binding, docs_superpowers_plans_2026_11_19_hotkeys_hotkey_store, docs_superpowers_plans_2026_11_19_hotkeys_hotkey_manager, docs_superpowers_specs_2026_11_19_hotkeys_design_apply_preset_in_background, docs_superpowers_plans_2026_11_19_hotkeys_hotkey_dialog [EXTRACTED 1.00]
- **Icon operations in the Presets tab** — docs_superpowers_plans_2026_11_19_icon_buttons_btn_icons_apply, docs_superpowers_specs_2026_11_19_icon_buttons_design_btn_icons_load, docs_superpowers_plans_2026_11_19_icon_buttons_icon_layout_store, docs_superpowers_specs_2026_11_19_icon_buttons_design_icon_sidecars [EXTRACTED 1.00]

## Communities (70 total, 19 thin omitted)

### Community 1 - "Log.Write"
Cohesion: 0.06
Nodes (34): Preset, created, desktopok, DisplayName, extendFirst, iconLayout, iconsSaved, Info (+26 more)

### Community 2 - "PresetDialog"
Cohesion: 0.07
Nodes (24): ImportDialog, Selected, EventItemTemplateSelector, CreateTemplate, EntryTemplate, HistoryTemplate, HotkeyItemTemplateSelector, CreateTemplate (+16 more)

### Community 3 - "MainWindow.xaml.cs"
Cohesion: 0.16
Nodes (4): MonitorPresets, D, Log, DisplayDevices

### Community 4 - "List"
Cohesion: 0.10
Nodes (9): MonitorInfo, Header, OrientIndex, Summary, EditableMonitor, MonitorService, StateCheck, CfgMonitor (+1 more)

### Community 5 - "Hotkey docs: dialog and icons"
Cohesion: 0.08
Nodes (31): FromPreset / None constants, IconCombo, IconLayoutStore.List, verify_hotkey_dialog_two_choices.ps1, BtnIconsApply_Click, DesktopOkLoad, IconLayoutStore, Icon library (IconList) (+23 more)

### Community 6 - "Window"
Cohesion: 0.07
Nodes (50): EventTypeName, HotkeyTooltip, DisplayName, enabled, Info, IsMouseOver, Preset, Result (+42 more)

### Community 7 - "WindowLayoutStore"
Cohesion: 0.14
Nodes (9): WindowInfo, WindowLayoutStore, Dir, EnumWindowsProc, MonitorInfo, NativePoint, NativeRect, Path (+1 more)

### Community 8 - "HotkeyDialog"
Cohesion: 0.11
Nodes (6): ComboText, HotkeyDialog, KBDLLHOOKSTRUCT, LowLevelKeyboardProc, Result, TextBox

### Community 9 - "WindowPickerDialog"
Cohesion: 0.07
Nodes (27): Monitor, Proc, Selected, Title, bd, BtnCancel, BtnOk, ModeCombo (+19 more)

### Community 10 - "WindowEntryDto"
Cohesion: 0.08
Nodes (20): WindowDataDto, layouts, WindowEntry, WindowEntryDto, height, maximized, minimized, monitor (+12 more)

### Community 11 - "EventStore"
Cohesion: 0.26
Nodes (5): Description, EventStore, HistoryPath, Marker, `Events.cs`

### Community 16 - "Tasks 4–9: шесть изолированных детекторов (параллельная фаза)"
Cohesion: 0.16
Nodes (10): IdleTrigger, LASTINPUTINFO, Task 10: Общая верификация фазы детекторов, Task 4: `EventTriggers.Schedule.cs` — расписание, Task 5: `EventTriggers.Idle.cs` — простой, Task 6: `EventTriggers.Power.cs` — питание, Task 7: `EventTriggers.Monitor.cs` — конкретный монитор, Task 8: `EventTriggers.Foreground.cs` — приложение в фокусе (+2 more)

### Community 19 - "DesktopCapture"
Cohesion: 0.12
Nodes (4): Структура, DesktopCapture, EnumMonitorProc, EnumWindowsProc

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
Cohesion: 0.20
Nodes (3): EventManager, Task 11: `EventManager` — таймер, состояния, задержка B, гейтирование, Менеджер (`Events.cs`, `EventManager`)

### Community 25 - "TextBlock"
Cohesion: 0.15
Nodes (14): Description, EventText, HotkeyText, IconDetails, IconPreviewHint, LogLabel, PreviewHint, SchemeHint (+6 more)

### Community 26 - "BackupService"
Cohesion: 0.09
Nodes (11): EventTypeNameConverter, HotkeyTooltipConverter, BackupService, BackupManifest, created, events, hotkeys, presets (+3 more)

### Community 27 - "Deferred settings docs"
Cohesion: 0.31
Nodes (9): ApplyPendingSettings, BtnSettingsApply, Dirty markers (Accent), HasPendingChanges, Pending settings state, RebuildUiPublic, SettingsThemeCombo / SettingsLangCombo, UpdatePendingMarkers (+1 more)

### Community 28 - "Settings tab docs"
Cohesion: 0.32
Nodes (8): AppUiSettings, Loc.En localization, NameMarks / Marks, RebuildUi tab restoration, ShowLog, app.ui.settings.json, NameMarks, Settings tab (fifth tab)

### Community 29 - "DesktopCapture.PhysicalMonitorRects"
Cohesion: 0.20
Nodes (7): DesktopRect, Height, Width, DisplayModes, NativeDisplay, DEVMODE, DISPLAY_DEVICE

### Community 30 - "[General]"
Cohesion: 0.05
Nodes (43): AlwaysOnTop, AlwaysOnTopMonitorPreview, AutoRefresh, Columns, CopySetMonitorsMode, DrawCursorPreview, HideInactiveMonitors, LoadConfigUseMonitorID (+35 more)

### Community 31 - "[Monitor0]"
Cohesion: 0.05
Nodes (36): BitsPerPixel, DisplayFlags, DisplayFrequency, DisplayOrientation, Height, MonitorID, Name, PositionX (+28 more)

### Community 32 - "EventBinding"
Cohesion: 0.14
Nodes (11): EventBinding, delay, enabled, icons, param, preset, type, MonitorTrigger (+3 more)

### Community 33 - "PreviewCanvas"
Cohesion: 0.67
Nodes (3): PreviewCanvas, SchemeCanvas, Canvas

### Community 34 - "ResourceDictionary"
Cohesion: 0.09
Nodes (25): HasItems, IsDropDownOpen, IsReadOnly, IsSubmenuOpen, ViewportSize, arrow, bd, box (+17 more)

### Community 35 - "[Setup]"
Cohesion: 0.08
Nodes (23): if CurPageID, if CurUninstallStep, [Code], [Dirs], [Files], [Icons], [Setup], [Tasks] (+15 more)

### Community 37 - "Новые триггеры событий — дизайн"
Cohesion: 0.14
Nodes (13): Антицели, Архитектура детекции, Намерение, Не цели, Новые триггеры событий — дизайн, Ограничения, Подходы, Почему (+5 more)

### Community 38 - "Ellipse"
Cohesion: 0.15
Nodes (13): AutostartApplied, AutostartDirty, BackgroundApplied, BackgroundDirty, LangApplied, LangDirty, MarksApplied, MarksDirty (+5 more)

### Community 39 - "Review Focus"
Cohesion: 0.18
Nodes (9): Global Constraints, Review Focus, Task 13: Главное окно — редактирование, дублирование, карточка, Reload, Task 14: История — поле `Param` в записи и дедупликация, Task 15: Интеграция, полный прогон, деплой, Task 1: Модель правила — `param`, `delay`, шесть типов, валидация, Task 2: Локализация новых типов и редакторов, Task 3: Каркас вычислителя условий и регистрация файлов в csproj (+1 more)

### Community 40 - "ShotViewer"
Cohesion: 0.08
Nodes (9): IconPreviewImage, WindowPreviewImage, ShotViewer, CompareShot, Category, DisplayName, Name, Path (+1 more)

### Community 46 - "EventDialog.BuildParam"
Cohesion: 0.16
Nodes (12): Global Constraints, Review Focus, Task 1: UI «Простого» и отступы редакторов, Task 2: Локализация новых подписей, Task 3: Полная верификация, Единицы простоя и отступы редакторов — Implementation Plan, Task 12: Диалог правила — типизированные редакторы и задержка, Code-behind (`EventDialog.xaml.cs`) (+4 more)

### Community 47 - "ImportDialog.ImportDialog"
Cohesion: 0.50
Nodes (3): LogRow, PreviewRow, RowDefinition

### Community 48 - "Удаление существующих триггеров событий — короткий дизайн"
Cohesion: 0.14
Nodes (13): `EventDialog.xaml.cs`, `MainWindow.xaml.cs`, `Settings.cs`, Антицели, Намерение, Не цели, Ограничения, Подходы (+5 more)

### Community 49 - "Border"
Cohesion: 0.50
Nodes (4): bd, CardBorder, DetailsBorder, Border

### Community 51 - "EventRecord"
Cohesion: 0.14
Nodes (12): EventRecord, Param, Preset, Result, Time, Type, EventFile, history (+4 more)

### Community 52 - "Дизайн: колонка «События» (вкладка «Сценарии»)"
Cohesion: 0.13
Nodes (14): Анти-цели, Дизайн: колонка «События» (вкладка «Сценарии»), Локализация, Модель и хранилище — новый файл `Events.cs`, Мои решения (можно поправить), Намерение и почему, Не-цели, Общий путь применения (+6 more)

### Community 53 - "DetailsPanel"
Cohesion: 0.67
Nodes (3): DetailsPanel, EditorList, StackPanel

### Community 54 - "Дизайн: единицы простоя и отступы редакторов событий"
Cohesion: 0.22
Nodes (8): Approaches, Goals, Non-goals, Дизайн: единицы простоя и отступы редакторов событий, Намерение, Ограничения, Текущее состояние, Что остаётся исполнителю

### Community 55 - "AGENTS.md — проект Desktop Schematics"
Cohesion: 0.25
Nodes (7): AGENTS.md — проект Desktop Schematics, Жёсткие запреты, Полезные детали, Рабочий процесс (важно), Сборка, Что это, Язык

### Community 56 - "EventDialog.DigitOnly_PreviewTextInput"
Cohesion: 0.32
Nodes (6): DelayBox, HourCombo, IdleTextBox, MinuteCombo, PowerPercentBox, TextBox

### Community 58 - "CheckBox"
Cohesion: 0.13
Nodes (14): ApplyWithIconsCheck, EventList, HotkeyList, IconList, PresetList, SettingsAutostart, SettingsBackground, SettingsMarks (+6 more)

### Community 59 - "MainWindow"
Cohesion: 0.06
Nodes (8): MainWindow, SelectedEvent, SelectedHotkey, SelectedIcon, PreviewLabels, Selected, TitleBar, SelectedWindow

### Community 61 - "AddTimeButton"
Cohesion: 0.40
Nodes (4): AddTimeButton, BtnCancel, BtnOk, Button

### Community 63 - "ComboBox"
Cohesion: 0.40
Nodes (5): IconPresetPicker, PresetPicker, SettingsLangCombo, SettingsThemeCombo, ComboBox

### Community 64 - "ErrorText"
Cohesion: 0.67
Nodes (3): ErrorText, TimeErrorText, TextBlock

### Community 66 - "HotkeyBinding"
Cohesion: 0.06
Nodes (31): HotkeyBinding, combo, Description, enabled, icons, preset, HotkeyStore, Marker (+23 more)

### Community 70 - "Window"
Cohesion: 0.22
Nodes (9): BtnCancel, BtnOk, ErrorText, IconCombo, PresetCombo, Window, Button, ComboBox (+1 more)

### Community 73 - "События и карточки сценариев: Implementation Plan"
Cohesion: 0.22
Nodes (8): EventCreateMarker, Global Constraints, Review Focus, Task 1: Общий стиль карточки привязки, Task 3: UI колонки «События» и диалог, Task 4: EventManager и общий путь применения, Task 5: Локализация и итоговая проверка, События и карточки сценариев: Implementation Plan

### Community 74 - "Решение"
Cohesion: 0.29
Nodes (7): UI (`EventDialog.xaml`, `EventDialog.xaml.cs`), Вычислитель условий (новый файл `EventTriggers.cs`, добавить в `csproj`), Главное окно (`MainWindow.xaml.cs`), Локализация (`Settings.cs`), Модель (`Events.cs`), Решение, Харнессы (`Temp\opencode`)

## Knowledge Gaps
- **168 isolated node(s):** `ListBox`, `Label`, `CheckBox`, `Binding`, `type` (+163 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 424 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **19 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `MainWindow` connect `MainWindow` to `MainWindow.MainWindow`, `EventBinding`, `HotkeyBinding`, `MainWindow.xaml.cs`, `PresetDialog`, `List`, `MainWindow.BuildEditorPanel`, `Log.Write`, `ShotViewer`, `HotkeyDialog`, `Window`, `События и карточки сценариев: Implementation Plan`, `Loc.T`, `App`, `MainWindow.Warn`, `RoutedEventArgs`?**
  _High betweenness centrality (0.267) - this node is a cross-community bridge._
- **Are the 2 inferred relationships involving `MainWindow` (e.g. with `App.ShowMain()` and `Task 4: EventManager и общий путь применения`) actually correct?**
  _`MainWindow` has 2 INFERRED edges - model-reasoned connections that need verification._
- **What connects `ListBox`, `Label`, `CheckBox` to the rest of the system?**
  _168 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `Log.Write` be split into smaller, more focused modules?**
  _Cohesion score 0.05546218487394958 - nodes in this community are weakly interconnected._
- **Why does `Window` connect `Window` to `PreviewCanvas`, `LogBox`, `Ellipse`, `ShotViewer`, `MainTabs`, `ImportDialog.ImportDialog`, `RoutedEventArgs`, `Border`, `DetailsPanel`, `TextBlock`, `CheckBox`, `MainWindow`, `ComboBox`?**
  _High betweenness centrality (0.146) - this node is a cross-community bridge._
- **Should `PresetDialog` be split into smaller, more focused modules?**
  _Cohesion score 0.06659619450317125 - nodes in this community are weakly interconnected._
- **Why does `EventDialog` connect `EventDialog` to `EventBinding`, `TimeList`, `PresetDialog`, `MainWindow.xaml.cs`, `List`, `EventStore`, `EventDialog.BuildParam`, `RoutedEventArgs`, `Window`, `EventDialog.DigitOnly_PreviewTextInput`, `AddTimeButton`?**
  _High betweenness centrality (0.080) - this node is a cross-community bridge._