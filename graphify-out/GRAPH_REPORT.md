# Graph Report - Desktop Schematics  (2026-11-22)

## Corpus Check
- 165 files · ~109,626 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 30 file(s) not represented in the graph (top: .dll 23, .exe 4, (none) 2)

## Summary
- 1802 nodes · 4120 edges · 149 communities (66 shown, 83 thin omitted)
- Extraction: 91% EXTRACTED · 9% INFERRED · 0% AMBIGUOUS · INFERRED: 373 edges (avg confidence: 0.9)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `1d86e00c`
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
- WindowLayoutStore.Load
- EventBinding
- 0.0.7 beta — 22.11.2026
- App
- Log.Write
- Tasks 4–9: шесть изолированных детекторов (параллельная фаза)
- Dark.xaml
- Light.xaml
- DesktopCapture
- EventTriggers.IsTrue
- Hotkey design docs
- Scheme and snap docs
- Window
- EventManager
- TextBlock
- BackupService
- Deferred settings docs
- Settings tab docs
- DesktopCapture.PhysicalMonitorRects
- HotkeyManager
- [Monitor0]
- Loc.T
- PreviewCanvas
- ResourceDictionary
- [Setup]
- AppUiSettings
- Новые триггеры событий — дизайн
- Ellipse
- Review Focus
- ShotViewer
- run.py
- Window
- MainWindow.BuildEditorPanel
- EventDialog
- MainTabs
- EventItemTemplateSelector
- ImportDialog.ImportDialog
- Удаление существующих триггеров событий — короткий дизайн
- Решение
- EventStore
- Preset
- Border
- Дизайн: единицы простоя и отступы редакторов событий
- AGENTS.md — проект Desktop Schematics
- ForegroundTrigger
- IconPreviewImage
- CheckBox
- MainWindow
- WindowEntryDto
- BackupManifest
- PresetDialog
- ComboBox
- Дизайн: карточки в колонке «Горячие клавиши»
- ProcessTrigger
- Дизайн: колонка «События» (вкладка «Сценарии»)
- LogBox
- MainWindow.ApplyPendingSettings
- ImportDialog
- HotkeyBinding
- ListBox
- PresetDialog.BtnSave_Click
- Verify-Lib.ps1
- AutoStart
- [DesktopOK]
- Type
- Review Focus
- DetailsPanel
- Автоматическое восстановление касания мониторов — короткий дизайн
- Вертикальные разграничители колонок в диалоге «Выбор окон»
- Localizer.Apply
- Автоматическое восстановление касания мониторов — план реализации
- Передача состояния — Desktop Schematics

## God Nodes (most connected - your core abstractions)
1. `MainWindow` - 184 edges
2. `Window` - 104 edges
3. `EventBinding` - 50 edges
4. `ShotViewer` - 44 edges
5. `WindowLayoutStore` - 42 edges
6. `BackupService` - 41 edges
7. `Preset` - 41 edges
8. `App` - 39 edges
9. `MonitorPresets` - 38 edges
10. `MonitorService` - 36 edges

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

## Communities (149 total, 83 thin omitted)

### Community 1 - "IntPtr"
Cohesion: 0.14
Nodes (9): WindowInfo, WindowLayoutStore, Dir, EnumWindowsProc, MonitorInfo, NativePoint, NativeRect, Path (+1 more)

### Community 2 - "steps"
Cohesion: 0.13
Nodes (14): runs-on, steps, jobs, build-and-verify, name, on, pull_request, push (+6 more)

### Community 3 - "MainWindow.xaml.cs"
Cohesion: 0.15
Nodes (3): MonitorPresets, D, WaitCondition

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
Cohesion: 0.08
Nodes (16): BtnCancel, BtnOk, ComboText, ErrorText, IconCombo, PresetCombo, Window, WindowCombo (+8 more)

### Community 9 - "WindowPickerDialog"
Cohesion: 0.07
Nodes (27): Monitor, Proc, Selected, Title, bd, BtnCancel, BtnOk, ModeCombo (+19 more)

### Community 10 - "WindowLayoutStore.Load"
Cohesion: 0.13
Nodes (9): WindowDataDto, layouts, WindowEntry, WindowLayout, WindowLayoutDto, mode, name, savedAt (+1 more)

### Community 11 - "EventBinding"
Cohesion: 0.17
Nodes (10): EventBinding, delay, Description, enabled, icons, param, preset, type (+2 more)

### Community 12 - "0.0.7 beta — 22.11.2026"
Cohesion: 0.33
Nodes (5): 0.0.6 beta — 22.11.2026, 0.0.7 beta — 22.11.2026, 0.0.8 beta — 22.11.2026, История изменений, Log

### Community 13 - "App"
Cohesion: 0.06
Nodes (16): Application, App, Global Constraints, Self-Review (заполняется автором плана), Подменю «Значки» и «Окна» в меню трея — план реализации, Global Constraints, Review Focus, Task 1: RED-харнесс для подменю «Пресеты» (+8 more)

### Community 15 - "Log.Write"
Cohesion: 0.11
Nodes (16): Tools, Dok, EventsDir, HotkeysDir, Mmt, PresetFilesDir, PresetsDir, SettingsPath (+8 more)

### Community 16 - "Tasks 4–9: шесть изолированных детекторов (параллельная фаза)"
Cohesion: 0.16
Nodes (10): IdleTrigger, LASTINPUTINFO, Task 10: Общая верификация фазы детекторов, Task 4: `EventTriggers.Schedule.cs` — расписание, Task 5: `EventTriggers.Idle.cs` — простой, Task 6: `EventTriggers.Power.cs` — питание, Task 7: `EventTriggers.Monitor.cs` — конкретный монитор, Task 8: `EventTriggers.Foreground.cs` — приложение в фокусе (+2 more)

### Community 19 - "DesktopCapture"
Cohesion: 0.11
Nodes (4): Структура, DesktopCapture, EnumMonitorProc, EnumWindowsProc

### Community 20 - "EventTriggers.IsTrue"
Cohesion: 0.25
Nodes (4): MonitorTrigger, EventTriggers, PowerTrigger, ScheduleTrigger

### Community 21 - "Hotkey design docs"
Cohesion: 0.25
Nodes (11): AppSettings.Hotkeys, HotkeyBinding, HotkeyDialog, HotkeyManager, HotkeyStore, MOD_NOREPEAT / WM_HOTKEY dedupe, Scenarios tab (Сценарии), app.settings.json hotkeys key (+3 more)

### Community 22 - "Scheme and snap docs"
Cohesion: 0.22
Nodes (11): RenderScheme, SchemeCanvas, Scheme panning, schemePanX / schemePanY, FinishDrag, No gaps / no overlaps invariant, RectFits, SnapToggle (+3 more)

### Community 23 - "Window"
Cohesion: 0.07
Nodes (42): AddTimeButton, BtnCancel, BtnOk, DelayBox, DelayLabel, DelayPanel, EnabledCheck, ErrorText (+34 more)

### Community 24 - "EventManager"
Cohesion: 0.13
Nodes (12): EventManager, Global Constraints, Review Focus, Task 11: `EventManager` — таймер, состояния, задержка B, гейтирование, Task 13: Главное окно — редактирование, дублирование, карточка, Reload, Task 14: История — поле `Param` в записи и дедупликация, Task 15: Интеграция, полный прогон, деплой, Task 1: Модель правила — `param`, `delay`, шесть типов, валидация (+4 more)

### Community 25 - "TextBlock"
Cohesion: 0.17
Nodes (13): Description, EventText, HotkeyText, IconDetails, IconPreviewHint, LogLabel, PreviewHint, SchemeHint (+5 more)

### Community 27 - "Deferred settings docs"
Cohesion: 0.31
Nodes (9): ApplyPendingSettings, BtnSettingsApply, Dirty markers (Accent), HasPendingChanges, Pending settings state, RebuildUiPublic, SettingsThemeCombo / SettingsLangCombo, UpdatePendingMarkers (+1 more)

### Community 28 - "Settings tab docs"
Cohesion: 0.32
Nodes (8): AppUiSettings, Loc.En localization, NameMarks / Marks, RebuildUi tab restoration, ShowLog, app.ui.settings.json, NameMarks, Settings tab (fifth tab)

### Community 29 - "DesktopCapture.PhysicalMonitorRects"
Cohesion: 0.21
Nodes (7): DesktopRect, Height, Width, DisplayModes, NativeDisplay, DEVMODE, DISPLAY_DEVICE

### Community 31 - "[Monitor0]"
Cohesion: 0.15
Nodes (12): BitsPerPixel, DisplayFlags, DisplayFrequency, DisplayOrientation, Height, MonitorID, Name, PositionX (+4 more)

### Community 32 - "Loc.T"
Cohesion: 0.19
Nodes (4): PickerCreateText, RenameDialog, Result, Loc

### Community 33 - "PreviewCanvas"
Cohesion: 0.67
Nodes (3): PreviewCanvas, SchemeCanvas, Canvas

### Community 34 - "ResourceDictionary"
Cohesion: 0.09
Nodes (25): HasItems, IsDropDownOpen, IsReadOnly, IsSubmenuOpen, ViewportSize, arrow, bd, box (+17 more)

### Community 35 - "[Setup]"
Cohesion: 0.08
Nodes (23): if CurPageID, if CurUninstallStep, [Code], [Dirs], [Files], [Icons], [Setup], [Tasks] (+15 more)

### Community 36 - "AppUiSettings"
Cohesion: 0.17
Nodes (13): AppUiSettings, ForbidScreenshots, Marks, RunInBackground, ShowLog, Намерение, Не делаем, Оговорки (+5 more)

### Community 37 - "Новые триггеры событий — дизайн"
Cohesion: 0.10
Nodes (20): UI (`EventDialog.xaml`, `EventDialog.xaml.cs`), Антицели, Архитектура детекции, Вычислитель условий (новый файл `EventTriggers.cs`, добавить в `csproj`), Главное окно (`MainWindow.xaml.cs`), Локализация (`Settings.cs`), Менеджер (`Events.cs`, `EventManager`), Намерение (+12 more)

### Community 38 - "Ellipse"
Cohesion: 0.13
Nodes (15): AutostartApplied, AutostartDirty, BackgroundApplied, BackgroundDirty, ForbidScreenshotsApplied, ForbidScreenshotsDirty, LangApplied, LangDirty (+7 more)

### Community 39 - "Review Focus"
Cohesion: 0.15
Nodes (10): File ownership (не_crossing), Global Constraints, Review Focus, Task A — Инфраструктура, версия, установщик, тесты, документы, Task B — Локализация, мелочи UX, разбиение ShotViewer, Task C — Backup v2, Task D — Поведение приложения, Task E — Уборка мёртвого кода (+2 more)

### Community 40 - "ShotViewer"
Cohesion: 0.08
Nodes (6): ShotViewer, CompareShot, Category, DisplayName, Name, Path

### Community 42 - "Window"
Cohesion: 0.18
Nodes (11): BtnCancel, BtnSave, DesktopOkBox, ExtendFirstBox, MonList, NameBox, Window, Button (+3 more)

### Community 43 - "MainWindow.BuildEditorPanel"
Cohesion: 0.16
Nodes (7): EditableMonitor, Review Focus, Task 1: RED-харнесс проверки связности схемы, Task 2: GREEN — реализация автоисправления, Task 3: Проверки и деплой, Решение, Что найдено в коде

### Community 44 - "EventDialog"
Cohesion: 0.12
Nodes (14): EventDialog, Binding, Global Constraints, Review Focus, Task 1: UI «Простого» и отступы редакторов, Task 2: Локализация новых подписей, Task 3: Полная верификация, Единицы простоя и отступы редакторов — Implementation Plan (+6 more)

### Community 46 - "EventItemTemplateSelector"
Cohesion: 0.23
Nodes (7): EventItemTemplateSelector, CreateTemplate, EntryTemplate, HistoryTemplate, HotkeyItemTemplateSelector, CreateTemplate, EntryTemplate

### Community 47 - "ImportDialog.ImportDialog"
Cohesion: 0.50
Nodes (3): LogRow, PreviewRow, RowDefinition

### Community 48 - "Удаление существующих триггеров событий — короткий дизайн"
Cohesion: 0.14
Nodes (13): `EventDialog.xaml.cs`, `MainWindow.xaml.cs`, `Settings.cs`, Антицели, Намерение, Не цели, Ограничения, Подходы (+5 more)

### Community 50 - "Решение"
Cohesion: 0.18
Nodes (10): 1. Граница данных, 2. Версия, 3. Свежесть бинарников, 4. Харнессы в репозитории, 5. Локализация и XAML, Намерение, Ограничения, Политика данных и релиз (+2 more)

### Community 51 - "EventStore"
Cohesion: 0.08
Nodes (28): EventRecord, Param, Preset, Result, Time, Type, EventStore, EventFile (+20 more)

### Community 52 - "Preset"
Cohesion: 0.07
Nodes (22): Preset, created, desktopok, DisplayName, extendFirst, iconLayout, iconsSaved, Info (+14 more)

### Community 53 - "Border"
Cohesion: 0.50
Nodes (4): bd, CardBorder, DetailsBorder, Border

### Community 54 - "Дизайн: единицы простоя и отступы редакторов событий"
Cohesion: 0.22
Nodes (8): Approaches, Goals, Non-goals, Дизайн: единицы простоя и отступы редакторов событий, Намерение, Ограничения, Текущее состояние, Что остаётся исполнителю

### Community 55 - "AGENTS.md — проект Desktop Schematics"
Cohesion: 0.13
Nodes (14): AGENTS.md — проект Desktop Schematics, Жёсткие запреты, Жёсткие запреты, Код и архитектура, Память, Полезные детали, Рабочий процесс (важно), Сборка (+6 more)

### Community 56 - "ForegroundTrigger"
Cohesion: 0.24
Nodes (7): ForegroundTrigger, Review Focus, Task 1: Модель и валидация, Task 2: Детектор «Процесс», Task 3: Диалоги, Task 4: Применение раскладки окон, Task 5: Релиз

### Community 57 - "IconPreviewImage"
Cohesion: 0.67
Nodes (3): IconPreviewImage, WindowPreviewImage, Image

### Community 58 - "CheckBox"
Cohesion: 0.22
Nodes (9): ApplyWithIconsCheck, SettingsAutostart, SettingsBackground, SettingsForbidScreenshots, SettingsMarks, SettingsShowLog, ShowLabelsCheck, SnapToggle (+1 more)

### Community 59 - "MainWindow"
Cohesion: 0.07
Nodes (8): MainWindow, SelectedEvent, SelectedHotkey, SelectedIcon, PreviewLabels, Selected, SelectedWindow, SelectedRunInBackground

### Community 60 - "WindowEntryDto"
Cohesion: 0.18
Nodes (11): WindowEntryDto, height, maximized, minimized, monitor, path, proc, title (+3 more)

### Community 61 - "BackupManifest"
Cohesion: 0.22
Nodes (9): BackupManifest, checksums, created, events, hotkeys, presets, settings, version (+1 more)

### Community 63 - "ComboBox"
Cohesion: 0.40
Nodes (5): IconPresetPicker, PresetPicker, SettingsLangCombo, SettingsThemeCombo, ComboBox

### Community 64 - "Дизайн: карточки в колонке «Горячие клавиши»"
Cohesion: 0.15
Nodes (12): HotkeyCreateMarker, Анти-цели, Дизайн: карточки в колонке «Горячие клавиши», Мои решения (можно поправить), Намерение и почему, Не-цели, Ограничения, Подходы (рассмотрены) (+4 more)

### Community 65 - "ProcessTrigger"
Cohesion: 0.36
Nodes (3): ProcessTrigger, Global Constraints, Окна и событие «Процесс» Implementation Plan

### Community 66 - "Дизайн: колонка «События» (вкладка «Сценарии»)"
Cohesion: 0.20
Nodes (9): Анти-цели, Дизайн: колонка «События» (вкладка «Сценарии»), Мои решения (можно поправить), Намерение и почему, Не-цели, Ограничения, Подходы (рассмотрены), Цели (+1 more)

### Community 68 - "MainWindow.ApplyPendingSettings"
Cohesion: 0.12
Nodes (13): Global Constraints, Review Focus, Task 1: RED-харнесс и регистрация, Task 2: GREEN — модель, UI, guards, удаление, Task 3: проверки и деплой, Настройки скриншотов Implementation Plan, Global Constraints, Review Focus (+5 more)

### Community 70 - "ImportDialog"
Cohesion: 0.33
Nodes (3): ImportDialog, Selected, DisplayDevices

### Community 71 - "HotkeyBinding"
Cohesion: 0.07
Nodes (26): HotkeyBinding, combo, Description, enabled, icons, preset, windows, HotkeyStore (+18 more)

### Community 72 - "ListBox"
Cohesion: 0.33
Nodes (6): EventList, HotkeyList, IconList, PresetList, WindowList, ListBox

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

### Community 145 - "Передача состояния — Desktop Schematics"
Cohesion: 0.29
Nodes (6): Важные пути, Команды, Оговорки и ловушки, Передача состояния — Desktop Schematics, Правила пользователя (действуют), Текущее состояние

## Knowledge Gaps
- **172 isolated node(s):** `ListBox`, `Label`, `CheckBox`, `Binding`, `type` (+167 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 669 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **83 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `MainWindow` connect `MainWindow` to `MainWindow.RefreshEvents`, `MainWindow.xaml.cs`, `List`, `Window`, `HotkeyDialog`, `EventBinding`, `App`, `RoutedEventArgs`, `Log.Write`, `Loc.T`, `ShotViewer`, `MainWindow.BuildEditorPanel`, `EventStore`, `Preset`, `MainWindow.ApplyPendingSettings`, `ImportDialog`, `HotkeyBinding`, `App.App_Startup`, `PresetDialog.BtnSave_Click`?**
  _High betweenness centrality (0.174) - this node is a cross-community bridge._
- **Are the 5 inferred relationships involving `MainWindow` (e.g. with `App.ShowMain()` and `Task 4: EventManager и общий путь применения`) actually correct?**
  _`MainWindow` has 5 INFERRED edges - model-reasoned connections that need verification._
- **What connects `ListBox`, `Label`, `CheckBox` to the rest of the system?**
  _172 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `IntPtr` be split into smaller, more focused modules?**
  _Cohesion score 0.13813813813813813 - nodes in this community are weakly interconnected._
- **Why does `Window` connect `Window` to `PreviewCanvas`, `LogBox`, `Ellipse`, `DetailsPanel`, `ListBox`, `MainTabs`, `RoutedEventArgs`, `ImportDialog.ImportDialog`, `Border`, `TextBlock`, `CheckBox`, `MainWindow`, `IconPreviewImage`, `ComboBox`?**
  _High betweenness centrality (0.095) - this node is a cross-community bridge._
- **Are the 10 inferred relationships involving `EventBinding` (e.g. with `EventDialog.BtnOk_Click()` and `Task 2: Модель и хранилище событий`) actually correct?**
  _`EventBinding` has 10 INFERRED edges - model-reasoned connections that need verification._
- **Should `steps` be split into smaller, more focused modules?**
  _Cohesion score 0.13333333333333333 - nodes in this community are weakly interconnected._