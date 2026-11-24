# Graph Report - Desktop Schematics  (2026-11-24)

## Corpus Check
- 268 files · ~174,225 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 58 file(s) not represented in the graph (top: .exe 30, .dll 23, (none) 4)

## Summary
- 2719 nodes · 5643 edges · 216 communities (122 shown, 94 thin omitted)
- Extraction: 88% EXTRACTED · 12% INFERRED · 0% AMBIGUOUS · INFERRED: 703 edges (avg confidence: 0.92)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `9bc1ee81`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- Спека: уборка формулировок «Пресет» в интерфейсе
- IntPtr
- steps
- MainWindow.xaml.cs
- Window
- Hotkey docs: dialog and icons
- Window
- [General]
- List
- Window
- DllImport
- История изменений
- EventDialog.EventDialog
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
- EventStore
- [Monitor0]
- Window
- VoiceSettings
- ResourceDictionary
- [Setup]
- AppSettings
- ShotViewer
- WaveInStream.WaveInStream
- Window
- Log.Write
- run.py
- MainWindow.RenderScheme
- ComboBox
- Чекбокс «Запретить создание скриншотов» и кнопка «Удалить скриншоты» — короткий дизайн
- Localizer.Apply
- WindowPickerDialog
- Удаление существующих триггеров событий — короткий дизайн
- Решение
- DesktopCapture.PhysicalMonitorRects
- BackupManifest
- Дизайн: исправление голосовых команд (этап 49)
- EventDialog.BtnOk_Click
- AGENTS.md — проект Desktop Schematics
- MainWindow.MainWindow
- ProfileBinding
- CheckBox
- [Monitor0]
- WindowEntryDto
- ProfileStore.Load
- [Monitor0]
- ComboBox
- EventDialog
- MainWindow
- Дизайн: колонка «События» (вкладка «Сценарии»)
- Подменю «Пресеты» в трее — короткий дизайн
- MainWindow.ApplyPendingSettings
- EventBinding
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
- WaveInStream
- StackPanel
- HotkeyBinding
- IconLayoutStore
- Type
- Review Focus
- Review Focus
- Review Focus
- ForegroundTrigger
- Передача состояния — Desktop Schematics
- Review Focus
- Review Focus
- Идеи для будущего развития Desktop Schematics
- Кнопки «Создать» и контекстное меню в «Значках» / «Окнах» — дизайн
- TextBox
- Дизайн: отдельная кнопка «Создать» во вкладке «Профили»
- Task 2: Служба распознавания и подключение к EventManager
- Дизайн: плотное расположение списков в диалогах
- Дизайн: единицы простоя и отступы редакторов событий
- Review Focus
- Дорожная карта идей — Desktop Schematics
- Review Focus
- ProfileCompatibility.Check
- Tools.WriteTextAtomic
- Сводные списки
- Дизайн: отображение поворота монитора на схеме
- MainWindow.BtnWindowSaveCurrent_Click
- Решение
- MainTabs
- Дизайн: тёмная тема окна «О программе»
- HotkeyStore
- Border
- RowDefinition
- Голосовые команды — дизайн
- Дизайн: кнопки голосового ввода в диалоге события (этап 50)
- ProfileItem
- Кнопки голосового ввода в диалоге события — план реализации
- Значки: переименовать «Загрузить» в «Применить» — дизайн
- VoiceTriggerService.CapturePhrase
- Дизайн: русский голосовой ввод через Vosk (этап 51)
- Loc.T
- Новые триггеры событий — дизайн
- Global Constraints
- Button
- Публикация Desktop Schematics: приватная разработка и выборочные публичные версии
- AppUiSettings
- Публикация Desktop Schematics — инструкция для будущих агентов
- LogBox
- Desktop Schematics
- Спека: переименование поля привязок `preset` → `scheme`
- IconItem
- Дизайн: выбор раскладки окон и событие «Процесс»
- Review Focus
- Review Focus
- ProfileDialog
- Review Focus
- TextBlock

## God Nodes (most connected - your core abstractions)
1. `MainWindow` - 188 edges
2. `Window` - 87 edges
3. `EventBinding` - 80 edges
4. `Дорожная карта идей — Desktop Schematics` - 58 edges
5. `Window` - 50 edges
6. `MonitorPresets` - 49 edges
7. `ShotViewer` - 47 edges
8. `WindowLayoutStore` - 46 edges
9. `BackupService` - 43 edges
10. `HotkeyBinding` - 42 edges

## Surprising Connections (you probably didn't know these)
- `Task 3: Каркас вычислителя условий и регистрация файлов в csproj` --references--> `EventBinding`  [INFERRED]
  docs/superpowers/plans/2026-11-20-new-event-triggers.md → Desktop Schematics/Events.cs
- `Global Constraints` --references--> `EventBinding`  [INFERRED]
  docs/superpowers/plans/2026-11-24-voice-mic-buttons.md → Desktop Schematics/Events.cs
- `Task 14: История — поле `Param` в записи и дедупликация` --references--> `EventRecord`  [INFERRED]
  docs/superpowers/plans/2026-11-20-new-event-triggers.md → Desktop Schematics/Events.cs
- `Чтение старых файлов` --references--> `EventFile`  [INFERRED]
  docs/superpowers/specs/2026-11-23-binding-scheme-field.md → Desktop Schematics/Events.cs
- `Проверки` --references--> `Scheme`  [INFERRED]
  docs/superpowers/specs/2026-11-22-profiles-design.md → Desktop Schematics/Scheme.cs

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **Deferred settings apply flow** — docs_superpowers_plans_2026_11_20_settings_apply_pending_state, docs_superpowers_plans_2026_11_20_settings_apply_has_pending_changes, docs_superpowers_plans_2026_11_20_settings_apply_update_pending_markers, docs_superpowers_plans_2026_11_20_settings_apply_apply_pending_settings, docs_superpowers_plans_2026_11_20_settings_apply_dirty_markers [EXTRACTED 1.00]
- **Hotkey binding application flow** — docs_superpowers_plans_2026_11_19_hotkeys_hotkey_binding, docs_superpowers_plans_2026_11_19_hotkeys_hotkey_store, docs_superpowers_plans_2026_11_19_hotkeys_hotkey_manager, docs_superpowers_specs_2026_11_19_hotkeys_design_apply_preset_in_background, docs_superpowers_plans_2026_11_19_hotkeys_hotkey_dialog [EXTRACTED 1.00]
- **Icon operations in the Presets tab** — docs_superpowers_plans_2026_11_19_icon_buttons_btn_icons_apply, docs_superpowers_specs_2026_11_19_icon_buttons_design_btn_icons_load, docs_superpowers_plans_2026_11_19_icon_buttons_icon_layout_store, docs_superpowers_specs_2026_11_19_icon_buttons_design_icon_sidecars [EXTRACTED 1.00]

## Communities (216 total, 94 thin omitted)

### Community 0 - "Спека: уборка формулировок «Пресет» в интерфейсе"
Cohesion: 0.33
Nodes (5): Acceptance, Почему, Спека: уборка формулировок «Пресет» в интерфейсе, Что меняется ( пользовательские тексты ), Что НЕ меняется

### Community 1 - "IntPtr"
Cohesion: 0.13
Nodes (9): WindowLayoutStore, Dir, EnumWindowsProc, MonitorInfo, NativePoint, NativeRect, Path, ShotsDir (+1 more)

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

### Community 9 - "List"
Cohesion: 0.12
Nodes (7): MonitorInfo, Header, OrientIndex, Summary, MonitorService, StateCheck, CfgMonitor

### Community 10 - "Window"
Cohesion: 0.17
Nodes (14): ApplyIconsCheck, ApplySchemeCheck, ApplyWindowsCheck, CancelButton, IconsList, NameBox, OkButton, SchemeList (+6 more)

### Community 12 - "История изменений"
Cohesion: 0.05
Nodes (41): 0.0.10.1b — 22.11.2026, 0.0.10.2b — 22.11.2026, 0.0.10.3b — 22.11.2026, 0.0.10.4b — 22.11.2026, 0.0.10.5b — 22.11.2026, 0.0.10.6b — 22.11.2026, 0.0.10.7b — 22.11.2026, 0.0.10.8b — 22.11.2026 (+33 more)

### Community 13 - "EventDialog.EventDialog"
Cohesion: 0.21
Nodes (7): Description, Description, DisplayName, NameMarks, Task 2: Модель и хранилище событий, Task 1: Модель, хранилище и метки имён, Этап 37 — Курсивная метка «удалена» в ссылках

### Community 14 - "Scheme"
Cohesion: 0.11
Nodes (24): RenameDialog, Result, Scheme, SchemeLayout, SchemeStore, MonitorRef, Task 2: Switch scheme consumers from Preset to Scheme, Global Constraints (+16 more)

### Community 15 - "Tools"
Cohesion: 0.11
Nodes (17): Tools, Dok, EventsDir, HotkeysDir, Mmt, PresetFilesDir, PresetsDir, SettingsPath (+9 more)

### Community 16 - "Tasks 4–9: шесть изолированных детекторов (параллельная фаза)"
Cohesion: 0.16
Nodes (10): IdleTrigger, LASTINPUTINFO, Task 10: Общая верификация фазы детекторов, Task 4: `EventTriggers.Schedule.cs` — расписание, Task 5: `EventTriggers.Idle.cs` — простой, Task 6: `EventTriggers.Power.cs` — питание, Task 7: `EventTriggers.Monitor.cs` — конкретный монитор, Task 8: `EventTriggers.Foreground.cs` — приложение в фокусе (+2 more)

### Community 19 - "DesktopCapture"
Cohesion: 0.10
Nodes (7): Структура, DesktopCapture, DesktopRect, Height, Width, EnumMonitorProc, EnumWindowsProc

### Community 20 - "Независимые типы «Схема / Значки / Окна» и удаление пресета как типа"
Cohesion: 0.22
Nodes (8): Anti-goals (что было бы провалом), Approaches, Constraints, Goals, Intent и why, Non-goals, Независимые типы «Схема / Значки / Окна» и удаление пресета как типа, Решения, принятые при написании документа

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
Cohesion: 0.05
Nodes (25): Application, App, Global Constraints, Review Focus, Self-Review (заполняется автором плана), Task 1: RED-харнесс и регистрация в агрегаторе, Task 3: Интеграция, проверки и деплой, Подменю «Значки» и «Окна» в меню трея — план реализации (+17 more)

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
Cohesion: 0.18
Nodes (8): VoiceTriggerService, Instance, IsDictating, IsListening, Task 4: Жизненный цикл и интеграция, Task 3: Конечный автомат wake-окна, грамматика по состоянию и харнес, Этап 49 — Починить голосовые команды, Реализация

### Community 30 - "EventStore"
Cohesion: 0.08
Nodes (26): EventRecord, Param, Preset, Result, Time, Type, EventStore, EventFile (+18 more)

### Community 31 - "[Monitor0]"
Cohesion: 0.15
Nodes (12): BitsPerPixel, DisplayFlags, DisplayFrequency, DisplayOrientation, Height, MonitorID, Name, PositionX (+4 more)

### Community 32 - "Window"
Cohesion: 0.09
Nodes (34): DelayLabel, DelayPanel, EnabledCheck, ForegroundCombo, ForegroundModeCombo, ForegroundPanel, IconCombo, IdlePanel (+26 more)

### Community 33 - "VoiceSettings"
Cohesion: 0.24
Nodes (10): VoiceSettings, allowRecording, deviceIndex, language, timeoutMs, VoiceStore, Review Focus, Task 1: Модель, данные и тип события (+2 more)

### Community 34 - "ResourceDictionary"
Cohesion: 0.09
Nodes (25): HasItems, IsDropDownOpen, IsReadOnly, IsSubmenuOpen, ViewportSize, arrow, bd, box (+17 more)

### Community 35 - "[Setup]"
Cohesion: 0.06
Nodes (30): if CurPageID, if CurUninstallStep, english.DesktopIcon, english.ProgramFilesError, russian.DesktopIcon, russian.ProgramFilesError, [Code], [CustomMessages] (+22 more)

### Community 36 - "AppSettings"
Cohesion: 0.31
Nodes (7): AppSettings, EffectiveLang, EffectiveTheme, English, Hotkeys, Lang, Theme

### Community 37 - "ShotViewer"
Cohesion: 0.05
Nodes (22): 0.0.10b — 22.11.2026, ImportDialog, Selected, PreviewHelper, ShotViewer, CompareShot, Category, DisplayName (+14 more)

### Community 38 - "WaveInStream.WaveInStream"
Cohesion: 0.12
Nodes (7): GCHeader, Owner, Pointer, WaveInterop, WaveDelegate, WaveFormat, WaveHdr

### Community 39 - "Window"
Cohesion: 0.13
Nodes (19): BtnCancel, BtnOk, ErrorText, IconCombo, ModeCombo, PresetCombo, ProfileCombo, ProfileIconsCheck (+11 more)

### Community 43 - "MainWindow.RenderScheme"
Cohesion: 0.05
Nodes (36): 0.0.14.1b — 24.11.2026, WakeWordPanel, EditableMonitor, Global Constraints, Review Focus, Task 1: RED-харнесс проверки связности схемы, Task 2: GREEN — реализация автоисправления, Task 3: Проверки и деплой (+28 more)

### Community 45 - "Чекбокс «Запретить создание скриншотов» и кнопка «Удалить скриншоты» — короткий дизайн"
Cohesion: 0.22
Nodes (8): Намерение, Не делаем, Оговорки, Подходы, Проверка, Цели, Чекбокс «Запретить создание скриншотов» и кнопка «Удалить скриншоты» — короткий дизайн, Что решил пользователь

### Community 46 - "Localizer.Apply"
Cohesion: 0.08
Nodes (20): EventItemTemplateSelector, CreateTemplate, EntryTemplate, HistoryTemplate, HotkeyCreateMarker, HotkeyItemTemplateSelector, CreateTemplate, EntryTemplate (+12 more)

### Community 47 - "WindowPickerDialog"
Cohesion: 0.06
Nodes (28): Monitor, Proc, Selected, Title, WindowInfo, bd, BtnCancel, BtnOk (+20 more)

### Community 48 - "Удаление существующих триггеров событий — короткий дизайн"
Cohesion: 0.14
Nodes (13): `EventDialog.xaml.cs`, `MainWindow.xaml.cs`, `Settings.cs`, Антицели, Намерение, Не цели, Ограничения, Подходы (+5 more)

### Community 50 - "Решение"
Cohesion: 0.18
Nodes (10): 1. Граница данных, 2. Версия, 3. Свежесть бинарников, 4. Харнессы в репозитории, 5. Локализация и XAML, Намерение, Ограничения, Политика данных и релиз (+2 more)

### Community 51 - "DesktopCapture.PhysicalMonitorRects"
Cohesion: 0.24
Nodes (6): DisplayDevices, DisplayModes, NativeDisplay, DEVMODE, DISPLAY_DEVICE, Этап 21 — Отказ от сторонних утилит

### Community 52 - "BackupManifest"
Cohesion: 0.22
Nodes (9): BackupManifest, checksums, created, events, hotkeys, presets, settings, version (+1 more)

### Community 53 - "Дизайн: исправление голосовых команд (этап 49)"
Cohesion: 0.17
Nodes (11): 1. Чистые функции (без диска и без UI), 2. Грамматика, 3. Конечный автомат wake-окна, 4. Вызов правил, Дизайн: исправление голосовых команд (этап 49), Причины в текущем коде, Проблема, Решение (подход А) (+3 more)

### Community 54 - "EventDialog.BtnOk_Click"
Cohesion: 0.12
Nodes (13): TypeCombo, Global Constraints, Review Focus, Task 1: UI «Простого» и отступы редакторов, Task 2: Локализация новых подписей, Task 3: Полная верификация, Единицы простоя и отступы редакторов — Implementation Plan, Task 12: Диалог правила — типизированные редакторы и задержка (+5 more)

### Community 55 - "AGENTS.md — проект Desktop Schematics"
Cohesion: 0.12
Nodes (16): AGENTS.md — проект Desktop Schematics, Визуальные изменения, Жёсткие запреты, Жёсткие запреты, Код и архитектура, Память, Полезные детали, Публикация (+8 more)

### Community 56 - "MainWindow.MainWindow"
Cohesion: 0.12
Nodes (8): AboutDialog, AutoStart, About Dialog Dark Theme Implementation Plan, Global Constraints, Review Focus, Task 1: RED-харнес, Task 2: Реализация диалога, Task 3: Релиз 0.0.12.7b

### Community 57 - "ProfileBinding"
Cohesion: 0.20
Nodes (11): ProfileBinding, applyIcons, applyScheme, applyWindows, Description, icons, name, scheme (+3 more)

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
Cohesion: 0.13
Nodes (16): BindingProfiles, Global Constraints, Review Focus, Task 1: Модель, помощник и обратная совместимость, Task 2: Диалоги — режим, профиль и чекбоксы, Task 3: Применение профиля в горячих клавишах и событиях, Task 4: Обновление устаревшего утверждения плана, версия и релиз 0.0.11b, Task 5: GUI-проверка создания карточек (+8 more)

### Community 62 - "[Monitor0]"
Cohesion: 0.05
Nodes (36): BitsPerPixel, DisplayFlags, DisplayFrequency, DisplayOrientation, Height, MonitorID, Name, PositionX (+28 more)

### Community 63 - "ComboBox"
Cohesion: 0.40
Nodes (5): SchemePicker, SettingsLangCombo, SettingsThemeCombo, VoiceDeviceCombo, ComboBox

### Community 64 - "EventDialog"
Cohesion: 0.13
Nodes (9): TimeList, WakeWordBox, WakeWordMicButton, EventDialog, Binding, ListBox, Review Focus, Task 2: Кнопки микрофона в `EventDialog` (+1 more)

### Community 65 - "MainWindow"
Cohesion: 0.07
Nodes (9): MainWindow, SelectedEvent, SelectedHotkey, SelectedIcon, SelectedProfile, SelectedWindow, SelectedRunInBackground, Task 4: EventManager и общий путь применения (+1 more)

### Community 66 - "Дизайн: колонка «События» (вкладка «Сценарии»)"
Cohesion: 0.20
Nodes (9): Анти-цели, Дизайн: колонка «События» (вкладка «Сценарии»), Мои решения (можно поправить), Намерение и почему, Не-цели, Ограничения, Подходы (рассмотрены), Цели (+1 more)

### Community 68 - "Подменю «Пресеты» в трее — короткий дизайн"
Cohesion: 0.25
Nodes (7): Намерение, Не делаем, Ограничения, Подменю «Пресеты» в трее — короткий дизайн, Подход, Проверка, Цели

### Community 70 - "MainWindow.ApplyPendingSettings"
Cohesion: 0.09
Nodes (18): Global Constraints, Review Focus, Task 1: RED-харнесс и регистрация, Task 2: GREEN — модель, UI, guards, удаление, Task 3: проверки и деплой, Настройки скриншотов Implementation Plan, Global Constraints, Review Focus (+10 more)

### Community 71 - "EventBinding"
Cohesion: 0.06
Nodes (31): EventBinding, delay, enabled, icons, param, profile, profileIcons, profileMode (+23 more)

### Community 72 - "ListBox"
Cohesion: 0.33
Nodes (6): EventList, HotkeyList, IconList, ProfilesList, WindowList, ListBox

### Community 73 - "VoskRecognizer"
Cohesion: 0.09
Nodes (3): Model, SpkModel, VoskRecognizer

### Community 76 - "Global Constraints"
Cohesion: 0.33
Nodes (5): Global Constraints, Profiles Compact Apply Implementation Plan, Task 1: RED-харнес компактной панели, Task 2: GREEN — правка XAML, Task 3: Релиз 0.0.12.11b

### Community 80 - "Src"
Cohesion: 0.05
Nodes (7): ReadText(), Src(), CheckCombosLeft(), CheckSpacing(), CheckVerticalGap(), Slice(), TagOf()

### Community 108 - "HotkeyDialog"
Cohesion: 0.12
Nodes (6): ComboText, HotkeyDialog, KBDLLHOOKSTRUCT, LowLevelKeyboardProc, Result, TextBox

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

### Community 142 - "WaveInStream"
Cohesion: 0.13
Nodes (8): WaveInStream, CanRead, CanSeek, CanWrite, Length, Position, Task 4: Vosk-распознавание и жизненный цикл, Аудио

### Community 143 - "StackPanel"
Cohesion: 0.40
Nodes (5): DetailsPanel, EditorList, PreviewOnlyPanel, ProfileCard, StackPanel

### Community 145 - "HotkeyBinding"
Cohesion: 0.10
Nodes (16): HotkeyManager, HotkeyBinding, combo, enabled, icons, profile, profileIcons, profileMode (+8 more)

### Community 149 - "IconLayoutStore"
Cohesion: 0.16
Nodes (11): IconLayoutStore, Dir, ShotsDir, Global Constraints, Independent Types (Scheme / Icons / Windows) Implementation Plan, Review Focus, Task 1: Scheme type and SchemeStore, Task 3: Icons independent of presets (+3 more)

### Community 151 - "Review Focus"
Cohesion: 0.25
Nodes (7): Global Constraints, Review Focus, Task 1: RED-харнесы, Task 2: XAML «Значки» и «Окна», Task 3: Обработчики, Task 4: Релиз 0.0.12.9b, Кнопки «Создать» и контекстное меню в «Значках» / «Окнах» Implementation Plan

### Community 152 - "Review Focus"
Cohesion: 0.29
Nodes (6): Global Constraints, [Preset Wording Cleanup] Implementation Plan, Review Focus, Task 1: Харнесы на формулировки (RED), Task 2: Правки live-текста, Task 3: Чистка мёртвых записей

### Community 153 - "Review Focus"
Cohesion: 0.13
Nodes (11): Task 13: Главное окно — редактирование, дублирование, карточка, Reload, File ownership (не_crossing), Global Constraints, Review Focus, Task A — Инфраструктура, версия, установщик, тесты, документы, Task B — Локализация, мелочи UX, разбиение ShotViewer, Task C — Backup v2, Task D — Поведение приложения (+3 more)

### Community 154 - "ForegroundTrigger"
Cohesion: 0.14
Nodes (10): ForegroundTrigger, ProcessTrigger, Global Constraints, Review Focus, Task 1: Модель и валидация, Task 2: Детектор «Процесс», Task 3: Диалоги, Task 4: Применение раскладки окон (+2 more)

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

### Community 166 - "Task 2: Служба распознавания и подключение к EventManager"
Cohesion: 0.27
Nodes (5): WaveInCaps, Global Constraints, Self-review, Task 2: Служба распознавания и подключение к EventManager, Голосовые команды Implementation Plan

### Community 168 - "Дизайн: плотное расположение списков в диалогах"
Cohesion: 0.29
Nodes (6): Дизайн: плотное расположение списков в диалогах, Макет, Намерение, Ограничения, Подходы, Решение

### Community 169 - "Дизайн: единицы простоя и отступы редакторов событий"
Cohesion: 0.22
Nodes (8): Approaches, Goals, Non-goals, Дизайн: единицы простоя и отступы редакторов событий, Намерение, Ограничения, Текущее состояние, Что остаётся исполнителю

### Community 172 - "Review Focus"
Cohesion: 0.22
Nodes (8): Global Constraints, Review Focus, Task 14: История — поле `Param` в записи и дедупликация, Task 15: Интеграция, полный прогон, деплой, Task 1: Модель правила — `param`, `delay`, шесть типов, валидация, Task 2: Локализация новых типов и редакторов, Task 3: Каркас вычислителя условий и регистрация файлов в csproj, Новые триггеры событий — Implementation Plan

### Community 173 - "Дорожная карта идей — Desktop Schematics"
Cohesion: 0.05
Nodes (42): Где мы сейчас, Дорожная карта идей — Desktop Schematics, Кандидаты (обсудить перед включением в последовательности), Критерий готовности любого этапа, Принципы приоритизации, Этап 0 — Уборка формулировок и харнес локализации (релиз 0.0.12.11b), Этап 10 — Dry-run Apply, Этап 12 — Выборочный экспорт/импорт настроек (+34 more)

### Community 174 - "Review Focus"
Cohesion: 0.25
Nodes (7): Global Constraints, Review Focus, Task 1: Харнес визуальных правок (RED), Task 2: XAML-правки, Task 3: GREEN и сборка, Task 4: Релиз 0.0.12.3b, UI Design Fixes Implementation Plan

### Community 176 - "ProfileCompatibility.Check"
Cohesion: 0.36
Nodes (4): CompatibilityResult, ProfileCompatibility, Этап 8 — Автоподбор профиля по мониторам, Что не входит

### Community 177 - "Tools.WriteTextAtomic"
Cohesion: 0.13
Nodes (10): Интерфейс, Метки имён, Модель и данные, Подход к предпросмотру, Проверка совместимости по мониторам, Проверки, Профили / рабочие режимы — дизайн, Релиз (+2 more)

### Community 178 - "Сводные списки"
Cohesion: 0.67
Nodes (3): По порядку, По приоритету (без готовых), Сводные списки

### Community 179 - "Дизайн: отображение поворота монитора на схеме"
Cohesion: 0.22
Nodes (8): Дизайн: отображение поворота монитора на схеме, Намерение и причина, Не-цели и ограничения, Подходы и выбор, Проверка, Решение (как делать), Цели, Что остаётся планировщику

### Community 180 - "MainWindow.BtnWindowSaveCurrent_Click"
Cohesion: 0.11
Nodes (15): WindowItem, DisplayName, Name, Saved, WindowDataDto, layouts, WindowEntry, WindowLayout (+7 more)

### Community 181 - "Решение"
Cohesion: 0.25
Nodes (8): UI (`EventDialog.xaml`, `EventDialog.xaml.cs`), Вычислитель условий (новый файл `EventTriggers.cs`, добавить в `csproj`), Главное окно (`MainWindow.xaml.cs`), Локализация (`Settings.cs`), Менеджер (`Events.cs`, `EventManager`), Модель (`Events.cs`), Решение, Харнессы (`Temp\opencode`)

### Community 184 - "Дизайн: тёмная тема окна «О программе»"
Cohesion: 0.29
Nodes (6): Дизайн: тёмная тема окна «О программе», Намерение, Подходы, Релиз, Решение, Скриншоты и макет

### Community 188 - "Border"
Cohesion: 0.24
Nodes (7): bd, CardBorder, DetailsBorder, ProfilePreviewCanvas, SchemeCanvas, Border, Canvas

### Community 189 - "RowDefinition"
Cohesion: 0.67
Nodes (3): LogRow, PreviewRow, RowDefinition

### Community 190 - "Голосовые команды — дизайн"
Cohesion: 0.25
Nodes (7): Голосовые команды — дизайн, Два режима голосового события, Микрофон и настройки, Ограничения и риски, Подходы и почему выбран этот, Цель и зачем, Что остаётся на этап планирования

### Community 192 - "Дизайн: кнопки голосового ввода в диалоге события (этап 50)"
Cohesion: 0.29
Nodes (6): Где меняется интерфейс, Дизайн: кнопки голосового ввода в диалоге события (этап 50), Запрос, Подходы, Тесты, Что не меняется

### Community 193 - "ProfileItem"
Cohesion: 0.67
Nodes (3): ProfileItem, DisplayName, Info

### Community 196 - "Значки: переименовать «Загрузить» в «Применить» — дизайн"
Cohesion: 0.25
Nodes (7): Значки: переименовать «Загрузить» в «Применить» — дизайн, Намерение, Ограничения, Одобренный макет, Подходы, Решение, Что остаётся исполнителю

### Community 197 - "VoiceTriggerService.CapturePhrase"
Cohesion: 0.33
Nodes (6): Self-review, Task 1: Сервис одноразового диктанта, Global Constraints, Vosk Russian Dictation Implementation Plan, Техническое решение, Жизненный цикл

### Community 199 - "Дизайн: русский голосовой ввод через Vosk (этап 51)"
Cohesion: 0.14
Nodes (13): Выбор движка, Дизайн: русский голосовой ввод через Vosk (этап 51), Запрос, Конструкция, Подходы, Проверки, Релиз, Риски (+5 more)

### Community 201 - "Loc.T"
Cohesion: 0.13
Nodes (5): PickerCreateText, Loc, Task 2: Реализация подменю (GREEN), Проверка, Решения

### Community 202 - "Новые триггеры событий — дизайн"
Cohesion: 0.14
Nodes (13): Антицели, Архитектура детекции, Намерение, Не цели, Новые триггеры событий — дизайн, Ограничения, Подходы, Почему (+5 more)

### Community 203 - "Global Constraints"
Cohesion: 0.33
Nodes (5): Global Constraints, Icon Load to Apply Implementation Plan, Task 1: RED-харнес, Task 2: XAML, Task 3: Релиз

### Community 204 - "Button"
Cohesion: 0.29
Nodes (5): AddTimeButton, BtnCancel, BtnOk, CommandMicButton, Button

### Community 205 - "Публикация Desktop Schematics: приватная разработка и выборочные публичные версии"
Cohesion: 0.20
Nodes (9): Анти-цели, Намерение, Не-цели, Ограничения, Подходы и выбор, Публикация Desktop Schematics: приватная разработка и выборочные публичные версии, Решения (мои, не требовали отдельного вопроса), Цели (+1 more)

### Community 206 - "AppUiSettings"
Cohesion: 0.29
Nodes (8): AppUiSettings, ForbidScreenshots, Marks, RunInBackground, ShowLog, Этап 41 — Режим «только чтение», Этап 42 — Палитра команд в фоновом режиме, Этап 46 — Сворачиваемые секции настроек

### Community 207 - "Публикация Desktop Schematics — инструкция для будущих агентов"
Cohesion: 0.25
Nodes (7): 0. Сначала определить тип публикации, 1. Общие шаги (для обоих типов), 2. Закрытая публикация (CLOSED), 3. Открытая публикация (OPEN), 4. Жёсткие запреты, 5. Ссылки, Публикация Desktop Schematics — инструкция для будущих агентов

### Community 209 - "Desktop Schematics"
Cohesion: 0.25
Nodes (7): Desktop Schematics, Возможности, Лицензия, Проверки, Релизы, Сборка, Установка

### Community 210 - "Спека: переименование поля привязок `preset` → `scheme`"
Cohesion: 0.15
Nodes (12): Критерий готовности, Не-цели, Обращения в коде, Ограничения и риски, Подход, Порядок и релиз (моё решение, можно изменить), Почему, Решённое в разговоре (+4 more)

### Community 211 - "IconItem"
Cohesion: 0.50
Nodes (4): IconItem, DisplayName, Name, Saved

### Community 212 - "Дизайн: выбор раскладки окон и событие «Процесс»"
Cohesion: 0.29
Nodes (6): Дизайн: выбор раскладки окон и событие «Процесс», Намерение, Ограничения, Подходы, Цели, Что остаётся исполнителю

### Community 214 - "Review Focus"
Cohesion: 0.33
Nodes (5): Global Constraints, Review Focus, Task 1: Публичные документы, лицензия и инструкция публикации, Task 2: Скрипт публикации по allowlist и защита от утечек, Публикация Desktop Schematics (приватная разработка + выборочные публичные версии) Implementation Plan

### Community 220 - "Review Focus"
Cohesion: 0.25
Nodes (7): Global Constraints, Review Focus, Task 1: RED-харнес, Task 2: GREEN — XAML вкладки «Профили», Task 3: GREEN — C#-логика, Task 4: Релиз `0.0.14.3b`, Профили и предпросмотр: Implementation Plan

### Community 224 - "ProfileDialog"
Cohesion: 0.24
Nodes (4): ProfileDialog, Chosen, Result, Task 3: Вкладка «Профили», диалог и применение

### Community 227 - "Review Focus"
Cohesion: 0.40
Nodes (5): Review Focus, Task 1: Vosk P/Invoke-обёртка и нативная библиотека, Task 2: Модель рядом с exe и в установщике, Task 3: Выбор движка по языку приложения, Task 5: Сборка, установщик, проверки, релиз 0.0.14.3b (CLOSED)

### Community 228 - "TextBlock"
Cohesion: 0.50
Nodes (4): ErrorText, TimeErrorText, WakeWordHint, TextBlock

## Knowledge Gaps
- **204 isolated node(s):** `Run`, `ListBox`, `Label`, `Binding`, `type` (+199 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 1171 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **94 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `MainWindow` connect `MainWindow` to `MainWindow.xaml.cs`, `Window`, `RoutedEventArgs`, `MainWindow.IconPreview_Click`, `List`, `Scheme`, `HotkeyBinding`, `App`, `ShotViewer`, `Log.Write`, `Dictionary`, `MainWindow.RenderScheme`, `ComboBox`, `MainWindow.BtnWindowSaveCurrent_Click`, `MainWindow.MainWindow`, `ProfileBinding`, `MainWindow.RenderProfilePreview`, `EventDialog`, `ProfileItem`, `MainWindow.ApplyPendingSettings`, `EventBinding`, `Loc.T`, `IconItem`, `HotkeyDialog`?**
  _High betweenness centrality (0.139) - this node is a cross-community bridge._
- **Are the 5 inferred relationships involving `MainWindow` (e.g. with `App.ShowMain()` and `Task 4: EventManager и общий путь применения`) actually correct?**
  _`MainWindow` has 5 INFERRED edges - model-reasoned connections that need verification._
- **What connects `Run`, `ListBox`, `Label` to the rest of the system?**
  _204 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `IntPtr` be split into smaller, more focused modules?**
  _Cohesion score 0.1319073083778966 - nodes in this community are weakly interconnected._
- **Why does `EventBinding` connect `EventBinding` to `MainWindow.xaml.cs`, `RoutedEventArgs`, `List`, `EventDialog.EventDialog`, `Tools`, `Tasks 4–9: шесть изолированных детекторов (параллельная фаза)`, `HotkeyBinding`, `Независимые типы «Схема / Значки / Окна» и удаление пресета как типа`, `ForegroundTrigger`, `VoiceTriggerService`, `EventStore`, `VoiceSettings`, `Task 2: Служба распознавания и подключение к EventManager`, `Log.Write`, `Review Focus`, `Решение`, `EventDialog.BtnOk_Click`, `Дизайн: исправление голосовых команд (этап 49)`, `HotkeyStore`, `ProfileStore.Load`, `EventDialog`, `MainWindow`, `Кнопки голосового ввода в диалоге события — план реализации`, `Спека: переименование поля привязок `preset` → `scheme``?**
  _High betweenness centrality (0.064) - this node is a cross-community bridge._
- **Are the 26 inferred relationships involving `EventBinding` (e.g. with `EventDialog.BtnOk_Click()` and `Task 2: Модель и хранилище событий`) actually correct?**
  _`EventBinding` has 26 INFERRED edges - model-reasoned connections that need verification._
- **Should `steps` be split into smaller, more focused modules?**
  _Cohesion score 0.13333333333333333 - nodes in this community are weakly interconnected._