# Graph Report - Desktop Schematics  (2026-11-21)

## Corpus Check
- 136 files · ~97,120 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 30 file(s) not represented in the graph (top: .dll 23, .exe 4, (none) 2)

## Summary
- 1624 nodes · 3826 edges · 138 communities (64 shown, 74 thin omitted)
- Extraction: 92% EXTRACTED · 8% INFERRED · 0% AMBIGUOUS · INFERRED: 321 edges (avg confidence: 0.9)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `b91c0621`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- IntPtr
- Window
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
- NameMarks.PresetName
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
- Window
- Window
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
- ShotViewer.IconShots
- AddTimeButton
- EnabledCheck
- ComboBox
- Localizer.Apply
- TimeList
- HotkeyBinding
- LogBox
- MainWindow.ApplyPendingSettings
- IconLayoutStore
- PresetDialog
- ListBox
- События и карточки сценариев: Implementation Plan
- Log.Write
- Preset
- WindowEntryDto
- WindowLayoutStore.ReadData
- Verify-Lib.ps1
- AppSettings
- ErrorText
- [DesktopOK]
- Type
- WindowList
- WindowItem
- Подменю «Значки» и «Окна» в меню трея — план реализации
- DetailsPanel
- EnumWindowsProc

## God Nodes (most connected - your core abstractions)
1. `MainWindow` - 176 edges
2. `Window` - 104 edges
3. `EventBinding` - 45 edges
4. `ShotViewer` - 44 edges
5. `BackupService` - 41 edges
6. `WindowLayoutStore` - 41 edges
7. `Preset` - 40 edges
8. `App` - 36 edges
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

## Communities (138 total, 74 thin omitted)

### Community 1 - "IntPtr"
Cohesion: 0.15
Nodes (9): KBDLLHOOKSTRUCT, WindowInfo, WindowLayoutStore, Dir, MonitorInfo, NativePoint, NativeRect, Path (+1 more)

### Community 2 - "Window"
Cohesion: 0.18
Nodes (11): BtnCancel, BtnSave, DesktopOkBox, ExtendFirstBox, MonList, NameBox, Window, Button (+3 more)

### Community 4 - "List"
Cohesion: 0.07
Nodes (24): MonitorInfo, Header, OrientIndex, Summary, EditableMonitor, MonitorService, StateCheck, CfgMonitor (+16 more)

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
Cohesion: 0.11
Nodes (5): ComboText, HotkeyDialog, LowLevelKeyboardProc, Result, TextBox

### Community 9 - "WindowPickerDialog"
Cohesion: 0.14
Nodes (11): SelectAllCheck, WindowPickerDialog, AllChecked, Mode, PickerRow, Monitor, Proc, Selected (+3 more)

### Community 10 - "WindowLayout"
Cohesion: 0.25
Nodes (7): WindowEntry, WindowLayout, WindowLayoutDto, mode, name, savedAt, windows

### Community 11 - "EventBinding"
Cohesion: 0.18
Nodes (9): EventBinding, delay, Description, enabled, icons, param, preset, type (+1 more)

### Community 12 - "Loc.T"
Cohesion: 0.15
Nodes (5): PickerCreateText, RenameDialog, Result, UI — вкладка «Сценарии», правая колонка (`MainWindow.xaml` 466-476), Проверка

### Community 15 - "Tools"
Cohesion: 0.13
Nodes (9): Tools, Dok, EventsDir, HotkeysDir, Mmt, PresetFilesDir, PresetsDir, SettingsPath (+1 more)

### Community 16 - "Tasks 4–9: шесть изолированных детекторов (параллельная фаза)"
Cohesion: 0.16
Nodes (10): IdleTrigger, LASTINPUTINFO, Task 10: Общая верификация фазы детекторов, Task 4: `EventTriggers.Schedule.cs` — расписание, Task 5: `EventTriggers.Idle.cs` — простой, Task 6: `EventTriggers.Power.cs` — питание, Task 7: `EventTriggers.Monitor.cs` — конкретный монитор, Task 8: `EventTriggers.Foreground.cs` — приложение в фокусе (+2 more)

### Community 19 - "DesktopCapture"
Cohesion: 0.12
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
Cohesion: 0.15
Nodes (21): DelayLabel, DelayPanel, ForegroundCombo, ForegroundModeCombo, ForegroundPanel, IconCombo, IdlePanel, MonitorCombo (+13 more)

### Community 24 - "EventManager"
Cohesion: 0.24
Nodes (4): EventManager, Task 11: `EventManager` — таймер, состояния, задержка B, гейтирование, Менеджер (`Events.cs`, `EventManager`), `Events.cs`

### Community 25 - "TextBlock"
Cohesion: 0.17
Nodes (13): Description, EventText, HotkeyText, IconDetails, IconPreviewHint, LogLabel, PreviewHint, SchemeHint (+5 more)

### Community 26 - "BackupService"
Cohesion: 0.06
Nodes (20): BackupService, BackupManifest, checksums, created, events, hotkeys, presets, settings (+12 more)

### Community 27 - "Deferred settings docs"
Cohesion: 0.31
Nodes (9): ApplyPendingSettings, BtnSettingsApply, Dirty markers (Accent), HasPendingChanges, Pending settings state, RebuildUiPublic, SettingsThemeCombo / SettingsLangCombo, UpdatePendingMarkers (+1 more)

### Community 28 - "Settings tab docs"
Cohesion: 0.32
Nodes (8): AppUiSettings, Loc.En localization, NameMarks / Marks, RebuildUi tab restoration, ShowLog, app.ui.settings.json, NameMarks, Settings tab (fifth tab)

### Community 29 - "DesktopCapture.PhysicalMonitorRects"
Cohesion: 0.16
Nodes (8): DesktopRect, Height, Width, DisplayDevices, DisplayModes, NativeDisplay, DEVMODE, DISPLAY_DEVICE

### Community 30 - "NameMarks.PresetName"
Cohesion: 0.31
Nodes (6): IconItem, DisplayName, Name, Saved, NameMarks, Task 2: Модель и хранилище событий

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
Cohesion: 0.10
Nodes (19): UI (`EventDialog.xaml`, `EventDialog.xaml.cs`), Антицели, Архитектура детекции, Вычислитель условий (новый файл `EventTriggers.cs`, добавить в `csproj`), Главное окно (`MainWindow.xaml.cs`), Локализация (`Settings.cs`), Намерение, Не цели (+11 more)

### Community 38 - "Ellipse"
Cohesion: 0.13
Nodes (15): AutostartApplied, AutostartDirty, BackgroundApplied, BackgroundDirty, ForbidScreenshotsApplied, ForbidScreenshotsDirty, LangApplied, LangDirty (+7 more)

### Community 39 - "Review Focus"
Cohesion: 0.18
Nodes (9): Global Constraints, Review Focus, Task 13: Главное окно — редактирование, дублирование, карточка, Reload, Task 14: История — поле `Param` в записи и дедупликация, Task 15: Интеграция, полный прогон, деплой, Task 1: Модель правила — `param`, `delay`, шесть типов, валидация, Task 2: Локализация новых типов и редакторов, Task 3: Каркас вычислителя условий и регистрация файлов в csproj (+1 more)

### Community 42 - "Window"
Cohesion: 0.12
Nodes (14): Monitor, Proc, Selected, Title, bd, BtnCancel, BtnOk, ModeCombo (+6 more)

### Community 43 - "Window"
Cohesion: 0.22
Nodes (9): BtnCancel, BtnOk, ErrorText, IconCombo, PresetCombo, Window, Button, ComboBox (+1 more)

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
Nodes (10): 1. Граница данных, 2. Версия, 3. Свежесть бинарников, 4. Харнессы в репозитории, 5. Локализация и XAML, Намерение, Ограничения, Политика данных и релиз 0.0.4 beta (+2 more)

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
Nodes (7): MainWindow, SelectedEvent, SelectedHotkey, SelectedIcon, PreviewLabels, Selected, SelectedWindow

### Community 60 - "ShotViewer.IconShots"
Cohesion: 0.21
Nodes (5): CompareShot, Category, DisplayName, Name, Path

### Community 61 - "AddTimeButton"
Cohesion: 0.40
Nodes (4): AddTimeButton, BtnCancel, BtnOk, Button

### Community 63 - "ComboBox"
Cohesion: 0.40
Nodes (5): IconPresetPicker, PresetPicker, SettingsLangCombo, SettingsThemeCombo, ComboBox

### Community 64 - "Localizer.Apply"
Cohesion: 0.08
Nodes (22): EventCreateMarker, EventItemTemplateSelector, CreateTemplate, EntryTemplate, HistoryTemplate, HotkeyCreateMarker, HotkeyItemTemplateSelector, CreateTemplate (+14 more)

### Community 66 - "HotkeyBinding"
Cohesion: 0.07
Nodes (23): HotkeyManager, HotkeyBinding, combo, Description, enabled, icons, preset, HotkeyStore (+15 more)

### Community 68 - "MainWindow.ApplyPendingSettings"
Cohesion: 0.30
Nodes (5): Review Focus, Task 1: RED-харнесс и регистрация, Task 2: GREEN — модель, UI, guards, удаление, Task 3: проверки и деплой, Детали реализации

### Community 71 - "PresetDialog"
Cohesion: 0.35
Nodes (4): ImportDialog, Selected, PresetDialog, Row

### Community 72 - "ListBox"
Cohesion: 0.33
Nodes (6): EventList, HotkeyList, IconList, PresetList, WindowList, ListBox

### Community 73 - "События и карточки сценариев: Implementation Plan"
Cohesion: 0.29
Nodes (6): Global Constraints, Review Focus, Task 1: Общий стиль карточки привязки, Task 4: EventManager и общий путь применения, Task 5: Локализация и итоговая проверка, События и карточки сценариев: Implementation Plan

### Community 74 - "Log.Write"
Cohesion: 0.14
Nodes (3): Log, AutoStart, Task D — Поведение приложения

### Community 76 - "Preset"
Cohesion: 0.18
Nodes (11): Preset, created, desktopok, DisplayName, extendFirst, iconLayout, iconsSaved, Info (+3 more)

### Community 77 - "WindowEntryDto"
Cohesion: 0.18
Nodes (11): WindowEntryDto, height, maximized, minimized, monitor, path, proc, title (+3 more)

### Community 92 - "AppSettings"
Cohesion: 0.31
Nodes (7): AppSettings, EffectiveLang, EffectiveTheme, English, Hotkeys, Lang, Theme

### Community 108 - "ErrorText"
Cohesion: 0.67
Nodes (3): ErrorText, TimeErrorText, TextBlock

### Community 134 - "WindowItem"
Cohesion: 0.50
Nodes (4): WindowItem, DisplayName, Name, Saved

### Community 135 - "Подменю «Значки» и «Окна» в меню трея — план реализации"
Cohesion: 0.50
Nodes (3): Global Constraints, Self-Review (заполняется автором плана), Подменю «Значки» и «Окна» в меню трея — план реализации

### Community 136 - "DetailsPanel"
Cohesion: 0.67
Nodes (3): DetailsPanel, EditorList, StackPanel

## Knowledge Gaps
- **169 isolated node(s):** `ListBox`, `Label`, `CheckBox`, `Binding`, `type` (+164 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 565 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **74 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `MainWindow` connect `MainWindow` to `RoutedEventArgs`, `MainWindow.xaml.cs`, `List`, `WindowItem`, `Window`, `HotkeyDialog`, `EventBinding`, `Loc.T`, `App`, `MainWindow.Warn`, `Tools`, `NameMarks.PresetName`, `PresetDialog.BtnSave_Click`, `ShotViewer`, `HotkeyBinding`, `MainWindow.ApplyPendingSettings`, `PresetDialog`, `События и карточки сценариев: Implementation Plan`, `WindowLayoutStore.Load`, `Preset`?**
  _High betweenness centrality (0.222) - this node is a cross-community bridge._
- **Are the 2 inferred relationships involving `MainWindow` (e.g. with `App.ShowMain()` and `Task 4: EventManager и общий путь применения`) actually correct?**
  _`MainWindow` has 2 INFERRED edges - model-reasoned connections that need verification._
- **What connects `ListBox`, `Label`, `CheckBox` to the rest of the system?**
  _169 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `RoutedEventArgs` be split into smaller, more focused modules?**
  _Cohesion score 0.11666666666666667 - nodes in this community are weakly interconnected._
- **Why does `Window` connect `Window` to `RoutedEventArgs`, `PreviewCanvas`, `LogBox`, `Ellipse`, `DetailsPanel`, `ListBox`, `MainTabs`, `ImportDialog.ImportDialog`, `Border`, `TextBlock`, `CheckBox`, `MainWindow`, `IconPreviewImage`, `ComboBox`?**
  _High betweenness centrality (0.112) - this node is a cross-community bridge._
- **Should `List` be split into smaller, more focused modules?**
  _Cohesion score 0.06997929606625258 - nodes in this community are weakly interconnected._
- **Why does `EventDialog` connect `EventDialog` to `RoutedEventArgs`, `TimeList`, `MainWindow.xaml.cs`, `List`, `PresetDialog`, `EventBinding`, `EventDialog.BuildParam`, `Window`, `EventDialog.DigitOnly_PreviewTextInput`, `AddTimeButton`?**
  _High betweenness centrality (0.065) - this node is a cross-community bridge._