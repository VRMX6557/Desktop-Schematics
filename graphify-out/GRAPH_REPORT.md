# Graph Report - Desktop Schematics  (2026-11-23)

## Corpus Check
- 230 files · ~143,460 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 53 file(s) not represented in the graph (top: .exe 27, .dll 23, (none) 2)

## Summary
- 2300 nodes · 4941 edges · 207 communities (109 shown, 98 thin omitted)
- Extraction: 88% EXTRACTED · 12% INFERRED · 0% AMBIGUOUS · INFERRED: 586 edges (avg confidence: 0.92)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `b866fcd7`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- List
- IntPtr
- steps
- MainWindow.xaml.cs
- WindowPickerDialog
- Hotkey docs: dialog and icons
- Window
- [General]
- App.StartBackgroundManagers
- ShotViewer.IconShots
- Window
- ProfileBinding
- История изменений
- Window
- Log.Write
- Tools
- Tasks 4–9: шесть изолированных детекторов (параллельная фаза)
- Dark.xaml
- Light.xaml
- DesktopCapture
- Loc.Msg
- Hotkey design docs
- Scheme and snap docs
- Дизайн: правки внешнего вида вкладок и диалогов
- AppSettings
- TextBlock
- BackupService
- Deferred settings docs
- Settings tab docs
- VoiceTriggerService
- EventRecord
- [Monitor0]
- App
- Review Focus
- ResourceDictionary
- [Setup]
- Новые триггеры событий — дизайн
- WaveInStream
- Монтаж в коде
- ShotViewer
- run.py
- WindowLayoutStore.ReadData
- MainWindow.BuildEditorPanel
- EventDialog
- Review Focus
- Localizer.Apply
- RowDefinition
- Удаление существующих триггеров событий — короткий дизайн
- Решение
- DesktopCapture.PhysicalMonitorRects
- HotkeyStore
- Border
- EventDialog.BuildParam
- AGENTS.md — проект Desktop Schematics
- Window
- MainWindow.ApplyPendingSettings
- CheckBox
- NameMarks.SchemeName
- WindowEntryDto
- ProfileStore.Load
- ComboBox
- ComboBox
- MainWindow
- Loc.T
- Дизайн: колонка «События» (вкладка «Сценарии»)
- Review Focus
- Подменю «Пресеты» в трее — короткий дизайн
- Профили / рабочие режимы — дизайн
- EventBinding
- ListBox
- Type
- BackupManifest
- Src
- HotkeyDialog
- [DesktopOK]
- PreviewHelper
- Review Focus
- ForegroundTrigger
- MainWindow.IconPreview_Click
- Вертикальные разграничители колонок в диалоге «Выбор окон»
- EventManager
- StackPanel
- Автоматическое восстановление касания мониторов — короткий дизайн
- IconLayoutStore
- Подменю «Значки» и «Окна» в меню трея — план реализации
- Review Focus
- HotkeyBinding
- Scheme
- WindowLayout
- Window
- Review Focus
- Review Focus
- Идеи для будущего развития Desktop Schematics
- Кнопки «Создать» и контекстное меню в «Значках» / «Окнах» — дизайн
- TextBox
- Дизайн: отдельная кнопка «Создать» во вкладке «Профили»
- MainWindow.BtnWindowSaveCurrent_Click
- Дизайн: плотное расположение списков в диалогах
- AppUiSettings
- Независимые типы «Схема / Значки / Окна» и удаление пресета как типа
- Дорожная карта идей — Desktop Schematics
- Review Focus
- MainWindow.RefreshEvents
- Дизайн: выбор раскладки окон и событие «Процесс»
- MainWindow.CreateSchemeFromCurrentState
- Спека: переименование поля привязок `preset` → `scheme`
- Window
- MainTabs
- Дизайн: тёмная тема окна «О программе»
- ProfileDialog
- Review Focus
- HotkeyManager
- HotkeyDialog.ComboText_PreviewKeyDown
- AboutDialog
- ProfilePreviewCanvas
- TimeList
- ProcessTrigger
- Голосовые команды — дизайн
- Значки: переименовать «Загрузить» в «Применить» — дизайн
- WindowLayoutStore.ShotPathOf
- Передача состояния — Desktop Schematics
- Review Focus
- Решение
- ProfileCompatibility.Check
- WindowEntry
- Global Constraints
- AddTimeButton
- Program.Main
- EnumWindowsProc

## God Nodes (most connected - your core abstractions)
1. `MainWindow` - 186 edges
2. `Window` - 86 edges
3. `EventBinding` - 71 edges
4. `MonitorPresets` - 49 edges
5. `Window` - 47 edges
6. `ShotViewer` - 45 edges
7. `WindowLayoutStore` - 44 edges
8. `HotkeyBinding` - 42 edges
9. `BackupService` - 42 edges
10. `App` - 39 edges

## Surprising Connections (you probably didn't know these)
- `Task 3: Каркас вычислителя условий и регистрация файлов в csproj` --references--> `EventBinding`  [INFERRED]
  docs/superpowers/plans/2026-11-20-new-event-triggers.md → Desktop Schematics/Events.cs
- `Чтение старых файлов` --references--> `EventFile`  [INFERRED]
  docs/superpowers/specs/2026-11-23-binding-scheme-field.md → Desktop Schematics/Events.cs
- `Этап 11 — Предпросмотр «до/после» профиля` --references--> `PreviewHelper`  [INFERRED]
  docs/superpowers/ROADMAP.md → Desktop Schematics/PreviewHelper.cs
- `Что не входит` --references--> `ProfileCompatibility`  [INFERRED]
  docs/superpowers/specs/2026-11-22-binding-profiles-design.md → Desktop Schematics/Profiles.Compatibility.cs
- `Проверки` --references--> `Scheme`  [INFERRED]
  docs/superpowers/specs/2026-11-22-profiles-design.md → Desktop Schematics/Scheme.cs

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **Deferred settings apply flow** — docs_superpowers_plans_2026_11_20_settings_apply_pending_state, docs_superpowers_plans_2026_11_20_settings_apply_has_pending_changes, docs_superpowers_plans_2026_11_20_settings_apply_update_pending_markers, docs_superpowers_plans_2026_11_20_settings_apply_apply_pending_settings, docs_superpowers_plans_2026_11_20_settings_apply_dirty_markers [EXTRACTED 1.00]
- **Hotkey binding application flow** — docs_superpowers_plans_2026_11_19_hotkeys_hotkey_binding, docs_superpowers_plans_2026_11_19_hotkeys_hotkey_store, docs_superpowers_plans_2026_11_19_hotkeys_hotkey_manager, docs_superpowers_specs_2026_11_19_hotkeys_design_apply_preset_in_background, docs_superpowers_plans_2026_11_19_hotkeys_hotkey_dialog [EXTRACTED 1.00]
- **Icon operations in the Presets tab** — docs_superpowers_plans_2026_11_19_icon_buttons_btn_icons_apply, docs_superpowers_specs_2026_11_19_icon_buttons_design_btn_icons_load, docs_superpowers_plans_2026_11_19_icon_buttons_icon_layout_store, docs_superpowers_specs_2026_11_19_icon_buttons_design_icon_sidecars [EXTRACTED 1.00]

## Communities (207 total, 98 thin omitted)

### Community 0 - "List"
Cohesion: 0.11
Nodes (7): MonitorInfo, Header, OrientIndex, Summary, MonitorService, StateCheck, CfgMonitor

### Community 1 - "IntPtr"
Cohesion: 0.16
Nodes (8): WindowInfo, WindowLayoutStore, Dir, MonitorInfo, NativePoint, NativeRect, Path, WindowPlacement

### Community 2 - "steps"
Cohesion: 0.13
Nodes (14): runs-on, steps, jobs, build-and-verify, name, on, pull_request, push (+6 more)

### Community 4 - "WindowPickerDialog"
Cohesion: 0.11
Nodes (13): SelectAllCheck, WindowList, WindowPickerDialog, AllChecked, Mode, PickerRow, Monitor, Proc (+5 more)

### Community 5 - "Hotkey docs: dialog and icons"
Cohesion: 0.08
Nodes (31): FromPreset / None constants, IconCombo, IconLayoutStore.List, verify_hotkey_dialog_two_choices.ps1, BtnIconsApply_Click, DesktopOkLoad, IconLayoutStore, Icon library (IconList) (+23 more)

### Community 6 - "Window"
Cohesion: 0.09
Nodes (35): EventTypeName, HotkeyTooltip, DisplayName, enabled, Info, IsMouseOver, Preset, Result (+27 more)

### Community 7 - "[General]"
Cohesion: 0.09
Nodes (22): AlwaysOnTop, AlwaysOnTopMonitorPreview, AutoRefresh, CopySetMonitorsMode, DrawCursorPreview, HideInactiveMonitors, LoadConfigUseMonitorID, LoadConfigUseSerialNumber (+14 more)

### Community 8 - "App.StartBackgroundManagers"
Cohesion: 0.22
Nodes (6): Description, EventStore, HistoryPath, Marker, Модель (`Events.cs`), `Events.cs`

### Community 9 - "ShotViewer.IconShots"
Cohesion: 0.21
Nodes (5): CompareShot, Category, DisplayName, Name, Path

### Community 10 - "Window"
Cohesion: 0.23
Nodes (11): ApplyIconsCheck, ApplySchemeCheck, ApplyWindowsCheck, IconsList, NameBox, SchemeList, Window, WindowsList (+3 more)

### Community 11 - "ProfileBinding"
Cohesion: 0.19
Nodes (12): ProfileBinding, applyIcons, applyScheme, applyWindows, Description, icons, name, scheme (+4 more)

### Community 12 - "История изменений"
Cohesion: 0.06
Nodes (35): 0.0.10.1b — 22.11.2026, 0.0.10.2b — 22.11.2026, 0.0.10.3b — 22.11.2026, 0.0.10.4b — 22.11.2026, 0.0.10.5b — 22.11.2026, 0.0.10.6b — 22.11.2026, 0.0.10.7b — 22.11.2026, 0.0.10.8b — 22.11.2026 (+27 more)

### Community 13 - "Window"
Cohesion: 0.13
Nodes (19): BtnCancel, BtnOk, ErrorText, IconCombo, ModeCombo, PresetCombo, ProfileCombo, ProfileIconsCheck (+11 more)

### Community 15 - "Tools"
Cohesion: 0.14
Nodes (9): Tools, Dok, EventsDir, HotkeysDir, Mmt, PresetFilesDir, PresetsDir, SettingsPath (+1 more)

### Community 16 - "Tasks 4–9: шесть изолированных детекторов (параллельная фаза)"
Cohesion: 0.16
Nodes (10): IdleTrigger, LASTINPUTINFO, Task 10: Общая верификация фазы детекторов, Task 4: `EventTriggers.Schedule.cs` — расписание, Task 5: `EventTriggers.Idle.cs` — простой, Task 6: `EventTriggers.Power.cs` — питание, Task 7: `EventTriggers.Monitor.cs` — конкретный монитор, Task 8: `EventTriggers.Foreground.cs` — приложение в фокусе (+2 more)

### Community 19 - "DesktopCapture"
Cohesion: 0.10
Nodes (6): Структура, DesktopCapture, EnumMonitorProc, EnumWindowsProc, D, WaitCondition

### Community 20 - "Loc.Msg"
Cohesion: 0.13
Nodes (12): Loc, Global Constraints, [Preset Wording Cleanup] Implementation Plan, Review Focus, Task 1: Харнесы на формулировки (RED), Task 2: Правки live-текста, Task 3: Чистка мёртвых записей, Acceptance (+4 more)

### Community 21 - "Hotkey design docs"
Cohesion: 0.25
Nodes (11): AppSettings.Hotkeys, HotkeyBinding, HotkeyDialog, HotkeyManager, HotkeyStore, MOD_NOREPEAT / WM_HOTKEY dedupe, Scenarios tab (Сценарии), app.settings.json hotkeys key (+3 more)

### Community 22 - "Scheme and snap docs"
Cohesion: 0.22
Nodes (11): RenderScheme, SchemeCanvas, Scheme panning, schemePanX / schemePanY, FinishDrag, No gaps / no overlaps invariant, RectFits, SnapToggle (+3 more)

### Community 23 - "Дизайн: правки внешнего вида вкладок и диалогов"
Cohesion: 0.12
Nodes (15): Выравнивание в режиме «Отдельно», Дизайн: правки внешнего вида вкладок и диалогов, Дополнительно — вкладка «Пресеты», Дополнительно — переименование вкладки «Схема», Картинка 1 — вкладка «Профили», Картинка 2 — диалоги «Горячая клавиша» и «Событие», режим «Отдельно», Картинка 3 — диалог «Событие», режим «Профиль», Намерение и причина (+7 more)

### Community 24 - "AppSettings"
Cohesion: 0.31
Nodes (7): AppSettings, EffectiveLang, EffectiveTheme, English, Hotkeys, Lang, Theme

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
Cohesion: 0.11
Nodes (20): VoiceTriggerService, Instance, IsListening, WaveInCaps, VoiceSettings, allowRecording, deviceIndex, language (+12 more)

### Community 30 - "EventRecord"
Cohesion: 0.11
Nodes (16): EventRecord, Param, Preset, Result, Time, Type, EventFile, history (+8 more)

### Community 31 - "[Monitor0]"
Cohesion: 0.15
Nodes (12): BitsPerPixel, DisplayFlags, DisplayFrequency, DisplayOrientation, Height, MonitorID, Name, PositionX (+4 more)

### Community 33 - "Review Focus"
Cohesion: 0.15
Nodes (10): File ownership (не_crossing), Global Constraints, Review Focus, Task A — Инфраструктура, версия, установщик, тесты, документы, Task B — Локализация, мелочи UX, разбиение ShotViewer, Task C — Backup v2, Task D — Поведение приложения, Task E — Уборка мёртвого кода (+2 more)

### Community 34 - "ResourceDictionary"
Cohesion: 0.09
Nodes (25): HasItems, IsDropDownOpen, IsReadOnly, IsSubmenuOpen, ViewportSize, arrow, bd, box (+17 more)

### Community 35 - "[Setup]"
Cohesion: 0.06
Nodes (30): if CurPageID, if CurUninstallStep, english.DesktopIcon, english.ProgramFilesError, russian.DesktopIcon, russian.ProgramFilesError, [Code], [CustomMessages] (+22 more)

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
Cohesion: 0.11
Nodes (3): ImportDialog, Selected, ShotViewer

### Community 42 - "WindowLayoutStore.ReadData"
Cohesion: 0.27
Nodes (3): WindowDataDto, layouts, Проверка совместимости по мониторам

### Community 43 - "MainWindow.BuildEditorPanel"
Cohesion: 0.18
Nodes (10): EditableMonitor, Global Constraints, Review Focus, Task 1: RED-харнесс проверки связности схемы, Task 2: GREEN — реализация автоисправления, Task 3: Проверки и деплой, Автоматическое восстановление касания мониторов — план реализации, Решение (+2 more)

### Community 44 - "EventDialog"
Cohesion: 0.20
Nodes (5): PresetCombo, TypeCombo, EventDialog, Binding, Task 12: Диалог правила — типизированные редакторы и задержка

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

### Community 51 - "DesktopCapture.PhysicalMonitorRects"
Cohesion: 0.17
Nodes (8): DesktopRect, Height, Width, DisplayDevices, DisplayModes, NativeDisplay, DEVMODE, DISPLAY_DEVICE

### Community 53 - "Border"
Cohesion: 0.50
Nodes (4): bd, CardBorder, DetailsBorder, Border

### Community 54 - "EventDialog.BuildParam"
Cohesion: 0.10
Nodes (19): Global Constraints, Review Focus, Task 1: UI «Простого» и отступы редакторов, Task 2: Локализация новых подписей, Task 3: Полная верификация, Единицы простоя и отступы редакторов — Implementation Plan, Approaches, Code-behind (`EventDialog.xaml.cs`) (+11 more)

### Community 55 - "AGENTS.md — проект Desktop Schematics"
Cohesion: 0.12
Nodes (15): AGENTS.md — проект Desktop Schematics, Визуальные изменения, Жёсткие запреты, Жёсткие запреты, Код и архитектура, Память, Полезные детали, Рабочий процесс (важно) (+7 more)

### Community 56 - "Window"
Cohesion: 0.23
Nodes (9): AppPathRow, BuildRow, DeveloperLabel, LogPathRow, ProgramRow, VersionRow, Window, TextBlock (+1 more)

### Community 57 - "MainWindow.ApplyPendingSettings"
Cohesion: 0.09
Nodes (19): AutoStart, Global Constraints, Review Focus, Task 1: RED-харнесс и регистрация, Task 2: GREEN — модель, UI, guards, удаление, Task 3: проверки и деплой, Настройки скриншотов Implementation Plan, Global Constraints (+11 more)

### Community 58 - "CheckBox"
Cohesion: 0.14
Nodes (14): ApplyIconsCheck, ApplySchemeCheck, ApplyWindowsCheck, PreviewIconsCheck, PreviewSchemeCheck, PreviewWindowsCheck, SettingsAutostart, SettingsBackground (+6 more)

### Community 59 - "NameMarks.SchemeName"
Cohesion: 0.25
Nodes (9): Description, ProfileItem, DisplayName, Info, DisplayName, NameMarks, Task 2: Модель и хранилище событий, Task 1: Модель, помощник и обратная совместимость (+1 more)

### Community 60 - "WindowEntryDto"
Cohesion: 0.18
Nodes (11): WindowEntryDto, height, maximized, minimized, monitor, path, proc, title (+3 more)

### Community 61 - "ProfileStore.Load"
Cohesion: 0.11
Nodes (16): BindingProfiles, Global Constraints, Review Focus, Task 2: Диалоги — режим, профиль и чекбоксы, Task 3: Применение профиля в горячих клавишах и событиях, Task 4: Обновление устаревшего утверждения плана, версия и релиз 0.0.11b, Task 5: GUI-проверка создания карточек, Привязка профилей к горячим клавишам и событиям Implementation Plan (+8 more)

### Community 62 - "ComboBox"
Cohesion: 0.13
Nodes (14): ForegroundCombo, ForegroundModeCombo, IconCombo, ModeCombo, MonitorCombo, PowerConditionCombo, PowerModeCombo, ProcessCombo (+6 more)

### Community 63 - "ComboBox"
Cohesion: 0.40
Nodes (5): SchemePicker, SettingsLangCombo, SettingsThemeCombo, VoiceDeviceCombo, ComboBox

### Community 64 - "MainWindow"
Cohesion: 0.07
Nodes (7): MainWindow, SelectedEvent, SelectedHotkey, SelectedIcon, SelectedProfile, SelectedWindow, SelectedRunInBackground

### Community 65 - "Loc.T"
Cohesion: 0.10
Nodes (6): IconItem, DisplayName, Name, Saved, PickerCreateText, Task 2: Реализация подменю (GREEN)

### Community 66 - "Дизайн: колонка «События» (вкладка «Сценарии»)"
Cohesion: 0.20
Nodes (9): Анти-цели, Дизайн: колонка «События» (вкладка «Сценарии»), Мои решения (можно поправить), Намерение и почему, Не-цели, Ограничения, Подходы (рассмотрены), Цели (+1 more)

### Community 67 - "Review Focus"
Cohesion: 0.18
Nodes (8): Global Constraints, Review Focus, Task 13: Главное окно — редактирование, дублирование, карточка, Reload, Task 15: Интеграция, полный прогон, деплой, Task 1: Модель правила — `param`, `delay`, шесть типов, валидация, Task 2: Локализация новых типов и редакторов, Task 3: Каркас вычислителя условий и регистрация файлов в csproj, Новые триггеры событий — Implementation Plan

### Community 68 - "Подменю «Пресеты» в трее — короткий дизайн"
Cohesion: 0.25
Nodes (7): Намерение, Не делаем, Ограничения, Подменю «Пресеты» в трее — короткий дизайн, Подход, Проверка, Цели

### Community 70 - "Профили / рабочие режимы — дизайн"
Cohesion: 0.22
Nodes (8): Интерфейс, Метки имён, Подход к предпросмотру, Проверки, Профили / рабочие режимы — дизайн, Релиз, Цель, Что не входит

### Community 71 - "EventBinding"
Cohesion: 0.10
Nodes (19): EventBinding, delay, enabled, icons, param, preset, profile, profileIcons (+11 more)

### Community 72 - "ListBox"
Cohesion: 0.33
Nodes (6): EventList, HotkeyList, IconList, ProfilesList, WindowList, ListBox

### Community 76 - "BackupManifest"
Cohesion: 0.22
Nodes (9): BackupManifest, checksums, created, events, hotkeys, presets, settings, version (+1 more)

### Community 80 - "Src"
Cohesion: 0.08
Nodes (7): ReadText(), Src(), CheckCombosLeft(), CheckSpacing(), CheckVerticalGap(), Slice(), TagOf()

### Community 108 - "HotkeyDialog"
Cohesion: 0.13
Nodes (4): HotkeyDialog, KBDLLHOOKSTRUCT, LowLevelKeyboardProc, Result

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

### Community 142 - "EventManager"
Cohesion: 0.18
Nodes (4): EventManager, EventTriggers, PowerTrigger, Task 11: `EventManager` — таймер, состояния, задержка B, гейтирование

### Community 143 - "StackPanel"
Cohesion: 0.27
Nodes (6): DetailsPanel, EditorList, LogBox, ProfileCard, StackPanel, TextBox

### Community 145 - "Автоматическое восстановление касания мониторов — короткий дизайн"
Cohesion: 0.33
Nodes (5): Автоматическое восстановление касания мониторов — короткий дизайн, Намерение, Оговорки, Подход, Проверка

### Community 149 - "IconLayoutStore"
Cohesion: 0.17
Nodes (10): IconLayoutStore, Dir, Global Constraints, Independent Types (Scheme / Icons / Windows) Implementation Plan, Review Focus, Task 1: Scheme type and SchemeStore, Task 3: Icons independent of presets, Task 4: Presets tab stub, tab order, and Preset removal (+2 more)

### Community 150 - "Подменю «Значки» и «Окна» в меню трея — план реализации"
Cohesion: 0.29
Nodes (6): Global Constraints, Review Focus, Self-Review (заполняется автором плана), Task 1: RED-харнесс и регистрация в агрегаторе, Task 3: Интеграция, проверки и деплой, Подменю «Значки» и «Окна» в меню трея — план реализации

### Community 151 - "Review Focus"
Cohesion: 0.25
Nodes (7): Global Constraints, Review Focus, Task 1: RED-харнесы, Task 2: XAML «Значки» и «Окна», Task 3: Обработчики, Task 4: Релиз 0.0.12.9b, Кнопки «Создать» и контекстное меню в «Значках» / «Окнах» Implementation Plan

### Community 152 - "HotkeyBinding"
Cohesion: 0.13
Nodes (13): HotkeyBinding, combo, enabled, icons, preset, profile, profileIcons, profileMode (+5 more)

### Community 153 - "Scheme"
Cohesion: 0.11
Nodes (22): RenameDialog, Result, Scheme, SchemeLayout, SchemeStore, MonitorRef, Task 2: Switch scheme consumers from Preset to Scheme, Global Constraints (+14 more)

### Community 154 - "WindowLayout"
Cohesion: 0.25
Nodes (7): WindowLayout, WindowLayoutDto, mode, name, savedAt, windows, Решения (приняты пользователем или зафиксированы как мои)

### Community 155 - "Window"
Cohesion: 0.17
Nodes (11): Monitor, Proc, Selected, Title, bd, ModeCombo, MonitorColumn, Window (+3 more)

### Community 156 - "Review Focus"
Cohesion: 0.22
Nodes (8): Global Constraints, Review Focus, Task 1: Харнесы (RED), Task 2: Реализация отдельной кнопки, Task 3: Релиз 0.0.12.8b, Task 4: Ширина колонки 330 и высота кнопки «Создать» (дополнение пользователя), Task 5: Профили как Значки (прямые углы, плотные отступы), Профили: отдельная кнопка «Создать» Implementation Plan

### Community 157 - "Review Focus"
Cohesion: 0.29
Nodes (6): Dialog Spacing Implementation Plan, Global Constraints, Review Focus, Task 1: Харнесы (RED), Task 2: XAML и GREEN, Task 3: Релиз 0.0.12.6b

### Community 158 - "Идеи для будущего развития Desktop Schematics"
Cohesion: 0.33
Nodes (5): 1. Профили / «рабочие режимы» — рекомендуется начать с этого, 2. Безопасное применение / Undo, 3. Умное расписание, 4. Перенос настроек одним файлом, Идеи для будущего развития Desktop Schematics

### Community 159 - "Кнопки «Создать» и контекстное меню в «Значках» / «Окнах» — дизайн"
Cohesion: 0.29
Nodes (6): Кнопки «Создать» и контекстное меню в «Значках» / «Окнах» — дизайн, Намерение, Не-цели, Ограничения, Подходы, Цели

### Community 160 - "TextBox"
Cohesion: 0.24
Nodes (8): CommandBox, DelayBox, HourCombo, IdleTextBox, MinuteCombo, PowerPercentBox, WakeWordBox, TextBox

### Community 161 - "Дизайн: отдельная кнопка «Создать» во вкладке «Профили»"
Cohesion: 0.22
Nodes (8): Approaches, Дизайн: отдельная кнопка «Создать» во вкладке «Профили», Намерение, Ограничения, Проверки, Решение, Уточнение пользователя (23.11.2026, «Наоборот, сделай "Профили" как "Значки"», «Да»), Уточнение пользователя (23.11.2026, одобрено «Да»)

### Community 166 - "MainWindow.BtnWindowSaveCurrent_Click"
Cohesion: 0.17
Nodes (6): WindowItem, DisplayName, Name, Saved, Проверка, Решения

### Community 168 - "Дизайн: плотное расположение списков в диалогах"
Cohesion: 0.29
Nodes (6): Дизайн: плотное расположение списков в диалогах, Макет, Намерение, Ограничения, Подходы, Решение

### Community 169 - "AppUiSettings"
Cohesion: 0.17
Nodes (13): AppUiSettings, ForbidScreenshots, Marks, RunInBackground, ShowLog, Намерение, Не делаем, Оговорки (+5 more)

### Community 172 - "Независимые типы «Схема / Значки / Окна» и удаление пресета как типа"
Cohesion: 0.25
Nodes (7): Anti-goals (что было бы провалом), Constraints, Intent и why, Non-goals, Независимые типы «Схема / Значки / Окна» и удаление пресета как типа, Решения, принятые при написании документа, Части реализации, которые остаются на исполнителя

### Community 173 - "Дорожная карта идей — Desktop Schematics"
Cohesion: 0.10
Nodes (20): Где мы сейчас, Дорожная карта идей — Desktop Schematics, Кандидаты (обсудить перед включением в последовательность), Критерий готовности любого этапа, Принципы приоритизации, Сводная таблица, Этап 0 — Уборка формулировок и харнес локализации (релиз 0.0.12.9b), Этап 10 — Dry-run Apply (+12 more)

### Community 174 - "Review Focus"
Cohesion: 0.25
Nodes (7): Global Constraints, Review Focus, Task 1: Харнес визуальных правок (RED), Task 2: XAML-правки, Task 3: GREEN и сборка, Task 4: Релиз 0.0.12.3b, UI Design Fixes Implementation Plan

### Community 176 - "MainWindow.RefreshEvents"
Cohesion: 0.14
Nodes (13): EventCreateMarker, Global Constraints, Review Focus, Task 1: Общий стиль карточки привязки, Task 3: UI колонки «События» и диалог, Task 4: EventManager и общий путь применения, Task 5: Локализация и итоговая проверка, События и карточки сценариев: Implementation Plan (+5 more)

### Community 177 - "Дизайн: выбор раскладки окон и событие «Процесс»"
Cohesion: 0.29
Nodes (6): Дизайн: выбор раскладки окон и событие «Процесс», Намерение, Ограничения, Подходы, Цели, Что остаётся исполнителю

### Community 179 - "Спека: переименование поля привязок `preset` → `scheme`"
Cohesion: 0.15
Nodes (12): Критерий готовности, Не-цели, Обращения в коде, Ограничения и риски, Подход, Порядок и релиз (моё решение, можно изменить), Почему, Решённое в разговоре (+4 more)

### Community 181 - "Window"
Cohesion: 0.13
Nodes (24): DelayLabel, DelayPanel, EnabledCheck, ErrorText, ForegroundPanel, IdlePanel, MonitorPanel, PowerPanel (+16 more)

### Community 184 - "Дизайн: тёмная тема окна «О программе»"
Cohesion: 0.29
Nodes (6): Дизайн: тёмная тема окна «О программе», Намерение, Подходы, Релиз, Решение, Скриншоты и макет

### Community 186 - "ProfileDialog"
Cohesion: 0.21
Nodes (5): CancelButton, OkButton, ProfileDialog, Chosen, Button

### Community 188 - "Review Focus"
Cohesion: 0.22
Nodes (8): Global Constraints, Review Focus, Self-Review, Task 1: RED-харнес совместимости формата, Task 2: помощник нормализации и точки загрузки, Task 3: переименование поля и обновление ожиданий харнесов, Task 4: релиз 0.0.13b и полная проверка, Переименование поля привязок `preset` → `scheme` Implementation Plan

### Community 191 - "AboutDialog"
Cohesion: 0.20
Nodes (7): AboutDialog, About Dialog Dark Theme Implementation Plan, Global Constraints, Review Focus, Task 1: RED-харнес, Task 2: Реализация диалога, Task 3: Релиз 0.0.12.7b

### Community 192 - "ProfilePreviewCanvas"
Cohesion: 0.67
Nodes (3): ProfilePreviewCanvas, SchemeCanvas, Canvas

### Community 194 - "ProcessTrigger"
Cohesion: 0.36
Nodes (3): ProcessTrigger, Global Constraints, Окна и событие «Процесс» Implementation Plan

### Community 195 - "Голосовые команды — дизайн"
Cohesion: 0.25
Nodes (7): Голосовые команды — дизайн, Два режима голосового события, Микрофон и настройки, Ограничения и риски, Подходы и почему выбран этот, Цель и зачем, Что остаётся на этап планирования

### Community 196 - "Значки: переименовать «Загрузить» в «Применить» — дизайн"
Cohesion: 0.25
Nodes (7): Значки: переименовать «Загрузить» в «Применить» — дизайн, Намерение, Ограничения, Одобренный макет, Подходы, Решение, Что остаётся исполнителю

### Community 198 - "Передача состояния — Desktop Schematics"
Cohesion: 0.29
Nodes (6): Важные пути, Команды, Оговорки и ловушки, Передача состояния — Desktop Schematics, Правила пользователя (действуют), Текущее состояние

### Community 199 - "Review Focus"
Cohesion: 0.29
Nodes (6): Global Constraints, Review Focus, Task 3: Вкладка «Профили», диалог и применение, Task 4: DATA-политика и совместимость, Task 5: Релиз `0.0.10b`, Профили Implementation Plan

### Community 200 - "Решение"
Cohesion: 0.29
Nodes (7): UI (`EventDialog.xaml`, `EventDialog.xaml.cs`), Вычислитель условий (новый файл `EventTriggers.cs`, добавить в `csproj`), Главное окно (`MainWindow.xaml.cs`), Локализация (`Settings.cs`), Менеджер (`Events.cs`, `EventManager`), Решение, Харнессы (`Temp\opencode`)

### Community 202 - "WindowEntry"
Cohesion: 0.33
Nodes (4): WindowEntry, BtnCancel, BtnOk, Button

### Community 203 - "Global Constraints"
Cohesion: 0.33
Nodes (5): Global Constraints, Icon Load to Apply Implementation Plan, Task 1: RED-харнес, Task 2: XAML, Task 3: Релиз

### Community 204 - "AddTimeButton"
Cohesion: 0.40
Nodes (4): AddTimeButton, BtnCancel, BtnOk, Button

## Knowledge Gaps
- **197 isolated node(s):** `Run`, `ListBox`, `Label`, `Binding`, `type` (+192 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 951 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **98 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `MainWindow` connect `MainWindow` to `List`, `MainWindow.xaml.cs`, `PreviewHelper`, `Window`, `MainWindow.IconPreview_Click`, `ProfileBinding`, `Tools`, `HotkeyBinding`, `Scheme`, `App`, `RoutedEventArgs`, `MainWindow.BtnWindowSaveCurrent_Click`, `ShotViewer`, `MainWindow.BuildEditorPanel`, `MainWindow.RefreshEvents`, `MainWindow.CreateSchemeFromCurrentState`, `MainWindow.ApplyPendingSettings`, `NameMarks.SchemeName`, `HotkeyDialog.ComboText_PreviewKeyDown`, `AboutDialog`, `Loc.T`, `Review Focus`, `EventBinding`?**
  _High betweenness centrality (0.138) - this node is a cross-community bridge._
- **Are the 5 inferred relationships involving `MainWindow` (e.g. with `App.ShowMain()` and `Task 4: EventManager и общий путь применения`) actually correct?**
  _`MainWindow` has 5 INFERRED edges - model-reasoned connections that need verification._
- **What connects `Run`, `ListBox`, `Label` to the rest of the system?**
  _197 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `List` be split into smaller, more focused modules?**
  _Cohesion score 0.1147086031452359 - nodes in this community are weakly interconnected._
- **Why does `EventDialog` connect `EventDialog` to `TextBox`, `TimeList`, `List`, `MainWindow.xaml.cs`, `RoutedEventArgs`, `EventBinding`, `ShotViewer`, `AddTimeButton`, `Window`, `EventDialog.BuildParam`, `ComboBox`?**
  _High betweenness centrality (0.056) - this node is a cross-community bridge._
- **Are the 21 inferred relationships involving `EventBinding` (e.g. with `EventDialog.BtnOk_Click()` and `Task 2: Модель и хранилище событий`) actually correct?**
  _`EventBinding` has 21 INFERRED edges - model-reasoned connections that need verification._
- **Should `steps` be split into smaller, more focused modules?**
  _Cohesion score 0.13333333333333333 - nodes in this community are weakly interconnected._