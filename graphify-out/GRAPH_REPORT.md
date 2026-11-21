# Graph Report - Desktop Schematics  (2026-11-21)

## Corpus Check
- 76 files · ~70,222 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 31 file(s) not represented in the graph (top: .dll 23, .exe 4, (none) 3)
- WARNING: 31 of 110 files seen (28%) have no supported extractor and are missing from this graph entirely. It may look complete while representing only part of the codebase.

## Summary
- 1386 nodes · 3477 edges · 80 communities (58 shown, 22 thin omitted)
- Extraction: 93% EXTRACTED · 7% INFERRED · 0% AMBIGUOUS · INFERRED: 254 edges (avg confidence: 0.89)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `7f72ea9b`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- Tools
- Window
- MainWindow.xaml.cs
- List
- Hotkey docs: dialog and icons
- Window
- IntPtr
- HotkeyDialog
- WindowPickerDialog
- WindowLayout
- EventBinding
- Loc.T
- App
- MainWindow.Warn
- Log.Write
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
- Preset
- PreviewCanvas
- ResourceDictionary
- [Setup]
- Новые триггеры событий — дизайн
- Ellipse
- Review Focus
- ShotViewer
- run.py
- Window
- HotkeyManager
- EventDialog
- MainTabs
- EventDialog.BuildParam
- RowDefinition
- Удаление существующих триггеров событий — короткий дизайн
- Border
- Localizer.Apply
- EventRecord
- Дизайн: колонка «События» (вкладка «Сценарии»)
- DetailsPanel
- Дизайн: единицы простоя и отступы редакторов событий
- AGENTS.md — проект Desktop Schematics
- EventDialog.DigitOnly_PreviewTextInput
- [DesktopOK]
- CheckBox
- MainWindow
- WindowEntryDto
- AddTimeButton
- DelayLabel
- ComboBox
- Дизайн: карточки в колонке «Горячие клавиши»
- TimeList
- HotkeyBinding
- LogBox
- PresetDialog
- WindowLayoutStore.ReadData
- HotkeyItemTemplateSelector
- ListBox
- События и карточки сценариев: Implementation Plan
- ImportDialog
- SelectAllCheck
- IconPreviewImage
- EnumWindowsProc

## God Nodes (most connected - your core abstractions)
1. `MainWindow` - 175 edges
2. `Window` - 100 edges
3. `EventBinding` - 45 edges
4. `ShotViewer` - 42 edges
5. `WindowLayoutStore` - 41 edges
6. `Preset` - 40 edges
7. `MonitorService` - 35 edges
8. `MonitorPresets` - 34 edges
9. `HotkeyDialog` - 34 edges
10. `Button` - 34 edges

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

## Communities (80 total, 22 thin omitted)

### Community 1 - "Tools"
Cohesion: 0.08
Nodes (21): Tools, Dok, EventsDir, HotkeysDir, Mmt, PresetFilesDir, PresetsDir, SettingsPath (+13 more)

### Community 2 - "Window"
Cohesion: 0.18
Nodes (11): BtnCancel, BtnSave, DesktopOkBox, ExtendFirstBox, MonList, NameBox, Window, Button (+3 more)

### Community 3 - "MainWindow.xaml.cs"
Cohesion: 0.16
Nodes (3): MonitorPresets, D, Log

### Community 4 - "List"
Cohesion: 0.10
Nodes (9): MonitorInfo, Header, OrientIndex, Summary, EditableMonitor, MonitorService, StateCheck, CfgMonitor (+1 more)

### Community 5 - "Hotkey docs: dialog and icons"
Cohesion: 0.08
Nodes (31): FromPreset / None constants, IconCombo, IconLayoutStore.List, verify_hotkey_dialog_two_choices.ps1, BtnIconsApply_Click, DesktopOkLoad, IconLayoutStore, Icon library (IconList) (+23 more)

### Community 6 - "Window"
Cohesion: 0.07
Nodes (47): EventTypeName, HotkeyTooltip, DisplayName, enabled, Info, IsMouseOver, Preset, Result (+39 more)

### Community 7 - "IntPtr"
Cohesion: 0.16
Nodes (8): WindowInfo, WindowLayoutStore, Dir, MonitorInfo, NativePoint, NativeRect, Path, WindowPlacement

### Community 8 - "HotkeyDialog"
Cohesion: 0.08
Nodes (15): BtnCancel, BtnOk, ComboText, ErrorText, IconCombo, PresetCombo, Window, HotkeyDialog (+7 more)

### Community 9 - "WindowPickerDialog"
Cohesion: 0.13
Nodes (11): WindowList, WindowPickerDialog, AllChecked, Mode, PickerRow, Monitor, Proc, Selected (+3 more)

### Community 10 - "WindowLayout"
Cohesion: 0.24
Nodes (7): WindowEntry, WindowLayout, WindowLayoutDto, mode, name, savedAt, windows

### Community 11 - "EventBinding"
Cohesion: 0.14
Nodes (15): EventBinding, delay, Description, enabled, icons, param, preset, type (+7 more)

### Community 15 - "Log.Write"
Cohesion: 0.15
Nodes (3): IconLayoutStore, Dir, PresetStore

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
Cohesion: 0.15
Nodes (21): DelayPanel, ErrorText, ForegroundCombo, ForegroundModeCombo, ForegroundPanel, IconCombo, IdlePanel, MonitorCombo (+13 more)

### Community 24 - "EventManager"
Cohesion: 0.13
Nodes (8): EventManager, MonitorTrigger, EventTriggers, PowerTrigger, ScheduleTrigger, Task 11: `EventManager` — таймер, состояния, задержка B, гейтирование, Менеджер (`Events.cs`, `EventManager`), `Events.cs`

### Community 25 - "TextBlock"
Cohesion: 0.17
Nodes (13): Description, EventText, HotkeyText, IconDetails, IconPreviewHint, LogLabel, PreviewHint, SchemeHint (+5 more)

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
Cohesion: 0.17
Nodes (8): DesktopRect, Height, Width, DisplayDevices, DisplayModes, NativeDisplay, DEVMODE, DISPLAY_DEVICE

### Community 30 - "[General]"
Cohesion: 0.05
Nodes (43): AlwaysOnTop, AlwaysOnTopMonitorPreview, AutoRefresh, Columns, CopySetMonitorsMode, DrawCursorPreview, HideInactiveMonitors, LoadConfigUseMonitorID (+35 more)

### Community 31 - "[Monitor0]"
Cohesion: 0.05
Nodes (36): BitsPerPixel, DisplayFlags, DisplayFrequency, DisplayOrientation, Height, MonitorID, Name, PositionX (+28 more)

### Community 32 - "Preset"
Cohesion: 0.11
Nodes (13): SelectedPresetName, MonitorRef, Preset, created, desktopok, DisplayName, extendFirst, iconLayout (+5 more)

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
Cohesion: 0.10
Nodes (19): UI (`EventDialog.xaml`, `EventDialog.xaml.cs`), Антицели, Архитектура детекции, Вычислитель условий (новый файл `EventTriggers.cs`, добавить в `csproj`), Главное окно (`MainWindow.xaml.cs`), Локализация (`Settings.cs`), Намерение, Не цели (+11 more)

### Community 38 - "Ellipse"
Cohesion: 0.15
Nodes (13): AutostartApplied, AutostartDirty, BackgroundApplied, BackgroundDirty, LangApplied, LangDirty, MarksApplied, MarksDirty (+5 more)

### Community 39 - "Review Focus"
Cohesion: 0.22
Nodes (8): Global Constraints, Review Focus, Task 14: История — поле `Param` в записи и дедупликация, Task 15: Интеграция, полный прогон, деплой, Task 1: Модель правила — `param`, `delay`, шесть типов, валидация, Task 2: Локализация новых типов и редакторов, Task 3: Каркас вычислителя условий и регистрация файлов в csproj, Новые триггеры событий — Implementation Plan

### Community 40 - "ShotViewer"
Cohesion: 0.06
Nodes (6): ShotViewer, CompareShot, Category, DisplayName, Name, Path

### Community 42 - "Window"
Cohesion: 0.12
Nodes (14): Monitor, Proc, Selected, Title, bd, BtnCancel, BtnOk, ModeCombo (+6 more)

### Community 44 - "EventDialog"
Cohesion: 0.22
Nodes (3): PresetCombo, EventDialog, Binding

### Community 46 - "EventDialog.BuildParam"
Cohesion: 0.16
Nodes (12): Global Constraints, Review Focus, Task 1: UI «Простого» и отступы редакторов, Task 2: Локализация новых подписей, Task 3: Полная верификация, Единицы простоя и отступы редакторов — Implementation Plan, Task 12: Диалог правила — типизированные редакторы и задержка, Code-behind (`EventDialog.xaml.cs`) (+4 more)

### Community 47 - "RowDefinition"
Cohesion: 0.67
Nodes (3): LogRow, PreviewRow, RowDefinition

### Community 48 - "Удаление существующих триггеров событий — короткий дизайн"
Cohesion: 0.14
Nodes (13): `EventDialog.xaml.cs`, `MainWindow.xaml.cs`, `Settings.cs`, Антицели, Намерение, Не цели, Ограничения, Подходы (+5 more)

### Community 49 - "Border"
Cohesion: 0.50
Nodes (4): bd, CardBorder, DetailsBorder, Border

### Community 50 - "Localizer.Apply"
Cohesion: 0.25
Nodes (5): EventItemTemplateSelector, CreateTemplate, EntryTemplate, HistoryTemplate, Localizer

### Community 51 - "EventRecord"
Cohesion: 0.13
Nodes (10): EventRecord, Param, Preset, Result, Time, Type, EventStoreData, history (+2 more)

### Community 52 - "Дизайн: колонка «События» (вкладка «Сценарии»)"
Cohesion: 0.20
Nodes (9): Анти-цели, Дизайн: колонка «События» (вкладка «Сценарии»), Мои решения (можно поправить), Намерение и почему, Не-цели, Ограничения, Подходы (рассмотрены), Цели (+1 more)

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
Cohesion: 0.25
Nodes (8): ApplyWithIconsCheck, SettingsAutostart, SettingsBackground, SettingsMarks, SettingsShowLog, ShowLabelsCheck, SnapToggle, CheckBox

### Community 59 - "MainWindow"
Cohesion: 0.07
Nodes (7): MainWindow, SelectedEvent, SelectedHotkey, SelectedIcon, PreviewLabels, Selected, SelectedWindow

### Community 60 - "WindowEntryDto"
Cohesion: 0.18
Nodes (11): WindowEntryDto, height, maximized, minimized, monitor, path, proc, title (+3 more)

### Community 61 - "AddTimeButton"
Cohesion: 0.40
Nodes (4): AddTimeButton, BtnCancel, BtnOk, Button

### Community 62 - "DelayLabel"
Cohesion: 0.33
Nodes (4): DelayLabel, EnabledCheck, CheckBox, Label

### Community 63 - "ComboBox"
Cohesion: 0.40
Nodes (5): IconPresetPicker, PresetPicker, SettingsLangCombo, SettingsThemeCombo, ComboBox

### Community 64 - "Дизайн: карточки в колонке «Горячие клавиши»"
Cohesion: 0.18
Nodes (10): Анти-цели, Дизайн: карточки в колонке «Горячие клавиши», Мои решения (можно поправить), Намерение и почему, Не-цели, Ограничения, Подходы (рассмотрены), Решение: как это строится (+2 more)

### Community 66 - "HotkeyBinding"
Cohesion: 0.09
Nodes (18): HotkeyBinding, combo, Description, enabled, icons, preset, HotkeyStore, Marker (+10 more)

### Community 71 - "HotkeyItemTemplateSelector"
Cohesion: 0.33
Nodes (5): HotkeyCreateMarker, HotkeyItemTemplateSelector, CreateTemplate, EntryTemplate, Текущее состояние (прочитано в коде)

### Community 72 - "ListBox"
Cohesion: 0.33
Nodes (6): EventList, HotkeyList, IconList, PresetList, WindowList, ListBox

### Community 73 - "События и карточки сценариев: Implementation Plan"
Cohesion: 0.14
Nodes (14): EventCreateMarker, Global Constraints, Review Focus, Task 1: Общий стиль карточки привязки, Task 3: UI колонки «События» и диалог, Task 4: EventManager и общий путь применения, Task 5: Локализация и итоговая проверка, События и карточки сценариев: Implementation Plan (+6 more)

### Community 78 - "IconPreviewImage"
Cohesion: 0.67
Nodes (3): IconPreviewImage, WindowPreviewImage, Image

## Knowledge Gaps
- **168 isolated node(s):** `ListBox`, `Label`, `CheckBox`, `Binding`, `type` (+163 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 424 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **22 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `MainWindow` connect `MainWindow` to `Tools.PresetFile`, `Preset`, `HotkeyBinding`, `MainWindow.xaml.cs`, `List`, `MainWindow.SetStatus`, `Tools`, `Window`, `ShotViewer`, `События и карточки сценариев: Implementation Plan`, `HotkeyDialog`, `EventBinding`, `Loc.T`, `App`, `MainWindow.Warn`, `Log.Write`, `ImportDialog`, `EventRecord`?**
  _High betweenness centrality (0.239) - this node is a cross-community bridge._
- **Are the 2 inferred relationships involving `MainWindow` (e.g. with `App.ShowMain()` and `Task 4: EventManager и общий путь применения`) actually correct?**
  _`MainWindow` has 2 INFERRED edges - model-reasoned connections that need verification._
- **What connects `ListBox`, `Label`, `CheckBox` to the rest of the system?**
  _168 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `Tools` be split into smaller, more focused modules?**
  _Cohesion score 0.08367071524966262 - nodes in this community are weakly interconnected._
- **Why does `Window` connect `Window` to `PreviewCanvas`, `LogBox`, `Ellipse`, `ListBox`, `MainTabs`, `IconPreviewImage`, `RowDefinition`, `Border`, `DetailsPanel`, `TextBlock`, `CheckBox`, `MainWindow`, `ComboBox`?**
  _High betweenness centrality (0.137) - this node is a cross-community bridge._
- **Should `List` be split into smaller, more focused modules?**
  _Cohesion score 0.10482180293501048 - nodes in this community are weakly interconnected._
- **Why does `EventDialog` connect `EventDialog` to `TimeList`, `MainWindow.xaml.cs`, `List`, `EventBinding`, `ImportDialog`, `EventDialog.BuildParam`, `Window`, `EventDialog.DigitOnly_PreviewTextInput`, `MainWindow`, `AddTimeButton`?**
  _High betweenness centrality (0.076) - this node is a cross-community bridge._