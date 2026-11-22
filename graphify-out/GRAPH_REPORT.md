# Graph Report - Desktop Schematics  (2026-11-22)

## Corpus Check
- 190 files · ~120,887 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 37 file(s) not represented in the graph (top: .dll 23, .exe 11, (none) 2)

## Summary
- 2066 nodes · 4713 edges · 184 communities (84 shown, 100 thin omitted)
- Extraction: 91% EXTRACTED · 9% INFERRED · 0% AMBIGUOUS · INFERRED: 441 edges (avg confidence: 0.91)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `f96e4ca5`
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
- PresetDialog
- Review Focus
- История изменений
- Log.Write
- MainWindow.Warn
- Tools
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
- EventDialog.EventDialog
- Preset
- ResourceDictionary
- [Setup]
- MainWindow.ApplyPendingSettings
- Новые триггеры событий — дизайн
- DllImport
- AppSettings
- ShotViewer
- run.py
- Task 3: UI колонки «События» и диалог
- MainWindow.BuildEditorPanel
- EventDialog
- Review Focus
- Localizer.Apply
- RowDefinition
- Удаление существующих триггеров событий — короткий дизайн
- Решение
- EventRecord
- HotkeyBinding
- Canvas
- EventDialog.BuildParam
- AGENTS.md — проект Desktop Schematics
- Program.Main
- Loc.T
- CheckBox
- NameMarks.SchemeName
- WindowLayoutStore.ReadData
- ProcessTrigger
- DesktopCapture.PhysicalMonitorRects
- ComboBox
- MainWindow
- Review Focus
- Дизайн: колонка «События» (вкладка «Сценарии»)
- Border
- Подменю «Пресеты» в трее — короткий дизайн
- Профили / рабочие режимы — дизайн
- IconItem
- ListBox
- WindowItem
- List
- Src
- RoutedEventArgs
- [DesktopOK]
- MonitorService.ApplyPreset
- Review Focus
- ForegroundTrigger
- IconPreviewImage
- Вертикальные разграничители колонок в диалоге «Выбор окон»
- D
- StackPanel
- ProfileCompatibility.Check
- Tools.SafeName
- MainTabs
- EventManager
- Review Focus
- MainWindow.MainWindow
- Window
- WindowEntryDto
- Автоматическое восстановление касания мониторов — короткий дизайн
- Идеи для будущего развития Desktop Schematics
- TextBox
- PresetLayout.Load
- Type
- BackupManifest
- Чекбокс «Запретить создание скриншотов» и кнопка «Удалить скриншоты» — короткий дизайн
- HotkeyManager
- Дизайн: выбор раскладки окон и событие «Процесс»
- WindowLayoutStore.Load
- Подменю «Значки» и «Окна» в меню трея — короткий дизайн
- AddTimeButton
- WindowLayoutDto
- ErrorText
- TimeList
- DelayLabel
- EnabledCheck
- LogBox

## God Nodes (most connected - your core abstractions)
1. `MainWindow` - 204 edges
2. `Window` - 109 edges
3. `EventBinding` - 57 edges
4. `MonitorPresets` - 46 edges
5. `ShotViewer` - 44 edges
6. `WindowLayoutStore` - 42 edges
7. `BackupService` - 41 edges
8. `Preset` - 41 edges
9. `Window` - 40 edges
10. `App` - 39 edges

## Surprising Connections (you probably didn't know these)
- `Task 3: Каркас вычислителя условий и регистрация файлов в csproj` --references--> `EventBinding`  [INFERRED]
  docs/superpowers/plans/2026-11-20-new-event-triggers.md → Desktop Schematics/Events.cs
- `0.0.10b — 22.11.2026` --references--> `PreviewHelper`  [INFERRED]
  CHANGELOG.md → Desktop Schematics/PreviewHelper.cs
- `Не делаем` --references--> `DesktopCapture`  [INFERRED]
  docs/superpowers/specs/2026-11-21-screenshot-settings-design.md → Desktop Schematics/Services.Capture.cs
- `Подход к предпросмотру` --references--> `ShotViewer`  [INFERRED]
  docs/superpowers/specs/2026-11-22-profiles-design.md → Desktop Schematics/ShotViewer.Bounds.cs
- `Task 2: Модель и хранилище событий` --references--> `EventBinding`  [INFERRED]
  docs/superpowers/plans/2026-11-20-events-hybrid.md → Desktop Schematics/Events.cs

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **Deferred settings apply flow** — docs_superpowers_plans_2026_11_20_settings_apply_pending_state, docs_superpowers_plans_2026_11_20_settings_apply_has_pending_changes, docs_superpowers_plans_2026_11_20_settings_apply_update_pending_markers, docs_superpowers_plans_2026_11_20_settings_apply_apply_pending_settings, docs_superpowers_plans_2026_11_20_settings_apply_dirty_markers [EXTRACTED 1.00]
- **Hotkey binding application flow** — docs_superpowers_plans_2026_11_19_hotkeys_hotkey_binding, docs_superpowers_plans_2026_11_19_hotkeys_hotkey_store, docs_superpowers_plans_2026_11_19_hotkeys_hotkey_manager, docs_superpowers_specs_2026_11_19_hotkeys_design_apply_preset_in_background, docs_superpowers_plans_2026_11_19_hotkeys_hotkey_dialog [EXTRACTED 1.00]
- **Icon operations in the Presets tab** — docs_superpowers_plans_2026_11_19_icon_buttons_btn_icons_apply, docs_superpowers_specs_2026_11_19_icon_buttons_design_btn_icons_load, docs_superpowers_plans_2026_11_19_icon_buttons_icon_layout_store, docs_superpowers_specs_2026_11_19_icon_buttons_design_icon_sidecars [EXTRACTED 1.00]

## Communities (184 total, 100 thin omitted)

### Community 1 - "IntPtr"
Cohesion: 0.12
Nodes (9): WindowInfo, WindowLayoutStore, Dir, EnumWindowsProc, MonitorInfo, NativePoint, NativeRect, Path (+1 more)

### Community 2 - "steps"
Cohesion: 0.13
Nodes (14): runs-on, steps, jobs, build-and-verify, name, on, pull_request, push (+6 more)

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
Cohesion: 0.11
Nodes (6): ComboText, HotkeyDialog, KBDLLHOOKSTRUCT, LowLevelKeyboardProc, Result, TextBox

### Community 9 - "WindowPickerDialog"
Cohesion: 0.07
Nodes (26): Monitor, Proc, Selected, Title, bd, BtnCancel, BtnOk, ModeCombo (+18 more)

### Community 10 - "PresetDialog"
Cohesion: 0.06
Nodes (31): ImportDialog, Selected, BtnCancel, BtnSave, DesktopOkBox, ExtendFirstBox, MonList, NameBox (+23 more)

### Community 11 - "Review Focus"
Cohesion: 0.20
Nodes (8): Global Constraints, Review Focus, Task 13: Главное окно — редактирование, дублирование, карточка, Reload, Task 15: Интеграция, полный прогон, деплой, Task 1: Модель правила — `param`, `delay`, шесть типов, валидация, Task 2: Локализация новых типов и редакторов, Task 3: Каркас вычислителя условий и регистрация файлов в csproj, Новые триггеры событий — Implementation Plan

### Community 12 - "История изменений"
Cohesion: 0.08
Nodes (23): 0.0.10.1b — 22.11.2026, 0.0.10.2b — 22.11.2026, 0.0.10.3b — 22.11.2026, 0.0.10.4b — 22.11.2026, 0.0.10.5b — 22.11.2026, 0.0.10.6b — 22.11.2026, 0.0.10.7b — 22.11.2026, 0.0.10b — 22.11.2026 (+15 more)

### Community 13 - "Log.Write"
Cohesion: 0.10
Nodes (3): Application, App, MonitorTrigger

### Community 15 - "Tools"
Cohesion: 0.15
Nodes (9): Tools, Dok, EventsDir, HotkeysDir, Mmt, PresetFilesDir, PresetsDir, SettingsPath (+1 more)

### Community 16 - "Tasks 4–9: шесть изолированных детекторов (параллельная фаза)"
Cohesion: 0.16
Nodes (10): IdleTrigger, LASTINPUTINFO, Task 10: Общая верификация фазы детекторов, Task 4: `EventTriggers.Schedule.cs` — расписание, Task 5: `EventTriggers.Idle.cs` — простой, Task 6: `EventTriggers.Power.cs` — питание, Task 7: `EventTriggers.Monitor.cs` — конкретный монитор, Task 8: `EventTriggers.Foreground.cs` — приложение в фокусе (+2 more)

### Community 19 - "DesktopCapture"
Cohesion: 0.11
Nodes (4): Структура, DesktopCapture, EnumMonitorProc, EnumWindowsProc

### Community 20 - "AppUiSettings"
Cohesion: 0.29
Nodes (7): AppUiSettings, ForbidScreenshots, Marks, RunInBackground, ShowLog, Global Constraints, Настройки скриншотов Implementation Plan

### Community 21 - "Hotkey design docs"
Cohesion: 0.25
Nodes (11): AppSettings.Hotkeys, HotkeyBinding, HotkeyDialog, HotkeyManager, HotkeyStore, MOD_NOREPEAT / WM_HOTKEY dedupe, Scenarios tab (Сценарии), app.settings.json hotkeys key (+3 more)

### Community 22 - "Scheme and snap docs"
Cohesion: 0.22
Nodes (11): RenderScheme, SchemeCanvas, Scheme panning, schemePanX / schemePanY, FinishDrag, No gaps / no overlaps invariant, RectFits, SnapToggle (+3 more)

### Community 23 - "Window"
Cohesion: 0.14
Nodes (25): DelayPanel, ForegroundCombo, ForegroundModeCombo, ForegroundPanel, IconCombo, IdlePanel, MonitorCombo, MonitorPanel (+17 more)

### Community 24 - "ProfileBinding"
Cohesion: 0.14
Nodes (13): ProfileItem, DisplayName, Info, ProfileBinding, applyIcons, applyScheme, applyWindows, icons (+5 more)

### Community 25 - "TextBlock"
Cohesion: 0.12
Nodes (17): Description, EventText, HotkeyText, IconDetails, IconPreviewHint, LangLabel, LogLabel, PreviewHint (+9 more)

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
Cohesion: 0.11
Nodes (13): EventBinding, delay, enabled, icons, param, preset, type, voiceMode (+5 more)

### Community 31 - "[Monitor0]"
Cohesion: 0.15
Nodes (12): BitsPerPixel, DisplayFlags, DisplayFrequency, DisplayOrientation, Height, MonitorID, Name, PositionX (+4 more)

### Community 32 - "EventDialog.EventDialog"
Cohesion: 0.28
Nodes (4): Description, EventStore, HistoryPath, Marker

### Community 33 - "Preset"
Cohesion: 0.14
Nodes (11): Preset, created, desktopok, DisplayName, extendFirst, iconLayout, iconsSaved, Info (+3 more)

### Community 34 - "ResourceDictionary"
Cohesion: 0.09
Nodes (25): HasItems, IsDropDownOpen, IsReadOnly, IsSubmenuOpen, ViewportSize, arrow, bd, box (+17 more)

### Community 35 - "[Setup]"
Cohesion: 0.06
Nodes (30): if CurPageID, if CurUninstallStep, english.DesktopIcon, english.ProgramFilesError, russian.DesktopIcon, russian.ProgramFilesError, [Code], [CustomMessages] (+22 more)

### Community 36 - "MainWindow.ApplyPendingSettings"
Cohesion: 0.13
Nodes (16): Review Focus, Task 1: RED-харнесс и регистрация, Task 2: GREEN — модель, UI, guards, удаление, Task 3: проверки и деплой, Global Constraints, Review Focus, Task 1: RED-харнесс, Task 2: GREEN-реализация и проверки (+8 more)

### Community 37 - "Новые триггеры событий — дизайн"
Cohesion: 0.10
Nodes (20): UI (`EventDialog.xaml`, `EventDialog.xaml.cs`), Антицели, Архитектура детекции, Вычислитель условий (новый файл `EventTriggers.cs`, добавить в `csproj`), Главное окно (`MainWindow.xaml.cs`), Локализация (`Settings.cs`), Менеджер (`Events.cs`, `EventManager`), Модель (`Events.cs`) (+12 more)

### Community 38 - "DllImport"
Cohesion: 0.08
Nodes (13): WaveInStream, CanRead, CanSeek, CanWrite, GCHeader, Owner, Pointer, Length (+5 more)

### Community 39 - "AppSettings"
Cohesion: 0.31
Nodes (7): AppSettings, EffectiveLang, EffectiveTheme, English, Hotkeys, Lang, Theme

### Community 40 - "ShotViewer"
Cohesion: 0.07
Nodes (8): PreviewHelper, ShotViewer, CompareShot, Category, DisplayName, Name, Path, Task 2: Общий предпросмотр без дублирования

### Community 42 - "Task 3: UI колонки «События» и диалог"
Cohesion: 0.22
Nodes (8): EventCreateMarker, Global Constraints, Review Focus, Task 1: Общий стиль карточки привязки, Task 3: UI колонки «События» и диалог, Task 4: EventManager и общий путь применения, Task 5: Локализация и итоговая проверка, События и карточки сценариев: Implementation Plan

### Community 43 - "MainWindow.BuildEditorPanel"
Cohesion: 0.12
Nodes (11): WakeWordPanel, EditableMonitor, Global Constraints, Review Focus, Task 1: RED-харнесс проверки связности схемы, Task 2: GREEN — реализация автоисправления, Task 3: Проверки и деплой, Автоматическое восстановление касания мониторов — план реализации (+3 more)

### Community 45 - "Review Focus"
Cohesion: 0.29
Nodes (6): Global Constraints, Review Focus, Task 3: Вкладка «Профили», диалог и применение, Task 4: DATA-политика и совместимость, Task 5: Релиз `0.0.10b`, Профили Implementation Plan

### Community 46 - "Localizer.Apply"
Cohesion: 0.09
Nodes (20): EventItemTemplateSelector, CreateTemplate, EntryTemplate, HistoryTemplate, HotkeyCreateMarker, HotkeyItemTemplateSelector, CreateTemplate, EntryTemplate (+12 more)

### Community 47 - "RowDefinition"
Cohesion: 0.67
Nodes (3): LogRow, PreviewRow, RowDefinition

### Community 48 - "Удаление существующих триггеров событий — короткий дизайн"
Cohesion: 0.14
Nodes (13): `EventDialog.xaml.cs`, `MainWindow.xaml.cs`, `Settings.cs`, Антицели, Намерение, Не цели, Ограничения, Подходы (+5 more)

### Community 50 - "Решение"
Cohesion: 0.18
Nodes (10): 1. Граница данных, 2. Версия, 3. Свежесть бинарников, 4. Харнессы в репозитории, 5. Локализация и XAML, Намерение, Ограничения, Политика данных и релиз (+2 more)

### Community 51 - "EventRecord"
Cohesion: 0.11
Nodes (16): EventRecord, Param, Preset, Result, Time, Type, EventFile, history (+8 more)

### Community 52 - "HotkeyBinding"
Cohesion: 0.19
Nodes (9): HotkeyBinding, combo, Description, enabled, icons, preset, windows, HotkeyStore (+1 more)

### Community 53 - "Canvas"
Cohesion: 0.50
Nodes (4): PreviewCanvas, ProfilePreviewCanvas, SchemeCanvas, Canvas

### Community 54 - "EventDialog.BuildParam"
Cohesion: 0.10
Nodes (20): Global Constraints, Review Focus, Task 1: UI «Простого» и отступы редакторов, Task 2: Локализация новых подписей, Task 3: Полная верификация, Единицы простоя и отступы редакторов — Implementation Plan, Task 12: Диалог правила — типизированные редакторы и задержка, Approaches (+12 more)

### Community 55 - "AGENTS.md — проект Desktop Schematics"
Cohesion: 0.13
Nodes (14): AGENTS.md — проект Desktop Schematics, Жёсткие запреты, Жёсткие запреты, Код и архитектура, Память, Полезные детали, Рабочий процесс (важно), Сборка (+6 more)

### Community 57 - "Loc.T"
Cohesion: 0.14
Nodes (6): PickerCreateText, RenameDialog, Result, Task 2: Реализация подменю (GREEN), Проверка, ColumnDefinition

### Community 58 - "CheckBox"
Cohesion: 0.12
Nodes (16): ApplyIconsCheck, ApplySchemeCheck, ApplyWindowsCheck, ApplyWithIconsCheck, PreviewIconsCheck, PreviewSchemeCheck, PreviewWindowsCheck, SettingsAutostart (+8 more)

### Community 59 - "NameMarks.SchemeName"
Cohesion: 0.39
Nodes (4): Description, NameMarks, Task 2: Модель и хранилище событий, Task 1: Модель, хранилище и метки имён

### Community 60 - "WindowLayoutStore.ReadData"
Cohesion: 0.27
Nodes (3): WindowDataDto, layouts, Проверка совместимости по мониторам

### Community 61 - "ProcessTrigger"
Cohesion: 0.36
Nodes (3): ProcessTrigger, Global Constraints, Окна и событие «Процесс» Implementation Plan

### Community 62 - "DesktopCapture.PhysicalMonitorRects"
Cohesion: 0.16
Nodes (8): DesktopRect, Height, Width, DisplayDevices, DisplayModes, NativeDisplay, DEVMODE, DISPLAY_DEVICE

### Community 63 - "ComboBox"
Cohesion: 0.33
Nodes (6): IconPresetPicker, PresetPicker, SettingsLangCombo, SettingsThemeCombo, VoiceDeviceCombo, ComboBox

### Community 64 - "MainWindow"
Cohesion: 0.06
Nodes (9): MainWindow, SelectedEvent, SelectedHotkey, SelectedIcon, PreviewLabels, Selected, SelectedProfile, SelectedWindow (+1 more)

### Community 65 - "Review Focus"
Cohesion: 0.29
Nodes (6): Global Constraints, Review Focus, Task 1: RED-харнесс для подменю «Пресеты», Task 2: GREEN — модель, харнесс-помощник и CreateTray, Task 3: Проверки и деплой, Подменю «Пресеты» в трее Implementation Plan

### Community 66 - "Дизайн: колонка «События» (вкладка «Сценарии»)"
Cohesion: 0.14
Nodes (13): Анти-цели, Дизайн: колонка «События» (вкладка «Сценарии»), Локализация, Мои решения (можно поправить), Намерение и почему, Не-цели, Общий путь применения, Ограничения (+5 more)

### Community 67 - "Border"
Cohesion: 0.50
Nodes (4): bd, CardBorder, DetailsBorder, Border

### Community 68 - "Подменю «Пресеты» в трее — короткий дизайн"
Cohesion: 0.25
Nodes (7): Намерение, Не делаем, Ограничения, Подменю «Пресеты» в трее — короткий дизайн, Подход, Проверка, Цели

### Community 70 - "Профили / рабочие режимы — дизайн"
Cohesion: 0.20
Nodes (9): Интерфейс, Метки имён, Модель и данные, Подход к предпросмотру, Проверки, Профили / рабочие режимы — дизайн, Релиз, Цель (+1 more)

### Community 71 - "IconItem"
Cohesion: 0.50
Nodes (4): IconItem, DisplayName, Name, Saved

### Community 72 - "ListBox"
Cohesion: 0.29
Nodes (7): EventList, HotkeyList, IconList, PresetList, ProfilesList, WindowList, ListBox

### Community 73 - "WindowItem"
Cohesion: 0.50
Nodes (4): WindowItem, DisplayName, Name, Saved

### Community 76 - "List"
Cohesion: 0.19
Nodes (4): MonitorInfo, Header, OrientIndex, Summary

### Community 131 - "MonitorService.ApplyPreset"
Cohesion: 0.15
Nodes (12): Global Constraints, Review Focus, Self-Review (заполняется автором плана), Task 1: RED-харнесс и регистрация в агрегаторе, Task 3: Интеграция, проверки и деплой, Подменю «Значки» и «Окна» в меню трея — план реализации, Локализация, Монтаж в коде (+4 more)

### Community 135 - "Review Focus"
Cohesion: 0.29
Nodes (6): Global Constraints, Review Focus, Task 1: RED-харнесс разграничителей, Task 2: GREEN — XAML, Task 3: проверки, деплой, Граф, коммит, Разграничители колонок в «Выборе окон» Implementation Plan

### Community 136 - "ForegroundTrigger"
Cohesion: 0.24
Nodes (7): ForegroundTrigger, Review Focus, Task 1: Модель и валидация, Task 2: Детектор «Процесс», Task 3: Диалоги, Task 4: Применение раскладки окон, Task 5: Релиз

### Community 137 - "IconPreviewImage"
Cohesion: 0.50
Nodes (4): IconPreviewImage, ProfilePreviewImage, WindowPreviewImage, Image

### Community 138 - "Вертикальные разграничители колонок в диалоге «Выбор окон»"
Cohesion: 0.33
Nodes (5): Вертикальные разграничители колонок в диалоге «Выбор окон», Намерение, Ограничения, Подходы, Решение

### Community 143 - "StackPanel"
Cohesion: 0.50
Nodes (4): DetailsPanel, EditorList, ProfileCard, StackPanel

### Community 145 - "ProfileCompatibility.Check"
Cohesion: 0.19
Nodes (8): CompatibilityResult, ProfileCompatibility, Важные пути, Команды, Оговорки и ловушки, Передача состояния — Desktop Schematics, Правила пользователя (действуют), Текущее состояние

### Community 151 - "EventManager"
Cohesion: 0.24
Nodes (4): EventManager, EventTriggers, Task 11: `EventManager` — таймер, состояния, задержка B, гейтирование, `Events.cs`

### Community 153 - "Review Focus"
Cohesion: 0.18
Nodes (10): File ownership (не_crossing), Global Constraints, Review Focus, Task A — Инфраструктура, версия, установщик, тесты, документы, Task B — Локализация, мелочи UX, разбиение ShotViewer, Task C — Backup v2, Task D — Поведение приложения, Task E — Уборка мёртвого кода (+2 more)

### Community 155 - "Window"
Cohesion: 0.21
Nodes (10): BtnCancel, BtnOk, ErrorText, IconCombo, PresetCombo, Window, WindowCombo, Button (+2 more)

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

### Community 168 - "BackupManifest"
Cohesion: 0.22
Nodes (9): BackupManifest, checksums, created, events, hotkeys, presets, settings, version (+1 more)

### Community 169 - "Чекбокс «Запретить создание скриншотов» и кнопка «Удалить скриншоты» — короткий дизайн"
Cohesion: 0.22
Nodes (8): Намерение, Не делаем, Оговорки, Подходы, Проверка, Цели, Чекбокс «Запретить создание скриншотов» и кнопка «Удалить скриншоты» — короткий дизайн, Что решил пользователь

### Community 173 - "Дизайн: выбор раскладки окон и событие «Процесс»"
Cohesion: 0.25
Nodes (7): Дизайн: выбор раскладки окон и событие «Процесс», Намерение, Ограничения, Подходы, Решения, Цели, Что остаётся исполнителю

### Community 176 - "Подменю «Значки» и «Окна» в меню трея — короткий дизайн"
Cohesion: 0.33
Nodes (5): Намерение, Не делаем, Ограничения / оговорки, Подменю «Значки» и «Окна» в меню трея — короткий дизайн, Цели

### Community 177 - "AddTimeButton"
Cohesion: 0.40
Nodes (4): AddTimeButton, BtnCancel, BtnOk, Button

### Community 178 - "WindowLayoutDto"
Cohesion: 0.40
Nodes (5): WindowLayoutDto, mode, name, savedAt, windows

### Community 179 - "ErrorText"
Cohesion: 0.67
Nodes (3): ErrorText, TimeErrorText, TextBlock

## Knowledge Gaps
- **200 isolated node(s):** `ListBox`, `Label`, `CheckBox`, `Binding`, `type` (+195 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 784 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **100 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `MainWindow` connect `MainWindow` to `MainWindow.xaml.cs`, `Window`, `HotkeyDialog`, `PresetDialog`, `Log.Write`, `MainWindow.Warn`, `Tools`, `ProfileBinding`, `MainWindow.MainWindow`, `EventBinding`, `MainWindow.BtnApplyScheme_Click`, `PresetLayout.Load`, `Preset`, `MainWindow.ApplyPendingSettings`, `ShotViewer`, `Task 3: UI колонки «События» и диалог`, `MainWindow.BuildEditorPanel`, `EventDialog`, `HotkeyBinding`, `Loc.T`, `IconItem`, `WindowItem`, `List`, `RoutedEventArgs`?**
  _High betweenness centrality (0.179) - this node is a cross-community bridge._
- **Are the 5 inferred relationships involving `MainWindow` (e.g. with `App.ShowMain()` and `Task 4: EventManager и общий путь применения`) actually correct?**
  _`MainWindow` has 5 INFERRED edges - model-reasoned connections that need verification._
- **What connects `ListBox`, `Label`, `CheckBox` to the rest of the system?**
  _200 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `IntPtr` be split into smaller, more focused modules?**
  _Cohesion score 0.12380952380952381 - nodes in this community are weakly interconnected._
- **Why does `Window` connect `Window` to `MainWindow`, `Border`, `ListBox`, `IconPreviewImage`, `RoutedEventArgs`, `StackPanel`, `RowDefinition`, `Canvas`, `MainTabs`, `LogBox`, `TextBlock`, `CheckBox`, `ComboBox`?**
  _High betweenness centrality (0.066) - this node is a cross-community bridge._
- **Should `steps` be split into smaller, more focused modules?**
  _Cohesion score 0.13333333333333333 - nodes in this community are weakly interconnected._
- **Why does `EventDialog` connect `EventDialog` to `TextBox`, `EventDialog.EventDialog`, `MainWindow.xaml.cs`, `PresetDialog`, `List`, `RoutedEventArgs`, `AddTimeButton`, `TimeList`, `EventDialog.BuildParam`, `Window`, `EventBinding`?**
  _High betweenness centrality (0.049) - this node is a cross-community bridge._