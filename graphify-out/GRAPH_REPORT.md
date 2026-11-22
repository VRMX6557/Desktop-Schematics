# Graph Report - Desktop Schematics  (2026-11-23)

## Corpus Check
- 206 files · ~126,900 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 46 file(s) not represented in the graph (top: .dll 23, .exe 20, (none) 2)

## Summary
- 2097 nodes · 4694 edges · 189 communities (93 shown, 96 thin omitted)
- Extraction: 88% EXTRACTED · 12% INFERRED · 0% AMBIGUOUS · INFERRED: 543 edges (avg confidence: 0.91)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `8b0fb2cf`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- Scheme
- IntPtr
- steps
- MainWindow.xaml.cs
- List
- Hotkey docs: dialog and icons
- Window
- [General]
- MonitorService
- WindowPickerDialog
- ProfileDialog
- EventRecord
- История изменений
- App.OnExit
- ShotViewer.IconShots
- Log.Write
- Tasks 4–9: шесть изолированных детекторов (параллельная фаза)
- Dark.xaml
- Light.xaml
- DesktopCapture
- EventManager
- Hotkey design docs
- Scheme and snap docs
- EventDialog.EventDialog
- ProfileBinding
- TextBlock
- BackupService
- Deferred settings docs
- Settings tab docs
- VoiceTriggerService
- EventBinding
- [Monitor0]
- EventStore.Load
- Review Focus
- ResourceDictionary
- [Setup]
- MainWindow.ApplyPendingSettings
- Новые триггеры событий — дизайн
- WaveInStream
- Монтаж в коде
- ShotViewer
- run.py
- MainWindow.RefreshEvents
- SchemeStore.LoadAll
- EventDialog
- Review Focus
- Localizer.Apply
- RowDefinition
- Удаление существующих триггеров событий — короткий дизайн
- Решение
- WindowLayoutStore.List
- HotkeyStore
- Border
- EventDialog.BuildParam
- AGENTS.md — проект Desktop Schematics
- App.ApplySchemeInBackground
- Дизайн: единицы простоя и отступы редакторов событий
- CheckBox
- NameMarks.SchemeName
- WindowLayout
- ProfileStore.Load
- Window
- ComboBox
- MainWindow
- Loc.T
- Дизайн: колонка «События» (вкладка «Сценарии»)
- DesktopCapture.GetPhysicalScreenBounds
- Подменю «Пресеты» в трее — короткий дизайн
- Профили / рабочие режимы — дизайн
- ProcessTrigger
- ListBox
- Type
- BackupManifest
- Src
- HotkeyDialog
- [DesktopOK]
- AppSettings
- Review Focus
- ForegroundTrigger
- MainWindow.IconPreview_Click
- Вертикальные разграничители колонок в диалоге «Выбор окон»
- ProfileCompatibility.Check
- StackPanel
- IconLayoutStore
- Review Focus
- App
- TimeList
- Привязка профилей к горячим клавишам и событиям — дизайн
- WindowLayoutStore.Load
- PickerRow
- WindowEntryDto
- Подменю «Значки» и «Окна» в меню трея — план реализации
- Идеи для будущего развития Desktop Schematics
- Чекбокс «Работать в фоне»: короткий дизайн
- TextBox
- CheckBox
- ProfilePreviewCanvas
- WindowPickerDialog.BtnOk_Click
- AppUiSettings
- HotkeyBinding
- Дизайн: выбор раскладки окон и событие «Процесс»
- WindowList
- IconItem
- WindowItem
- Автоматическое восстановление касания мониторов — план реализации
- DelayLabel
- Автоматическое восстановление касания мониторов — короткий дизайн
- Window
- MainTabs
- Дизайн: пикер схем на вкладке «Схема»
- EnumWindowsProc
- AddTimeButton
- D
- LogBox

## God Nodes (most connected - your core abstractions)
1. `MainWindow` - 182 edges
2. `Window` - 91 edges
3. `EventBinding` - 66 edges
4. `MonitorPresets` - 49 edges
5. `Window` - 47 edges
6. `ShotViewer` - 45 edges
7. `WindowLayoutStore` - 44 edges
8. `BackupService` - 41 edges
9. `App` - 39 edges
10. `HotkeyBinding` - 38 edges

## Surprising Connections (you probably didn't know these)
- `Task 3: Каркас вычислителя условий и регистрация файлов в csproj` --references--> `EventBinding`  [INFERRED]
  docs/superpowers/plans/2026-11-20-new-event-triggers.md → Desktop Schematics/Events.cs
- `0.0.10b — 22.11.2026` --references--> `PreviewHelper`  [INFERRED]
  CHANGELOG.md → Desktop Schematics/PreviewHelper.cs
- `Не-цели / анти-цели` --references--> `RenameDialog`  [INFERRED]
  docs/superpowers/specs/2026-11-22-scheme-picker-design.md → Desktop Schematics/RenameDialog.cs
- `Проверки` --references--> `Scheme`  [INFERRED]
  docs/superpowers/specs/2026-11-22-profiles-design.md → Desktop Schematics/Scheme.cs
- `Не делаем` --references--> `DesktopCapture`  [INFERRED]
  docs/superpowers/specs/2026-11-21-screenshot-settings-design.md → Desktop Schematics/Services.Capture.cs

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **Deferred settings apply flow** — docs_superpowers_plans_2026_11_20_settings_apply_pending_state, docs_superpowers_plans_2026_11_20_settings_apply_has_pending_changes, docs_superpowers_plans_2026_11_20_settings_apply_update_pending_markers, docs_superpowers_plans_2026_11_20_settings_apply_apply_pending_settings, docs_superpowers_plans_2026_11_20_settings_apply_dirty_markers [EXTRACTED 1.00]
- **Hotkey binding application flow** — docs_superpowers_plans_2026_11_19_hotkeys_hotkey_binding, docs_superpowers_plans_2026_11_19_hotkeys_hotkey_store, docs_superpowers_plans_2026_11_19_hotkeys_hotkey_manager, docs_superpowers_specs_2026_11_19_hotkeys_design_apply_preset_in_background, docs_superpowers_plans_2026_11_19_hotkeys_hotkey_dialog [EXTRACTED 1.00]
- **Icon operations in the Presets tab** — docs_superpowers_plans_2026_11_19_icon_buttons_btn_icons_apply, docs_superpowers_specs_2026_11_19_icon_buttons_design_btn_icons_load, docs_superpowers_plans_2026_11_19_icon_buttons_icon_layout_store, docs_superpowers_specs_2026_11_19_icon_buttons_design_icon_sidecars [EXTRACTED 1.00]

## Communities (189 total, 96 thin omitted)

### Community 0 - "Scheme"
Cohesion: 0.14
Nodes (18): Scheme, DisplayName, SchemeLayout, SchemeStore, Task 2: Switch scheme consumers from Preset to Scheme, Global Constraints, Scheme Picker Implementation Plan, Task 1: Харнес пикера (RED) (+10 more)

### Community 1 - "IntPtr"
Cohesion: 0.13
Nodes (8): WindowInfo, WindowLayoutStore, Dir, MonitorInfo, NativePoint, NativeRect, Path, WindowPlacement

### Community 2 - "steps"
Cohesion: 0.13
Nodes (14): runs-on, steps, jobs, build-and-verify, name, on, pull_request, push (+6 more)

### Community 4 - "List"
Cohesion: 0.18
Nodes (5): MonitorInfo, Header, OrientIndex, Summary, CfgMonitor

### Community 5 - "Hotkey docs: dialog and icons"
Cohesion: 0.08
Nodes (31): FromPreset / None constants, IconCombo, IconLayoutStore.List, verify_hotkey_dialog_two_choices.ps1, BtnIconsApply_Click, DesktopOkLoad, IconLayoutStore, Icon library (IconList) (+23 more)

### Community 6 - "Window"
Cohesion: 0.08
Nodes (40): EventTypeName, HotkeyTooltip, DisplayName, enabled, Info, IsMouseOver, IsNew, Preset (+32 more)

### Community 7 - "[General]"
Cohesion: 0.09
Nodes (22): AlwaysOnTop, AlwaysOnTopMonitorPreview, AutoRefresh, CopySetMonitorsMode, DrawCursorPreview, HideInactiveMonitors, LoadConfigUseMonitorID, LoadConfigUseSerialNumber (+14 more)

### Community 9 - "WindowPickerDialog"
Cohesion: 0.21
Nodes (6): SelectAllCheck, WindowPickerDialog, AllChecked, Mode, Result, CheckBox

### Community 10 - "ProfileDialog"
Cohesion: 0.12
Nodes (16): ApplyIconsCheck, ApplySchemeCheck, ApplyWindowsCheck, CancelButton, IconsList, NameBox, OkButton, SchemeList (+8 more)

### Community 11 - "EventRecord"
Cohesion: 0.10
Nodes (20): EventRecord, Param, Preset, Result, Time, Type, EventFile, history (+12 more)

### Community 12 - "История изменений"
Cohesion: 0.06
Nodes (31): 0.0.10.1b — 22.11.2026, 0.0.10.2b — 22.11.2026, 0.0.10.3b — 22.11.2026, 0.0.10.4b — 22.11.2026, 0.0.10.5b — 22.11.2026, 0.0.10.6b — 22.11.2026, 0.0.10.7b — 22.11.2026, 0.0.10.8b — 22.11.2026 (+23 more)

### Community 13 - "App.OnExit"
Cohesion: 0.23
Nodes (5): Global Constraints, Review Focus, Task 1: RED-харнесс, Task 2: GREEN-реализация и проверки, Чекбокс «Работать в фоне» Implementation Plan

### Community 14 - "ShotViewer.IconShots"
Cohesion: 0.18
Nodes (5): CompareShot, Category, DisplayName, Name, Path

### Community 15 - "Log.Write"
Cohesion: 0.14
Nodes (9): Tools, Dok, EventsDir, HotkeysDir, Mmt, PresetFilesDir, PresetsDir, SettingsPath (+1 more)

### Community 16 - "Tasks 4–9: шесть изолированных детекторов (параллельная фаза)"
Cohesion: 0.16
Nodes (10): IdleTrigger, LASTINPUTINFO, Task 10: Общая верификация фазы детекторов, Task 4: `EventTriggers.Schedule.cs` — расписание, Task 5: `EventTriggers.Idle.cs` — простой, Task 6: `EventTriggers.Power.cs` — питание, Task 7: `EventTriggers.Monitor.cs` — конкретный монитор, Task 8: `EventTriggers.Foreground.cs` — приложение в фокусе (+2 more)

### Community 19 - "DesktopCapture"
Cohesion: 0.10
Nodes (7): Структура, DesktopCapture, DesktopRect, Height, Width, EnumMonitorProc, EnumWindowsProc

### Community 20 - "EventManager"
Cohesion: 0.18
Nodes (4): EventManager, EventTriggers, Task 11: `EventManager` — таймер, состояния, задержка B, гейтирование, Менеджер (`Events.cs`, `EventManager`)

### Community 21 - "Hotkey design docs"
Cohesion: 0.25
Nodes (11): AppSettings.Hotkeys, HotkeyBinding, HotkeyDialog, HotkeyManager, HotkeyStore, MOD_NOREPEAT / WM_HOTKEY dedupe, Scenarios tab (Сценарии), app.settings.json hotkeys key (+3 more)

### Community 22 - "Scheme and snap docs"
Cohesion: 0.22
Nodes (11): RenderScheme, SchemeCanvas, Scheme panning, schemePanX / schemePanY, FinishDrag, No gaps / no overlaps invariant, RectFits, SnapToggle (+3 more)

### Community 23 - "EventDialog.EventDialog"
Cohesion: 0.31
Nodes (5): Description, EventStore, HistoryPath, Marker, `Events.cs`

### Community 24 - "ProfileBinding"
Cohesion: 0.12
Nodes (15): ProfileItem, DisplayName, Info, IsNew, ProfileBinding, applyIcons, applyScheme, applyWindows (+7 more)

### Community 25 - "TextBlock"
Cohesion: 0.13
Nodes (16): Description, EventText, HotkeyText, IconDetails, IconPreviewHint, LangLabel, LogLabel, ProfilePreviewCaption (+8 more)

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

### Community 32 - "EventStore.Load"
Cohesion: 0.19
Nodes (4): EventStoreData, history, rules, Task 13: Главное окно — редактирование, дублирование, карточка, Reload

### Community 33 - "Review Focus"
Cohesion: 0.16
Nodes (9): File ownership (не_crossing), Global Constraints, Review Focus, Task A — Инфраструктура, версия, установщик, тесты, документы, Task B — Локализация, мелочи UX, разбиение ShotViewer, Task C — Backup v2, Task E — Уборка мёртвого кода, Task F — Интеграция и релиз (координатор, после всех потоков) (+1 more)

### Community 34 - "ResourceDictionary"
Cohesion: 0.09
Nodes (25): HasItems, IsDropDownOpen, IsReadOnly, IsSubmenuOpen, ViewportSize, arrow, bd, box (+17 more)

### Community 35 - "[Setup]"
Cohesion: 0.06
Nodes (30): if CurPageID, if CurUninstallStep, english.DesktopIcon, english.ProgramFilesError, russian.DesktopIcon, russian.ProgramFilesError, [Code], [CustomMessages] (+22 more)

### Community 36 - "MainWindow.ApplyPendingSettings"
Cohesion: 0.18
Nodes (9): AutoStart, Global Constraints, Review Focus, Task 1: RED-харнесс и регистрация, Task 2: GREEN — модель, UI, guards, удаление, Task 3: проверки и деплой, Настройки скриншотов Implementation Plan, Детали реализации (+1 more)

### Community 37 - "Новые триггеры событий — дизайн"
Cohesion: 0.10
Nodes (19): UI (`EventDialog.xaml`, `EventDialog.xaml.cs`), Антицели, Архитектура детекции, Вычислитель условий (новый файл `EventTriggers.cs`, добавить в `csproj`), Главное окно (`MainWindow.xaml.cs`), Локализация (`Settings.cs`), Модель (`Events.cs`), Намерение (+11 more)

### Community 38 - "WaveInStream"
Cohesion: 0.08
Nodes (13): WaveInStream, CanRead, CanSeek, CanWrite, GCHeader, Owner, Pointer, Length (+5 more)

### Community 39 - "Монтаж в коде"
Cohesion: 0.17
Nodes (11): Локализация, Монтаж в коде, Намерение, Не делаем, Ограничения / оговорки, Подменю «Значки», Подменю «Значки» и «Окна» в меню трея — короткий дизайн, Подменю «Окна» (+3 more)

### Community 40 - "ShotViewer"
Cohesion: 0.07
Nodes (11): ImportDialog, Selected, PreviewHelper, ShotViewer, Global Constraints, Review Focus, Task 2: Общий предпросмотр без дублирования, Task 3: Вкладка «Профили», диалог и применение (+3 more)

### Community 42 - "MainWindow.RefreshEvents"
Cohesion: 0.15
Nodes (13): EventCreateMarker, Global Constraints, Review Focus, Task 1: Общий стиль карточки привязки, Task 3: UI колонки «События» и диалог, Task 4: EventManager и общий путь применения, Task 5: Локализация и итоговая проверка, События и карточки сценариев: Implementation Plan (+5 more)

### Community 43 - "SchemeStore.LoadAll"
Cohesion: 0.14
Nodes (11): MonitorRef, EditableMonitor, Review Focus, Task 1: RED-харнесс проверки связности схемы, Task 2: GREEN — реализация автоисправления, Task 3: Проверки и деплой, Task 3: Логика пикера, Решение (+3 more)

### Community 44 - "EventDialog"
Cohesion: 0.21
Nodes (3): PresetCombo, EventDialog, Binding

### Community 45 - "Review Focus"
Cohesion: 0.29
Nodes (6): Global Constraints, Review Focus, Task 1: RED-харнесс для подменю «Пресеты», Task 2: GREEN — модель, харнесс-помощник и CreateTray, Task 3: Проверки и деплой, Подменю «Пресеты» в трее Implementation Plan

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

### Community 53 - "Border"
Cohesion: 0.50
Nodes (4): bd, CardBorder, DetailsBorder, Border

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
Cohesion: 0.14
Nodes (14): ApplyIconsCheck, ApplySchemeCheck, ApplyWindowsCheck, PreviewIconsCheck, PreviewSchemeCheck, PreviewWindowsCheck, SettingsAutostart, SettingsBackground (+6 more)

### Community 59 - "NameMarks.SchemeName"
Cohesion: 0.38
Nodes (5): Description, Description, NameMarks, Task 2: Модель и хранилище событий, Task 1: Модель, хранилище и метки имён

### Community 60 - "WindowLayout"
Cohesion: 0.27
Nodes (7): WindowEntry, WindowLayout, WindowLayoutDto, mode, name, savedAt, windows

### Community 61 - "ProfileStore.Load"
Cohesion: 0.23
Nodes (9): BindingProfiles, Global Constraints, Review Focus, Task 1: Модель, помощник и обратная совместимость, Task 2: Диалоги — режим, профиль и чекбоксы, Task 3: Применение профиля в горячих клавишах и событиях, Task 4: Обновление устаревшего утверждения плана, версия и релиз 0.0.11b, Task 5: GUI-проверка создания карточек (+1 more)

### Community 62 - "Window"
Cohesion: 0.17
Nodes (11): Monitor, Proc, Selected, Title, bd, ModeCombo, MonitorColumn, Window (+3 more)

### Community 63 - "ComboBox"
Cohesion: 0.40
Nodes (5): SchemePicker, SettingsLangCombo, SettingsThemeCombo, VoiceDeviceCombo, ComboBox

### Community 64 - "MainWindow"
Cohesion: 0.06
Nodes (8): MainWindow, SelectedEvent, SelectedHotkey, SelectedIcon, SelectedProfile, SelectedWindow, PickerCreateText, SelectedRunInBackground

### Community 65 - "Loc.T"
Cohesion: 0.15
Nodes (3): RenameDialog, Result, Loc

### Community 66 - "Дизайн: колонка «События» (вкладка «Сценарии»)"
Cohesion: 0.20
Nodes (9): Анти-цели, Дизайн: колонка «События» (вкладка «Сценарии»), Мои решения (можно поправить), Намерение и почему, Не-цели, Ограничения, Подходы (рассмотрены), Цели (+1 more)

### Community 67 - "DesktopCapture.GetPhysicalScreenBounds"
Cohesion: 0.21
Nodes (5): DisplayDevices, DisplayModes, NativeDisplay, DEVMODE, DISPLAY_DEVICE

### Community 68 - "Подменю «Пресеты» в трее — короткий дизайн"
Cohesion: 0.25
Nodes (7): Намерение, Не делаем, Ограничения, Подменю «Пресеты» в трее — короткий дизайн, Подход, Проверка, Цели

### Community 70 - "Профили / рабочие режимы — дизайн"
Cohesion: 0.20
Nodes (9): Интерфейс, Метки имён, Подход к предпросмотру, Проверка совместимости по мониторам, Проверки, Профили / рабочие режимы — дизайн, Релиз, Цель (+1 more)

### Community 71 - "ProcessTrigger"
Cohesion: 0.36
Nodes (3): ProcessTrigger, Global Constraints, Окна и событие «Процесс» Implementation Plan

### Community 72 - "ListBox"
Cohesion: 0.33
Nodes (6): EventList, HotkeyList, IconList, ProfilesList, WindowList, ListBox

### Community 76 - "BackupManifest"
Cohesion: 0.22
Nodes (9): BackupManifest, checksums, created, events, hotkeys, presets, settings, version (+1 more)

### Community 108 - "HotkeyDialog"
Cohesion: 0.07
Nodes (25): BtnCancel, BtnOk, ComboText, ErrorText, IconCombo, ModeCombo, PresetCombo, ProfileCombo (+17 more)

### Community 131 - "AppSettings"
Cohesion: 0.36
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

### Community 142 - "ProfileCompatibility.Check"
Cohesion: 0.18
Nodes (9): CompatibilityResult, ProfileCompatibility, Важные пути, Команды, Оговорки и ловушки, Передача состояния — Desktop Schematics, Правила пользователя (действуют), Текущее состояние (+1 more)

### Community 143 - "StackPanel"
Cohesion: 0.50
Nodes (4): DetailsPanel, EditorList, ProfileCard, StackPanel

### Community 149 - "IconLayoutStore"
Cohesion: 0.14
Nodes (11): IconLayoutStore, Dir, Global Constraints, Independent Types (Scheme / Icons / Windows) Implementation Plan, Review Focus, Task 1: Scheme type and SchemeStore, Task 3: Icons independent of presets, Task 4: Presets tab stub, tab order, and Preset removal (+3 more)

### Community 150 - "Review Focus"
Cohesion: 0.40
Nodes (3): Review Focus, Task 2: XAML, локализация и переименование кнопки, Task 4: Релиз 0.0.12b.1

### Community 153 - "Привязка профилей к горячим клавишам и событиям — дизайн"
Cohesion: 0.25
Nodes (7): Валидация, Модель и данные, Подход (вариант 1, выбран пользователем), Привязка профилей к горячим клавишам и событиям — дизайн, Применение, Проверки, Цель

### Community 154 - "WindowLayoutStore.Load"
Cohesion: 0.14
Nodes (3): WindowDataDto, layouts, Решения

### Community 155 - "PickerRow"
Cohesion: 0.33
Nodes (5): PickerRow, Monitor, Proc, Selected, Title

### Community 156 - "WindowEntryDto"
Cohesion: 0.18
Nodes (11): WindowEntryDto, height, maximized, minimized, monitor, path, proc, title (+3 more)

### Community 157 - "Подменю «Значки» и «Окна» в меню трея — план реализации"
Cohesion: 0.29
Nodes (6): Global Constraints, Review Focus, Self-Review (заполняется автором плана), Task 1: RED-харнесс и регистрация в агрегаторе, Task 3: Интеграция, проверки и деплой, Подменю «Значки» и «Окна» в меню трея — план реализации

### Community 158 - "Идеи для будущего развития Desktop Schematics"
Cohesion: 0.33
Nodes (5): 1. Профили / «рабочие режимы» — рекомендуется начать с этого, 2. Безопасное применение / Undo, 3. Умное расписание, 4. Перенос настроек одним файлом, Идеи для будущего развития Desktop Schematics

### Community 159 - "Чекбокс «Работать в фоне»: короткий дизайн"
Cohesion: 0.33
Nodes (5): Намерение, Ограничения и проверка, Отклонённые подходы, Подход 1 (одобрен пользователем @633@), Чекбокс «Работать в фоне»: короткий дизайн

### Community 160 - "TextBox"
Cohesion: 0.24
Nodes (8): CommandBox, DelayBox, HourCombo, IdleTextBox, MinuteCombo, PowerPercentBox, WakeWordBox, TextBox

### Community 161 - "CheckBox"
Cohesion: 0.40
Nodes (5): EnabledCheck, ProfileIconsCheck, ProfileSchemeCheck, ProfileWindowsCheck, CheckBox

### Community 166 - "ProfilePreviewCanvas"
Cohesion: 0.67
Nodes (3): ProfilePreviewCanvas, SchemeCanvas, Canvas

### Community 168 - "WindowPickerDialog.BtnOk_Click"
Cohesion: 0.40
Nodes (3): BtnCancel, BtnOk, Button

### Community 169 - "AppUiSettings"
Cohesion: 0.17
Nodes (13): AppUiSettings, ForbidScreenshots, Marks, RunInBackground, ShowLog, Намерение, Не делаем, Оговорки (+5 more)

### Community 172 - "HotkeyBinding"
Cohesion: 0.13
Nodes (12): HotkeyManager, HotkeyBinding, combo, enabled, icons, preset, profile, profileIcons (+4 more)

### Community 173 - "Дизайн: выбор раскладки окон и событие «Процесс»"
Cohesion: 0.29
Nodes (6): Дизайн: выбор раскладки окон и событие «Процесс», Намерение, Ограничения, Подходы, Цели, Что остаётся исполнителю

### Community 176 - "IconItem"
Cohesion: 0.50
Nodes (4): IconItem, DisplayName, Name, Saved

### Community 177 - "WindowItem"
Cohesion: 0.50
Nodes (4): WindowItem, DisplayName, Name, Saved

### Community 180 - "Автоматическое восстановление касания мониторов — короткий дизайн"
Cohesion: 0.33
Nodes (5): Автоматическое восстановление касания мониторов — короткий дизайн, Намерение, Оговорки, Подход, Проверка

### Community 181 - "Window"
Cohesion: 0.10
Nodes (32): DelayPanel, ErrorText, ForegroundCombo, ForegroundModeCombo, ForegroundPanel, IconCombo, IdlePanel, ModeCombo (+24 more)

### Community 183 - "Дизайн: пикер схем на вкладке «Схема»"
Cohesion: 0.29
Nodes (6): Дизайн: пикер схем на вкладке «Схема», Намерение и причина, Не-цели / анти-цели, Ограничения, Цели, Что остаётся исполнителю

### Community 186 - "AddTimeButton"
Cohesion: 0.40
Nodes (4): AddTimeButton, BtnCancel, BtnOk, Button

## Knowledge Gaps
- **198 isolated node(s):** `ListBox`, `Label`, `Binding`, `type`, `preset` (+193 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 822 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **96 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `MainWindow` connect `MainWindow` to `Scheme`, `MainWindow.xaml.cs`, `List`, `Window`, `MonitorService`, `MainWindow.IconPreview_Click`, `App.OnExit`, `ShotViewer.IconShots`, `Log.Write`, `App`, `ProfileBinding`, `WindowLayoutStore.Load`, `EventBinding`, `Чекбокс «Работать в фоне»: короткий дизайн`, `EventStore.Load`, `MainWindow.ApplyPendingSettings`, `ShotViewer`, `MainWindow.RefreshEvents`, `SchemeStore.LoadAll`, `HotkeyBinding`, `EventDialog`, `IconItem`, `WindowItem`, `WindowLayoutStore.List`, `Loc.T`, `HotkeyDialog`?**
  _High betweenness centrality (0.174) - this node is a cross-community bridge._
- **Are the 5 inferred relationships involving `MainWindow` (e.g. with `App.ShowMain()` and `Task 4: EventManager и общий путь применения`) actually correct?**
  _`MainWindow` has 5 INFERRED edges - model-reasoned connections that need verification._
- **What connects `ListBox`, `Label`, `Binding` to the rest of the system?**
  _198 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `Scheme` be split into smaller, more focused modules?**
  _Cohesion score 0.13911290322580644 - nodes in this community are weakly interconnected._
- **Why does `EventBinding` connect `EventBinding` to `EventStore.Load`, `MainWindow`, `Scheme`, `MainWindow.xaml.cs`, `Новые триггеры событий — дизайн`, `ProcessTrigger`, `ForegroundTrigger`, `MainWindow.RefreshEvents`, `EventRecord`, `EventDialog`, `Tasks 4–9: шесть изолированных детекторов (параллельная фаза)`, `ProfileStore.Load`, `EventManager`, `EventDialog.EventDialog`, `App.ApplySchemeInBackground`, `Привязка профилей к горячим клавишам и событиям — дизайн`, `NameMarks.SchemeName`, `VoiceTriggerService`?**
  _High betweenness centrality (0.076) - this node is a cross-community bridge._
- **Are the 16 inferred relationships involving `EventBinding` (e.g. with `EventDialog.BtnOk_Click()` and `Task 2: Модель и хранилище событий`) actually correct?**
  _`EventBinding` has 16 INFERRED edges - model-reasoned connections that need verification._
- **Should `IntPtr` be split into smaller, more focused modules?**
  _Cohesion score 0.12560975609756098 - nodes in this community are weakly interconnected._