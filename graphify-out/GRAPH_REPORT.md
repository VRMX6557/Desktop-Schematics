# Graph Report - Desktop Schematics  (2026-11-25)

## Corpus Check
- 275 files · ~189,003 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 90 file(s) not represented in the graph (top: .exe 30, .dll 27, .conf 8)
- WARNING: 90 of 421 files seen (21%) have no supported extractor and are missing from this graph entirely. It may look complete while representing only part of the codebase.

## Summary
- 2810 nodes · 5801 edges · 250 communities (140 shown, 110 thin omitted)
- Extraction: 87% EXTRACTED · 13% INFERRED · 0% AMBIGUOUS · INFERRED: 749 edges (avg confidence: 0.92)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `ea7974ee`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- MainWindow.RefreshEvents
- IntPtr
- steps
- MainWindow.xaml.cs
- Window
- Hotkey docs: dialog and icons
- Window
- [General]
- About Dialog Dark Theme Implementation Plan
- List
- Window
- DllImport
- История изменений
- NameMarks.SchemeName
- Scheme
- Tools
- Tasks 4–9: шесть изолированных детекторов (параллельная фаза)
- Dark.xaml
- Light.xaml
- DesktopCapture
- Независимые типы «Схема / Значки / Окна» и удаление пресета как типа
- Hotkey design docs
- Scheme and snap docs
- Дизайн: правки внешнего вида вкладок и диалогов
- App
- TextBlock
- BackupService
- Deferred settings docs
- Settings tab docs
- VoiceTriggerService
- WindowLayoutStore.ReadData
- [Monitor0]
- Window
- VoiceSettings
- ResourceDictionary
- [Setup]
- AppSettings
- VoiceSettings
- WaveInStream.WaveInStream
- Window
- Голосовые команды — дизайн
- run.py
- Program.Main
- MainWindow.SetStatus
- Window
- Чекбокс «Запретить создание скриншотов» и кнопка «Удалить скриншоты» — короткий дизайн
- Дизайн: карточки в колонке «Горячие клавиши»
- WindowPickerDialog
- Удаление существующих триггеров событий — короткий дизайн
- Решение
- ImportDialog
- BackupManifest
- Дизайн: исправление голосовых команд (этап 49)
- EventDialog.BuildParam
- AGENTS.md — проект Desktop Schematics
- MainWindow.Warn
- Review Focus
- CheckBox
- [Monitor0]
- WindowEntryDto
- ProfileStore.Load
- [Monitor0]
- ComboBox
- EventDialog
- EventBinding
- Подменю «Пресеты» в трее — короткий дизайн
- MainWindow
- EventRecord
- ListBox
- VoskRecognizer
- Global Constraints
- Src
- HotkeyDialog
- [DesktopOK]
- EndpointerMode
- Review Focus
- Профили: компактная кнопка «Применить»
- MainWindow.IconPreview_Click
- Вертикальные разграничители колонок в диалоге «Выбор окон»
- SchemeStore.LoadAll
- StackPanel
- HotkeyBinding
- IconLayoutStore
- Type
- Review Focus
- Review Focus
- Review Focus
- Window
- Передача состояния — Desktop Schematics
- Review Focus
- Review Focus
- Идеи для будущего развития Desktop Schematics
- Кнопки «Создать» и контекстное меню в «Значках» / «Окнах» — дизайн
- TextBox
- Дизайн: отдельная кнопка «Создать» во вкладке «Профили»
- WindowLayoutStore.List
- Дизайн: плотное расположение списков в диалогах
- Verify-Lib.ps1
- EventManager
- Дорожная карта идей — Desktop Schematics
- Review Focus
- VoiceTriggerService.CapturePhrase
- Профили / рабочие режимы — дизайн
- Сводные списки
- Дизайн: отображение поворота монитора на схеме
- CompareShot
- ProfileBinding
- MainTabs
- Дизайн: тёмная тема окна «О программе»
- ProfileCompatibility.Check
- RowDefinition
- Подменю «Значки» и «Окна» в меню трея — план реализации
- Review Focus
- HotkeyBinding
- Дизайн: кнопки голосового ввода в диалоге события (этап 50)
- Tools.NormalizeBindingJson
- WindowLayout
- Автоматическое восстановление касания мониторов — короткий дизайн
- Значки: переименовать «Загрузить» в «Применить» — дизайн
- Дизайн: колонка «События» (вкладка «Сценарии»)
- Дизайн: русский голосовой ввод через Vosk (этап 51)
- ShotViewer
- Новые триггеры событий — дизайн
- Global Constraints
- Схема: зум с привязкой к курсору
- Публикация Desktop Schematics: приватная разработка и выборочные публичные версии
- AppUiSettings
- Публикация Desktop Schematics — инструкция для будущих агентов
- LogBox
- Desktop Schematics
- Спека: переименование поля привязок `preset` → `scheme`
- Профили: предпросмотр схемы по ширине мониторов
- EventDialog
- Review Focus
- Review Focus
- HotkeyDialog.ComboText_PreviewKeyDown
- MainWindow.ApplyPendingSettings
- ProfileDialog
- WindowList
- Review Focus
- Review Focus
- verify_ui_design_fixes.ps1
- EventDialog.EventDialog
- Review Focus
- ProfilePreviewCanvas
- Model
- Дизайн: пикер схем на вкладке «Схема»
- TimeList
- Спека: уборка формулировок «Пресет» в интерфейсе
- ProfilePreviewScroll
- HotkeyManager
- ProcessTrigger
- Task 3: UI колонки «События» и диалог
- Привязка профилей к горячим клавишам и событиям — дизайн
- PickerRow
- Дизайн: выбор раскладки окон и событие «Процесс»
- Log.Write
- CheckBox
- WindowPickerDialog.BtnOk_Click
- AutoStart.Set
- Кнопки голосового ввода в диалоге события — план реализации
- DelayLabel

## God Nodes (most connected - your core abstractions)
1. `MainWindow` - 194 edges
2. `Дорожная карта идей — Desktop Schematics` - 98 edges
3. `Window` - 88 edges
4. `EventBinding` - 80 edges
5. `Window` - 50 edges
6. `MonitorPresets` - 49 edges
7. `VoiceTriggerService` - 47 edges
8. `WindowLayoutStore` - 47 edges
9. `ShotViewer` - 47 edges
10. `BackupService` - 44 edges

## Surprising Connections (you probably didn't know these)
- `Task 3: Каркас вычислителя условий и регистрация файлов в csproj` --references--> `EventBinding`  [INFERRED]
  docs/superpowers/plans/2026-11-20-new-event-triggers.md → Desktop Schematics/Events.cs
- `Global Constraints` --references--> `EventBinding`  [INFERRED]
  docs/superpowers/plans/2026-11-24-voice-mic-buttons.md → Desktop Schematics/Events.cs
- `Task 14: История — поле `Param` в записи и дедупликация` --references--> `EventRecord`  [INFERRED]
  docs/superpowers/plans/2026-11-20-new-event-triggers.md → Desktop Schematics/Events.cs
- `Проверки` --references--> `MainWindow`  [INFERRED]
  docs/superpowers/specs/2026-11-25-tray-profiles-design.md → Desktop Schematics/MainWindow.Backup.cs
- `Что не входит` --references--> `ProfileCompatibility`  [INFERRED]
  docs/superpowers/specs/2026-11-22-binding-profiles-design.md → Desktop Schematics/Profiles.Compatibility.cs

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **Deferred settings apply flow** — docs_superpowers_plans_2026_11_20_settings_apply_pending_state, docs_superpowers_plans_2026_11_20_settings_apply_has_pending_changes, docs_superpowers_plans_2026_11_20_settings_apply_update_pending_markers, docs_superpowers_plans_2026_11_20_settings_apply_apply_pending_settings, docs_superpowers_plans_2026_11_20_settings_apply_dirty_markers [EXTRACTED 1.00]
- **Hotkey binding application flow** — docs_superpowers_plans_2026_11_19_hotkeys_hotkey_binding, docs_superpowers_plans_2026_11_19_hotkeys_hotkey_store, docs_superpowers_plans_2026_11_19_hotkeys_hotkey_manager, docs_superpowers_specs_2026_11_19_hotkeys_design_apply_preset_in_background, docs_superpowers_plans_2026_11_19_hotkeys_hotkey_dialog [EXTRACTED 1.00]
- **Icon operations in the Presets tab** — docs_superpowers_plans_2026_11_19_icon_buttons_btn_icons_apply, docs_superpowers_specs_2026_11_19_icon_buttons_design_btn_icons_load, docs_superpowers_plans_2026_11_19_icon_buttons_icon_layout_store, docs_superpowers_specs_2026_11_19_icon_buttons_design_icon_sidecars [EXTRACTED 1.00]

## Communities (250 total, 110 thin omitted)

### Community 0 - "MainWindow.RefreshEvents"
Cohesion: 0.18
Nodes (3): EventCreateMarker, Task 3: UI колонки «События» и диалог, UI — вкладка «Сценарии», правая колонка (`MainWindow.xaml` 466-476)

### Community 1 - "IntPtr"
Cohesion: 0.11
Nodes (10): WindowInfo, WindowLayoutStore, Dir, EnumWindowsProc, MonitorInfo, NativePoint, NativeRect, Path (+2 more)

### Community 2 - "steps"
Cohesion: 0.13
Nodes (14): runs-on, steps, jobs, build-and-verify, name, on, pull_request, push (+6 more)

### Community 3 - "MainWindow.xaml.cs"
Cohesion: 0.11
Nodes (3): MonitorPresets, D, WaitCondition

### Community 4 - "Window"
Cohesion: 0.23
Nodes (9): AppPathRow, BuildRow, DeveloperLabel, LogPathRow, ProgramRow, VersionRow, Window, TextBlock (+1 more)

### Community 5 - "Hotkey docs: dialog and icons"
Cohesion: 0.08
Nodes (31): FromPreset / None constants, IconCombo, IconLayoutStore.List, verify_hotkey_dialog_two_choices.ps1, BtnIconsApply_Click, DesktopOkLoad, IconLayoutStore, Icon library (IconList) (+23 more)

### Community 6 - "Window"
Cohesion: 0.09
Nodes (35): EventTypeName, HotkeyTooltip, DisplayName, enabled, Info, IsMouseOver, Preset, Result (+27 more)

### Community 7 - "[General]"
Cohesion: 0.09
Nodes (22): AlwaysOnTop, AlwaysOnTopMonitorPreview, AutoRefresh, CopySetMonitorsMode, DrawCursorPreview, HideInactiveMonitors, LoadConfigUseMonitorID, LoadConfigUseSerialNumber (+14 more)

### Community 8 - "About Dialog Dark Theme Implementation Plan"
Cohesion: 0.33
Nodes (5): About Dialog Dark Theme Implementation Plan, Global Constraints, Review Focus, Task 1: RED-харнес, Task 3: Релиз 0.0.12.7b

### Community 9 - "List"
Cohesion: 0.11
Nodes (7): MonitorInfo, Header, OrientIndex, Summary, MonitorService, StateCheck, CfgMonitor

### Community 10 - "Window"
Cohesion: 0.17
Nodes (14): ApplyIconsCheck, ApplySchemeCheck, ApplyWindowsCheck, CancelButton, IconsList, NameBox, OkButton, SchemeList (+6 more)

### Community 12 - "История изменений"
Cohesion: 0.05
Nodes (42): 0.0.10.1b — 22.11.2026, 0.0.10.2b — 22.11.2026, 0.0.10.3b — 22.11.2026, 0.0.10.4b — 22.11.2026, 0.0.10.5b — 22.11.2026, 0.0.10.6b — 22.11.2026, 0.0.10.7b — 22.11.2026, 0.0.10.8b — 22.11.2026 (+34 more)

### Community 13 - "NameMarks.SchemeName"
Cohesion: 0.11
Nodes (17): IconItem, DisplayName, Name, Saved, WindowItem, DisplayName, Name, Saved (+9 more)

### Community 14 - "Scheme"
Cohesion: 0.12
Nodes (22): Scheme, SchemeLayout, SchemeStore, MonitorRef, Global Constraints, Independent Types (Scheme / Icons / Windows) Implementation Plan, Review Focus, Task 1: Scheme type and SchemeStore (+14 more)

### Community 15 - "Tools"
Cohesion: 0.16
Nodes (9): Tools, Dok, EventsDir, HotkeysDir, Mmt, PresetFilesDir, PresetsDir, SettingsPath (+1 more)

### Community 16 - "Tasks 4–9: шесть изолированных детекторов (параллельная фаза)"
Cohesion: 0.16
Nodes (10): IdleTrigger, LASTINPUTINFO, Task 10: Общая верификация фазы детекторов, Task 4: `EventTriggers.Schedule.cs` — расписание, Task 5: `EventTriggers.Idle.cs` — простой, Task 6: `EventTriggers.Power.cs` — питание, Task 7: `EventTriggers.Monitor.cs` — конкретный монитор, Task 8: `EventTriggers.Foreground.cs` — приложение в фокусе (+2 more)

### Community 19 - "DesktopCapture"
Cohesion: 0.08
Nodes (12): Структура, DesktopCapture, DesktopRect, Height, Width, EnumMonitorProc, EnumWindowsProc, DisplayModes (+4 more)

### Community 20 - "Независимые типы «Схема / Значки / Окна» и удаление пресета как типа"
Cohesion: 0.29
Nodes (6): Anti-goals (что было бы провалом), Constraints, Intent и why, Non-goals, Независимые типы «Схема / Значки / Окна» и удаление пресета как типа, Решения, принятые при написании документа

### Community 21 - "Hotkey design docs"
Cohesion: 0.25
Nodes (11): AppSettings.Hotkeys, HotkeyBinding, HotkeyDialog, HotkeyManager, HotkeyStore, MOD_NOREPEAT / WM_HOTKEY dedupe, Scenarios tab (Сценарии), app.settings.json hotkeys key (+3 more)

### Community 22 - "Scheme and snap docs"
Cohesion: 0.22
Nodes (11): RenderScheme, SchemeCanvas, Scheme panning, schemePanX / schemePanY, FinishDrag, No gaps / no overlaps invariant, RectFits, SnapToggle (+3 more)

### Community 23 - "Дизайн: правки внешнего вида вкладок и диалогов"
Cohesion: 0.12
Nodes (15): Выравнивание в режиме «Отдельно», Дизайн: правки внешнего вида вкладок и диалогов, Дополнительно — вкладка «Пресеты», Дополнительно — переименование вкладки «Схема», Картинка 1 — вкладка «Профили», Картинка 2 — диалоги «Горячая клавиша» и «Событие», режим «Отдельно», Картинка 3 — диалог «Событие», режим «Профиль», Намерение и причина (+7 more)

### Community 25 - "TextBlock"
Cohesion: 0.14
Nodes (15): Description, EventText, HotkeyText, IconDetails, IconPreviewHint, LangLabel, LogLabel, ProfilePreviewCaption (+7 more)

### Community 27 - "Deferred settings docs"
Cohesion: 0.31
Nodes (9): ApplyPendingSettings, BtnSettingsApply, Dirty markers (Accent), HasPendingChanges, Pending settings state, RebuildUiPublic, SettingsThemeCombo / SettingsLangCombo, UpdatePendingMarkers (+1 more)

### Community 28 - "Settings tab docs"
Cohesion: 0.32
Nodes (8): AppUiSettings, Loc.En localization, NameMarks / Marks, RebuildUi tab restoration, ShowLog, app.ui.settings.json, NameMarks, Settings tab (fifth tab)

### Community 29 - "VoiceTriggerService"
Cohesion: 0.15
Nodes (8): VoiceTriggerService, Instance, IsDictating, IsListening, Task 4: Жизненный цикл и интеграция, Task 3: Конечный автомат wake-окна, грамматика по состоянию и харнес, Этап 49 — Починить голосовые команды (выполнено), 2. Грамматика

### Community 30 - "WindowLayoutStore.ReadData"
Cohesion: 0.24
Nodes (3): WindowDataDto, layouts, Проверка совместимости по мониторам

### Community 31 - "[Monitor0]"
Cohesion: 0.15
Nodes (12): BitsPerPixel, DisplayFlags, DisplayFrequency, DisplayOrientation, Height, MonitorID, Name, PositionX (+4 more)

### Community 32 - "Window"
Cohesion: 0.09
Nodes (34): DelayPanel, ErrorText, ForegroundCombo, ForegroundModeCombo, ForegroundPanel, IconCombo, IdlePanel, ModeCombo (+26 more)

### Community 33 - "VoiceSettings"
Cohesion: 0.23
Nodes (7): WaveInCaps, Global Constraints, Review Focus, Self-review, Task 2: Служба распознавания и подключение к EventManager, Task 5: DATA-политика, бэкап, харнесы и релиз 0.0.9b, Голосовые команды Implementation Plan

### Community 34 - "ResourceDictionary"
Cohesion: 0.09
Nodes (25): HasItems, IsDropDownOpen, IsReadOnly, IsSubmenuOpen, ViewportSize, arrow, bd, box (+17 more)

### Community 35 - "[Setup]"
Cohesion: 0.06
Nodes (30): if CurPageID, if CurUninstallStep, english.DesktopIcon, english.ProgramFilesError, russian.DesktopIcon, russian.ProgramFilesError, [Code], [CustomMessages] (+22 more)

### Community 36 - "AppSettings"
Cohesion: 0.31
Nodes (7): AppSettings, EffectiveLang, EffectiveTheme, English, Hotkeys, Lang, Theme

### Community 37 - "VoiceSettings"
Cohesion: 0.27
Nodes (9): VoiceSettings, allowRecording, deviceIndex, language, timeoutMs, VoiceStore, Task 1: Модель, данные и тип события, Task 3: UI — тип события и настройки микрофона (+1 more)

### Community 38 - "WaveInStream.WaveInStream"
Cohesion: 0.07
Nodes (15): WaveInStream, CanRead, CanSeek, CanWrite, GCHeader, Owner, Pointer, Length (+7 more)

### Community 39 - "Window"
Cohesion: 0.13
Nodes (19): BtnCancel, BtnOk, ErrorText, IconCombo, ModeCombo, PresetCombo, ProfileCombo, ProfileIconsCheck (+11 more)

### Community 40 - "Голосовые команды — дизайн"
Cohesion: 0.25
Nodes (7): Голосовые команды — дизайн, Два режима голосового события, Микрофон и настройки, Ограничения и риски, Подходы и почему выбран этот, Цель и зачем, Что остаётся на этап планирования

### Community 42 - "Program.Main"
Cohesion: 0.17
Nodes (7): Global Constraints, Review Focus, Self-review (выполняется автором плана), Task 1: Чистые функции подбора фраз в `Services.Voice.cs`, Task 2: `EventManager.FindVoiceRules` и вызов всех совпадающих правил, Исправление голосовых команд (этап 49) — план реализации, Program

### Community 43 - "MainWindow.SetStatus"
Cohesion: 0.09
Nodes (19): 0.0.14.1b — 24.11.2026, EditableMonitor, Global Constraints, Review Focus, Task 1: RED-харнесс проверки связности схемы, Task 2: GREEN — реализация автоисправления, Task 3: Проверки и деплой, Автоматическое восстановление касания мониторов — план реализации (+11 more)

### Community 44 - "Window"
Cohesion: 0.17
Nodes (11): Monitor, Proc, Selected, Title, bd, ModeCombo, MonitorColumn, Window (+3 more)

### Community 45 - "Чекбокс «Запретить создание скриншотов» и кнопка «Удалить скриншоты» — короткий дизайн"
Cohesion: 0.22
Nodes (8): Намерение, Не делаем, Оговорки, Подходы, Проверка, Цели, Чекбокс «Запретить создание скриншотов» и кнопка «Удалить скриншоты» — короткий дизайн, Что решил пользователь

### Community 46 - "Дизайн: карточки в колонке «Горячие клавиши»"
Cohesion: 0.09
Nodes (20): EventItemTemplateSelector, CreateTemplate, EntryTemplate, HistoryTemplate, HotkeyCreateMarker, HotkeyItemTemplateSelector, CreateTemplate, EntryTemplate (+12 more)

### Community 47 - "WindowPickerDialog"
Cohesion: 0.21
Nodes (6): SelectAllCheck, WindowPickerDialog, AllChecked, Mode, Result, CheckBox

### Community 48 - "Удаление существующих триггеров событий — короткий дизайн"
Cohesion: 0.14
Nodes (13): `EventDialog.xaml.cs`, `MainWindow.xaml.cs`, `Settings.cs`, Антицели, Намерение, Не цели, Ограничения, Подходы (+5 more)

### Community 50 - "Решение"
Cohesion: 0.18
Nodes (10): 1. Граница данных, 2. Версия, 3. Свежесть бинарников, 4. Харнессы в репозитории, 5. Локализация и XAML, Намерение, Ограничения, Политика данных и релиз (+2 more)

### Community 51 - "ImportDialog"
Cohesion: 0.33
Nodes (3): ImportDialog, Selected, DisplayDevices

### Community 52 - "BackupManifest"
Cohesion: 0.22
Nodes (9): BackupManifest, checksums, created, events, hotkeys, presets, settings, version (+1 more)

### Community 53 - "Дизайн: исправление голосовых команд (этап 49)"
Cohesion: 0.18
Nodes (10): 1. Чистые функции (без диска и без UI), 3. Конечный автомат wake-окна, 4. Вызов правил, Дизайн: исправление голосовых команд (этап 49), Причины в текущем коде, Проблема, Решение (подход А), Риски и проверки при приёмке (+2 more)

### Community 54 - "EventDialog.BuildParam"
Cohesion: 0.10
Nodes (20): Global Constraints, Review Focus, Task 1: UI «Простого» и отступы редакторов, Task 2: Локализация новых подписей, Task 3: Полная верификация, Единицы простоя и отступы редакторов — Implementation Plan, Task 12: Диалог правила — типизированные редакторы и задержка, Approaches (+12 more)

### Community 55 - "AGENTS.md — проект Desktop Schematics"
Cohesion: 0.12
Nodes (16): AGENTS.md — проект Desktop Schematics, Визуальные изменения, Жёсткие запреты, Жёсткие запреты, Код и архитектура, Память, Полезные детали, Публикация (+8 more)

### Community 57 - "Review Focus"
Cohesion: 0.29
Nodes (6): Global Constraints, Review Focus, Task 1: RED-проверки подменю «Профили», Task 2: GREEN — локализация, подменю и помощник, Task 3: Релиз 0.0.14.9b (CLOSED), Профили в меню трея Implementation Plan

### Community 58 - "CheckBox"
Cohesion: 0.14
Nodes (14): ApplyIconsCheck, ApplySchemeCheck, ApplyWindowsCheck, PreviewIconsCheck, PreviewSchemeCheck, PreviewWindowsCheck, SettingsAutostart, SettingsBackground (+6 more)

### Community 59 - "[Monitor0]"
Cohesion: 0.05
Nodes (36): BitsPerPixel, DisplayFlags, DisplayFrequency, DisplayOrientation, Height, MonitorID, Name, PositionX (+28 more)

### Community 60 - "WindowEntryDto"
Cohesion: 0.18
Nodes (11): WindowEntryDto, height, maximized, minimized, monitor, path, proc, title (+3 more)

### Community 61 - "ProfileStore.Load"
Cohesion: 0.18
Nodes (11): BindingProfiles, Global Constraints, Review Focus, Task 1: Модель, помощник и обратная совместимость, Task 2: Диалоги — режим, профиль и чекбоксы, Task 3: Применение профиля в горячих клавишах и событиях, Task 4: Обновление устаревшего утверждения плана, версия и релиз 0.0.11b, Task 5: GUI-проверка создания карточек (+3 more)

### Community 62 - "[Monitor0]"
Cohesion: 0.05
Nodes (36): BitsPerPixel, DisplayFlags, DisplayFrequency, DisplayOrientation, Height, MonitorID, Name, PositionX (+28 more)

### Community 63 - "ComboBox"
Cohesion: 0.40
Nodes (5): SchemePicker, SettingsLangCombo, SettingsThemeCombo, VoiceDeviceCombo, ComboBox

### Community 64 - "EventDialog"
Cohesion: 0.14
Nodes (8): AddTimeButton, BtnCancel, BtnOk, CommandMicButton, WakeWordMicButton, Button, Review Focus, Task 2: Кнопки микрофона в `EventDialog`

### Community 66 - "EventBinding"
Cohesion: 0.08
Nodes (23): EventBinding, delay, enabled, icons, param, profile, profileIcons, profileMode (+15 more)

### Community 68 - "Подменю «Пресеты» в трее — короткий дизайн"
Cohesion: 0.25
Nodes (7): Намерение, Не делаем, Ограничения, Подменю «Пресеты» в трее — короткий дизайн, Подход, Проверка, Цели

### Community 70 - "MainWindow"
Cohesion: 0.06
Nodes (9): MainWindow, SelectedEvent, SelectedHotkey, SelectedIcon, SelectedProfile, SelectedWindow, PickerCreateText, SelectedRunInBackground (+1 more)

### Community 71 - "EventRecord"
Cohesion: 0.15
Nodes (10): EventRecord, Param, Preset, Result, Time, Type, EventStoreData, history (+2 more)

### Community 72 - "ListBox"
Cohesion: 0.33
Nodes (6): EventList, HotkeyList, IconList, ProfilesList, WindowList, ListBox

### Community 73 - "VoskRecognizer"
Cohesion: 0.09
Nodes (3): VoskDictationEngine, SpkModel, VoskRecognizer

### Community 76 - "Global Constraints"
Cohesion: 0.33
Nodes (5): Global Constraints, Profiles Compact Apply Implementation Plan, Task 1: RED-харнес компактной панели, Task 2: GREEN — правка XAML, Task 3: Релиз 0.0.12.11b

### Community 108 - "HotkeyDialog"
Cohesion: 0.13
Nodes (4): HotkeyDialog, KBDLLHOOKSTRUCT, LowLevelKeyboardProc, Result

### Community 131 - "EndpointerMode"
Cohesion: 0.12
Nodes (7): Vosk, Vosk, EndpointerMode, DEFAULT, LONG, SHORT, VERY_LONG

### Community 135 - "Review Focus"
Cohesion: 0.29
Nodes (6): Global Constraints, Review Focus, Task 1: RED-харнесс разграничителей, Task 2: GREEN — XAML, Task 3: проверки, деплой, Граф, коммит, Разграничители колонок в «Выборе окон» Implementation Plan

### Community 136 - "Профили: компактная кнопка «Применить»"
Cohesion: 0.33
Nodes (5): Намерение, Не цели, Ограничения, Профили: компактная кнопка «Применить», Решение

### Community 137 - "MainWindow.IconPreview_Click"
Cohesion: 0.40
Nodes (4): IconPreviewImage, ProfilePreviewImage, WindowPreviewImage, Image

### Community 138 - "Вертикальные разграничители колонок в диалоге «Выбор окон»"
Cohesion: 0.33
Nodes (5): Вертикальные разграничители колонок в диалоге «Выбор окон», Намерение, Ограничения, Подходы, Решение

### Community 142 - "SchemeStore.LoadAll"
Cohesion: 0.19
Nodes (8): RenameDialog, Result, Review Focus, Task 2: XAML, локализация и переименование кнопки, Task 3: Логика пикера, Task 4: Релиз 0.0.12b.1, Как это делается (решённые детали), Цели

### Community 143 - "StackPanel"
Cohesion: 0.40
Nodes (5): DetailsPanel, EditorList, PreviewOnlyPanel, ProfileCard, StackPanel

### Community 145 - "HotkeyBinding"
Cohesion: 0.20
Nodes (3): Description, HotkeyStore, Marker

### Community 149 - "IconLayoutStore"
Cohesion: 0.16
Nodes (6): IconLayoutStore, Dir, ShotsDir, Task 2: Реализация подменю (GREEN), Проверка, Решения

### Community 151 - "Review Focus"
Cohesion: 0.25
Nodes (7): Global Constraints, Review Focus, Task 1: RED-харнесы, Task 2: XAML «Значки» и «Окна», Task 3: Обработчики, Task 4: Релиз 0.0.12.9b, Кнопки «Создать» и контекстное меню в «Значках» / «Окнах» Implementation Plan

### Community 152 - "Review Focus"
Cohesion: 0.29
Nodes (6): Global Constraints, [Preset Wording Cleanup] Implementation Plan, Review Focus, Task 1: Харнесы на формулировки (RED), Task 2: Правки live-текста, Task 3: Чистка мёртвых записей

### Community 153 - "Review Focus"
Cohesion: 0.14
Nodes (11): File ownership (не_crossing), Global Constraints, Review Focus, Task A — Инфраструктура, версия, установщик, тесты, документы, Task B — Локализация, мелочи UX, разбиение ShotViewer, Task C — Backup v2, Task D — Поведение приложения, Task E — Уборка мёртвого кода (+3 more)

### Community 155 - "Передача состояния — Desktop Schematics"
Cohesion: 0.25
Nodes (7): Важные пути, Команды, Оговорки и ловушки, Передача состояния — Desktop Schematics, Правила пользователя (действуют), Публикация (решение 23.11.2026), Текущее состояние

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

### Community 166 - "WindowLayoutStore.List"
Cohesion: 0.17
Nodes (11): Локализация, Монтаж в коде, Намерение, Не делаем, Ограничения / оговорки, Подменю «Значки», Подменю «Значки» и «Окна» в меню трея — короткий дизайн, Подменю «Окна» (+3 more)

### Community 168 - "Дизайн: плотное расположение списков в диалогах"
Cohesion: 0.29
Nodes (6): Дизайн: плотное расположение списков в диалогах, Макет, Намерение, Ограничения, Подходы, Решение

### Community 172 - "EventManager"
Cohesion: 0.21
Nodes (4): EventManager, Task 11: `EventManager` — таймер, состояния, задержка B, гейтирование, Менеджер (`Events.cs`, `EventManager`), `Events.cs`

### Community 173 - "Дорожная карта идей — Desktop Schematics"
Cohesion: 0.03
Nodes (73): Где мы сейчас, Дорожная карта идей — Desktop Schematics, Критерий готовности любого этапа, Принципы приоритизации, Этап 0 — Уборка формулировок и харнес локализации (релиз 0.0.12.11b), Этап 10 — Dry-run Apply, Этап 12 — Выборочный экспорт/импорт настроек, Этап 14 — Локализация на новые языки (+65 more)

### Community 174 - "Review Focus"
Cohesion: 0.25
Nodes (7): Global Constraints, Review Focus, Task 1: Харнес визуальных правок (RED), Task 2: XAML-правки, Task 3: GREEN и сборка, Task 4: Релиз 0.0.12.3b, UI Design Fixes Implementation Plan

### Community 176 - "VoiceTriggerService.CapturePhrase"
Cohesion: 0.32
Nodes (6): Self-review, Task 1: Сервис одноразового диктанта, Global Constraints, Vosk Russian Dictation Implementation Plan, Техническое решение, Жизненный цикл

### Community 177 - "Профили / рабочие режимы — дизайн"
Cohesion: 0.22
Nodes (8): Интерфейс, Модель и данные, Подход к предпросмотру, Проверки, Профили / рабочие режимы — дизайн, Релиз, Цель, Что не входит

### Community 178 - "Сводные списки"
Cohesion: 0.67
Nodes (3): По порядку, По приоритету (без готовых), Сводные списки

### Community 179 - "Дизайн: отображение поворота монитора на схеме"
Cohesion: 0.22
Nodes (8): Дизайн: отображение поворота монитора на схеме, Намерение и причина, Не-цели и ограничения, Подходы и выбор, Проверка, Решение (как делать), Цели, Что остаётся планировщику

### Community 180 - "CompareShot"
Cohesion: 0.10
Nodes (12): CompareShot, Category, DisplayName, IsEnabled, Name, Path, Global Constraints, Review Focus (+4 more)

### Community 181 - "ProfileBinding"
Cohesion: 0.12
Nodes (16): ProfileItem, DisplayName, Info, ProfileBinding, applyIcons, applyScheme, applyWindows, icons (+8 more)

### Community 184 - "Дизайн: тёмная тема окна «О программе»"
Cohesion: 0.29
Nodes (6): Дизайн: тёмная тема окна «О программе», Намерение, Подходы, Релиз, Решение, Скриншоты и макет

### Community 186 - "ProfileCompatibility.Check"
Cohesion: 0.23
Nodes (7): CompatibilityResult, ProfileCompatibility, Description, ProfileStore, Path, Этап 77 — Подсказка о совместимости схемы, Этап 8 — Автоподбор профиля по мониторам

### Community 188 - "RowDefinition"
Cohesion: 0.24
Nodes (7): bd, CardBorder, DetailsBorder, LogRow, PreviewRow, Border, RowDefinition

### Community 189 - "Подменю «Значки» и «Окна» в меню трея — план реализации"
Cohesion: 0.29
Nodes (6): Global Constraints, Review Focus, Self-Review (заполняется автором плана), Task 1: RED-харнесс и регистрация в агрегаторе, Task 3: Интеграция, проверки и деплой, Подменю «Значки» и «Окна» в меню трея — план реализации

### Community 190 - "Review Focus"
Cohesion: 0.29
Nodes (6): Global Constraints, Review Focus, Task 1: RED-харнесс для подменю «Пресеты», Task 2: GREEN — модель, харнесс-помощник и CreateTray, Task 3: Проверки и деплой, Подменю «Пресеты» в трее Implementation Plan

### Community 191 - "HotkeyBinding"
Cohesion: 0.14
Nodes (13): HotkeyBinding, combo, enabled, icons, profile, profileIcons, profileMode, profileScheme (+5 more)

### Community 192 - "Дизайн: кнопки голосового ввода в диалоге события (этап 50)"
Cohesion: 0.25
Nodes (7): Где меняется интерфейс, Дизайн: кнопки голосового ввода в диалоге события (этап 50), Запрос, Поведение, Подходы, Тесты, Что не меняется

### Community 193 - "Tools.NormalizeBindingJson"
Cohesion: 0.22
Nodes (8): Global Constraints, Review Focus, Self-Review, Task 1: RED-харнес совместимости формата, Task 2: помощник нормализации и точки загрузки, Task 3: переименование поля и обновление ожиданий харнесов, Task 4: релиз 0.0.13b и полная проверка, Переименование поля привязок `preset` → `scheme` Implementation Plan

### Community 194 - "WindowLayout"
Cohesion: 0.22
Nodes (9): WindowEntry, WindowLayout, WindowLayoutDto, mode, name, savedAt, windows, Этап 28 — Состояние окон при сохранении раскладки (+1 more)

### Community 195 - "Автоматическое восстановление касания мониторов — короткий дизайн"
Cohesion: 0.33
Nodes (5): Автоматическое восстановление касания мониторов — короткий дизайн, Намерение, Оговорки, Подход, Проверка

### Community 196 - "Значки: переименовать «Загрузить» в «Применить» — дизайн"
Cohesion: 0.25
Nodes (7): Значки: переименовать «Загрузить» в «Применить» — дизайн, Намерение, Ограничения, Одобренный макет, Подходы, Решение, Что остаётся исполнителю

### Community 197 - "Дизайн: колонка «События» (вкладка «Сценарии»)"
Cohesion: 0.20
Nodes (9): Анти-цели, Дизайн: колонка «События» (вкладка «Сценарии»), Мои решения (можно поправить), Намерение и почему, Не-цели, Ограничения, Подходы (рассмотрены), Цели (+1 more)

### Community 199 - "Дизайн: русский голосовой ввод через Vosk (этап 51)"
Cohesion: 0.14
Nodes (13): Выбор движка, Дизайн: русский голосовой ввод через Vosk (этап 51), Запрос, Конструкция, Подходы, Проверки, Релиз, Риски (+5 more)

### Community 201 - "ShotViewer"
Cohesion: 0.08
Nodes (10): 0.0.10b — 22.11.2026, PreviewHelper, ShotViewer, Этап 11 — Предпросмотр «до/после» профиля, Части реализации, которые остаются на исполнителя, Намерение, Ограничения и не-цели, Подходы (+2 more)

### Community 202 - "Новые триггеры событий — дизайн"
Cohesion: 0.10
Nodes (20): UI (`EventDialog.xaml`, `EventDialog.xaml.cs`), Антицели, Архитектура детекции, Вычислитель условий (новый файл `EventTriggers.cs`, добавить в `csproj`), Главное окно (`MainWindow.xaml.cs`), Локализация (`Settings.cs`), Модель (`Events.cs`), Намерение (+12 more)

### Community 203 - "Global Constraints"
Cohesion: 0.33
Nodes (5): Global Constraints, Icon Load to Apply Implementation Plan, Task 1: RED-харнес, Task 2: XAML, Task 3: Релиз

### Community 204 - "Схема: зум с привязкой к курсору"
Cohesion: 0.29
Nodes (6): Намерение, Не цели, Ограничения, Подходы, Схема: зум с привязкой к курсору, Цели

### Community 205 - "Публикация Desktop Schematics: приватная разработка и выборочные публичные версии"
Cohesion: 0.20
Nodes (9): Анти-цели, Намерение, Не-цели, Ограничения, Подходы и выбор, Публикация Desktop Schematics: приватная разработка и выборочные публичные версии, Решения (мои, не требовали отдельного вопроса), Цели (+1 more)

### Community 206 - "AppUiSettings"
Cohesion: 0.21
Nodes (10): AppUiSettings, ForbidScreenshots, Marks, RunInBackground, ShowLog, Global Constraints, Настройки скриншотов Implementation Plan, Этап 41 — Режим «только чтение» (+2 more)

### Community 207 - "Публикация Desktop Schematics — инструкция для будущих агентов"
Cohesion: 0.25
Nodes (7): 0. Сначала определить тип публикации, 1. Общие шаги (для обоих типов), 2. Закрытая публикация (CLOSED), 3. Открытая публикация (OPEN), 4. Жёсткие запреты, 5. Ссылки, Публикация Desktop Schematics — инструкция для будущих агентов

### Community 209 - "Desktop Schematics"
Cohesion: 0.25
Nodes (7): Desktop Schematics, Возможности, Лицензия, Проверки, Релизы, Сборка, Установка

### Community 210 - "Спека: переименование поля привязок `preset` → `scheme`"
Cohesion: 0.12
Nodes (15): EventFile, history, rules, Критерий готовности, Не-цели, Обращения в коде, Ограничения и риски, Подход (+7 more)

### Community 211 - "Профили: предпросмотр схемы по ширине мониторов"
Cohesion: 0.29
Nodes (6): Дополнение: подпись в левом верхнем углу поля (утверждено макетом), Намерение, Ограничения и не-цели, Подходы, Профили: предпросмотр схемы по ширине мониторов, Цели

### Community 212 - "EventDialog"
Cohesion: 0.19
Nodes (3): WakeWordBox, EventDialog, Binding

### Community 213 - "Review Focus"
Cohesion: 0.25
Nodes (7): Global Constraints, Review Focus, Task 1: RED-харнес ширины предпросмотра, Task 2: GREEN — масштаб по ширине и прокрутка, Task 3: Релиз `0.0.14.4b`, Task 5: Подпись предпросмотра в левом верхнем углу (дополнение к релизу 0.0.14.4b), Ширина предпросмотра схемы в «Профилях»: Implementation Plan

### Community 214 - "Review Focus"
Cohesion: 0.33
Nodes (5): Global Constraints, Review Focus, Task 1: Публичные документы, лицензия и инструкция публикации, Task 2: Скрипт публикации по allowlist и защита от утечек, Публикация Desktop Schematics (приватная разработка + выборочные публичные версии) Implementation Plan

### Community 216 - "MainWindow.ApplyPendingSettings"
Cohesion: 0.08
Nodes (16): Review Focus, Task 1: RED-харнесс и регистрация, Task 2: GREEN — модель, UI, guards, удаление, Task 3: проверки и деплой, Global Constraints, Review Focus, Task 1: RED-харнесс, Task 2: GREEN-реализация и проверки (+8 more)

### Community 217 - "ProfileDialog"
Cohesion: 0.24
Nodes (4): ProfileDialog, Chosen, Result, Task 3: Вкладка «Профили», диалог и применение

### Community 219 - "Review Focus"
Cohesion: 0.33
Nodes (5): Global Constraints, Review Focus, Task 2: Мгновенная перерисовка и указатель края, Task 3: Полная верификация, Отображение поворота монитора на схеме — план реализации

### Community 220 - "Review Focus"
Cohesion: 0.25
Nodes (7): Global Constraints, Review Focus, Task 1: RED-харнес, Task 2: GREEN — XAML вкладки «Профили», Task 3: GREEN — C#-логика, Task 4: Релиз `0.0.14.3b`, Профили и предпросмотр: Implementation Plan

### Community 223 - "verify_ui_design_fixes.ps1"
Cohesion: 0.67
Nodes (5): CheckCombosLeft(), CheckSpacing(), CheckVerticalGap(), Slice(), TagOf()

### Community 224 - "EventDialog.EventDialog"
Cohesion: 0.28
Nodes (4): Description, EventStore, HistoryPath, Marker

### Community 225 - "Review Focus"
Cohesion: 0.18
Nodes (9): Global Constraints, Review Focus, Task 13: Главное окно — редактирование, дублирование, карточка, Reload, Task 14: История — поле `Param` в записи и дедупликация, Task 15: Интеграция, полный прогон, деплой, Task 1: Модель правила — `param`, `delay`, шесть типов, валидация, Task 2: Локализация новых типов и редакторов, Task 3: Каркас вычислителя условий и регистрация файлов в csproj (+1 more)

### Community 226 - "ProfilePreviewCanvas"
Cohesion: 0.50
Nodes (4): ActualWidth, ProfilePreviewCanvas, SchemeCanvas, Canvas

### Community 227 - "Model"
Cohesion: 0.22
Nodes (6): Model, Review Focus, Task 1: Vosk P/Invoke-обёртка и нативная библиотека, Task 2: Модель рядом с exe и в установщике, Task 3: Выбор движка по языку приложения, Task 5: Сборка, установщик, проверки, релиз 0.0.14.3b (CLOSED)

### Community 228 - "Дизайн: пикер схем на вкладке «Схема»"
Cohesion: 0.40
Nodes (4): Дизайн: пикер схем на вкладке «Схема», Не-цели / анти-цели, Ограничения, Что остаётся исполнителю

### Community 231 - "Спека: уборка формулировок «Пресет» в интерфейсе"
Cohesion: 0.40
Nodes (4): Acceptance, Почему, Спека: уборка формулировок «Пресет» в интерфейсе, Что НЕ меняется

### Community 238 - "HotkeyManager"
Cohesion: 0.21
Nodes (6): HotkeyManager, Этап 34 — Проверка конфликтов горячих клавиш, Локализация, Общий путь применения, Решение: как это строится, Слушатель событий — новый файл `Events.cs` / `EventManager.cs`

### Community 239 - "ProcessTrigger"
Cohesion: 0.18
Nodes (9): ProcessTrigger, Global Constraints, Review Focus, Task 1: Модель и валидация, Task 2: Детектор «Процесс», Task 3: Диалоги, Task 4: Применение раскладки окон, Task 5: Релиз (+1 more)

### Community 240 - "Task 3: UI колонки «События» и диалог"
Cohesion: 0.29
Nodes (6): Global Constraints, Review Focus, Task 1: Общий стиль карточки привязки, Task 4: EventManager и общий путь применения, Task 5: Локализация и итоговая проверка, События и карточки сценариев: Implementation Plan

### Community 241 - "Привязка профилей к горячим клавишам и событиям — дизайн"
Cohesion: 0.22
Nodes (8): Валидация, Модель и данные, Подход (вариант 1, выбран пользователем), Привязка профилей к горячим клавишам и событиям — дизайн, Применение, Проверки, Цель, Что не входит

### Community 242 - "PickerRow"
Cohesion: 0.33
Nodes (5): PickerRow, Monitor, Proc, Selected, Title

### Community 243 - "Дизайн: выбор раскладки окон и событие «Процесс»"
Cohesion: 0.29
Nodes (6): Дизайн: выбор раскладки окон и событие «Процесс», Намерение, Ограничения, Подходы, Цели, Что остаётся исполнителю

### Community 246 - "CheckBox"
Cohesion: 0.40
Nodes (5): EnabledCheck, ProfileIconsCheck, ProfileSchemeCheck, ProfileWindowsCheck, CheckBox

### Community 247 - "WindowPickerDialog.BtnOk_Click"
Cohesion: 0.40
Nodes (3): BtnCancel, BtnOk, Button

## Knowledge Gaps
- **206 isolated node(s):** `Run`, `ListBox`, `Label`, `Binding`, `type` (+201 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 1221 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **110 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `MainWindow` connect `MainWindow` to `MainWindow.RefreshEvents`, `MainWindow.xaml.cs`, `Window`, `List`, `MainWindow.IconPreview_Click`, `NameMarks.SchemeName`, `SchemeStore.LoadAll`, `Scheme`, `IconLayoutStore`, `App`, `Window`, `MainWindow.SetStatus`, `ProfileBinding`, `MainWindow.Warn`, `Review Focus`, `HotkeyBinding`, `Dictionary`, `EventBinding`, `ShotViewer`, `HotkeyDialog.ComboText_PreviewKeyDown`, `MainWindow.ApplyPendingSettings`, `WindowList`, `MainWindow.RenderProfilePreview`, `Task 3: UI колонки «События» и диалог`?**
  _High betweenness centrality (0.150) - this node is a cross-community bridge._
- **Are the 10 inferred relationships involving `MainWindow` (e.g. with `App.ShowMain()` and `Task 4: EventManager и общий путь применения`) actually correct?**
  _`MainWindow` has 10 INFERRED edges - model-reasoned connections that need verification._
- **What connects `Run`, `ListBox`, `Label` to the rest of the system?**
  _206 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `IntPtr` be split into smaller, more focused modules?**
  _Cohesion score 0.11379800853485064 - nodes in this community are weakly interconnected._
- **Why does `EventBinding` connect `EventBinding` to `MainWindow.RefreshEvents`, `MainWindow.xaml.cs`, `List`, `NameMarks.SchemeName`, `Tasks 4–9: шесть изолированных детекторов (параллельная фаза)`, `Независимые типы «Схема / Значки / Окна» и удаление пресета как типа`, `VoiceTriggerService`, `VoiceSettings`, `VoiceSettings`, `Program.Main`, `EventManager`, `Дизайн: исправление голосовых команд (этап 49)`, `ProfileStore.Load`, `HotkeyBinding`, `Tools.NormalizeBindingJson`, `MainWindow`, `EventRecord`, `Новые триггеры событий — дизайн`, `Спека: переименование поля привязок `preset` → `scheme``, `EventDialog`, `EventDialog.EventDialog`, `Review Focus`, `ProcessTrigger`, `Task 3: UI колонки «События» и диалог`, `Привязка профилей к горячим клавишам и событиям — дизайн`, `Log.Write`, `Кнопки голосового ввода в диалоге события — план реализации`?**
  _High betweenness centrality (0.070) - this node is a cross-community bridge._
- **Are the 26 inferred relationships involving `EventBinding` (e.g. with `EventDialog.BtnOk_Click()` and `Task 2: Модель и хранилище событий`) actually correct?**
  _`EventBinding` has 26 INFERRED edges - model-reasoned connections that need verification._
- **Should `steps` be split into smaller, more focused modules?**
  _Cohesion score 0.13333333333333333 - nodes in this community are weakly interconnected._