# Graph Report - Desktop Schematics  (2026-11-22)

## Corpus Check
- 206 files · ~126,792 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 45 file(s) not represented in the graph (top: .dll 23, .exe 19, (none) 2)

## Summary
- 2096 nodes · 4693 edges · 191 communities (95 shown, 96 thin omitted)
- Extraction: 88% EXTRACTED · 12% INFERRED · 0% AMBIGUOUS · INFERRED: 543 edges (avg confidence: 0.91)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `b3ca3511`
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
- HotkeyDialog
- WindowPickerDialog
- Window
- EventStore
- История изменений
- App
- MainWindow.MainWindow
- Tools
- Tasks 4–9: шесть изолированных детекторов (параллельная фаза)
- Dark.xaml
- Light.xaml
- DesktopCapture
- EventManager
- Hotkey design docs
- Scheme and snap docs
- ComboBox
- ProfileBinding
- TextBlock
- BackupService
- Deferred settings docs
- Settings tab docs
- VoiceTriggerService
- EventBinding
- [Monitor0]
- Review Focus
- Review Focus
- ResourceDictionary
- [Setup]
- MainWindow.ApplyPendingSettings
- Новые триггеры событий — дизайн
- WaveInStream
- Монтаж в коде
- ShotViewer
- run.py
- События и карточки сценариев: Implementation Plan
- MainWindow.BuildEditorPanel
- EventDialog
- Review Focus
- Localizer.Apply
- RowDefinition
- Удаление существующих триггеров событий — короткий дизайн
- Решение
- HotkeyBinding
- Border
- EventDialog.BuildParam
- AGENTS.md — проект Desktop Schematics
- App.StartBackgroundManagers
- Loc.T
- CheckBox
- NameMarks.SchemeName
- WindowLayoutStore.Load
- ProfileStore.Load
- Window
- ComboBox
- MainWindow
- MainWindow.Warn
- Дизайн: колонка «События» (вкладка «Сценарии»)
- DisplayModes.GetResolutions
- Подменю «Пресеты» в трее — короткий дизайн
- Профили / рабочие режимы — дизайн
- ProcessTrigger
- ListBox
- Type
- BackupManifest
- Src
- Window
- [DesktopOK]
- AppSettings
- Review Focus
- ForegroundTrigger
- MainWindow.IconPreview_Click
- Вертикальные разграничители колонок в диалоге «Выбор окон»
- Передача состояния — Desktop Schematics
- StackPanel
- VoiceSettings
- IconLayoutStore
- SchemeStore.LoadAll
- TimeList
- Review Focus
- WindowLayoutStore.ReadData
- Решение
- WindowEntryDto
- Подменю «Значки» и «Окна» в меню трея — план реализации
- Идеи для будущего развития Desktop Schematics
- EventTriggers.IsTrue
- TextBox
- ProfileDialog
- ProfilePreviewCanvas
- MainWindow.RenderProfilePreview
- AppUiSettings
- HotkeyManager
- Дизайн: выбор раскладки окон и событие «Процесс»
- Task 2: Служба распознавания и подключение к EventManager
- Голосовые команды — дизайн
- WindowItem
- ProfileCompatibility.Check
- Автоматическое восстановление касания мониторов — короткий дизайн
- Window
- MainTabs
- Дизайн: пикер схем на вкладке «Схема»
- App.App_Startup
- AddTimeButton
- ProfileItem
- D
- Program.Main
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
- `Что не входит` --references--> `ProfileCompatibility`  [INFERRED]
  docs/superpowers/specs/2026-11-22-binding-profiles-design.md → Desktop Schematics/Profiles.Compatibility.cs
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

## Communities (191 total, 96 thin omitted)

### Community 0 - "Scheme"
Cohesion: 0.13
Nodes (18): Scheme, SchemeLayout, SchemeStore, MonitorRef, Task 1: Scheme type and SchemeStore, Task 2: Switch scheme consumers from Preset to Scheme, Task 1: Харнес пикера (RED), Anti-goals (что было бы провалом) (+10 more)

### Community 1 - "IntPtr"
Cohesion: 0.13
Nodes (9): WindowInfo, WindowLayoutStore, Dir, EnumWindowsProc, MonitorInfo, NativePoint, NativeRect, Path (+1 more)

### Community 2 - "steps"
Cohesion: 0.13
Nodes (14): runs-on, steps, jobs, build-and-verify, name, on, pull_request, push (+6 more)

### Community 4 - "List"
Cohesion: 0.11
Nodes (7): MonitorInfo, Header, OrientIndex, Summary, MonitorService, StateCheck, CfgMonitor

### Community 5 - "Hotkey docs: dialog and icons"
Cohesion: 0.08
Nodes (31): FromPreset / None constants, IconCombo, IconLayoutStore.List, verify_hotkey_dialog_two_choices.ps1, BtnIconsApply_Click, DesktopOkLoad, IconLayoutStore, Icon library (IconList) (+23 more)

### Community 6 - "Window"
Cohesion: 0.08
Nodes (40): EventTypeName, HotkeyTooltip, DisplayName, enabled, Info, IsMouseOver, IsNew, Preset (+32 more)

### Community 7 - "[General]"
Cohesion: 0.09
Nodes (22): AlwaysOnTop, AlwaysOnTopMonitorPreview, AutoRefresh, CopySetMonitorsMode, DrawCursorPreview, HideInactiveMonitors, LoadConfigUseMonitorID, LoadConfigUseSerialNumber (+14 more)

### Community 8 - "HotkeyDialog"
Cohesion: 0.12
Nodes (6): ComboText, HotkeyDialog, KBDLLHOOKSTRUCT, LowLevelKeyboardProc, Result, TextBox

### Community 9 - "WindowPickerDialog"
Cohesion: 0.11
Nodes (13): SelectAllCheck, WindowList, WindowPickerDialog, AllChecked, Mode, PickerRow, Monitor, Proc (+5 more)

### Community 10 - "Window"
Cohesion: 0.23
Nodes (11): ApplyIconsCheck, ApplySchemeCheck, ApplyWindowsCheck, IconsList, NameBox, SchemeList, Window, WindowsList (+3 more)

### Community 11 - "EventStore"
Cohesion: 0.11
Nodes (19): EventRecord, Param, Preset, Result, Time, Type, EventStore, EventFile (+11 more)

### Community 12 - "История изменений"
Cohesion: 0.07
Nodes (29): 0.0.10.1b — 22.11.2026, 0.0.10.2b — 22.11.2026, 0.0.10.3b — 22.11.2026, 0.0.10.4b — 22.11.2026, 0.0.10.5b — 22.11.2026, 0.0.10.6b — 22.11.2026, 0.0.10.7b — 22.11.2026, 0.0.10.8b — 22.11.2026 (+21 more)

### Community 14 - "MainWindow.MainWindow"
Cohesion: 0.16
Nodes (4): EventCreateMarker, AutoStart, Task 3: UI колонки «События» и диалог, UI — вкладка «Сценарии», правая колонка (`MainWindow.xaml` 466-476)

### Community 15 - "Tools"
Cohesion: 0.15
Nodes (9): Tools, Dok, EventsDir, HotkeysDir, Mmt, PresetFilesDir, PresetsDir, SettingsPath (+1 more)

### Community 16 - "Tasks 4–9: шесть изолированных детекторов (параллельная фаза)"
Cohesion: 0.16
Nodes (10): IdleTrigger, LASTINPUTINFO, Task 10: Общая верификация фазы детекторов, Task 4: `EventTriggers.Schedule.cs` — расписание, Task 5: `EventTriggers.Idle.cs` — простой, Task 6: `EventTriggers.Power.cs` — питание, Task 7: `EventTriggers.Monitor.cs` — конкретный монитор, Task 8: `EventTriggers.Foreground.cs` — приложение в фокусе (+2 more)

### Community 19 - "DesktopCapture"
Cohesion: 0.11
Nodes (7): Структура, DesktopCapture, DesktopRect, Height, Width, EnumMonitorProc, EnumWindowsProc

### Community 20 - "EventManager"
Cohesion: 0.23
Nodes (4): EventManager, Task 11: `EventManager` — таймер, состояния, задержка B, гейтирование, Менеджер (`Events.cs`, `EventManager`), `Events.cs`

### Community 21 - "Hotkey design docs"
Cohesion: 0.25
Nodes (11): AppSettings.Hotkeys, HotkeyBinding, HotkeyDialog, HotkeyManager, HotkeyStore, MOD_NOREPEAT / WM_HOTKEY dedupe, Scenarios tab (Сценарии), app.settings.json hotkeys key (+3 more)

### Community 22 - "Scheme and snap docs"
Cohesion: 0.22
Nodes (11): RenderScheme, SchemeCanvas, Scheme panning, schemePanX / schemePanY, FinishDrag, No gaps / no overlaps invariant, RectFits, SnapToggle (+3 more)

### Community 23 - "ComboBox"
Cohesion: 0.12
Nodes (15): ForegroundCombo, ForegroundModeCombo, IconCombo, ModeCombo, MonitorCombo, PowerConditionCombo, PowerModeCombo, ProcessCombo (+7 more)

### Community 24 - "ProfileBinding"
Cohesion: 0.22
Nodes (8): ProfileBinding, applyIcons, applyScheme, applyWindows, icons, name, scheme, windows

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
Cohesion: 0.22
Nodes (6): VoiceTriggerService, Instance, IsListening, WaveInCaps, Task 4: Жизненный цикл и интеграция, Реализация

### Community 30 - "EventBinding"
Cohesion: 0.11
Nodes (16): EventBinding, delay, Description, enabled, icons, param, preset, profile (+8 more)

### Community 31 - "[Monitor0]"
Cohesion: 0.15
Nodes (12): BitsPerPixel, DisplayFlags, DisplayFrequency, DisplayOrientation, Height, MonitorID, Name, PositionX (+4 more)

### Community 32 - "Review Focus"
Cohesion: 0.20
Nodes (8): Global Constraints, Review Focus, Task 13: Главное окно — редактирование, дублирование, карточка, Reload, Task 15: Интеграция, полный прогон, деплой, Task 1: Модель правила — `param`, `delay`, шесть типов, валидация, Task 2: Локализация новых типов и редакторов, Task 3: Каркас вычислителя условий и регистрация файлов в csproj, Новые триггеры событий — Implementation Plan

### Community 33 - "Review Focus"
Cohesion: 0.19
Nodes (9): File ownership (не_crossing), Global Constraints, Review Focus, Task A — Инфраструктура, версия, установщик, тесты, документы, Task B — Локализация, мелочи UX, разбиение ShotViewer, Task C — Backup v2, Task E — Уборка мёртвого кода, Task F — Интеграция и релиз (координатор, после всех потоков) (+1 more)

### Community 34 - "ResourceDictionary"
Cohesion: 0.09
Nodes (25): HasItems, IsDropDownOpen, IsReadOnly, IsSubmenuOpen, ViewportSize, arrow, bd, box (+17 more)

### Community 35 - "[Setup]"
Cohesion: 0.06
Nodes (30): if CurPageID, if CurUninstallStep, english.DesktopIcon, english.ProgramFilesError, russian.DesktopIcon, russian.ProgramFilesError, [Code], [CustomMessages] (+22 more)

### Community 36 - "MainWindow.ApplyPendingSettings"
Cohesion: 0.11
Nodes (18): Global Constraints, Review Focus, Task 1: RED-харнесс и регистрация, Task 2: GREEN — модель, UI, guards, удаление, Task 3: проверки и деплой, Настройки скриншотов Implementation Plan, Global Constraints, Review Focus (+10 more)

### Community 37 - "Новые триггеры событий — дизайн"
Cohesion: 0.15
Nodes (12): Антицели, Архитектура детекции, Намерение, Не цели, Новые триггеры событий — дизайн, Ограничения, Подходы, Почему (+4 more)

### Community 38 - "WaveInStream"
Cohesion: 0.07
Nodes (13): WaveInStream, CanRead, CanSeek, CanWrite, GCHeader, Owner, Pointer, Length (+5 more)

### Community 39 - "Монтаж в коде"
Cohesion: 0.17
Nodes (11): Локализация, Монтаж в коде, Намерение, Не делаем, Ограничения / оговорки, Подменю «Значки», Подменю «Значки» и «Окна» в меню трея — короткий дизайн, Подменю «Окна» (+3 more)

### Community 40 - "ShotViewer"
Cohesion: 0.05
Nodes (17): 0.0.10b — 22.11.2026, ImportDialog, Selected, PreviewHelper, ShotViewer, CompareShot, Category, DisplayName (+9 more)

### Community 42 - "События и карточки сценариев: Implementation Plan"
Cohesion: 0.33
Nodes (5): Global Constraints, Review Focus, Task 1: Общий стиль карточки привязки, Task 5: Локализация и итоговая проверка, События и карточки сценариев: Implementation Plan

### Community 43 - "MainWindow.BuildEditorPanel"
Cohesion: 0.14
Nodes (10): EditableMonitor, Global Constraints, Review Focus, Task 1: RED-харнесс проверки связности схемы, Task 2: GREEN — реализация автоисправления, Task 3: Проверки и деплой, Автоматическое восстановление касания мониторов — план реализации, Решение (+2 more)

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

### Community 52 - "HotkeyBinding"
Cohesion: 0.11
Nodes (13): HotkeyBinding, combo, enabled, icons, preset, profile, profileIcons, profileMode (+5 more)

### Community 53 - "Border"
Cohesion: 0.50
Nodes (4): bd, CardBorder, DetailsBorder, Border

### Community 54 - "EventDialog.BuildParam"
Cohesion: 0.10
Nodes (20): Global Constraints, Review Focus, Task 1: UI «Простого» и отступы редакторов, Task 2: Локализация новых подписей, Task 3: Полная верификация, Единицы простоя и отступы редакторов — Implementation Plan, Task 12: Диалог правила — типизированные редакторы и задержка, Approaches (+12 more)

### Community 55 - "AGENTS.md — проект Desktop Schematics"
Cohesion: 0.13
Nodes (14): AGENTS.md — проект Desktop Schematics, Жёсткие запреты, Жёсткие запреты, Код и архитектура, Память, Полезные детали, Рабочий процесс (важно), Сборка (+6 more)

### Community 57 - "Loc.T"
Cohesion: 0.20
Nodes (4): RenameDialog, Result, Task 2: Реализация подменю (GREEN), Проверка

### Community 58 - "CheckBox"
Cohesion: 0.14
Nodes (14): ApplyIconsCheck, ApplySchemeCheck, ApplyWindowsCheck, PreviewIconsCheck, PreviewSchemeCheck, PreviewWindowsCheck, SettingsAutostart, SettingsBackground (+6 more)

### Community 59 - "NameMarks.SchemeName"
Cohesion: 0.32
Nodes (7): Description, Description, DisplayName, NameMarks, Task 2: Модель и хранилище событий, Task 1: Модель, помощник и обратная совместимость, Task 1: Модель, хранилище и метки имён

### Community 60 - "WindowLayoutStore.Load"
Cohesion: 0.24
Nodes (7): WindowEntry, WindowLayout, WindowLayoutDto, mode, name, savedAt, windows

### Community 61 - "ProfileStore.Load"
Cohesion: 0.12
Nodes (16): BindingProfiles, Global Constraints, Review Focus, Task 2: Диалоги — режим, профиль и чекбоксы, Task 3: Применение профиля в горячих клавишах и событиях, Task 4: Обновление устаревшего утверждения плана, версия и релиз 0.0.11b, Task 5: GUI-проверка создания карточек, Привязка профилей к горячим клавишам и событиям Implementation Plan (+8 more)

### Community 62 - "Window"
Cohesion: 0.12
Nodes (14): Monitor, Proc, Selected, Title, bd, BtnCancel, BtnOk, ModeCombo (+6 more)

### Community 63 - "ComboBox"
Cohesion: 0.40
Nodes (5): SchemePicker, SettingsLangCombo, SettingsThemeCombo, VoiceDeviceCombo, ComboBox

### Community 64 - "MainWindow"
Cohesion: 0.07
Nodes (8): MainWindow, SelectedEvent, SelectedHotkey, SelectedIcon, SelectedProfile, SelectedWindow, PickerCreateText, SelectedRunInBackground

### Community 66 - "Дизайн: колонка «События» (вкладка «Сценарии»)"
Cohesion: 0.20
Nodes (9): Анти-цели, Дизайн: колонка «События» (вкладка «Сценарии»), Мои решения (можно поправить), Намерение и почему, Не-цели, Ограничения, Подходы (рассмотрены), Цели (+1 more)

### Community 67 - "DisplayModes.GetResolutions"
Cohesion: 0.19
Nodes (5): DisplayDevices, DisplayModes, NativeDisplay, DEVMODE, DISPLAY_DEVICE

### Community 68 - "Подменю «Пресеты» в трее — короткий дизайн"
Cohesion: 0.25
Nodes (7): Намерение, Не делаем, Ограничения, Подменю «Пресеты» в трее — короткий дизайн, Подход, Проверка, Цели

### Community 70 - "Профили / рабочие режимы — дизайн"
Cohesion: 0.20
Nodes (9): Интерфейс, Метки имён, Модель и данные, Подход к предпросмотру, Проверки, Профили / рабочие режимы — дизайн, Релиз, Цель (+1 more)

### Community 71 - "ProcessTrigger"
Cohesion: 0.36
Nodes (3): ProcessTrigger, Global Constraints, Окна и событие «Процесс» Implementation Plan

### Community 72 - "ListBox"
Cohesion: 0.33
Nodes (6): EventList, HotkeyList, IconList, ProfilesList, WindowList, ListBox

### Community 76 - "BackupManifest"
Cohesion: 0.22
Nodes (9): BackupManifest, checksums, created, events, hotkeys, presets, settings, version (+1 more)

### Community 108 - "Window"
Cohesion: 0.11
Nodes (19): BtnCancel, BtnOk, ErrorText, IconCombo, ModeCombo, PresetCombo, ProfileCombo, ProfileIconsCheck (+11 more)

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

### Community 142 - "Передача состояния — Desktop Schematics"
Cohesion: 0.29
Nodes (6): Важные пути, Команды, Оговорки и ловушки, Передача состояния — Desktop Schematics, Правила пользователя (действуют), Текущее состояние

### Community 143 - "StackPanel"
Cohesion: 0.50
Nodes (4): DetailsPanel, EditorList, ProfileCard, StackPanel

### Community 145 - "VoiceSettings"
Cohesion: 0.24
Nodes (10): VoiceSettings, allowRecording, deviceIndex, language, timeoutMs, VoiceStore, Review Focus, Task 1: Модель, данные и тип события (+2 more)

### Community 149 - "IconLayoutStore"
Cohesion: 0.17
Nodes (6): IconItem, DisplayName, Name, Saved, IconLayoutStore, Dir

### Community 150 - "SchemeStore.LoadAll"
Cohesion: 0.17
Nodes (7): Global Constraints, Review Focus, Scheme Picker Implementation Plan, Task 2: XAML, локализация и переименование кнопки, Task 3: Логика пикера, Task 4: Релиз 0.0.12b.1, Как это делается (решённые детали)

### Community 153 - "Review Focus"
Cohesion: 0.25
Nodes (7): Global Constraints, Independent Types (Scheme / Icons / Windows) Implementation Plan, Review Focus, Task 3: Icons independent of presets, Task 4: Presets tab stub, tab order, and Preset removal, Task 5: Compatibility, harnesses, release 0.0.12b, Task 6: GUI verification (after explicit permission)

### Community 154 - "WindowLayoutStore.ReadData"
Cohesion: 0.27
Nodes (3): WindowDataDto, layouts, Проверка совместимости по мониторам

### Community 155 - "Решение"
Cohesion: 0.29
Nodes (7): UI (`EventDialog.xaml`, `EventDialog.xaml.cs`), Вычислитель условий (новый файл `EventTriggers.cs`, добавить в `csproj`), Главное окно (`MainWindow.xaml.cs`), Локализация (`Settings.cs`), Модель (`Events.cs`), Решение, Харнессы (`Temp\opencode`)

### Community 156 - "WindowEntryDto"
Cohesion: 0.18
Nodes (11): WindowEntryDto, height, maximized, minimized, monitor, path, proc, title (+3 more)

### Community 157 - "Подменю «Значки» и «Окна» в меню трея — план реализации"
Cohesion: 0.29
Nodes (6): Global Constraints, Review Focus, Self-Review (заполняется автором плана), Task 1: RED-харнесс и регистрация в агрегаторе, Task 3: Интеграция, проверки и деплой, Подменю «Значки» и «Окна» в меню трея — план реализации

### Community 158 - "Идеи для будущего развития Desktop Schematics"
Cohesion: 0.33
Nodes (5): 1. Профили / «рабочие режимы» — рекомендуется начать с этого, 2. Безопасное применение / Undo, 3. Умное расписание, 4. Перенос настроек одним файлом, Идеи для будущего развития Desktop Schematics

### Community 159 - "EventTriggers.IsTrue"
Cohesion: 0.20
Nodes (5): MonitorTrigger, EventTriggers, PowerTrigger, ScheduleTrigger, VoiceTrigger

### Community 160 - "TextBox"
Cohesion: 0.24
Nodes (8): CommandBox, DelayBox, HourCombo, IdleTextBox, MinuteCombo, PowerPercentBox, WakeWordBox, TextBox

### Community 161 - "ProfileDialog"
Cohesion: 0.22
Nodes (5): CancelButton, OkButton, ProfileDialog, Chosen, Button

### Community 166 - "ProfilePreviewCanvas"
Cohesion: 0.67
Nodes (3): ProfilePreviewCanvas, SchemeCanvas, Canvas

### Community 169 - "AppUiSettings"
Cohesion: 0.18
Nodes (13): AppUiSettings, ForbidScreenshots, Marks, RunInBackground, ShowLog, Намерение, Не делаем, Оговорки (+5 more)

### Community 172 - "HotkeyManager"
Cohesion: 0.20
Nodes (6): HotkeyManager, Task 4: EventManager и общий путь применения, Локализация, Общий путь применения, Решение: как это строится, Слушатель событий — новый файл `Events.cs` / `EventManager.cs`

### Community 173 - "Дизайн: выбор раскладки окон и событие «Процесс»"
Cohesion: 0.25
Nodes (7): Дизайн: выбор раскладки окон и событие «Процесс», Намерение, Ограничения, Подходы, Решения, Цели, Что остаётся исполнителю

### Community 174 - "Task 2: Служба распознавания и подключение к EventManager"
Cohesion: 0.31
Nodes (4): Global Constraints, Self-review, Task 2: Служба распознавания и подключение к EventManager, Голосовые команды Implementation Plan

### Community 176 - "Голосовые команды — дизайн"
Cohesion: 0.25
Nodes (7): Голосовые команды — дизайн, Два режима голосового события, Микрофон и настройки, Ограничения и риски, Подходы и почему выбран этот, Цель и зачем, Что остаётся на этап планирования

### Community 177 - "WindowItem"
Cohesion: 0.50
Nodes (4): WindowItem, DisplayName, Name, Saved

### Community 180 - "Автоматическое восстановление касания мониторов — короткий дизайн"
Cohesion: 0.33
Nodes (5): Автоматическое восстановление касания мониторов — короткий дизайн, Намерение, Оговорки, Подход, Проверка

### Community 181 - "Window"
Cohesion: 0.13
Nodes (24): DelayLabel, DelayPanel, EnabledCheck, ErrorText, ForegroundPanel, IdlePanel, MonitorPanel, PowerPanel (+16 more)

### Community 183 - "Дизайн: пикер схем на вкладке «Схема»"
Cohesion: 0.33
Nodes (5): Дизайн: пикер схем на вкладке «Схема», Не-цели / анти-цели, Ограничения, Цели, Что остаётся исполнителю

### Community 186 - "AddTimeButton"
Cohesion: 0.40
Nodes (4): AddTimeButton, BtnCancel, BtnOk, Button

### Community 187 - "ProfileItem"
Cohesion: 0.50
Nodes (4): ProfileItem, DisplayName, Info, IsNew

## Knowledge Gaps
- **198 isolated node(s):** `ListBox`, `Label`, `Binding`, `type`, `preset` (+193 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 821 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **96 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `MainWindow` connect `MainWindow` to `Scheme`, `MainWindow.xaml.cs`, `List`, `Window`, `HotkeyDialog`, `MainWindow.IconPreview_Click`, `MainWindow.MainWindow`, `Tools`, `IconLayoutStore`, `SchemeStore.LoadAll`, `ProfileBinding`, `EventBinding`, `MainWindow.ApplyPendingSettings`, `ShotViewer`, `MainWindow.RenderProfilePreview`, `MainWindow.BuildEditorPanel`, `EventDialog`, `HotkeyManager`, `WindowItem`, `RoutedEventArgs`, `HotkeyBinding`, `App.App_Startup`, `Loc.T`, `ProfileItem`, `MainWindow.Warn`?**
  _High betweenness centrality (0.170) - this node is a cross-community bridge._
- **Are the 5 inferred relationships involving `MainWindow` (e.g. with `App.ShowMain()` and `Task 4: EventManager и общий путь применения`) actually correct?**
  _`MainWindow` has 5 INFERRED edges - model-reasoned connections that need verification._
- **What connects `ListBox`, `Label`, `Binding` to the rest of the system?**
  _198 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `Scheme` be split into smaller, more focused modules?**
  _Cohesion score 0.1349206349206349 - nodes in this community are weakly interconnected._
- **Why does `EventBinding` connect `EventBinding` to `Scheme`, `MainWindow.xaml.cs`, `ForegroundTrigger`, `EventStore`, `MainWindow.MainWindow`, `Tasks 4–9: шесть изолированных детекторов (параллельная фаза)`, `VoiceSettings`, `EventManager`, `Решение`, `VoiceTriggerService`, `EventTriggers.IsTrue`, `Review Focus`, `События и карточки сценариев: Implementation Plan`, `EventDialog`, `HotkeyManager`, `Task 2: Служба распознавания и подключение к EventManager`, `App.StartBackgroundManagers`, `NameMarks.SchemeName`, `ProfileStore.Load`, `MainWindow`, `ProcessTrigger`?**
  _High betweenness centrality (0.075) - this node is a cross-community bridge._
- **Are the 16 inferred relationships involving `EventBinding` (e.g. with `EventDialog.BtnOk_Click()` and `Task 2: Модель и хранилище событий`) actually correct?**
  _`EventBinding` has 16 INFERRED edges - model-reasoned connections that need verification._
- **Should `IntPtr` be split into smaller, more focused modules?**
  _Cohesion score 0.1337126600284495 - nodes in this community are weakly interconnected._