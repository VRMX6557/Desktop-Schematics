# Graph Report - Desktop Schematics  (2026-11-22)

## Corpus Check
- 190 files · ~120,484 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 31 file(s) not represented in the graph (top: .dll 23, .exe 5, (none) 2)

## Summary
- 2059 nodes · 4708 edges · 166 communities (72 shown, 94 thin omitted)
- Extraction: 91% EXTRACTED · 9% INFERRED · 0% AMBIGUOUS · INFERRED: 442 edges (avg confidence: 0.91)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `ee15eb2d`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- PresetStore.LoadAll
- IntPtr
- steps
- MainWindow.xaml.cs
- List
- Hotkey docs: dialog and icons
- Window
- [General]
- HotkeyDialog
- WindowPickerDialog
- Window
- EventDialog.EventDialog
- История изменений
- App
- Loc.T
- Log.Write
- Tasks 4–9: шесть изолированных детекторов (параллельная фаза)
- Dark.xaml
- Light.xaml
- DesktopCapture
- AppUiSettings
- Hotkey design docs
- Scheme and snap docs
- Window
- ProfileBinding
- TextBlock
- BackupService
- Deferred settings docs
- Settings tab docs
- VoiceTriggerService
- EventBinding
- [Monitor0]
- Task 3: UI колонки «События» и диалог
- HotkeyManager
- ResourceDictionary
- [Setup]
- RoutedEventArgs
- Новые триггеры событий — дизайн
- WaveInStream
- AppSettings
- ShotViewer
- run.py
- NameMarks.SchemeName
- MainWindow.BuildEditorPanel
- EventDialog
- MainWindow.RenderProfilePreview
- PresetDialog
- RowDefinition
- Удаление существующих триггеров событий — короткий дизайн
- Решение
- MainWindow.CreateFromCurrentState
- ForegroundTrigger
- Canvas
- EventDialog.BuildParam
- AGENTS.md — проект Desktop Schematics
- Program.Main
- Дизайн: единицы простоя и отступы редакторов событий
- CheckBox
- WindowEntryDto
- Дизайн: выбор раскладки окон и событие «Процесс»
- DisplayModes.GetResolutions
- ComboBox
- MainWindow
- Дизайн: колонка «События» (вкладка «Сценарии»)
- ProfileDialog
- Подменю «Пресеты» в трее — короткий дизайн
- ProcessTrigger
- HotkeyBinding
- ListBox
- EventRecord
- Preset
- Src
- MainWindow.RefreshEvents
- [DesktopOK]
- ProfileCompatibility.Check
- Review Focus
- Подменю «Значки» и «Окна» в меню трея — план реализации
- IconPreviewImage
- Вертикальные разграничители колонок в диалоге «Выбор окон»
- D
- DetailsPanel
- Передача состояния — Desktop Schematics
- IconLayoutStore
- ProfileItem
- TextBox
- Review Focus
- Автоматическое восстановление касания мониторов — короткий дизайн
- Идеи для будущего развития Desktop Schematics
- AddTimeButton
- TimeList
- EnabledCheck

## God Nodes (most connected - your core abstractions)
1. `MainWindow` - 203 edges
2. `Window` - 110 edges
3. `EventBinding` - 57 edges
4. `MonitorPresets` - 46 edges
5. `ShotViewer` - 44 edges
6. `WindowLayoutStore` - 42 edges
7. `BackupService` - 41 edges
8. `Preset` - 41 edges
9. `Window` - 40 edges
10. `Button` - 40 edges

## Surprising Connections (you probably didn't know these)
- `0.0.10.1b — 22.11.2026` --references--> `PreviewHelper`  [INFERRED]
  CHANGELOG.md → Desktop Schematics/PreviewHelper.cs
- `Не делаем` --references--> `DesktopCapture`  [INFERRED]
  docs/superpowers/specs/2026-11-21-screenshot-settings-design.md → Desktop Schematics/Services.Capture.cs
- `Подход к предпросмотру` --references--> `ShotViewer`  [INFERRED]
  docs/superpowers/specs/2026-11-22-profiles-design.md → Desktop Schematics/ShotViewer.Bounds.cs
- `Task 2: Модель и хранилище событий` --references--> `EventBinding`  [INFERRED]
  docs/superpowers/plans/2026-11-20-events-hybrid.md → Desktop Schematics/Events.cs
- `Task 3: UI колонки «События» и диалог` --references--> `EventBinding`  [INFERRED]
  docs/superpowers/plans/2026-11-20-events-hybrid.md → Desktop Schematics/Events.cs

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **Deferred settings apply flow** — docs_superpowers_plans_2026_11_20_settings_apply_pending_state, docs_superpowers_plans_2026_11_20_settings_apply_has_pending_changes, docs_superpowers_plans_2026_11_20_settings_apply_update_pending_markers, docs_superpowers_plans_2026_11_20_settings_apply_apply_pending_settings, docs_superpowers_plans_2026_11_20_settings_apply_dirty_markers [EXTRACTED 1.00]
- **Hotkey binding application flow** — docs_superpowers_plans_2026_11_19_hotkeys_hotkey_binding, docs_superpowers_plans_2026_11_19_hotkeys_hotkey_store, docs_superpowers_plans_2026_11_19_hotkeys_hotkey_manager, docs_superpowers_specs_2026_11_19_hotkeys_design_apply_preset_in_background, docs_superpowers_plans_2026_11_19_hotkeys_hotkey_dialog [EXTRACTED 1.00]
- **Icon operations in the Presets tab** — docs_superpowers_plans_2026_11_19_icon_buttons_btn_icons_apply, docs_superpowers_specs_2026_11_19_icon_buttons_design_btn_icons_load, docs_superpowers_plans_2026_11_19_icon_buttons_icon_layout_store, docs_superpowers_specs_2026_11_19_icon_buttons_design_icon_sidecars [EXTRACTED 1.00]

## Communities (166 total, 94 thin omitted)

### Community 1 - "IntPtr"
Cohesion: 0.15
Nodes (8): WindowLayoutStore, Dir, EnumWindowsProc, MonitorInfo, NativePoint, NativeRect, Path, WindowPlacement

### Community 2 - "steps"
Cohesion: 0.13
Nodes (14): runs-on, steps, jobs, build-and-verify, name, on, pull_request, push (+6 more)

### Community 4 - "List"
Cohesion: 0.07
Nodes (24): MonitorInfo, Header, OrientIndex, Summary, MonitorService, StateCheck, CfgMonitor, PresetLayout (+16 more)

### Community 5 - "Hotkey docs: dialog and icons"
Cohesion: 0.08
Nodes (31): FromPreset / None constants, IconCombo, IconLayoutStore.List, verify_hotkey_dialog_two_choices.ps1, BtnIconsApply_Click, DesktopOkLoad, IconLayoutStore, Icon library (IconList) (+23 more)

### Community 6 - "Window"
Cohesion: 0.06
Nodes (53): EventTypeName, HotkeyTooltip, DisplayName, enabled, Info, IsMouseOver, Preset, Result (+45 more)

### Community 7 - "[General]"
Cohesion: 0.09
Nodes (22): AlwaysOnTop, AlwaysOnTopMonitorPreview, AutoRefresh, CopySetMonitorsMode, DrawCursorPreview, HideInactiveMonitors, LoadConfigUseMonitorID, LoadConfigUseSerialNumber (+14 more)

### Community 8 - "HotkeyDialog"
Cohesion: 0.08
Nodes (16): BtnCancel, BtnOk, ComboText, ErrorText, IconCombo, PresetCombo, Window, WindowCombo (+8 more)

### Community 9 - "WindowPickerDialog"
Cohesion: 0.06
Nodes (28): Monitor, Proc, Selected, Title, WindowInfo, bd, BtnCancel, BtnOk (+20 more)

### Community 10 - "Window"
Cohesion: 0.17
Nodes (14): ApplyIconsCheck, ApplySchemeCheck, ApplyWindowsCheck, CancelButton, IconsList, NameBox, OkButton, SchemeList (+6 more)

### Community 11 - "EventDialog.EventDialog"
Cohesion: 0.29
Nodes (4): Description, EventStore, HistoryPath, Marker

### Community 12 - "История изменений"
Cohesion: 0.12
Nodes (16): 0.0.10.1b — 22.11.2026, 0.0.6 beta — 22.11.2026, 0.0.7 beta — 22.11.2026, 0.0.8.1b — 22.11.2026, 0.0.8.2b — 22.11.2026, 0.0.8.3b — 22.11.2026, 0.0.8.4b — 22.11.2026, 0.0.8b — 22.11.2026 (+8 more)

### Community 14 - "Loc.T"
Cohesion: 0.12
Nodes (3): RenameDialog, Result, Loc

### Community 15 - "Log.Write"
Cohesion: 0.14
Nodes (9): Tools, Dok, EventsDir, HotkeysDir, Mmt, PresetFilesDir, PresetsDir, SettingsPath (+1 more)

### Community 16 - "Tasks 4–9: шесть изолированных детекторов (параллельная фаза)"
Cohesion: 0.16
Nodes (10): IdleTrigger, LASTINPUTINFO, Task 10: Общая верификация фазы детекторов, Task 4: `EventTriggers.Schedule.cs` — расписание, Task 5: `EventTriggers.Idle.cs` — простой, Task 6: `EventTriggers.Power.cs` — питание, Task 7: `EventTriggers.Monitor.cs` — конкретный монитор, Task 8: `EventTriggers.Foreground.cs` — приложение в фокусе (+2 more)

### Community 19 - "DesktopCapture"
Cohesion: 0.10
Nodes (7): Структура, DesktopCapture, DesktopRect, Height, Width, EnumMonitorProc, EnumWindowsProc

### Community 20 - "AppUiSettings"
Cohesion: 0.17
Nodes (13): AppUiSettings, ForbidScreenshots, Marks, RunInBackground, ShowLog, Намерение, Не делаем, Оговорки (+5 more)

### Community 21 - "Hotkey design docs"
Cohesion: 0.25
Nodes (11): AppSettings.Hotkeys, HotkeyBinding, HotkeyDialog, HotkeyManager, HotkeyStore, MOD_NOREPEAT / WM_HOTKEY dedupe, Scenarios tab (Сценарии), app.settings.json hotkeys key (+3 more)

### Community 22 - "Scheme and snap docs"
Cohesion: 0.22
Nodes (11): RenderScheme, SchemeCanvas, Scheme panning, schemePanX / schemePanY, FinishDrag, No gaps / no overlaps invariant, RectFits, SnapToggle (+3 more)

### Community 23 - "Window"
Cohesion: 0.11
Nodes (30): DelayLabel, DelayPanel, ErrorText, ForegroundCombo, ForegroundModeCombo, ForegroundPanel, IconCombo, IdlePanel (+22 more)

### Community 24 - "ProfileBinding"
Cohesion: 0.22
Nodes (8): ProfileBinding, applyIcons, applyScheme, applyWindows, icons, name, scheme, windows

### Community 25 - "TextBlock"
Cohesion: 0.12
Nodes (17): Description, EventText, HotkeyText, IconDetails, IconPreviewHint, LangLabel, LogLabel, PreviewHint (+9 more)

### Community 26 - "BackupService"
Cohesion: 0.05
Nodes (23): EventTypeNameConverter, HotkeyTooltipConverter, BackupService, BackupManifest, checksums, created, events, hotkeys (+15 more)

### Community 27 - "Deferred settings docs"
Cohesion: 0.31
Nodes (9): ApplyPendingSettings, BtnSettingsApply, Dirty markers (Accent), HasPendingChanges, Pending settings state, RebuildUiPublic, SettingsThemeCombo / SettingsLangCombo, UpdatePendingMarkers (+1 more)

### Community 28 - "Settings tab docs"
Cohesion: 0.32
Nodes (8): AppUiSettings, Loc.En localization, NameMarks / Marks, RebuildUi tab restoration, ShowLog, app.ui.settings.json, NameMarks, Settings tab (fifth tab)

### Community 29 - "VoiceTriggerService"
Cohesion: 0.08
Nodes (27): VoiceTriggerService, Instance, IsListening, WaveInCaps, VoiceSettings, allowRecording, deviceIndex, language (+19 more)

### Community 30 - "EventBinding"
Cohesion: 0.07
Nodes (26): EventBinding, delay, enabled, icons, param, preset, type, voiceMode (+18 more)

### Community 31 - "[Monitor0]"
Cohesion: 0.15
Nodes (12): BitsPerPixel, DisplayFlags, DisplayFrequency, DisplayOrientation, Height, MonitorID, Name, PositionX (+4 more)

### Community 32 - "Task 3: UI колонки «События» и диалог"
Cohesion: 0.22
Nodes (8): EventCreateMarker, Global Constraints, Review Focus, Task 1: Общий стиль карточки привязки, Task 3: UI колонки «События» и диалог, Task 4: EventManager и общий путь применения, Task 5: Локализация и итоговая проверка, События и карточки сценариев: Implementation Plan

### Community 33 - "HotkeyManager"
Cohesion: 0.23
Nodes (5): HotkeyManager, Локализация, Общий путь применения, Решение: как это строится, Слушатель событий — новый файл `Events.cs` / `EventManager.cs`

### Community 34 - "ResourceDictionary"
Cohesion: 0.09
Nodes (25): HasItems, IsDropDownOpen, IsReadOnly, IsSubmenuOpen, ViewportSize, arrow, bd, box (+17 more)

### Community 35 - "[Setup]"
Cohesion: 0.06
Nodes (30): if CurPageID, if CurUninstallStep, english.DesktopIcon, english.ProgramFilesError, russian.DesktopIcon, russian.ProgramFilesError, [Code], [CustomMessages] (+22 more)

### Community 36 - "RoutedEventArgs"
Cohesion: 0.07
Nodes (19): AutoStart, Global Constraints, Review Focus, Task 1: RED-харнесс и регистрация, Task 2: GREEN — модель, UI, guards, удаление, Task 3: проверки и деплой, Настройки скриншотов Implementation Plan, Global Constraints (+11 more)

### Community 37 - "Новые триггеры событий — дизайн"
Cohesion: 0.10
Nodes (20): UI (`EventDialog.xaml`, `EventDialog.xaml.cs`), Антицели, Архитектура детекции, Вычислитель условий (новый файл `EventTriggers.cs`, добавить в `csproj`), Главное окно (`MainWindow.xaml.cs`), Локализация (`Settings.cs`), Менеджер (`Events.cs`, `EventManager`), Модель (`Events.cs`) (+12 more)

### Community 38 - "WaveInStream"
Cohesion: 0.07
Nodes (13): WaveInStream, CanRead, CanSeek, CanWrite, GCHeader, Owner, Pointer, Length (+5 more)

### Community 39 - "AppSettings"
Cohesion: 0.31
Nodes (7): AppSettings, EffectiveLang, EffectiveTheme, English, Hotkeys, Lang, Theme

### Community 40 - "ShotViewer"
Cohesion: 0.07
Nodes (8): PreviewHelper, ShotViewer, CompareShot, Category, DisplayName, Name, Path, Task 2: Общий предпросмотр без дублирования

### Community 42 - "NameMarks.SchemeName"
Cohesion: 0.12
Nodes (18): IconItem, DisplayName, Name, Saved, WindowItem, DisplayName, Name, Saved (+10 more)

### Community 43 - "MainWindow.BuildEditorPanel"
Cohesion: 0.13
Nodes (11): WakeWordPanel, EditableMonitor, Global Constraints, Review Focus, Task 1: RED-харнесс проверки связности схемы, Task 2: GREEN — реализация автоисправления, Task 3: Проверки и деплой, Автоматическое восстановление касания мониторов — план реализации (+3 more)

### Community 46 - "PresetDialog"
Cohesion: 0.05
Nodes (35): ImportDialog, Selected, EventItemTemplateSelector, CreateTemplate, EntryTemplate, HistoryTemplate, HotkeyCreateMarker, HotkeyItemTemplateSelector (+27 more)

### Community 47 - "RowDefinition"
Cohesion: 0.67
Nodes (3): LogRow, PreviewRow, RowDefinition

### Community 48 - "Удаление существующих триггеров событий — короткий дизайн"
Cohesion: 0.14
Nodes (13): `EventDialog.xaml.cs`, `MainWindow.xaml.cs`, `Settings.cs`, Антицели, Намерение, Не цели, Ограничения, Подходы (+5 more)

### Community 50 - "Решение"
Cohesion: 0.18
Nodes (10): 1. Граница данных, 2. Версия, 3. Свежесть бинарников, 4. Харнессы в репозитории, 5. Локализация и XAML, Намерение, Ограничения, Политика данных и релиз (+2 more)

### Community 52 - "ForegroundTrigger"
Cohesion: 0.24
Nodes (7): ForegroundTrigger, Review Focus, Task 1: Модель и валидация, Task 2: Детектор «Процесс», Task 3: Диалоги, Task 4: Применение раскладки окон, Task 5: Релиз

### Community 53 - "Canvas"
Cohesion: 0.50
Nodes (4): PreviewCanvas, ProfilePreviewCanvas, SchemeCanvas, Canvas

### Community 54 - "EventDialog.BuildParam"
Cohesion: 0.16
Nodes (12): Global Constraints, Review Focus, Task 1: UI «Простого» и отступы редакторов, Task 2: Локализация новых подписей, Task 3: Полная верификация, Единицы простоя и отступы редакторов — Implementation Plan, Task 12: Диалог правила — типизированные редакторы и задержка, Code-behind (`EventDialog.xaml.cs`) (+4 more)

### Community 55 - "AGENTS.md — проект Desktop Schematics"
Cohesion: 0.13
Nodes (14): AGENTS.md — проект Desktop Schematics, Жёсткие запреты, Жёсткие запреты, Код и архитектура, Память, Полезные детали, Рабочий процесс (важно), Сборка (+6 more)

### Community 57 - "Дизайн: единицы простоя и отступы редакторов событий"
Cohesion: 0.22
Nodes (8): Approaches, Goals, Non-goals, Дизайн: единицы простоя и отступы редакторов событий, Намерение, Ограничения, Текущее состояние, Что остаётся исполнителю

### Community 58 - "CheckBox"
Cohesion: 0.12
Nodes (16): ApplyIconsCheck, ApplySchemeCheck, ApplyWindowsCheck, ApplyWithIconsCheck, PreviewIconsCheck, PreviewSchemeCheck, PreviewWindowsCheck, SettingsAutostart (+8 more)

### Community 60 - "WindowEntryDto"
Cohesion: 0.06
Nodes (30): WindowDataDto, layouts, WindowEntry, WindowEntryDto, height, maximized, minimized, monitor (+22 more)

### Community 61 - "Дизайн: выбор раскладки окон и событие «Процесс»"
Cohesion: 0.25
Nodes (7): Дизайн: выбор раскладки окон и событие «Процесс», Намерение, Ограничения, Подходы, Решения, Цели, Что остаётся исполнителю

### Community 62 - "DisplayModes.GetResolutions"
Cohesion: 0.21
Nodes (5): DisplayDevices, DisplayModes, NativeDisplay, DEVMODE, DISPLAY_DEVICE

### Community 63 - "ComboBox"
Cohesion: 0.33
Nodes (6): IconPresetPicker, PresetPicker, SettingsLangCombo, SettingsThemeCombo, VoiceDeviceCombo, ComboBox

### Community 64 - "MainWindow"
Cohesion: 0.06
Nodes (10): MainWindow, SelectedEvent, SelectedHotkey, SelectedIcon, PreviewLabels, Selected, SelectedProfile, SelectedWindow (+2 more)

### Community 66 - "Дизайн: колонка «События» (вкладка «Сценарии»)"
Cohesion: 0.20
Nodes (9): Анти-цели, Дизайн: колонка «События» (вкладка «Сценарии»), Мои решения (можно поправить), Намерение и почему, Не-цели, Ограничения, Подходы (рассмотрены), Цели (+1 more)

### Community 68 - "Подменю «Пресеты» в трее — короткий дизайн"
Cohesion: 0.25
Nodes (7): Намерение, Не делаем, Ограничения, Подменю «Пресеты» в трее — короткий дизайн, Подход, Проверка, Цели

### Community 70 - "ProcessTrigger"
Cohesion: 0.36
Nodes (3): ProcessTrigger, Global Constraints, Окна и событие «Процесс» Implementation Plan

### Community 71 - "HotkeyBinding"
Cohesion: 0.15
Nodes (9): HotkeyBinding, combo, Description, enabled, icons, preset, windows, HotkeyStore (+1 more)

### Community 72 - "ListBox"
Cohesion: 0.10
Nodes (15): bd, CardBorder, DetailsBorder, EventList, HotkeyList, IconList, LogBox, MainTabs (+7 more)

### Community 73 - "EventRecord"
Cohesion: 0.11
Nodes (16): EventRecord, Param, Preset, Result, Time, Type, EventFile, history (+8 more)

### Community 76 - "Preset"
Cohesion: 0.12
Nodes (11): Preset, created, desktopok, DisplayName, extendFirst, iconLayout, iconsSaved, Info (+3 more)

### Community 135 - "Review Focus"
Cohesion: 0.29
Nodes (6): Global Constraints, Review Focus, Task 1: RED-харнесс разграничителей, Task 2: GREEN — XAML, Task 3: проверки, деплой, Граф, коммит, Разграничители колонок в «Выборе окон» Implementation Plan

### Community 136 - "Подменю «Значки» и «Окна» в меню трея — план реализации"
Cohesion: 0.50
Nodes (3): Global Constraints, Self-Review (заполняется автором плана), Подменю «Значки» и «Окна» в меню трея — план реализации

### Community 137 - "IconPreviewImage"
Cohesion: 0.50
Nodes (4): IconPreviewImage, ProfilePreviewImage, WindowPreviewImage, Image

### Community 138 - "Вертикальные разграничители колонок в диалоге «Выбор окон»"
Cohesion: 0.33
Nodes (5): Вертикальные разграничители колонок в диалоге «Выбор окон», Намерение, Ограничения, Подходы, Решение

### Community 143 - "DetailsPanel"
Cohesion: 0.67
Nodes (3): DetailsPanel, EditorList, StackPanel

### Community 145 - "Передача состояния — Desktop Schematics"
Cohesion: 0.29
Nodes (6): Важные пути, Команды, Оговорки и ловушки, Передача состояния — Desktop Schematics, Правила пользователя (действуют), Текущее состояние

### Community 150 - "ProfileItem"
Cohesion: 0.67
Nodes (3): ProfileItem, DisplayName, Info

### Community 151 - "TextBox"
Cohesion: 0.24
Nodes (8): CommandBox, DelayBox, HourCombo, IdleTextBox, MinuteCombo, PowerPercentBox, WakeWordBox, TextBox

### Community 152 - "Review Focus"
Cohesion: 0.29
Nodes (6): Global Constraints, Review Focus, Task 1: RED-харнесс для подменю «Пресеты», Task 2: GREEN — модель, харнесс-помощник и CreateTray, Task 3: Проверки и деплой, Подменю «Пресеты» в трее Implementation Plan

### Community 154 - "Автоматическое восстановление касания мониторов — короткий дизайн"
Cohesion: 0.33
Nodes (5): Автоматическое восстановление касания мониторов — короткий дизайн, Намерение, Оговорки, Подход, Проверка

### Community 158 - "Идеи для будущего развития Desktop Schematics"
Cohesion: 0.33
Nodes (5): 1. Профили / «рабочие режимы» — рекомендуется начать с этого, 2. Безопасное применение / Undo, 3. Умное расписание, 4. Перенос настроек одним файлом, Идеи для будущего развития Desktop Schematics

### Community 159 - "AddTimeButton"
Cohesion: 0.40
Nodes (4): AddTimeButton, BtnCancel, BtnOk, Button

## Knowledge Gaps
- **199 isolated node(s):** `ListBox`, `Label`, `CheckBox`, `Binding`, `type` (+194 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 776 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **94 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `MainWindow` connect `MainWindow` to `PresetStore.LoadAll`, `MainWindow.xaml.cs`, `List`, `Window`, `HotkeyDialog`, `Loc.T`, `Log.Write`, `ProfileItem`, `ProfileBinding`, `App.App_Startup`, `EventBinding`, `Task 3: UI колонки «События» и диалог`, `RoutedEventArgs`, `ShotViewer`, `NameMarks.SchemeName`, `MainWindow.BuildEditorPanel`, `EventDialog`, `MainWindow.RenderProfilePreview`, `PresetDialog`, `MainWindow.CreateFromCurrentState`, `MainWindow.EditProfile`, `MainWindow.BtnIconsSave_Click`, `HotkeyBinding`, `Preset`, `MainWindow.RefreshEvents`?**
  _High betweenness centrality (0.192) - this node is a cross-community bridge._
- **Are the 5 inferred relationships involving `MainWindow` (e.g. with `App.ShowMain()` and `Task 4: EventManager и общий путь применения`) actually correct?**
  _`MainWindow` has 5 INFERRED edges - model-reasoned connections that need verification._
- **What connects `ListBox`, `Label`, `CheckBox` to the rest of the system?**
  _199 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `IntPtr` be split into smaller, more focused modules?**
  _Cohesion score 0.1495798319327731 - nodes in this community are weakly interconnected._
- **Why does `Window` connect `Window` to `MainWindow`, `RoutedEventArgs`, `ListBox`, `IconPreviewImage`, `DetailsPanel`, `RowDefinition`, `Canvas`, `TextBlock`, `CheckBox`, `ComboBox`?**
  _High betweenness centrality (0.069) - this node is a cross-community bridge._
- **Should `steps` be split into smaller, more focused modules?**
  _Cohesion score 0.13333333333333333 - nodes in this community are weakly interconnected._
- **Why does `EventDialog` connect `EventDialog` to `MainWindow.xaml.cs`, `List`, `TimeList`, `EventDialog.EventDialog`, `MainWindow.RefreshEvents`, `PresetDialog`, `Window`, `EventDialog.BuildParam`, `TextBox`, `EventBinding`, `AddTimeButton`?**
  _High betweenness centrality (0.057) - this node is a cross-community bridge._