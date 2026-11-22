# Graph Report - Desktop Schematics  (2026-11-22)

## Corpus Check
- 196 files · ~124,269 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 39 file(s) not represented in the graph (top: .dll 23, .exe 13, (none) 2)

## Summary
- 2125 nodes · 4832 edges · 186 communities (88 shown, 98 thin omitted)
- Extraction: 90% EXTRACTED · 10% INFERRED · 0% AMBIGUOUS · INFERRED: 463 edges (avg confidence: 0.91)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `e14ec0cf`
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
- PresetDialog
- Review Focus
- История изменений
- App
- MainWindow.Warn
- Tools
- Tasks 4–9: шесть изолированных детекторов (параллельная фаза)
- Dark.xaml
- Light.xaml
- DesktopCapture
- Window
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
- Log.Write
- Preset
- ResourceDictionary
- [Setup]
- MainWindow.ApplyPendingSettings
- Новые триггеры событий — дизайн
- DllImport
- WaveInStream
- ShotViewer
- run.py
- События и карточки сценариев: Implementation Plan
- MainWindow.BuildEditorPanel
- EventDialog
- EventManager
- Localizer.Apply
- RowDefinition
- Удаление существующих триггеров событий — короткий дизайн
- Решение
- EventStore
- HotkeyBinding
- Border
- EventDialog.BuildParam
- AGENTS.md — проект Desktop Schematics
- Program.Main
- Loc.T
- CheckBox
- EventDialog.EventDialog
- WindowLayoutStore.ReadData
- ProfileStore.Load
- DisplayModes.GetResolutions
- ComboBox
- MainWindow
- Дизайн: колонка «События» (вкладка «Сценарии»)
- VoiceSettings
- Подменю «Пресеты» в трее — короткий дизайн
- Профили / рабочие режимы — дизайн
- ListBox
- Решение
- AppUiSettings
- Src
- [DesktopOK]
- AppSettings
- Review Focus
- ForegroundTrigger
- IconPreviewImage
- Вертикальные разграничители колонок в диалоге «Выбор окон»
- D
- StackPanel
- ProfileCompatibility.Check
- Tools.SafeName
- Дизайн: единицы простоя и отступы редакторов событий
- Голосовые команды — дизайн
- Review Focus
- Review Focus
- MainWindow.CommitHotkeys
- Window
- WindowEntryDto
- Идеи для будущего развития Desktop Schematics
- Чекбокс «Работать в фоне»: короткий дизайн
- TextBox
- EventFile
- Type
- BackupManifest
- Чекбокс «Запретить создание скриншотов» и кнопка «Удалить скриншоты» — короткий дизайн
- HotkeyManager
- Дизайн: выбор раскладки окон и событие «Процесс»
- WindowLayoutStore.Load
- Canvas
- IconItem
- WindowItem
- Подменю «Значки» и «Окна» в меню трея — план реализации
- ErrorText
- TimeList
- CheckBox
- DelayLabel
- LogBox
- MainTabs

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

## Communities (186 total, 98 thin omitted)

### Community 1 - "IntPtr"
Cohesion: 0.13
Nodes (9): WindowInfo, WindowLayoutStore, Dir, EnumWindowsProc, MonitorInfo, NativePoint, NativeRect, Path (+1 more)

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
Cohesion: 0.07
Nodes (51): EventTypeName, HotkeyTooltip, DisplayName, enabled, Info, IsMouseOver, IsNew, Preset (+43 more)

### Community 7 - "[General]"
Cohesion: 0.09
Nodes (22): AlwaysOnTop, AlwaysOnTopMonitorPreview, AutoRefresh, CopySetMonitorsMode, DrawCursorPreview, HideInactiveMonitors, LoadConfigUseMonitorID, LoadConfigUseSerialNumber (+14 more)

### Community 8 - "HotkeyDialog"
Cohesion: 0.12
Nodes (6): ComboText, HotkeyDialog, KBDLLHOOKSTRUCT, LowLevelKeyboardProc, Result, TextBox

### Community 9 - "WindowPickerDialog"
Cohesion: 0.11
Nodes (13): SelectAllCheck, WindowList, WindowPickerDialog, AllChecked, Mode, PickerRow, Monitor, Proc (+5 more)

### Community 10 - "PresetDialog"
Cohesion: 0.06
Nodes (31): ImportDialog, Selected, BtnCancel, BtnSave, DesktopOkBox, ExtendFirstBox, MonList, NameBox (+23 more)

### Community 11 - "Review Focus"
Cohesion: 0.22
Nodes (7): Global Constraints, Review Focus, Task 13: Главное окно — редактирование, дублирование, карточка, Reload, Task 15: Интеграция, полный прогон, деплой, Task 2: Локализация новых типов и редакторов, Task 3: Каркас вычислителя условий и регистрация файлов в csproj, Новые триггеры событий — Implementation Plan

### Community 12 - "История изменений"
Cohesion: 0.08
Nodes (25): 0.0.10.1b — 22.11.2026, 0.0.10.2b — 22.11.2026, 0.0.10.3b — 22.11.2026, 0.0.10.4b — 22.11.2026, 0.0.10.5b — 22.11.2026, 0.0.10.6b — 22.11.2026, 0.0.10.7b — 22.11.2026, 0.0.10.8b — 22.11.2026 (+17 more)

### Community 15 - "Tools"
Cohesion: 0.13
Nodes (10): Tools, Dok, EventsDir, HotkeysDir, Mmt, PresetFilesDir, PresetsDir, SettingsPath (+2 more)

### Community 16 - "Tasks 4–9: шесть изолированных детекторов (параллельная фаза)"
Cohesion: 0.16
Nodes (10): IdleTrigger, LASTINPUTINFO, Task 10: Общая верификация фазы детекторов, Task 4: `EventTriggers.Schedule.cs` — расписание, Task 5: `EventTriggers.Idle.cs` — простой, Task 6: `EventTriggers.Power.cs` — питание, Task 7: `EventTriggers.Monitor.cs` — конкретный монитор, Task 8: `EventTriggers.Foreground.cs` — приложение в фокусе (+2 more)

### Community 19 - "DesktopCapture"
Cohesion: 0.10
Nodes (7): Структура, DesktopCapture, DesktopRect, Height, Width, EnumMonitorProc, EnumWindowsProc

### Community 20 - "Window"
Cohesion: 0.12
Nodes (14): Monitor, Proc, Selected, Title, bd, BtnCancel, BtnOk, ModeCombo (+6 more)

### Community 21 - "Hotkey design docs"
Cohesion: 0.25
Nodes (11): AppSettings.Hotkeys, HotkeyBinding, HotkeyDialog, HotkeyManager, HotkeyStore, MOD_NOREPEAT / WM_HOTKEY dedupe, Scenarios tab (Сценарии), app.settings.json hotkeys key (+3 more)

### Community 22 - "Scheme and snap docs"
Cohesion: 0.22
Nodes (11): RenderScheme, SchemeCanvas, Scheme panning, schemePanX / schemePanY, FinishDrag, No gaps / no overlaps invariant, RectFits, SnapToggle (+3 more)

### Community 23 - "Window"
Cohesion: 0.11
Nodes (29): DelayPanel, ForegroundCombo, ForegroundModeCombo, ForegroundPanel, IconCombo, IdlePanel, ModeCombo, MonitorCombo (+21 more)

### Community 24 - "ProfileBinding"
Cohesion: 0.12
Nodes (15): ProfileItem, DisplayName, Info, IsNew, ProfileBinding, applyIcons, applyScheme, applyWindows (+7 more)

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
Cohesion: 0.16
Nodes (10): VoiceTriggerService, Instance, IsListening, WaveInCaps, Global Constraints, Self-review, Task 2: Служба распознавания и подключение к EventManager, Task 4: Жизненный цикл и интеграция (+2 more)

### Community 30 - "EventBinding"
Cohesion: 0.09
Nodes (20): EventBinding, delay, enabled, icons, param, preset, profile, profileIcons (+12 more)

### Community 31 - "[Monitor0]"
Cohesion: 0.15
Nodes (12): BitsPerPixel, DisplayFlags, DisplayFrequency, DisplayOrientation, Height, MonitorID, Name, PositionX (+4 more)

### Community 33 - "Preset"
Cohesion: 0.13
Nodes (11): Preset, created, desktopok, DisplayName, extendFirst, iconLayout, iconsSaved, Info (+3 more)

### Community 34 - "ResourceDictionary"
Cohesion: 0.09
Nodes (25): HasItems, IsDropDownOpen, IsReadOnly, IsSubmenuOpen, ViewportSize, arrow, bd, box (+17 more)

### Community 35 - "[Setup]"
Cohesion: 0.06
Nodes (30): if CurPageID, if CurUninstallStep, english.DesktopIcon, english.ProgramFilesError, russian.DesktopIcon, russian.ProgramFilesError, [Code], [CustomMessages] (+22 more)

### Community 36 - "MainWindow.ApplyPendingSettings"
Cohesion: 0.16
Nodes (12): Review Focus, Task 1: RED-харнесс и регистрация, Task 2: GREEN — модель, UI, guards, удаление, Task 3: проверки и деплой, Global Constraints, Review Focus, Task 1: RED-харнесс, Task 2: GREEN-реализация и проверки (+4 more)

### Community 37 - "Новые триггеры событий — дизайн"
Cohesion: 0.15
Nodes (12): Антицели, Архитектура детекции, Намерение, Не цели, Новые триггеры событий — дизайн, Ограничения, Подходы, Почему (+4 more)

### Community 38 - "DllImport"
Cohesion: 0.13
Nodes (7): GCHeader, Owner, Pointer, WaveInterop, WaveDelegate, WaveFormat, WaveHdr

### Community 39 - "WaveInStream"
Cohesion: 0.13
Nodes (6): WaveInStream, CanRead, CanSeek, CanWrite, Length, Position

### Community 40 - "ShotViewer"
Cohesion: 0.05
Nodes (19): PreviewHelper, ShotViewer, CompareShot, Category, DisplayName, Name, Path, Важные пути (+11 more)

### Community 42 - "События и карточки сценариев: Implementation Plan"
Cohesion: 0.33
Nodes (5): Global Constraints, Review Focus, Task 1: Общий стиль карточки привязки, Task 5: Локализация и итоговая проверка, События и карточки сценариев: Implementation Plan

### Community 43 - "MainWindow.BuildEditorPanel"
Cohesion: 0.09
Nodes (16): WakeWordPanel, EditableMonitor, Global Constraints, Review Focus, Task 1: RED-харнесс проверки связности схемы, Task 2: GREEN — реализация автоисправления, Task 3: Проверки и деплой, Автоматическое восстановление касания мониторов — план реализации (+8 more)

### Community 44 - "EventDialog"
Cohesion: 0.17
Nodes (6): AddTimeButton, BtnCancel, BtnOk, EventDialog, Binding, Button

### Community 45 - "EventManager"
Cohesion: 0.25
Nodes (3): EventManager, Task 11: `EventManager` — таймер, состояния, задержка B, гейтирование, `Events.cs`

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

### Community 51 - "EventStore"
Cohesion: 0.10
Nodes (21): EventRecord, Param, Preset, Result, Time, Type, EventStore, HistoryPath (+13 more)

### Community 52 - "HotkeyBinding"
Cohesion: 0.10
Nodes (14): HotkeyBinding, combo, Description, enabled, icons, preset, profile, profileIcons (+6 more)

### Community 53 - "Border"
Cohesion: 0.50
Nodes (4): bd, CardBorder, DetailsBorder, Border

### Community 54 - "EventDialog.BuildParam"
Cohesion: 0.16
Nodes (12): Global Constraints, Review Focus, Task 1: UI «Простого» и отступы редакторов, Task 2: Локализация новых подписей, Task 3: Полная верификация, Единицы простоя и отступы редакторов — Implementation Plan, Task 12: Диалог правила — типизированные редакторы и задержка, Code-behind (`EventDialog.xaml.cs`) (+4 more)

### Community 55 - "AGENTS.md — проект Desktop Schematics"
Cohesion: 0.13
Nodes (14): AGENTS.md — проект Desktop Schematics, Жёсткие запреты, Жёсткие запреты, Код и архитектура, Память, Полезные детали, Рабочий процесс (важно), Сборка (+6 more)

### Community 57 - "Loc.T"
Cohesion: 0.17
Nodes (3): SelectedPresetName, RenameDialog, Result

### Community 58 - "CheckBox"
Cohesion: 0.12
Nodes (16): ApplyIconsCheck, ApplySchemeCheck, ApplyWindowsCheck, ApplyWithIconsCheck, PreviewIconsCheck, PreviewSchemeCheck, PreviewWindowsCheck, SettingsAutostart (+8 more)

### Community 59 - "EventDialog.EventDialog"
Cohesion: 0.27
Nodes (5): Description, Description, NameMarks, Task 2: Модель и хранилище событий, Task 1: Модель, хранилище и метки имён

### Community 60 - "WindowLayoutStore.ReadData"
Cohesion: 0.27
Nodes (3): WindowDataDto, layouts, Проверка совместимости по мониторам

### Community 61 - "ProfileStore.Load"
Cohesion: 0.23
Nodes (9): BindingProfiles, Global Constraints, Review Focus, Task 1: Модель, помощник и обратная совместимость, Task 2: Диалоги — режим, профиль и чекбоксы, Task 3: Применение профиля в горячих клавишах и событиях, Task 4: Обновление устаревшего утверждения плана, версия и релиз 0.0.11b, Task 5: GUI-проверка создания карточек (+1 more)

### Community 62 - "DisplayModes.GetResolutions"
Cohesion: 0.21
Nodes (5): DisplayDevices, DisplayModes, NativeDisplay, DEVMODE, DISPLAY_DEVICE

### Community 63 - "ComboBox"
Cohesion: 0.33
Nodes (6): IconPresetPicker, PresetPicker, SettingsLangCombo, SettingsThemeCombo, VoiceDeviceCombo, ComboBox

### Community 64 - "MainWindow"
Cohesion: 0.07
Nodes (10): MainWindow, SelectedEvent, SelectedHotkey, SelectedIcon, PreviewLabels, Selected, SelectedProfile, SelectedWindow (+2 more)

### Community 66 - "Дизайн: колонка «События» (вкладка «Сценарии»)"
Cohesion: 0.15
Nodes (12): Анти-цели, Дизайн: колонка «События» (вкладка «Сценарии»), Локализация, Мои решения (можно поправить), Намерение и почему, Не-цели, Общий путь применения, Ограничения (+4 more)

### Community 67 - "VoiceSettings"
Cohesion: 0.23
Nodes (10): VoiceSettings, allowRecording, deviceIndex, language, timeoutMs, VoiceStore, Review Focus, Task 1: Модель, данные и тип события (+2 more)

### Community 68 - "Подменю «Пресеты» в трее — короткий дизайн"
Cohesion: 0.29
Nodes (6): Намерение, Не делаем, Ограничения, Подменю «Пресеты» в трее — короткий дизайн, Подход, Цели

### Community 70 - "Профили / рабочие режимы — дизайн"
Cohesion: 0.20
Nodes (9): Интерфейс, Метки имён, Модель и данные, Подход к предпросмотру, Проверки, Профили / рабочие режимы — дизайн, Релиз, Цель (+1 more)

### Community 72 - "ListBox"
Cohesion: 0.29
Nodes (7): EventList, HotkeyList, IconList, PresetList, ProfilesList, WindowList, ListBox

### Community 73 - "Решение"
Cohesion: 0.25
Nodes (8): UI (`EventDialog.xaml`, `EventDialog.xaml.cs`), Вычислитель условий (новый файл `EventTriggers.cs`, добавить в `csproj`), Главное окно (`MainWindow.xaml.cs`), Локализация (`Settings.cs`), Менеджер (`Events.cs`, `EventManager`), Модель (`Events.cs`), Решение, Харнессы (`Temp\opencode`)

### Community 76 - "AppUiSettings"
Cohesion: 0.29
Nodes (7): AppUiSettings, ForbidScreenshots, Marks, RunInBackground, ShowLog, Global Constraints, Настройки скриншотов Implementation Plan

### Community 131 - "AppSettings"
Cohesion: 0.31
Nodes (7): AppSettings, EffectiveLang, EffectiveTheme, English, Hotkeys, Lang, Theme

### Community 135 - "Review Focus"
Cohesion: 0.29
Nodes (6): Global Constraints, Review Focus, Task 1: RED-харнесс разграничителей, Task 2: GREEN — XAML, Task 3: проверки, деплой, Граф, коммит, Разграничители колонок в «Выборе окон» Implementation Plan

### Community 136 - "ForegroundTrigger"
Cohesion: 0.14
Nodes (10): ForegroundTrigger, ProcessTrigger, Global Constraints, Review Focus, Task 1: Модель и валидация, Task 2: Детектор «Процесс», Task 3: Диалоги, Task 4: Применение раскладки окон (+2 more)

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
Cohesion: 0.16
Nodes (10): CompatibilityResult, ProfileCompatibility, Валидация, Модель и данные, Подход (вариант 1, выбран пользователем), Привязка профилей к горячим клавишам и событиям — дизайн, Применение, Проверки (+2 more)

### Community 150 - "Дизайн: единицы простоя и отступы редакторов событий"
Cohesion: 0.22
Nodes (8): Approaches, Goals, Non-goals, Дизайн: единицы простоя и отступы редакторов событий, Намерение, Ограничения, Текущее состояние, Что остаётся исполнителю

### Community 151 - "Голосовые команды — дизайн"
Cohesion: 0.25
Nodes (7): Голосовые команды — дизайн, Два режима голосового события, Микрофон и настройки, Ограничения и риски, Подходы и почему выбран этот, Цель и зачем, Что остаётся на этап планирования

### Community 152 - "Review Focus"
Cohesion: 0.29
Nodes (6): Global Constraints, Review Focus, Task 1: RED-харнесс для подменю «Пресеты», Task 2: GREEN — модель, харнесс-помощник и CreateTray, Task 3: Проверки и деплой, Подменю «Пресеты» в трее Implementation Plan

### Community 153 - "Review Focus"
Cohesion: 0.18
Nodes (10): File ownership (не_crossing), Global Constraints, Review Focus, Task A — Инфраструктура, версия, установщик, тесты, документы, Task B — Локализация, мелочи UX, разбиение ShotViewer, Task C — Backup v2, Task D — Поведение приложения, Task E — Уборка мёртвого кода (+2 more)

### Community 155 - "Window"
Cohesion: 0.11
Nodes (19): BtnCancel, BtnOk, ErrorText, IconCombo, ModeCombo, PresetCombo, ProfileCombo, ProfileIconsCheck (+11 more)

### Community 156 - "WindowEntryDto"
Cohesion: 0.18
Nodes (11): WindowEntryDto, height, maximized, minimized, monitor, path, proc, title (+3 more)

### Community 158 - "Идеи для будущего развития Desktop Schematics"
Cohesion: 0.33
Nodes (5): 1. Профили / «рабочие режимы» — рекомендуется начать с этого, 2. Безопасное применение / Undo, 3. Умное расписание, 4. Перенос настроек одним файлом, Идеи для будущего развития Desktop Schematics

### Community 159 - "Чекбокс «Работать в фоне»: короткий дизайн"
Cohesion: 0.40
Nodes (4): Намерение, Ограничения и проверка, Отклонённые подходы, Чекбокс «Работать в фоне»: короткий дизайн

### Community 160 - "TextBox"
Cohesion: 0.24
Nodes (8): CommandBox, DelayBox, HourCombo, IdleTextBox, MinuteCombo, PowerPercentBox, WakeWordBox, TextBox

### Community 161 - "EventFile"
Cohesion: 0.50
Nodes (3): EventFile, history, rules

### Community 168 - "BackupManifest"
Cohesion: 0.22
Nodes (9): BackupManifest, checksums, created, events, hotkeys, presets, settings, version (+1 more)

### Community 169 - "Чекбокс «Запретить создание скриншотов» и кнопка «Удалить скриншоты» — короткий дизайн"
Cohesion: 0.22
Nodes (8): Намерение, Не делаем, Оговорки, Подходы, Проверка, Цели, Чекбокс «Запретить создание скриншотов» и кнопка «Удалить скриншоты» — короткий дизайн, Что решил пользователь

### Community 173 - "Дизайн: выбор раскладки окон и событие «Процесс»"
Cohesion: 0.25
Nodes (7): Дизайн: выбор раскладки окон и событие «Процесс», Намерение, Ограничения, Подходы, Решения, Цели, Что остаётся исполнителю

### Community 174 - "WindowLayoutStore.Load"
Cohesion: 0.24
Nodes (7): WindowEntry, WindowLayout, WindowLayoutDto, mode, name, savedAt, windows

### Community 175 - "Canvas"
Cohesion: 0.50
Nodes (4): PreviewCanvas, ProfilePreviewCanvas, SchemeCanvas, Canvas

### Community 176 - "IconItem"
Cohesion: 0.50
Nodes (4): IconItem, DisplayName, Name, Saved

### Community 177 - "WindowItem"
Cohesion: 0.50
Nodes (4): WindowItem, DisplayName, Name, Saved

### Community 178 - "Подменю «Значки» и «Окна» в меню трея — план реализации"
Cohesion: 0.50
Nodes (3): Global Constraints, Self-Review (заполняется автором плана), Подменю «Значки» и «Окна» в меню трея — план реализации

### Community 179 - "ErrorText"
Cohesion: 0.67
Nodes (3): ErrorText, TimeErrorText, TextBlock

### Community 181 - "CheckBox"
Cohesion: 0.40
Nodes (5): EnabledCheck, ProfileIconsCheck, ProfileSchemeCheck, ProfileWindowsCheck, CheckBox

## Knowledge Gaps
- **210 isolated node(s):** `ListBox`, `Label`, `Binding`, `type`, `preset` (+205 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 808 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **98 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `MainWindow` connect `MainWindow` to `MainWindow.xaml.cs`, `List`, `Window`, `HotkeyDialog`, `PresetDialog`, `App`, `MainWindow.Warn`, `Tools`, `ProfileBinding`, `MainWindow.CommitHotkeys`, `EventBinding`, `Log.Write`, `Preset`, `MainWindow.ApplyPendingSettings`, `ShotViewer`, `MainWindow.BuildEditorPanel`, `IconItem`, `WindowItem`, `EventStore`, `HotkeyBinding`, `Loc.T`, `RoutedEventArgs`?**
  _High betweenness centrality (0.178) - this node is a cross-community bridge._
- **Are the 5 inferred relationships involving `MainWindow` (e.g. with `App.ShowMain()` and `Task 4: EventManager и общий путь применения`) actually correct?**
  _`MainWindow` has 5 INFERRED edges - model-reasoned connections that need verification._
- **What connects `ListBox`, `Label`, `Binding` to the rest of the system?**
  _210 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `IntPtr` be split into smaller, more focused modules?**
  _Cohesion score 0.12773109243697478 - nodes in this community are weakly interconnected._
- **Why does `Window` connect `Window` to `MainWindow`, `ListBox`, `IconPreviewImage`, `RoutedEventArgs`, `StackPanel`, `RowDefinition`, `Canvas`, `Border`, `LogBox`, `MainTabs`, `TextBlock`, `CheckBox`, `ComboBox`?**
  _High betweenness centrality (0.086) - this node is a cross-community bridge._
- **Are the 15 inferred relationships involving `EventBinding` (e.g. with `EventDialog.BtnOk_Click()` and `Task 2: Модель и хранилище событий`) actually correct?**
  _`EventBinding` has 15 INFERRED edges - model-reasoned connections that need verification._
- **Should `steps` be split into smaller, more focused modules?**
  _Cohesion score 0.13333333333333333 - nodes in this community are weakly interconnected._