# Graph Report - Tools  (2026-11-20)

## Corpus Check
- 38 files · ~51,559 words
- Verdict: corpus is large enough that graph structure adds value.

## Summary
- 870 nodes · 2162 edges · 48 communities (35 shown, 13 thin omitted)
- Extraction: 97% EXTRACTED · 3% INFERRED · 0% AMBIGUOUS · INFERRED: 58 edges (avg confidence: 0.84)
- Token cost: 0 input · 0 output

## Community Hubs (Navigation)
- MainWindow UI and handlers
- Icon layout store and configs
- Preset data models
- XAML window markup
- Monitors and preset apply
- Hotkey docs: dialog and icons
- MainWindow XAML bindings
- Hotkey manager (Win32)
- Hotkey dialog logic
- Dark theme styles
- Light theme styles
- Screenshot viewer
- Desktop capture
- App startup and tray
- Scheme canvas and preview
- Dark menu colors
- Light menu colors
- Hotkey dialog controls
- Screenshot comparison
- Display API and geometry
- Hotkey design docs
- Scheme and snap docs
- Mouse drag/drop events
- Applied-settings indicators
- Hints and status texts
- Localization and templates
- Deferred settings docs
- Settings tab docs
- Settings checkboxes
- Hotkey tooltip converter
- Tray menu rendering
- Application icon
- Lists and import dialog
- Main preset screenshot
- Streaming preset screenshot
- icon2 artwork
- Settings combo boxes
- Main preset icon
- Borders and cards
- Preview/log grid rows
- Application class
- Log box
- Main tabs

## God Nodes (most connected - your core abstractions)
1. `MainWindow` - 135 edges
2. `Window` - 92 edges
3. `Preset` - 37 edges
4. `ShotViewer` - 36 edges
5. `DesktopCapture` - 35 edges
6. `MonitorService` - 35 edges
7. `HotkeyDialog` - 34 edges
8. `App` - 28 edges
9. `Button` - 26 edges
10. `MonitorInfo` - 23 edges

## Surprising Connections (you probably didn't know these)
- `BtnIconsLoad_Click` --shares_data_with--> `Screenshot metadata (.shot.txt)`  [INFERRED]
  docs/superpowers/specs/2026-11-19-icon-buttons-design.md → README_DesktopSchematics.txt
- `Основной icon layout capture bounds (-1920,0,4480,2160)` --shares_data_with--> `Screenshot metadata (.shot.txt)`  [EXTRACTED]
  presets/icons/Основной.shot.txt → README_DesktopSchematics.txt
- `Основной preset screenshot bounds (-1920,0,4480,2160)` --shares_data_with--> `Screenshot metadata (.shot.txt)`  [EXTRACTED]
  presets/screenshots/Основной.shot.txt → README_DesktopSchematics.txt
- `Стриминг preset screenshot bounds (0,0,2400,1080)` --shares_data_with--> `Screenshot metadata (.shot.txt)`  [EXTRACTED]
  presets/screenshots/Стриминг.shot.txt → README_DesktopSchematics.txt
- `ErrorText` --references--> `TextBlock`  [EXTRACTED]
  MonitorPresetsApp/HotkeyDialog.xaml → MonitorPresetsApp/MainWindow.xaml

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **Hotkey binding application flow** — docs_superpowers_plans_2026_11_19_hotkeys_hotkey_binding, docs_superpowers_plans_2026_11_19_hotkeys_hotkey_store, docs_superpowers_plans_2026_11_19_hotkeys_hotkey_manager, docs_superpowers_specs_2026_11_19_hotkeys_design_apply_preset_in_background, docs_superpowers_plans_2026_11_19_hotkeys_hotkey_dialog [EXTRACTED 1.00]
- **Deferred settings apply flow** — docs_superpowers_plans_2026_11_20_settings_apply_pending_state, docs_superpowers_plans_2026_11_20_settings_apply_has_pending_changes, docs_superpowers_plans_2026_11_20_settings_apply_update_pending_markers, docs_superpowers_plans_2026_11_20_settings_apply_apply_pending_settings, docs_superpowers_plans_2026_11_20_settings_apply_dirty_markers [EXTRACTED 1.00]
- **Icon operations in the Presets tab** — docs_superpowers_plans_2026_11_19_icon_buttons_btn_icons_apply, docs_superpowers_specs_2026_11_19_icon_buttons_design_btn_icons_load, docs_superpowers_plans_2026_11_19_icon_buttons_icon_layout_store, docs_superpowers_specs_2026_11_19_icon_buttons_design_icon_sidecars [EXTRACTED 1.00]
- **Monitor Preset Customization Theme** — monitorpresetsapp_appicon_app_icon, monitorpresetsapp_appicon_monitor_display, monitorpresetsapp_appicon_stacked_preset_cards, monitorpresetsapp_appicon_settings_sliders [INFERRED 0.75]
- **Desktop Wallpaper Personalization Flow** — icon2_computer_monitor, icon2_sunset_mountain_wallpaper, icon2_photo_gallery_cards, icon2_settings_control_panel [INFERRED 0.75]
- **Desktop Theme Preset Components** — presets_icons_основной_dark_industrial_corridor_wallpaper, presets_icons_основной_desktop_application_shortcuts, presets_icons_основной_windows_taskbar_system_tray [INFERRED 0.85]
- **Desktop Environment Presentation in Preset Screenshot** — presets_screenshots_основной_dark_industrial_wallpaper, presets_screenshots_основной_desktop_icon_layout, presets_screenshots_основной_windows_taskbar, presets_screenshots_основной_russian_localized_interface [EXTRACTED 1.00]
- **Streaming Workstation Components** — presets_screenshots_стриминг_obs_studio, presets_screenshots_стриминг_game_shortcuts, presets_screenshots_стриминг_communication_apps [INFERRED 0.75]

## Communities (48 total, 13 thin omitted)

### Community 0 - "MainWindow UI and handlers"
Cohesion: 0.06
Nodes (9): MainWindow, PreviewLabels, Selected, SelectedHotkey, SelectedIcon, RenameDialog, Result, EditableMonitor (+1 more)

### Community 1 - "Icon layout store and configs"
Cohesion: 0.07
Nodes (20): IconLayoutStore, Dir, PresetStore, Tools, Dok, Mmt, PresetFilesDir, PresetsDir (+12 more)

### Community 2 - "Preset data models"
Cohesion: 0.05
Nodes (36): ImportDialog, Selected, DetailsPanel, EditorList, IconItem, DisplayName, Name, Saved (+28 more)

### Community 3 - "XAML window markup"
Cohesion: 0.09
Nodes (7): MonitorPresets, HotkeyCreateMarker, AutoStart, D, DisplayModes, DEVMODE, Log

### Community 4 - "Monitors and preset apply"
Cohesion: 0.11
Nodes (8): CfgMonitor, MonitorInfo, Header, OrientIndex, Summary, MonitorService, StateCheck, PresetLayout

### Community 5 - "Hotkey docs: dialog and icons"
Cohesion: 0.06
Nodes (42): FromPreset / None constants, IconCombo, IconLayoutStore.List, verify_hotkey_dialog_two_choices.ps1, BtnIconsApply_Click, DesktopOkLoad, IconLayoutStore, Icon library (IconList) (+34 more)

### Community 6 - "MainWindow XAML bindings"
Cohesion: 0.10
Nodes (34): HotkeyTooltip, DisplayName, enabled, Info, IsMouseOver, Saved, BtnAbout, BtnApply (+26 more)

### Community 7 - "Hotkey manager (Win32)"
Cohesion: 0.12
Nodes (8): HotkeyManager, HotkeyBinding, combo, Description, enabled, icons, preset, HotkeyStore

### Community 8 - "Hotkey dialog logic"
Cohesion: 0.12
Nodes (5): PresetCombo, HotkeyDialog, KBDLLHOOKSTRUCT, LowLevelKeyboardProc, Result

### Community 9 - "Dark theme styles"
Cohesion: 0.09
Nodes (25): arrow, bd, box, chk, ContentSite, e, PART_EditableTextBox, PART_Popup (+17 more)

### Community 10 - "Light theme styles"
Cohesion: 0.09
Nodes (25): arrow, bd, box, chk, ContentSite, e, PART_EditableTextBox, PART_Popup (+17 more)

### Community 12 - "Desktop capture"
Cohesion: 0.14
Nodes (3): DesktopCapture, EnumMonitorProc, EnumWindowsProc

### Community 14 - "Scheme canvas and preview"
Cohesion: 0.13
Nodes (5): IconPreviewImage, PreviewCanvas, SchemeCanvas, Canvas, Image

### Community 15 - "Dark menu colors"
Cohesion: 0.12
Nodes (15): DarkColors, ImageMarginGradientBegin, ImageMarginGradientEnd, ImageMarginGradientMiddle, MenuBorder, MenuItemPressedGradientBegin, MenuItemPressedGradientEnd, MenuItemSelected (+7 more)

### Community 16 - "Light menu colors"
Cohesion: 0.12
Nodes (15): LightColors, ImageMarginGradientBegin, ImageMarginGradientEnd, ImageMarginGradientMiddle, MenuBorder, MenuItemPressedGradientBegin, MenuItemPressedGradientEnd, MenuItemSelected (+7 more)

### Community 17 - "Hotkey dialog controls"
Cohesion: 0.15
Nodes (9): BtnCancel, BtnOk, ComboText, ErrorText, IconCombo, Window, Button, ComboBox (+1 more)

### Community 18 - "Screenshot comparison"
Cohesion: 0.22
Nodes (4): CompareShot, Category, Name, Path

### Community 20 - "Display API and geometry"
Cohesion: 0.24
Nodes (5): DesktopRect, Height, Width, DevMode, DisplayDevice

### Community 21 - "Hotkey design docs"
Cohesion: 0.25
Nodes (11): AppSettings.Hotkeys, HotkeyBinding, HotkeyDialog, HotkeyManager, HotkeyStore, MOD_NOREPEAT / WM_HOTKEY dedupe, Scenarios tab (Сценарии), app.settings.json hotkeys key (+3 more)

### Community 22 - "Scheme and snap docs"
Cohesion: 0.22
Nodes (11): RenderScheme, SchemeCanvas, Scheme panning, schemePanX / schemePanY, FinishDrag, No gaps / no overlaps invariant, RectFits, SnapToggle (+3 more)

### Community 24 - "Applied-settings indicators"
Cohesion: 0.18
Nodes (11): AutostartApplied, AutostartDirty, LangApplied, LangDirty, MarksApplied, MarksDirty, ShowLogApplied, ShowLogDirty (+3 more)

### Community 25 - "Hints and status texts"
Cohesion: 0.20
Nodes (10): Description, HotkeyText, IconDetails, IconPreviewHint, LogLabel, PreviewHint, SchemeHint, SchemeZoomLabel (+2 more)

### Community 26 - "Localization and templates"
Cohesion: 0.27
Nodes (4): HotkeyItemTemplateSelector, CreateTemplate, EntryTemplate, Localizer

### Community 27 - "Deferred settings docs"
Cohesion: 0.31
Nodes (9): ApplyPendingSettings, BtnSettingsApply, Dirty markers (Accent), HasPendingChanges, Pending settings state, RebuildUiPublic, SettingsThemeCombo / SettingsLangCombo, UpdatePendingMarkers (+1 more)

### Community 28 - "Settings tab docs"
Cohesion: 0.32
Nodes (8): AppUiSettings, Loc.En localization, NameMarks / Marks, RebuildUi tab restoration, ShowLog, app.ui.settings.json, NameMarks, Settings tab (fifth tab)

### Community 29 - "Settings checkboxes"
Cohesion: 0.29
Nodes (7): ApplyWithIconsCheck, SettingsAutostart, SettingsMarks, SettingsShowLog, ShowLabelsCheck, SnapToggle, CheckBox

### Community 32 - "Application icon"
Cohesion: 0.53
Nodes (6): Monitor Presets Application Icon, Sunset Mountain Landscape Wallpaper, Computer Monitor Display, Settings Sliders Control Badge, Stacked Preset Cards, Warm Orange Red Purple Color Palette

### Community 33 - "Lists and import dialog"
Cohesion: 0.33
Nodes (4): EventList, HotkeyList, IconList, ListBox

### Community 34 - "Main preset screenshot"
Cohesion: 0.53
Nodes (6): Composite Multi-View Desktop Arrangement, Dark Industrial Tunnel Wallpaper, Desktop Icon Layout with Russian-Labeled Shortcuts, Основной (Main) Preset Desktop Screenshot, Russian-Localized Windows Interface, Windows Taskbar with System Tray

### Community 35 - "Streaming preset screenshot"
Cohesion: 0.47
Nodes (6): Communication Apps (Discord, Telegram, Steam), Dark Sci-Fi Industrial Corridor Wallpaper, Стриминг (Streaming) Desktop Screenshot, Game Shortcuts (Minecraft, Apex Legends, Cyberpunk 2077, Counter-Strike 2, Watch_Dogs), OBS Studio (Streaming/Recording Software), Streaming and Gaming PC Setup

### Community 36 - "icon2 artwork"
Cohesion: 0.80
Nodes (5): Computer Monitor, Stacked Photo Cards / Image Gallery, Settings Slider Control Panel, Sunset Mountain Wallpaper, Wallpaper Customization / Display Settings Icon

### Community 37 - "Settings combo boxes"
Cohesion: 0.40
Nodes (5): IconPresetPicker, PresetPicker, SettingsLangCombo, SettingsThemeCombo, ComboBox

### Community 38 - "Main preset icon"
Cohesion: 0.40
Nodes (5): Dark Industrial Corridor Wallpaper, Desktop Application Shortcut Grid, Основной (Main) Desktop Theme Preset Icon, Four-Quadrant Collage Presentation, Windows Taskbar and System Tray

### Community 40 - "Borders and cards"
Cohesion: 0.67
Nodes (3): bd, CardBorder, Border

### Community 41 - "Preview/log grid rows"
Cohesion: 0.67
Nodes (3): LogRow, PreviewRow, RowDefinition

## Knowledge Gaps
- **139 isolated node(s):** `HasItems`, `IsDropDownOpen`, `IsReadOnly`, `IsSubmenuOpen`, `ViewportSize` (+134 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 200 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **13 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `MainWindow` connect `MainWindow UI and handlers` to `Icon layout store and configs`, `Lists and import dialog`, `XAML window markup`, `Monitors and preset apply`, `Preset data models`, `MainWindow XAML bindings`, `Hotkey manager (Win32)`, `Screenshot viewer`, `App startup and tray`, `Scheme canvas and preview`, `Hotkey dialog controls`, `Mouse drag/drop events`?**
  _High betweenness centrality (0.228) - this node is a cross-community bridge._
- **Are the 3 inferred relationships involving `Preset` (e.g. with `MainWindow.BtnApply_Click()` and `MainWindow.CreateFromCurrentState()`) actually correct?**
  _`Preset` has 3 INFERRED edges - model-reasoned connections that need verification._
- **What connects `HasItems`, `IsDropDownOpen`, `IsReadOnly` to the rest of the system?**
  _139 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `MainWindow UI and handlers` be split into smaller, more focused modules?**
  _Cohesion score 0.05791335101679929 - nodes in this community are weakly interconnected._
- **Why does `Window` connect `MainWindow XAML bindings` to `MainWindow UI and handlers`, `Lists and import dialog`, `Preset data models`, `Settings combo boxes`, `Borders and cards`, `Preview/log grid rows`, `Screenshot viewer`, `Log box`, `Main tabs`, `Scheme canvas and preview`, `Mouse drag/drop events`, `Applied-settings indicators`, `Hints and status texts`, `Settings checkboxes`?**
  _High betweenness centrality (0.123) - this node is a cross-community bridge._
- **Should `Icon layout store and configs` be split into smaller, more focused modules?**
  _Cohesion score 0.06918918918918919 - nodes in this community are weakly interconnected._
- **Why does `App` connect `App startup and tray` to `Preset data models`, `XAML window markup`, `Tray menu item`, `Application exit`, `Dark menu colors`, `Light menu colors`, `Tray menu rendering`?**
  _High betweenness centrality (0.080) - this node is a cross-community bridge._