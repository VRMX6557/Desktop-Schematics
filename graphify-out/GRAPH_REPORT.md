# Graph Report - Desktop Schematics  (2026-11-27)

## Corpus Check
- 326 files · ~227,067 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 90 file(s) not represented in the graph (top: .exe 30, .dll 27, .conf 8)

## Summary
- 3277 nodes · 6598 edges · 286 communities (160 shown, 126 thin omitted)
- Extraction: 86% EXTRACTED · 14% INFERRED · 0% AMBIGUOUS · INFERRED: 899 edges (avg confidence: 0.92)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `8e0b973e`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- BrightnessKind
- IntPtr
- steps
- MainWindow.xaml.cs
- WaveInStream
- Hotkey docs: dialog and icons
- Window
- [General]
- ProfileStore.Load
- WindowPickerDialog
- Window
- DllImport
- История изменений
- ShotViewer
- Scheme
- Tools
- MonitorInfo
- Dark.xaml
- Light.xaml
- DesktopCapture
- BindingProfiles.Description
- Hotkey design docs
- Scheme and snap docs
- Дизайн: правки внешнего вида вкладок и диалогов
- App
- TextBlock
- BackupService
- Deferred settings docs
- Settings tab docs
- [Monitor0]
- MainWindow.BuildEditorPanel
- [Monitor0]
- Window
- EventStore
- ResourceDictionary
- [Setup]
- DesktopCapture.PhysicalMonitorRects
- Task 2: Служба распознавания и подключение к EventManager
- WaveInStream.WaveInStream
- Review Focus
- PreviewHelper.RenderMonitors
- run.py
- Партия 1 (текущая)
- DimOverlayManager
- HotkeyManager
- Localizer.Apply
- Спека: переименование поля привязок `preset` → `scheme`
- Удаление существующих триггеров событий — короткий дизайн
- Решение
- HotkeyDialog
- MonitorService
- Дизайн: исправление голосовых команд (этап 49)
- EventDialog.BuildParam
- AGENTS.md — проект Desktop Schematics
- WindowLayout
- Tasks 4–9: шесть изолированных детекторов (параллельная фаза)
- CheckBox
- [Monitor0]
- Window
- Button
- [Monitor0]
- ComboBox
- EventDialog.ClearTimeError
- Монтаж в коде
- EventBinding
- Подменю «Пресеты» в трее — короткий дизайн
- SelectionChangedEventArgs
- MainWindow
- ListBox
- Tools.NormalizeBindingJson
- Global Constraints
- Src
- Window
- [DesktopOK]
- Window
- Review Focus
- Профили: компактная кнопка «Применить»
- MainWindow.IconPreview_Click
- Вертикальные разграничители колонок в диалоге «Выбор окон»
- Исправление дефектов диалога «По расписанию» — дизайн
- StackPanel
- Type
- ProfileBinding
- BackupManifest
- Review Focus
- Review Focus
- Чекбокс «Запретить создание скриншотов» и кнопка «Удалить скриншоты» — короткий дизайн
- Новые триггеры событий — дизайн
- MainWindow.Warn
- Review Focus
- Review Focus
- Идеи для будущего развития Desktop Schematics
- ProcessTrigger
- TextBox
- Дизайн: отдельная кнопка «Создать» во вкладке «Профили»
- Task 4: EventManager и общий путь применения
- Дизайн: плотное расположение списков в диалогах
- Verify-Lib.ps1
- EventManager
- Дорожная карта идей — Desktop Schematics
- Review Focus
- EventDialog
- MonitorRef
- Сводные списки
- Дизайн: отображение поворота монитора на схеме
- HotkeyStore
- MainTabs
- Дизайн: тёмная тема окна «О программе»
- Loc.T
- Log.Write
- PART_Popup
- EventRecord
- Дизайн: кнопки голосового ввода в диалоге события (этап 50)
- ProfileCompatibility.Check
- Профили / рабочие режимы — дизайн
- WindowEntryDto
- Значки: переименовать «Загрузить» в «Применить» — дизайн
- Дизайн: русский голосовой ввод через Vosk (этап 51)
- Дизайн: polish блока «Повтор» в диалоге «Событие»
- VoiceSettings
- MainWindow.RenderIconPreview
- Global Constraints
- Review Focus
- Публикация Desktop Schematics: приватная разработка и выборочные публичные версии
- AppUiSettings
- Публикация Desktop Schematics — инструкция для будущих агентов
- LogBox
- Desktop Schematics
- Профили: предпросмотр схемы по ширине мониторов
- Дизайн: выбор раскладки окон и событие «Процесс»
- Review Focus
- Review Focus
- Border
- RoutedEventArgs
- VoiceTriggerService.CapturePhrase
- Кнопки «Создать» и контекстное меню в «Значках» / «Окнах» — дизайн
- WindowList
- verify_ui_design_fixes.ps1
- PickerRow
- Голосовые команды — дизайн
- ProfilePreviewCanvas
- Review Focus
- HotkeyBinding
- MonitorService.GetMonitors
- List
- EndpointerMode
- AppSettings
- EventDialog.ToggleDictation
- Review Focus
- Кнопки голосового ввода в диалоге события — план реализации
- ForegroundTrigger
- MonitorEnumProc
- Подменю «Значки» и «Окна» в меню трея — план реализации
- App.StartBackgroundManagers
- App.CreateTray
- SchemeStore.LoadAll
- Компактная строка режима — дизайн
- Grid
- Toggle
- PART_EditableTextBox
- Review Focus
- PART_Track
- Повтор «Один раз» — исправление поля даты (дизайн)
- Compact Mode Row Implementation Plan
- Path
- PART_DisabledVisual
- Четвёртая серия правок интерфейса — дизайн
- RowDefinition
- ContentPresenter
- cp
- Program.Main
- CommonStates
- PART_TextBox
- e
- PART_Calendar
- PART_ContentHost
- 0.0.7 beta — 22.11.2026
- VoiceTriggerService
- Дизайн: исправление темы popup календаря
- Повтор расписания: порядок, дата и карточки — дизайн
- Review Focus
- MainWindow.RenderScheme
- AutoStart.Set

## God Nodes (most connected - your core abstractions)
1. `MainWindow` - 200 edges
2. `Дорожная карта идей — Desktop Schematics` - 124 edges
3. `EventBinding` - 91 edges
4. `Window` - 90 edges
5. `Window` - 60 edges
6. `История изменений` - 58 edges
7. `ShotViewer` - 56 edges
8. `MonitorPresets` - 52 edges
9. `VoiceTriggerService` - 47 edges
10. `WindowLayoutStore` - 47 edges

## Surprising Connections (you probably didn't know these)
- `Task 3: Каркас вычислителя условий и регистрация файлов в csproj` --references--> `EventBinding`  [INFERRED]
  docs/superpowers/plans/2026-11-20-new-event-triggers.md → Desktop Schematics/Events.cs
- `Global Constraints` --references--> `EventBinding`  [INFERRED]
  docs/superpowers/plans/2026-11-24-voice-mic-buttons.md → Desktop Schematics/Events.cs
- `Не-цели` --references--> `EventRecord`  [INFERRED]
  docs/superpowers/specs/2026-11-25-repeat-order-and-cards-design.md → Desktop Schematics/Events.cs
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

## Communities (286 total, 126 thin omitted)

### Community 0 - "BrightnessKind"
Cohesion: 0.15
Nodes (12): BrightnessInfo, BrightnessKind, DdcCi, None, Wmi, Global Constraints, Review Focus, Self-review (+4 more)

### Community 1 - "IntPtr"
Cohesion: 0.12
Nodes (11): WindowInfo, WindowLayoutStore, Dir, EnumWindowsProc, MonitorInfo, NativePoint, NativeRect, Path (+3 more)

### Community 2 - "steps"
Cohesion: 0.13
Nodes (14): runs-on, steps, jobs, build-and-verify, name, on, pull_request, push (+6 more)

### Community 3 - "MainWindow.xaml.cs"
Cohesion: 0.11
Nodes (3): MonitorPresets, D, WaitCondition

### Community 4 - "WaveInStream"
Cohesion: 0.09
Nodes (13): WaveInStream, CanRead, CanSeek, CanWrite, Length, Position, Review Focus, Task 1: Vosk P/Invoke-обёртка и нативная библиотека (+5 more)

### Community 5 - "Hotkey docs: dialog and icons"
Cohesion: 0.08
Nodes (31): FromPreset / None constants, IconCombo, IconLayoutStore.List, verify_hotkey_dialog_two_choices.ps1, BtnIconsApply_Click, DesktopOkLoad, IconLayoutStore, Icon library (IconList) (+23 more)

### Community 6 - "Window"
Cohesion: 0.09
Nodes (36): EventTypeName, HotkeyTooltip, DisplayName, enabled, Info, IsMouseOver, Param, Preset (+28 more)

### Community 7 - "[General]"
Cohesion: 0.09
Nodes (22): AlwaysOnTop, AlwaysOnTopMonitorPreview, AutoRefresh, CopySetMonitorsMode, DrawCursorPreview, HideInactiveMonitors, LoadConfigUseMonitorID, LoadConfigUseSerialNumber (+14 more)

### Community 8 - "ProfileStore.Load"
Cohesion: 0.10
Nodes (18): BindingProfiles, Task 2: Диалоги — режим, профиль и чекбоксы, Global Constraints, Review Focus, Task 1: RED-проверки подменю «Профили», Task 2: GREEN — локализация, подменю и помощник, Task 3: Релиз 0.0.14.9b (CLOSED), Профили в меню трея Implementation Plan (+10 more)

### Community 9 - "WindowPickerDialog"
Cohesion: 0.19
Nodes (7): SelectAllCheck, WindowPickerDialog, AllChecked, Mode, Result, CheckBox, Этап 111 — Счётчик и чипы мониторов в «Выборе окон»

### Community 10 - "Window"
Cohesion: 0.17
Nodes (14): ApplyIconsCheck, ApplySchemeCheck, ApplyWindowsCheck, CancelButton, IconsList, NameBox, OkButton, SchemeList (+6 more)

### Community 11 - "DllImport"
Cohesion: 0.06
Nodes (5): VoskDictationEngine, Model, SpkModel, VoskPINVOKE, VoskRecognizer

### Community 12 - "История изменений"
Cohesion: 0.04
Nodes (54): 0.0.10.1b — 22.11.2026, 0.0.10.2b — 22.11.2026, 0.0.10.3b — 22.11.2026, 0.0.10.4b — 22.11.2026, 0.0.10.5b — 22.11.2026, 0.0.10.6b — 22.11.2026, 0.0.10.7b — 22.11.2026, 0.0.10.8b — 22.11.2026 (+46 more)

### Community 13 - "ShotViewer"
Cohesion: 0.08
Nodes (14): ShotViewer, CompareShot, Category, DisplayName, IsEnabled, Name, Path, Task 4: Проверка и релиз (только после одобрения) (+6 more)

### Community 14 - "Scheme"
Cohesion: 0.13
Nodes (19): Scheme, SchemeLayout, SchemeStore, Task 2: Switch scheme consumers from Preset to Scheme, Global Constraints, Scheme Picker Implementation Plan, Task 1: Харнес пикера (RED), Этап 36 — Контекстное меню схемы: переименовать, дублировать, удалить (+11 more)

### Community 15 - "Tools"
Cohesion: 0.13
Nodes (10): Tools, Dok, EventsDir, HotkeysDir, Mmt, PresetFilesDir, PresetsDir, SettingsPath (+2 more)

### Community 16 - "MonitorInfo"
Cohesion: 0.14
Nodes (9): MonitorInfo, Header, OrientIndex, Summary, DisplayService, PhysicalMonitor, Rect, Task 1: Сервис определения и управления яркостью (+1 more)

### Community 19 - "DesktopCapture"
Cohesion: 0.10
Nodes (7): Структура, DesktopCapture, DesktopRect, Height, Width, EnumMonitorProc, EnumWindowsProc

### Community 20 - "BindingProfiles.Description"
Cohesion: 0.12
Nodes (14): Global Constraints, Review Focus, Task 1: Отступ пилюль дней недели, Task 2: Профиль в одну строку с режимом, Task 3: Только профиль на карточке, Task 4: Релиз 0.0.15.3b, Вторая партия визуальной полировки — Implementation Plan, Этап 37 — Курсивная метка «удалена» в ссылках (+6 more)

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
Cohesion: 0.14
Nodes (3): Application, App, Этап 82 — Тема высокого контраста

### Community 25 - "TextBlock"
Cohesion: 0.14
Nodes (15): Description, EventText, HotkeyText, IconDetails, IconPreviewHint, LangLabel, LogLabel, ProfilePreviewCaption (+7 more)

### Community 26 - "BackupService"
Cohesion: 0.14
Nodes (3): BackupService, RollbackItem, Этап 83 — Бэкап перед обновлением версии

### Community 27 - "Deferred settings docs"
Cohesion: 0.31
Nodes (9): ApplyPendingSettings, BtnSettingsApply, Dirty markers (Accent), HasPendingChanges, Pending settings state, RebuildUiPublic, SettingsThemeCombo / SettingsLangCombo, UpdatePendingMarkers (+1 more)

### Community 28 - "Settings tab docs"
Cohesion: 0.32
Nodes (8): AppUiSettings, Loc.En localization, NameMarks / Marks, RebuildUi tab restoration, ShowLog, app.ui.settings.json, NameMarks, Settings tab (fifth tab)

### Community 29 - "[Monitor0]"
Cohesion: 0.05
Nodes (36): BitsPerPixel, DisplayFlags, DisplayFrequency, DisplayOrientation, Height, MonitorID, Name, PositionX (+28 more)

### Community 30 - "MainWindow.BuildEditorPanel"
Cohesion: 0.10
Nodes (18): WakeWordPanel, Grid, EditableMonitor, MonitorColumn, Global Constraints, Review Focus, Task 1: RED-харнесс проверки связности схемы, Task 2: GREEN — реализация автоисправления (+10 more)

### Community 31 - "[Monitor0]"
Cohesion: 0.15
Nodes (12): BitsPerPixel, DisplayFlags, DisplayFrequency, DisplayOrientation, Height, MonitorID, Name, PositionX (+4 more)

### Community 32 - "Window"
Cohesion: 0.08
Nodes (45): Day1Check, Day2Check, Day3Check, Day4Check, Day5Check, Day6Check, Day7Check, DelayLabel (+37 more)

### Community 33 - "EventStore"
Cohesion: 0.23
Nodes (5): Description, EventStore, HistoryPath, Marker, `Events.cs`

### Community 34 - "ResourceDictionary"
Cohesion: 0.24
Nodes (11): DisplayMode, Foreground, HasItems, accent, bd, box, calBd, dpBd (+3 more)

### Community 35 - "[Setup]"
Cohesion: 0.06
Nodes (30): if CurPageID, if CurUninstallStep, english.DesktopIcon, english.ProgramFilesError, russian.DesktopIcon, russian.ProgramFilesError, [Code], [CustomMessages] (+22 more)

### Community 36 - "DesktopCapture.PhysicalMonitorRects"
Cohesion: 0.28
Nodes (5): DisplayModes, NativeDisplay, DEVMODE, DISPLAY_DEVICE, Этап 21 — Отказ от сторонних утилит

### Community 37 - "Task 2: Служба распознавания и подключение к EventManager"
Cohesion: 0.22
Nodes (8): WaveInCaps, Global Constraints, Review Focus, Self-review, Task 2: Служба распознавания и подключение к EventManager, Task 3: UI — тип события и настройки микрофона, Task 5: DATA-политика, бэкап, харнесы и релиз 0.0.9b, Голосовые команды Implementation Plan

### Community 38 - "WaveInStream.WaveInStream"
Cohesion: 0.16
Nodes (6): GCHeader, Pointer, WaveInterop, WaveDelegate, WaveFormat, WaveHdr

### Community 39 - "Review Focus"
Cohesion: 0.18
Nodes (10): File ownership (не_crossing), Global Constraints, Review Focus, Task A — Инфраструктура, версия, установщик, тесты, документы, Task B — Локализация, мелочи UX, разбиение ShotViewer, Task C — Backup v2, Task D — Поведение приложения, Task E — Уборка мёртвого кода (+2 more)

### Community 40 - "PreviewHelper.RenderMonitors"
Cohesion: 0.10
Nodes (19): 0.0.10b — 22.11.2026, PreviewHelper, ShotCache, Count, Global Constraints, Review Focus, Self-review, Task 1: `ShotCache` и харнес (+11 more)

### Community 42 - "Партия 1 (текущая)"
Cohesion: 0.14
Nodes (13): Значки, Настройки, Окна, Отклонено, Партия 1 (текущая), Партия 2 (не реализуется сейчас), План: реализация одобренных правок полной GUI-проверки (26.11.2026), Порядок работ (+5 more)

### Community 44 - "DimOverlayManager"
Cohesion: 0.12
Nodes (7): DimOverlayManager, MonitorInfoEx, Overlay, Rect, MonitorInfoEx, Task 2: Слой искусственного затемнения, Слой затемнения

### Community 45 - "HotkeyManager"
Cohesion: 0.11
Nodes (15): HotkeyManager, Анти-цели, Дизайн: колонка «События» (вкладка «Сценарии»), Локализация, Модель и хранилище — новый файл `Events.cs`, Мои решения (можно поправить), Намерение и почему, Не-цели (+7 more)

### Community 46 - "Localizer.Apply"
Cohesion: 0.05
Nodes (31): ImportDialog, Selected, EventCreateMarker, EventItemTemplateSelector, CreateTemplate, EntryTemplate, HistoryTemplate, HotkeyCreateMarker (+23 more)

### Community 47 - "Спека: переименование поля привязок `preset` → `scheme`"
Cohesion: 0.12
Nodes (15): EventFile, history, rules, Критерий готовности, Не-цели, Обращения в коде, Ограничения и риски, Подход (+7 more)

### Community 48 - "Удаление существующих триггеров событий — короткий дизайн"
Cohesion: 0.14
Nodes (13): `EventDialog.xaml.cs`, `MainWindow.xaml.cs`, `Settings.cs`, Антицели, Намерение, Не цели, Ограничения, Подходы (+5 more)

### Community 50 - "Решение"
Cohesion: 0.18
Nodes (10): 1. Граница данных, 2. Версия, 3. Свежесть бинарников, 4. Харнессы в репозитории, 5. Локализация и XAML, Намерение, Ограничения, Политика данных и релиз (+2 more)

### Community 51 - "HotkeyDialog"
Cohesion: 0.11
Nodes (6): ComboText, HotkeyDialog, KBDLLHOOKSTRUCT, LowLevelKeyboardProc, Result, TextBox

### Community 52 - "MonitorService"
Cohesion: 0.19
Nodes (3): MonitorService, StateCheck, CfgMonitor

### Community 53 - "Дизайн: исправление голосовых команд (этап 49)"
Cohesion: 0.17
Nodes (11): 1. Чистые функции (без диска и без UI), 2. Грамматика, 3. Конечный автомат wake-окна, 4. Вызов правил, Дизайн: исправление голосовых команд (этап 49), Причины в текущем коде, Проблема, Решение (подход А) (+3 more)

### Community 54 - "EventDialog.BuildParam"
Cohesion: 0.10
Nodes (20): Global Constraints, Review Focus, Task 1: UI «Простого» и отступы редакторов, Task 2: Локализация новых подписей, Task 3: Полная верификация, Единицы простоя и отступы редакторов — Implementation Plan, Task 12: Диалог правила — типизированные редакторы и задержка, Approaches (+12 more)

### Community 55 - "AGENTS.md — проект Desktop Schematics"
Cohesion: 0.12
Nodes (16): AGENTS.md — проект Desktop Schematics, Визуальные изменения, Жёсткие запреты, Жёсткие запреты, Код и архитектура, Память, Полезные детали, Публикация (+8 more)

### Community 56 - "WindowLayout"
Cohesion: 0.22
Nodes (9): WindowEntry, WindowLayout, WindowLayoutDto, mode, name, savedAt, windows, Этап 28 — Состояние окон при сохранении раскладки (+1 more)

### Community 57 - "Tasks 4–9: шесть изолированных детекторов (параллельная фаза)"
Cohesion: 0.16
Nodes (10): IdleTrigger, LASTINPUTINFO, Task 10: Общая верификация фазы детекторов, Task 4: `EventTriggers.Schedule.cs` — расписание, Task 5: `EventTriggers.Idle.cs` — простой, Task 6: `EventTriggers.Power.cs` — питание, Task 7: `EventTriggers.Monitor.cs` — конкретный монитор, Task 8: `EventTriggers.Foreground.cs` — приложение в фокусе (+2 more)

### Community 58 - "CheckBox"
Cohesion: 0.14
Nodes (14): ApplyIconsCheck, ApplySchemeCheck, ApplyWindowsCheck, PreviewIconsCheck, PreviewSchemeCheck, PreviewWindowsCheck, SettingsAutostart, SettingsBackground (+6 more)

### Community 59 - "[Monitor0]"
Cohesion: 0.05
Nodes (36): BitsPerPixel, DisplayFlags, DisplayFrequency, DisplayOrientation, Height, MonitorID, Name, PositionX (+28 more)

### Community 60 - "Window"
Cohesion: 0.23
Nodes (9): AppPathRow, BuildRow, DeveloperLabel, LogPathRow, ProgramRow, VersionRow, Window, TextBlock (+1 more)

### Community 61 - "Button"
Cohesion: 0.40
Nodes (5): PART_Button, PART_HeaderButton, PART_NextButton, PART_PreviousButton, Button

### Community 62 - "[Monitor0]"
Cohesion: 0.05
Nodes (36): BitsPerPixel, DisplayFlags, DisplayFrequency, DisplayOrientation, Height, MonitorID, Name, PositionX (+28 more)

### Community 63 - "ComboBox"
Cohesion: 0.40
Nodes (5): SchemePicker, SettingsLangCombo, SettingsThemeCombo, VoiceDeviceCombo, ComboBox

### Community 64 - "EventDialog.ClearTimeError"
Cohesion: 0.12
Nodes (10): ModeCombo, TimeList, ListBox, Global Constraints, Review Focus, Task A: Сброс ошибки времени и конкретизация сообщения, Task B: Геометрия и контраст разметки, Task C: Тёмная тема календаря и пилюль (+2 more)

### Community 65 - "Монтаж в коде"
Cohesion: 0.17
Nodes (11): Локализация, Монтаж в коде, Намерение, Не делаем, Ограничения / оговорки, Подменю «Значки», Подменю «Значки» и «Окна» в меню трея — короткий дизайн, Подменю «Окна» (+3 more)

### Community 66 - "EventBinding"
Cohesion: 0.06
Nodes (37): EventBinding, delay, enabled, icons, param, profile, profileIcons, profileMode (+29 more)

### Community 68 - "Подменю «Пресеты» в трее — короткий дизайн"
Cohesion: 0.25
Nodes (7): Намерение, Не делаем, Ограничения, Подменю «Пресеты» в трее — короткий дизайн, Подход, Проверка, Цели

### Community 70 - "SelectionChangedEventArgs"
Cohesion: 0.17
Nodes (4): OnceDatePicker, PowerConditionCombo, PowerModeCombo, DatePicker

### Community 71 - "MainWindow"
Cohesion: 0.06
Nodes (14): MainWindow, SelectedEvent, SelectedHotkey, SelectedIcon, SelectedProfile, SelectedWindow, SelectedRunInBackground, Task 3: Освобождение при смене вкладки и перезаписи снимка (+6 more)

### Community 72 - "ListBox"
Cohesion: 0.21
Nodes (8): EventList, HotkeyList, IconList, ProfilePreviewScroll, ProfilesList, WindowList, ListBox, ScrollViewer

### Community 73 - "Tools.NormalizeBindingJson"
Cohesion: 0.18
Nodes (8): Global Constraints, Review Focus, Self-Review, Task 1: RED-харнес совместимости формата, Task 2: помощник нормализации и точки загрузки, Task 3: переименование поля и обновление ожиданий харнесов, Task 4: релиз 0.0.13b и полная проверка, Переименование поля привязок `preset` → `scheme` Implementation Plan

### Community 76 - "Global Constraints"
Cohesion: 0.33
Nodes (5): Global Constraints, Profiles Compact Apply Implementation Plan, Task 1: RED-харнес компактной панели, Task 2: GREEN — правка XAML, Task 3: Релиз 0.0.12.11b

### Community 108 - "Window"
Cohesion: 0.13
Nodes (18): BtnCancel, BtnOk, ErrorText, IconCombo, ModeCombo, PresetCombo, ProfileCombo, ProfileIconsCheck (+10 more)

### Community 131 - "Window"
Cohesion: 0.14
Nodes (12): Monitor, Proc, Selected, Title, bd, BtnCancel, BtnOk, ModeCombo (+4 more)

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

### Community 142 - "Исправление дефектов диалога «По расписанию» — дизайн"
Cohesion: 0.25
Nodes (7): Исправление дефектов диалога «По расписанию» — дизайн, Намерение, Не-цели, Ограничения, Подходы, Цели, Что остаётся исполнителю

### Community 143 - "StackPanel"
Cohesion: 0.40
Nodes (5): DetailsPanel, EditorList, PreviewOnlyPanel, ProfileCard, StackPanel

### Community 149 - "ProfileBinding"
Cohesion: 0.07
Nodes (21): AboutDialog, ProfileItem, DisplayName, Info, ProfileDialog, Chosen, Result, ProfileBinding (+13 more)

### Community 150 - "BackupManifest"
Cohesion: 0.22
Nodes (9): BackupManifest, checksums, created, events, hotkeys, presets, settings, version (+1 more)

### Community 151 - "Review Focus"
Cohesion: 0.25
Nodes (7): Global Constraints, Review Focus, Task 1: RED-харнесы, Task 2: XAML «Значки» и «Окна», Task 3: Обработчики, Task 4: Релиз 0.0.12.9b, Кнопки «Создать» и контекстное меню в «Значках» / «Окнах» Implementation Plan

### Community 152 - "Review Focus"
Cohesion: 0.29
Nodes (6): Global Constraints, [Preset Wording Cleanup] Implementation Plan, Review Focus, Task 1: Харнесы на формулировки (RED), Task 2: Правки live-текста, Task 3: Чистка мёртвых записей

### Community 153 - "Чекбокс «Запретить создание скриншотов» и кнопка «Удалить скриншоты» — короткий дизайн"
Cohesion: 0.22
Nodes (8): Намерение, Не делаем, Оговорки, Подходы, Проверка, Цели, Чекбокс «Запретить создание скриншотов» и кнопка «Удалить скриншоты» — короткий дизайн, Что решил пользователь

### Community 154 - "Новые триггеры событий — дизайн"
Cohesion: 0.09
Nodes (21): UI (`EventDialog.xaml`, `EventDialog.xaml.cs`), Антицели, Архитектура детекции, Вычислитель условий (новый файл `EventTriggers.cs`, добавить в `csproj`), Главное окно (`MainWindow.xaml.cs`), Локализация (`Settings.cs`), Менеджер (`Events.cs`, `EventManager`), Модель (`Events.cs`) (+13 more)

### Community 156 - "Review Focus"
Cohesion: 0.22
Nodes (8): Global Constraints, Review Focus, Task 1: Харнесы (RED), Task 2: Реализация отдельной кнопки, Task 3: Релиз 0.0.12.8b, Task 4: Ширина колонки 330 и высота кнопки «Создать» (дополнение пользователя), Task 5: Профили как Значки (прямые углы, плотные отступы), Профили: отдельная кнопка «Создать» Implementation Plan

### Community 157 - "Review Focus"
Cohesion: 0.29
Nodes (6): Dialog Spacing Implementation Plan, Global Constraints, Review Focus, Task 1: Харнесы (RED), Task 2: XAML и GREEN, Task 3: Релиз 0.0.12.6b

### Community 158 - "Идеи для будущего развития Desktop Schematics"
Cohesion: 0.33
Nodes (5): 1. Профили / «рабочие режимы» — рекомендуется начать с этого, 2. Безопасное применение / Undo, 3. Умное расписание, 4. Перенос настроек одним файлом, Идеи для будущего развития Desktop Schematics

### Community 159 - "ProcessTrigger"
Cohesion: 0.36
Nodes (3): ProcessTrigger, Global Constraints, Окна и событие «Процесс» Implementation Plan

### Community 160 - "TextBox"
Cohesion: 0.28
Nodes (7): CommandBox, DelayBox, HourCombo, IdleTextBox, MinuteCombo, PowerPercentBox, TextBox

### Community 161 - "Дизайн: отдельная кнопка «Создать» во вкладке «Профили»"
Cohesion: 0.22
Nodes (8): Approaches, Дизайн: отдельная кнопка «Создать» во вкладке «Профили», Намерение, Ограничения, Проверки, Решение, Уточнение пользователя (23.11.2026, «Наоборот, сделай "Профили" как "Значки"», «Да»), Уточнение пользователя (23.11.2026, одобрено «Да»)

### Community 166 - "Task 4: EventManager и общий путь применения"
Cohesion: 0.25
Nodes (6): Global Constraints, Review Focus, Task 1: Общий стиль карточки привязки, Task 4: EventManager и общий путь применения, Task 5: Локализация и итоговая проверка, События и карточки сценариев: Implementation Plan

### Community 168 - "Дизайн: плотное расположение списков в диалогах"
Cohesion: 0.29
Nodes (6): Дизайн: плотное расположение списков в диалогах, Макет, Намерение, Ограничения, Подходы, Решение

### Community 172 - "EventManager"
Cohesion: 0.15
Nodes (7): EventManager, MonitorTrigger, EventTriggers, PowerTrigger, VoiceTrigger, Task 11: `EventManager` — таймер, состояния, задержка B, гейтирование, Этап 17 — Порог заряда при зарядке

### Community 173 - "Дорожная карта идей — Desktop Schematics"
Cohesion: 0.02
Nodes (85): Где мы сейчас, Дорожная карта идей — Desktop Schematics, Критерий готовности любого этапа, Принципы приоритизации, Этап 0 — Уборка формулировок и харнес локализации (релиз 0.0.12.11b), Этап 101 — Мягкие тени у всплывающих слоёв, Этап 102 — Семантическая палитра для проверок и ошибок, Этап 103 — Единая типографическая шкала (+77 more)

### Community 174 - "Review Focus"
Cohesion: 0.25
Nodes (7): Global Constraints, Review Focus, Task 1: Харнес визуальных правок (RED), Task 2: XAML-правки, Task 3: GREEN и сборка, Task 4: Релиз 0.0.12.3b, UI Design Fixes Implementation Plan

### Community 176 - "EventDialog"
Cohesion: 0.17
Nodes (4): WakeWordBox, EventDialog, Binding, Поведение

### Community 177 - "MonitorRef"
Cohesion: 0.11
Nodes (18): 0.0.16b — 26.11.2026, MonitorRef, Важные пути, Команды, Оговорки и ловушки, Передача состояния — Desktop Schematics, Правила пользователя (действуют), Публикация (решение 23.11.2026) (+10 more)

### Community 178 - "Сводные списки"
Cohesion: 0.67
Nodes (3): По порядку, По приоритету (без готовых), Сводные списки

### Community 179 - "Дизайн: отображение поворота монитора на схеме"
Cohesion: 0.22
Nodes (8): Дизайн: отображение поворота монитора на схеме, Намерение и причина, Не-цели и ограничения, Подходы и выбор, Проверка, Решение (как делать), Цели, Что остаётся планировщику

### Community 181 - "HotkeyStore"
Cohesion: 0.20
Nodes (3): HotkeyStore, Marker, Этап 34 — Проверка конфликтов горячих клавиш

### Community 184 - "Дизайн: тёмная тема окна «О программе»"
Cohesion: 0.29
Nodes (6): Дизайн: тёмная тема окна «О программе», Намерение, Подходы, Релиз, Решение, Скриншоты и макет

### Community 188 - "Loc.T"
Cohesion: 0.08
Nodes (12): PickerCreateText, WindowDataDto, layouts, Loc, Task 2: Реализация подменю (GREEN), Проверка, Решения, Acceptance (+4 more)

### Community 189 - "Log.Write"
Cohesion: 0.15
Nodes (10): IconLayoutStore, Dir, ShotsDir, Global Constraints, Independent Types (Scheme / Icons / Windows) Implementation Plan, Review Focus, Task 3: Icons independent of presets, Task 4: Presets tab stub, tab order, and Preset removal (+2 more)

### Community 190 - "PART_Popup"
Cohesion: 0.50
Nodes (4): IsSubmenuOpen, PART_Popup, Popup, Popup

### Community 191 - "EventRecord"
Cohesion: 0.10
Nodes (18): EventRecord, Param, Preset, Result, Time, Type, EventStoreData, history (+10 more)

### Community 192 - "Дизайн: кнопки голосового ввода в диалоге события (этап 50)"
Cohesion: 0.29
Nodes (6): Где меняется интерфейс, Дизайн: кнопки голосового ввода в диалоге события (этап 50), Запрос, Подходы, Тесты, Что не меняется

### Community 193 - "ProfileCompatibility.Check"
Cohesion: 0.19
Nodes (8): CompatibilityResult, ProfileCompatibility, Description, ProfileStore, Path, Этап 77 — Подсказка о совместимости схемы, Этап 8 — Автоподбор профиля по мониторам, Модель и данные

### Community 194 - "Профили / рабочие режимы — дизайн"
Cohesion: 0.22
Nodes (8): Интерфейс, Подход к предпросмотру, Проверка совместимости по мониторам, Проверки, Профили / рабочие режимы — дизайн, Релиз, Цель, Что не входит

### Community 195 - "WindowEntryDto"
Cohesion: 0.18
Nodes (11): WindowEntryDto, height, maximized, minimized, monitor, path, proc, title (+3 more)

### Community 196 - "Значки: переименовать «Загрузить» в «Применить» — дизайн"
Cohesion: 0.25
Nodes (7): Значки: переименовать «Загрузить» в «Применить» — дизайн, Намерение, Ограничения, Одобренный макет, Подходы, Решение, Что остаётся исполнителю

### Community 199 - "Дизайн: русский голосовой ввод через Vosk (этап 51)"
Cohesion: 0.14
Nodes (13): Выбор движка, Дизайн: русский голосовой ввод через Vosk (этап 51), Запрос, Конструкция, Подходы, Проверки, Релиз, Риски (+5 more)

### Community 200 - "Дизайн: polish блока «Повтор» в диалоге «Событие»"
Cohesion: 0.25
Nodes (7): Дизайн: polish блока «Повтор» в диалоге «Событие», Намерение, Не-цели, Подходы, Решения, Цели, Что остаётся исполнителю

### Community 201 - "VoiceSettings"
Cohesion: 0.29
Nodes (8): VoiceSettings, allowRecording, deviceIndex, language, timeoutMs, VoiceStore, Task 1: Модель, данные и тип события, Реализация

### Community 202 - "MainWindow.RenderIconPreview"
Cohesion: 0.22
Nodes (7): Global Constraints, Review Focus, Task 1: RED-харнес, Task 2: GREEN — XAML вкладки «Профили», Task 3: GREEN — C#-логика, Task 4: Релиз `0.0.14.3b`, Профили и предпросмотр: Implementation Plan

### Community 203 - "Global Constraints"
Cohesion: 0.33
Nodes (5): Global Constraints, Icon Load to Apply Implementation Plan, Task 1: RED-харнес, Task 2: XAML, Task 3: Релиз

### Community 204 - "Review Focus"
Cohesion: 0.29
Nodes (6): Global Constraints, Review Focus, Task 1: Пилюли дней недели, Task 2: Компактное поле даты с отступом, Task 3: Релиз 0.0.15.2b, Повтор — polish Implementation Plan

### Community 205 - "Публикация Desktop Schematics: приватная разработка и выборочные публичные версии"
Cohesion: 0.20
Nodes (9): Анти-цели, Намерение, Не-цели, Ограничения, Подходы и выбор, Публикация Desktop Schematics: приватная разработка и выборочные публичные версии, Решения (мои, не требовали отдельного вопроса), Цели (+1 more)

### Community 206 - "AppUiSettings"
Cohesion: 0.21
Nodes (11): AppUiSettings, ForbidScreenshots, Marks, RunInBackground, ShowLog, Этап 105 — Призрак текущего состояния под схемой, Этап 115 — Проверка интерфейса скиллом `impeccable`, Этап 41 — Режим «только чтение» (+3 more)

### Community 207 - "Публикация Desktop Schematics — инструкция для будущих агентов"
Cohesion: 0.25
Nodes (7): 0. Сначала определить тип публикации, 1. Общие шаги (для обоих типов), 2. Закрытая публикация (CLOSED), 3. Открытая публикация (OPEN), 4. Жёсткие запреты, 5. Ссылки, Публикация Desktop Schematics — инструкция для будущих агентов

### Community 209 - "Desktop Schematics"
Cohesion: 0.25
Nodes (7): Desktop Schematics, Возможности, Лицензия, Проверки, Релизы, Сборка, Установка

### Community 211 - "Профили: предпросмотр схемы по ширине мониторов"
Cohesion: 0.29
Nodes (6): Дополнение: подпись в левом верхнем углу поля (утверждено макетом), Намерение, Ограничения и не-цели, Подходы, Профили: предпросмотр схемы по ширине мониторов, Цели

### Community 212 - "Дизайн: выбор раскладки окон и событие «Процесс»"
Cohesion: 0.29
Nodes (6): Дизайн: выбор раскладки окон и событие «Процесс», Намерение, Ограничения, Подходы, Цели, Что остаётся исполнителю

### Community 213 - "Review Focus"
Cohesion: 0.25
Nodes (7): Global Constraints, Review Focus, Task 1: RED-харнес ширины предпросмотра, Task 2: GREEN — масштаб по ширине и прокрутка, Task 3: Релиз `0.0.14.4b`, Task 5: Подпись предпросмотра в левом верхнем углу (дополнение к релизу 0.0.14.4b), Ширина предпросмотра схемы в «Профилях»: Implementation Plan

### Community 214 - "Review Focus"
Cohesion: 0.33
Nodes (5): Global Constraints, Review Focus, Task 1: Публичные документы, лицензия и инструкция публикации, Task 2: Скрипт публикации по allowlist и защита от утечек, Публикация Desktop Schematics (приватная разработка + выборочные публичные версии) Implementation Plan

### Community 215 - "Border"
Cohesion: 0.50
Nodes (4): bd, CardBorder, DetailsBorder, Border

### Community 216 - "RoutedEventArgs"
Cohesion: 0.08
Nodes (18): Global Constraints, Review Focus, Task 1: RED-харнесс и регистрация, Task 2: GREEN — модель, UI, guards, удаление, Task 3: проверки и деплой, Настройки скриншотов Implementation Plan, Global Constraints, Review Focus (+10 more)

### Community 217 - "VoiceTriggerService.CapturePhrase"
Cohesion: 0.32
Nodes (6): Self-review, Task 1: Сервис одноразового диктанта, Global Constraints, Vosk Russian Dictation Implementation Plan, Техническое решение, Жизненный цикл

### Community 218 - "Кнопки «Создать» и контекстное меню в «Значках» / «Окнах» — дизайн"
Cohesion: 0.29
Nodes (6): Кнопки «Создать» и контекстное меню в «Значках» / «Окнах» — дизайн, Намерение, Не-цели, Ограничения, Подходы, Цели

### Community 224 - "PickerRow"
Cohesion: 0.33
Nodes (5): PickerRow, Monitor, Proc, Selected, Title

### Community 225 - "Голосовые команды — дизайн"
Cohesion: 0.25
Nodes (7): Голосовые команды — дизайн, Два режима голосового события, Микрофон и настройки, Ограничения и риски, Подходы и почему выбран этот, Цель и зачем, Что остаётся на этап планирования

### Community 226 - "ProfilePreviewCanvas"
Cohesion: 0.50
Nodes (4): ActualWidth, ProfilePreviewCanvas, SchemeCanvas, Canvas

### Community 227 - "Review Focus"
Cohesion: 0.25
Nodes (7): Global Constraints, Repeat order and cards Implementation Plan, Review Focus, Task 1: Короткая дата и тёмный календарь, Task 2: Повтор перед временем, Task 3: Повтор на карточках событий, Task 4: Релиз 0.0.15.3.1b

### Community 228 - "HotkeyBinding"
Cohesion: 0.10
Nodes (20): HotkeyBinding, combo, enabled, icons, profile, profileIcons, profileMode, profileScheme (+12 more)

### Community 230 - "MonitorService.GetMonitors"
Cohesion: 0.20
Nodes (5): Этап 5 — Безопасное применение / Undo, Этап 66 — Тест монитора заливкой цвета, Этап 67 — Пакетная проверка всех схем, Этап 89 — Адаптация раскладки значков под текущие мониторы, Этап 92 — Контроль расхождения с реальными мониторами

### Community 231 - "List"
Cohesion: 0.16
Nodes (6): Global Constraints, Review Focus, Self-review (выполняется автором плана), Task 1: Чистые функции подбора фраз в `Services.Voice.cs`, Task 2: `EventManager.FindVoiceRules` и вызов всех совпадающих правил, Исправление голосовых команд (этап 49) — план реализации

### Community 233 - "EndpointerMode"
Cohesion: 0.11
Nodes (7): Vosk, Vosk, EndpointerMode, DEFAULT, LONG, SHORT, VERY_LONG

### Community 234 - "AppSettings"
Cohesion: 0.31
Nodes (7): AppSettings, EffectiveLang, EffectiveTheme, English, Hotkeys, Lang, Theme

### Community 235 - "EventDialog.ToggleDictation"
Cohesion: 0.13
Nodes (8): AddTimeButton, BtnCancel, BtnOk, CommandMicButton, WakeWordMicButton, Button, Review Focus, Task 2: Кнопки микрофона в `EventDialog`

### Community 236 - "Review Focus"
Cohesion: 0.33
Nodes (5): Global Constraints, Review Focus, Task 2: Мгновенная перерисовка и указатель края, Task 3: Полная верификация, Отображение поворота монитора на схеме — план реализации

### Community 239 - "ForegroundTrigger"
Cohesion: 0.24
Nodes (7): ForegroundTrigger, Review Focus, Task 1: Модель и валидация, Task 2: Детектор «Процесс», Task 3: Диалоги, Task 4: Применение раскладки окон, Task 5: Релиз

### Community 242 - "Подменю «Значки» и «Окна» в меню трея — план реализации"
Cohesion: 0.29
Nodes (6): Global Constraints, Review Focus, Self-Review (заполняется автором плана), Task 1: RED-харнесс и регистрация в агрегаторе, Task 3: Интеграция, проверки и деплой, Подменю «Значки» и «Окна» в меню трея — план реализации

### Community 243 - "App.StartBackgroundManagers"
Cohesion: 0.08
Nodes (24): Description, IconItem, DisplayName, Name, Saved, WindowItem, DisplayName, Name (+16 more)

### Community 244 - "App.CreateTray"
Cohesion: 0.19
Nodes (6): Global Constraints, Review Focus, Task 1: RED-харнесс для подменю «Пресеты», Task 2: GREEN — модель, харнесс-помощник и CreateTray, Task 3: Проверки и деплой, Подменю «Пресеты» в трее Implementation Plan

### Community 245 - "SchemeStore.LoadAll"
Cohesion: 0.13
Nodes (12): RenameDialog, Result, Review Focus, Task 2: XAML, локализация и переименование кнопки, Task 3: Логика пикера, Task 4: Релиз 0.0.12b.1, Дизайн: пикер схем на вкладке «Схема», Как это делается (решённые детали) (+4 more)

### Community 246 - "Компактная строка режима — дизайн"
Cohesion: 0.25
Nodes (7): Компактная строка режима — дизайн, Намерение, Не-цели, Ограничения, Подходы, Цели, Что остаётся исполнителю

### Community 248 - "Grid"
Cohesion: 0.50
Nodes (4): PART_MonthView, PART_Root, PART_YearView, Grid

### Community 249 - "Toggle"
Cohesion: 0.67
Nodes (3): IsDropDownOpen, Toggle, ToggleButton

### Community 251 - "PART_EditableTextBox"
Cohesion: 0.67
Nodes (3): IsReadOnly, PART_EditableTextBox, TextBox

### Community 253 - "Review Focus"
Cohesion: 0.22
Nodes (8): Global Constraints, Review Focus, Task 1: Время в одну строку, Task 2: Тёмный popup календаря, Task 3: Профиль в строке режима, Task 4: Режим повтора в журнале, Task 5: Релиз 0.0.15.5b, UI Polish Batch 3 Implementation Plan

### Community 254 - "PART_Track"
Cohesion: 0.67
Nodes (3): ViewportSize, PART_Track, Track

### Community 256 - "Повтор «Один раз» — исправление поля даты (дизайн)"
Cohesion: 0.11
Nodes (14): RepeatCombo, Global Constraints, Review Focus, Task 1: Разделитель и подсказка, Task 2: Тёмный DatePicker с иконкой календаря, Task 3: Сборка, GUI-перепроверка и релиз 0.0.15.2b, Повтор «Один раз»: исправление поля даты Implementation Plan, Намерение (+6 more)

### Community 258 - "Compact Mode Row Implementation Plan"
Cohesion: 0.33
Nodes (5): Compact Mode Row Implementation Plan, Global Constraints, Review Focus, Task 1: Компактная строка режима, Task 2: Релиз 0.0.15.4b

### Community 260 - "Path"
Cohesion: 0.67
Nodes (3): arrow, chk, Path

### Community 261 - "PART_DisabledVisual"
Cohesion: 0.30
Nodes (5): PART_DisabledVisual, pillText, WatermarkText, TextBlock, Rectangle

### Community 262 - "Четвёртая серия правок интерфейса — дизайн"
Cohesion: 0.25
Nodes (7): Намерение, Не-цели, Ограничения, Подходы, Цели, Четвёртая серия правок интерфейса — дизайн, Что остаётся исполнителю

### Community 265 - "RowDefinition"
Cohesion: 0.67
Nodes (3): LogRow, PreviewRow, RowDefinition

### Community 266 - "ContentPresenter"
Cohesion: 0.50
Nodes (4): ContentSite, cp, hdr, ContentPresenter

### Community 283 - "VoiceTriggerService"
Cohesion: 0.14
Nodes (8): VoiceTriggerService, Instance, IsDictating, IsListening, Task 4: Жизненный цикл и интеграция, Task 3: Конечный автомат wake-окна, грамматика по состоянию и харнес, Этап 114 — Более точный движок распознавания голоса (команды и диктант), Этап 49 — Починить голосовые команды (выполнено)

### Community 285 - "Дизайн: исправление темы popup календаря"
Cohesion: 0.22
Nodes (8): Дизайн: исправление темы popup календаря, Намерение, Не-цели, Ограничения, Подходы, Проверка, Решение, Цели

### Community 286 - "Повтор расписания: порядок, дата и карточки — дизайн"
Cohesion: 0.29
Nodes (6): Намерение, Не-цели, Повтор расписания: порядок, дата и карточки — дизайн, Подход и ограничения, Цели, Что остаётся исполнителю

### Community 287 - "Review Focus"
Cohesion: 0.29
Nodes (6): Calendar Popup Theme Fix Implementation Plan, Global Constraints, Review Focus, Task 1: Structural harness for reachable CalendarItem style, Task 2: Move style and fix foreground, Task 3: Release and verification

### Community 288 - "MainWindow.RenderScheme"
Cohesion: 0.10
Nodes (15): 0.0.14.1b — 24.11.2026, Global Constraints, Review Focus, Task 1: RED-харнес привязки зума, Task 2: GREEN — правка `MainWindow.Scheme.cs`, Task 3: Релиз `0.0.13.1b`, Привязка зума схемы к курсору: Implementation Plan, Task 1: Эффективные размеры в отрисовке и масштабе (+7 more)

## Knowledge Gaps
- **221 isolated node(s):** `Run`, `DatePicker`, `ListBox`, `Label`, `Binding` (+216 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 1462 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **126 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `MainWindow` connect `MainWindow` to `BrightnessKind`, `MainWindow.xaml.cs`, `Window`, `ProfileStore.Load`, `MainWindow.IconPreview_Click`, `ShotViewer`, `Scheme`, `ProfileBinding`, `App`, `MainWindow.Warn`, `MainWindow.BuildEditorPanel`, `MainWindow.RenderScheme`, `Task 4: EventManager и общий путь применения`, `PreviewHelper.RenderMonitors`, `Dictionary`, `EventDialog`, `HotkeyDialog`, `Loc.T`, `Log.Write`, `EventBinding`, `SelectionChangedEventArgs`, `MainWindow.RenderIconPreview`, `RoutedEventArgs`, `WindowList`, `HotkeyBinding`, `List`, `App.StartBackgroundManagers`, `SchemeStore.LoadAll`?**
  _High betweenness centrality (0.143) - this node is a cross-community bridge._
- **Are the 12 inferred relationships involving `MainWindow` (e.g. with `App.ShowMain()` and `Task 4: EventManager и общий путь применения`) actually correct?**
  _`MainWindow` has 12 INFERRED edges - model-reasoned connections that need verification._
- **What connects `Run`, `DatePicker`, `ListBox` to the rest of the system?**
  _221 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `IntPtr` be split into smaller, more focused modules?**
  _Cohesion score 0.12380952380952381 - nodes in this community are weakly interconnected._
- **Why does `EventBinding` connect `EventBinding` to `MainWindow.xaml.cs`, `ProfileStore.Load`, `Program.Main`, `Scheme`, `Новые триггеры событий — дизайн`, `VoiceTriggerService`, `ProcessTrigger`, `EventStore`, `Task 2: Служба распознавания и подключение к EventManager`, `Task 4: EventManager и общий путь применения`, `EventManager`, `HotkeyManager`, `Localizer.Apply`, `Спека: переименование поля привязок `preset` → `scheme``, `EventDialog`, `Дизайн: исправление голосовых команд (этап 49)`, `Tasks 4–9: шесть изолированных детекторов (параллельная фаза)`, `EventRecord`, `MainWindow`, `VoiceSettings`, `Tools.NormalizeBindingJson`, `HotkeyBinding`, `List`, `Кнопки голосового ввода в диалоге события — план реализации`, `ForegroundTrigger`, `App.StartBackgroundManagers`?**
  _High betweenness centrality (0.060) - this node is a cross-community bridge._
- **Are the 32 inferred relationships involving `EventBinding` (e.g. with `EventDialog.BtnOk_Click()` and `Task 2: Модель и хранилище событий`) actually correct?**
  _`EventBinding` has 32 INFERRED edges - model-reasoned connections that need verification._
- **Should `steps` be split into smaller, more focused modules?**
  _Cohesion score 0.13333333333333333 - nodes in this community are weakly interconnected._