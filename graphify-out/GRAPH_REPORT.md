# Graph Report - Desktop Schematics  (2026-11-22)

## Corpus Check
- 190 files · ~120,572 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 32 file(s) not represented in the graph (top: .dll 23, .exe 6, (none) 2)

## Summary
- 2061 nodes · 4710 edges · 173 communities (77 shown, 96 thin omitted)
- Extraction: 91% EXTRACTED · 9% INFERRED · 0% AMBIGUOUS · INFERRED: 442 edges (avg confidence: 0.91)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `75f98e01`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- PresetStore.LoadAll
- IntPtr
- steps
- MainWindow.xaml.cs
- List
- Hotkey docs: dialog and icons
- Window
- [General]
- HotkeyDialog
- WindowPickerDialog
- Window
- EventBinding
- История изменений
- App
- RoutedEventArgs
- Tools
- Tasks 4–9: шесть изолированных детекторов (параллельная фаза)
- Dark.xaml
- Light.xaml
- DesktopCapture
- AppUiSettings
- Hotkey design docs
- Scheme and snap docs
- Window
- ProfileBinding
- TextBlock
- BackupService
- Deferred settings docs
- Settings tab docs
- VoiceTriggerService
- EventManager
- [Monitor0]
- Loc.T
- ShotViewer.IconShots
- ResourceDictionary
- [Setup]
- MainWindow.ApplyPendingSettings
- Новые триггеры событий — дизайн
- WaveInStream
- AppSettings
- ShotViewer
- run.py
- NameMarks.SchemeName
- MainWindow.BuildEditorPanel
- EventDialog
- Review Focus
- Localizer.Apply
- ImportDialog.ImportDialog
- Удаление существующих триггеров событий — короткий дизайн
- Решение
- PresetDialog
- ForegroundTrigger
- Canvas
- EventDialog.BuildParam
- AGENTS.md — проект Desktop Schematics
- Program.Main
- Window
- CheckBox
- MainWindow.MainWindow
- WindowEntryDto
- WindowLayoutStore.List
- Log.Write
- ComboBox
- MainWindow
- Дизайн: колонка «События» (вкладка «Сценарии»)
- ProfileDialog
- Подменю «Пресеты» в трее — короткий дизайн
- Профили / рабочие режимы — дизайн
- HotkeyBinding
- ListBox
- EventRecord
- Preset
- Src
- [DesktopOK]
- ProfileCompatibility.Check
- Review Focus
- PreviewHelper.RenderMonitors
- MainWindow.IconPreview_Click
- Вертикальные разграничители колонок в диалоге «Выбор окон»
- D
- DetailsPanel
- Передача состояния — Desktop Schematics
- IconLayoutStore
- ProfileItem
- TextBox
- Review Focus
- WindowLayoutStore.ShotPathOf
- Автоматическое восстановление касания мониторов — короткий дизайн
- Type
- BackupManifest
- Border
- Идеи для будущего развития Desktop Schematics
- AddTimeButton
- ErrorText
- LogBox
- TimeList
- MainTabs
- DelayLabel

## God Nodes (most connected - your core abstractions)
1. `MainWindow` - 203 edges
2. `Window` - 110 edges
3. `EventBinding` - 57 edges
4. `MonitorPresets` - 46 edges
5. `ShotViewer` - 44 edges
6. `WindowLayoutStore` - 42 edges
7. `BackupService` - 41 edges
8. `Preset` - 41 edges
9. `Window` - 40 edges
10. `Button` - 40 edges

## Surprising Connections (you probably didn't know these)
- `Task 3: Каркас вычислителя условий и регистрация файлов в csproj` --references--> `EventBinding`  [INFERRED]
  docs/superpowers/plans/2026-11-20-new-event-triggers.md → Desktop Schematics/Events.cs
- `0.0.10b — 22.11.2026` --references--> `PreviewHelper`  [INFERRED]
  CHANGELOG.md → Desktop Schematics/PreviewHelper.cs
- `Не делаем` --references--> `DesktopCapture`  [INFERRED]
  docs/superpowers/specs/2026-11-21-screenshot-settings-design.md → Desktop Schematics/Services.Capture.cs
- `Подход к предпросмотру` --references--> `ShotViewer`  [INFERRED]
  docs/superpowers/specs/2026-11-22-profiles-design.md → Desktop Schematics/ShotViewer.Bounds.cs
- `Task 2: Модель и хранилище событий` --references--> `EventBinding`  [INFERRED]
  docs/superpowers/plans/2026-11-20-events-hybrid.md → Desktop Schematics/Events.cs

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **Deferred settings apply flow** — docs_superpowers_plans_2026_11_20_settings_apply_pending_state, docs_superpowers_plans_2026_11_20_settings_apply_has_pending_changes, docs_superpowers_plans_2026_11_20_settings_apply_update_pending_markers, docs_superpowers_plans_2026_11_20_settings_apply_apply_pending_settings, docs_superpowers_plans_2026_11_20_settings_apply_dirty_markers [EXTRACTED 1.00]
- **Hotkey binding application flow** — docs_superpowers_plans_2026_11_19_hotkeys_hotkey_binding, docs_superpowers_plans_2026_11_19_hotkeys_hotkey_store, docs_superpowers_plans_2026_11_19_hotkeys_hotkey_manager, docs_superpowers_specs_2026_11_19_hotkeys_design_apply_preset_in_background, docs_superpowers_plans_2026_11_19_hotkeys_hotkey_dialog [EXTRACTED 1.00]
- **Icon operations in the Presets tab** — docs_superpowers_plans_2026_11_19_icon_buttons_btn_icons_apply, docs_superpowers_specs_2026_11_19_icon_buttons_design_btn_icons_load, docs_superpowers_plans_2026_11_19_icon_buttons_icon_layout_store, docs_superpowers_specs_2026_11_19_icon_buttons_design_icon_sidecars [EXTRACTED 1.00]

## Communities (173 total, 96 thin omitted)

### Community 1 - "IntPtr"
Cohesion: 0.11
Nodes (9): HotkeyManager, WindowLayoutStore, Dir, EnumWindowsProc, MonitorInfo, NativePoint, NativeRect, Path (+1 more)

### Community 2 - "steps"
Cohesion: 0.13
Nodes (14): runs-on, steps, jobs, build-and-verify, name, on, pull_request, push (+6 more)

### Community 4 - "List"
Cohesion: 0.07
Nodes (23): MonitorInfo, Header, OrientIndex, Summary, MonitorService, StateCheck, CfgMonitor, PresetLayout (+15 more)

### Community 5 - "Hotkey docs: dialog and icons"
Cohesion: 0.08
Nodes (31): FromPreset / None constants, IconCombo, IconLayoutStore.List, verify_hotkey_dialog_two_choices.ps1, BtnIconsApply_Click, DesktopOkLoad, IconLayoutStore, Icon library (IconList) (+23 more)

### Community 6 - "Window"
Cohesion: 0.06
Nodes (53): EventTypeName, HotkeyTooltip, DisplayName, enabled, Info, IsMouseOver, Preset, Result (+45 more)

### Community 7 - "[General]"
Cohesion: 0.09
Nodes (22): AlwaysOnTop, AlwaysOnTopMonitorPreview, AutoRefresh, CopySetMonitorsMode, DrawCursorPreview, HideInactiveMonitors, LoadConfigUseMonitorID, LoadConfigUseSerialNumber (+14 more)

### Community 8 - "HotkeyDialog"
Cohesion: 0.08
Nodes (16): BtnCancel, BtnOk, ComboText, ErrorText, IconCombo, PresetCombo, Window, WindowCombo (+8 more)

### Community 9 - "WindowPickerDialog"
Cohesion: 0.06
Nodes (28): Monitor, Proc, Selected, Title, WindowInfo, bd, BtnCancel, BtnOk (+20 more)

### Community 10 - "Window"
Cohesion: 0.17
Nodes (14): ApplyIconsCheck, ApplySchemeCheck, ApplyWindowsCheck, CancelButton, IconsList, NameBox, OkButton, SchemeList (+6 more)

### Community 11 - "EventBinding"
Cohesion: 0.10
Nodes (19): EventBinding, delay, Description, enabled, icons, param, preset, type (+11 more)

### Community 12 - "История изменений"
Cohesion: 0.12
Nodes (16): 0.0.10.1b — 22.11.2026, 0.0.10.2b — 22.11.2026, 0.0.10b — 22.11.2026, 0.0.6 beta — 22.11.2026, 0.0.8.1b — 22.11.2026, 0.0.8.2b — 22.11.2026, 0.0.8.3b — 22.11.2026, 0.0.8.4b — 22.11.2026 (+8 more)

### Community 15 - "Tools"
Cohesion: 0.13
Nodes (10): Tools, Dok, EventsDir, HotkeysDir, Mmt, PresetFilesDir, PresetsDir, SettingsPath (+2 more)

### Community 16 - "Tasks 4–9: шесть изолированных детекторов (параллельная фаза)"
Cohesion: 0.16
Nodes (10): IdleTrigger, LASTINPUTINFO, Task 10: Общая верификация фазы детекторов, Task 4: `EventTriggers.Schedule.cs` — расписание, Task 5: `EventTriggers.Idle.cs` — простой, Task 6: `EventTriggers.Power.cs` — питание, Task 7: `EventTriggers.Monitor.cs` — конкретный монитор, Task 8: `EventTriggers.Foreground.cs` — приложение в фокусе (+2 more)

### Community 19 - "DesktopCapture"
Cohesion: 0.08
Nodes (11): Структура, DesktopCapture, DesktopRect, Height, Width, EnumMonitorProc, EnumWindowsProc, DisplayDevices (+3 more)

### Community 20 - "AppUiSettings"
Cohesion: 0.14
Nodes (15): AppUiSettings, ForbidScreenshots, Marks, RunInBackground, ShowLog, Global Constraints, Настройки скриншотов Implementation Plan, Намерение (+7 more)

### Community 21 - "Hotkey design docs"
Cohesion: 0.25
Nodes (11): AppSettings.Hotkeys, HotkeyBinding, HotkeyDialog, HotkeyManager, HotkeyStore, MOD_NOREPEAT / WM_HOTKEY dedupe, Scenarios tab (Сценарии), app.settings.json hotkeys key (+3 more)

### Community 22 - "Scheme and snap docs"
Cohesion: 0.22
Nodes (11): RenderScheme, SchemeCanvas, Scheme panning, schemePanX / schemePanY, FinishDrag, No gaps / no overlaps invariant, RectFits, SnapToggle (+3 more)

### Community 23 - "Window"
Cohesion: 0.13
Nodes (26): DelayPanel, ForegroundCombo, ForegroundModeCombo, ForegroundPanel, IconCombo, IdlePanel, MonitorCombo, MonitorPanel (+18 more)

### Community 24 - "ProfileBinding"
Cohesion: 0.18
Nodes (10): ProfileBinding, applyIcons, applyScheme, applyWindows, icons, name, scheme, windows (+2 more)

### Community 25 - "TextBlock"
Cohesion: 0.12
Nodes (17): Description, EventText, HotkeyText, IconDetails, IconPreviewHint, LangLabel, LogLabel, PreviewHint (+9 more)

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
Cohesion: 0.08
Nodes (16): EventManager, MonitorTrigger, EventTriggers, PowerTrigger, ScheduleTrigger, VoiceTrigger, Global Constraints, Review Focus (+8 more)

### Community 31 - "[Monitor0]"
Cohesion: 0.15
Nodes (12): BitsPerPixel, DisplayFlags, DisplayFrequency, DisplayOrientation, Height, MonitorID, Name, PositionX (+4 more)

### Community 32 - "Loc.T"
Cohesion: 0.23
Nodes (3): PickerCreateText, RenameDialog, Result

### Community 33 - "ShotViewer.IconShots"
Cohesion: 0.21
Nodes (5): CompareShot, Category, DisplayName, Name, Path

### Community 34 - "ResourceDictionary"
Cohesion: 0.09
Nodes (25): HasItems, IsDropDownOpen, IsReadOnly, IsSubmenuOpen, ViewportSize, arrow, bd, box (+17 more)

### Community 35 - "[Setup]"
Cohesion: 0.06
Nodes (30): if CurPageID, if CurUninstallStep, english.DesktopIcon, english.ProgramFilesError, russian.DesktopIcon, russian.ProgramFilesError, [Code], [CustomMessages] (+22 more)

### Community 36 - "MainWindow.ApplyPendingSettings"
Cohesion: 0.09
Nodes (16): Review Focus, Task 1: RED-харнесс и регистрация, Task 2: GREEN — модель, UI, guards, удаление, Task 3: проверки и деплой, Global Constraints, Review Focus, Task 1: RED-харнесс, Task 2: GREEN-реализация и проверки (+8 more)

### Community 37 - "Новые триггеры событий — дизайн"
Cohesion: 0.15
Nodes (12): Антицели, Архитектура детекции, Намерение, Не цели, Новые триггеры событий — дизайн, Ограничения, Подходы, Почему (+4 more)

### Community 38 - "WaveInStream"
Cohesion: 0.07
Nodes (13): WaveInStream, CanRead, CanSeek, CanWrite, GCHeader, Owner, Pointer, Length (+5 more)

### Community 39 - "AppSettings"
Cohesion: 0.31
Nodes (7): AppSettings, EffectiveLang, EffectiveTheme, English, Hotkeys, Lang, Theme

### Community 42 - "NameMarks.SchemeName"
Cohesion: 0.13
Nodes (19): Description, EventCreateMarker, IconItem, DisplayName, Name, Saved, WindowItem, DisplayName (+11 more)

### Community 43 - "MainWindow.BuildEditorPanel"
Cohesion: 0.13
Nodes (10): EditableMonitor, Global Constraints, Review Focus, Task 1: RED-харнесс проверки связности схемы, Task 2: GREEN — реализация автоисправления, Task 3: Проверки и деплой, Автоматическое восстановление касания мониторов — план реализации, Решение (+2 more)

### Community 44 - "EventDialog"
Cohesion: 0.25
Nodes (3): EventDialog, Binding, Task 12: Диалог правила — типизированные редакторы и задержка

### Community 45 - "Review Focus"
Cohesion: 0.18
Nodes (10): File ownership (не_crossing), Global Constraints, Review Focus, Task A — Инфраструктура, версия, установщик, тесты, документы, Task B — Локализация, мелочи UX, разбиение ShotViewer, Task C — Backup v2, Task D — Поведение приложения, Task E — Уборка мёртвого кода (+2 more)

### Community 46 - "Localizer.Apply"
Cohesion: 0.09
Nodes (20): EventItemTemplateSelector, CreateTemplate, EntryTemplate, HistoryTemplate, HotkeyCreateMarker, HotkeyItemTemplateSelector, CreateTemplate, EntryTemplate (+12 more)

### Community 47 - "ImportDialog.ImportDialog"
Cohesion: 0.50
Nodes (3): LogRow, PreviewRow, RowDefinition

### Community 48 - "Удаление существующих триггеров событий — короткий дизайн"
Cohesion: 0.14
Nodes (13): `EventDialog.xaml.cs`, `MainWindow.xaml.cs`, `Settings.cs`, Антицели, Намерение, Не цели, Ограничения, Подходы (+5 more)

### Community 50 - "Решение"
Cohesion: 0.18
Nodes (10): 1. Граница данных, 2. Версия, 3. Свежесть бинарников, 4. Харнессы в репозитории, 5. Локализация и XAML, Намерение, Ограничения, Политика данных и релиз (+2 more)

### Community 51 - "PresetDialog"
Cohesion: 0.27
Nodes (4): ImportDialog, Selected, PresetDialog, Row

### Community 52 - "ForegroundTrigger"
Cohesion: 0.15
Nodes (9): ForegroundTrigger, ProcessTrigger, Global Constraints, Review Focus, Task 1: Модель и валидация, Task 2: Детектор «Процесс», Task 4: Применение раскладки окон, Task 5: Релиз (+1 more)

### Community 53 - "Canvas"
Cohesion: 0.50
Nodes (4): PreviewCanvas, ProfilePreviewCanvas, SchemeCanvas, Canvas

### Community 54 - "EventDialog.BuildParam"
Cohesion: 0.10
Nodes (19): Global Constraints, Review Focus, Task 1: UI «Простого» и отступы редакторов, Task 2: Локализация новых подписей, Task 3: Полная верификация, Единицы простоя и отступы редакторов — Implementation Plan, Approaches, Code-behind (`EventDialog.xaml.cs`) (+11 more)

### Community 55 - "AGENTS.md — проект Desktop Schematics"
Cohesion: 0.13
Nodes (14): AGENTS.md — проект Desktop Schematics, Жёсткие запреты, Жёсткие запреты, Код и архитектура, Память, Полезные детали, Рабочий процесс (важно), Сборка (+6 more)

### Community 57 - "Window"
Cohesion: 0.18
Nodes (11): BtnCancel, BtnSave, DesktopOkBox, ExtendFirstBox, MonList, NameBox, Window, Button (+3 more)

### Community 58 - "CheckBox"
Cohesion: 0.12
Nodes (16): ApplyIconsCheck, ApplySchemeCheck, ApplyWindowsCheck, ApplyWithIconsCheck, PreviewIconsCheck, PreviewSchemeCheck, PreviewWindowsCheck, SettingsAutostart (+8 more)

### Community 60 - "WindowEntryDto"
Cohesion: 0.09
Nodes (20): WindowDataDto, layouts, WindowEntry, WindowEntryDto, height, maximized, minimized, monitor (+12 more)

### Community 61 - "WindowLayoutStore.List"
Cohesion: 0.09
Nodes (20): Task 3: Диалоги, Локализация, Монтаж в коде, Намерение, Не делаем, Ограничения / оговорки, Подменю «Значки», Подменю «Значки» и «Окна» в меню трея — короткий дизайн (+12 more)

### Community 62 - "Log.Write"
Cohesion: 0.21
Nodes (3): 0.0.7 beta — 22.11.2026, Log, DisplayModes

### Community 63 - "ComboBox"
Cohesion: 0.33
Nodes (6): IconPresetPicker, PresetPicker, SettingsLangCombo, SettingsThemeCombo, VoiceDeviceCombo, ComboBox

### Community 64 - "MainWindow"
Cohesion: 0.05
Nodes (9): MainWindow, SelectedEvent, SelectedHotkey, SelectedIcon, PreviewLabels, Selected, SelectedProfile, SelectedWindow (+1 more)

### Community 66 - "Дизайн: колонка «События» (вкладка «Сценарии»)"
Cohesion: 0.20
Nodes (9): Анти-цели, Дизайн: колонка «События» (вкладка «Сценарии»), Мои решения (можно поправить), Намерение и почему, Не-цели, Ограничения, Подходы (рассмотрены), Цели (+1 more)

### Community 67 - "ProfileDialog"
Cohesion: 0.21
Nodes (3): SelectedPresetName, ProfileDialog, Chosen

### Community 68 - "Подменю «Пресеты» в трее — короткий дизайн"
Cohesion: 0.25
Nodes (7): Намерение, Не делаем, Ограничения, Подменю «Пресеты» в трее — короткий дизайн, Подход, Проверка, Цели

### Community 70 - "Профили / рабочие режимы — дизайн"
Cohesion: 0.18
Nodes (9): Интерфейс, Метки имён, Подход к предпросмотру, Проверка совместимости по мониторам, Проверки, Профили / рабочие режимы — дизайн, Релиз, Цель (+1 more)

### Community 71 - "HotkeyBinding"
Cohesion: 0.14
Nodes (8): HotkeyBinding, combo, enabled, icons, preset, windows, HotkeyStore, Marker

### Community 72 - "ListBox"
Cohesion: 0.29
Nodes (7): EventList, HotkeyList, IconList, PresetList, ProfilesList, WindowList, ListBox

### Community 73 - "EventRecord"
Cohesion: 0.12
Nodes (17): EventRecord, Param, Preset, Result, Time, Type, EventStoreData, history (+9 more)

### Community 76 - "Preset"
Cohesion: 0.15
Nodes (12): MonitorRef, Preset, created, desktopok, DisplayName, extendFirst, iconLayout, iconsSaved (+4 more)

### Community 135 - "Review Focus"
Cohesion: 0.29
Nodes (6): Global Constraints, Review Focus, Task 1: RED-харнесс разграничителей, Task 2: GREEN — XAML, Task 3: проверки, деплой, Граф, коммит, Разграничители колонок в «Выборе окон» Implementation Plan

### Community 137 - "MainWindow.IconPreview_Click"
Cohesion: 0.40
Nodes (4): IconPreviewImage, ProfilePreviewImage, WindowPreviewImage, Image

### Community 138 - "Вертикальные разграничители колонок в диалоге «Выбор окон»"
Cohesion: 0.33
Nodes (5): Вертикальные разграничители колонок в диалоге «Выбор окон», Намерение, Ограничения, Подходы, Решение

### Community 143 - "DetailsPanel"
Cohesion: 0.67
Nodes (3): DetailsPanel, EditorList, StackPanel

### Community 145 - "Передача состояния — Desktop Schematics"
Cohesion: 0.29
Nodes (6): Важные пути, Команды, Оговорки и ловушки, Передача состояния — Desktop Schematics, Правила пользователя (действуют), Текущее состояние

### Community 150 - "ProfileItem"
Cohesion: 0.67
Nodes (3): ProfileItem, DisplayName, Info

### Community 151 - "TextBox"
Cohesion: 0.24
Nodes (8): CommandBox, DelayBox, HourCombo, IdleTextBox, MinuteCombo, PowerPercentBox, WakeWordBox, TextBox

### Community 152 - "Review Focus"
Cohesion: 0.29
Nodes (6): Global Constraints, Review Focus, Task 1: RED-харнесс для подменю «Пресеты», Task 2: GREEN — модель, харнесс-помощник и CreateTray, Task 3: Проверки и деплой, Подменю «Пресеты» в трее Implementation Plan

### Community 153 - "WindowLayoutStore.ShotPathOf"
Cohesion: 0.20
Nodes (7): Global Constraints, Review Focus, Task 2: Общий предпросмотр без дублирования, Task 3: Вкладка «Профили», диалог и применение, Task 4: DATA-политика и совместимость, Task 5: Релиз `0.0.10b`, Профили Implementation Plan

### Community 154 - "Автоматическое восстановление касания мониторов — короткий дизайн"
Cohesion: 0.33
Nodes (5): Автоматическое восстановление касания мониторов — короткий дизайн, Намерение, Оговорки, Подход, Проверка

### Community 156 - "BackupManifest"
Cohesion: 0.22
Nodes (9): BackupManifest, checksums, created, events, hotkeys, presets, settings, version (+1 more)

### Community 157 - "Border"
Cohesion: 0.50
Nodes (4): bd, CardBorder, DetailsBorder, Border

### Community 158 - "Идеи для будущего развития Desktop Schematics"
Cohesion: 0.33
Nodes (5): 1. Профили / «рабочие режимы» — рекомендуется начать с этого, 2. Безопасное применение / Undo, 3. Умное расписание, 4. Перенос настроек одним файлом, Идеи для будущего развития Desktop Schematics

### Community 159 - "AddTimeButton"
Cohesion: 0.40
Nodes (4): AddTimeButton, BtnCancel, BtnOk, Button

### Community 160 - "ErrorText"
Cohesion: 0.67
Nodes (3): ErrorText, TimeErrorText, TextBlock

### Community 169 - "DelayLabel"
Cohesion: 0.33
Nodes (4): DelayLabel, EnabledCheck, CheckBox, Label

## Knowledge Gaps
- **199 isolated node(s):** `ListBox`, `Label`, `CheckBox`, `Binding`, `type` (+194 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 778 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **96 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `MainWindow` connect `MainWindow` to `MainWindow.xaml.cs`, `List`, `Window`, `PreviewHelper.RenderMonitors`, `MainWindow.IconPreview_Click`, `HotkeyDialog`, `EventBinding`, `App`, `RoutedEventArgs`, `ProfileItem`, `ProfileBinding`, `Loc.T`, `MainWindow.ApplyPendingSettings`, `ShotViewer`, `NameMarks.SchemeName`, `MainWindow.BuildEditorPanel`, `PresetDialog`, `MainWindow.MainWindow`, `Dictionary`, `ProfileDialog`, `HotkeyBinding`, `Preset`, `MainWindow.EditEvent`?**
  _High betweenness centrality (0.193) - this node is a cross-community bridge._
- **Are the 5 inferred relationships involving `MainWindow` (e.g. with `App.ShowMain()` and `Task 4: EventManager и общий путь применения`) actually correct?**
  _`MainWindow` has 5 INFERRED edges - model-reasoned connections that need verification._
- **What connects `ListBox`, `Label`, `CheckBox` to the rest of the system?**
  _199 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `IntPtr` be split into smaller, more focused modules?**
  _Cohesion score 0.10606060606060606 - nodes in this community are weakly interconnected._
- **Why does `Window` connect `Window` to `MainWindow`, `LogBox`, `ListBox`, `MainWindow.IconPreview_Click`, `MainTabs`, `RoutedEventArgs`, `DetailsPanel`, `ImportDialog.ImportDialog`, `Canvas`, `TextBlock`, `CheckBox`, `Border`, `ComboBox`?**
  _High betweenness centrality (0.068) - this node is a cross-community bridge._
- **Should `steps` be split into smaller, more focused modules?**
  _Cohesion score 0.13333333333333333 - nodes in this community are weakly interconnected._
- **Why does `EventDialog` connect `EventDialog` to `MainWindow.xaml.cs`, `List`, `TimeList`, `EventBinding`, `MainWindow.EditEvent`, `PresetDialog`, `Window`, `EventDialog.BuildParam`, `TextBox`, `AddTimeButton`?**
  _High betweenness centrality (0.053) - this node is a cross-community bridge._