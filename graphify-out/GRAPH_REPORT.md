# Graph Report - Desktop Schematics  (2026-11-22)

## Corpus Check
- 177 files · ~115,394 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 30 file(s) not represented in the graph (top: .dll 23, .exe 4, (none) 2)

## Summary
- 1927 nodes · 4371 edges · 169 communities (77 shown, 92 thin omitted)
- Extraction: 91% EXTRACTED · 9% INFERRED · 0% AMBIGUOUS · INFERRED: 407 edges (avg confidence: 0.91)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `66c7ef61`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- MainWindow.RefreshEvents
- IntPtr
- steps
- MainWindow.xaml.cs
- List
- Hotkey docs: dialog and icons
- Window
- [General]
- HotkeyDialog
- WindowPickerDialog
- WindowLayoutStore.ReadData
- EventBinding
- История изменений
- App
- Log.Write
- Tasks 4–9: шесть изолированных детекторов (параллельная фаза)
- Dark.xaml
- Light.xaml
- DesktopCapture
- App.StartBackgroundManagers
- Hotkey design docs
- Scheme and snap docs
- Window
- Review Focus
- TextBlock
- BackupService
- Deferred settings docs
- Settings tab docs
- VoiceTriggerService
- EventManager
- [Monitor0]
- Loc.T
- PreviewCanvas
- ResourceDictionary
- [Setup]
- AppUiSettings
- Новые триггеры событий — дизайн
- WaveInStream
- Window
- ShotViewer
- run.py
- WindowLayout
- MainWindow.BuildEditorPanel
- EventDialog
- MainTabs
- PresetDialog
- RowDefinition
- Удаление существующих триггеров событий — короткий дизайн
- Решение
- Task 3: UI колонки «События» и диалог
- PresetStore
- Border
- Дизайн: единицы простоя и отступы редакторов событий
- AGENTS.md — проект Desktop Schematics
- ForegroundTrigger
- IconPreviewImage
- CheckBox
- MainWindow
- WindowEntryDto
- HotkeyManager
- DesktopCapture.PhysicalMonitorRects
- ComboBox
- PresetDialog.BtnSave_Click
- Решение
- Дизайн: колонка «События» (вкладка «Сценарии»)
- LogBox
- RoutedEventArgs
- MainWindow.RefreshSettingsUi
- HotkeyBinding
- ListBox
- EventRecord
- Preset
- Src
- EventDialog.BuildParam
- [DesktopOK]
- WindowPickerDialog.BtnOk_Click
- Review Focus
- DetailsPanel
- Автоматическое восстановление касания мониторов — короткий дизайн
- Вертикальные разграничители колонок в диалоге «Выбор окон»
- WindowList
- Window
- Передача состояния — Desktop Schematics
- Tools.SafeName
- NameMarks.PresetName
- TextBox
- AppSettings
- Подменю «Пресеты» в трее — короткий дизайн
- EventFile
- Дизайн: выбор раскладки окон и событие «Процесс»
- SelectAllCheck
- Идеи для будущего развития Desktop Schematics
- AddTimeButton
- EnabledCheck
- AutoStart
- TimeList
- D
- Program.Main
- DelayLabel

## God Nodes (most connected - your core abstractions)
1. `MainWindow` - 186 edges
2. `Window` - 94 edges
3. `EventBinding` - 57 edges
4. `ShotViewer` - 44 edges
5. `WindowLayoutStore` - 42 edges
6. `MonitorPresets` - 41 edges
7. `BackupService` - 41 edges
8. `Preset` - 41 edges
9. `Window` - 40 edges
10. `App` - 39 edges

## Surprising Connections (you probably didn't know these)
- `Task 3: Каркас вычислителя условий и регистрация файлов в csproj` --references--> `EventBinding`  [INFERRED]
  docs/superpowers/plans/2026-11-20-new-event-triggers.md → Desktop Schematics/Events.cs
- `Не делаем` --references--> `DesktopCapture`  [INFERRED]
  docs/superpowers/specs/2026-11-21-screenshot-settings-design.md → Desktop Schematics/Services.Capture.cs
- `Task 2: Модель и хранилище событий` --references--> `EventBinding`  [INFERRED]
  docs/superpowers/plans/2026-11-20-events-hybrid.md → Desktop Schematics/Events.cs
- `Task 3: UI колонки «События» и диалог` --references--> `EventBinding`  [INFERRED]
  docs/superpowers/plans/2026-11-20-events-hybrid.md → Desktop Schematics/Events.cs
- `Task 4: EventManager и общий путь применения` --references--> `EventBinding`  [INFERRED]
  docs/superpowers/plans/2026-11-20-events-hybrid.md → Desktop Schematics/Events.cs

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **Deferred settings apply flow** — docs_superpowers_plans_2026_11_20_settings_apply_pending_state, docs_superpowers_plans_2026_11_20_settings_apply_has_pending_changes, docs_superpowers_plans_2026_11_20_settings_apply_update_pending_markers, docs_superpowers_plans_2026_11_20_settings_apply_apply_pending_settings, docs_superpowers_plans_2026_11_20_settings_apply_dirty_markers [EXTRACTED 1.00]
- **Hotkey binding application flow** — docs_superpowers_plans_2026_11_19_hotkeys_hotkey_binding, docs_superpowers_plans_2026_11_19_hotkeys_hotkey_store, docs_superpowers_plans_2026_11_19_hotkeys_hotkey_manager, docs_superpowers_specs_2026_11_19_hotkeys_design_apply_preset_in_background, docs_superpowers_plans_2026_11_19_hotkeys_hotkey_dialog [EXTRACTED 1.00]
- **Icon operations in the Presets tab** — docs_superpowers_plans_2026_11_19_icon_buttons_btn_icons_apply, docs_superpowers_specs_2026_11_19_icon_buttons_design_btn_icons_load, docs_superpowers_plans_2026_11_19_icon_buttons_icon_layout_store, docs_superpowers_specs_2026_11_19_icon_buttons_design_icon_sidecars [EXTRACTED 1.00]

## Communities (169 total, 92 thin omitted)

### Community 1 - "IntPtr"
Cohesion: 0.14
Nodes (9): WindowInfo, WindowLayoutStore, Dir, EnumWindowsProc, MonitorInfo, NativePoint, NativeRect, Path (+1 more)

### Community 2 - "steps"
Cohesion: 0.13
Nodes (14): runs-on, steps, jobs, build-and-verify, name, on, pull_request, push (+6 more)

### Community 4 - "List"
Cohesion: 0.07
Nodes (24): MonitorInfo, Header, OrientIndex, Summary, MonitorService, StateCheck, CfgMonitor, PresetLayout (+16 more)

### Community 5 - "Hotkey docs: dialog and icons"
Cohesion: 0.08
Nodes (31): FromPreset / None constants, IconCombo, IconLayoutStore.List, verify_hotkey_dialog_two_choices.ps1, BtnIconsApply_Click, DesktopOkLoad, IconLayoutStore, Icon library (IconList) (+23 more)

### Community 6 - "Window"
Cohesion: 0.07
Nodes (48): EventTypeName, HotkeyTooltip, DisplayName, enabled, Info, IsMouseOver, Preset, Result (+40 more)

### Community 7 - "[General]"
Cohesion: 0.09
Nodes (22): AlwaysOnTop, AlwaysOnTopMonitorPreview, AutoRefresh, CopySetMonitorsMode, DrawCursorPreview, HideInactiveMonitors, LoadConfigUseMonitorID, LoadConfigUseSerialNumber (+14 more)

### Community 8 - "HotkeyDialog"
Cohesion: 0.11
Nodes (6): ComboText, HotkeyDialog, KBDLLHOOKSTRUCT, LowLevelKeyboardProc, Result, TextBox

### Community 9 - "WindowPickerDialog"
Cohesion: 0.18
Nodes (9): WindowPickerDialog, AllChecked, Mode, PickerRow, Monitor, Proc, Selected, Title (+1 more)

### Community 11 - "EventBinding"
Cohesion: 0.11
Nodes (15): EventBinding, delay, enabled, icons, param, preset, type, voiceMode (+7 more)

### Community 12 - "История изменений"
Cohesion: 0.17
Nodes (11): 0.0.6 beta — 22.11.2026, 0.0.7 beta — 22.11.2026, 0.0.8.1b — 22.11.2026, 0.0.8.2b — 22.11.2026, 0.0.8.3b — 22.11.2026, 0.0.8.4b — 22.11.2026, 0.0.8b — 22.11.2026, 0.0.9.1b — 22.11.2026 (+3 more)

### Community 13 - "App"
Cohesion: 0.07
Nodes (11): Application, App, Global Constraints, Self-Review (заполняется автором плана), Подменю «Значки» и «Окна» в меню трея — план реализации, Global Constraints, Review Focus, Task 1: RED-харнесс для подменю «Пресеты» (+3 more)

### Community 15 - "Log.Write"
Cohesion: 0.13
Nodes (9): Tools, Dok, EventsDir, HotkeysDir, Mmt, PresetFilesDir, PresetsDir, SettingsPath (+1 more)

### Community 16 - "Tasks 4–9: шесть изолированных детекторов (параллельная фаза)"
Cohesion: 0.16
Nodes (10): IdleTrigger, LASTINPUTINFO, Task 10: Общая верификация фазы детекторов, Task 4: `EventTriggers.Schedule.cs` — расписание, Task 5: `EventTriggers.Idle.cs` — простой, Task 6: `EventTriggers.Power.cs` — питание, Task 7: `EventTriggers.Monitor.cs` — конкретный монитор, Task 8: `EventTriggers.Foreground.cs` — приложение в фокусе (+2 more)

### Community 19 - "DesktopCapture"
Cohesion: 0.11
Nodes (4): Структура, DesktopCapture, EnumMonitorProc, EnumWindowsProc

### Community 20 - "App.StartBackgroundManagers"
Cohesion: 0.28
Nodes (4): Description, EventStore, HistoryPath, Marker

### Community 21 - "Hotkey design docs"
Cohesion: 0.25
Nodes (11): AppSettings.Hotkeys, HotkeyBinding, HotkeyDialog, HotkeyManager, HotkeyStore, MOD_NOREPEAT / WM_HOTKEY dedupe, Scenarios tab (Сценарии), app.settings.json hotkeys key (+3 more)

### Community 22 - "Scheme and snap docs"
Cohesion: 0.22
Nodes (11): RenderScheme, SchemeCanvas, Scheme panning, schemePanX / schemePanY, FinishDrag, No gaps / no overlaps invariant, RectFits, SnapToggle (+3 more)

### Community 23 - "Window"
Cohesion: 0.13
Nodes (26): DelayPanel, ForegroundCombo, ForegroundModeCombo, ForegroundPanel, IconCombo, IdlePanel, MonitorCombo, MonitorPanel (+18 more)

### Community 24 - "Review Focus"
Cohesion: 0.18
Nodes (9): Global Constraints, Review Focus, Task 13: Главное окно — редактирование, дублирование, карточка, Reload, Task 14: История — поле `Param` в записи и дедупликация, Task 15: Интеграция, полный прогон, деплой, Task 1: Модель правила — `param`, `delay`, шесть типов, валидация, Task 2: Локализация новых типов и редакторов, Task 3: Каркас вычислителя условий и регистрация файлов в csproj (+1 more)

### Community 25 - "TextBlock"
Cohesion: 0.14
Nodes (15): Description, EventText, HotkeyText, IconDetails, IconPreviewHint, LangLabel, LogLabel, PreviewHint (+7 more)

### Community 26 - "BackupService"
Cohesion: 0.05
Nodes (23): EventTypeNameConverter, HotkeyTooltipConverter, BackupService, BackupManifest, checksums, created, events, hotkeys (+15 more)

### Community 27 - "Deferred settings docs"
Cohesion: 0.31
Nodes (9): ApplyPendingSettings, BtnSettingsApply, Dirty markers (Accent), HasPendingChanges, Pending settings state, RebuildUiPublic, SettingsThemeCombo / SettingsLangCombo, UpdatePendingMarkers (+1 more)

### Community 28 - "Settings tab docs"
Cohesion: 0.32
Nodes (8): AppUiSettings, Loc.En localization, NameMarks / Marks, RebuildUi tab restoration, ShowLog, app.ui.settings.json, NameMarks, Settings tab (fifth tab)

### Community 29 - "VoiceTriggerService"
Cohesion: 0.08
Nodes (27): VoiceTriggerService, Instance, IsListening, WaveInCaps, VoiceSettings, allowRecording, deviceIndex, language (+19 more)

### Community 30 - "EventManager"
Cohesion: 0.28
Nodes (3): EventManager, Task 11: `EventManager` — таймер, состояния, задержка B, гейтирование, `Events.cs`

### Community 31 - "[Monitor0]"
Cohesion: 0.15
Nodes (12): BitsPerPixel, DisplayFlags, DisplayFrequency, DisplayOrientation, Height, MonitorID, Name, PositionX (+4 more)

### Community 32 - "Loc.T"
Cohesion: 0.11
Nodes (4): PickerCreateText, RenameDialog, Result, Loc

### Community 33 - "PreviewCanvas"
Cohesion: 0.67
Nodes (3): PreviewCanvas, SchemeCanvas, Canvas

### Community 34 - "ResourceDictionary"
Cohesion: 0.09
Nodes (25): HasItems, IsDropDownOpen, IsReadOnly, IsSubmenuOpen, ViewportSize, arrow, bd, box (+17 more)

### Community 35 - "[Setup]"
Cohesion: 0.06
Nodes (30): if CurPageID, if CurUninstallStep, english.DesktopIcon, english.ProgramFilesError, russian.DesktopIcon, russian.ProgramFilesError, [Code], [CustomMessages] (+22 more)

### Community 36 - "AppUiSettings"
Cohesion: 0.14
Nodes (15): AppUiSettings, ForbidScreenshots, Marks, RunInBackground, ShowLog, Global Constraints, Настройки скриншотов Implementation Plan, Намерение (+7 more)

### Community 37 - "Новые триггеры событий — дизайн"
Cohesion: 0.14
Nodes (13): Антицели, Архитектура детекции, Намерение, Не цели, Новые триггеры событий — дизайн, Ограничения, Подходы, Почему (+5 more)

### Community 38 - "WaveInStream"
Cohesion: 0.07
Nodes (13): WaveInStream, CanRead, CanSeek, CanWrite, GCHeader, Owner, Pointer, Length (+5 more)

### Community 39 - "Window"
Cohesion: 0.17
Nodes (11): Monitor, Proc, Selected, Title, bd, ModeCombo, MonitorColumn, Window (+3 more)

### Community 40 - "ShotViewer"
Cohesion: 0.08
Nodes (6): ShotViewer, CompareShot, Category, DisplayName, Name, Path

### Community 42 - "WindowLayout"
Cohesion: 0.25
Nodes (7): WindowEntry, WindowLayout, WindowLayoutDto, mode, name, savedAt, windows

### Community 43 - "MainWindow.BuildEditorPanel"
Cohesion: 0.15
Nodes (9): EditableMonitor, Global Constraints, Review Focus, Task 1: RED-харнесс проверки связности схемы, Task 2: GREEN — реализация автоисправления, Task 3: Проверки и деплой, Автоматическое восстановление касания мониторов — план реализации, Решение (+1 more)

### Community 46 - "PresetDialog"
Cohesion: 0.05
Nodes (35): ImportDialog, Selected, EventItemTemplateSelector, CreateTemplate, EntryTemplate, HistoryTemplate, HotkeyCreateMarker, HotkeyItemTemplateSelector (+27 more)

### Community 47 - "RowDefinition"
Cohesion: 0.67
Nodes (3): LogRow, PreviewRow, RowDefinition

### Community 48 - "Удаление существующих триггеров событий — короткий дизайн"
Cohesion: 0.14
Nodes (13): `EventDialog.xaml.cs`, `MainWindow.xaml.cs`, `Settings.cs`, Антицели, Намерение, Не цели, Ограничения, Подходы (+5 more)

### Community 50 - "Решение"
Cohesion: 0.18
Nodes (10): 1. Граница данных, 2. Версия, 3. Свежесть бинарников, 4. Харнессы в репозитории, 5. Локализация и XAML, Намерение, Ограничения, Политика данных и релиз (+2 more)

### Community 51 - "Task 3: UI колонки «События» и диалог"
Cohesion: 0.22
Nodes (8): EventCreateMarker, Global Constraints, Review Focus, Task 1: Общий стиль карточки привязки, Task 3: UI колонки «События» и диалог, Task 4: EventManager и общий путь применения, Task 5: Локализация и итоговая проверка, События и карточки сценариев: Implementation Plan

### Community 53 - "Border"
Cohesion: 0.50
Nodes (4): bd, CardBorder, DetailsBorder, Border

### Community 54 - "Дизайн: единицы простоя и отступы редакторов событий"
Cohesion: 0.25
Nodes (7): Approaches, Goals, Non-goals, Дизайн: единицы простоя и отступы редакторов событий, Намерение, Ограничения, Что остаётся исполнителю

### Community 55 - "AGENTS.md — проект Desktop Schematics"
Cohesion: 0.13
Nodes (14): AGENTS.md — проект Desktop Schematics, Жёсткие запреты, Жёсткие запреты, Код и архитектура, Память, Полезные детали, Рабочий процесс (важно), Сборка (+6 more)

### Community 56 - "ForegroundTrigger"
Cohesion: 0.14
Nodes (10): ForegroundTrigger, ProcessTrigger, Global Constraints, Review Focus, Task 1: Модель и валидация, Task 2: Детектор «Процесс», Task 3: Диалоги, Task 4: Применение раскладки окон (+2 more)

### Community 57 - "IconPreviewImage"
Cohesion: 0.67
Nodes (3): IconPreviewImage, WindowPreviewImage, Image

### Community 58 - "CheckBox"
Cohesion: 0.20
Nodes (10): ApplyWithIconsCheck, SettingsAutostart, SettingsBackground, SettingsForbidScreenshots, SettingsMarks, SettingsShowLog, ShowLabelsCheck, SnapToggle (+2 more)

### Community 59 - "MainWindow"
Cohesion: 0.07
Nodes (8): MainWindow, SelectedEvent, SelectedHotkey, SelectedIcon, PreviewLabels, Selected, SelectedWindow, SelectedRunInBackground

### Community 60 - "WindowEntryDto"
Cohesion: 0.18
Nodes (11): WindowEntryDto, height, maximized, minimized, monitor, path, proc, title (+3 more)

### Community 62 - "DesktopCapture.PhysicalMonitorRects"
Cohesion: 0.17
Nodes (8): DesktopRect, Height, Width, DisplayDevices, DisplayModes, NativeDisplay, DEVMODE, DISPLAY_DEVICE

### Community 63 - "ComboBox"
Cohesion: 0.33
Nodes (6): IconPresetPicker, PresetPicker, SettingsLangCombo, SettingsThemeCombo, VoiceDeviceCombo, ComboBox

### Community 65 - "Решение"
Cohesion: 0.25
Nodes (8): UI (`EventDialog.xaml`, `EventDialog.xaml.cs`), Вычислитель условий (новый файл `EventTriggers.cs`, добавить в `csproj`), Главное окно (`MainWindow.xaml.cs`), Локализация (`Settings.cs`), Менеджер (`Events.cs`, `EventManager`), Модель (`Events.cs`), Решение, Харнессы (`Temp\opencode`)

### Community 66 - "Дизайн: колонка «События» (вкладка «Сценарии»)"
Cohesion: 0.20
Nodes (9): Анти-цели, Дизайн: колонка «События» (вкладка «Сценарии»), Мои решения (можно поправить), Намерение и почему, Не-цели, Ограничения, Подходы (рассмотрены), Цели (+1 more)

### Community 68 - "RoutedEventArgs"
Cohesion: 0.09
Nodes (5): Review Focus, Task 1: RED-харнесс и регистрация, Task 2: GREEN — модель, UI, guards, удаление, Task 3: проверки и деплой, Детали реализации

### Community 70 - "MainWindow.RefreshSettingsUi"
Cohesion: 0.17
Nodes (11): Global Constraints, Review Focus, Task 1: RED-харнесс, Task 2: GREEN-реализация и проверки, Чекбокс «Работать в фоне» Implementation Plan, Намерение, Ограничения и проверка, Отклонённые подходы (+3 more)

### Community 71 - "HotkeyBinding"
Cohesion: 0.18
Nodes (9): HotkeyBinding, combo, Description, enabled, icons, preset, windows, HotkeyStore (+1 more)

### Community 72 - "ListBox"
Cohesion: 0.33
Nodes (6): EventList, HotkeyList, IconList, PresetList, WindowList, ListBox

### Community 73 - "EventRecord"
Cohesion: 0.13
Nodes (14): EventRecord, Param, Preset, Result, Time, Type, EventStoreData, history (+6 more)

### Community 76 - "Preset"
Cohesion: 0.18
Nodes (11): Preset, created, desktopok, DisplayName, extendFirst, iconLayout, iconsSaved, Info (+3 more)

### Community 108 - "EventDialog.BuildParam"
Cohesion: 0.15
Nodes (13): Global Constraints, Review Focus, Task 1: UI «Простого» и отступы редакторов, Task 2: Локализация новых подписей, Task 3: Полная верификация, Единицы простоя и отступы редакторов — Implementation Plan, Task 12: Диалог правила — типизированные редакторы и задержка, Code-behind (`EventDialog.xaml.cs`) (+5 more)

### Community 131 - "WindowPickerDialog.BtnOk_Click"
Cohesion: 0.40
Nodes (3): BtnCancel, BtnOk, Button

### Community 135 - "Review Focus"
Cohesion: 0.29
Nodes (6): Global Constraints, Review Focus, Task 1: RED-харнесс разграничителей, Task 2: GREEN — XAML, Task 3: проверки, деплой, Граф, коммит, Разграничители колонок в «Выборе окон» Implementation Plan

### Community 136 - "DetailsPanel"
Cohesion: 0.67
Nodes (3): DetailsPanel, EditorList, StackPanel

### Community 137 - "Автоматическое восстановление касания мониторов — короткий дизайн"
Cohesion: 0.33
Nodes (5): Автоматическое восстановление касания мониторов — короткий дизайн, Намерение, Оговорки, Подход, Проверка

### Community 138 - "Вертикальные разграничители колонок в диалоге «Выбор окон»"
Cohesion: 0.33
Nodes (5): Вертикальные разграничители колонок в диалоге «Выбор окон», Намерение, Ограничения, Подходы, Решение

### Community 143 - "Window"
Cohesion: 0.21
Nodes (10): BtnCancel, BtnOk, ErrorText, IconCombo, PresetCombo, Window, WindowCombo, Button (+2 more)

### Community 145 - "Передача состояния — Desktop Schematics"
Cohesion: 0.29
Nodes (6): Важные пути, Команды, Оговорки и ловушки, Передача состояния — Desktop Schematics, Правила пользователя (действуют), Текущее состояние

### Community 150 - "NameMarks.PresetName"
Cohesion: 0.20
Nodes (10): IconItem, DisplayName, Name, Saved, WindowItem, DisplayName, Name, Saved (+2 more)

### Community 151 - "TextBox"
Cohesion: 0.24
Nodes (8): CommandBox, DelayBox, HourCombo, IdleTextBox, MinuteCombo, PowerPercentBox, WakeWordBox, TextBox

### Community 152 - "AppSettings"
Cohesion: 0.31
Nodes (7): AppSettings, EffectiveLang, EffectiveTheme, English, Hotkeys, Lang, Theme

### Community 153 - "Подменю «Пресеты» в трее — короткий дизайн"
Cohesion: 0.25
Nodes (7): Намерение, Не делаем, Ограничения, Подменю «Пресеты» в трее — короткий дизайн, Подход, Проверка, Цели

### Community 154 - "EventFile"
Cohesion: 0.50
Nodes (3): EventFile, history, rules

### Community 155 - "Дизайн: выбор раскладки окон и событие «Процесс»"
Cohesion: 0.25
Nodes (7): Дизайн: выбор раскладки окон и событие «Процесс», Намерение, Ограничения, Подходы, Решения, Цели, Что остаётся исполнителю

### Community 158 - "Идеи для будущего развития Desktop Schematics"
Cohesion: 0.33
Nodes (5): 1. Профили / «рабочие режимы» — рекомендуется начать с этого, 2. Безопасное применение / Undo, 3. Умное расписание, 4. Перенос настроек одним файлом, Идеи для будущего развития Desktop Schematics

### Community 159 - "AddTimeButton"
Cohesion: 0.40
Nodes (4): AddTimeButton, BtnCancel, BtnOk, Button

### Community 160 - "EnabledCheck"
Cohesion: 0.30
Nodes (5): EnabledCheck, ErrorText, TimeErrorText, CheckBox, TextBlock

## Knowledge Gaps
- **187 isolated node(s):** `ListBox`, `Label`, `CheckBox`, `Binding`, `type` (+182 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 737 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **92 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `MainWindow` connect `MainWindow` to `MainWindow.RefreshEvents`, `MainWindow.xaml.cs`, `List`, `Window`, `HotkeyDialog`, `EventBinding`, `MainWindow.Warn`, `Log.Write`, `NameMarks.PresetName`, `Loc.T`, `ShotViewer`, `MainWindow.BuildEditorPanel`, `PresetDialog`, `Task 3: UI колонки «События» и диалог`, `PresetDialog.BtnSave_Click`, `RoutedEventArgs`, `MainWindow.RefreshSettingsUi`, `HotkeyBinding`, `Preset`?**
  _High betweenness centrality (0.181) - this node is a cross-community bridge._
- **Are the 5 inferred relationships involving `MainWindow` (e.g. with `App.ShowMain()` and `Task 4: EventManager и общий путь применения`) actually correct?**
  _`MainWindow` has 5 INFERRED edges - model-reasoned connections that need verification._
- **What connects `ListBox`, `Label`, `CheckBox` to the rest of the system?**
  _187 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `IntPtr` be split into smaller, more focused modules?**
  _Cohesion score 0.14444444444444443 - nodes in this community are weakly interconnected._
- **Why does `Window` connect `Window` to `PreviewCanvas`, `LogBox`, `RoutedEventArgs`, `DetailsPanel`, `ListBox`, `MainTabs`, `RowDefinition`, `Border`, `TextBlock`, `CheckBox`, `MainWindow`, `IconPreviewImage`, `ComboBox`?**
  _High betweenness centrality (0.075) - this node is a cross-community bridge._
- **Should `steps` be split into smaller, more focused modules?**
  _Cohesion score 0.13333333333333333 - nodes in this community are weakly interconnected._
- **Why does `EventBinding` connect `EventBinding` to `MainWindow.RefreshEvents`, `Решение`, `MainWindow.xaml.cs`, `EventRecord`, `EventDialog`, `App`, `Tasks 4–9: шесть изолированных детекторов (параллельная фаза)`, `Task 3: UI колонки «События» и диалог`, `App.StartBackgroundManagers`, `NameMarks.PresetName`, `ForegroundTrigger`, `Review Focus`, `EventFile`, `MainWindow`, `VoiceTriggerService`, `EventManager`?**
  _High betweenness centrality (0.066) - this node is a cross-community bridge._