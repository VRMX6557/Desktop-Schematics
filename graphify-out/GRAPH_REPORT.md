# Graph Report - Desktop Schematics  (2026-11-27)

## Corpus Check
- 326 files · ~226,917 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 90 file(s) not represented in the graph (top: .exe 30, .dll 27, .conf 8)

## Summary
- 3274 nodes · 6595 edges · 291 communities (163 shown, 128 thin omitted)
- Extraction: 86% EXTRACTED · 14% INFERRED · 0% AMBIGUOUS · INFERRED: 899 edges (avg confidence: 0.92)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `6038a9c6`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- CompareShot
- WindowLayoutStore
- steps
- MainWindow.xaml.cs
- Model
- Hotkey docs: dialog and icons
- Window
- [General]
- ProfileCompatibility.Check
- List
- Window
- DllImport
- История изменений
- ShotViewer
- Scheme
- Tools
- DisplayService
- Dark.xaml
- Light.xaml
- DesktopCapture
- BindingProfiles.Description
- Hotkey design docs
- Scheme and snap docs
- Дизайн: правки внешнего вида вкладок и диалогов
- Log.Write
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
- VoiceSettings
- IntPtr
- Review Focus
- ShotCache
- run.py
- Партия 1 (текущая)
- DimOverlayManager
- Дизайн: колонка «События» (вкладка «Сценарии»)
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
- EventTriggers.IsTrue
- CheckBox
- [Monitor0]
- Window
- Button
- [Monitor0]
- ComboBox
- Review Focus
- Монтаж в коде
- EventBinding
- Подменю «Пресеты» в трее — короткий дизайн
- PreviewHelper.RenderMonitors
- MainWindow
- ListBox
- VoskRecognizer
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
- ProfileDialog
- BackupManifest
- Review Focus
- Review Focus
- Чекбокс «Запретить создание скриншотов» и кнопка «Удалить скриншоты» — короткий дизайн
- Новые триггеры событий — дизайн
- Loc.T
- Review Focus
- Review Focus
- Идеи для будущего развития Desktop Schematics
- Review Focus
- TextBox
- Дизайн: отдельная кнопка «Создать» во вкладке «Профили»
- HotkeyManager
- Дизайн: плотное расположение списков в диалогах
- Verify-Lib.ps1
- EventManager
- Дорожная карта идей — Desktop Schematics
- Review Focus
- EventDialog
- MonitorRef
- Сводные списки
- Дизайн: отображение поворота монитора на схеме
- Review Focus
- HotkeyBinding
- MainTabs
- Дизайн: тёмная тема окна «О программе»
- WindowPickerDialog
- Tools.WriteTextAtomic
- PART_Popup
- EventRecord
- Дизайн: кнопки голосового ввода в диалоге события (этап 50)
- ProfileBinding
- Профили / рабочие режимы — дизайн
- WindowEntryDto
- Значки: переименовать «Загрузить» в «Применить» — дизайн
- Дизайн: русский голосовой ввод через Vosk (этап 51)
- Дизайн: polish блока «Повтор» в диалоге «Событие»
- WaveInStream
- IconLayoutStore
- Global Constraints
- Review Focus
- Публикация Desktop Schematics: приватная разработка и выборочные публичные версии
- AppUiSettings
- Публикация Desktop Schematics — инструкция для будущих агентов
- LogBox
- Desktop Schematics
- Профили: предпросмотр схемы по ширине мониторов
- HotkeyDialog.BtnOk_Click
- Review Focus
- Review Focus
- Border
- MainWindow.ApplyPendingSettings
- VoiceTriggerService
- Кнопки «Создать» и контекстное меню в «Значках» / «Окнах» — дизайн
- Review Focus
- IconItem
- verify_ui_design_fixes.ps1
- ComboText
- Голосовые команды — дизайн
- ProfilePreviewCanvas
- Review Focus
- ProfileStore.Load
- Независимые типы «Схема / Значки / Окна» и удаление пресета как типа
- Program.Main
- SpkModel
- AppSettings
- EventDialog.ToggleDictation
- Review Focus
- PickerRow
- ForegroundTrigger
- Review Focus
- Подменю «Значки» и «Окна» в меню трея — план реализации
- NameMarks
- Review Focus
- SchemeStore.LoadAll
- Компактная строка режима — дизайн
- Grid
- Toggle
- PART_EditableTextBox
- Review Focus
- PART_Track
- Дизайн: выбор раскладки окон и событие «Процесс»
- Повтор «Один раз» — исправление поля даты (дизайн)
- Compact Mode Row Implementation Plan
- WindowList
- Path
- PART_DisabledVisual
- Четвёртая серия правок интерфейса — дизайн
- OnceDatePicker
- RowDefinition
- ContentPresenter
- Window
- cp
- Профили и предпросмотр: независимость чекбоксов, клик по снимку, снимки значков
- BackupService.BackupExisting
- CommonStates
- PART_TextBox
- e
- PART_Calendar
- PART_ContentHost
- TimeList
- WindowItem
- 0.0.7 beta — 22.11.2026
- Дизайн: исправление темы popup календаря
- Review Focus
- Схема: зум с привязкой к курсору
- About Dialog Dark Theme Implementation Plan

## God Nodes (most connected - your core abstractions)
1. `MainWindow` - 200 edges
2. `Дорожная карта идей — Desktop Schematics` - 124 edges
3. `EventBinding` - 91 edges
4. `Window` - 90 edges
5. `Window` - 60 edges
6. `ShotViewer` - 56 edges
7. `История изменений` - 55 edges
8. `MonitorPresets` - 52 edges
9. `VoiceTriggerService` - 47 edges
10. `WindowLayoutStore` - 47 edges

## Surprising Connections (you probably didn't know these)
- `Task 3: Каркас вычислителя условий и регистрация файлов в csproj` --references--> `EventBinding`  [INFERRED]
  docs/superpowers/plans/2026-11-20-new-event-triggers.md → Desktop Schematics/Events.cs
- `Global Constraints` --references--> `EventBinding`  [INFERRED]
  docs/superpowers/plans/2026-11-24-voice-mic-buttons.md → Desktop Schematics/Events.cs
- `Task 14: История — поле `Param` в записи и дедупликация` --references--> `EventRecord`  [INFERRED]
  docs/superpowers/plans/2026-11-20-new-event-triggers.md → Desktop Schematics/Events.cs
- `0.0.10b — 22.11.2026` --references--> `PreviewHelper`  [INFERRED]
  CHANGELOG.md → Desktop Schematics/PreviewHelper.cs
- `Этап 11 — Предпросмотр «до/после» профиля` --references--> `PreviewHelper`  [INFERRED]
  docs/superpowers/ROADMAP.md → Desktop Schematics/PreviewHelper.cs

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **Deferred settings apply flow** — docs_superpowers_plans_2026_11_20_settings_apply_pending_state, docs_superpowers_plans_2026_11_20_settings_apply_has_pending_changes, docs_superpowers_plans_2026_11_20_settings_apply_update_pending_markers, docs_superpowers_plans_2026_11_20_settings_apply_apply_pending_settings, docs_superpowers_plans_2026_11_20_settings_apply_dirty_markers [EXTRACTED 1.00]
- **Hotkey binding application flow** — docs_superpowers_plans_2026_11_19_hotkeys_hotkey_binding, docs_superpowers_plans_2026_11_19_hotkeys_hotkey_store, docs_superpowers_plans_2026_11_19_hotkeys_hotkey_manager, docs_superpowers_specs_2026_11_19_hotkeys_design_apply_preset_in_background, docs_superpowers_plans_2026_11_19_hotkeys_hotkey_dialog [EXTRACTED 1.00]
- **Icon operations in the Presets tab** — docs_superpowers_plans_2026_11_19_icon_buttons_btn_icons_apply, docs_superpowers_specs_2026_11_19_icon_buttons_design_btn_icons_load, docs_superpowers_plans_2026_11_19_icon_buttons_icon_layout_store, docs_superpowers_specs_2026_11_19_icon_buttons_design_icon_sidecars [EXTRACTED 1.00]

## Communities (291 total, 128 thin omitted)

### Community 0 - "CompareShot"
Cohesion: 0.18
Nodes (7): CompareShot, Category, DisplayName, IsEnabled, Name, Path, Task 2: Общий предпросмотр без дублирования

### Community 1 - "WindowLayoutStore"
Cohesion: 0.08
Nodes (12): WindowDataDto, layouts, WindowLayoutStore, Dir, EnumWindowsProc, MonitorInfo, NativePoint, NativeRect (+4 more)

### Community 2 - "steps"
Cohesion: 0.13
Nodes (14): runs-on, steps, jobs, build-and-verify, name, on, pull_request, push (+6 more)

### Community 3 - "MainWindow.xaml.cs"
Cohesion: 0.11
Nodes (3): MonitorPresets, D, WaitCondition

### Community 4 - "Model"
Cohesion: 0.16
Nodes (8): Model, Global Constraints, Review Focus, Task 1: Vosk P/Invoke-обёртка и нативная библиотека, Task 2: Модель рядом с exe и в установщике, Task 3: Выбор движка по языку приложения, Task 5: Сборка, установщик, проверки, релиз 0.0.14.3b (CLOSED), Vosk Russian Dictation Implementation Plan

### Community 5 - "Hotkey docs: dialog and icons"
Cohesion: 0.08
Nodes (31): FromPreset / None constants, IconCombo, IconLayoutStore.List, verify_hotkey_dialog_two_choices.ps1, BtnIconsApply_Click, DesktopOkLoad, IconLayoutStore, Icon library (IconList) (+23 more)

### Community 6 - "Window"
Cohesion: 0.09
Nodes (36): EventTypeName, HotkeyTooltip, DisplayName, enabled, Info, IsMouseOver, Param, Preset (+28 more)

### Community 7 - "[General]"
Cohesion: 0.09
Nodes (22): AlwaysOnTop, AlwaysOnTopMonitorPreview, AutoRefresh, CopySetMonitorsMode, DrawCursorPreview, HideInactiveMonitors, LoadConfigUseMonitorID, LoadConfigUseSerialNumber (+14 more)

### Community 8 - "ProfileCompatibility.Check"
Cohesion: 0.14
Nodes (12): CompatibilityResult, ProfileCompatibility, Этап 77 — Подсказка о совместимости схемы, Этап 8 — Автоподбор профиля по мониторам, Валидация, Модель и данные, Подход (вариант 1, выбран пользователем), Привязка профилей к горячим клавишам и событиям — дизайн (+4 more)

### Community 9 - "List"
Cohesion: 0.21
Nodes (5): MonitorInfo, Header, OrientIndex, Summary, CfgMonitor

### Community 10 - "Window"
Cohesion: 0.23
Nodes (11): ApplyIconsCheck, ApplySchemeCheck, ApplyWindowsCheck, IconsList, NameBox, SchemeList, Window, WindowsList (+3 more)

### Community 12 - "История изменений"
Cohesion: 0.04
Nodes (52): 0.0.10.1b — 22.11.2026, 0.0.10.2b — 22.11.2026, 0.0.10.3b — 22.11.2026, 0.0.10.4b — 22.11.2026, 0.0.10.5b — 22.11.2026, 0.0.10.6b — 22.11.2026, 0.0.10.7b — 22.11.2026, 0.0.10.8b — 22.11.2026 (+44 more)

### Community 14 - "Scheme"
Cohesion: 0.22
Nodes (11): Scheme, SchemeLayout, SchemeStore, Task 2: Switch scheme consumers from Preset to Scheme, Global Constraints, Scheme Picker Implementation Plan, Task 1: Харнес пикера (RED), Этап 36 — Контекстное меню схемы: переименовать, дублировать, удалить (+3 more)

### Community 15 - "Tools"
Cohesion: 0.10
Nodes (17): Tools, Dok, EventsDir, HotkeysDir, Mmt, PresetFilesDir, PresetsDir, SettingsPath (+9 more)

### Community 16 - "DisplayService"
Cohesion: 0.09
Nodes (14): BrightnessInfo, BrightnessKind, DdcCi, None, Wmi, DisplayService, MonitorEnumProc, MonitorInfoEx (+6 more)

### Community 19 - "DesktopCapture"
Cohesion: 0.10
Nodes (7): Структура, DesktopCapture, DesktopRect, Height, Width, EnumMonitorProc, EnumWindowsProc

### Community 20 - "BindingProfiles.Description"
Cohesion: 0.12
Nodes (15): Task 1: Модель, помощник и обратная совместимость, Global Constraints, Review Focus, Task 1: Отступ пилюль дней недели, Task 2: Профиль в одну строку с режимом, Task 3: Только профиль на карточке, Task 4: Релиз 0.0.15.3b, Вторая партия визуальной полировки — Implementation Plan (+7 more)

### Community 21 - "Hotkey design docs"
Cohesion: 0.25
Nodes (11): AppSettings.Hotkeys, HotkeyBinding, HotkeyDialog, HotkeyManager, HotkeyStore, MOD_NOREPEAT / WM_HOTKEY dedupe, Scenarios tab (Сценарии), app.settings.json hotkeys key (+3 more)

### Community 22 - "Scheme and snap docs"
Cohesion: 0.22
Nodes (11): RenderScheme, SchemeCanvas, Scheme panning, schemePanX / schemePanY, FinishDrag, No gaps / no overlaps invariant, RectFits, SnapToggle (+3 more)

### Community 23 - "Дизайн: правки внешнего вида вкладок и диалогов"
Cohesion: 0.12
Nodes (15): Выравнивание в режиме «Отдельно», Дизайн: правки внешнего вида вкладок и диалогов, Дополнительно — вкладка «Пресеты», Дополнительно — переименование вкладки «Схема», Картинка 1 — вкладка «Профили», Картинка 2 — диалоги «Горячая клавиша» и «Событие», режим «Отдельно», Картинка 3 — диалог «Событие», режим «Профиль», Намерение и причина (+7 more)

### Community 24 - "Log.Write"
Cohesion: 0.09
Nodes (3): Application, App, Этап 82 — Тема высокого контраста

### Community 25 - "TextBlock"
Cohesion: 0.14
Nodes (15): Description, EventText, HotkeyText, IconDetails, IconPreviewHint, LangLabel, LogLabel, ProfilePreviewCaption (+7 more)

### Community 26 - "BackupService"
Cohesion: 0.16
Nodes (3): BackupService, RollbackItem, Этап 12 — Выборочный экспорт/импорт настроек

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
Cohesion: 0.06
Nodes (29): 0.0.14.1b — 24.11.2026, Grid, EditableMonitor, Global Constraints, Review Focus, Task 1: RED-харнесс проверки связности схемы, Task 2: GREEN — реализация автоисправления, Task 3: Проверки и деплой (+21 more)

### Community 31 - "[Monitor0]"
Cohesion: 0.15
Nodes (12): BitsPerPixel, DisplayFlags, DisplayFrequency, DisplayOrientation, Height, MonitorID, Name, PositionX (+4 more)

### Community 32 - "Window"
Cohesion: 0.07
Nodes (50): Day1Check, Day2Check, Day3Check, Day4Check, Day5Check, Day6Check, Day7Check, DelayLabel (+42 more)

### Community 33 - "EventStore"
Cohesion: 0.13
Nodes (13): Description, EventStore, HistoryPath, Marker, EventCreateMarker, Global Constraints, Review Focus, Task 1: Общий стиль карточки привязки (+5 more)

### Community 34 - "ResourceDictionary"
Cohesion: 0.24
Nodes (11): DisplayMode, Foreground, HasItems, accent, bd, box, calBd, dpBd (+3 more)

### Community 35 - "[Setup]"
Cohesion: 0.06
Nodes (30): if CurPageID, if CurUninstallStep, english.DesktopIcon, english.ProgramFilesError, russian.DesktopIcon, russian.ProgramFilesError, [Code], [CustomMessages] (+22 more)

### Community 36 - "DesktopCapture.PhysicalMonitorRects"
Cohesion: 0.22
Nodes (6): DisplayDevices, DisplayModes, NativeDisplay, DEVMODE, DISPLAY_DEVICE, Этап 21 — Отказ от сторонних утилит

### Community 37 - "VoiceSettings"
Cohesion: 0.13
Nodes (16): WaveInCaps, VoiceSettings, allowRecording, deviceIndex, language, timeoutMs, VoiceStore, Global Constraints (+8 more)

### Community 38 - "IntPtr"
Cohesion: 0.17
Nodes (7): PhysicalMonitor, GCHeader, Pointer, WaveInterop, WaveDelegate, WaveFormat, WaveHdr

### Community 39 - "Review Focus"
Cohesion: 0.18
Nodes (10): File ownership (не_crossing), Global Constraints, Review Focus, Task A — Инфраструктура, версия, установщик, тесты, документы, Task B — Локализация, мелочи UX, разбиение ShotViewer, Task C — Backup v2, Task D — Поведение приложения, Task E — Уборка мёртвого кода (+2 more)

### Community 40 - "ShotCache"
Cohesion: 0.13
Nodes (13): ShotCache, Count, Global Constraints, Task 1: `ShotCache` и харнес, Общий кэш кадров и освобождение при уходе с вкладки — план реализации, Approaches (обсуждены с пользователем), Constraints, Goals (+5 more)

### Community 42 - "Партия 1 (текущая)"
Cohesion: 0.14
Nodes (13): Значки, Настройки, Окна, Отклонено, Партия 1 (текущая), Партия 2 (не реализуется сейчас), План: реализация одобренных правок полной GUI-проверки (26.11.2026), Порядок работ (+5 more)

### Community 44 - "DimOverlayManager"
Cohesion: 0.13
Nodes (6): 0.0.16b — 26.11.2026, DimOverlayManager, MonitorInfoEx, Overlay, Rect, Task 2: Слой искусственного затемнения

### Community 45 - "Дизайн: колонка «События» (вкладка «Сценарии»)"
Cohesion: 0.20
Nodes (9): Анти-цели, Дизайн: колонка «События» (вкладка «Сценарии»), Мои решения (можно поправить), Намерение и почему, Не-цели, Ограничения, Подходы (рассмотрены), Цели (+1 more)

### Community 46 - "Localizer.Apply"
Cohesion: 0.07
Nodes (26): EventItemTemplateSelector, CreateTemplate, EntryTemplate, HistoryTemplate, HotkeyCreateMarker, HotkeyItemTemplateSelector, CreateTemplate, EntryTemplate (+18 more)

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
Cohesion: 0.18
Nodes (4): HotkeyDialog, KBDLLHOOKSTRUCT, LowLevelKeyboardProc, Result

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

### Community 57 - "EventTriggers.IsTrue"
Cohesion: 0.15
Nodes (7): IdleTrigger, LASTINPUTINFO, MonitorTrigger, EventTriggers, PowerTrigger, VoiceTrigger, Этап 17 — Порог заряда при зарядке

### Community 58 - "CheckBox"
Cohesion: 0.14
Nodes (14): ApplyIconsCheck, ApplySchemeCheck, ApplyWindowsCheck, PreviewIconsCheck, PreviewSchemeCheck, PreviewWindowsCheck, SettingsAutostart, SettingsBackground (+6 more)

### Community 59 - "[Monitor0]"
Cohesion: 0.05
Nodes (36): BitsPerPixel, DisplayFlags, DisplayFrequency, DisplayOrientation, Height, MonitorID, Name, PositionX (+28 more)

### Community 60 - "Window"
Cohesion: 0.21
Nodes (10): AppPathRow, BuildRow, DeveloperLabel, LogPathRow, ProgramRow, VersionRow, Window, AboutDialog (+2 more)

### Community 61 - "Button"
Cohesion: 0.40
Nodes (5): PART_Button, PART_HeaderButton, PART_NextButton, PART_PreviousButton, Button

### Community 62 - "[Monitor0]"
Cohesion: 0.05
Nodes (36): BitsPerPixel, DisplayFlags, DisplayFrequency, DisplayOrientation, Height, MonitorID, Name, PositionX (+28 more)

### Community 63 - "ComboBox"
Cohesion: 0.40
Nodes (5): SchemePicker, SettingsLangCombo, SettingsThemeCombo, VoiceDeviceCombo, ComboBox

### Community 64 - "Review Focus"
Cohesion: 0.25
Nodes (7): Global Constraints, Review Focus, Task A: Сброс ошибки времени и конкретизация сообщения, Task B: Геометрия и контраст разметки, Task C: Тёмная тема календаря и пилюль, Task D: Интеграция и релиз (главный), Исправление дефектов диалога «По расписанию» Implementation Plan

### Community 65 - "Монтаж в коде"
Cohesion: 0.15
Nodes (12): Локализация, Монтаж в коде, Намерение, Не делаем, Ограничения / оговорки, Подменю «Значки», Подменю «Значки» и «Окна» в меню трея — короткий дизайн, Подменю «Окна» (+4 more)

### Community 66 - "EventBinding"
Cohesion: 0.06
Nodes (37): EventBinding, delay, enabled, icons, param, profile, profileIcons, profileMode (+29 more)

### Community 68 - "Подменю «Пресеты» в трее — короткий дизайн"
Cohesion: 0.25
Nodes (7): Намерение, Не делаем, Ограничения, Подменю «Пресеты» в трее — короткий дизайн, Подход, Проверка, Цели

### Community 70 - "PreviewHelper.RenderMonitors"
Cohesion: 0.32
Nodes (4): PreviewHelper, Review Focus, Task 2: Перевод `PreviewHelper` и `ShotViewer` на общий кэш, Task 4: Проверка и релиз (только после одобрения)

### Community 71 - "MainWindow"
Cohesion: 0.07
Nodes (13): MainWindow, SelectedEvent, SelectedHotkey, SelectedIcon, SelectedProfile, SelectedWindow, SelectedRunInBackground, Ограничения (+5 more)

### Community 72 - "ListBox"
Cohesion: 0.21
Nodes (8): EventList, HotkeyList, IconList, ProfilePreviewScroll, ProfilesList, WindowList, ListBox, ScrollViewer

### Community 73 - "VoskRecognizer"
Cohesion: 0.19
Nodes (3): VoskDictationEngine, VoskRecognizer, Task 4: Vosk-распознавание и жизненный цикл

### Community 76 - "Global Constraints"
Cohesion: 0.33
Nodes (5): Global Constraints, Profiles Compact Apply Implementation Plan, Task 1: RED-харнес компактной панели, Task 2: GREEN — правка XAML, Task 3: Релиз 0.0.12.11b

### Community 108 - "Window"
Cohesion: 0.17
Nodes (14): ErrorText, IconCombo, ModeCombo, ProfileCombo, ProfileIconsCheck, ProfilePanel, ProfileSchemeCheck, ProfileWindowsCheck (+6 more)

### Community 131 - "Window"
Cohesion: 0.13
Nodes (13): Monitor, Proc, Selected, Title, bd, BtnCancel, BtnOk, ModeCombo (+5 more)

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

### Community 149 - "ProfileDialog"
Cohesion: 0.17
Nodes (7): CancelButton, OkButton, ProfileDialog, Chosen, Result, Button, Task 3: Вкладка «Профили», диалог и применение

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
Cohesion: 0.10
Nodes (20): UI (`EventDialog.xaml`, `EventDialog.xaml.cs`), Антицели, Архитектура детекции, Вычислитель условий (новый файл `EventTriggers.cs`, добавить в `csproj`), Главное окно (`MainWindow.xaml.cs`), Локализация (`Settings.cs`), Менеджер (`Events.cs`, `EventManager`), Намерение (+12 more)

### Community 155 - "Loc.T"
Cohesion: 0.06
Nodes (11): PickerCreateText, Loc, Task 2: Реализация подменю (GREEN), Task 2: Реализация диалога, UI — вкладка «Сценарии», правая колонка (`MainWindow.xaml` 466-476), Решения, Acceptance, Почему (+3 more)

### Community 156 - "Review Focus"
Cohesion: 0.22
Nodes (8): Global Constraints, Review Focus, Task 1: Харнесы (RED), Task 2: Реализация отдельной кнопки, Task 3: Релиз 0.0.12.8b, Task 4: Ширина колонки 330 и высота кнопки «Создать» (дополнение пользователя), Task 5: Профили как Значки (прямые углы, плотные отступы), Профили: отдельная кнопка «Создать» Implementation Plan

### Community 157 - "Review Focus"
Cohesion: 0.29
Nodes (6): Dialog Spacing Implementation Plan, Global Constraints, Review Focus, Task 1: Харнесы (RED), Task 2: XAML и GREEN, Task 3: Релиз 0.0.12.6b

### Community 158 - "Идеи для будущего развития Desktop Schematics"
Cohesion: 0.33
Nodes (5): 1. Профили / «рабочие режимы» — рекомендуется начать с этого, 2. Безопасное применение / Undo, 3. Умное расписание, 4. Перенос настроек одним файлом, Идеи для будущего развития Desktop Schematics

### Community 159 - "Review Focus"
Cohesion: 0.29
Nodes (6): Global Constraints, Review Focus, Task 1: Разделитель и подсказка, Task 2: Тёмный DatePicker с иконкой календаря, Task 3: Сборка, GUI-перепроверка и релиз 0.0.15.2b, Повтор «Один раз»: исправление поля даты Implementation Plan

### Community 160 - "TextBox"
Cohesion: 0.20
Nodes (8): CommandBox, DelayBox, HourCombo, IdleTextBox, MinuteCombo, PowerPercentBox, WakeWordBox, TextBox

### Community 161 - "Дизайн: отдельная кнопка «Создать» во вкладке «Профили»"
Cohesion: 0.22
Nodes (8): Approaches, Дизайн: отдельная кнопка «Создать» во вкладке «Профили», Намерение, Ограничения, Проверки, Решение, Уточнение пользователя (23.11.2026, «Наоборот, сделай "Профили" как "Значки"», «Да»), Уточнение пользователя (23.11.2026, одобрено «Да»)

### Community 166 - "HotkeyManager"
Cohesion: 0.17
Nodes (8): HotkeyManager, Task 4: EventManager и общий путь применения, Этап 34 — Проверка конфликтов горячих клавиш, Локализация, Модель и хранилище — новый файл `Events.cs`, Общий путь применения, Решение: как это строится, Слушатель событий — новый файл `Events.cs` / `EventManager.cs`

### Community 168 - "Дизайн: плотное расположение списков в диалогах"
Cohesion: 0.29
Nodes (6): Дизайн: плотное расположение списков в диалогах, Макет, Намерение, Ограничения, Подходы, Решение

### Community 172 - "EventManager"
Cohesion: 0.09
Nodes (19): EventManager, Global Constraints, Review Focus, Task 10: Общая верификация фазы детекторов, Task 11: `EventManager` — таймер, состояния, задержка B, гейтирование, Task 13: Главное окно — редактирование, дублирование, карточка, Reload, Task 14: История — поле `Param` в записи и дедупликация, Task 15: Интеграция, полный прогон, деплой (+11 more)

### Community 173 - "Дорожная карта идей — Desktop Schematics"
Cohesion: 0.02
Nodes (90): Где мы сейчас, Дорожная карта идей — Desktop Schematics, Критерий готовности любого этапа, Принципы приоритизации, Этап 0 — Уборка формулировок и харнес локализации (релиз 0.0.12.11b), Этап 101 — Мягкие тени у всплывающих слоёв, Этап 102 — Семантическая палитра для проверок и ошибок, Этап 103 — Единая типографическая шкала (+82 more)

### Community 174 - "Review Focus"
Cohesion: 0.25
Nodes (7): Global Constraints, Review Focus, Task 1: Харнес визуальных правок (RED), Task 2: XAML-правки, Task 3: GREEN и сборка, Task 4: Релиз 0.0.12.3b, UI Design Fixes Implementation Plan

### Community 177 - "MonitorRef"
Cohesion: 0.11
Nodes (17): MonitorRef, Важные пути, Команды, Оговорки и ловушки, Передача состояния — Desktop Schematics, Правила пользователя (действуют), Публикация (решение 23.11.2026), Текущее состояние (+9 more)

### Community 178 - "Сводные списки"
Cohesion: 0.67
Nodes (3): По порядку, По приоритету (без готовых), Сводные списки

### Community 179 - "Дизайн: отображение поворота монитора на схеме"
Cohesion: 0.22
Nodes (8): Дизайн: отображение поворота монитора на схеме, Намерение и причина, Не-цели и ограничения, Подходы и выбор, Проверка, Решение (как делать), Цели, Что остаётся планировщику

### Community 180 - "Review Focus"
Cohesion: 0.33
Nodes (5): Global Constraints, Review Focus, Task 4: DATA-политика и совместимость, Task 5: Релиз `0.0.10b`, Профили Implementation Plan

### Community 181 - "HotkeyBinding"
Cohesion: 0.10
Nodes (16): HotkeyBinding, combo, Description, enabled, icons, profile, profileIcons, profileMode (+8 more)

### Community 184 - "Дизайн: тёмная тема окна «О программе»"
Cohesion: 0.29
Nodes (6): Дизайн: тёмная тема окна «О программе», Намерение, Подходы, Релиз, Решение, Скриншоты и макет

### Community 188 - "WindowPickerDialog"
Cohesion: 0.19
Nodes (7): SelectAllCheck, WindowPickerDialog, AllChecked, Mode, Result, CheckBox, Этап 111 — Счётчик и чипы мониторов в «Выборе окон»

### Community 189 - "Tools.WriteTextAtomic"
Cohesion: 0.18
Nodes (8): Global Constraints, Independent Types (Scheme / Icons / Windows) Implementation Plan, Review Focus, Task 1: Scheme type and SchemeStore, Task 3: Icons independent of presets, Task 4: Presets tab stub, tab order, and Preset removal, Task 5: Compatibility, harnesses, release 0.0.12b, Task 6: GUI verification (after explicit permission)

### Community 190 - "PART_Popup"
Cohesion: 0.50
Nodes (4): IsSubmenuOpen, PART_Popup, Popup, Popup

### Community 191 - "EventRecord"
Cohesion: 0.10
Nodes (15): EventRecord, Param, Preset, Result, Time, Type, EventStoreData, history (+7 more)

### Community 192 - "Дизайн: кнопки голосового ввода в диалоге события (этап 50)"
Cohesion: 0.17
Nodes (9): Review Focus, Task 2: Кнопки микрофона в `EventDialog`, Где меняется интерфейс, Дизайн: кнопки голосового ввода в диалоге события (этап 50), Запрос, Поведение, Подходы, Тесты (+1 more)

### Community 193 - "ProfileBinding"
Cohesion: 0.18
Nodes (11): ProfileItem, DisplayName, Info, ProfileBinding, applyIcons, applyScheme, applyWindows, icons (+3 more)

### Community 194 - "Профили / рабочие режимы — дизайн"
Cohesion: 0.18
Nodes (10): Интерфейс, Метки имён, Модель и данные, Подход к предпросмотру, Проверка совместимости по мониторам, Проверки, Профили / рабочие режимы — дизайн, Релиз (+2 more)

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

### Community 201 - "WaveInStream"
Cohesion: 0.13
Nodes (7): WaveInStream, CanRead, CanSeek, CanWrite, Length, Position, Аудио

### Community 202 - "IconLayoutStore"
Cohesion: 0.16
Nodes (5): IconLayoutStore, Dir, ShotsDir, Self-review, Task 3: Освобождение при смене вкладки и перезаписи снимка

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
Cohesion: 0.16
Nodes (13): AppUiSettings, ForbidScreenshots, Marks, RunInBackground, ShowLog, Global Constraints, Настройки скриншотов Implementation Plan, Этап 105 — Призрак текущего состояния под схемой (+5 more)

### Community 207 - "Публикация Desktop Schematics — инструкция для будущих агентов"
Cohesion: 0.25
Nodes (7): 0. Сначала определить тип публикации, 1. Общие шаги (для обоих типов), 2. Закрытая публикация (CLOSED), 3. Открытая публикация (OPEN), 4. Жёсткие запреты, 5. Ссылки, Публикация Desktop Schematics — инструкция для будущих агентов

### Community 209 - "Desktop Schematics"
Cohesion: 0.25
Nodes (7): Desktop Schematics, Возможности, Лицензия, Проверки, Релизы, Сборка, Установка

### Community 211 - "Профили: предпросмотр схемы по ширине мониторов"
Cohesion: 0.29
Nodes (6): Дополнение: подпись в левом верхнем углу поля (утверждено макетом), Намерение, Ограничения и не-цели, Подходы, Профили: предпросмотр схемы по ширине мониторов, Цели

### Community 212 - "HotkeyDialog.BtnOk_Click"
Cohesion: 0.22
Nodes (4): BtnCancel, BtnOk, PresetCombo, Button

### Community 213 - "Review Focus"
Cohesion: 0.25
Nodes (7): Global Constraints, Review Focus, Task 1: RED-харнес ширины предпросмотра, Task 2: GREEN — масштаб по ширине и прокрутка, Task 3: Релиз `0.0.14.4b`, Task 5: Подпись предпросмотра в левом верхнем углу (дополнение к релизу 0.0.14.4b), Ширина предпросмотра схемы в «Профилях»: Implementation Plan

### Community 214 - "Review Focus"
Cohesion: 0.33
Nodes (5): Global Constraints, Review Focus, Task 1: Публичные документы, лицензия и инструкция публикации, Task 2: Скрипт публикации по allowlist и защита от утечек, Публикация Desktop Schematics (приватная разработка + выборочные публичные версии) Implementation Plan

### Community 215 - "Border"
Cohesion: 0.50
Nodes (4): bd, CardBorder, DetailsBorder, Border

### Community 216 - "MainWindow.ApplyPendingSettings"
Cohesion: 0.07
Nodes (18): AutoStart, Review Focus, Task 1: RED-харнесс и регистрация, Task 2: GREEN — модель, UI, guards, удаление, Task 3: проверки и деплой, Global Constraints, Review Focus, Task 1: RED-харнесс (+10 more)

### Community 217 - "VoiceTriggerService"
Cohesion: 0.12
Nodes (14): VoiceTriggerService, Instance, IsDictating, IsListening, Task 4: Жизненный цикл и интеграция, Task 3: Конечный автомат wake-окна, грамматика по состоянию и харнес, Global Constraints, Self-review (+6 more)

### Community 218 - "Кнопки «Создать» и контекстное меню в «Значках» / «Окнах» — дизайн"
Cohesion: 0.29
Nodes (6): Кнопки «Создать» и контекстное меню в «Значках» / «Окнах» — дизайн, Намерение, Не-цели, Ограничения, Подходы, Цели

### Community 220 - "Review Focus"
Cohesion: 0.25
Nodes (7): Global Constraints, Review Focus, Task 1: RED-харнес, Task 2: GREEN — XAML вкладки «Профили», Task 3: GREEN — C#-логика, Task 4: Релиз `0.0.14.3b`, Профили и предпросмотр: Implementation Plan

### Community 221 - "IconItem"
Cohesion: 0.50
Nodes (4): IconItem, DisplayName, Name, Saved

### Community 225 - "Голосовые команды — дизайн"
Cohesion: 0.25
Nodes (7): Голосовые команды — дизайн, Два режима голосового события, Микрофон и настройки, Ограничения и риски, Подходы и почему выбран этот, Цель и зачем, Что остаётся на этап планирования

### Community 226 - "ProfilePreviewCanvas"
Cohesion: 0.50
Nodes (4): ActualWidth, ProfilePreviewCanvas, SchemeCanvas, Canvas

### Community 227 - "Review Focus"
Cohesion: 0.25
Nodes (7): Global Constraints, Repeat order and cards Implementation Plan, Review Focus, Task 1: Короткая дата и тёмный календарь, Task 2: Повтор перед временем, Task 3: Повтор на карточках событий, Task 4: Релиз 0.0.15.3.1b

### Community 228 - "ProfileStore.Load"
Cohesion: 0.15
Nodes (13): BindingProfiles, Description, ProfileStore, Path, Global Constraints, Review Focus, Task 2: Диалоги — режим, профиль и чекбоксы, Task 3: Применение профиля в горячих клавишах и событиях (+5 more)

### Community 230 - "Независимые типы «Схема / Значки / Окна» и удаление пресета как типа"
Cohesion: 0.22
Nodes (8): Anti-goals (что было бы провалом), Approaches, Constraints, Goals, Intent и why, Non-goals, Независимые типы «Схема / Значки / Окна» и удаление пресета как типа, Решения, принятые при написании документа

### Community 231 - "Program.Main"
Cohesion: 0.16
Nodes (7): Global Constraints, Review Focus, Self-review (выполняется автором плана), Task 1: Чистые функции подбора фраз в `Services.Voice.cs`, Task 2: `EventManager.FindVoiceRules` и вызов всех совпадающих правил, Исправление голосовых команд (этап 49) — план реализации, Program

### Community 233 - "SpkModel"
Cohesion: 0.12
Nodes (7): Vosk, SpkModel, EndpointerMode, DEFAULT, LONG, SHORT, VERY_LONG

### Community 234 - "AppSettings"
Cohesion: 0.31
Nodes (7): AppSettings, EffectiveLang, EffectiveTheme, English, Hotkeys, Lang, Theme

### Community 235 - "EventDialog.ToggleDictation"
Cohesion: 0.16
Nodes (6): AddTimeButton, BtnCancel, BtnOk, CommandMicButton, WakeWordMicButton, Button

### Community 236 - "Review Focus"
Cohesion: 0.33
Nodes (5): Global Constraints, Review Focus, Task 2: Мгновенная перерисовка и указатель края, Task 3: Полная верификация, Отображение поворота монитора на схеме — план реализации

### Community 238 - "PickerRow"
Cohesion: 0.29
Nodes (6): WindowInfo, PickerRow, Monitor, Proc, Selected, Title

### Community 239 - "ForegroundTrigger"
Cohesion: 0.14
Nodes (10): ForegroundTrigger, ProcessTrigger, Global Constraints, Review Focus, Task 1: Модель и валидация, Task 2: Детектор «Процесс», Task 3: Диалоги, Task 4: Применение раскладки окон (+2 more)

### Community 241 - "Review Focus"
Cohesion: 0.29
Nodes (6): Global Constraints, Review Focus, Task 1: RED-проверки подменю «Профили», Task 2: GREEN — локализация, подменю и помощник, Task 3: Релиз 0.0.14.9b (CLOSED), Профили в меню трея Implementation Plan

### Community 242 - "Подменю «Значки» и «Окна» в меню трея — план реализации"
Cohesion: 0.29
Nodes (6): Global Constraints, Review Focus, Self-Review (заполняется автором плана), Task 1: RED-харнесс и регистрация в агрегаторе, Task 3: Интеграция, проверки и деплой, Подменю «Значки» и «Окна» в меню трея — план реализации

### Community 243 - "NameMarks"
Cohesion: 0.24
Nodes (8): DisplayName, NameMarks, Task 2: Модель и хранилище событий, Task 1: Модель, хранилище и метки имён, Этап 100 — Векторные пиктограммы типов в списках, Этап 13 — Поиск и фильтр в списках, Этап 43 — Метка «применено сейчас» в списках, Этап 59 — Иконки вкладок и переходы

### Community 244 - "Review Focus"
Cohesion: 0.29
Nodes (6): Global Constraints, Review Focus, Task 1: RED-харнесс для подменю «Пресеты», Task 2: GREEN — модель, харнесс-помощник и CreateTray, Task 3: Проверки и деплой, Подменю «Пресеты» в трее Implementation Plan

### Community 245 - "SchemeStore.LoadAll"
Cohesion: 0.14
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

### Community 255 - "Дизайн: выбор раскладки окон и событие «Процесс»"
Cohesion: 0.29
Nodes (6): Дизайн: выбор раскладки окон и событие «Процесс», Намерение, Ограничения, Подходы, Цели, Что остаётся исполнителю

### Community 256 - "Повтор «Один раз» — исправление поля даты (дизайн)"
Cohesion: 0.25
Nodes (7): Намерение, Не-цели и анти-цели, Повтор «Один раз» — исправление поля даты (дизайн), Подходы, Решения (приняты), Цели, Что остаётся исполнителю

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

### Community 269 - "Профили и предпросмотр: независимость чекбоксов, клик по снимку, снимки значков"
Cohesion: 0.33
Nodes (5): Намерение, Ограничения и не-цели, Подходы, Профили и предпросмотр: независимость чекбоксов, клик по снимку, снимки значков, Цели

### Community 278 - "WindowItem"
Cohesion: 0.50
Nodes (4): WindowItem, DisplayName, Name, Saved

### Community 285 - "Дизайн: исправление темы popup календаря"
Cohesion: 0.22
Nodes (8): Дизайн: исправление темы popup календаря, Намерение, Не-цели, Ограничения, Подходы, Проверка, Решение, Цели

### Community 287 - "Review Focus"
Cohesion: 0.29
Nodes (6): Calendar Popup Theme Fix Implementation Plan, Global Constraints, Review Focus, Task 1: Structural harness for reachable CalendarItem style, Task 2: Move style and fix foreground, Task 3: Release and verification

### Community 288 - "Схема: зум с привязкой к курсору"
Cohesion: 0.29
Nodes (6): Намерение, Не цели, Ограничения, Подходы, Схема: зум с привязкой к курсору, Цели

### Community 296 - "About Dialog Dark Theme Implementation Plan"
Cohesion: 0.33
Nodes (5): About Dialog Dark Theme Implementation Plan, Global Constraints, Review Focus, Task 1: RED-харнес, Task 3: Релиз 0.0.12.7b

## Knowledge Gaps
- **221 isolated node(s):** `Run`, `DatePicker`, `ListBox`, `Label`, `Binding` (+216 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 1459 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **128 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `MainWindow` connect `MainWindow` to `MainWindow.xaml.cs`, `WindowList`, `Window`, `List`, `MainWindow.IconPreview_Click`, `Window`, `ShotViewer`, `Scheme`, `WindowItem`, `Log.Write`, `Loc.T`, `MainWindow.BuildEditorPanel`, `HotkeyManager`, `Dictionary`, `EventDialog`, `HotkeyBinding`, `ProfileBinding`, `EventBinding`, `PreviewHelper.RenderMonitors`, `IconLayoutStore`, `MainWindow.ApplyPendingSettings`, `IconItem`, `ComboText`, `Review Focus`, `SchemeStore.LoadAll`?**
  _High betweenness centrality (0.147) - this node is a cross-community bridge._
- **Are the 12 inferred relationships involving `MainWindow` (e.g. with `App.ShowMain()` and `Task 4: EventManager и общий путь применения`) actually correct?**
  _`MainWindow` has 12 INFERRED edges - model-reasoned connections that need verification._
- **What connects `Run`, `DatePicker`, `ListBox` to the rest of the system?**
  _221 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `WindowLayoutStore` be split into smaller, more focused modules?**
  _Cohesion score 0.07712765957446809 - nodes in this community are weakly interconnected._
- **Why does `Window` connect `Window` to `ProfilePreviewCanvas`, `MainWindow`, `ListBox`, `MainWindow.IconPreview_Click`, `RowDefinition`, `cp`, `StackPanel`, `LogBox`, `MainTabs`, `Border`, `TextBlock`, `CheckBox`, `ComboBox`?**
  _High betweenness centrality (0.059) - this node is a cross-community bridge._
- **Are the 32 inferred relationships involving `EventBinding` (e.g. with `EventDialog.BtnOk_Click()` and `Task 2: Модель и хранилище событий`) actually correct?**
  _`EventBinding` has 32 INFERRED edges - model-reasoned connections that need verification._
- **Should `steps` be split into smaller, more focused modules?**
  _Cohesion score 0.13333333333333333 - nodes in this community are weakly interconnected._