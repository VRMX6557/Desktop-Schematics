# Graph Report - Desktop Schematics  (2026-11-23)

## Corpus Check
- 237 files · ~149,289 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 57 file(s) not represented in the graph (top: .exe 31, .dll 23, (none) 2)

## Summary
- 2361 nodes · 5027 edges · 205 communities (110 shown, 95 thin omitted)
- Extraction: 88% EXTRACTED · 12% INFERRED · 0% AMBIGUOUS · INFERRED: 603 edges (avg confidence: 0.92)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `97a553ef`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- SchemeLayout.Load
- IntPtr
- steps
- MainWindow.xaml.cs
- Log.Write
- Hotkey docs: dialog and icons
- Window
- [General]
- List
- ProfileDialog
- ProfileBinding
- История изменений
- EventDialog.EventDialog
- Review Focus
- Tools
- Review Focus
- Dark.xaml
- Light.xaml
- DesktopCapture
- Scheme
- Hotkey design docs
- Scheme and snap docs
- Дизайн: правки внешнего вида вкладок и диалогов
- App
- TextBlock
- BackupService
- Deferred settings docs
- Settings tab docs
- VoiceTriggerService
- EventRecord
- [Monitor0]
- ComboBox
- WindowPickerDialog
- ResourceDictionary
- [Setup]
- AppSettings
- Новые триггеры событий — дизайн
- WaveInStream
- EventTriggers.IsTrue
- ShotViewer
- run.py
- Loc.T
- MainWindow.BuildEditorPanel
- EventDialog
- MainWindow.ApplyPendingSettings
- Localizer.Apply
- Профили / рабочие режимы — дизайн
- Удаление существующих триггеров событий — короткий дизайн
- Решение
- DesktopCapture.PhysicalMonitorRects
- HotkeyBinding
- MainWindow.MainWindow
- EventDialog.BuildParam
- AGENTS.md — проект Desktop Schematics
- AboutDialog
- AppUiSettings
- CheckBox
- Review Focus
- WindowEntryDto
- ProfileStore.Load
- EventManager
- ComboBox
- ProfileCompatibility.Check
- MainWindow
- Дизайн: колонка «События» (вкладка «Сценарии»)
- Подменю «Пресеты» в трее — короткий дизайн
- Window
- EventBinding
- ListBox
- Type
- Global Constraints
- Src
- HotkeyDialog
- [DesktopOK]
- ShotViewer.IconShots
- Review Focus
- Профили: компактная кнопка «Применить»
- PreviewHelper.OpenShot
- Вертикальные разграничители колонок в диалоге «Выбор окон»
- WindowLayout
- StackPanel
- IconLayoutStore
- Review Focus
- Review Focus
- PreviewHelper
- ForegroundTrigger
- Tools.NormalizeBindingJson
- Review Focus
- Review Focus
- Идеи для будущего развития Desktop Schematics
- Кнопки «Создать» и контекстное меню в «Значках» / «Окнах» — дизайн
- TextBox
- Дизайн: отдельная кнопка «Создать» во вкладке «Профили»
- Схема: зум с привязкой к курсору
- Дизайн: плотное расположение списков в диалогах
- PickerRow
- IconItem
- Дорожная карта идей — Desktop Schematics
- Review Focus
- BackupManifest
- WindowLayoutStore.List
- Review Focus
- Спека: переименование поля привязок `preset` → `scheme`
- Передача состояния — Desktop Schematics
- Window
- MainTabs
- Дизайн: тёмная тема окна «О программе»
- Task 4: EventManager и общий путь применения
- Border
- RowDefinition
- WindowLayoutStore.ReadData
- Решение
- ProfilePreviewCanvas
- TimeList
- ProcessTrigger
- Автоматическое восстановление касания мониторов — короткий дизайн
- Значки: переименовать «Загрузить» в «Применить» — дизайн
- RenameDialog
- ProfileItem
- D
- Program.Main
- LogBox
- Global Constraints
- AddTimeButton

## God Nodes (most connected - your core abstractions)
1. `MainWindow` - 186 edges
2. `Window` - 86 edges
3. `EventBinding` - 71 edges
4. `MonitorPresets` - 49 edges
5. `Window` - 48 edges
6. `ShotViewer` - 45 edges
7. `WindowLayoutStore` - 44 edges
8. `HotkeyBinding` - 42 edges
9. `BackupService` - 42 edges
10. `App` - 39 edges

## Surprising Connections (you probably didn't know these)
- `Task 3: Каркас вычислителя условий и регистрация файлов в csproj` --references--> `EventBinding`  [INFERRED]
  docs/superpowers/plans/2026-11-20-new-event-triggers.md → Desktop Schematics/Events.cs
- `Проверки` --references--> `Scheme`  [INFERRED]
  docs/superpowers/specs/2026-11-22-profiles-design.md → Desktop Schematics/Scheme.cs
- `Не делаем` --references--> `DesktopCapture`  [INFERRED]
  docs/superpowers/specs/2026-11-21-screenshot-settings-design.md → Desktop Schematics/Services.Capture.cs
- `Task 3: Icons independent of presets` --references--> `IconLayoutStore`  [INFERRED]
  docs/superpowers/plans/2026-11-22-independent-types.md → Desktop Schematics/Services.Store.cs
- `Task 6: GUI verification (after explicit permission)` --references--> `IconLayoutStore`  [INFERRED]
  docs/superpowers/plans/2026-11-22-independent-types.md → Desktop Schematics/Services.Store.cs

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **Deferred settings apply flow** — docs_superpowers_plans_2026_11_20_settings_apply_pending_state, docs_superpowers_plans_2026_11_20_settings_apply_has_pending_changes, docs_superpowers_plans_2026_11_20_settings_apply_update_pending_markers, docs_superpowers_plans_2026_11_20_settings_apply_apply_pending_settings, docs_superpowers_plans_2026_11_20_settings_apply_dirty_markers [EXTRACTED 1.00]
- **Hotkey binding application flow** — docs_superpowers_plans_2026_11_19_hotkeys_hotkey_binding, docs_superpowers_plans_2026_11_19_hotkeys_hotkey_store, docs_superpowers_plans_2026_11_19_hotkeys_hotkey_manager, docs_superpowers_specs_2026_11_19_hotkeys_design_apply_preset_in_background, docs_superpowers_plans_2026_11_19_hotkeys_hotkey_dialog [EXTRACTED 1.00]
- **Icon operations in the Presets tab** — docs_superpowers_plans_2026_11_19_icon_buttons_btn_icons_apply, docs_superpowers_specs_2026_11_19_icon_buttons_design_btn_icons_load, docs_superpowers_plans_2026_11_19_icon_buttons_icon_layout_store, docs_superpowers_specs_2026_11_19_icon_buttons_design_icon_sidecars [EXTRACTED 1.00]

## Communities (205 total, 95 thin omitted)

### Community 0 - "SchemeLayout.Load"
Cohesion: 0.15
Nodes (14): SchemeLayout, SchemeStore, Task 2: Switch scheme consumers from Preset to Scheme, Task 1: Харнес пикера (RED), Anti-goals (что было бы провалом), Approaches, Constraints, Goals (+6 more)

### Community 1 - "IntPtr"
Cohesion: 0.14
Nodes (8): WindowLayoutStore, Dir, EnumWindowsProc, MonitorInfo, NativePoint, NativeRect, Path, WindowPlacement

### Community 2 - "steps"
Cohesion: 0.13
Nodes (14): runs-on, steps, jobs, build-and-verify, name, on, pull_request, push (+6 more)

### Community 4 - "Log.Write"
Cohesion: 0.33
Nodes (3): 0.0.7 beta — 22.11.2026, HotkeyManager, Log

### Community 5 - "Hotkey docs: dialog and icons"
Cohesion: 0.08
Nodes (31): FromPreset / None constants, IconCombo, IconLayoutStore.List, verify_hotkey_dialog_two_choices.ps1, BtnIconsApply_Click, DesktopOkLoad, IconLayoutStore, Icon library (IconList) (+23 more)

### Community 6 - "Window"
Cohesion: 0.09
Nodes (35): EventTypeName, HotkeyTooltip, DisplayName, enabled, Info, IsMouseOver, Preset, Result (+27 more)

### Community 7 - "[General]"
Cohesion: 0.09
Nodes (22): AlwaysOnTop, AlwaysOnTopMonitorPreview, AutoRefresh, CopySetMonitorsMode, DrawCursorPreview, HideInactiveMonitors, LoadConfigUseMonitorID, LoadConfigUseSerialNumber (+14 more)

### Community 9 - "List"
Cohesion: 0.12
Nodes (7): MonitorInfo, Header, OrientIndex, Summary, MonitorService, StateCheck, CfgMonitor

### Community 10 - "ProfileDialog"
Cohesion: 0.11
Nodes (16): ApplyIconsCheck, ApplySchemeCheck, ApplyWindowsCheck, CancelButton, IconsList, NameBox, OkButton, SchemeList (+8 more)

### Community 11 - "ProfileBinding"
Cohesion: 0.15
Nodes (11): ProfileBinding, applyIcons, applyScheme, applyWindows, icons, name, scheme, windows (+3 more)

### Community 12 - "История изменений"
Cohesion: 0.05
Nodes (36): 0.0.10.1b — 22.11.2026, 0.0.10.2b — 22.11.2026, 0.0.10.3b — 22.11.2026, 0.0.10.4b — 22.11.2026, 0.0.10.5b — 22.11.2026, 0.0.10.6b — 22.11.2026, 0.0.10.7b — 22.11.2026, 0.0.10.8b — 22.11.2026 (+28 more)

### Community 13 - "EventDialog.EventDialog"
Cohesion: 0.33
Nodes (6): Description, Description, DisplayName, NameMarks, Task 2: Модель и хранилище событий, Task 1: Модель, хранилище и метки имён

### Community 14 - "Review Focus"
Cohesion: 0.16
Nodes (10): Task 13: Главное окно — редактирование, дублирование, карточка, Reload, File ownership (не_crossing), Global Constraints, Review Focus, Task A — Инфраструктура, версия, установщик, тесты, документы, Task B — Локализация, мелочи UX, разбиение ShotViewer, Task C — Backup v2, Task E — Уборка мёртвого кода (+2 more)

### Community 15 - "Tools"
Cohesion: 0.14
Nodes (9): Tools, Dok, EventsDir, HotkeysDir, Mmt, PresetFilesDir, PresetsDir, SettingsPath (+1 more)

### Community 16 - "Review Focus"
Cohesion: 0.12
Nodes (15): Global Constraints, Review Focus, Task 10: Общая верификация фазы детекторов, Task 15: Интеграция, полный прогон, деплой, Task 1: Модель правила — `param`, `delay`, шесть типов, валидация, Task 2: Локализация новых типов и редакторов, Task 3: Каркас вычислителя условий и регистрация файлов в csproj, Task 4: `EventTriggers.Schedule.cs` — расписание (+7 more)

### Community 19 - "DesktopCapture"
Cohesion: 0.11
Nodes (4): Структура, DesktopCapture, EnumMonitorProc, EnumWindowsProc

### Community 20 - "Scheme"
Cohesion: 0.27
Nodes (4): Scheme, MonitorRef, Task 3: Логика пикера, Как это делается (решённые детали)

### Community 21 - "Hotkey design docs"
Cohesion: 0.25
Nodes (11): AppSettings.Hotkeys, HotkeyBinding, HotkeyDialog, HotkeyManager, HotkeyStore, MOD_NOREPEAT / WM_HOTKEY dedupe, Scenarios tab (Сценарии), app.settings.json hotkeys key (+3 more)

### Community 22 - "Scheme and snap docs"
Cohesion: 0.22
Nodes (11): RenderScheme, SchemeCanvas, Scheme panning, schemePanX / schemePanY, FinishDrag, No gaps / no overlaps invariant, RectFits, SnapToggle (+3 more)

### Community 23 - "Дизайн: правки внешнего вида вкладок и диалогов"
Cohesion: 0.12
Nodes (15): Выравнивание в режиме «Отдельно», Дизайн: правки внешнего вида вкладок и диалогов, Дополнительно — вкладка «Пресеты», Дополнительно — переименование вкладки «Схема», Картинка 1 — вкладка «Профили», Картинка 2 — диалоги «Горячая клавиша» и «Событие», режим «Отдельно», Картинка 3 — диалог «Событие», режим «Профиль», Намерение и причина (+7 more)

### Community 24 - "App"
Cohesion: 0.06
Nodes (16): Application, App, Task D — Поведение приложения, Global Constraints, Review Focus, Self-Review (заполняется автором плана), Task 1: RED-харнесс и регистрация в агрегаторе, Task 2: Реализация подменю (GREEN) (+8 more)

### Community 25 - "TextBlock"
Cohesion: 0.13
Nodes (16): Description, EventText, HotkeyText, IconDetails, IconPreviewHint, LangLabel, LogLabel, ProfilePreviewCaption (+8 more)

### Community 26 - "BackupService"
Cohesion: 0.14
Nodes (3): BackupService, RollbackItem, Этап 12 — Выборочный экспорт/импорт настроек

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
Cohesion: 0.13
Nodes (17): EventRecord, Param, Preset, Result, Time, Type, EventStoreData, history (+9 more)

### Community 31 - "[Monitor0]"
Cohesion: 0.15
Nodes (12): BitsPerPixel, DisplayFlags, DisplayFrequency, DisplayOrientation, Height, MonitorID, Name, PositionX (+4 more)

### Community 32 - "ComboBox"
Cohesion: 0.15
Nodes (13): ForegroundCombo, ForegroundModeCombo, IconCombo, MonitorCombo, PowerConditionCombo, PowerModeCombo, ProcessCombo, ProcessModeCombo (+5 more)

### Community 33 - "WindowPickerDialog"
Cohesion: 0.15
Nodes (8): SelectAllCheck, WindowList, WindowPickerDialog, AllChecked, Mode, Result, CheckBox, ListBox

### Community 34 - "ResourceDictionary"
Cohesion: 0.09
Nodes (25): HasItems, IsDropDownOpen, IsReadOnly, IsSubmenuOpen, ViewportSize, arrow, bd, box (+17 more)

### Community 35 - "[Setup]"
Cohesion: 0.06
Nodes (30): if CurPageID, if CurUninstallStep, english.DesktopIcon, english.ProgramFilesError, russian.DesktopIcon, russian.ProgramFilesError, [Code], [CustomMessages] (+22 more)

### Community 36 - "AppSettings"
Cohesion: 0.31
Nodes (7): AppSettings, EffectiveLang, EffectiveTheme, English, Hotkeys, Lang, Theme

### Community 37 - "Новые триггеры событий — дизайн"
Cohesion: 0.15
Nodes (12): Антицели, Архитектура детекции, Намерение, Не цели, Новые триггеры событий — дизайн, Ограничения, Подходы, Почему (+4 more)

### Community 38 - "WaveInStream"
Cohesion: 0.07
Nodes (13): WaveInStream, CanRead, CanSeek, CanWrite, GCHeader, Owner, Pointer, Length (+5 more)

### Community 39 - "EventTriggers.IsTrue"
Cohesion: 0.12
Nodes (9): IdleTrigger, LASTINPUTINFO, MonitorTrigger, EventTriggers, PowerTrigger, ScheduleTrigger, VoiceTrigger, Этап 17 — Порог заряда при зарядке (+1 more)

### Community 42 - "Loc.T"
Cohesion: 0.09
Nodes (11): PickerCreateText, WindowItem, DisplayName, Name, Saved, Loc, Acceptance, Почему (+3 more)

### Community 43 - "MainWindow.BuildEditorPanel"
Cohesion: 0.13
Nodes (16): EditableMonitor, Global Constraints, Review Focus, Task 1: RED-харнесс проверки связности схемы, Task 2: GREEN — реализация автоисправления, Task 3: Проверки и деплой, Автоматическое восстановление касания мониторов — план реализации, Global Constraints (+8 more)

### Community 44 - "EventDialog"
Cohesion: 0.13
Nodes (6): ModeCombo, PresetCombo, TypeCombo, WakeWordBox, EventDialog, Binding

### Community 45 - "MainWindow.ApplyPendingSettings"
Cohesion: 0.08
Nodes (16): Review Focus, Task 1: RED-харнесс и регистрация, Task 2: GREEN — модель, UI, guards, удаление, Task 3: проверки и деплой, Global Constraints, Review Focus, Task 1: RED-харнесс, Task 2: GREEN-реализация и проверки (+8 more)

### Community 46 - "Localizer.Apply"
Cohesion: 0.09
Nodes (20): EventItemTemplateSelector, CreateTemplate, EntryTemplate, HistoryTemplate, HotkeyCreateMarker, HotkeyItemTemplateSelector, CreateTemplate, EntryTemplate (+12 more)

### Community 47 - "Профили / рабочие режимы — дизайн"
Cohesion: 0.20
Nodes (9): Интерфейс, Метки имён, Подход к предпросмотру, Проверка совместимости по мониторам, Проверки, Профили / рабочие режимы — дизайн, Релиз, Цель (+1 more)

### Community 48 - "Удаление существующих триггеров событий — короткий дизайн"
Cohesion: 0.14
Nodes (13): `EventDialog.xaml.cs`, `MainWindow.xaml.cs`, `Settings.cs`, Антицели, Намерение, Не цели, Ограничения, Подходы (+5 more)

### Community 50 - "Решение"
Cohesion: 0.18
Nodes (10): 1. Граница данных, 2. Версия, 3. Свежесть бинарников, 4. Харнессы в репозитории, 5. Локализация и XAML, Намерение, Ограничения, Политика данных и релиз (+2 more)

### Community 51 - "DesktopCapture.PhysicalMonitorRects"
Cohesion: 0.17
Nodes (9): DesktopRect, Height, Width, DisplayDevices, DisplayModes, NativeDisplay, DEVMODE, DISPLAY_DEVICE (+1 more)

### Community 52 - "HotkeyBinding"
Cohesion: 0.10
Nodes (15): HotkeyBinding, combo, enabled, icons, profile, profileIcons, profileMode, profileScheme (+7 more)

### Community 53 - "MainWindow.MainWindow"
Cohesion: 0.17
Nodes (4): EventCreateMarker, AutoStart, Task 3: UI колонки «События» и диалог, UI — вкладка «Сценарии», правая колонка (`MainWindow.xaml` 466-476)

### Community 54 - "EventDialog.BuildParam"
Cohesion: 0.10
Nodes (20): Global Constraints, Review Focus, Task 1: UI «Простого» и отступы редакторов, Task 2: Локализация новых подписей, Task 3: Полная верификация, Единицы простоя и отступы редакторов — Implementation Plan, Task 12: Диалог правила — типизированные редакторы и задержка, Approaches (+12 more)

### Community 55 - "AGENTS.md — проект Desktop Schematics"
Cohesion: 0.12
Nodes (15): AGENTS.md — проект Desktop Schematics, Визуальные изменения, Жёсткие запреты, Жёсткие запреты, Код и архитектура, Память, Полезные детали, Рабочий процесс (важно) (+7 more)

### Community 56 - "AboutDialog"
Cohesion: 0.20
Nodes (7): AboutDialog, About Dialog Dark Theme Implementation Plan, Global Constraints, Review Focus, Task 1: RED-харнес, Task 2: Реализация диалога, Task 3: Релиз 0.0.12.7b

### Community 57 - "AppUiSettings"
Cohesion: 0.14
Nodes (15): AppUiSettings, ForbidScreenshots, Marks, RunInBackground, ShowLog, Global Constraints, Настройки скриншотов Implementation Plan, Намерение (+7 more)

### Community 58 - "CheckBox"
Cohesion: 0.14
Nodes (14): ApplyIconsCheck, ApplySchemeCheck, ApplyWindowsCheck, PreviewIconsCheck, PreviewSchemeCheck, PreviewWindowsCheck, SettingsAutostart, SettingsBackground (+6 more)

### Community 59 - "Review Focus"
Cohesion: 0.20
Nodes (7): Global Constraints, Review Focus, Task 2: Общий предпросмотр без дублирования, Task 3: Вкладка «Профили», диалог и применение, Task 4: DATA-политика и совместимость, Task 5: Релиз `0.0.10b`, Профили Implementation Plan

### Community 60 - "WindowEntryDto"
Cohesion: 0.18
Nodes (11): WindowEntryDto, height, maximized, minimized, monitor, path, proc, title (+3 more)

### Community 61 - "ProfileStore.Load"
Cohesion: 0.19
Nodes (11): BindingProfiles, Global Constraints, Review Focus, Task 1: Модель, помощник и обратная совместимость, Task 2: Диалоги — режим, профиль и чекбоксы, Task 3: Применение профиля в горячих клавишах и событиях, Task 4: Обновление устаревшего утверждения плана, версия и релиз 0.0.11b, Task 5: GUI-проверка создания карточек (+3 more)

### Community 62 - "EventManager"
Cohesion: 0.21
Nodes (4): EventManager, Task 11: `EventManager` — таймер, состояния, задержка B, гейтирование, Менеджер (`Events.cs`, `EventManager`), `Events.cs`

### Community 63 - "ComboBox"
Cohesion: 0.40
Nodes (5): SchemePicker, SettingsLangCombo, SettingsThemeCombo, VoiceDeviceCombo, ComboBox

### Community 64 - "ProfileCompatibility.Check"
Cohesion: 0.19
Nodes (8): CompatibilityResult, ProfileCompatibility, Валидация, Модель и данные, Привязка профилей к горячим клавишам и событиям — дизайн, Проверки, Цель, Что не входит

### Community 65 - "MainWindow"
Cohesion: 0.07
Nodes (7): MainWindow, SelectedEvent, SelectedHotkey, SelectedIcon, SelectedProfile, SelectedWindow, SelectedRunInBackground

### Community 66 - "Дизайн: колонка «События» (вкладка «Сценарии»)"
Cohesion: 0.20
Nodes (9): Анти-цели, Дизайн: колонка «События» (вкладка «Сценарии»), Мои решения (можно поправить), Намерение и почему, Не-цели, Ограничения, Подходы (рассмотрены), Цели (+1 more)

### Community 68 - "Подменю «Пресеты» в трее — короткий дизайн"
Cohesion: 0.25
Nodes (7): Намерение, Не делаем, Ограничения, Подменю «Пресеты» в трее — короткий дизайн, Подход, Проверка, Цели

### Community 70 - "Window"
Cohesion: 0.12
Nodes (14): Monitor, Proc, Selected, Title, bd, BtnCancel, BtnOk, ModeCombo (+6 more)

### Community 71 - "EventBinding"
Cohesion: 0.11
Nodes (20): EventBinding, delay, Description, enabled, icons, param, profile, profileIcons (+12 more)

### Community 72 - "ListBox"
Cohesion: 0.33
Nodes (6): EventList, HotkeyList, IconList, ProfilesList, WindowList, ListBox

### Community 76 - "Global Constraints"
Cohesion: 0.33
Nodes (5): Global Constraints, Profiles Compact Apply Implementation Plan, Task 1: RED-харнес компактной панели, Task 2: GREEN — правка XAML, Task 3: Релиз 0.0.12.11b

### Community 80 - "Src"
Cohesion: 0.07
Nodes (7): ReadText(), Src(), CheckCombosLeft(), CheckSpacing(), CheckVerticalGap(), Slice(), TagOf()

### Community 108 - "HotkeyDialog"
Cohesion: 0.05
Nodes (34): AppPathRow, BuildRow, DeveloperLabel, LogPathRow, ProgramRow, VersionRow, Window, TextBlock (+26 more)

### Community 131 - "ShotViewer.IconShots"
Cohesion: 0.26
Nodes (5): CompareShot, Category, DisplayName, Name, Path

### Community 135 - "Review Focus"
Cohesion: 0.29
Nodes (6): Global Constraints, Review Focus, Task 1: RED-харнесс разграничителей, Task 2: GREEN — XAML, Task 3: проверки, деплой, Граф, коммит, Разграничители колонок в «Выборе окон» Implementation Plan

### Community 136 - "Профили: компактная кнопка «Применить»"
Cohesion: 0.33
Nodes (5): Намерение, Не цели, Ограничения, Профили: компактная кнопка «Применить», Решение

### Community 137 - "PreviewHelper.OpenShot"
Cohesion: 0.20
Nodes (6): ImportDialog, Selected, IconPreviewImage, ProfilePreviewImage, WindowPreviewImage, Image

### Community 138 - "Вертикальные разграничители колонок в диалоге «Выбор окон»"
Cohesion: 0.33
Nodes (5): Вертикальные разграничители колонок в диалоге «Выбор окон», Намерение, Ограничения, Подходы, Решение

### Community 142 - "WindowLayout"
Cohesion: 0.22
Nodes (9): WindowEntry, WindowLayout, WindowLayoutDto, mode, name, savedAt, windows, Этап 28 — Состояние окон при сохранении раскладки (+1 more)

### Community 143 - "StackPanel"
Cohesion: 0.50
Nodes (4): DetailsPanel, EditorList, ProfileCard, StackPanel

### Community 151 - "Review Focus"
Cohesion: 0.25
Nodes (7): Global Constraints, Review Focus, Task 1: RED-харнесы, Task 2: XAML «Значки» и «Окна», Task 3: Обработчики, Task 4: Релиз 0.0.12.9b, Кнопки «Создать» и контекстное меню в «Значках» / «Окнах» Implementation Plan

### Community 152 - "Review Focus"
Cohesion: 0.29
Nodes (6): Global Constraints, [Preset Wording Cleanup] Implementation Plan, Review Focus, Task 1: Харнесы на формулировки (RED), Task 2: Правки live-текста, Task 3: Чистка мёртвых записей

### Community 153 - "PreviewHelper"
Cohesion: 0.33
Nodes (3): 0.0.10b — 22.11.2026, PreviewHelper, Этап 11 — Предпросмотр «до/после» профиля

### Community 154 - "ForegroundTrigger"
Cohesion: 0.24
Nodes (7): ForegroundTrigger, Review Focus, Task 1: Модель и валидация, Task 2: Детектор «Процесс», Task 3: Диалоги, Task 4: Применение раскладки окон, Task 5: Релиз

### Community 155 - "Tools.NormalizeBindingJson"
Cohesion: 0.18
Nodes (8): Global Constraints, Review Focus, Self-Review, Task 1: RED-харнес совместимости формата, Task 2: помощник нормализации и точки загрузки, Task 3: переименование поля и обновление ожиданий харнесов, Task 4: релиз 0.0.13b и полная проверка, Переименование поля привязок `preset` → `scheme` Implementation Plan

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
Cohesion: 0.28
Nodes (7): CommandBox, DelayBox, HourCombo, IdleTextBox, MinuteCombo, PowerPercentBox, TextBox

### Community 161 - "Дизайн: отдельная кнопка «Создать» во вкладке «Профили»"
Cohesion: 0.22
Nodes (8): Approaches, Дизайн: отдельная кнопка «Создать» во вкладке «Профили», Намерение, Ограничения, Проверки, Решение, Уточнение пользователя (23.11.2026, «Наоборот, сделай "Профили" как "Значки"», «Да»), Уточнение пользователя (23.11.2026, одобрено «Да»)

### Community 166 - "Схема: зум с привязкой к курсору"
Cohesion: 0.25
Nodes (7): Намерение, Не цели, Ограничения, Подходы, Решение построения (выбор исполнителя), Схема: зум с привязкой к курсору, Цели

### Community 168 - "Дизайн: плотное расположение списков в диалогах"
Cohesion: 0.29
Nodes (6): Дизайн: плотное расположение списков в диалогах, Макет, Намерение, Ограничения, Подходы, Решение

### Community 169 - "PickerRow"
Cohesion: 0.29
Nodes (6): WindowInfo, PickerRow, Monitor, Proc, Selected, Title

### Community 172 - "IconItem"
Cohesion: 0.50
Nodes (4): IconItem, DisplayName, Name, Saved

### Community 173 - "Дорожная карта идей — Desktop Schematics"
Cohesion: 0.06
Nodes (30): Где мы сейчас, Дорожная карта идей — Desktop Schematics, Кандидаты (обсудить перед включением в последовательности), Критерий готовности любого этапа, По порядку, По приоритету (без готовых), Принципы приоритизации, Сводные списки (+22 more)

### Community 174 - "Review Focus"
Cohesion: 0.25
Nodes (7): Global Constraints, Review Focus, Task 1: Харнес визуальных правок (RED), Task 2: XAML-правки, Task 3: GREEN и сборка, Task 4: Релиз 0.0.12.3b, UI Design Fixes Implementation Plan

### Community 176 - "BackupManifest"
Cohesion: 0.22
Nodes (9): BackupManifest, checksums, created, events, hotkeys, presets, settings, version (+1 more)

### Community 177 - "WindowLayoutStore.List"
Cohesion: 0.10
Nodes (19): Локализация, Монтаж в коде, Намерение, Не делаем, Ограничения / оговорки, Подменю «Значки», Подменю «Значки» и «Окна» в меню трея — короткий дизайн, Подменю «Окна» (+11 more)

### Community 178 - "Review Focus"
Cohesion: 0.22
Nodes (8): Global Constraints, Independent Types (Scheme / Icons / Windows) Implementation Plan, Review Focus, Task 1: Scheme type and SchemeStore, Task 3: Icons independent of presets, Task 4: Presets tab stub, tab order, and Preset removal, Task 5: Compatibility, harnesses, release 0.0.12b, Task 6: GUI verification (after explicit permission)

### Community 179 - "Спека: переименование поля привязок `preset` → `scheme`"
Cohesion: 0.12
Nodes (15): EventFile, history, rules, Критерий готовности, Не-цели, Обращения в коде, Ограничения и риски, Подход (+7 more)

### Community 180 - "Передача состояния — Desktop Schematics"
Cohesion: 0.29
Nodes (6): Важные пути, Команды, Оговорки и ловушки, Передача состояния — Desktop Schematics, Правила пользователя (действуют), Текущее состояние

### Community 181 - "Window"
Cohesion: 0.12
Nodes (25): DelayLabel, DelayPanel, EnabledCheck, ErrorText, ForegroundPanel, IdlePanel, MonitorPanel, PowerPanel (+17 more)

### Community 184 - "Дизайн: тёмная тема окна «О программе»"
Cohesion: 0.29
Nodes (6): Дизайн: тёмная тема окна «О программе», Намерение, Подходы, Релиз, Решение, Скриншоты и макет

### Community 186 - "Task 4: EventManager и общий путь применения"
Cohesion: 0.29
Nodes (6): Global Constraints, Review Focus, Task 1: Общий стиль карточки привязки, Task 4: EventManager и общий путь применения, Task 5: Локализация и итоговая проверка, События и карточки сценариев: Implementation Plan

### Community 188 - "Border"
Cohesion: 0.50
Nodes (4): bd, CardBorder, DetailsBorder, Border

### Community 189 - "RowDefinition"
Cohesion: 0.67
Nodes (3): LogRow, PreviewRow, RowDefinition

### Community 191 - "Решение"
Cohesion: 0.33
Nodes (6): UI (`EventDialog.xaml`, `EventDialog.xaml.cs`), Вычислитель условий (новый файл `EventTriggers.cs`, добавить в `csproj`), Главное окно (`MainWindow.xaml.cs`), Локализация (`Settings.cs`), Решение, Харнессы (`Temp\opencode`)

### Community 192 - "ProfilePreviewCanvas"
Cohesion: 0.67
Nodes (3): ProfilePreviewCanvas, SchemeCanvas, Canvas

### Community 194 - "ProcessTrigger"
Cohesion: 0.36
Nodes (3): ProcessTrigger, Global Constraints, Окна и событие «Процесс» Implementation Plan

### Community 195 - "Автоматическое восстановление касания мониторов — короткий дизайн"
Cohesion: 0.33
Nodes (5): Автоматическое восстановление касания мониторов — короткий дизайн, Намерение, Оговорки, Подход, Проверка

### Community 196 - "Значки: переименовать «Загрузить» в «Применить» — дизайн"
Cohesion: 0.25
Nodes (7): Значки: переименовать «Загрузить» в «Применить» — дизайн, Намерение, Ограничения, Одобренный макет, Подходы, Решение, Что остаётся исполнителю

### Community 197 - "RenameDialog"
Cohesion: 0.13
Nodes (13): RenameDialog, Result, Global Constraints, Review Focus, Scheme Picker Implementation Plan, Task 2: XAML, локализация и переименование кнопки, Task 4: Релиз 0.0.12b.1, Дизайн: пикер схем на вкладке «Схема» (+5 more)

### Community 198 - "ProfileItem"
Cohesion: 0.67
Nodes (3): ProfileItem, DisplayName, Info

### Community 203 - "Global Constraints"
Cohesion: 0.33
Nodes (5): Global Constraints, Icon Load to Apply Implementation Plan, Task 1: RED-харнес, Task 2: XAML, Task 3: Релиз

### Community 204 - "AddTimeButton"
Cohesion: 0.40
Nodes (4): AddTimeButton, BtnCancel, BtnOk, Button

## Knowledge Gaps
- **197 isolated node(s):** `Run`, `ListBox`, `Label`, `Binding`, `type` (+192 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 990 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **95 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `MainWindow` connect `MainWindow` to `MainWindow.xaml.cs`, `Window`, `RoutedEventArgs`, `List`, `PreviewHelper.OpenShot`, `ProfileBinding`, `Tools`, `Scheme`, `IconLayoutStore`, `MainWindow.EditHotkey`, `App`, `PreviewHelper`, `ShotViewer`, `Loc.T`, `MainWindow.BuildEditorPanel`, `EventDialog`, `MainWindow.ApplyPendingSettings`, `IconItem`, `HotkeyBinding`, `MainWindow.MainWindow`, `AboutDialog`, `Task 4: EventManager и общий путь применения`, `RenameDialog`, `ProfileItem`, `EventBinding`, `HotkeyDialog`?**
  _High betweenness centrality (0.141) - this node is a cross-community bridge._
- **Are the 5 inferred relationships involving `MainWindow` (e.g. with `App.ShowMain()` and `Task 4: EventManager и общий путь применения`) actually correct?**
  _`MainWindow` has 5 INFERRED edges - model-reasoned connections that need verification._
- **What connects `Run`, `ListBox`, `Label` to the rest of the system?**
  _197 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `IntPtr` be split into smaller, more focused modules?**
  _Cohesion score 0.13513513513513514 - nodes in this community are weakly interconnected._
- **Why does `EventDialog` connect `EventDialog` to `TextBox`, `ComboBox`, `TimeList`, `MainWindow.xaml.cs`, `MainWindow`, `EventBinding`, `List`, `Loc.T`, `PreviewHelper.OpenShot`, `AddTimeButton`, `EventDialog.EventDialog`, `Window`, `EventDialog.BuildParam`?**
  _High betweenness centrality (0.053) - this node is a cross-community bridge._
- **Are the 21 inferred relationships involving `EventBinding` (e.g. with `EventDialog.BtnOk_Click()` and `Task 2: Модель и хранилище событий`) actually correct?**
  _`EventBinding` has 21 INFERRED edges - model-reasoned connections that need verification._
- **Should `steps` be split into smaller, more focused modules?**
  _Cohesion score 0.13333333333333333 - nodes in this community are weakly interconnected._