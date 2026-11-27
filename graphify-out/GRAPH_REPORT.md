# Graph Report - Desktop Schematics  (2026-11-27)

## Corpus Check
- 325 files · ~225,740 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 90 file(s) not represented in the graph (top: .exe 30, .dll 27, .conf 8)

## Summary
- 3268 nodes · 6588 edges · 278 communities (154 shown, 124 thin omitted)
- Extraction: 86% EXTRACTED · 14% INFERRED · 0% AMBIGUOUS · INFERRED: 897 edges (avg confidence: 0.92)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `578e3d0d`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- CompareShot
- WindowLayoutStore
- steps
- MainWindow.xaml.cs
- Window
- Hotkey docs: dialog and icons
- Window
- [General]
- ProfileBinding
- MonitorService
- Window
- DllImport
- История изменений
- ShotViewer
- Scheme
- Tools
- IntPtr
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
- MainWindow.FinishDrag
- [Monitor0]
- Window
- HotkeyBinding
- ResourceDictionary
- [Setup]
- DesktopCapture.PhysicalMonitorRects
- VoiceSettings
- WaveInStream
- Window
- ShotCache
- run.py
- Партия 1 (текущая)
- Tasks 4–9: шесть изолированных детекторов (параллельная фаза)
- DimOverlayManager
- MonitorService.GetMonitors
- Localizer.Apply
- Window
- Удаление существующих триггеров событий — короткий дизайн
- Решение
- ScheduleTrigger.IsTrue
- CfgMonitor
- Дизайн: исправление голосовых команд (этап 49)
- EventDialog.BuildParam
- AGENTS.md — проект Desktop Schematics
- Review Focus
- CheckBox
- [Monitor0]
- 0.0.7 beta — 22.11.2026
- Button
- [Monitor0]
- ComboBox
- SelectionChangedEventArgs
- Монтаж в коде
- EventBinding
- Подменю «Пресеты» в трее — короткий дизайн
- PreviewHelper.RenderMonitors
- MouseButtonEventArgs
- ListBox
- VoskRecognizer
- Global Constraints
- Src
- HotkeyDialog
- [DesktopOK]
- WindowPickerDialog
- Review Focus
- Профили: компактная кнопка «Применить»
- IconPreviewImage
- Вертикальные разграничители колонок в диалоге «Выбор окон»
- Исправление дефектов диалога «По расписанию» — дизайн
- StackPanel
- ProfilePreviewScroll
- IconLayoutStore
- Review Focus
- Review Focus
- Новые триггеры событий — дизайн
- Loc.T
- Review Focus
- Review Focus
- Идеи для будущего развития Desktop Schematics
- TextBox
- Дизайн: отдельная кнопка «Создать» во вкладке «Профили»
- HotkeyDialog.BtnOk_Click
- Дизайн: плотное расположение списков в диалогах
- Verify-Lib.ps1
- EventManager
- Дорожная карта идей — Desktop Schematics
- Review Focus
- EventDialog
- Профили / рабочие режимы — дизайн
- Сводные списки
- Дизайн: отображение поворота монитора на схеме
- DesktopCapture.PathOf
- NameMarks
- MainTabs
- Дизайн: тёмная тема окна «О программе»
- PART_Popup
- EventRecord
- Дизайн: кнопки голосового ввода в диалоге события (этап 50)
- Review Focus
- WindowEntryDto
- Значки: переименовать «Загрузить» в «Применить» — дизайн
- Дизайн: колонка «События» (вкладка «Сценарии»)
- Дизайн: русский голосовой ввод через Vosk (этап 51)
- Дизайн: polish блока «Повтор» в диалоге «Событие»
- ProfileDialog
- MonitorRef
- Global Constraints
- Review Focus
- Публикация Desktop Schematics: приватная разработка и выборочные публичные версии
- AppUiSettings
- Публикация Desktop Schematics — инструкция для будущих агентов
- LogBox
- Desktop Schematics
- Спека: переименование поля привязок `preset` → `scheme`
- Профили: предпросмотр схемы по ширине мониторов
- EventDialog.ToggleDictation
- Review Focus
- Review Focus
- ComboText
- MainWindow.ApplyPendingSettings
- VoiceTriggerService
- Кнопки «Создать» и контекстное меню в «Значках» / «Окнах» — дизайн
- Review Focus
- verify_ui_design_fixes.ps1
- Review Focus
- ProfilePreviewCanvas
- Review Focus
- ProfileCompatibility.Check
- Program.Main
- List
- Model
- Независимые типы «Схема / Значки / Окна» и удаление пресета как типа
- Review Focus
- EventTriggers.IsTrue
- BindingProfiles.Validate
- Дизайн: выбор раскладки окон и событие «Процесс»
- Дизайн: пикер схем на вкладке «Схема»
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
- MainWindow
- cp
- Профили и предпросмотр: независимость чекбоксов, клик по снимку, снимки значков
- CommonStates
- PART_TextBox
- e
- PART_Calendar
- PART_ContentHost
- Подменю «Значки» и «Окна» в меню трея — план реализации
- WindowItem
- Review Focus
- Дизайн: исправление темы popup календаря
- ProfileStore.Load
- Review Focus
- MainWindow.RenderScheme
- MainWindow.BuildEditorPanel
- About Dialog Dark Theme Implementation Plan

## God Nodes (most connected - your core abstractions)
1. `MainWindow` - 200 edges
2. `Дорожная карта идей — Desktop Schematics` - 124 edges
3. `EventBinding` - 91 edges
4. `Window` - 90 edges
5. `Window` - 60 edges
6. `ShotViewer` - 56 edges
7. `MonitorPresets` - 52 edges
8. `История изменений` - 50 edges
9. `VoiceTriggerService` - 47 edges
10. `WindowLayoutStore` - 47 edges

## Surprising Connections (you probably didn't know these)
- `Task 3: Каркас вычислителя условий и регистрация файлов в csproj` --references--> `EventBinding`  [INFERRED]
  docs/superpowers/plans/2026-11-20-new-event-triggers.md → Desktop Schematics/Events.cs
- `Global Constraints` --references--> `EventBinding`  [INFERRED]
  docs/superpowers/plans/2026-11-24-voice-mic-buttons.md → Desktop Schematics/Events.cs
- `Данные` --references--> `EventBinding`  [INFERRED]
  docs/superpowers/specs/2026-11-25-smart-schedule-design.md → Desktop Schematics/Events.cs
- `Цели и границы` --references--> `EventBinding`  [INFERRED]
  docs/superpowers/specs/2026-11-25-smart-schedule-design.md → Desktop Schematics/Events.cs
- `Task 14: История — поле `Param` в записи и дедупликация` --references--> `EventRecord`  [INFERRED]
  docs/superpowers/plans/2026-11-20-new-event-triggers.md → Desktop Schematics/Events.cs

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **Deferred settings apply flow** — docs_superpowers_plans_2026_11_20_settings_apply_pending_state, docs_superpowers_plans_2026_11_20_settings_apply_has_pending_changes, docs_superpowers_plans_2026_11_20_settings_apply_update_pending_markers, docs_superpowers_plans_2026_11_20_settings_apply_apply_pending_settings, docs_superpowers_plans_2026_11_20_settings_apply_dirty_markers [EXTRACTED 1.00]
- **Hotkey binding application flow** — docs_superpowers_plans_2026_11_19_hotkeys_hotkey_binding, docs_superpowers_plans_2026_11_19_hotkeys_hotkey_store, docs_superpowers_plans_2026_11_19_hotkeys_hotkey_manager, docs_superpowers_specs_2026_11_19_hotkeys_design_apply_preset_in_background, docs_superpowers_plans_2026_11_19_hotkeys_hotkey_dialog [EXTRACTED 1.00]
- **Icon operations in the Presets tab** — docs_superpowers_plans_2026_11_19_icon_buttons_btn_icons_apply, docs_superpowers_specs_2026_11_19_icon_buttons_design_btn_icons_load, docs_superpowers_plans_2026_11_19_icon_buttons_icon_layout_store, docs_superpowers_specs_2026_11_19_icon_buttons_design_icon_sidecars [EXTRACTED 1.00]

## Communities (278 total, 124 thin omitted)

### Community 0 - "CompareShot"
Cohesion: 0.15
Nodes (7): CompareShot, Category, DisplayName, IsEnabled, Name, Path, Этап 113 — Сравнение «Снимок / Сейчас» разделителем

### Community 1 - "WindowLayoutStore"
Cohesion: 0.07
Nodes (14): WindowDataDto, layouts, WindowLayoutStore, Dir, EnumWindowsProc, MonitorInfo, NativePoint, NativeRect (+6 more)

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
Nodes (36): EventTypeName, HotkeyTooltip, DisplayName, enabled, Info, IsMouseOver, Param, Preset (+28 more)

### Community 7 - "[General]"
Cohesion: 0.09
Nodes (22): AlwaysOnTop, AlwaysOnTopMonitorPreview, AutoRefresh, CopySetMonitorsMode, DrawCursorPreview, HideInactiveMonitors, LoadConfigUseMonitorID, LoadConfigUseSerialNumber (+14 more)

### Community 8 - "ProfileBinding"
Cohesion: 0.18
Nodes (12): ProfileBinding, applyIcons, applyScheme, applyWindows, Description, icons, name, scheme (+4 more)

### Community 10 - "Window"
Cohesion: 0.17
Nodes (14): ApplyIconsCheck, ApplySchemeCheck, ApplyWindowsCheck, CancelButton, IconsList, NameBox, OkButton, SchemeList (+6 more)

### Community 12 - "История изменений"
Cohesion: 0.04
Nodes (47): 0.0.10.1b — 22.11.2026, 0.0.10.2b — 22.11.2026, 0.0.10.3b — 22.11.2026, 0.0.10.4b — 22.11.2026, 0.0.10.5b — 22.11.2026, 0.0.10.6b — 22.11.2026, 0.0.10.7b — 22.11.2026, 0.0.10.8b — 22.11.2026 (+39 more)

### Community 14 - "Scheme"
Cohesion: 0.14
Nodes (16): Scheme, SchemeLayout, SchemeStore, Task 2: Switch scheme consumers from Preset to Scheme, Global Constraints, Review Focus, Scheme Picker Implementation Plan, Task 1: Харнес пикера (RED) (+8 more)

### Community 15 - "Tools"
Cohesion: 0.10
Nodes (16): Tools, Dok, EventsDir, HotkeysDir, Mmt, PresetFilesDir, PresetsDir, SettingsPath (+8 more)

### Community 16 - "IntPtr"
Cohesion: 0.11
Nodes (16): MonitorInfo, Header, OrientIndex, Summary, BrightnessInfo, BrightnessKind, DdcCi, None (+8 more)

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

### Community 24 - "Log.Write"
Cohesion: 0.07
Nodes (8): Application, App, AutoStart, Task 4: Применение значений и очистка слоёв, Task 1: `ShotCache` и харнес, Кандидаты (обсудить перед включением в последовательности), Этап 82 — Тема высокого контраста, Решение о применении

### Community 25 - "TextBlock"
Cohesion: 0.14
Nodes (15): Description, EventText, HotkeyText, IconDetails, IconPreviewHint, LangLabel, LogLabel, ProfilePreviewCaption (+7 more)

### Community 26 - "BackupService"
Cohesion: 0.05
Nodes (25): EventTypeNameConverter, HotkeyTooltipConverter, BackupService, BackupManifest, checksums, created, events, hotkeys (+17 more)

### Community 27 - "Deferred settings docs"
Cohesion: 0.31
Nodes (9): ApplyPendingSettings, BtnSettingsApply, Dirty markers (Accent), HasPendingChanges, Pending settings state, RebuildUiPublic, SettingsThemeCombo / SettingsLangCombo, UpdatePendingMarkers (+1 more)

### Community 28 - "Settings tab docs"
Cohesion: 0.32
Nodes (8): AppUiSettings, Loc.En localization, NameMarks / Marks, RebuildUi tab restoration, ShowLog, app.ui.settings.json, NameMarks, Settings tab (fifth tab)

### Community 29 - "[Monitor0]"
Cohesion: 0.05
Nodes (36): BitsPerPixel, DisplayFlags, DisplayFrequency, DisplayOrientation, Height, MonitorID, Name, PositionX (+28 more)

### Community 30 - "MainWindow.FinishDrag"
Cohesion: 0.12
Nodes (13): Global Constraints, Review Focus, Task 1: RED-харнесс проверки связности схемы, Task 2: GREEN — реализация автоисправления, Task 3: Проверки и деплой, Автоматическое восстановление касания мониторов — план реализации, Автоматическое восстановление касания мониторов — короткий дизайн, Намерение (+5 more)

### Community 31 - "[Monitor0]"
Cohesion: 0.15
Nodes (12): BitsPerPixel, DisplayFlags, DisplayFrequency, DisplayOrientation, Height, MonitorID, Name, PositionX (+4 more)

### Community 32 - "Window"
Cohesion: 0.07
Nodes (47): Day1Check, Day2Check, Day3Check, Day4Check, Day5Check, Day6Check, Day7Check, DelayLabel (+39 more)

### Community 33 - "HotkeyBinding"
Cohesion: 0.10
Nodes (16): HotkeyBinding, combo, Description, enabled, icons, profile, profileIcons, profileMode (+8 more)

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
Cohesion: 0.09
Nodes (23): WaveInCaps, VoiceSettings, allowRecording, deviceIndex, language, timeoutMs, VoiceStore, Global Constraints (+15 more)

### Community 38 - "WaveInStream"
Cohesion: 0.08
Nodes (13): WaveInStream, CanRead, CanSeek, CanWrite, GCHeader, Pointer, Length, Position (+5 more)

### Community 39 - "Window"
Cohesion: 0.17
Nodes (14): ErrorText, IconCombo, ModeCombo, ProfileCombo, ProfileIconsCheck, ProfilePanel, ProfileSchemeCheck, ProfileWindowsCheck (+6 more)

### Community 40 - "ShotCache"
Cohesion: 0.15
Nodes (10): ShotCache, Count, Approaches (обсуждены с пользователем), Constraints, Goals, Intent / why, Non-goals / anti-goals, Выбранное решение (как) (+2 more)

### Community 42 - "Партия 1 (текущая)"
Cohesion: 0.14
Nodes (13): Значки, Настройки, Окна, Отклонено, Партия 1 (текущая), Партия 2 (не реализуется сейчас), План: реализация одобренных правок полной GUI-проверки (26.11.2026), Порядок работ (+5 more)

### Community 43 - "Tasks 4–9: шесть изолированных детекторов (параллельная фаза)"
Cohesion: 0.16
Nodes (10): IdleTrigger, LASTINPUTINFO, Task 10: Общая верификация фазы детекторов, Task 4: `EventTriggers.Schedule.cs` — расписание, Task 5: `EventTriggers.Idle.cs` — простой, Task 6: `EventTriggers.Power.cs` — питание, Task 7: `EventTriggers.Monitor.cs` — конкретный монитор, Task 8: `EventTriggers.Foreground.cs` — приложение в фокусе (+2 more)

### Community 44 - "DimOverlayManager"
Cohesion: 0.11
Nodes (10): DimOverlayManager, MonitorInfoEx, Overlay, Rect, Global Constraints, Review Focus, Self-review, Task 2: Слой искусственного затемнения (+2 more)

### Community 45 - "MonitorService.GetMonitors"
Cohesion: 0.17
Nodes (5): Этап 5 — Безопасное применение / Undo, Этап 66 — Тест монитора заливкой цвета, Этап 67 — Пакетная проверка всех схем, Этап 89 — Адаптация раскладки значков под текущие мониторы, Этап 92 — Контроль расхождения с реальными мониторами

### Community 46 - "Localizer.Apply"
Cohesion: 0.06
Nodes (28): ImportDialog, Selected, EventItemTemplateSelector, CreateTemplate, EntryTemplate, HistoryTemplate, HotkeyCreateMarker, HotkeyItemTemplateSelector (+20 more)

### Community 47 - "Window"
Cohesion: 0.11
Nodes (16): Monitor, Proc, Selected, Title, WindowEntry, bd, BtnCancel, BtnOk (+8 more)

### Community 48 - "Удаление существующих триггеров событий — короткий дизайн"
Cohesion: 0.14
Nodes (13): `EventDialog.xaml.cs`, `MainWindow.xaml.cs`, `Settings.cs`, Антицели, Намерение, Не цели, Ограничения, Подходы (+5 more)

### Community 50 - "Решение"
Cohesion: 0.18
Nodes (10): 1. Граница данных, 2. Версия, 3. Свежесть бинарников, 4. Харнессы в репозитории, 5. Локализация и XAML, Намерение, Ограничения, Политика данных и релиз (+2 more)

### Community 51 - "ScheduleTrigger.IsTrue"
Cohesion: 0.11
Nodes (18): ScheduleTrigger, Global Constraints, Review Focus, Task 1: RED-харнесы расписания, Task 3: GREEN — диалог, локализация, история, Task 4: Релиз 0.0.15b и проверки, Умное расписание Implementation Plan, Этап 4 — Умное расписание (+10 more)

### Community 53 - "Дизайн: исправление голосовых команд (этап 49)"
Cohesion: 0.18
Nodes (10): 1. Чистые функции (без диска и без UI), 2. Грамматика, 3. Конечный автомат wake-окна, Дизайн: исправление голосовых команд (этап 49), Причины в текущем коде, Проблема, Решение (подход А), Риски и проверки при приёмке (+2 more)

### Community 54 - "EventDialog.BuildParam"
Cohesion: 0.10
Nodes (20): Global Constraints, Review Focus, Task 1: UI «Простого» и отступы редакторов, Task 2: Локализация новых подписей, Task 3: Полная верификация, Единицы простоя и отступы редакторов — Implementation Plan, Task 12: Диалог правила — типизированные редакторы и задержка, Approaches (+12 more)

### Community 55 - "AGENTS.md — проект Desktop Schematics"
Cohesion: 0.12
Nodes (16): AGENTS.md — проект Desktop Schematics, Визуальные изменения, Жёсткие запреты, Жёсткие запреты, Код и архитектура, Память, Полезные детали, Публикация (+8 more)

### Community 57 - "Review Focus"
Cohesion: 0.40
Nodes (4): Global Constraints, Review Focus, Task 4: Проверка и релиз (только после одобрения), Общий кэш кадров и освобождение при уходе с вкладки — план реализации

### Community 58 - "CheckBox"
Cohesion: 0.14
Nodes (14): ApplyIconsCheck, ApplySchemeCheck, ApplyWindowsCheck, PreviewIconsCheck, PreviewSchemeCheck, PreviewWindowsCheck, SettingsAutostart, SettingsBackground (+6 more)

### Community 59 - "[Monitor0]"
Cohesion: 0.05
Nodes (36): BitsPerPixel, DisplayFlags, DisplayFrequency, DisplayOrientation, Height, MonitorID, Name, PositionX (+28 more)

### Community 61 - "Button"
Cohesion: 0.40
Nodes (5): PART_Button, PART_HeaderButton, PART_NextButton, PART_PreviousButton, Button

### Community 62 - "[Monitor0]"
Cohesion: 0.05
Nodes (36): BitsPerPixel, DisplayFlags, DisplayFrequency, DisplayOrientation, Height, MonitorID, Name, PositionX (+28 more)

### Community 63 - "ComboBox"
Cohesion: 0.19
Nodes (9): bd, CardBorder, DetailsBorder, SchemePicker, SettingsLangCombo, SettingsThemeCombo, VoiceDeviceCombo, Border (+1 more)

### Community 64 - "SelectionChangedEventArgs"
Cohesion: 0.08
Nodes (12): ModeCombo, OnceDatePicker, TimeList, ListBox, Global Constraints, Review Focus, Task A: Сброс ошибки времени и конкретизация сообщения, Task B: Геометрия и контраст разметки (+4 more)

### Community 65 - "Монтаж в коде"
Cohesion: 0.18
Nodes (10): Локализация, Монтаж в коде, Намерение, Не делаем, Ограничения / оговорки, Подменю «Значки», Подменю «Значки» и «Окна» в меню трея — короткий дизайн, Структура меню (+2 more)

### Community 66 - "EventBinding"
Cohesion: 0.08
Nodes (27): EventBinding, delay, Description, enabled, icons, param, profile, profileIcons (+19 more)

### Community 68 - "Подменю «Пресеты» в трее — короткий дизайн"
Cohesion: 0.25
Nodes (7): Намерение, Не делаем, Ограничения, Подменю «Пресеты» в трее — короткий дизайн, Подход, Проверка, Цели

### Community 70 - "PreviewHelper.RenderMonitors"
Cohesion: 0.26
Nodes (6): 0.0.10b — 22.11.2026, PreviewHelper, Task 2: Перевод `PreviewHelper` и `ShotViewer` на общий кэш, Этап 11 — Предпросмотр «до/после» профиля, Части реализации, которые остаются на исполнителя, Подходы

### Community 72 - "ListBox"
Cohesion: 0.33
Nodes (6): EventList, HotkeyList, IconList, ProfilesList, WindowList, ListBox

### Community 73 - "VoskRecognizer"
Cohesion: 0.13
Nodes (3): VoskDictationEngine, VoskRecognizer, Task 4: Vosk-распознавание и жизненный цикл

### Community 76 - "Global Constraints"
Cohesion: 0.33
Nodes (5): Global Constraints, Profiles Compact Apply Implementation Plan, Task 1: RED-харнес компактной панели, Task 2: GREEN — правка XAML, Task 3: Релиз 0.0.12.11b

### Community 108 - "HotkeyDialog"
Cohesion: 0.15
Nodes (4): HotkeyDialog, KBDLLHOOKSTRUCT, LowLevelKeyboardProc, Result

### Community 131 - "WindowPickerDialog"
Cohesion: 0.10
Nodes (15): WindowInfo, SelectAllCheck, WindowList, WindowPickerDialog, AllChecked, Mode, PickerRow, Monitor (+7 more)

### Community 135 - "Review Focus"
Cohesion: 0.29
Nodes (6): Global Constraints, Review Focus, Task 1: RED-харнесс разграничителей, Task 2: GREEN — XAML, Task 3: проверки, деплой, Граф, коммит, Разграничители колонок в «Выборе окон» Implementation Plan

### Community 136 - "Профили: компактная кнопка «Применить»"
Cohesion: 0.33
Nodes (5): Намерение, Не цели, Ограничения, Профили: компактная кнопка «Применить», Решение

### Community 137 - "IconPreviewImage"
Cohesion: 0.50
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

### Community 149 - "IconLayoutStore"
Cohesion: 0.15
Nodes (5): IconLayoutStore, Dir, ShotsDir, Self-review, Task 3: Освобождение при смене вкладки и перезаписи снимка

### Community 151 - "Review Focus"
Cohesion: 0.25
Nodes (7): Global Constraints, Review Focus, Task 1: RED-харнесы, Task 2: XAML «Значки» и «Окна», Task 3: Обработчики, Task 4: Релиз 0.0.12.9b, Кнопки «Создать» и контекстное меню в «Значках» / «Окнах» Implementation Plan

### Community 152 - "Review Focus"
Cohesion: 0.29
Nodes (6): Global Constraints, [Preset Wording Cleanup] Implementation Plan, Review Focus, Task 1: Харнесы на формулировки (RED), Task 2: Правки live-текста, Task 3: Чистка мёртвых записей

### Community 154 - "Новые триггеры событий — дизайн"
Cohesion: 0.14
Nodes (13): Антицели, Архитектура детекции, Намерение, Не цели, Новые триггеры событий — дизайн, Ограничения, Подходы, Почему (+5 more)

### Community 155 - "Loc.T"
Cohesion: 0.09
Nodes (14): PickerCreateText, RenameDialog, Result, WindowLayout, Loc, Task 2: Реализация подменю (GREEN), Подменю «Окна», Проверка (+6 more)

### Community 156 - "Review Focus"
Cohesion: 0.22
Nodes (8): Global Constraints, Review Focus, Task 1: Харнесы (RED), Task 2: Реализация отдельной кнопки, Task 3: Релиз 0.0.12.8b, Task 4: Ширина колонки 330 и высота кнопки «Создать» (дополнение пользователя), Task 5: Профили как Значки (прямые углы, плотные отступы), Профили: отдельная кнопка «Создать» Implementation Plan

### Community 157 - "Review Focus"
Cohesion: 0.29
Nodes (6): Dialog Spacing Implementation Plan, Global Constraints, Review Focus, Task 1: Харнесы (RED), Task 2: XAML и GREEN, Task 3: Релиз 0.0.12.6b

### Community 158 - "Идеи для будущего развития Desktop Schematics"
Cohesion: 0.33
Nodes (5): 1. Профили / «рабочие режимы» — рекомендуется начать с этого, 2. Безопасное применение / Undo, 3. Умное расписание, 4. Перенос настроек одним файлом, Идеи для будущего развития Desktop Schematics

### Community 160 - "TextBox"
Cohesion: 0.28
Nodes (7): CommandBox, DelayBox, HourCombo, IdleTextBox, MinuteCombo, PowerPercentBox, TextBox

### Community 161 - "Дизайн: отдельная кнопка «Создать» во вкладке «Профили»"
Cohesion: 0.22
Nodes (8): Approaches, Дизайн: отдельная кнопка «Создать» во вкладке «Профили», Намерение, Ограничения, Проверки, Решение, Уточнение пользователя (23.11.2026, «Наоборот, сделай "Профили" как "Значки"», «Да»), Уточнение пользователя (23.11.2026, одобрено «Да»)

### Community 166 - "HotkeyDialog.BtnOk_Click"
Cohesion: 0.20
Nodes (4): BtnCancel, BtnOk, PresetCombo, Button

### Community 168 - "Дизайн: плотное расположение списков в диалогах"
Cohesion: 0.29
Nodes (6): Дизайн: плотное расположение списков в диалогах, Макет, Намерение, Ограничения, Подходы, Решение

### Community 172 - "EventManager"
Cohesion: 0.08
Nodes (18): EventManager, Global Constraints, Review Focus, Task 11: `EventManager` — таймер, состояния, задержка B, гейтирование, Task 13: Главное окно — редактирование, дублирование, карточка, Reload, Task 14: История — поле `Param` в записи и дедупликация, Task 15: Интеграция, полный прогон, деплой, Task 1: Модель правила — `param`, `delay`, шесть типов, валидация (+10 more)

### Community 173 - "Дорожная карта идей — Desktop Schematics"
Cohesion: 0.02
Nodes (81): Где мы сейчас, Дорожная карта идей — Desktop Schematics, Критерий готовности любого этапа, Принципы приоритизации, Этап 0 — Уборка формулировок и харнес локализации (релиз 0.0.12.11b), Этап 101 — Мягкие тени у всплывающих слоёв, Этап 102 — Семантическая палитра для проверок и ошибок, Этап 103 — Единая типографическая шкала (+73 more)

### Community 174 - "Review Focus"
Cohesion: 0.25
Nodes (7): Global Constraints, Review Focus, Task 1: Харнес визуальных правок (RED), Task 2: XAML-правки, Task 3: GREEN и сборка, Task 4: Релиз 0.0.12.3b, UI Design Fixes Implementation Plan

### Community 176 - "EventDialog"
Cohesion: 0.20
Nodes (3): PresetCombo, EventDialog, Binding

### Community 177 - "Профили / рабочие режимы — дизайн"
Cohesion: 0.18
Nodes (10): Интерфейс, Метки имён, Модель и данные, Подход к предпросмотру, Проверка совместимости по мониторам, Проверки, Профили / рабочие режимы — дизайн, Релиз (+2 more)

### Community 178 - "Сводные списки"
Cohesion: 0.67
Nodes (3): По порядку, По приоритету (без готовых), Сводные списки

### Community 179 - "Дизайн: отображение поворота монитора на схеме"
Cohesion: 0.22
Nodes (8): Дизайн: отображение поворота монитора на схеме, Намерение и причина, Не-цели и ограничения, Подходы и выбор, Проверка, Решение (как делать), Цели, Что остаётся планировщику

### Community 181 - "NameMarks"
Cohesion: 0.10
Nodes (20): IconItem, DisplayName, Name, Saved, DisplayName, NameMarks, Review Focus, Task 1: Общий стиль карточки привязки (+12 more)

### Community 184 - "Дизайн: тёмная тема окна «О программе»"
Cohesion: 0.29
Nodes (6): Дизайн: тёмная тема окна «О программе», Намерение, Подходы, Релиз, Решение, Скриншоты и макет

### Community 190 - "PART_Popup"
Cohesion: 0.50
Nodes (4): IsSubmenuOpen, PART_Popup, Popup, Popup

### Community 191 - "EventRecord"
Cohesion: 0.08
Nodes (23): EventRecord, Param, Preset, Result, Time, Type, EventFile, history (+15 more)

### Community 192 - "Дизайн: кнопки голосового ввода в диалоге события (этап 50)"
Cohesion: 0.17
Nodes (8): WakeWordBox, Где меняется интерфейс, Дизайн: кнопки голосового ввода в диалоге события (этап 50), Запрос, Поведение, Подходы, Тесты, Что не меняется

### Community 194 - "Review Focus"
Cohesion: 0.22
Nodes (8): Global Constraints, Independent Types (Scheme / Icons / Windows) Implementation Plan, Review Focus, Task 1: Scheme type and SchemeStore, Task 3: Icons independent of presets, Task 4: Presets tab stub, tab order, and Preset removal, Task 5: Compatibility, harnesses, release 0.0.12b, Task 6: GUI verification (after explicit permission)

### Community 195 - "WindowEntryDto"
Cohesion: 0.12
Nodes (16): WindowEntryDto, height, maximized, minimized, monitor, path, proc, title (+8 more)

### Community 196 - "Значки: переименовать «Загрузить» в «Применить» — дизайн"
Cohesion: 0.25
Nodes (7): Значки: переименовать «Загрузить» в «Применить» — дизайн, Намерение, Ограничения, Одобренный макет, Подходы, Решение, Что остаётся исполнителю

### Community 197 - "Дизайн: колонка «События» (вкладка «Сценарии»)"
Cohesion: 0.20
Nodes (9): Анти-цели, Дизайн: колонка «События» (вкладка «Сценарии»), Мои решения (можно поправить), Намерение и почему, Не-цели, Ограничения, Подходы (рассмотрены), Цели (+1 more)

### Community 199 - "Дизайн: русский голосовой ввод через Vosk (этап 51)"
Cohesion: 0.14
Nodes (13): Выбор движка, Дизайн: русский голосовой ввод через Vosk (этап 51), Запрос, Конструкция, Подходы, Проверки, Релиз, Риски (+5 more)

### Community 200 - "Дизайн: polish блока «Повтор» в диалоге «Событие»"
Cohesion: 0.25
Nodes (7): Дизайн: polish блока «Повтор» в диалоге «Событие», Намерение, Не-цели, Подходы, Решения, Цели, Что остаётся исполнителю

### Community 201 - "ProfileDialog"
Cohesion: 0.16
Nodes (7): ProfileItem, DisplayName, Info, ProfileDialog, Chosen, Result, Task 3: Вкладка «Профили», диалог и применение

### Community 202 - "MonitorRef"
Cohesion: 0.11
Nodes (17): MonitorRef, Важные пути, Команды, Оговорки и ловушки, Передача состояния — Desktop Schematics, Правила пользователя (действуют), Публикация (решение 23.11.2026), Текущее состояние (+9 more)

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
Cohesion: 0.10
Nodes (21): AppUiSettings, ForbidScreenshots, Marks, RunInBackground, ShowLog, Global Constraints, Настройки скриншотов Implementation Plan, Этап 105 — Призрак текущего состояния под схемой (+13 more)

### Community 207 - "Публикация Desktop Schematics — инструкция для будущих агентов"
Cohesion: 0.25
Nodes (7): 0. Сначала определить тип публикации, 1. Общие шаги (для обоих типов), 2. Закрытая публикация (CLOSED), 3. Открытая публикация (OPEN), 4. Жёсткие запреты, 5. Ссылки, Публикация Desktop Schematics — инструкция для будущих агентов

### Community 209 - "Desktop Schematics"
Cohesion: 0.25
Nodes (7): Desktop Schematics, Возможности, Лицензия, Проверки, Релизы, Сборка, Установка

### Community 210 - "Спека: переименование поля привязок `preset` → `scheme`"
Cohesion: 0.15
Nodes (12): Критерий готовности, Не-цели, Обращения в коде, Ограничения и риски, Подход, Порядок и релиз (моё решение, можно изменить), Почему, Решённое в разговоре (+4 more)

### Community 211 - "Профили: предпросмотр схемы по ширине мониторов"
Cohesion: 0.29
Nodes (6): Дополнение: подпись в левом верхнем углу поля (утверждено макетом), Намерение, Ограничения и не-цели, Подходы, Профили: предпросмотр схемы по ширине мониторов, Цели

### Community 212 - "EventDialog.ToggleDictation"
Cohesion: 0.14
Nodes (8): AddTimeButton, BtnCancel, BtnOk, CommandMicButton, WakeWordMicButton, Button, Review Focus, Task 2: Кнопки микрофона в `EventDialog`

### Community 213 - "Review Focus"
Cohesion: 0.25
Nodes (7): Global Constraints, Review Focus, Task 1: RED-харнес ширины предпросмотра, Task 2: GREEN — масштаб по ширине и прокрутка, Task 3: Релиз `0.0.14.4b`, Task 5: Подпись предпросмотра в левом верхнем углу (дополнение к релизу 0.0.14.4b), Ширина предпросмотра схемы в «Профилях»: Implementation Plan

### Community 214 - "Review Focus"
Cohesion: 0.33
Nodes (5): Global Constraints, Review Focus, Task 1: Публичные документы, лицензия и инструкция публикации, Task 2: Скрипт публикации по allowlist и защита от утечек, Публикация Desktop Schematics (приватная разработка + выборочные публичные версии) Implementation Plan

### Community 216 - "MainWindow.ApplyPendingSettings"
Cohesion: 0.12
Nodes (16): Review Focus, Task 1: RED-харнесс и регистрация, Task 2: GREEN — модель, UI, guards, удаление, Task 3: проверки и деплой, Global Constraints, Review Focus, Task 1: RED-харнесс, Task 2: GREEN-реализация и проверки (+8 more)

### Community 217 - "VoiceTriggerService"
Cohesion: 0.11
Nodes (16): VoiceTriggerService, Instance, IsDictating, IsListening, Task 4: Жизненный цикл и интеграция, Task 3: Конечный автомат wake-окна, грамматика по состоянию и харнес, Global Constraints, Self-review (+8 more)

### Community 218 - "Кнопки «Создать» и контекстное меню в «Значках» / «Окнах» — дизайн"
Cohesion: 0.25
Nodes (7): Кнопки «Создать» и контекстное меню в «Значках» / «Окнах» — дизайн, Намерение, Не-цели, Ограничения, Подходы, Решения (приняты пользователем или зафиксированы как мои), Цели

### Community 220 - "Review Focus"
Cohesion: 0.25
Nodes (7): Global Constraints, Review Focus, Task 1: RED-харнес, Task 2: GREEN — XAML вкладки «Профили», Task 3: GREEN — C#-логика, Task 4: Релиз `0.0.14.3b`, Профили и предпросмотр: Implementation Plan

### Community 224 - "Review Focus"
Cohesion: 0.22
Nodes (8): Global Constraints, Review Focus, Self-Review, Task 1: RED-харнес совместимости формата, Task 2: помощник нормализации и точки загрузки, Task 3: переименование поля и обновление ожиданий харнесов, Task 4: релиз 0.0.13b и полная проверка, Переименование поля привязок `preset` → `scheme` Implementation Plan

### Community 226 - "ProfilePreviewCanvas"
Cohesion: 0.50
Nodes (4): ActualWidth, ProfilePreviewCanvas, SchemeCanvas, Canvas

### Community 227 - "Review Focus"
Cohesion: 0.25
Nodes (7): Global Constraints, Repeat order and cards Implementation Plan, Review Focus, Task 1: Короткая дата и тёмный календарь, Task 2: Повтор перед временем, Task 3: Повтор на карточках событий, Task 4: Релиз 0.0.15.3.1b

### Community 228 - "ProfileCompatibility.Check"
Cohesion: 0.14
Nodes (12): CompatibilityResult, ProfileCompatibility, Этап 77 — Подсказка о совместимости схемы, Этап 8 — Автоподбор профиля по мониторам, Валидация, Модель и данные, Подход (вариант 1, выбран пользователем), Привязка профилей к горячим клавишам и событиям — дизайн (+4 more)

### Community 231 - "Program.Main"
Cohesion: 0.15
Nodes (8): Global Constraints, Review Focus, Self-review (выполняется автором плана), Task 1: Чистые функции подбора фраз в `Services.Voice.cs`, Task 2: `EventManager.FindVoiceRules` и вызов всех совпадающих правил, Исправление голосовых команд (этап 49) — план реализации, 4. Вызов правил, Program

### Community 232 - "List"
Cohesion: 0.12
Nodes (5): HotkeyManager, EventCreateMarker, Task 3: UI колонки «События» и диалог, Task 4: EventManager и общий путь применения, UI — вкладка «Сценарии», правая колонка (`MainWindow.xaml` 466-476)

### Community 233 - "Model"
Cohesion: 0.08
Nodes (13): Vosk, Model, Vosk, EndpointerMode, DEFAULT, LONG, SHORT, VERY_LONG (+5 more)

### Community 234 - "Независимые типы «Схема / Значки / Окна» и удаление пресета как типа"
Cohesion: 0.29
Nodes (6): Anti-goals (что было бы провалом), Constraints, Intent и why, Non-goals, Независимые типы «Схема / Значки / Окна» и удаление пресета как типа, Решения, принятые при написании документа

### Community 236 - "Review Focus"
Cohesion: 0.33
Nodes (5): Global Constraints, Review Focus, Task 2: Мгновенная перерисовка и указатель края, Task 3: Полная верификация, Отображение поворота монитора на схеме — план реализации

### Community 239 - "EventTriggers.IsTrue"
Cohesion: 0.09
Nodes (15): ForegroundTrigger, MonitorTrigger, EventTriggers, PowerTrigger, ProcessTrigger, VoiceTrigger, Global Constraints, Review Focus (+7 more)

### Community 241 - "BindingProfiles.Validate"
Cohesion: 0.18
Nodes (10): BindingProfiles, Global Constraints, Review Focus, Task 1: Модель, помощник и обратная совместимость, Task 2: Диалоги — режим, профиль и чекбоксы, Task 4: Обновление устаревшего утверждения плана, версия и релиз 0.0.11b, Task 5: GUI-проверка создания карточек, Привязка профилей к горячим клавишам и событиям Implementation Plan (+2 more)

### Community 243 - "Дизайн: выбор раскладки окон и событие «Процесс»"
Cohesion: 0.29
Nodes (6): Дизайн: выбор раскладки окон и событие «Процесс», Намерение, Ограничения, Подходы, Цели, Что остаётся исполнителю

### Community 245 - "Дизайн: пикер схем на вкладке «Схема»"
Cohesion: 0.33
Nodes (5): Дизайн: пикер схем на вкладке «Схема», Не-цели / анти-цели, Ограничения, Цели, Что остаётся исполнителю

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

### Community 267 - "MainWindow"
Cohesion: 0.09
Nodes (7): MainWindow, SelectedEvent, SelectedHotkey, SelectedIcon, SelectedProfile, SelectedWindow, SelectedRunInBackground

### Community 269 - "Профили и предпросмотр: независимость чекбоксов, клик по снимку, снимки значков"
Cohesion: 0.40
Nodes (4): Намерение, Ограничения и не-цели, Профили и предпросмотр: независимость чекбоксов, клик по снимку, снимки значков, Цели

### Community 277 - "Подменю «Значки» и «Окна» в меню трея — план реализации"
Cohesion: 0.29
Nodes (6): Global Constraints, Review Focus, Self-Review (заполняется автором плана), Task 1: RED-харнесс и регистрация в агрегаторе, Task 3: Интеграция, проверки и деплой, Подменю «Значки» и «Окна» в меню трея — план реализации

### Community 278 - "WindowItem"
Cohesion: 0.50
Nodes (4): WindowItem, DisplayName, Name, Saved

### Community 282 - "Review Focus"
Cohesion: 0.29
Nodes (6): Global Constraints, Review Focus, Task 1: RED-харнесс для подменю «Пресеты», Task 2: GREEN — модель, харнесс-помощник и CreateTray, Task 3: Проверки и деплой, Подменю «Пресеты» в трее Implementation Plan

### Community 285 - "Дизайн: исправление темы popup календаря"
Cohesion: 0.22
Nodes (8): Дизайн: исправление темы popup календаря, Намерение, Не-цели, Ограничения, Подходы, Проверка, Решение, Цели

### Community 286 - "ProfileStore.Load"
Cohesion: 0.15
Nodes (11): Global Constraints, Review Focus, Task 1: RED-проверки подменю «Профили», Task 2: GREEN — локализация, подменю и помощник, Task 3: Релиз 0.0.14.9b (CLOSED), Профили в меню трея Implementation Plan, Ограничения, Поведение интерфейса (+3 more)

### Community 287 - "Review Focus"
Cohesion: 0.29
Nodes (6): Calendar Popup Theme Fix Implementation Plan, Global Constraints, Review Focus, Task 1: Structural harness for reachable CalendarItem style, Task 2: Move style and fix foreground, Task 3: Release and verification

### Community 288 - "MainWindow.RenderScheme"
Cohesion: 0.10
Nodes (15): 0.0.14.1b — 24.11.2026, Global Constraints, Review Focus, Task 1: RED-харнес привязки зума, Task 2: GREEN — правка `MainWindow.Scheme.cs`, Task 3: Релиз `0.0.13.1b`, Привязка зума схемы к курсору: Implementation Plan, Task 1: Эффективные размеры в отрисовке и масштабе (+7 more)

### Community 290 - "MainWindow.BuildEditorPanel"
Cohesion: 0.19
Nodes (6): Grid, EditableMonitor, Task 3: Логика пикера, Task 3: Поля в редакторе схемы и сохранение в схеме, Как это делается (решённые детали), ColumnDefinition

### Community 296 - "About Dialog Dark Theme Implementation Plan"
Cohesion: 0.33
Nodes (5): About Dialog Dark Theme Implementation Plan, Global Constraints, Review Focus, Task 1: RED-харнес, Task 3: Релиз 0.0.12.7b

## Knowledge Gaps
- **221 isolated node(s):** `Run`, `DatePicker`, `ListBox`, `Label`, `Binding` (+216 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 1453 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **124 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `MainWindow` connect `MainWindow` to `CompareShot`, `MainWindow.xaml.cs`, `WindowPickerDialog`, `Window`, `ProfileBinding`, `ShotViewer`, `Scheme`, `Tools`, `IconLayoutStore`, `WindowItem`, `Log.Write`, `Loc.T`, `MainWindow.FinishDrag`, `ProfileStore.Load`, `MainWindow.RenderScheme`, `HotkeyBinding`, `MainWindow.BuildEditorPanel`, `EventDialog`, `NameMarks`, `SelectionChangedEventArgs`, `EventBinding`, `PreviewHelper.RenderMonitors`, `MouseButtonEventArgs`, `ProfileDialog`, `ComboText`, `MainWindow.ApplyPendingSettings`, `List`?**
  _High betweenness centrality (0.128) - this node is a cross-community bridge._
- **Are the 12 inferred relationships involving `MainWindow` (e.g. with `App.ShowMain()` and `Task 4: EventManager и общий путь применения`) actually correct?**
  _`MainWindow` has 12 INFERRED edges - model-reasoned connections that need verification._
- **What connects `Run`, `DatePicker`, `ListBox` to the rest of the system?**
  _221 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `WindowLayoutStore` be split into smaller, more focused modules?**
  _Cohesion score 0.07346938775510205 - nodes in this community are weakly interconnected._
- **Why does `EventDialog` connect `EventDialog` to `Window`, `SelectionChangedEventArgs`, `TextBox`, `MainWindow.xaml.cs`, `Повтор «Один раз» — исправление поля даты (дизайн)`, `Дизайн: кнопки голосового ввода в диалоге события (этап 50)`, `EventBinding`, `MouseButtonEventArgs`, `List`, `MainWindow`, `EventDialog.ToggleDictation`, `EventDialog.BuildParam`?**
  _High betweenness centrality (0.059) - this node is a cross-community bridge._
- **Are the 32 inferred relationships involving `EventBinding` (e.g. with `EventDialog.BtnOk_Click()` and `Task 2: Модель и хранилище событий`) actually correct?**
  _`EventBinding` has 32 INFERRED edges - model-reasoned connections that need verification._
- **Should `steps` be split into smaller, more focused modules?**
  _Cohesion score 0.13333333333333333 - nodes in this community are weakly interconnected._