# Graph Report - Desktop Schematics  (2026-11-23)

## Corpus Check
- 210 files · ~130,672 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 49 file(s) not represented in the graph (top: .exe 23, .dll 23, (none) 2)

## Summary
- 2144 nodes · 4740 edges · 187 communities (96 shown, 91 thin omitted)
- Extraction: 89% EXTRACTED · 11% INFERRED · 0% AMBIGUOUS · INFERRED: 544 edges (avg confidence: 0.91)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `39c1c0bc`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- List
- IntPtr
- steps
- MainWindow.xaml.cs
- Loc.T
- Hotkey docs: dialog and icons
- Window
- [General]
- EventStore
- WindowPickerDialog
- ProfileDialog
- SchemeLayout.Load
- История изменений
- Window
- RenameDialog
- Tools
- Tasks 4–9: шесть изолированных детекторов (параллельная фаза)
- Dark.xaml
- Light.xaml
- DesktopCapture
- EventManager
- Hotkey design docs
- Scheme and snap docs
- Дизайн: правки внешнего вида вкладок и диалогов
- Scheme
- TextBlock
- BackupService
- Deferred settings docs
- Settings tab docs
- VoiceTriggerService
- EventRecord
- [Monitor0]
- Review Focus
- ResourceDictionary
- [Setup]
- MainWindow.RefreshSettingsUi
- Новые триггеры событий — дизайн
- WaveInStream
- Монтаж в коде
- ShotViewer
- run.py
- MainWindow.MainWindow
- MainWindow.SetStatus
- EventDialog
- Review Focus
- Localizer.Apply
- RowDefinition
- Удаление существующих триггеров событий — короткий дизайн
- Решение
- Review Focus
- HotkeyBinding
- Border
- Дизайн: единицы простоя и отступы редакторов событий
- AGENTS.md — проект Desktop Schematics
- SelectionChangedEventArgs
- Review Focus
- CheckBox
- EventDialog.EventDialog
- WindowLayout
- ProfileBinding
- WindowItem
- ComboBox
- MainWindow
- RoutedEventArgs
- Дизайн: колонка «События» (вкладка «Сценарии»)
- Независимые типы «Схема / Значки / Окна» и удаление пресета как типа
- Подменю «Пресеты» в трее — короткий дизайн
- Профили / рабочие режимы — дизайн
- EventBinding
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
- ProcessTrigger
- StackPanel
- Передача состояния — Desktop Schematics
- IconLayoutStore
- Подменю «Значки» и «Окна» в меню трея — план реализации
- App
- TimeList
- ErrorText
- WindowLayoutStore.ReadData
- Review Focus
- WindowEntryDto
- Review Focus
- Идеи для будущего развития Desktop Schematics
- Дизайн: выбор раскладки окон и событие «Процесс»
- TextBox
- CheckBox
- ProfilePreviewCanvas
- Дизайн: плотное расположение списков в диалогах
- AppUiSettings
- Log.Write
- ProfileCompatibility.Check
- Review Focus
- App.App_Startup
- ProfileItem
- DelayLabel
- Автоматическое восстановление касания мониторов — короткий дизайн
- Window
- MainTabs
- StateCheck
- AddTimeButton
- LogBox

## God Nodes (most connected - your core abstractions)
1. `MainWindow` - 181 edges
2. `Window` - 91 edges
3. `EventBinding` - 66 edges
4. `MonitorPresets` - 48 edges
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
- `Проверки` --references--> `Scheme`  [INFERRED]
  docs/superpowers/specs/2026-11-22-profiles-design.md → Desktop Schematics/Scheme.cs
- `Не делаем` --references--> `DesktopCapture`  [INFERRED]
  docs/superpowers/specs/2026-11-21-screenshot-settings-design.md → Desktop Schematics/Services.Capture.cs
- `Task 3: Icons independent of presets` --references--> `IconLayoutStore`  [INFERRED]
  docs/superpowers/plans/2026-11-22-independent-types.md → Desktop Schematics/Services.Store.cs

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **Deferred settings apply flow** — docs_superpowers_plans_2026_11_20_settings_apply_pending_state, docs_superpowers_plans_2026_11_20_settings_apply_has_pending_changes, docs_superpowers_plans_2026_11_20_settings_apply_update_pending_markers, docs_superpowers_plans_2026_11_20_settings_apply_apply_pending_settings, docs_superpowers_plans_2026_11_20_settings_apply_dirty_markers [EXTRACTED 1.00]
- **Hotkey binding application flow** — docs_superpowers_plans_2026_11_19_hotkeys_hotkey_binding, docs_superpowers_plans_2026_11_19_hotkeys_hotkey_store, docs_superpowers_plans_2026_11_19_hotkeys_hotkey_manager, docs_superpowers_specs_2026_11_19_hotkeys_design_apply_preset_in_background, docs_superpowers_plans_2026_11_19_hotkeys_hotkey_dialog [EXTRACTED 1.00]
- **Icon operations in the Presets tab** — docs_superpowers_plans_2026_11_19_icon_buttons_btn_icons_apply, docs_superpowers_specs_2026_11_19_icon_buttons_design_btn_icons_load, docs_superpowers_plans_2026_11_19_icon_buttons_icon_layout_store, docs_superpowers_specs_2026_11_19_icon_buttons_design_icon_sidecars [EXTRACTED 1.00]

## Communities (187 total, 91 thin omitted)

### Community 0 - "List"
Cohesion: 0.13
Nodes (5): MonitorInfo, Header, OrientIndex, Summary, MonitorService

### Community 1 - "IntPtr"
Cohesion: 0.13
Nodes (8): WindowLayoutStore, Dir, EnumWindowsProc, MonitorInfo, NativePoint, NativeRect, Path, WindowPlacement

### Community 2 - "steps"
Cohesion: 0.13
Nodes (14): runs-on, steps, jobs, build-and-verify, name, on, pull_request, push (+6 more)

### Community 3 - "MainWindow.xaml.cs"
Cohesion: 0.11
Nodes (4): MonitorPresets, D, WaitCondition, Program

### Community 4 - "Loc.T"
Cohesion: 0.12
Nodes (4): PickerCreateText, Task 2: Реализация подменю (GREEN), Проверка, Решения

### Community 5 - "Hotkey docs: dialog and icons"
Cohesion: 0.08
Nodes (31): FromPreset / None constants, IconCombo, IconLayoutStore.List, verify_hotkey_dialog_two_choices.ps1, BtnIconsApply_Click, DesktopOkLoad, IconLayoutStore, Icon library (IconList) (+23 more)

### Community 6 - "Window"
Cohesion: 0.08
Nodes (40): EventTypeName, HotkeyTooltip, DisplayName, enabled, Info, IsMouseOver, IsNew, Preset (+32 more)

### Community 7 - "[General]"
Cohesion: 0.09
Nodes (22): AlwaysOnTop, AlwaysOnTopMonitorPreview, AutoRefresh, CopySetMonitorsMode, DrawCursorPreview, HideInactiveMonitors, LoadConfigUseMonitorID, LoadConfigUseSerialNumber (+14 more)

### Community 8 - "EventStore"
Cohesion: 0.14
Nodes (11): EventStore, HistoryPath, Marker, EventCreateMarker, Global Constraints, Review Focus, Task 1: Общий стиль карточки привязки, Task 3: UI колонки «События» и диалог (+3 more)

### Community 9 - "WindowPickerDialog"
Cohesion: 0.06
Nodes (28): Monitor, Proc, Selected, Title, WindowInfo, bd, BtnCancel, BtnOk (+20 more)

### Community 10 - "ProfileDialog"
Cohesion: 0.12
Nodes (16): ApplyIconsCheck, ApplySchemeCheck, ApplyWindowsCheck, CancelButton, IconsList, NameBox, OkButton, SchemeList (+8 more)

### Community 11 - "SchemeLayout.Load"
Cohesion: 0.25
Nodes (6): SchemeLayout, SchemeStore, CfgMonitor, Task 2: Switch scheme consumers from Preset to Scheme, Task 1: Харнес пикера (RED), Подходы и выбор

### Community 12 - "История изменений"
Cohesion: 0.06
Nodes (31): 0.0.10.1b — 22.11.2026, 0.0.10.2b — 22.11.2026, 0.0.10.3b — 22.11.2026, 0.0.10.4b — 22.11.2026, 0.0.10.5b — 22.11.2026, 0.0.10.6b — 22.11.2026, 0.0.10.7b — 22.11.2026, 0.0.10.8b — 22.11.2026 (+23 more)

### Community 13 - "Window"
Cohesion: 0.13
Nodes (19): BtnCancel, BtnOk, ErrorText, IconCombo, ModeCombo, PresetCombo, ProfileCombo, ProfileIconsCheck (+11 more)

### Community 14 - "RenameDialog"
Cohesion: 0.13
Nodes (13): RenameDialog, Result, Global Constraints, Review Focus, Scheme Picker Implementation Plan, Task 2: XAML, локализация и переименование кнопки, Task 4: Релиз 0.0.12b.1, Дизайн: пикер схем на вкладке «Схема» (+5 more)

### Community 15 - "Tools"
Cohesion: 0.15
Nodes (9): Tools, Dok, EventsDir, HotkeysDir, Mmt, PresetFilesDir, PresetsDir, SettingsPath (+1 more)

### Community 16 - "Tasks 4–9: шесть изолированных детекторов (параллельная фаза)"
Cohesion: 0.16
Nodes (10): IdleTrigger, LASTINPUTINFO, Task 10: Общая верификация фазы детекторов, Task 4: `EventTriggers.Schedule.cs` — расписание, Task 5: `EventTriggers.Idle.cs` — простой, Task 6: `EventTriggers.Power.cs` — питание, Task 7: `EventTriggers.Monitor.cs` — конкретный монитор, Task 8: `EventTriggers.Foreground.cs` — приложение в фокусе (+2 more)

### Community 19 - "DesktopCapture"
Cohesion: 0.08
Nodes (11): Структура, DesktopCapture, DesktopRect, Height, Width, EnumMonitorProc, EnumWindowsProc, DisplayDevices (+3 more)

### Community 20 - "EventManager"
Cohesion: 0.12
Nodes (11): EventManager, Global Constraints, Review Focus, Task 11: `EventManager` — таймер, состояния, задержка B, гейтирование, Task 13: Главное окно — редактирование, дублирование, карточка, Reload, Task 15: Интеграция, полный прогон, деплой, Task 1: Модель правила — `param`, `delay`, шесть типов, валидация, Task 2: Локализация новых типов и редакторов (+3 more)

### Community 21 - "Hotkey design docs"
Cohesion: 0.25
Nodes (11): AppSettings.Hotkeys, HotkeyBinding, HotkeyDialog, HotkeyManager, HotkeyStore, MOD_NOREPEAT / WM_HOTKEY dedupe, Scenarios tab (Сценарии), app.settings.json hotkeys key (+3 more)

### Community 22 - "Scheme and snap docs"
Cohesion: 0.22
Nodes (11): RenderScheme, SchemeCanvas, Scheme panning, schemePanX / schemePanY, FinishDrag, No gaps / no overlaps invariant, RectFits, SnapToggle (+3 more)

### Community 23 - "Дизайн: правки внешнего вида вкладок и диалогов"
Cohesion: 0.12
Nodes (15): Выравнивание в режиме «Отдельно», Дизайн: правки внешнего вида вкладок и диалогов, Дополнительно — вкладка «Пресеты», Дополнительно — переименование вкладки «Схема», Картинка 1 — вкладка «Профили», Картинка 2 — диалоги «Горячая клавиша» и «Событие», режим «Отдельно», Картинка 3 — диалог «Событие», режим «Профиль», Намерение и причина (+7 more)

### Community 24 - "Scheme"
Cohesion: 0.31
Nodes (4): Scheme, MonitorRef, Task 3: Логика пикера, Как это делается (решённые детали)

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

### Community 30 - "EventRecord"
Cohesion: 0.11
Nodes (16): EventRecord, Param, Preset, Result, Time, Type, EventFile, history (+8 more)

### Community 31 - "[Monitor0]"
Cohesion: 0.15
Nodes (12): BitsPerPixel, DisplayFlags, DisplayFrequency, DisplayOrientation, Height, MonitorID, Name, PositionX (+4 more)

### Community 33 - "Review Focus"
Cohesion: 0.16
Nodes (9): File ownership (не_crossing), Global Constraints, Review Focus, Task A — Инфраструктура, версия, установщик, тесты, документы, Task B — Локализация, мелочи UX, разбиение ShotViewer, Task C — Backup v2, Task E — Уборка мёртвого кода, Task F — Интеграция и релиз (координатор, после всех потоков) (+1 more)

### Community 34 - "ResourceDictionary"
Cohesion: 0.09
Nodes (25): HasItems, IsDropDownOpen, IsReadOnly, IsSubmenuOpen, ViewportSize, arrow, bd, box (+17 more)

### Community 35 - "[Setup]"
Cohesion: 0.06
Nodes (30): if CurPageID, if CurUninstallStep, english.DesktopIcon, english.ProgramFilesError, russian.DesktopIcon, russian.ProgramFilesError, [Code], [CustomMessages] (+22 more)

### Community 36 - "MainWindow.RefreshSettingsUi"
Cohesion: 0.09
Nodes (16): Review Focus, Task 1: RED-харнесс и регистрация, Task 2: GREEN — модель, UI, guards, удаление, Task 3: проверки и деплой, Global Constraints, Review Focus, Task 1: RED-харнесс, Task 2: GREEN-реализация и проверки (+8 more)

### Community 37 - "Новые триггеры событий — дизайн"
Cohesion: 0.10
Nodes (19): UI (`EventDialog.xaml`, `EventDialog.xaml.cs`), Антицели, Архитектура детекции, Вычислитель условий (новый файл `EventTriggers.cs`, добавить в `csproj`), Главное окно (`MainWindow.xaml.cs`), Локализация (`Settings.cs`), Модель (`Events.cs`), Намерение (+11 more)

### Community 38 - "WaveInStream"
Cohesion: 0.07
Nodes (13): WaveInStream, CanRead, CanSeek, CanWrite, GCHeader, Owner, Pointer, Length (+5 more)

### Community 39 - "Монтаж в коде"
Cohesion: 0.17
Nodes (11): Локализация, Монтаж в коде, Намерение, Не делаем, Ограничения / оговорки, Подменю «Значки», Подменю «Значки» и «Окна» в меню трея — короткий дизайн, Подменю «Окна» (+3 more)

### Community 40 - "ShotViewer"
Cohesion: 0.06
Nodes (11): 0.0.10b — 22.11.2026, ImportDialog, Selected, PreviewHelper, ShotViewer, CompareShot, Category, DisplayName (+3 more)

### Community 43 - "MainWindow.SetStatus"
Cohesion: 0.14
Nodes (10): EditableMonitor, Global Constraints, Review Focus, Task 1: RED-харнесс проверки связности схемы, Task 2: GREEN — реализация автоисправления, Task 3: Проверки и деплой, Автоматическое восстановление касания мониторов — план реализации, Решение (+2 more)

### Community 44 - "EventDialog"
Cohesion: 0.18
Nodes (5): PresetCombo, EventDialog, Binding, Task 12: Диалог правила — типизированные редакторы и задержка, Code-behind (`EventDialog.xaml.cs`)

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

### Community 51 - "Review Focus"
Cohesion: 0.29
Nodes (6): Global Constraints, Review Focus, Task 1: UI «Простого» и отступы редакторов, Task 2: Локализация новых подписей, Task 3: Полная верификация, Единицы простоя и отступы редакторов — Implementation Plan

### Community 52 - "HotkeyBinding"
Cohesion: 0.11
Nodes (13): HotkeyBinding, combo, enabled, icons, preset, profile, profileIcons, profileMode (+5 more)

### Community 53 - "Border"
Cohesion: 0.50
Nodes (4): bd, CardBorder, DetailsBorder, Border

### Community 54 - "Дизайн: единицы простоя и отступы редакторов событий"
Cohesion: 0.15
Nodes (12): Approaches, Goals, Non-goals, XAML (`EventDialog.xaml`), Дизайн: единицы простоя и отступы редакторов событий, Локализация (`Settings.cs`), Намерение, Ограничения (+4 more)

### Community 55 - "AGENTS.md — проект Desktop Schematics"
Cohesion: 0.12
Nodes (15): AGENTS.md — проект Desktop Schematics, Визуальные изменения, Жёсткие запреты, Жёсткие запреты, Код и архитектура, Память, Полезные детали, Рабочий процесс (важно) (+7 more)

### Community 56 - "SelectionChangedEventArgs"
Cohesion: 0.20
Nodes (3): ModeCombo, PowerConditionCombo, PowerModeCombo

### Community 57 - "Review Focus"
Cohesion: 0.20
Nodes (8): Global Constraints, Independent Types (Scheme / Icons / Windows) Implementation Plan, Review Focus, Task 1: Scheme type and SchemeStore, Task 3: Icons independent of presets, Task 4: Presets tab stub, tab order, and Preset removal, Task 5: Compatibility, harnesses, release 0.0.12b, Task 6: GUI verification (after explicit permission)

### Community 58 - "CheckBox"
Cohesion: 0.14
Nodes (14): ApplyIconsCheck, ApplySchemeCheck, ApplyWindowsCheck, PreviewIconsCheck, PreviewSchemeCheck, PreviewWindowsCheck, SettingsAutostart, SettingsBackground (+6 more)

### Community 59 - "EventDialog.EventDialog"
Cohesion: 0.30
Nodes (7): Description, Description, Description, DisplayName, NameMarks, Task 2: Модель и хранилище событий, Task 1: Модель, хранилище и метки имён

### Community 60 - "WindowLayout"
Cohesion: 0.25
Nodes (7): WindowEntry, WindowLayout, WindowLayoutDto, mode, name, savedAt, windows

### Community 61 - "ProfileBinding"
Cohesion: 0.08
Nodes (27): BindingProfiles, ProfileBinding, applyIcons, applyScheme, applyWindows, icons, name, scheme (+19 more)

### Community 62 - "WindowItem"
Cohesion: 0.50
Nodes (4): WindowItem, DisplayName, Name, Saved

### Community 63 - "ComboBox"
Cohesion: 0.40
Nodes (5): SchemePicker, SettingsLangCombo, SettingsThemeCombo, VoiceDeviceCombo, ComboBox

### Community 64 - "MainWindow"
Cohesion: 0.09
Nodes (7): MainWindow, SelectedEvent, SelectedHotkey, SelectedIcon, SelectedProfile, SelectedWindow, SelectedRunInBackground

### Community 66 - "Дизайн: колонка «События» (вкладка «Сценарии»)"
Cohesion: 0.14
Nodes (13): Анти-цели, Дизайн: колонка «События» (вкладка «Сценарии»), Локализация, Мои решения (можно поправить), Намерение и почему, Не-цели, Общий путь применения, Ограничения (+5 more)

### Community 67 - "Независимые типы «Схема / Значки / Окна» и удаление пресета как типа"
Cohesion: 0.20
Nodes (9): Anti-goals (что было бы провалом), Approaches, Constraints, Goals, Intent и why, Non-goals, Независимые типы «Схема / Значки / Окна» и удаление пресета как типа, Решения, принятые при написании документа (+1 more)

### Community 68 - "Подменю «Пресеты» в трее — короткий дизайн"
Cohesion: 0.25
Nodes (7): Намерение, Не делаем, Ограничения, Подменю «Пресеты» в трее — короткий дизайн, Подход, Проверка, Цели

### Community 70 - "Профили / рабочие режимы — дизайн"
Cohesion: 0.20
Nodes (9): Интерфейс, Метки имён, Модель и данные, Подход к предпросмотру, Проверки, Профили / рабочие режимы — дизайн, Релиз, Цель (+1 more)

### Community 71 - "EventBinding"
Cohesion: 0.09
Nodes (20): EventBinding, delay, enabled, icons, param, preset, profile, profileIcons (+12 more)

### Community 72 - "ListBox"
Cohesion: 0.33
Nodes (6): EventList, HotkeyList, IconList, ProfilesList, WindowList, ListBox

### Community 76 - "BackupManifest"
Cohesion: 0.22
Nodes (9): BackupManifest, checksums, created, events, hotkeys, presets, settings, version (+1 more)

### Community 80 - "Src"
Cohesion: 0.10
Nodes (7): ReadText(), Src(), CheckCombosLeft(), CheckSpacing(), CheckVerticalGap(), Slice(), TagOf()

### Community 108 - "HotkeyDialog"
Cohesion: 0.11
Nodes (6): ComboText, HotkeyDialog, KBDLLHOOKSTRUCT, LowLevelKeyboardProc, Result, TextBox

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

### Community 142 - "ProcessTrigger"
Cohesion: 0.36
Nodes (3): ProcessTrigger, Global Constraints, Окна и событие «Процесс» Implementation Plan

### Community 143 - "StackPanel"
Cohesion: 0.50
Nodes (4): DetailsPanel, EditorList, ProfileCard, StackPanel

### Community 145 - "Передача состояния — Desktop Schematics"
Cohesion: 0.29
Nodes (6): Важные пути, Команды, Оговорки и ловушки, Передача состояния — Desktop Schematics, Правила пользователя (действуют), Текущее состояние

### Community 149 - "IconLayoutStore"
Cohesion: 0.17
Nodes (6): IconItem, DisplayName, Name, Saved, IconLayoutStore, Dir

### Community 150 - "Подменю «Значки» и «Окна» в меню трея — план реализации"
Cohesion: 0.29
Nodes (6): Global Constraints, Review Focus, Self-Review (заполняется автором плана), Task 1: RED-харнесс и регистрация в агрегаторе, Task 3: Интеграция, проверки и деплой, Подменю «Значки» и «Окна» в меню трея — план реализации

### Community 151 - "App"
Cohesion: 0.14
Nodes (3): App, Task D — Поведение приложения, Менеджер (`Events.cs`, `EventManager`)

### Community 153 - "ErrorText"
Cohesion: 0.67
Nodes (3): ErrorText, TimeErrorText, TextBlock

### Community 154 - "WindowLayoutStore.ReadData"
Cohesion: 0.27
Nodes (3): WindowDataDto, layouts, Проверка совместимости по мониторам

### Community 155 - "Review Focus"
Cohesion: 0.29
Nodes (6): Global Constraints, Review Focus, Task 3: Вкладка «Профили», диалог и применение, Task 4: DATA-политика и совместимость, Task 5: Релиз `0.0.10b`, Профили Implementation Plan

### Community 156 - "WindowEntryDto"
Cohesion: 0.18
Nodes (11): WindowEntryDto, height, maximized, minimized, monitor, path, proc, title (+3 more)

### Community 157 - "Review Focus"
Cohesion: 0.29
Nodes (6): Dialog Spacing Implementation Plan, Global Constraints, Review Focus, Task 1: Харнесы (RED), Task 2: XAML и GREEN, Task 3: Релиз 0.0.12.6b

### Community 158 - "Идеи для будущего развития Desktop Schematics"
Cohesion: 0.33
Nodes (5): 1. Профили / «рабочие режимы» — рекомендуется начать с этого, 2. Безопасное применение / Undo, 3. Умное расписание, 4. Перенос настроек одним файлом, Идеи для будущего развития Desktop Schematics

### Community 159 - "Дизайн: выбор раскладки окон и событие «Процесс»"
Cohesion: 0.29
Nodes (6): Дизайн: выбор раскладки окон и событие «Процесс», Намерение, Ограничения, Подходы, Цели, Что остаётся исполнителю

### Community 160 - "TextBox"
Cohesion: 0.24
Nodes (8): CommandBox, DelayBox, HourCombo, IdleTextBox, MinuteCombo, PowerPercentBox, WakeWordBox, TextBox

### Community 161 - "CheckBox"
Cohesion: 0.40
Nodes (5): EnabledCheck, ProfileIconsCheck, ProfileSchemeCheck, ProfileWindowsCheck, CheckBox

### Community 166 - "ProfilePreviewCanvas"
Cohesion: 0.67
Nodes (3): ProfilePreviewCanvas, SchemeCanvas, Canvas

### Community 168 - "Дизайн: плотное расположение списков в диалогах"
Cohesion: 0.29
Nodes (6): Дизайн: плотное расположение списков в диалогах, Макет, Намерение, Ограничения, Подходы, Решение

### Community 169 - "AppUiSettings"
Cohesion: 0.14
Nodes (15): AppUiSettings, ForbidScreenshots, Marks, RunInBackground, ShowLog, Global Constraints, Настройки скриншотов Implementation Plan, Намерение (+7 more)

### Community 172 - "Log.Write"
Cohesion: 0.24
Nodes (4): 0.0.7 beta — 22.11.2026, HotkeyManager, Log, DisplayModes

### Community 174 - "Review Focus"
Cohesion: 0.25
Nodes (7): Global Constraints, Review Focus, Task 1: Харнес визуальных правок (RED), Task 2: XAML-правки, Task 3: GREEN и сборка, Task 4: Релиз 0.0.12.3b, UI Design Fixes Implementation Plan

### Community 178 - "ProfileItem"
Cohesion: 0.50
Nodes (4): ProfileItem, DisplayName, Info, IsNew

### Community 180 - "Автоматическое восстановление касания мониторов — короткий дизайн"
Cohesion: 0.33
Nodes (5): Автоматическое восстановление касания мониторов — короткий дизайн, Намерение, Оговорки, Подход, Проверка

### Community 181 - "Window"
Cohesion: 0.13
Nodes (26): DelayPanel, ForegroundCombo, ForegroundModeCombo, ForegroundPanel, IconCombo, IdlePanel, MonitorCombo, MonitorPanel (+18 more)

### Community 186 - "AddTimeButton"
Cohesion: 0.40
Nodes (4): AddTimeButton, BtnCancel, BtnOk, Button

## Knowledge Gaps
- **198 isolated node(s):** `ListBox`, `Label`, `Binding`, `type`, `preset` (+193 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 856 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **91 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `MainWindow` connect `MainWindow` to `List`, `MainWindow.xaml.cs`, `Loc.T`, `Window`, `EventStore`, `MainWindow.IconPreview_Click`, `RenameDialog`, `Tools`, `IconLayoutStore`, `Scheme`, `MainWindow.RefreshSettingsUi`, `ShotViewer`, `MainWindow.MainWindow`, `MainWindow.SetStatus`, `EventDialog`, `App.App_Startup`, `ProfileItem`, `HotkeyBinding`, `SelectionChangedEventArgs`, `ProfileBinding`, `WindowItem`, `RoutedEventArgs`, `EventBinding`, `HotkeyDialog`?**
  _High betweenness centrality (0.167) - this node is a cross-community bridge._
- **Are the 5 inferred relationships involving `MainWindow` (e.g. with `App.ShowMain()` and `Task 4: EventManager и общий путь применения`) actually correct?**
  _`MainWindow` has 5 INFERRED edges - model-reasoned connections that need verification._
- **What connects `ListBox`, `Label`, `Binding` to the rest of the system?**
  _198 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `List` be split into smaller, more focused modules?**
  _Cohesion score 0.1329268292682927 - nodes in this community are weakly interconnected._
- **Why does `EventBinding` connect `EventBinding` to `MainWindow`, `RoutedEventArgs`, `MainWindow.xaml.cs`, `Независимые типы «Схема / Значки / Окна» и удаление пресета как типа`, `Новые триггеры событий — дизайн`, `EventStore`, `ForegroundTrigger`, `EventDialog`, `ProcessTrigger`, `Tasks 4–9: шесть изолированных детекторов (параллельная фаза)`, `ProfileBinding`, `EventManager`, `App`, `EventDialog.EventDialog`, `VoiceTriggerService`, `EventRecord`?**
  _High betweenness centrality (0.064) - this node is a cross-community bridge._
- **Are the 16 inferred relationships involving `EventBinding` (e.g. with `EventDialog.BtnOk_Click()` and `Task 2: Модель и хранилище событий`) actually correct?**
  _`EventBinding` has 16 INFERRED edges - model-reasoned connections that need verification._
- **Should `IntPtr` be split into smaller, more focused modules?**
  _Cohesion score 0.13229018492176386 - nodes in this community are weakly interconnected._