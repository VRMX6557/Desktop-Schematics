# Graph Report - Desktop Schematics  (2026-11-25)

## Corpus Check
- 282 files · ~203,248 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 90 file(s) not represented in the graph (top: .exe 30, .dll 27, .conf 8)

## Summary
- 2921 nodes · 5973 edges · 241 communities (133 shown, 108 thin omitted)
- Extraction: 87% EXTRACTED · 13% INFERRED · 0% AMBIGUOUS · INFERRED: 791 edges (avg confidence: 0.92)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `b44b2d12`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- MainWindow.MainWindow
- WindowLayoutStore
- steps
- MainWindow.xaml.cs
- Window
- Hotkey docs: dialog and icons
- Window
- [General]
- Window
- List
- ProfileDialog
- DllImport
- История изменений
- CompareShot
- Scheme
- Tools
- EventTriggers.IsTrue
- Dark.xaml
- Light.xaml
- IntPtr
- SchemeStore
- Hotkey design docs
- Scheme and snap docs
- Дизайн: правки внешнего вида вкладок и диалогов
- Log.Write
- TextBlock
- BackupService
- Deferred settings docs
- Settings tab docs
- VoiceTriggerService.Stop
- MainWindow.BuildEditorPanel
- [Monitor0]
- Window
- VoiceTriggerService
- ResourceDictionary
- [Setup]
- AppSettings
- VoiceSettings
- WaveInStream
- Window
- ComboBox
- run.py
- VoskRecognizer
- MainWindow.RenderScheme
- Повтор «Один раз» — исправление поля даты (дизайн)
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
- WindowLayoutStore.ShotPathOf
- ProfileStore.Load
- CheckBox
- [Monitor0]
- SelectionChangedEventArgs
- BackupService.ImportBackup
- [Monitor0]
- ComboBox
- EventDialog.AddTimeButton_Click
- WindowLayoutStore.List
- EventBinding
- Подменю «Пресеты» в трее — короткий дизайн
- MainWindow
- EventRecord
- ListBox
- Model
- Global Constraints
- Src
- HotkeyDialog
- [DesktopOK]
- SpkModel
- Review Focus
- Профили: компактная кнопка «Применить»
- MainWindow.IconPreview_Click
- Вертикальные разграничители колонок в диалоге «Выбор окон»
- Дизайн: пикер схем на вкладке «Схема»
- StackPanel
- HotkeyBinding
- IconLayoutStore
- Type
- Review Focus
- Review Focus
- Review Focus
- ProcessTrigger
- Передача состояния — Desktop Schematics
- Review Focus
- Review Focus
- Идеи для будущего развития Desktop Schematics
- Кнопки «Создать» и контекстное меню в «Значках» / «Окнах» — дизайн
- TextBox
- Дизайн: отдельная кнопка «Создать» во вкладке «Профили»
- Loc.T
- Дизайн: плотное расположение списков в диалогах
- Verify-Lib.ps1
- EventManager
- Дорожная карта идей — Desktop Schematics
- Review Focus
- VoiceTriggerService.CapturePhrase
- Профили / рабочие режимы — дизайн
- Сводные списки
- Дизайн: отображение поворота монитора на схеме
- Review Focus
- ProfileBinding
- MainTabs
- Дизайн: тёмная тема окна «О программе»
- Голосовые команды — дизайн
- RowDefinition
- PreviewHelper.RenderMonitors
- EventDialog.EventDialog
- Review Focus
- Дизайн: кнопки голосового ввода в диалоге события (этап 50)
- Tools.NormalizeBindingJson
- MainWindow.BtnWindowSaveCurrent_Click
- Дизайн: единицы простоя и отступы редакторов событий
- Значки: переименовать «Загрузить» в «Применить» — дизайн
- Дизайн: колонка «События» (вкладка «Сценарии»)
- Дизайн: русский голосовой ввод через Vosk (этап 51)
- Дизайн: polish блока «Повтор» в диалоге «Событие»
- ShotViewer
- Новые триггеры событий — дизайн
- Global Constraints
- Review Focus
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
- RoutedEventArgs
- Исправление голосовых команд (этап 49) — план реализации
- Профили в меню трея — дизайн
- Review Focus
- Профили и предпросмотр: независимость чекбоксов, клик по снимку, снимки значков
- verify_ui_design_fixes.ps1
- EventStore
- AutoStart.Set
- ProfilePreviewCanvas
- Кнопки голосового ввода в диалоге события — план реализации
- TimeList
- Спека: уборка формулировок «Пресет» в интерфейсе
- ProfilePreviewScroll
- ForegroundTrigger
- Привязка профилей к горячим клавишам и событиям — дизайн
- Дизайн: выбор раскладки окон и событие «Процесс»
- IconItem

## God Nodes (most connected - your core abstractions)
1. `MainWindow` - 194 edges
2. `Дорожная карта идей — Desktop Schematics` - 122 edges
3. `EventBinding` - 90 edges
4. `Window` - 88 edges
5. `Window` - 61 edges
6. `MonitorPresets` - 49 edges
7. `ShotViewer` - 48 edges
8. `VoiceTriggerService` - 47 edges
9. `WindowLayoutStore` - 47 edges
10. `BackupService` - 44 edges

## Surprising Connections (you probably didn't know these)
- `Этап 87 — Текущий профиль как условие правила` --references--> `BindingProfiles`  [INFERRED]
  docs/superpowers/ROADMAP.md → Desktop Schematics/BindingProfiles.cs
- `Task 3: Каркас вычислителя условий и регистрация файлов в csproj` --references--> `EventBinding`  [INFERRED]
  docs/superpowers/plans/2026-11-20-new-event-triggers.md → Desktop Schematics/Events.cs
- `Global Constraints` --references--> `EventBinding`  [INFERRED]
  docs/superpowers/plans/2026-11-24-voice-mic-buttons.md → Desktop Schematics/Events.cs
- `Task 14: История — поле `Param` в записи и дедупликация` --references--> `EventRecord`  [INFERRED]
  docs/superpowers/plans/2026-11-20-new-event-triggers.md → Desktop Schematics/Events.cs
- `Проверки` --references--> `MainWindow`  [INFERRED]
  docs/superpowers/specs/2026-11-25-tray-profiles-design.md → Desktop Schematics/MainWindow.Backup.cs

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **Deferred settings apply flow** — docs_superpowers_plans_2026_11_20_settings_apply_pending_state, docs_superpowers_plans_2026_11_20_settings_apply_has_pending_changes, docs_superpowers_plans_2026_11_20_settings_apply_update_pending_markers, docs_superpowers_plans_2026_11_20_settings_apply_apply_pending_settings, docs_superpowers_plans_2026_11_20_settings_apply_dirty_markers [EXTRACTED 1.00]
- **Hotkey binding application flow** — docs_superpowers_plans_2026_11_19_hotkeys_hotkey_binding, docs_superpowers_plans_2026_11_19_hotkeys_hotkey_store, docs_superpowers_plans_2026_11_19_hotkeys_hotkey_manager, docs_superpowers_specs_2026_11_19_hotkeys_design_apply_preset_in_background, docs_superpowers_plans_2026_11_19_hotkeys_hotkey_dialog [EXTRACTED 1.00]
- **Icon operations in the Presets tab** — docs_superpowers_plans_2026_11_19_icon_buttons_btn_icons_apply, docs_superpowers_specs_2026_11_19_icon_buttons_design_btn_icons_load, docs_superpowers_plans_2026_11_19_icon_buttons_icon_layout_store, docs_superpowers_specs_2026_11_19_icon_buttons_design_icon_sidecars [EXTRACTED 1.00]

## Communities (241 total, 108 thin omitted)

### Community 0 - "MainWindow.MainWindow"
Cohesion: 0.16
Nodes (7): EventCreateMarker, Review Focus, Task 1: Общий стиль карточки привязки, Task 3: UI колонки «События» и диалог, Task 4: EventManager и общий путь применения, Task 5: Локализация и итоговая проверка, UI — вкладка «Сценарии», правая колонка (`MainWindow.xaml` 466-476)

### Community 1 - "WindowLayoutStore"
Cohesion: 0.10
Nodes (10): WindowInfo, WindowLayoutStore, Dir, EnumWindowsProc, MonitorInfo, NativePoint, NativeRect, Path (+2 more)

### Community 2 - "steps"
Cohesion: 0.13
Nodes (14): runs-on, steps, jobs, build-and-verify, name, on, pull_request, push (+6 more)

### Community 3 - "MainWindow.xaml.cs"
Cohesion: 0.11
Nodes (3): MonitorPresets, D, WaitCondition

### Community 4 - "Window"
Cohesion: 0.17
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

### Community 8 - "Window"
Cohesion: 0.18
Nodes (7): AboutDialog, About Dialog Dark Theme Implementation Plan, Global Constraints, Review Focus, Task 1: RED-харнес, Task 2: Реализация диалога, Task 3: Релиз 0.0.12.7b

### Community 9 - "List"
Cohesion: 0.05
Nodes (31): MonitorInfo, Header, OrientIndex, Summary, MonitorService, StateCheck, CfgMonitor, WindowEntryDto (+23 more)

### Community 10 - "ProfileDialog"
Cohesion: 0.10
Nodes (18): ApplyIconsCheck, ApplySchemeCheck, ApplyWindowsCheck, CancelButton, IconsList, NameBox, OkButton, SchemeList (+10 more)

### Community 12 - "История изменений"
Cohesion: 0.05
Nodes (42): 0.0.10.1b — 22.11.2026, 0.0.10.2b — 22.11.2026, 0.0.10.3b — 22.11.2026, 0.0.10.4b — 22.11.2026, 0.0.10.5b — 22.11.2026, 0.0.10.6b — 22.11.2026, 0.0.10.7b — 22.11.2026, 0.0.10.8b — 22.11.2026 (+34 more)

### Community 13 - "CompareShot"
Cohesion: 0.18
Nodes (6): CompareShot, Category, DisplayName, IsEnabled, Name, Path

### Community 14 - "Scheme"
Cohesion: 0.19
Nodes (13): Scheme, DisplayName, SchemeLayout, Task 2: Switch scheme consumers from Preset to Scheme, Global Constraints, Review Focus, Scheme Picker Implementation Plan, Task 1: Харнес пикера (RED) (+5 more)

### Community 15 - "Tools"
Cohesion: 0.17
Nodes (9): Tools, Dok, EventsDir, HotkeysDir, Mmt, PresetFilesDir, PresetsDir, SettingsPath (+1 more)

### Community 16 - "EventTriggers.IsTrue"
Cohesion: 0.15
Nodes (7): IdleTrigger, LASTINPUTINFO, MonitorTrigger, EventTriggers, PowerTrigger, VoiceTrigger, Этап 17 — Порог заряда при зарядке

### Community 19 - "IntPtr"
Cohesion: 0.11
Nodes (5): Структура, HotkeyManager, DesktopCapture, EnumMonitorProc, EnumWindowsProc

### Community 20 - "SchemeStore"
Cohesion: 0.16
Nodes (11): SchemeStore, Этап 37 — Курсивная метка «удалена» в ссылках, Этап 51 — Ярлыки действий на рабочем столе, Anti-goals (что было бы провалом), Approaches, Constraints, Goals, Intent и why (+3 more)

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
Cohesion: 0.05
Nodes (26): Application, App, Global Constraints, Review Focus, Self-Review (заполняется автором плана), Task 1: RED-харнесс и регистрация в агрегаторе, Task 3: Интеграция, проверки и деплой, Подменю «Значки» и «Окна» в меню трея — план реализации (+18 more)

### Community 25 - "TextBlock"
Cohesion: 0.14
Nodes (15): Description, EventText, HotkeyText, IconDetails, IconPreviewHint, LangLabel, LogLabel, ProfilePreviewCaption (+7 more)

### Community 27 - "Deferred settings docs"
Cohesion: 0.31
Nodes (9): ApplyPendingSettings, BtnSettingsApply, Dirty markers (Accent), HasPendingChanges, Pending settings state, RebuildUiPublic, SettingsThemeCombo / SettingsLangCombo, UpdatePendingMarkers (+1 more)

### Community 28 - "Settings tab docs"
Cohesion: 0.32
Nodes (8): AppUiSettings, Loc.En localization, NameMarks / Marks, RebuildUi tab restoration, ShowLog, app.ui.settings.json, NameMarks, Settings tab (fifth tab)

### Community 29 - "VoiceTriggerService.Stop"
Cohesion: 0.18
Nodes (4): Task 3: Конечный автомат wake-окна, грамматика по состоянию и харнес, Этап 114 — Более точный движок распознавания голоса (команды и диктант), Этап 49 — Починить голосовые команды (выполнено), Реализация

### Community 30 - "MainWindow.BuildEditorPanel"
Cohesion: 0.13
Nodes (15): EditableMonitor, Global Constraints, Review Focus, Task 1: RED-харнесс проверки связности схемы, Task 2: GREEN — реализация автоисправления, Task 3: Проверки и деплой, Автоматическое восстановление касания мониторов — план реализации, Автоматическое восстановление касания мониторов — короткий дизайн (+7 more)

### Community 31 - "[Monitor0]"
Cohesion: 0.15
Nodes (12): BitsPerPixel, DisplayFlags, DisplayFrequency, DisplayOrientation, Height, MonitorID, Name, PositionX (+4 more)

### Community 32 - "Window"
Cohesion: 0.10
Nodes (34): Day1Check, Day2Check, Day3Check, Day4Check, Day5Check, Day6Check, Day7Check, DelayLabel (+26 more)

### Community 33 - "VoiceTriggerService"
Cohesion: 0.14
Nodes (12): VoiceTriggerService, Instance, IsDictating, IsListening, WaveInCaps, Global Constraints, Review Focus, Self-review (+4 more)

### Community 34 - "ResourceDictionary"
Cohesion: 0.06
Nodes (39): HasItems, IsDropDownOpen, IsReadOnly, IsSubmenuOpen, ViewportSize, arrow, bd, box (+31 more)

### Community 35 - "[Setup]"
Cohesion: 0.06
Nodes (30): if CurPageID, if CurUninstallStep, english.DesktopIcon, english.ProgramFilesError, russian.DesktopIcon, russian.ProgramFilesError, [Code], [CustomMessages] (+22 more)

### Community 36 - "AppSettings"
Cohesion: 0.31
Nodes (7): AppSettings, EffectiveLang, EffectiveTheme, English, Hotkeys, Lang, Theme

### Community 37 - "VoiceSettings"
Cohesion: 0.29
Nodes (8): VoiceSettings, allowRecording, deviceIndex, language, timeoutMs, VoiceStore, Task 1: Модель, данные и тип события, Task 3: UI — тип события и настройки микрофона

### Community 38 - "WaveInStream"
Cohesion: 0.07
Nodes (14): WaveInStream, CanRead, CanSeek, CanWrite, GCHeader, Owner, Pointer, Length (+6 more)

### Community 39 - "Window"
Cohesion: 0.13
Nodes (19): BtnCancel, BtnOk, ErrorText, IconCombo, ModeCombo, PresetCombo, ProfileCombo, ProfileIconsCheck (+11 more)

### Community 40 - "ComboBox"
Cohesion: 0.15
Nodes (13): ForegroundCombo, ForegroundModeCombo, IconCombo, MonitorCombo, PowerConditionCombo, PowerModeCombo, ProcessCombo, ProcessModeCombo (+5 more)

### Community 43 - "MainWindow.RenderScheme"
Cohesion: 0.07
Nodes (20): 0.0.14.1b — 24.11.2026, Global Constraints, Review Focus, Task 1: RED-харнес привязки зума, Task 2: GREEN — правка `MainWindow.Scheme.cs`, Task 3: Релиз `0.0.13.1b`, Привязка зума схемы к курсору: Implementation Plan, Global Constraints (+12 more)

### Community 44 - "Повтор «Один раз» — исправление поля даты (дизайн)"
Cohesion: 0.09
Nodes (16): OnceDatePicker, RepeatCombo, Global Constraints, Review Focus, Task 1: Разделитель и подсказка, Task 2: Тёмный DatePicker с иконкой календаря, Task 3: Сборка, GUI-перепроверка и релиз 0.0.15.2b, Повтор «Один раз»: исправление поля даты Implementation Plan (+8 more)

### Community 45 - "Чекбокс «Запретить создание скриншотов» и кнопка «Удалить скриншоты» — короткий дизайн"
Cohesion: 0.22
Nodes (8): Намерение, Не делаем, Оговорки, Подходы, Проверка, Цели, Чекбокс «Запретить создание скриншотов» и кнопка «Удалить скриншоты» — короткий дизайн, Что решил пользователь

### Community 46 - "Localizer.Apply"
Cohesion: 0.07
Nodes (22): ImportDialog, Selected, EventItemTemplateSelector, CreateTemplate, EntryTemplate, HistoryTemplate, HotkeyCreateMarker, HotkeyItemTemplateSelector (+14 more)

### Community 47 - "WindowPickerDialog"
Cohesion: 0.06
Nodes (28): Monitor, Proc, Selected, Title, bd, BtnCancel, BtnOk, ModeCombo (+20 more)

### Community 48 - "Удаление существующих триггеров событий — короткий дизайн"
Cohesion: 0.14
Nodes (13): `EventDialog.xaml.cs`, `MainWindow.xaml.cs`, `Settings.cs`, Антицели, Намерение, Не цели, Ограничения, Подходы (+5 more)

### Community 50 - "Решение"
Cohesion: 0.18
Nodes (10): 1. Граница данных, 2. Версия, 3. Свежесть бинарников, 4. Харнессы в репозитории, 5. Локализация и XAML, Намерение, Ограничения, Политика данных и релиз (+2 more)

### Community 51 - "DesktopCapture.PhysicalMonitorRects"
Cohesion: 0.17
Nodes (9): DesktopRect, Height, Width, DisplayDevices, DisplayModes, NativeDisplay, DEVMODE, DISPLAY_DEVICE (+1 more)

### Community 52 - "BackupManifest"
Cohesion: 0.22
Nodes (9): BackupManifest, checksums, created, events, hotkeys, presets, settings, version (+1 more)

### Community 53 - "Дизайн: исправление голосовых команд (этап 49)"
Cohesion: 0.17
Nodes (11): 1. Чистые функции (без диска и без UI), 2. Грамматика, 3. Конечный автомат wake-окна, 4. Вызов правил, Дизайн: исправление голосовых команд (этап 49), Причины в текущем коде, Проблема, Решение (подход А) (+3 more)

### Community 54 - "EventDialog.BtnOk_Click"
Cohesion: 0.13
Nodes (12): Global Constraints, Review Focus, Task 1: UI «Простого» и отступы редакторов, Task 2: Локализация новых подписей, Task 3: Полная верификация, Единицы простоя и отступы редакторов — Implementation Plan, Task 12: Диалог правила — типизированные редакторы и задержка, Code-behind (`EventDialog.xaml.cs`) (+4 more)

### Community 55 - "AGENTS.md — проект Desktop Schematics"
Cohesion: 0.12
Nodes (16): AGENTS.md — проект Desktop Schematics, Визуальные изменения, Жёсткие запреты, Жёсткие запреты, Код и архитектура, Память, Полезные детали, Публикация (+8 more)

### Community 57 - "ProfileStore.Load"
Cohesion: 0.14
Nodes (15): BindingProfiles, Global Constraints, Review Focus, Task 1: Модель, помощник и обратная совместимость, Task 2: Диалоги — режим, профиль и чекбоксы, Task 3: Применение профиля в горячих клавишах и событиях, Task 4: Обновление устаревшего утверждения плана, версия и релиз 0.0.11b, Task 5: GUI-проверка создания карточек (+7 more)

### Community 58 - "CheckBox"
Cohesion: 0.14
Nodes (14): ApplyIconsCheck, ApplySchemeCheck, ApplyWindowsCheck, PreviewIconsCheck, PreviewSchemeCheck, PreviewWindowsCheck, SettingsAutostart, SettingsBackground (+6 more)

### Community 59 - "[Monitor0]"
Cohesion: 0.05
Nodes (36): BitsPerPixel, DisplayFlags, DisplayFrequency, DisplayOrientation, Height, MonitorID, Name, PositionX (+28 more)

### Community 62 - "[Monitor0]"
Cohesion: 0.05
Nodes (36): BitsPerPixel, DisplayFlags, DisplayFrequency, DisplayOrientation, Height, MonitorID, Name, PositionX (+28 more)

### Community 63 - "ComboBox"
Cohesion: 0.19
Nodes (9): bd, CardBorder, DetailsBorder, SchemePicker, SettingsLangCombo, SettingsThemeCombo, VoiceDeviceCombo, Border (+1 more)

### Community 64 - "EventDialog.AddTimeButton_Click"
Cohesion: 0.18
Nodes (7): AddTimeButton, BtnCancel, BtnOk, CommandMicButton, TypeCombo, WakeWordMicButton, Button

### Community 65 - "WindowLayoutStore.List"
Cohesion: 0.21
Nodes (3): Task 2: Реализация подменю (GREEN), Проверка, Решения

### Community 66 - "EventBinding"
Cohesion: 0.06
Nodes (39): EventBinding, delay, enabled, icons, param, profile, profileIcons, profileMode (+31 more)

### Community 68 - "Подменю «Пресеты» в трее — короткий дизайн"
Cohesion: 0.25
Nodes (7): Намерение, Не делаем, Ограничения, Подменю «Пресеты» в трее — короткий дизайн, Подход, Проверка, Цели

### Community 70 - "MainWindow"
Cohesion: 0.07
Nodes (9): MainWindow, SelectedEvent, SelectedHotkey, SelectedIcon, SelectedProfile, SelectedWindow, PickerCreateText, SelectedRunInBackground (+1 more)

### Community 71 - "EventRecord"
Cohesion: 0.12
Nodes (12): EventRecord, Param, Preset, Result, Time, Type, EventStoreData, history (+4 more)

### Community 72 - "ListBox"
Cohesion: 0.33
Nodes (6): EventList, HotkeyList, IconList, ProfilesList, WindowList, ListBox

### Community 73 - "Model"
Cohesion: 0.22
Nodes (6): Model, Review Focus, Task 1: Vosk P/Invoke-обёртка и нативная библиотека, Task 2: Модель рядом с exe и в установщике, Task 3: Выбор движка по языку приложения, Task 5: Сборка, установщик, проверки, релиз 0.0.14.3b (CLOSED)

### Community 76 - "Global Constraints"
Cohesion: 0.33
Nodes (5): Global Constraints, Profiles Compact Apply Implementation Plan, Task 1: RED-харнес компактной панели, Task 2: GREEN — правка XAML, Task 3: Релиз 0.0.12.11b

### Community 108 - "HotkeyDialog"
Cohesion: 0.13
Nodes (6): ComboText, HotkeyDialog, KBDLLHOOKSTRUCT, LowLevelKeyboardProc, Result, TextBox

### Community 131 - "SpkModel"
Cohesion: 0.09
Nodes (8): Vosk, SpkModel, Vosk, EndpointerMode, DEFAULT, LONG, SHORT, VERY_LONG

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

### Community 142 - "Дизайн: пикер схем на вкладке «Схема»"
Cohesion: 0.29
Nodes (6): Дизайн: пикер схем на вкладке «Схема», Намерение и причина, Не-цели / анти-цели, Ограничения, Цели, Что остаётся исполнителю

### Community 143 - "StackPanel"
Cohesion: 0.40
Nodes (5): DetailsPanel, EditorList, PreviewOnlyPanel, ProfileCard, StackPanel

### Community 145 - "HotkeyBinding"
Cohesion: 0.11
Nodes (13): HotkeyBinding, combo, enabled, icons, profile, profileIcons, profileMode, profileScheme (+5 more)

### Community 149 - "IconLayoutStore"
Cohesion: 0.13
Nodes (14): MonitorRef, IconLayoutStore, Dir, ShotsDir, Global Constraints, Independent Types (Scheme / Icons / Windows) Implementation Plan, Review Focus, Task 1: Scheme type and SchemeStore (+6 more)

### Community 151 - "Review Focus"
Cohesion: 0.25
Nodes (7): Global Constraints, Review Focus, Task 1: RED-харнесы, Task 2: XAML «Значки» и «Окна», Task 3: Обработчики, Task 4: Релиз 0.0.12.9b, Кнопки «Создать» и контекстное меню в «Значках» / «Окнах» Implementation Plan

### Community 152 - "Review Focus"
Cohesion: 0.29
Nodes (6): Global Constraints, [Preset Wording Cleanup] Implementation Plan, Review Focus, Task 1: Харнесы на формулировки (RED), Task 2: Правки live-текста, Task 3: Чистка мёртвых записей

### Community 153 - "Review Focus"
Cohesion: 0.18
Nodes (10): File ownership (не_crossing), Global Constraints, Review Focus, Task A — Инфраструктура, версия, установщик, тесты, документы, Task B — Локализация, мелочи UX, разбиение ShotViewer, Task C — Backup v2, Task D — Поведение приложения, Task E — Уборка мёртвого кода (+2 more)

### Community 154 - "ProcessTrigger"
Cohesion: 0.36
Nodes (3): ProcessTrigger, Global Constraints, Окна и событие «Процесс» Implementation Plan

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

### Community 166 - "Loc.T"
Cohesion: 0.10
Nodes (6): RenameDialog, Result, Loc, Task 3: Логика пикера, Как это делается (решённые детали), Что меняется ( пользовательские тексты )

### Community 168 - "Дизайн: плотное расположение списков в диалогах"
Cohesion: 0.29
Nodes (6): Дизайн: плотное расположение списков в диалогах, Макет, Намерение, Ограничения, Подходы, Решение

### Community 173 - "Дорожная карта идей — Desktop Schematics"
Cohesion: 0.02
Nodes (91): Где мы сейчас, Дорожная карта идей — Desktop Schematics, Критерий готовности любого этапа, Принципы приоритизации, Этап 0 — Уборка формулировок и харнес локализации (релиз 0.0.12.11b), Этап 100 — Векторные пиктограммы типов в списках, Этап 101 — Мягкие тени у всплывающих слоёв, Этап 102 — Семантическая палитра для проверок и ошибок (+83 more)

### Community 174 - "Review Focus"
Cohesion: 0.25
Nodes (7): Global Constraints, Review Focus, Task 1: Харнес визуальных правок (RED), Task 2: XAML-правки, Task 3: GREEN и сборка, Task 4: Релиз 0.0.12.3b, UI Design Fixes Implementation Plan

### Community 176 - "VoiceTriggerService.CapturePhrase"
Cohesion: 0.25
Nodes (6): VoskDictationEngine, Self-review, Task 1: Сервис одноразового диктанта, Global Constraints, Vosk Russian Dictation Implementation Plan, Техническое решение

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
Cohesion: 0.29
Nodes (6): Global Constraints, Review Focus, Task 2: Общий предпросмотр без дублирования, Task 4: DATA-политика и совместимость, Task 5: Релиз `0.0.10b`, Профили Implementation Plan

### Community 181 - "ProfileBinding"
Cohesion: 0.12
Nodes (18): ProfileItem, DisplayName, Info, CompatibilityResult, ProfileCompatibility, ProfileBinding, applyIcons, applyScheme (+10 more)

### Community 184 - "Дизайн: тёмная тема окна «О программе»"
Cohesion: 0.29
Nodes (6): Дизайн: тёмная тема окна «О программе», Намерение, Подходы, Релиз, Решение, Скриншоты и макет

### Community 186 - "Голосовые команды — дизайн"
Cohesion: 0.25
Nodes (7): Голосовые команды — дизайн, Два режима голосового события, Микрофон и настройки, Ограничения и риски, Подходы и почему выбран этот, Цель и зачем, Что остаётся на этап планирования

### Community 188 - "RowDefinition"
Cohesion: 0.67
Nodes (3): LogRow, PreviewRow, RowDefinition

### Community 189 - "PreviewHelper.RenderMonitors"
Cohesion: 0.31
Nodes (4): 0.0.10b — 22.11.2026, PreviewHelper, Этап 11 — Предпросмотр «до/после» профиля, Подходы

### Community 190 - "EventDialog.EventDialog"
Cohesion: 0.27
Nodes (6): Description, NameMarks, Task 2: Модель и хранилище событий, Task 1: Модель, хранилище и метки имён, Модель и хранилище — новый файл `Events.cs`, Модель и данные

### Community 191 - "Review Focus"
Cohesion: 0.11
Nodes (17): Global Constraints, Review Focus, Task 10: Общая верификация фазы детекторов, Task 13: Главное окно — редактирование, дублирование, карточка, Reload, Task 14: История — поле `Param` в записи и дедупликация, Task 15: Интеграция, полный прогон, деплой, Task 1: Модель правила — `param`, `delay`, шесть типов, валидация, Task 2: Локализация новых типов и редакторов (+9 more)

### Community 192 - "Дизайн: кнопки голосового ввода в диалоге события (этап 50)"
Cohesion: 0.25
Nodes (7): Где меняется интерфейс, Дизайн: кнопки голосового ввода в диалоге события (этап 50), Запрос, Поведение, Подходы, Тесты, Что не меняется

### Community 193 - "Tools.NormalizeBindingJson"
Cohesion: 0.20
Nodes (8): Global Constraints, Review Focus, Self-Review, Task 1: RED-харнес совместимости формата, Task 2: помощник нормализации и точки загрузки, Task 3: переименование поля и обновление ожиданий харнесов, Task 4: релиз 0.0.13b и полная проверка, Переименование поля привязок `preset` → `scheme` Implementation Plan

### Community 194 - "MainWindow.BtnWindowSaveCurrent_Click"
Cohesion: 0.20
Nodes (7): WindowItem, DisplayName, Name, Saved, WindowEntry, WindowLayout, Решения (приняты пользователем или зафиксированы как мои)

### Community 195 - "Дизайн: единицы простоя и отступы редакторов событий"
Cohesion: 0.22
Nodes (8): Approaches, Goals, Non-goals, Дизайн: единицы простоя и отступы редакторов событий, Намерение, Ограничения, Текущее состояние, Что остаётся исполнителю

### Community 196 - "Значки: переименовать «Загрузить» в «Применить» — дизайн"
Cohesion: 0.25
Nodes (7): Значки: переименовать «Загрузить» в «Применить» — дизайн, Намерение, Ограничения, Одобренный макет, Подходы, Решение, Что остаётся исполнителю

### Community 197 - "Дизайн: колонка «События» (вкладка «Сценарии»)"
Cohesion: 0.14
Nodes (13): Анти-цели, Дизайн: колонка «События» (вкладка «Сценарии»), Локализация, Мои решения (можно поправить), Намерение и почему, Не-цели, Общий путь применения, Ограничения (+5 more)

### Community 199 - "Дизайн: русский голосовой ввод через Vosk (этап 51)"
Cohesion: 0.13
Nodes (14): Выбор движка, Дизайн: русский голосовой ввод через Vosk (этап 51), Жизненный цикл, Запрос, Конструкция, Подходы, Проверки, Релиз (+6 more)

### Community 200 - "Дизайн: polish блока «Повтор» в диалоге «Событие»"
Cohesion: 0.25
Nodes (7): Дизайн: polish блока «Повтор» в диалоге «Событие», Намерение, Не-цели, Подходы, Решения, Цели, Что остаётся исполнителю

### Community 202 - "Новые триггеры событий — дизайн"
Cohesion: 0.10
Nodes (20): UI (`EventDialog.xaml`, `EventDialog.xaml.cs`), Антицели, Архитектура детекции, Вычислитель условий (новый файл `EventTriggers.cs`, добавить в `csproj`), Главное окно (`MainWindow.xaml.cs`), Локализация (`Settings.cs`), Менеджер (`Events.cs`, `EventManager`), Модель (`Events.cs`) (+12 more)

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
Cohesion: 0.23
Nodes (10): AppUiSettings, ForbidScreenshots, Marks, RunInBackground, ShowLog, Этап 105 — Призрак текущего состояния под схемой, Этап 41 — Режим «только чтение», Этап 42 — Палитра команд в фоновом режиме (+2 more)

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
Cohesion: 0.20
Nodes (5): WakeWordBox, EventDialog, Binding, Review Focus, Task 2: Кнопки микрофона в `EventDialog`

### Community 213 - "Review Focus"
Cohesion: 0.25
Nodes (7): Global Constraints, Review Focus, Task 1: RED-харнес ширины предпросмотра, Task 2: GREEN — масштаб по ширине и прокрутка, Task 3: Релиз `0.0.14.4b`, Task 5: Подпись предпросмотра в левом верхнем углу (дополнение к релизу 0.0.14.4b), Ширина предпросмотра схемы в «Профилях»: Implementation Plan

### Community 214 - "Review Focus"
Cohesion: 0.33
Nodes (5): Global Constraints, Review Focus, Task 1: Публичные документы, лицензия и инструкция публикации, Task 2: Скрипт публикации по allowlist и защита от утечек, Публикация Desktop Schematics (приватная разработка + выборочные публичные версии) Implementation Plan

### Community 216 - "RoutedEventArgs"
Cohesion: 0.07
Nodes (18): Global Constraints, Review Focus, Task 1: RED-харнесс и регистрация, Task 2: GREEN — модель, UI, guards, удаление, Task 3: проверки и деплой, Настройки скриншотов Implementation Plan, Global Constraints, Review Focus (+10 more)

### Community 217 - "Исправление голосовых команд (этап 49) — план реализации"
Cohesion: 0.40
Nodes (4): Global Constraints, Review Focus, Task 2: `EventManager.FindVoiceRules` и вызов всех совпадающих правил, Исправление голосовых команд (этап 49) — план реализации

### Community 218 - "Профили в меню трея — дизайн"
Cohesion: 0.33
Nodes (5): Ограничения, Проверки, Профили в меню трея — дизайн, Решение о применении, Цель

### Community 220 - "Review Focus"
Cohesion: 0.25
Nodes (7): Global Constraints, Review Focus, Task 1: RED-харнес, Task 2: GREEN — XAML вкладки «Профили», Task 3: GREEN — C#-логика, Task 4: Релиз `0.0.14.3b`, Профили и предпросмотр: Implementation Plan

### Community 221 - "Профили и предпросмотр: независимость чекбоксов, клик по снимку, снимки значков"
Cohesion: 0.40
Nodes (4): Намерение, Ограничения и не-цели, Профили и предпросмотр: независимость чекбоксов, клик по снимку, снимки значков, Цели

### Community 223 - "verify_ui_design_fixes.ps1"
Cohesion: 0.67
Nodes (5): CheckCombosLeft(), CheckSpacing(), CheckVerticalGap(), Slice(), TagOf()

### Community 224 - "EventStore"
Cohesion: 0.26
Nodes (5): Description, EventStore, HistoryPath, Marker, `Events.cs`

### Community 226 - "ProfilePreviewCanvas"
Cohesion: 0.50
Nodes (4): ActualWidth, ProfilePreviewCanvas, SchemeCanvas, Canvas

### Community 231 - "Спека: уборка формулировок «Пресет» в интерфейсе"
Cohesion: 0.40
Nodes (4): Acceptance, Почему, Спека: уборка формулировок «Пресет» в интерфейсе, Что НЕ меняется

### Community 239 - "ForegroundTrigger"
Cohesion: 0.24
Nodes (7): ForegroundTrigger, Review Focus, Task 1: Модель и валидация, Task 2: Детектор «Процесс», Task 3: Диалоги, Task 4: Применение раскладки окон, Task 5: Релиз

### Community 241 - "Привязка профилей к горячим клавишам и событиям — дизайн"
Cohesion: 0.22
Nodes (8): Валидация, Модель и данные, Подход (вариант 1, выбран пользователем), Привязка профилей к горячим клавишам и событиям — дизайн, Применение, Проверки, Цель, Что не входит

### Community 243 - "Дизайн: выбор раскладки окон и событие «Процесс»"
Cohesion: 0.29
Nodes (6): Дизайн: выбор раскладки окон и событие «Процесс», Намерение, Ограничения, Подходы, Цели, Что остаётся исполнителю

### Community 244 - "IconItem"
Cohesion: 0.50
Nodes (4): IconItem, DisplayName, Name, Saved

## Knowledge Gaps
- **214 isolated node(s):** `Run`, `DatePicker`, `ListBox`, `Label`, `Binding` (+209 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 1273 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **108 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `MainWindow` connect `MainWindow` to `MainWindow.MainWindow`, `MainWindow.xaml.cs`, `Window`, `Window`, `Window`, `List`, `MainWindow.IconPreview_Click`, `Scheme`, `Tools`, `HotkeyBinding`, `Log.Write`, `MainWindow.BuildEditorPanel`, `Loc.T`, `MainWindow.RenderScheme`, `WindowPickerDialog`, `ProfileBinding`, `ProfileStore.Load`, `SelectionChangedEventArgs`, `PreviewHelper.RenderMonitors`, `WindowLayoutStore.List`, `EventBinding`, `MainWindow.BtnWindowSaveCurrent_Click`, `ShotViewer`, `MainWindow.RenderProfilePreview`, `RoutedEventArgs`, `Профили в меню трея — дизайн`, `IconItem`?**
  _High betweenness centrality (0.146) - this node is a cross-community bridge._
- **Are the 10 inferred relationships involving `MainWindow` (e.g. with `App.ShowMain()` and `Task 4: EventManager и общий путь применения`) actually correct?**
  _`MainWindow` has 10 INFERRED edges - model-reasoned connections that need verification._
- **What connects `Run`, `DatePicker`, `ListBox` to the rest of the system?**
  _214 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `WindowLayoutStore` be split into smaller, more focused modules?**
  _Cohesion score 0.10160427807486631 - nodes in this community are weakly interconnected._
- **Why does `EventBinding` connect `EventBinding` to `MainWindow.MainWindow`, `MainWindow.xaml.cs`, `List`, `EventTriggers.IsTrue`, `SchemeStore`, `Log.Write`, `ProcessTrigger`, `VoiceTriggerService.Stop`, `VoiceTriggerService`, `VoiceSettings`, `EventManager`, `Дизайн: исправление голосовых команд (этап 49)`, `EventDialog.BtnOk_Click`, `ProfileStore.Load`, `EventDialog.EventDialog`, `Review Focus`, `Tools.NormalizeBindingJson`, `MainWindow`, `EventRecord`, `Новые триггеры событий — дизайн`, `Спека: переименование поля привязок `preset` → `scheme``, `EventDialog`, `Исправление голосовых команд (этап 49) — план реализации`, `EventStore`, `Кнопки голосового ввода в диалоге события — план реализации`, `ForegroundTrigger`, `Привязка профилей к горячим клавишам и событиям — дизайн`?**
  _High betweenness centrality (0.068) - this node is a cross-community bridge._
- **Are the 32 inferred relationships involving `EventBinding` (e.g. with `EventDialog.BtnOk_Click()` and `Task 2: Модель и хранилище событий`) actually correct?**
  _`EventBinding` has 32 INFERRED edges - model-reasoned connections that need verification._
- **Should `steps` be split into smaller, more focused modules?**
  _Cohesion score 0.13333333333333333 - nodes in this community are weakly interconnected._