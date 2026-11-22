# Graph Report - Desktop Schematics  (2026-11-22)

## Corpus Check
- 196 files · ~124,411 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 42 file(s) not represented in the graph (top: .dll 23, .exe 16, (none) 2)

## Summary
- 2127 nodes · 4835 edges · 175 communities (85 shown, 90 thin omitted)
- Extraction: 90% EXTRACTED · 10% INFERRED · 0% AMBIGUOUS · INFERRED: 463 edges (avg confidence: 0.91)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `dfbf7a34`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- PresetStore.LoadAll
- IntPtr
- steps
- MainWindow.xaml.cs
- MonitorService
- Hotkey docs: dialog and icons
- Window
- [General]
- HotkeyDialog
- WindowPickerDialog
- ProfileDialog
- EventRecord
- История изменений
- App
- MainWindow.Warn
- Tools
- Tasks 4–9: шесть изолированных детекторов (параллельная фаза)
- Dark.xaml
- Light.xaml
- DesktopCapture
- EventManager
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
- Review Focus
- Preset
- ResourceDictionary
- [Setup]
- RoutedEventArgs
- Новые триггеры событий — дизайн
- WaveInStream
- MonitorService.ApplyPreset
- ShotViewer
- run.py
- Task 3: UI колонки «События» и диалог
- MainWindow.BuildEditorPanel
- EventDialog
- PreviewHelper.RenderMonitors
- PresetDialog
- RowDefinition
- Удаление существующих триггеров событий — короткий дизайн
- Решение
- EventDialog.EventDialog
- HotkeyBinding
- Border
- EventDialog.BuildParam
- AGENTS.md — проект Desktop Schematics
- Program.Main
- Loc.T
- CheckBox
- NameMarks.SchemeName
- Log.Write
- ProfileStore.Load
- DesktopCapture.PhysicalMonitorRects
- ComboBox
- MainWindow
- Дизайн: колонка «События» (вкладка «Сценарии»)
- ShotViewer.IconShots
- Подменю «Пресеты» в трее — короткий дизайн
- Профили / рабочие режимы — дизайн
- ProcessTrigger
- ListBox
- AddTimeButton
- EventFile
- Src
- MainWindow.RefreshEvents
- [DesktopOK]
- AppSettings
- Review Focus
- ForegroundTrigger
- MainWindow.IconPreview_Click
- Вертикальные разграничители колонок в диалоге «Выбор окон»
- Автоматическое восстановление касания мониторов — план реализации
- StackPanel
- IconLayoutStore
- List
- ProfileCompatibility.Check
- WindowEntryDto
- Автоматическое восстановление касания мониторов — короткий дизайн
- Идеи для будущего развития Desktop Schematics
- TextBox
- Canvas
- ProfileItem
- AppUiSettings
- HotkeyManager
- Дизайн: выбор раскладки окон и событие «Процесс»
- IconItem
- WindowItem
- ErrorText
- DelayLabel
- CheckBox
- MainTabs
- LogBox

## God Nodes (most connected - your core abstractions)
1. `MainWindow` - 204 edges
2. `Window` - 109 edges
3. `EventBinding` - 65 edges
4. `MonitorPresets` - 47 edges
5. `Window` - 47 edges
6. `Preset` - 44 edges
7. `ShotViewer` - 44 edges
8. `WindowLayoutStore` - 42 edges
9. `BackupService` - 41 edges
10. `App` - 39 edges

## Surprising Connections (you probably didn't know these)
- `Task 3: Каркас вычислителя условий и регистрация файлов в csproj` --references--> `EventBinding`  [INFERRED]
  docs/superpowers/plans/2026-11-20-new-event-triggers.md → Desktop Schematics/Events.cs
- `0.0.10b — 22.11.2026` --references--> `PreviewHelper`  [INFERRED]
  CHANGELOG.md → Desktop Schematics/PreviewHelper.cs
- `Что не входит` --references--> `ProfileCompatibility`  [INFERRED]
  docs/superpowers/specs/2026-11-22-binding-profiles-design.md → Desktop Schematics/Profiles.Compatibility.cs
- `Не делаем` --references--> `DesktopCapture`  [INFERRED]
  docs/superpowers/specs/2026-11-21-screenshot-settings-design.md → Desktop Schematics/Services.Capture.cs
- `Подход к предпросмотру` --references--> `ShotViewer`  [INFERRED]
  docs/superpowers/specs/2026-11-22-profiles-design.md → Desktop Schematics/ShotViewer.Bounds.cs

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **Deferred settings apply flow** — docs_superpowers_plans_2026_11_20_settings_apply_pending_state, docs_superpowers_plans_2026_11_20_settings_apply_has_pending_changes, docs_superpowers_plans_2026_11_20_settings_apply_update_pending_markers, docs_superpowers_plans_2026_11_20_settings_apply_apply_pending_settings, docs_superpowers_plans_2026_11_20_settings_apply_dirty_markers [EXTRACTED 1.00]
- **Hotkey binding application flow** — docs_superpowers_plans_2026_11_19_hotkeys_hotkey_binding, docs_superpowers_plans_2026_11_19_hotkeys_hotkey_store, docs_superpowers_plans_2026_11_19_hotkeys_hotkey_manager, docs_superpowers_specs_2026_11_19_hotkeys_design_apply_preset_in_background, docs_superpowers_plans_2026_11_19_hotkeys_hotkey_dialog [EXTRACTED 1.00]
- **Icon operations in the Presets tab** — docs_superpowers_plans_2026_11_19_icon_buttons_btn_icons_apply, docs_superpowers_specs_2026_11_19_icon_buttons_design_btn_icons_load, docs_superpowers_plans_2026_11_19_icon_buttons_icon_layout_store, docs_superpowers_specs_2026_11_19_icon_buttons_design_icon_sidecars [EXTRACTED 1.00]

## Communities (175 total, 90 thin omitted)

### Community 1 - "IntPtr"
Cohesion: 0.14
Nodes (9): WindowInfo, WindowLayoutStore, Dir, EnumWindowsProc, MonitorInfo, NativePoint, NativeRect, Path (+1 more)

### Community 2 - "steps"
Cohesion: 0.13
Nodes (14): runs-on, steps, jobs, build-and-verify, name, on, pull_request, push (+6 more)

### Community 3 - "MainWindow.xaml.cs"
Cohesion: 0.12
Nodes (3): MonitorPresets, D, WaitCondition

### Community 5 - "Hotkey docs: dialog and icons"
Cohesion: 0.08
Nodes (31): FromPreset / None constants, IconCombo, IconLayoutStore.List, verify_hotkey_dialog_two_choices.ps1, BtnIconsApply_Click, DesktopOkLoad, IconLayoutStore, Icon library (IconList) (+23 more)

### Community 6 - "Window"
Cohesion: 0.07
Nodes (51): EventTypeName, HotkeyTooltip, DisplayName, enabled, Info, IsMouseOver, IsNew, Preset (+43 more)

### Community 7 - "[General]"
Cohesion: 0.09
Nodes (22): AlwaysOnTop, AlwaysOnTopMonitorPreview, AutoRefresh, CopySetMonitorsMode, DrawCursorPreview, HideInactiveMonitors, LoadConfigUseMonitorID, LoadConfigUseSerialNumber (+14 more)

### Community 8 - "HotkeyDialog"
Cohesion: 0.06
Nodes (25): BtnCancel, BtnOk, ComboText, ErrorText, IconCombo, ModeCombo, PresetCombo, ProfileCombo (+17 more)

### Community 9 - "WindowPickerDialog"
Cohesion: 0.07
Nodes (27): Monitor, Proc, Selected, Title, bd, BtnCancel, BtnOk, ModeCombo (+19 more)

### Community 10 - "ProfileDialog"
Cohesion: 0.11
Nodes (16): ApplyIconsCheck, ApplySchemeCheck, ApplyWindowsCheck, CancelButton, IconsList, NameBox, OkButton, SchemeList (+8 more)

### Community 11 - "EventRecord"
Cohesion: 0.14
Nodes (13): EventRecord, Param, Preset, Result, Time, Type, EventStoreData, history (+5 more)

### Community 12 - "История изменений"
Cohesion: 0.07
Nodes (26): 0.0.10.1b — 22.11.2026, 0.0.10.2b — 22.11.2026, 0.0.10.3b — 22.11.2026, 0.0.10.4b — 22.11.2026, 0.0.10.5b — 22.11.2026, 0.0.10.6b — 22.11.2026, 0.0.10.7b — 22.11.2026, 0.0.10.8b — 22.11.2026 (+18 more)

### Community 13 - "App"
Cohesion: 0.06
Nodes (18): Application, App, Global Constraints, Self-Review (заполняется автором плана), Подменю «Значки» и «Окна» в меню трея — план реализации, Global Constraints, Review Focus, Task 1: RED-харнесс для подменю «Пресеты» (+10 more)

### Community 15 - "Tools"
Cohesion: 0.13
Nodes (10): Tools, Dok, EventsDir, HotkeysDir, Mmt, PresetFilesDir, PresetsDir, SettingsPath (+2 more)

### Community 16 - "Tasks 4–9: шесть изолированных детекторов (параллельная фаза)"
Cohesion: 0.16
Nodes (10): IdleTrigger, LASTINPUTINFO, Task 10: Общая верификация фазы детекторов, Task 4: `EventTriggers.Schedule.cs` — расписание, Task 5: `EventTriggers.Idle.cs` — простой, Task 6: `EventTriggers.Power.cs` — питание, Task 7: `EventTriggers.Monitor.cs` — конкретный монитор, Task 8: `EventTriggers.Foreground.cs` — приложение в фокусе (+2 more)

### Community 19 - "DesktopCapture"
Cohesion: 0.11
Nodes (4): Структура, DesktopCapture, EnumMonitorProc, EnumWindowsProc

### Community 20 - "EventManager"
Cohesion: 0.24
Nodes (4): EventManager, EventTriggers, Task 11: `EventManager` — таймер, состояния, задержка B, гейтирование, `Events.cs`

### Community 21 - "Hotkey design docs"
Cohesion: 0.25
Nodes (11): AppSettings.Hotkeys, HotkeyBinding, HotkeyDialog, HotkeyManager, HotkeyStore, MOD_NOREPEAT / WM_HOTKEY dedupe, Scenarios tab (Сценарии), app.settings.json hotkeys key (+3 more)

### Community 22 - "Scheme and snap docs"
Cohesion: 0.22
Nodes (11): RenderScheme, SchemeCanvas, Scheme panning, schemePanX / schemePanY, FinishDrag, No gaps / no overlaps invariant, RectFits, SnapToggle (+3 more)

### Community 23 - "Window"
Cohesion: 0.13
Nodes (27): DelayPanel, ForegroundCombo, ForegroundModeCombo, ForegroundPanel, IconCombo, IdlePanel, ModeCombo, MonitorCombo (+19 more)

### Community 24 - "ProfileBinding"
Cohesion: 0.20
Nodes (11): ProfileBinding, applyIcons, applyScheme, applyWindows, Description, icons, name, scheme (+3 more)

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
Cohesion: 0.08
Nodes (19): EventBinding, delay, enabled, icons, param, preset, profile, profileIcons (+11 more)

### Community 31 - "[Monitor0]"
Cohesion: 0.15
Nodes (12): BitsPerPixel, DisplayFlags, DisplayFrequency, DisplayOrientation, Height, MonitorID, Name, PositionX (+4 more)

### Community 32 - "Review Focus"
Cohesion: 0.20
Nodes (8): Global Constraints, Review Focus, Task 13: Главное окно — редактирование, дублирование, карточка, Reload, Task 15: Интеграция, полный прогон, деплой, Task 1: Модель правила — `param`, `delay`, шесть типов, валидация, Task 2: Локализация новых типов и редакторов, Task 3: Каркас вычислителя условий и регистрация файлов в csproj, Новые триггеры событий — Implementation Plan

### Community 33 - "Preset"
Cohesion: 0.13
Nodes (13): SelectedPresetName, MonitorRef, Preset, created, desktopok, DisplayName, extendFirst, iconLayout (+5 more)

### Community 34 - "ResourceDictionary"
Cohesion: 0.09
Nodes (25): HasItems, IsDropDownOpen, IsReadOnly, IsSubmenuOpen, ViewportSize, arrow, bd, box (+17 more)

### Community 35 - "[Setup]"
Cohesion: 0.06
Nodes (30): if CurPageID, if CurUninstallStep, english.DesktopIcon, english.ProgramFilesError, russian.DesktopIcon, russian.ProgramFilesError, [Code], [CustomMessages] (+22 more)

### Community 36 - "RoutedEventArgs"
Cohesion: 0.09
Nodes (10): AutoStart, Review Focus, Task 1: RED-харнесс и регистрация, Task 2: GREEN — модель, UI, guards, удаление, Task 3: проверки и деплой, Global Constraints, Review Focus, Task 1: RED-харнесс (+2 more)

### Community 37 - "Новые триггеры событий — дизайн"
Cohesion: 0.10
Nodes (20): UI (`EventDialog.xaml`, `EventDialog.xaml.cs`), Антицели, Архитектура детекции, Вычислитель условий (новый файл `EventTriggers.cs`, добавить в `csproj`), Главное окно (`MainWindow.xaml.cs`), Локализация (`Settings.cs`), Менеджер (`Events.cs`, `EventManager`), Модель (`Events.cs`) (+12 more)

### Community 38 - "WaveInStream"
Cohesion: 0.07
Nodes (13): WaveInStream, CanRead, CanSeek, CanWrite, GCHeader, Owner, Pointer, Length (+5 more)

### Community 39 - "MonitorService.ApplyPreset"
Cohesion: 0.13
Nodes (15): Review Focus, Task 1: RED-харнесс и регистрация в агрегаторе, Task 2: Реализация подменю (GREEN), Task 3: Интеграция, проверки и деплой, Локализация, Монтаж в коде, Намерение, Не делаем (+7 more)

### Community 42 - "Task 3: UI колонки «События» и диалог"
Cohesion: 0.22
Nodes (8): EventCreateMarker, Global Constraints, Review Focus, Task 1: Общий стиль карточки привязки, Task 3: UI колонки «События» и диалог, Task 4: EventManager и общий путь применения, Task 5: Локализация и итоговая проверка, События и карточки сценариев: Implementation Plan

### Community 43 - "MainWindow.BuildEditorPanel"
Cohesion: 0.14
Nodes (9): WakeWordPanel, EditableMonitor, Review Focus, Task 1: RED-харнесс проверки связности схемы, Task 2: GREEN — реализация автоисправления, Task 3: Проверки и деплой, Решение, Что найдено в коде (+1 more)

### Community 44 - "EventDialog"
Cohesion: 0.13
Nodes (7): PresetCombo, TimeList, TypeCombo, EventDialog, Binding, ListBox, Task 12: Диалог правила — типизированные редакторы и задержка

### Community 45 - "PreviewHelper.RenderMonitors"
Cohesion: 0.18
Nodes (8): PreviewHelper, Global Constraints, Review Focus, Task 2: Общий предпросмотр без дублирования, Task 3: Вкладка «Профили», диалог и применение, Task 4: DATA-политика и совместимость, Task 5: Релиз `0.0.10b`, Профили Implementation Plan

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

### Community 51 - "EventDialog.EventDialog"
Cohesion: 0.29
Nodes (3): EventStore, HistoryPath, Marker

### Community 52 - "HotkeyBinding"
Cohesion: 0.12
Nodes (14): HotkeyBinding, combo, Description, enabled, icons, preset, profile, profileIcons (+6 more)

### Community 53 - "Border"
Cohesion: 0.50
Nodes (4): bd, CardBorder, DetailsBorder, Border

### Community 54 - "EventDialog.BuildParam"
Cohesion: 0.10
Nodes (19): Global Constraints, Review Focus, Task 1: UI «Простого» и отступы редакторов, Task 2: Локализация новых подписей, Task 3: Полная верификация, Единицы простоя и отступы редакторов — Implementation Plan, Approaches, Code-behind (`EventDialog.xaml.cs`) (+11 more)

### Community 55 - "AGENTS.md — проект Desktop Schematics"
Cohesion: 0.13
Nodes (14): AGENTS.md — проект Desktop Schematics, Жёсткие запреты, Жёсткие запреты, Код и архитектура, Память, Полезные детали, Рабочий процесс (важно), Сборка (+6 more)

### Community 57 - "Loc.T"
Cohesion: 0.10
Nodes (5): PickerCreateText, RenameDialog, Result, Проверка, Решения

### Community 58 - "CheckBox"
Cohesion: 0.12
Nodes (16): ApplyIconsCheck, ApplySchemeCheck, ApplyWindowsCheck, ApplyWithIconsCheck, PreviewIconsCheck, PreviewSchemeCheck, PreviewWindowsCheck, SettingsAutostart (+8 more)

### Community 59 - "NameMarks.SchemeName"
Cohesion: 0.37
Nodes (5): Description, NameMarks, Task 2: Модель и хранилище событий, Task 1: Модель, помощник и обратная совместимость, Task 1: Модель, хранилище и метки имён

### Community 60 - "Log.Write"
Cohesion: 0.11
Nodes (11): 0.0.7 beta — 22.11.2026, Log, WindowDataDto, layouts, WindowEntry, WindowLayout, WindowLayoutDto, mode (+3 more)

### Community 61 - "ProfileStore.Load"
Cohesion: 0.11
Nodes (16): BindingProfiles, Global Constraints, Review Focus, Task 2: Диалоги — режим, профиль и чекбоксы, Task 3: Применение профиля в горячих клавишах и событиях, Task 4: Обновление устаревшего утверждения плана, версия и релиз 0.0.11b, Task 5: GUI-проверка создания карточек, Привязка профилей к горячим клавишам и событиям Implementation Plan (+8 more)

### Community 62 - "DesktopCapture.PhysicalMonitorRects"
Cohesion: 0.17
Nodes (8): DesktopRect, Height, Width, DisplayDevices, DisplayModes, NativeDisplay, DEVMODE, DISPLAY_DEVICE

### Community 63 - "ComboBox"
Cohesion: 0.33
Nodes (6): IconPresetPicker, PresetPicker, SettingsLangCombo, SettingsThemeCombo, VoiceDeviceCombo, ComboBox

### Community 64 - "MainWindow"
Cohesion: 0.06
Nodes (9): MainWindow, SelectedEvent, SelectedHotkey, SelectedIcon, PreviewLabels, Selected, SelectedProfile, SelectedWindow (+1 more)

### Community 66 - "Дизайн: колонка «События» (вкладка «Сценарии»)"
Cohesion: 0.20
Nodes (9): Анти-цели, Дизайн: колонка «События» (вкладка «Сценарии»), Мои решения (можно поправить), Намерение и почему, Не-цели, Ограничения, Подходы (рассмотрены), Цели (+1 more)

### Community 67 - "ShotViewer.IconShots"
Cohesion: 0.21
Nodes (5): CompareShot, Category, DisplayName, Name, Path

### Community 68 - "Подменю «Пресеты» в трее — короткий дизайн"
Cohesion: 0.29
Nodes (6): Намерение, Не делаем, Ограничения, Подменю «Пресеты» в трее — короткий дизайн, Подход, Цели

### Community 70 - "Профили / рабочие режимы — дизайн"
Cohesion: 0.20
Nodes (9): Интерфейс, Метки имён, Подход к предпросмотру, Проверка совместимости по мониторам, Проверки, Профили / рабочие режимы — дизайн, Релиз, Цель (+1 more)

### Community 71 - "ProcessTrigger"
Cohesion: 0.36
Nodes (3): ProcessTrigger, Global Constraints, Окна и событие «Процесс» Implementation Plan

### Community 72 - "ListBox"
Cohesion: 0.29
Nodes (7): EventList, HotkeyList, IconList, PresetList, ProfilesList, WindowList, ListBox

### Community 73 - "AddTimeButton"
Cohesion: 0.40
Nodes (4): AddTimeButton, BtnCancel, BtnOk, Button

### Community 76 - "EventFile"
Cohesion: 0.50
Nodes (3): EventFile, history, rules

### Community 131 - "AppSettings"
Cohesion: 0.31
Nodes (7): AppSettings, EffectiveLang, EffectiveTheme, English, Hotkeys, Lang, Theme

### Community 135 - "Review Focus"
Cohesion: 0.29
Nodes (6): Global Constraints, Review Focus, Task 1: RED-харнесс разграничителей, Task 2: GREEN — XAML, Task 3: проверки, деплой, Граф, коммит, Разграничители колонок в «Выборе окон» Implementation Plan

### Community 136 - "ForegroundTrigger"
Cohesion: 0.24
Nodes (7): ForegroundTrigger, Review Focus, Task 1: Модель и валидация, Task 2: Детектор «Процесс», Task 3: Диалоги, Task 4: Применение раскладки окон, Task 5: Релиз

### Community 137 - "MainWindow.IconPreview_Click"
Cohesion: 0.40
Nodes (4): IconPreviewImage, ProfilePreviewImage, WindowPreviewImage, Image

### Community 138 - "Вертикальные разграничители колонок в диалоге «Выбор окон»"
Cohesion: 0.33
Nodes (5): Вертикальные разграничители колонок в диалоге «Выбор окон», Намерение, Ограничения, Подходы, Решение

### Community 143 - "StackPanel"
Cohesion: 0.50
Nodes (4): DetailsPanel, EditorList, ProfileCard, StackPanel

### Community 150 - "List"
Cohesion: 0.21
Nodes (6): MonitorInfo, Header, OrientIndex, Summary, CfgMonitor, PresetLayout

### Community 154 - "ProfileCompatibility.Check"
Cohesion: 0.19
Nodes (8): CompatibilityResult, ProfileCompatibility, Важные пути, Команды, Оговорки и ловушки, Передача состояния — Desktop Schematics, Правила пользователя (действуют), Текущее состояние

### Community 156 - "WindowEntryDto"
Cohesion: 0.18
Nodes (11): WindowEntryDto, height, maximized, minimized, monitor, path, proc, title (+3 more)

### Community 157 - "Автоматическое восстановление касания мониторов — короткий дизайн"
Cohesion: 0.33
Nodes (5): Автоматическое восстановление касания мониторов — короткий дизайн, Намерение, Оговорки, Подход, Проверка

### Community 158 - "Идеи для будущего развития Desktop Schematics"
Cohesion: 0.33
Nodes (5): 1. Профили / «рабочие режимы» — рекомендуется начать с этого, 2. Безопасное применение / Undo, 3. Умное расписание, 4. Перенос настроек одним файлом, Идеи для будущего развития Desktop Schematics

### Community 160 - "TextBox"
Cohesion: 0.24
Nodes (8): CommandBox, DelayBox, HourCombo, IdleTextBox, MinuteCombo, PowerPercentBox, WakeWordBox, TextBox

### Community 166 - "Canvas"
Cohesion: 0.50
Nodes (4): PreviewCanvas, ProfilePreviewCanvas, SchemeCanvas, Canvas

### Community 168 - "ProfileItem"
Cohesion: 0.50
Nodes (4): ProfileItem, DisplayName, Info, IsNew

### Community 169 - "AppUiSettings"
Cohesion: 0.14
Nodes (15): AppUiSettings, ForbidScreenshots, Marks, RunInBackground, ShowLog, Global Constraints, Настройки скриншотов Implementation Plan, Намерение (+7 more)

### Community 172 - "HotkeyManager"
Cohesion: 0.19
Nodes (5): HotkeyManager, Локализация, Общий путь применения, Решение: как это строится, Слушатель событий — новый файл `Events.cs` / `EventManager.cs`

### Community 173 - "Дизайн: выбор раскладки окон и событие «Процесс»"
Cohesion: 0.29
Nodes (6): Дизайн: выбор раскладки окон и событие «Процесс», Намерение, Ограничения, Подходы, Цели, Что остаётся исполнителю

### Community 176 - "IconItem"
Cohesion: 0.50
Nodes (4): IconItem, DisplayName, Name, Saved

### Community 177 - "WindowItem"
Cohesion: 0.50
Nodes (4): WindowItem, DisplayName, Name, Saved

### Community 178 - "ErrorText"
Cohesion: 0.67
Nodes (3): ErrorText, TimeErrorText, TextBlock

### Community 181 - "CheckBox"
Cohesion: 0.40
Nodes (5): EnabledCheck, ProfileIconsCheck, ProfileSchemeCheck, ProfileWindowsCheck, CheckBox

## Knowledge Gaps
- **210 isolated node(s):** `ListBox`, `Label`, `Binding`, `type`, `preset` (+205 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 811 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **90 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `MainWindow` connect `MainWindow` to `PresetStore.LoadAll`, `MainWindow.xaml.cs`, `Window`, `HotkeyDialog`, `MainWindow.IconPreview_Click`, `App`, `MainWindow.Warn`, `List`, `ProfileBinding`, `EventBinding`, `Preset`, `RoutedEventArgs`, `ProfileItem`, `ShotViewer`, `Task 3: UI колонки «События» и диалог`, `MainWindow.BuildEditorPanel`, `EventDialog`, `PreviewHelper.RenderMonitors`, `PresetDialog`, `IconItem`, `WindowItem`, `HotkeyBinding`, `Loc.T`, `MainWindow.BtnApplyScheme_Click`, `MainWindow.RefreshEvents`?**
  _High betweenness centrality (0.184) - this node is a cross-community bridge._
- **Are the 5 inferred relationships involving `MainWindow` (e.g. with `App.ShowMain()` and `Task 4: EventManager и общий путь применения`) actually correct?**
  _`MainWindow` has 5 INFERRED edges - model-reasoned connections that need verification._
- **What connects `ListBox`, `Label`, `Binding` to the rest of the system?**
  _210 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `IntPtr` be split into smaller, more focused modules?**
  _Cohesion score 0.14444444444444443 - nodes in this community are weakly interconnected._
- **Why does `Window` connect `Window` to `MainWindow`, `RoutedEventArgs`, `Canvas`, `ListBox`, `MainWindow.IconPreview_Click`, `StackPanel`, `RowDefinition`, `Border`, `MainTabs`, `LogBox`, `TextBlock`, `CheckBox`, `ComboBox`?**
  _High betweenness centrality (0.086) - this node is a cross-community bridge._
- **Are the 15 inferred relationships involving `EventBinding` (e.g. with `EventDialog.BtnOk_Click()` and `Task 2: Модель и хранилище событий`) actually correct?**
  _`EventBinding` has 15 INFERRED edges - model-reasoned connections that need verification._
- **Should `steps` be split into smaller, more focused modules?**
  _Cohesion score 0.13333333333333333 - nodes in this community are weakly interconnected._