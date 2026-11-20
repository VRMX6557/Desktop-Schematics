# Graph Report - Tools  (2026-11-21)

## Corpus Check
- cluster-only mode — file stats not available

## Summary
- 1285 nodes · 3225 edges · 70 communities (52 shown, 18 thin omitted)
- Extraction: 95% EXTRACTED · 5% INFERRED · 0% AMBIGUOUS · INFERRED: 174 edges (avg confidence: 0.9)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `73d417e6`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- MainWindow
- Log.Write
- PresetDialog
- MainWindow.xaml.cs
- List
- Hotkey docs: dialog and icons
- Window
- HotkeyBinding
- HotkeyDialog
- WindowPickerDialog
- WindowEntryDto
- ShotViewer
- DesktopCapture
- App
- LightColors
- DarkColors
- ResourceDictionary
- ResourceDictionary
- IntPtr
- DesktopCapture.PhysicalMonitorRects
- Hotkey design docs
- Scheme and snap docs
- Window
- EventManager
- TextBlock
- Дизайн: карточки в колонке «Горячие клавиши»
- Deferred settings docs
- Settings tab docs
- Loc.T
- CultureInfo
- App.ApplyTrayColors
- EventBinding
- Main preset screenshot
- Streaming preset screenshot
- icon2 artwork
- Новые триггеры событий — дизайн
- Main preset icon
- EventRecord
- RowDefinition
- App.App_Startup
- EventDialog
- MainTabs
- EventDialog.BuildParam
- Tasks 4–9: шесть изолированных детекторов (параллельная фаза)
- Удаление существующих триггеров событий — короткий дизайн
- Ellipse
- MainWindow.BtnWindowSaveCurrent_Click
- MainWindow.RefreshEvents
- Дизайн: колонка «События» (вкладка «Сценарии»)
- Border
- Дизайн: единицы простоя и отступы редакторов событий
- AGENTS.md — проект Desktop Schematics
- EventDialog.DigitOnly_PreviewTextInput
- EventStore.Load
- CheckBox
- ListBox
- MainWindow.BtnApply_Click
- AddTimeButton
- ForegroundTrigger
- ComboBox
- ErrorText
- TimeList
- Application
- EnabledCheck

## God Nodes (most connected - your core abstractions)
1. `MainWindow` - 162 edges
2. `Window` - 114 edges
3. `EventBinding` - 44 edges
4. `ShotViewer` - 42 edges
5. `WindowLayoutStore` - 41 edges
6. `Preset` - 40 edges
7. `MonitorService` - 35 edges
8. `DesktopCapture` - 34 edges
9. `HotkeyDialog` - 34 edges
10. `Button` - 32 edges

## Surprising Connections (you probably didn't know these)
- `Task 3: Каркас вычислителя условий и регистрация файлов в csproj` --references--> `EventBinding`  [INFERRED]
  docs/superpowers/plans/2026-11-20-new-event-triggers.md → Desktop Schematics/Events.cs
- `Task 14: История — поле `Param` в записи и дедупликация` --references--> `Preset`  [INFERRED]
  docs/superpowers/plans/2026-11-20-new-event-triggers.md → Desktop Schematics/Services.Capture.cs
- `Модель и хранилище — новый файл `Events.cs`` --references--> `Preset`  [INFERRED]
  docs/superpowers/specs/2026-11-20-events-hybrid-design.md → Desktop Schematics/Services.Capture.cs
- `Уточнения после проверки дизайна (решения автора)` --references--> `Preset`  [INFERRED]
  docs/superpowers/specs/2026-11-20-new-event-triggers-design.md → Desktop Schematics/Services.Capture.cs
- `Структура` --references--> `Tools`  [INFERRED]
  AGENTS.md → Desktop Schematics/Services.cs

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **Deferred settings apply flow** — docs_superpowers_plans_2026_11_20_settings_apply_pending_state, docs_superpowers_plans_2026_11_20_settings_apply_has_pending_changes, docs_superpowers_plans_2026_11_20_settings_apply_update_pending_markers, docs_superpowers_plans_2026_11_20_settings_apply_apply_pending_settings, docs_superpowers_plans_2026_11_20_settings_apply_dirty_markers [EXTRACTED 1.00]
- **Hotkey binding application flow** — docs_superpowers_plans_2026_11_19_hotkeys_hotkey_binding, docs_superpowers_plans_2026_11_19_hotkeys_hotkey_store, docs_superpowers_plans_2026_11_19_hotkeys_hotkey_manager, docs_superpowers_specs_2026_11_19_hotkeys_design_apply_preset_in_background, docs_superpowers_plans_2026_11_19_hotkeys_hotkey_dialog [EXTRACTED 1.00]
- **Icon operations in the Presets tab** — docs_superpowers_plans_2026_11_19_icon_buttons_btn_icons_apply, docs_superpowers_specs_2026_11_19_icon_buttons_design_btn_icons_load, docs_superpowers_plans_2026_11_19_icon_buttons_icon_layout_store, docs_superpowers_specs_2026_11_19_icon_buttons_design_icon_sidecars [EXTRACTED 1.00]
- **Desktop Environment Presentation in Preset Screenshot** — presets_screenshots_основной_dark_industrial_wallpaper, presets_screenshots_основной_desktop_icon_layout, presets_screenshots_основной_windows_taskbar, presets_screenshots_основной_russian_localized_interface [EXTRACTED 1.00]
- **Desktop Wallpaper Personalization Flow** — icon2_computer_monitor, icon2_sunset_mountain_wallpaper, icon2_photo_gallery_cards, icon2_settings_control_panel [INFERRED 0.75]
- **Streaming Workstation Components** — presets_screenshots_стриминг_obs_studio, presets_screenshots_стриминг_game_shortcuts, presets_screenshots_стриминг_communication_apps [INFERRED 0.75]
- **Desktop Theme Preset Components** — presets_icons_основной_dark_industrial_corridor_wallpaper, presets_icons_основной_desktop_application_shortcuts, presets_icons_основной_windows_taskbar_system_tray [INFERRED 0.85]

## Communities (70 total, 18 thin omitted)

### Community 0 - "MainWindow"
Cohesion: 0.08
Nodes (8): PresetList, MainWindow, PreviewLabels, Selected, SelectedEvent, SelectedHotkey, SelectedIcon, SelectedWindow

### Community 1 - "Log.Write"
Cohesion: 0.06
Nodes (32): Preset, created, desktopok, DisplayName, extendFirst, iconLayout, iconsSaved, Info (+24 more)

### Community 2 - "PresetDialog"
Cohesion: 0.10
Nodes (16): ImportDialog, Selected, BtnCancel, BtnSave, DesktopOkBox, ExtendFirstBox, MonList, NameBox (+8 more)

### Community 3 - "MainWindow.xaml.cs"
Cohesion: 0.12
Nodes (3): MonitorPresets, D, AutoStart

### Community 4 - "List"
Cohesion: 0.10
Nodes (9): MonitorInfo, Header, OrientIndex, Summary, EditableMonitor, MonitorService, StateCheck, CfgMonitor (+1 more)

### Community 5 - "Hotkey docs: dialog and icons"
Cohesion: 0.07
Nodes (34): FromPreset / None constants, IconCombo, IconLayoutStore.List, verify_hotkey_dialog_two_choices.ps1, BtnIconsApply_Click, DesktopOkLoad, IconLayoutStore, Icon library (IconList) (+26 more)

### Community 6 - "Window"
Cohesion: 0.07
Nodes (45): EventTypeName, HotkeyTooltip, DisplayName, enabled, Info, IsMouseOver, Preset, Result (+37 more)

### Community 7 - "HotkeyBinding"
Cohesion: 0.10
Nodes (17): HotkeyBinding, combo, Description, enabled, icons, preset, HotkeyStore, IconItem (+9 more)

### Community 8 - "HotkeyDialog"
Cohesion: 0.07
Nodes (15): BtnCancel, BtnOk, ComboText, ErrorText, IconCombo, PresetCombo, Window, HotkeyDialog (+7 more)

### Community 9 - "WindowPickerDialog"
Cohesion: 0.07
Nodes (27): Monitor, Proc, Selected, Title, bd, BtnCancel, BtnOk, ModeCombo (+19 more)

### Community 10 - "WindowEntryDto"
Cohesion: 0.08
Nodes (20): WindowDataDto, layouts, WindowEntry, WindowEntryDto, height, maximized, minimized, monitor (+12 more)

### Community 11 - "ShotViewer"
Cohesion: 0.05
Nodes (12): IconPreviewImage, PreviewCanvas, SchemeCanvas, WindowPreviewImage, ShotViewer, CompareShot, Category, DisplayName (+4 more)

### Community 12 - "DesktopCapture"
Cohesion: 0.12
Nodes (4): Структура, DesktopCapture, EnumMonitorProc, EnumWindowsProc

### Community 15 - "LightColors"
Cohesion: 0.12
Nodes (15): LightColors, ImageMarginGradientBegin, ImageMarginGradientEnd, ImageMarginGradientMiddle, MenuBorder, MenuItemPressedGradientBegin, MenuItemPressedGradientEnd, MenuItemSelected (+7 more)

### Community 16 - "DarkColors"
Cohesion: 0.12
Nodes (15): DarkColors, ImageMarginGradientBegin, ImageMarginGradientEnd, ImageMarginGradientMiddle, MenuBorder, MenuItemPressedGradientBegin, MenuItemPressedGradientEnd, MenuItemSelected (+7 more)

### Community 17 - "ResourceDictionary"
Cohesion: 0.09
Nodes (25): arrow, bd, box, chk, ContentSite, e, PART_EditableTextBox, PART_Popup (+17 more)

### Community 18 - "ResourceDictionary"
Cohesion: 0.09
Nodes (25): arrow, bd, box, chk, ContentSite, e, PART_EditableTextBox, PART_Popup (+17 more)

### Community 19 - "IntPtr"
Cohesion: 0.12
Nodes (10): HotkeyManager, WindowInfo, WindowLayoutStore, Dir, EnumWindowsProc, MonitorInfo, NativePoint, NativeRect (+2 more)

### Community 20 - "DesktopCapture.PhysicalMonitorRects"
Cohesion: 0.20
Nodes (7): DesktopRect, Height, Width, DisplayModes, NativeDisplay, DEVMODE, DISPLAY_DEVICE

### Community 21 - "Hotkey design docs"
Cohesion: 0.25
Nodes (11): AppSettings.Hotkeys, HotkeyBinding, HotkeyDialog, HotkeyManager, HotkeyStore, MOD_NOREPEAT / WM_HOTKEY dedupe, Scenarios tab (Сценарии), app.settings.json hotkeys key (+3 more)

### Community 22 - "Scheme and snap docs"
Cohesion: 0.22
Nodes (11): RenderScheme, SchemeCanvas, Scheme panning, schemePanX / schemePanY, FinishDrag, No gaps / no overlaps invariant, RectFits, SnapToggle (+3 more)

### Community 23 - "Window"
Cohesion: 0.15
Nodes (21): DelayLabel, DelayPanel, ForegroundCombo, ForegroundModeCombo, ForegroundPanel, IconCombo, IdlePanel, MonitorCombo (+13 more)

### Community 24 - "EventManager"
Cohesion: 0.13
Nodes (7): EventManager, MonitorTrigger, EventTriggers, PowerTrigger, ScheduleTrigger, Task 11: `EventManager` — таймер, состояния, задержка B, гейтирование, Менеджер (`Events.cs`, `EventManager`)

### Community 25 - "TextBlock"
Cohesion: 0.17
Nodes (13): Description, EventText, HotkeyText, IconDetails, IconPreviewHint, LogLabel, PreviewHint, SchemeHint (+5 more)

### Community 26 - "Дизайн: карточки в колонке «Горячие клавиши»"
Cohesion: 0.09
Nodes (19): EventItemTemplateSelector, CreateTemplate, EntryTemplate, HistoryTemplate, HotkeyCreateMarker, HotkeyItemTemplateSelector, CreateTemplate, EntryTemplate (+11 more)

### Community 27 - "Deferred settings docs"
Cohesion: 0.31
Nodes (9): ApplyPendingSettings, BtnSettingsApply, Dirty markers (Accent), HasPendingChanges, Pending settings state, RebuildUiPublic, SettingsThemeCombo / SettingsLangCombo, UpdatePendingMarkers (+1 more)

### Community 28 - "Settings tab docs"
Cohesion: 0.32
Nodes (8): AppUiSettings, Loc.En localization, NameMarks / Marks, RebuildUi tab restoration, ShowLog, app.ui.settings.json, NameMarks, Settings tab (fifth tab)

### Community 32 - "EventBinding"
Cohesion: 0.16
Nodes (14): EventBinding, delay, Description, enabled, icons, param, preset, type (+6 more)

### Community 34 - "Main preset screenshot"
Cohesion: 0.53
Nodes (6): Composite Multi-View Desktop Arrangement, Dark Industrial Tunnel Wallpaper, Desktop Icon Layout with Russian-Labeled Shortcuts, Основной (Main) Preset Desktop Screenshot, Russian-Localized Windows Interface, Windows Taskbar with System Tray

### Community 35 - "Streaming preset screenshot"
Cohesion: 0.47
Nodes (6): Communication Apps (Discord, Telegram, Steam), Dark Sci-Fi Industrial Corridor Wallpaper, Стриминг (Streaming) Desktop Screenshot, Game Shortcuts (Minecraft, Apex Legends, Cyberpunk 2077, Counter-Strike 2, Watch_Dogs), OBS Studio (Streaming/Recording Software), Streaming and Gaming PC Setup

### Community 36 - "icon2 artwork"
Cohesion: 0.80
Nodes (5): Computer Monitor, Stacked Photo Cards / Image Gallery, Settings Slider Control Panel, Sunset Mountain Wallpaper, Wallpaper Customization / Display Settings Icon

### Community 37 - "Новые триггеры событий — дизайн"
Cohesion: 0.10
Nodes (19): UI (`EventDialog.xaml`, `EventDialog.xaml.cs`), Антицели, Архитектура детекции, Вычислитель условий (новый файл `EventTriggers.cs`, добавить в `csproj`), Главное окно (`MainWindow.xaml.cs`), Локализация (`Settings.cs`), Намерение, Не цели (+11 more)

### Community 38 - "Main preset icon"
Cohesion: 0.40
Nodes (5): Dark Industrial Corridor Wallpaper, Desktop Application Shortcut Grid, Основной (Main) Desktop Theme Preset Icon, Four-Quadrant Collage Presentation, Windows Taskbar and System Tray

### Community 39 - "EventRecord"
Cohesion: 0.12
Nodes (15): EventRecord, Param, Preset, Result, Time, Type, Global Constraints, Review Focus (+7 more)

### Community 41 - "RowDefinition"
Cohesion: 0.67
Nodes (3): LogRow, PreviewRow, RowDefinition

### Community 43 - "App.App_Startup"
Cohesion: 0.18
Nodes (6): Global Constraints, Review Focus, Task 1: Общий стиль карточки привязки, Task 4: EventManager и общий путь применения, Task 5: Локализация и итоговая проверка, События и карточки сценариев: Implementation Plan

### Community 46 - "EventDialog.BuildParam"
Cohesion: 0.16
Nodes (12): Global Constraints, Review Focus, Task 1: UI «Простого» и отступы редакторов, Task 2: Локализация новых подписей, Task 3: Полная верификация, Единицы простоя и отступы редакторов — Implementation Plan, Task 12: Диалог правила — типизированные редакторы и задержка, Code-behind (`EventDialog.xaml.cs`) (+4 more)

### Community 47 - "Tasks 4–9: шесть изолированных детекторов (параллельная фаза)"
Cohesion: 0.16
Nodes (10): IdleTrigger, LASTINPUTINFO, Task 10: Общая верификация фазы детекторов, Task 4: `EventTriggers.Schedule.cs` — расписание, Task 5: `EventTriggers.Idle.cs` — простой, Task 6: `EventTriggers.Power.cs` — питание, Task 7: `EventTriggers.Monitor.cs` — конкретный монитор, Task 8: `EventTriggers.Foreground.cs` — приложение в фокусе (+2 more)

### Community 48 - "Удаление существующих триггеров событий — короткий дизайн"
Cohesion: 0.14
Nodes (13): `EventDialog.xaml.cs`, `MainWindow.xaml.cs`, `Settings.cs`, Антицели, Намерение, Не цели, Ограничения, Подходы (+5 more)

### Community 49 - "Ellipse"
Cohesion: 0.18
Nodes (11): AutostartApplied, AutostartDirty, LangApplied, LangDirty, MarksApplied, MarksDirty, ShowLogApplied, ShowLogDirty (+3 more)

### Community 51 - "MainWindow.RefreshEvents"
Cohesion: 0.24
Nodes (8): EventCreateMarker, Task 3: UI колонки «События» и диалог, UI — вкладка «Сценарии», правая колонка (`MainWindow.xaml` 466-476), Локализация, Модель и хранилище — новый файл `Events.cs`, Общий путь применения, Решение: как это строится, Слушатель событий — новый файл `Events.cs` / `EventManager.cs`

### Community 52 - "Дизайн: колонка «События» (вкладка «Сценарии»)"
Cohesion: 0.20
Nodes (9): Анти-цели, Дизайн: колонка «События» (вкладка «Сценарии»), Мои решения (можно поправить), Намерение и почему, Не-цели, Ограничения, Подходы (рассмотрены), Цели (+1 more)

### Community 53 - "Border"
Cohesion: 0.17
Nodes (9): bd, CardBorder, DetailsBorder, DetailsPanel, EditorList, LogBox, Border, StackPanel (+1 more)

### Community 54 - "Дизайн: единицы простоя и отступы редакторов событий"
Cohesion: 0.22
Nodes (8): Approaches, Goals, Non-goals, Дизайн: единицы простоя и отступы редакторов событий, Намерение, Ограничения, Текущее состояние, Что остаётся исполнителю

### Community 55 - "AGENTS.md — проект Desktop Schematics"
Cohesion: 0.25
Nodes (7): AGENTS.md — проект Desktop Schematics, Жёсткие запреты, Полезные детали, Рабочий процесс (важно), Сборка, Что это, Язык

### Community 56 - "EventDialog.DigitOnly_PreviewTextInput"
Cohesion: 0.32
Nodes (6): DelayBox, HourCombo, IdleTextBox, MinuteCombo, PowerPercentBox, TextBox

### Community 57 - "EventStore.Load"
Cohesion: 0.29
Nodes (3): EventStoreData, history, rules

### Community 58 - "CheckBox"
Cohesion: 0.29
Nodes (7): ApplyWithIconsCheck, SettingsAutostart, SettingsMarks, SettingsShowLog, ShowLabelsCheck, SnapToggle, CheckBox

### Community 59 - "ListBox"
Cohesion: 0.29
Nodes (5): EventList, HotkeyList, IconList, WindowList, ListBox

### Community 61 - "AddTimeButton"
Cohesion: 0.40
Nodes (4): AddTimeButton, BtnCancel, BtnOk, Button

### Community 63 - "ComboBox"
Cohesion: 0.40
Nodes (5): IconPresetPicker, PresetPicker, SettingsLangCombo, SettingsThemeCombo, ComboBox

### Community 64 - "ErrorText"
Cohesion: 0.67
Nodes (3): ErrorText, TimeErrorText, TextBlock

## Knowledge Gaps
- **201 isolated node(s):** `PreviewLabels`, `Selected`, `SelectedEvent`, `SelectedHotkey`, `SelectedIcon` (+196 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 346 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **18 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `MainWindow` connect `MainWindow` to `Log.Write`, `PresetDialog`, `MainWindow.xaml.cs`, `List`, `Window`, `HotkeyBinding`, `HotkeyDialog`, `ShotViewer`, `App`, `MainWindow.Warn`, `Loc.T`, `EventBinding`, `MainWindow.BuildEditorPanel`, `EventRecord`, `RoutedEventArgs`, `MainWindow.BtnWindowSaveCurrent_Click`, `MainWindow.RefreshEvents`, `ListBox`, `MainWindow.BtnApply_Click`?**
  _High betweenness centrality (0.211) - this node is a cross-community bridge._
- **What connects `PreviewLabels`, `Selected`, `SelectedEvent` to the rest of the system?**
  _201 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `MainWindow` be split into smaller, more focused modules?**
  _Cohesion score 0.08478513356562137 - nodes in this community are weakly interconnected._
- **Why does `Window` connect `Window` to `MainWindow`, `RoutedEventArgs`, `RowDefinition`, `ShotViewer`, `MainTabs`, `MainWindow.Warn`, `Ellipse`, `MainWindow.BtnWindowSaveCurrent_Click`, `Border`, `TextBlock`, `CheckBox`, `ListBox`, `Loc.T`, `ComboBox`?**
  _High betweenness centrality (0.091) - this node is a cross-community bridge._
- **Should `Log.Write` be split into smaller, more focused modules?**
  _Cohesion score 0.05730238025271819 - nodes in this community are weakly interconnected._
- **Why does `Preset` connect `Log.Write` to `MainWindow`, `MainWindow.BuildEditorPanel`, `PresetDialog`, `MainWindow.xaml.cs`, `List`, `Новые триггеры событий — дизайн`, `EventRecord`, `App.App_Startup`, `MainWindow.Warn`, `MainWindow.RefreshEvents`, `MainWindow.BtnApply_Click`?**
  _High betweenness centrality (0.082) - this node is a cross-community bridge._
- **Should `PresetDialog` be split into smaller, more focused modules?**
  _Cohesion score 0.10317460317460317 - nodes in this community are weakly interconnected._