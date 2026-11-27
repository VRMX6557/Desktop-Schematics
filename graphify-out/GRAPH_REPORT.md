# Graph Report - Desktop Schematics  (2026-11-27)

## Corpus Check
- 326 files · ~226,428 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 90 file(s) not represented in the graph (top: .exe 30, .dll 27, .conf 8)

## Summary
- 3271 nodes · 6592 edges · 284 communities (160 shown, 124 thin omitted)
- Extraction: 86% EXTRACTED · 14% INFERRED · 0% AMBIGUOUS · INFERRED: 899 edges (avg confidence: 0.92)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `2e5c6761`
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
- ProfileBinding
- List
- ProfileDialog
- DllImport
- История изменений
- ShotViewer
- Scheme
- Tools
- DisplayService
- Dark.xaml
- Light.xaml
- IntPtr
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
- App.StartBackgroundManagers
- ResourceDictionary
- [Setup]
- DesktopCapture.PhysicalMonitorRects
- VoiceSettings
- WaveInStream
- AppSettings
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
- VoiceTriggerService.CapturePhrase
- Дизайн: исправление голосовых команд (этап 49)
- EventDialog.BuildParam
- AGENTS.md — проект Desktop Schematics
- MainWindow.BtnWindowSaveCurrent_Click
- Tasks 4–9: шесть изолированных детекторов (параллельная фаза)
- CheckBox
- [Monitor0]
- Window
- Button
- [Monitor0]
- ComboBox
- Review Focus
- RenameDialog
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
- WindowPickerDialog
- Review Focus
- Профили: компактная кнопка «Применить»
- MainWindow.IconPreview_Click
- Вертикальные разграничители колонок в диалоге «Выбор окон»
- Исправление дефектов диалога «По расписанию» — дизайн
- StackPanel
- Type
- Log.Write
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
- HotkeyBinding
- Дизайн: плотное расположение списков в диалогах
- Verify-Lib.ps1
- EventManager
- Дорожная карта идей — Desktop Schematics
- Review Focus
- EventDialog
- Профили / рабочие режимы — дизайн
- Сводные списки
- Дизайн: отображение поворота монитора на схеме
- Review Focus
- HotkeyStore
- MainTabs
- Дизайн: тёмная тема окна «О программе»
- ComboText
- EventTriggers.IsTrue
- PART_Popup
- EventRecord
- Дизайн: кнопки голосового ввода в диалоге события (этап 50)
- HotkeyDialog.BtnOk_Click
- Program.Main
- WindowEntryDto
- Значки: переименовать «Загрузить» в «Применить» — дизайн
- Дизайн: русский голосовой ввод через Vosk (этап 51)
- Дизайн: polish блока «Повтор» в диалоге «Событие»
- ProcessTrigger
- MonitorRef
- Global Constraints
- Review Focus
- Публикация Desktop Schematics: приватная разработка и выборочные публичные версии
- AppUiSettings
- Публикация Desktop Schematics — инструкция для будущих агентов
- LogBox
- Desktop Schematics
- Профили: предпросмотр схемы по ширине мониторов
- EventDialog.ToggleDictation
- Review Focus
- Review Focus
- Border
- MainWindow.ApplyPendingSettings
- VoiceTriggerService
- Кнопки «Создать» и контекстное меню в «Значках» / «Окнах» — дизайн
- Review Focus
- IconItem
- verify_ui_design_fixes.ps1
- Review Focus
- Голосовые команды — дизайн
- ProfilePreviewCanvas
- Review Focus
- ProfileCompatibility.Check
- Review Focus
- VoiceTriggerService.Stop
- Повтор расписания: порядок, дата и карточки — дизайн
- SpkModel
- Спека: уборка формулировок «Пресет» в интерфейсе
- Кнопки голосового ввода в диалоге события — план реализации
- Review Focus
- DelayLabel
- ForegroundTrigger
- Review Focus
- Дизайн: выбор раскладки окон и событие «Процесс»
- MainWindow.CreateSchemeFromCurrentState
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
- EventStore.Load
- cp
- Профили и предпросмотр: независимость чекбоксов, клик по снимку, снимки значков
- CommonStates
- PART_TextBox
- e
- PART_Calendar
- PART_ContentHost
- WindowItem
- Дизайн: исправление темы popup календаря
- Профили в меню трея — дизайн
- Review Focus
- MainWindow.RenderScheme
- Window

## God Nodes (most connected - your core abstractions)
1. `MainWindow` - 200 edges
2. `Дорожная карта идей — Desktop Schematics` - 124 edges
3. `EventBinding` - 91 edges
4. `Window` - 90 edges
5. `Window` - 60 edges
6. `ShotViewer` - 56 edges
7. `MonitorPresets` - 52 edges
8. `История изменений` - 52 edges
9. `VoiceTriggerService` - 47 edges
10. `WindowLayoutStore` - 47 edges

## Surprising Connections (you probably didn't know these)
- `Task 3: Каркас вычислителя условий и регистрация файлов в csproj` --references--> `EventBinding`  [INFERRED]
  docs/superpowers/plans/2026-11-20-new-event-triggers.md → Desktop Schematics/Events.cs
- `Global Constraints` --references--> `EventBinding`  [INFERRED]
  docs/superpowers/plans/2026-11-24-voice-mic-buttons.md → Desktop Schematics/Events.cs
- `Не-цели` --references--> `EventRecord`  [INFERRED]
  docs/superpowers/specs/2026-11-25-repeat-order-and-cards-design.md → Desktop Schematics/Events.cs
- `Проверки` --references--> `MainWindow`  [INFERRED]
  docs/superpowers/specs/2026-11-25-tray-profiles-design.md → Desktop Schematics/MainWindow.Backup.cs
- `Не-цели / анти-цели` --references--> `RenameDialog`  [INFERRED]
  docs/superpowers/specs/2026-11-22-scheme-picker-design.md → Desktop Schematics/RenameDialog.cs

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **Deferred settings apply flow** — docs_superpowers_plans_2026_11_20_settings_apply_pending_state, docs_superpowers_plans_2026_11_20_settings_apply_has_pending_changes, docs_superpowers_plans_2026_11_20_settings_apply_update_pending_markers, docs_superpowers_plans_2026_11_20_settings_apply_apply_pending_settings, docs_superpowers_plans_2026_11_20_settings_apply_dirty_markers [EXTRACTED 1.00]
- **Hotkey binding application flow** — docs_superpowers_plans_2026_11_19_hotkeys_hotkey_binding, docs_superpowers_plans_2026_11_19_hotkeys_hotkey_store, docs_superpowers_plans_2026_11_19_hotkeys_hotkey_manager, docs_superpowers_specs_2026_11_19_hotkeys_design_apply_preset_in_background, docs_superpowers_plans_2026_11_19_hotkeys_hotkey_dialog [EXTRACTED 1.00]
- **Icon operations in the Presets tab** — docs_superpowers_plans_2026_11_19_icon_buttons_btn_icons_apply, docs_superpowers_specs_2026_11_19_icon_buttons_design_btn_icons_load, docs_superpowers_plans_2026_11_19_icon_buttons_icon_layout_store, docs_superpowers_specs_2026_11_19_icon_buttons_design_icon_sidecars [EXTRACTED 1.00]

## Communities (284 total, 124 thin omitted)

### Community 0 - "CompareShot"
Cohesion: 0.23
Nodes (6): CompareShot, Category, DisplayName, IsEnabled, Name, Path

### Community 1 - "WindowLayoutStore"
Cohesion: 0.09
Nodes (13): WindowLayoutStore, Dir, EnumWindowsProc, MonitorInfo, NativePoint, NativeRect, Path, ShotsDir (+5 more)

### Community 2 - "steps"
Cohesion: 0.13
Nodes (14): runs-on, steps, jobs, build-and-verify, name, on, pull_request, push (+6 more)

### Community 3 - "MainWindow.xaml.cs"
Cohesion: 0.11
Nodes (3): MonitorPresets, D, WaitCondition

### Community 4 - "Model"
Cohesion: 0.22
Nodes (6): Model, Review Focus, Task 1: Vosk P/Invoke-обёртка и нативная библиотека, Task 2: Модель рядом с exe и в установщике, Task 3: Выбор движка по языку приложения, Task 5: Сборка, установщик, проверки, релиз 0.0.14.3b (CLOSED)

### Community 5 - "Hotkey docs: dialog and icons"
Cohesion: 0.08
Nodes (31): FromPreset / None constants, IconCombo, IconLayoutStore.List, verify_hotkey_dialog_two_choices.ps1, BtnIconsApply_Click, DesktopOkLoad, IconLayoutStore, Icon library (IconList) (+23 more)

### Community 6 - "Window"
Cohesion: 0.09
Nodes (36): EventTypeName, HotkeyTooltip, DisplayName, enabled, Info, IsMouseOver, Param, Preset (+28 more)

### Community 7 - "[General]"
Cohesion: 0.09
Nodes (22): AlwaysOnTop, AlwaysOnTopMonitorPreview, AutoRefresh, CopySetMonitorsMode, DrawCursorPreview, HideInactiveMonitors, LoadConfigUseMonitorID, LoadConfigUseSerialNumber (+14 more)

### Community 8 - "ProfileBinding"
Cohesion: 0.15
Nodes (15): BindingProfiles, ProfileBinding, applyIcons, applyScheme, applyWindows, Description, icons, name (+7 more)

### Community 9 - "List"
Cohesion: 0.10
Nodes (12): MonitorInfo, Header, OrientIndex, Summary, MonitorService, StateCheck, CfgMonitor, Этап 5 — Безопасное применение / Undo (+4 more)

### Community 10 - "ProfileDialog"
Cohesion: 0.10
Nodes (18): ApplyIconsCheck, ApplySchemeCheck, ApplyWindowsCheck, CancelButton, IconsList, NameBox, OkButton, SchemeList (+10 more)

### Community 12 - "История изменений"
Cohesion: 0.04
Nodes (48): 0.0.10.1b — 22.11.2026, 0.0.10.2b — 22.11.2026, 0.0.10.3b — 22.11.2026, 0.0.10.4b — 22.11.2026, 0.0.10.5b — 22.11.2026, 0.0.10.6b — 22.11.2026, 0.0.10.7b — 22.11.2026, 0.0.10.8b — 22.11.2026 (+40 more)

### Community 14 - "Scheme"
Cohesion: 0.09
Nodes (27): Scheme, SchemeLayout, SchemeStore, Task 2: Switch scheme consumers from Preset to Scheme, Global Constraints, Review Focus, Scheme Picker Implementation Plan, Task 1: Харнес пикера (RED) (+19 more)

### Community 15 - "Tools"
Cohesion: 0.15
Nodes (10): Tools, Dok, EventsDir, HotkeysDir, Mmt, PresetFilesDir, PresetsDir, SettingsPath (+2 more)

### Community 16 - "DisplayService"
Cohesion: 0.09
Nodes (18): BrightnessInfo, BrightnessKind, DdcCi, None, Wmi, DisplayService, MonitorEnumProc, MonitorInfoEx (+10 more)

### Community 19 - "IntPtr"
Cohesion: 0.12
Nodes (4): Структура, DesktopCapture, EnumMonitorProc, EnumWindowsProc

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

### Community 24 - "App"
Cohesion: 0.06
Nodes (18): Application, App, Task D — Поведение приложения, Global Constraints, Review Focus, Self-Review (заполняется автором плана), Task 1: RED-харнесс и регистрация в агрегаторе, Task 2: Реализация подменю (GREEN) (+10 more)

### Community 25 - "TextBlock"
Cohesion: 0.14
Nodes (15): Description, EventText, HotkeyText, IconDetails, IconPreviewHint, LangLabel, LogLabel, ProfilePreviewCaption (+7 more)

### Community 26 - "BackupService"
Cohesion: 0.11
Nodes (4): BackupService, RollbackItem, Этап 12 — Выборочный экспорт/импорт настроек, Этап 83 — Бэкап перед обновлением версии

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
Cohesion: 0.12
Nodes (16): Grid, EditableMonitor, Global Constraints, Review Focus, Task 1: RED-харнесс проверки связности схемы, Task 2: GREEN — реализация автоисправления, Task 3: Проверки и деплой, Автоматическое восстановление касания мониторов — план реализации (+8 more)

### Community 31 - "[Monitor0]"
Cohesion: 0.15
Nodes (12): BitsPerPixel, DisplayFlags, DisplayFrequency, DisplayOrientation, Height, MonitorID, Name, PositionX (+4 more)

### Community 32 - "Window"
Cohesion: 0.07
Nodes (48): Day1Check, Day2Check, Day3Check, Day4Check, Day5Check, Day6Check, Day7Check, DelayPanel (+40 more)

### Community 33 - "App.StartBackgroundManagers"
Cohesion: 0.27
Nodes (5): Description, EventStore, HistoryPath, Marker, `Events.cs`

### Community 34 - "ResourceDictionary"
Cohesion: 0.24
Nodes (11): DisplayMode, Foreground, HasItems, accent, bd, box, calBd, dpBd (+3 more)

### Community 35 - "[Setup]"
Cohesion: 0.06
Nodes (30): if CurPageID, if CurUninstallStep, english.DesktopIcon, english.ProgramFilesError, russian.DesktopIcon, russian.ProgramFilesError, [Code], [CustomMessages] (+22 more)

### Community 36 - "DesktopCapture.PhysicalMonitorRects"
Cohesion: 0.21
Nodes (8): DesktopRect, Height, Width, DisplayModes, NativeDisplay, DEVMODE, DISPLAY_DEVICE, Этап 21 — Отказ от сторонних утилит

### Community 37 - "VoiceSettings"
Cohesion: 0.23
Nodes (11): VoiceSettings, allowRecording, deviceIndex, language, timeoutMs, VoiceStore, Review Focus, Task 1: Модель, данные и тип события (+3 more)

### Community 38 - "WaveInStream"
Cohesion: 0.08
Nodes (13): WaveInStream, CanRead, CanSeek, CanWrite, GCHeader, Pointer, Length, Position (+5 more)

### Community 39 - "AppSettings"
Cohesion: 0.11
Nodes (17): AppSettings, EffectiveLang, EffectiveTheme, English, Hotkeys, Lang, Theme, Task 13: Главное окно — редактирование, дублирование, карточка, Reload (+9 more)

### Community 40 - "ShotCache"
Cohesion: 0.13
Nodes (13): ShotCache, Count, Global Constraints, Task 1: `ShotCache` и харнес, Общий кэш кадров и освобождение при уходе с вкладки — план реализации, Approaches (обсуждены с пользователем), Constraints, Goals (+5 more)

### Community 42 - "Партия 1 (текущая)"
Cohesion: 0.14
Nodes (13): Значки, Настройки, Окна, Отклонено, Партия 1 (текущая), Партия 2 (не реализуется сейчас), План: реализация одобренных правок полной GUI-проверки (26.11.2026), Порядок работ (+5 more)

### Community 44 - "DimOverlayManager"
Cohesion: 0.14
Nodes (5): DimOverlayManager, MonitorInfoEx, Overlay, Rect, Task 2: Слой искусственного затемнения

### Community 45 - "Дизайн: колонка «События» (вкладка «Сценарии»)"
Cohesion: 0.20
Nodes (9): Анти-цели, Дизайн: колонка «События» (вкладка «Сценарии»), Мои решения (можно поправить), Намерение и почему, Не-цели, Ограничения, Подходы (рассмотрены), Цели (+1 more)

### Community 46 - "Localizer.Apply"
Cohesion: 0.05
Nodes (29): ImportDialog, Selected, EventItemTemplateSelector, CreateTemplate, EntryTemplate, HistoryTemplate, HotkeyCreateMarker, HotkeyItemTemplateSelector (+21 more)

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

### Community 52 - "VoiceTriggerService.CapturePhrase"
Cohesion: 0.26
Nodes (6): Self-review, Task 1: Сервис одноразового диктанта, Global Constraints, Vosk Russian Dictation Implementation Plan, Техническое решение, Жизненный цикл

### Community 53 - "Дизайн: исправление голосовых команд (этап 49)"
Cohesion: 0.17
Nodes (11): 1. Чистые функции (без диска и без UI), 2. Грамматика, 3. Конечный автомат wake-окна, 4. Вызов правил, Дизайн: исправление голосовых команд (этап 49), Причины в текущем коде, Проблема, Решение (подход А) (+3 more)

### Community 54 - "EventDialog.BuildParam"
Cohesion: 0.10
Nodes (20): Global Constraints, Review Focus, Task 1: UI «Простого» и отступы редакторов, Task 2: Локализация новых подписей, Task 3: Полная верификация, Единицы простоя и отступы редакторов — Implementation Plan, Task 12: Диалог правила — типизированные редакторы и задержка, Approaches (+12 more)

### Community 55 - "AGENTS.md — проект Desktop Schematics"
Cohesion: 0.12
Nodes (16): AGENTS.md — проект Desktop Schematics, Визуальные изменения, Жёсткие запреты, Жёсткие запреты, Код и архитектура, Память, Полезные детали, Публикация (+8 more)

### Community 56 - "MainWindow.BtnWindowSaveCurrent_Click"
Cohesion: 0.14
Nodes (5): WindowDataDto, layouts, WindowLayout, Проверка совместимости по мониторам, Решения (приняты пользователем или зафиксированы как мои)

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

### Community 64 - "Review Focus"
Cohesion: 0.25
Nodes (7): Global Constraints, Review Focus, Task A: Сброс ошибки времени и конкретизация сообщения, Task B: Геометрия и контраст разметки, Task C: Тёмная тема календаря и пилюль, Task D: Интеграция и релиз (главный), Исправление дефектов диалога «По расписанию» Implementation Plan

### Community 65 - "RenameDialog"
Cohesion: 0.11
Nodes (15): RenameDialog, Result, Локализация, Монтаж в коде, Намерение, Не делаем, Ограничения / оговорки, Подменю «Значки» (+7 more)

### Community 66 - "EventBinding"
Cohesion: 0.06
Nodes (37): EventBinding, delay, enabled, icons, param, profile, profileIcons, profileMode (+29 more)

### Community 68 - "Подменю «Пресеты» в трее — короткий дизайн"
Cohesion: 0.25
Nodes (7): Намерение, Не делаем, Ограничения, Подменю «Пресеты» в трее — короткий дизайн, Подход, Проверка, Цели

### Community 70 - "PreviewHelper.RenderMonitors"
Cohesion: 0.23
Nodes (6): 0.0.10b — 22.11.2026, PreviewHelper, Review Focus, Task 2: Перевод `PreviewHelper` и `ShotViewer` на общий кэш, Task 4: Проверка и релиз (только после одобрения), Этап 11 — Предпросмотр «до/после» профиля

### Community 71 - "MainWindow"
Cohesion: 0.06
Nodes (12): MainWindow, SelectedEvent, SelectedHotkey, SelectedIcon, ProfileItem, DisplayName, Info, SelectedProfile (+4 more)

### Community 72 - "ListBox"
Cohesion: 0.21
Nodes (8): EventList, HotkeyList, IconList, ProfilePreviewScroll, ProfilesList, WindowList, ListBox, ScrollViewer

### Community 73 - "VoskRecognizer"
Cohesion: 0.13
Nodes (3): VoskDictationEngine, VoskRecognizer, Task 4: Vosk-распознавание и жизненный цикл

### Community 76 - "Global Constraints"
Cohesion: 0.33
Nodes (5): Global Constraints, Profiles Compact Apply Implementation Plan, Task 1: RED-харнес компактной панели, Task 2: GREEN — правка XAML, Task 3: Релиз 0.0.12.11b

### Community 108 - "Window"
Cohesion: 0.17
Nodes (14): ErrorText, IconCombo, ModeCombo, ProfileCombo, ProfileIconsCheck, ProfilePanel, ProfileSchemeCheck, ProfileWindowsCheck (+6 more)

### Community 131 - "WindowPickerDialog"
Cohesion: 0.06
Nodes (31): Monitor, Proc, Selected, Title, WindowEntry, WindowInfo, bd, BtnCancel (+23 more)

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

### Community 149 - "Log.Write"
Cohesion: 0.12
Nodes (7): 0.0.7 beta — 22.11.2026, Log, IconLayoutStore, Dir, ShotsDir, Self-review, Task 3: Освобождение при смене вкладки и перезаписи снимка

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
Nodes (20): UI (`EventDialog.xaml`, `EventDialog.xaml.cs`), Антицели, Архитектура детекции, Вычислитель условий (новый файл `EventTriggers.cs`, добавить в `csproj`), Главное окно (`MainWindow.xaml.cs`), Локализация (`Settings.cs`), Модель (`Events.cs`), Намерение (+12 more)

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
Cohesion: 0.28
Nodes (7): CommandBox, DelayBox, HourCombo, IdleTextBox, MinuteCombo, PowerPercentBox, TextBox

### Community 161 - "Дизайн: отдельная кнопка «Создать» во вкладке «Профили»"
Cohesion: 0.22
Nodes (8): Approaches, Дизайн: отдельная кнопка «Создать» во вкладке «Профили», Намерение, Ограничения, Проверки, Решение, Уточнение пользователя (23.11.2026, «Наоборот, сделай "Профили" как "Значки"», «Да»), Уточнение пользователя (23.11.2026, одобрено «Да»)

### Community 166 - "HotkeyBinding"
Cohesion: 0.11
Nodes (15): HotkeyManager, HotkeyBinding, combo, enabled, icons, profile, profileIcons, profileMode (+7 more)

### Community 168 - "Дизайн: плотное расположение списков в диалогах"
Cohesion: 0.29
Nodes (6): Дизайн: плотное расположение списков в диалогах, Макет, Намерение, Ограничения, Подходы, Решение

### Community 172 - "EventManager"
Cohesion: 0.13
Nodes (10): EventManager, Global Constraints, Review Focus, Task 1: Общий стиль карточки привязки, Task 4: EventManager и общий путь применения, Task 5: Локализация и итоговая проверка, События и карточки сценариев: Implementation Plan, Global Constraints (+2 more)

### Community 173 - "Дорожная карта идей — Desktop Schematics"
Cohesion: 0.02
Nodes (80): Где мы сейчас, Дорожная карта идей — Desktop Schematics, Критерий готовности любого этапа, Принципы приоритизации, Этап 0 — Уборка формулировок и харнес локализации (релиз 0.0.12.11b), Этап 101 — Мягкие тени у всплывающих слоёв, Этап 102 — Семантическая палитра для проверок и ошибок, Этап 103 — Единая типографическая шкала (+72 more)

### Community 174 - "Review Focus"
Cohesion: 0.25
Nodes (7): Global Constraints, Review Focus, Task 1: Харнес визуальных правок (RED), Task 2: XAML-правки, Task 3: GREEN и сборка, Task 4: Релиз 0.0.12.3b, UI Design Fixes Implementation Plan

### Community 176 - "EventDialog"
Cohesion: 0.11
Nodes (6): OnceDatePicker, TimeList, EventDialog, Binding, ListBox, DatePicker

### Community 177 - "Профили / рабочие режимы — дизайн"
Cohesion: 0.22
Nodes (8): Интерфейс, Метки имён, Подход к предпросмотру, Проверки, Профили / рабочие режимы — дизайн, Релиз, Цель, Что не входит

### Community 178 - "Сводные списки"
Cohesion: 0.67
Nodes (3): По порядку, По приоритету (без готовых), Сводные списки

### Community 179 - "Дизайн: отображение поворота монитора на схеме"
Cohesion: 0.22
Nodes (8): Дизайн: отображение поворота монитора на схеме, Намерение и причина, Не-цели и ограничения, Подходы и выбор, Проверка, Решение (как делать), Цели, Что остаётся планировщику

### Community 180 - "Review Focus"
Cohesion: 0.22
Nodes (6): Global Constraints, Review Focus, Task 2: Общий предпросмотр без дублирования, Task 4: DATA-политика и совместимость, Task 5: Релиз `0.0.10b`, Профили Implementation Plan

### Community 181 - "HotkeyStore"
Cohesion: 0.12
Nodes (11): Description, HotkeyStore, Marker, DisplayName, NameMarks, Task 2: Модель и хранилище событий, Task 1: Модель, хранилище и метки имён, Этап 100 — Векторные пиктограммы типов в списках (+3 more)

### Community 184 - "Дизайн: тёмная тема окна «О программе»"
Cohesion: 0.29
Nodes (6): Дизайн: тёмная тема окна «О программе», Намерение, Подходы, Релиз, Решение, Скриншоты и макет

### Community 189 - "EventTriggers.IsTrue"
Cohesion: 0.22
Nodes (5): MonitorTrigger, EventTriggers, PowerTrigger, VoiceTrigger, Этап 17 — Порог заряда при зарядке

### Community 190 - "PART_Popup"
Cohesion: 0.50
Nodes (4): IsSubmenuOpen, PART_Popup, Popup, Popup

### Community 191 - "EventRecord"
Cohesion: 0.10
Nodes (20): EventRecord, Param, Preset, Result, Time, Type, EventStoreData, history (+12 more)

### Community 192 - "Дизайн: кнопки голосового ввода в диалоге события (этап 50)"
Cohesion: 0.17
Nodes (8): WakeWordBox, Где меняется интерфейс, Дизайн: кнопки голосового ввода в диалоге события (этап 50), Запрос, Поведение, Подходы, Тесты, Что не меняется

### Community 193 - "HotkeyDialog.BtnOk_Click"
Cohesion: 0.22
Nodes (4): BtnCancel, BtnOk, PresetCombo, Button

### Community 195 - "WindowEntryDto"
Cohesion: 0.12
Nodes (16): WindowEntryDto, height, maximized, minimized, monitor, path, proc, title (+8 more)

### Community 196 - "Значки: переименовать «Загрузить» в «Применить» — дизайн"
Cohesion: 0.25
Nodes (7): Значки: переименовать «Загрузить» в «Применить» — дизайн, Намерение, Ограничения, Одобренный макет, Подходы, Решение, Что остаётся исполнителю

### Community 199 - "Дизайн: русский голосовой ввод через Vosk (этап 51)"
Cohesion: 0.14
Nodes (13): Выбор движка, Дизайн: русский голосовой ввод через Vosk (этап 51), Запрос, Конструкция, Подходы, Проверки, Релиз, Риски (+5 more)

### Community 200 - "Дизайн: polish блока «Повтор» в диалоге «Событие»"
Cohesion: 0.25
Nodes (7): Дизайн: polish блока «Повтор» в диалоге «Событие», Намерение, Не-цели, Подходы, Решения, Цели, Что остаётся исполнителю

### Community 201 - "ProcessTrigger"
Cohesion: 0.36
Nodes (3): ProcessTrigger, Global Constraints, Окна и событие «Процесс» Implementation Plan

### Community 202 - "MonitorRef"
Cohesion: 0.07
Nodes (27): 0.0.16b — 26.11.2026, MonitorRef, Важные пути, Команды, Оговорки и ловушки, Передача состояния — Desktop Schematics, Правила пользователя (действуют), Публикация (решение 23.11.2026) (+19 more)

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

### Community 212 - "EventDialog.ToggleDictation"
Cohesion: 0.13
Nodes (8): AddTimeButton, BtnCancel, BtnOk, CommandMicButton, WakeWordMicButton, Button, Review Focus, Task 2: Кнопки микрофона в `EventDialog`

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
Cohesion: 0.09
Nodes (20): AutoStart, Global Constraints, Review Focus, Task 1: RED-харнесс и регистрация, Task 2: GREEN — модель, UI, guards, удаление, Task 3: проверки и деплой, Настройки скриншотов Implementation Plan, Global Constraints (+12 more)

### Community 217 - "VoiceTriggerService"
Cohesion: 0.15
Nodes (9): VoiceTriggerService, Instance, IsDictating, IsListening, WaveInCaps, Global Constraints, Self-review, Task 2: Служба распознавания и подключение к EventManager (+1 more)

### Community 218 - "Кнопки «Создать» и контекстное меню в «Значках» / «Окнах» — дизайн"
Cohesion: 0.29
Nodes (6): Кнопки «Создать» и контекстное меню в «Значках» / «Окнах» — дизайн, Намерение, Не-цели, Ограничения, Подходы, Цели

### Community 220 - "Review Focus"
Cohesion: 0.25
Nodes (7): Global Constraints, Review Focus, Task 1: RED-харнес, Task 2: GREEN — XAML вкладки «Профили», Task 3: GREEN — C#-логика, Task 4: Релиз `0.0.14.3b`, Профили и предпросмотр: Implementation Plan

### Community 221 - "IconItem"
Cohesion: 0.50
Nodes (4): IconItem, DisplayName, Name, Saved

### Community 224 - "Review Focus"
Cohesion: 0.22
Nodes (8): Global Constraints, Review Focus, Self-Review, Task 1: RED-харнес совместимости формата, Task 2: помощник нормализации и точки загрузки, Task 3: переименование поля и обновление ожиданий харнесов, Task 4: релиз 0.0.13b и полная проверка, Переименование поля привязок `preset` → `scheme` Implementation Plan

### Community 225 - "Голосовые команды — дизайн"
Cohesion: 0.25
Nodes (7): Голосовые команды — дизайн, Два режима голосового события, Микрофон и настройки, Ограничения и риски, Подходы и почему выбран этот, Цель и зачем, Что остаётся на этап планирования

### Community 226 - "ProfilePreviewCanvas"
Cohesion: 0.50
Nodes (4): ActualWidth, ProfilePreviewCanvas, SchemeCanvas, Canvas

### Community 227 - "Review Focus"
Cohesion: 0.25
Nodes (7): Global Constraints, Repeat order and cards Implementation Plan, Review Focus, Task 1: Короткая дата и тёмный календарь, Task 2: Повтор перед временем, Task 3: Повтор на карточках событий, Task 4: Релиз 0.0.15.3.1b

### Community 228 - "ProfileCompatibility.Check"
Cohesion: 0.14
Nodes (12): CompatibilityResult, ProfileCompatibility, Этап 77 — Подсказка о совместимости схемы, Этап 8 — Автоподбор профиля по мониторам, Валидация, Модель и данные, Подход (вариант 1, выбран пользователем), Привязка профилей к горячим клавишам и событиям — дизайн (+4 more)

### Community 230 - "Review Focus"
Cohesion: 0.29
Nodes (6): Global Constraints, Review Focus, Task 1: RED-проверки подменю «Профили», Task 2: GREEN — локализация, подменю и помощник, Task 3: Релиз 0.0.14.9b (CLOSED), Профили в меню трея Implementation Plan

### Community 231 - "VoiceTriggerService.Stop"
Cohesion: 0.13
Nodes (10): Task 4: Жизненный цикл и интеграция, Global Constraints, Review Focus, Self-review (выполняется автором плана), Task 1: Чистые функции подбора фраз в `Services.Voice.cs`, Task 2: `EventManager.FindVoiceRules` и вызов всех совпадающих правил, Task 3: Конечный автомат wake-окна, грамматика по состоянию и харнес, Исправление голосовых команд (этап 49) — план реализации (+2 more)

### Community 232 - "Повтор расписания: порядок, дата и карточки — дизайн"
Cohesion: 0.29
Nodes (6): Намерение, Не-цели, Повтор расписания: порядок, дата и карточки — дизайн, Подход и ограничения, Цели, Что остаётся исполнителю

### Community 233 - "SpkModel"
Cohesion: 0.09
Nodes (8): Vosk, SpkModel, Vosk, EndpointerMode, DEFAULT, LONG, SHORT, VERY_LONG

### Community 234 - "Спека: уборка формулировок «Пресет» в интерфейсе"
Cohesion: 0.40
Nodes (4): Acceptance, Почему, Спека: уборка формулировок «Пресет» в интерфейсе, Что НЕ меняется

### Community 236 - "Review Focus"
Cohesion: 0.33
Nodes (5): Global Constraints, Review Focus, Task 2: Мгновенная перерисовка и указатель края, Task 3: Полная верификация, Отображение поворота монитора на схеме — план реализации

### Community 239 - "ForegroundTrigger"
Cohesion: 0.24
Nodes (7): ForegroundTrigger, Review Focus, Task 1: Модель и валидация, Task 2: Детектор «Процесс», Task 3: Диалоги, Task 4: Применение раскладки окон, Task 5: Релиз

### Community 241 - "Review Focus"
Cohesion: 0.29
Nodes (6): Global Constraints, Review Focus, Task 3: Применение профиля в горячих клавишах и событиях, Task 4: Обновление устаревшего утверждения плана, версия и релиз 0.0.11b, Task 5: GUI-проверка создания карточек, Привязка профилей к горячим клавишам и событиям Implementation Plan

### Community 243 - "Дизайн: выбор раскладки окон и событие «Процесс»"
Cohesion: 0.29
Nodes (6): Дизайн: выбор раскладки окон и событие «Процесс», Намерение, Ограничения, Подходы, Цели, Что остаётся исполнителю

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

### Community 267 - "EventStore.Load"
Cohesion: 0.24
Nodes (3): EventCreateMarker, Task 3: UI колонки «События» и диалог, UI — вкладка «Сценарии», правая колонка (`MainWindow.xaml` 466-476)

### Community 269 - "Профили и предпросмотр: независимость чекбоксов, клик по снимку, снимки значков"
Cohesion: 0.33
Nodes (5): Намерение, Ограничения и не-цели, Подходы, Профили и предпросмотр: независимость чекбоксов, клик по снимку, снимки значков, Цели

### Community 278 - "WindowItem"
Cohesion: 0.50
Nodes (4): WindowItem, DisplayName, Name, Saved

### Community 285 - "Дизайн: исправление темы popup календаря"
Cohesion: 0.22
Nodes (8): Дизайн: исправление темы popup календаря, Намерение, Не-цели, Ограничения, Подходы, Проверка, Решение, Цели

### Community 286 - "Профили в меню трея — дизайн"
Cohesion: 0.33
Nodes (5): Ограничения, Проверки, Профили в меню трея — дизайн, Решение о применении, Цель

### Community 287 - "Review Focus"
Cohesion: 0.29
Nodes (6): Calendar Popup Theme Fix Implementation Plan, Global Constraints, Review Focus, Task 1: Structural harness for reachable CalendarItem style, Task 2: Move style and fix foreground, Task 3: Release and verification

### Community 288 - "MainWindow.RenderScheme"
Cohesion: 0.09
Nodes (15): 0.0.14.1b — 24.11.2026, Global Constraints, Review Focus, Task 1: RED-харнес привязки зума, Task 2: GREEN — правка `MainWindow.Scheme.cs`, Task 3: Релиз `0.0.13.1b`, Привязка зума схемы к курсору: Implementation Plan, Task 1: Эффективные размеры в отрисовке и масштабе (+7 more)

### Community 296 - "Window"
Cohesion: 0.18
Nodes (7): AboutDialog, About Dialog Dark Theme Implementation Plan, Global Constraints, Review Focus, Task 1: RED-харнес, Task 2: Реализация диалога, Task 3: Релиз 0.0.12.7b

## Knowledge Gaps
- **221 isolated node(s):** `Run`, `DatePicker`, `ListBox`, `Label`, `Binding` (+216 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 1456 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **124 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `MainWindow` connect `MainWindow` to `MainWindow.xaml.cs`, `WindowPickerDialog`, `Window`, `ProfileBinding`, `List`, `MainWindow.IconPreview_Click`, `EventStore.Load`, `ShotViewer`, `Scheme`, `DisplayService`, `Log.Write`, `WindowItem`, `App`, `Loc.T`, `MainWindow.BuildEditorPanel`, `Профили в меню трея — дизайн`, `MainWindow.RenderScheme`, `HotkeyBinding`, `Window`, `Dictionary`, `EventManager`, `EventDialog`, `MainWindow.BtnWindowSaveCurrent_Click`, `ComboText`, `RenameDialog`, `EventBinding`, `PreviewHelper.RenderMonitors`, `MainWindow.ApplyPendingSettings`, `IconItem`, `Review Focus`, `MainWindow.CreateSchemeFromCurrentState`?**
  _High betweenness centrality (0.141) - this node is a cross-community bridge._
- **Are the 12 inferred relationships involving `MainWindow` (e.g. with `App.ShowMain()` and `Task 4: EventManager и общий путь применения`) actually correct?**
  _`MainWindow` has 12 INFERRED edges - model-reasoned connections that need verification._
- **What connects `Run`, `DatePicker`, `ListBox` to the rest of the system?**
  _221 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `WindowLayoutStore` be split into smaller, more focused modules?**
  _Cohesion score 0.09411764705882353 - nodes in this community are weakly interconnected._
- **Why does `Window` connect `Window` to `ProfilePreviewCanvas`, `MainWindow`, `ListBox`, `MainWindow.IconPreview_Click`, `RowDefinition`, `cp`, `StackPanel`, `LogBox`, `MainTabs`, `Border`, `TextBlock`, `CheckBox`, `ComboBox`?**
  _High betweenness centrality (0.058) - this node is a cross-community bridge._
- **Are the 32 inferred relationships involving `EventBinding` (e.g. with `EventDialog.BtnOk_Click()` and `Task 2: Модель и хранилище событий`) actually correct?**
  _`EventBinding` has 32 INFERRED edges - model-reasoned connections that need verification._
- **Should `steps` be split into smaller, more focused modules?**
  _Cohesion score 0.13333333333333333 - nodes in this community are weakly interconnected._