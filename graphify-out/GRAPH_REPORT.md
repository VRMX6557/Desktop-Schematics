# Graph Report - Desktop Schematics  (2026-11-25)

## Corpus Check
- 288 files · ~205,567 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 90 file(s) not represented in the graph (top: .exe 30, .dll 27, .conf 8)

## Summary
- 2946 nodes · 5989 edges · 254 communities (143 shown, 111 thin omitted)
- Extraction: 87% EXTRACTED · 13% INFERRED · 0% AMBIGUOUS · INFERRED: 796 edges (avg confidence: 0.92)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `7444d80d`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- Loc.T
- WindowLayoutStore
- steps
- MainWindow.xaml.cs
- Window
- Hotkey docs: dialog and icons
- Window
- [General]
- About Dialog Dark Theme Implementation Plan
- MonitorService
- ProfileDialog
- DllImport
- История изменений
- ShotViewer
- Scheme
- Tools
- EventTriggers.IsTrue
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
- SelectionChangedEventArgs
- run.py
- VoskRecognizer
- Схема: зум с привязкой к курсору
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
- EventDialog
- List
- [Monitor0]
- ComboBox
- WaveInStream
- WindowLayoutStore.List
- EventBinding
- Подменю «Пресеты» в трее — короткий дизайн
- MainWindow
- Task 3: UI колонки «События» и диалог
- ListBox
- VoskDictationEngine
- Global Constraints
- Src
- HotkeyDialog
- [DesktopOK]
- SpkModel
- Review Focus
- Профили: компактная кнопка «Применить»
- MainWindow.IconPreview_Click
- Вертикальные разграничители колонок в диалоге «Выбор окон»
- Log.Write
- StackPanel
- HotkeyBinding
- IconLayoutStore
- Type
- Review Focus
- Review Focus
- Review Focus
- Tasks 4–9: шесть изолированных детекторов (параллельная фаза)
- ProfileBinding
- Review Focus
- Review Focus
- Идеи для будущего развития Desktop Schematics
- ProfileDialog
- TextBox
- Дизайн: отдельная кнопка «Создать» во вкладке «Профили»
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
- EventRecord
- Дизайн: кнопки голосового ввода в диалоге события (этап 50)
- Tools.NormalizeBindingJson
- WindowLayoutStore.Load
- WindowEntryDto
- Значки: переименовать «Загрузить» в «Применить» — дизайн
- Дизайн: колонка «События» (вкладка «Сценарии»)
- Дизайн: русский голосовой ввод через Vosk (этап 51)
- Дизайн: polish блока «Повтор» в диалоге «Событие»
- HotkeyManager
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
- CfgMonitor
- RoutedEventArgs
- Program.Main
- Профили в меню трея — дизайн
- Review Focus
- Профили и предпросмотр: независимость чекбоксов, клик по снимку, снимки значков
- verify_ui_design_fixes.ps1
- EventStore
- AutoStart.Set
- ProfilePreviewCanvas
- SpkModel
- Подменю «Значки» и «Окна» в меню трея — план реализации
- TimeList
- Review Focus
- ProfilePreviewScroll
- Review Focus
- Review Focus
- Автоматическое восстановление касания мониторов — короткий дизайн
- ForegroundTrigger
- Привязка профилей к горячим клавишам и событиям — дизайн
- WindowLayoutDto
- Дизайн: выбор раскладки окон и событие «Процесс»
- IconItem
- Border
- WindowItem
- ImportDialog
- DelayLabel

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
- `Task 3: Каркас вычислителя условий и регистрация файлов в csproj` --references--> `EventBinding`  [INFERRED]
  docs/superpowers/plans/2026-11-20-new-event-triggers.md → Desktop Schematics/Events.cs
- `Global Constraints` --references--> `EventBinding`  [INFERRED]
  docs/superpowers/plans/2026-11-24-voice-mic-buttons.md → Desktop Schematics/Events.cs
- `Проверки` --references--> `MainWindow`  [INFERRED]
  docs/superpowers/specs/2026-11-25-tray-profiles-design.md → Desktop Schematics/MainWindow.Backup.cs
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

## Communities (254 total, 111 thin omitted)

### Community 0 - "Loc.T"
Cohesion: 0.07
Nodes (10): PickerCreateText, Loc, Task 2: Реализация диалога, UI — вкладка «Сценарии», правая колонка (`MainWindow.xaml` 466-476), Acceptance, Почему, Спека: уборка формулировок «Пресет» в интерфейсе, Что меняется ( пользовательские тексты ) (+2 more)

### Community 1 - "WindowLayoutStore"
Cohesion: 0.12
Nodes (10): WindowInfo, WindowLayoutStore, Dir, EnumWindowsProc, MonitorInfo, NativePoint, NativeRect, Path (+2 more)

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
Nodes (35): EventTypeName, HotkeyTooltip, DisplayName, enabled, Info, IsMouseOver, Preset, Result (+27 more)

### Community 7 - "[General]"
Cohesion: 0.09
Nodes (22): AlwaysOnTop, AlwaysOnTopMonitorPreview, AutoRefresh, CopySetMonitorsMode, DrawCursorPreview, HideInactiveMonitors, LoadConfigUseMonitorID, LoadConfigUseSerialNumber (+14 more)

### Community 8 - "About Dialog Dark Theme Implementation Plan"
Cohesion: 0.33
Nodes (5): About Dialog Dark Theme Implementation Plan, Global Constraints, Review Focus, Task 1: RED-харнес, Task 3: Релиз 0.0.12.7b

### Community 9 - "MonitorService"
Cohesion: 0.12
Nodes (7): MonitorService, StateCheck, Этап 5 — Безопасное применение / Undo, Этап 66 — Тест монитора заливкой цвета, Этап 67 — Пакетная проверка всех схем, Этап 89 — Адаптация раскладки значков под текущие мониторы, Этап 92 — Контроль расхождения с реальными мониторами

### Community 10 - "ProfileDialog"
Cohesion: 0.17
Nodes (14): ApplyIconsCheck, ApplySchemeCheck, ApplyWindowsCheck, CancelButton, IconsList, NameBox, OkButton, SchemeList (+6 more)

### Community 12 - "История изменений"
Cohesion: 0.05
Nodes (42): 0.0.10.1b — 22.11.2026, 0.0.10.2b — 22.11.2026, 0.0.10.3b — 22.11.2026, 0.0.10.4b — 22.11.2026, 0.0.10.5b — 22.11.2026, 0.0.10.6b — 22.11.2026, 0.0.10.7b — 22.11.2026, 0.0.10.8b — 22.11.2026 (+34 more)

### Community 13 - "ShotViewer"
Cohesion: 0.11
Nodes (8): ShotViewer, CompareShot, Category, DisplayName, IsEnabled, Name, Path, Этап 113 — Сравнение «Снимок / Сейчас» разделителем

### Community 14 - "Scheme"
Cohesion: 0.10
Nodes (23): RenameDialog, Result, Scheme, SchemeStore, MonitorRef, Task 2: Switch scheme consumers from Preset to Scheme, Global Constraints, Review Focus (+15 more)

### Community 15 - "Tools"
Cohesion: 0.15
Nodes (9): Tools, Dok, EventsDir, HotkeysDir, Mmt, PresetFilesDir, PresetsDir, SettingsPath (+1 more)

### Community 16 - "EventTriggers.IsTrue"
Cohesion: 0.14
Nodes (8): MonitorTrigger, EventTriggers, PowerTrigger, ProcessTrigger, VoiceTrigger, Global Constraints, Окна и событие «Процесс» Implementation Plan, Этап 17 — Порог заряда при зарядке

### Community 19 - "IntPtr"
Cohesion: 0.10
Nodes (9): Структура, DesktopCapture, DesktopRect, Height, Width, EnumMonitorProc, EnumWindowsProc, DEVMODE (+1 more)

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
Cohesion: 0.11
Nodes (3): Application, App, Этап 82 — Тема высокого контраста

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
Cohesion: 0.13
Nodes (7): VoiceTriggerService, Instance, IsDictating, IsListening, Task 3: Конечный автомат wake-окна, грамматика по состоянию и харнес, Этап 114 — Более точный движок распознавания голоса (команды и диктант), Этап 49 — Починить голосовые команды (выполнено)

### Community 30 - "MainWindow.BuildEditorPanel"
Cohesion: 0.10
Nodes (18): EditableMonitor, Global Constraints, Review Focus, Task 1: RED-харнесс проверки связности схемы, Task 2: GREEN — реализация автоисправления, Task 3: Проверки и деплой, Автоматическое восстановление касания мониторов — план реализации, Global Constraints (+10 more)

### Community 31 - "[Monitor0]"
Cohesion: 0.15
Nodes (12): BitsPerPixel, DisplayFlags, DisplayFrequency, DisplayOrientation, Height, MonitorID, Name, PositionX (+4 more)

### Community 32 - "Window"
Cohesion: 0.08
Nodes (45): Day1Check, Day2Check, Day3Check, Day4Check, Day5Check, Day6Check, Day7Check, DelayPanel (+37 more)

### Community 33 - "VoiceTriggerService"
Cohesion: 0.18
Nodes (8): WaveInCaps, Global Constraints, Review Focus, Self-review, Task 3: UI — тип события и настройки микрофона, Task 4: Жизненный цикл и интеграция, Task 5: DATA-политика, бэкап, харнесы и релиз 0.0.9b, Голосовые команды Implementation Plan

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
Nodes (8): VoiceSettings, allowRecording, deviceIndex, language, timeoutMs, VoiceStore, Task 1: Модель, данные и тип события, Реализация

### Community 38 - "WaveInStream"
Cohesion: 0.14
Nodes (6): GCHeader, Pointer, WaveInterop, WaveDelegate, WaveFormat, WaveHdr

### Community 39 - "Window"
Cohesion: 0.13
Nodes (19): BtnCancel, BtnOk, ErrorText, IconCombo, ModeCombo, PresetCombo, ProfileCombo, ProfileIconsCheck (+11 more)

### Community 40 - "SelectionChangedEventArgs"
Cohesion: 0.14
Nodes (5): ModeCombo, OnceDatePicker, PowerConditionCombo, PowerModeCombo, DatePicker

### Community 43 - "Схема: зум с привязкой к курсору"
Cohesion: 0.29
Nodes (6): Намерение, Не цели, Ограничения, Подходы, Схема: зум с привязкой к курсору, Цели

### Community 44 - "Повтор «Один раз» — исправление поля даты (дизайн)"
Cohesion: 0.11
Nodes (14): RepeatCombo, Global Constraints, Review Focus, Task 1: Разделитель и подсказка, Task 2: Тёмный DatePicker с иконкой календаря, Task 3: Сборка, GUI-перепроверка и релиз 0.0.15.2b, Повтор «Один раз»: исправление поля даты Implementation Plan, Намерение (+6 more)

### Community 45 - "Чекбокс «Запретить создание скриншотов» и кнопка «Удалить скриншоты» — короткий дизайн"
Cohesion: 0.22
Nodes (8): Намерение, Не делаем, Оговорки, Подходы, Проверка, Цели, Чекбокс «Запретить создание скриншотов» и кнопка «Удалить скриншоты» — короткий дизайн, Что решил пользователь

### Community 46 - "Localizer.Apply"
Cohesion: 0.09
Nodes (20): EventItemTemplateSelector, CreateTemplate, EntryTemplate, HistoryTemplate, HotkeyCreateMarker, HotkeyItemTemplateSelector, CreateTemplate, EntryTemplate (+12 more)

### Community 47 - "WindowPickerDialog"
Cohesion: 0.07
Nodes (26): Monitor, Proc, Selected, Title, bd, BtnCancel, BtnOk, ModeCombo (+18 more)

### Community 48 - "Удаление существующих триггеров событий — короткий дизайн"
Cohesion: 0.14
Nodes (13): `EventDialog.xaml.cs`, `MainWindow.xaml.cs`, `Settings.cs`, Антицели, Намерение, Не цели, Ограничения, Подходы (+5 more)

### Community 50 - "Решение"
Cohesion: 0.18
Nodes (10): 1. Граница данных, 2. Версия, 3. Свежесть бинарников, 4. Харнессы в репозитории, 5. Локализация и XAML, Намерение, Ограничения, Политика данных и релиз (+2 more)

### Community 51 - "DesktopCapture.PhysicalMonitorRects"
Cohesion: 0.21
Nodes (4): DisplayDevices, DisplayModes, NativeDisplay, Этап 21 — Отказ от сторонних утилит

### Community 52 - "BackupManifest"
Cohesion: 0.22
Nodes (9): BackupManifest, checksums, created, events, hotkeys, presets, settings, version (+1 more)

### Community 53 - "Дизайн: исправление голосовых команд (этап 49)"
Cohesion: 0.17
Nodes (11): 1. Чистые функции (без диска и без UI), 2. Грамматика, 3. Конечный автомат wake-окна, 4. Вызов правил, Дизайн: исправление голосовых команд (этап 49), Причины в текущем коде, Проблема, Решение (подход А) (+3 more)

### Community 54 - "EventDialog.BtnOk_Click"
Cohesion: 0.10
Nodes (20): Global Constraints, Review Focus, Task 1: UI «Простого» и отступы редакторов, Task 2: Локализация новых подписей, Task 3: Полная верификация, Единицы простоя и отступы редакторов — Implementation Plan, Task 12: Диалог правила — типизированные редакторы и задержка, Approaches (+12 more)

### Community 55 - "AGENTS.md — проект Desktop Schematics"
Cohesion: 0.12
Nodes (16): AGENTS.md — проект Desktop Schematics, Визуальные изменения, Жёсткие запреты, Жёсткие запреты, Код и архитектура, Память, Полезные детали, Публикация (+8 more)

### Community 56 - "WindowLayoutStore.ShotPathOf"
Cohesion: 0.27
Nodes (3): WindowDataDto, layouts, Проверка совместимости по мониторам

### Community 57 - "ProfileStore.Load"
Cohesion: 0.19
Nodes (11): BindingProfiles, Global Constraints, Review Focus, Task 1: Модель, помощник и обратная совместимость, Task 2: Диалоги — режим, профиль и чекбоксы, Task 3: Применение профиля в горячих клавишах и событиях, Task 4: Обновление устаревшего утверждения плана, версия и релиз 0.0.11b, Task 5: GUI-проверка создания карточек (+3 more)

### Community 58 - "CheckBox"
Cohesion: 0.14
Nodes (14): ApplyIconsCheck, ApplySchemeCheck, ApplyWindowsCheck, PreviewIconsCheck, PreviewSchemeCheck, PreviewWindowsCheck, SettingsAutostart, SettingsBackground (+6 more)

### Community 59 - "[Monitor0]"
Cohesion: 0.05
Nodes (36): BitsPerPixel, DisplayFlags, DisplayFrequency, DisplayOrientation, Height, MonitorID, Name, PositionX (+28 more)

### Community 60 - "EventDialog"
Cohesion: 0.19
Nodes (3): WakeWordBox, EventDialog, Binding

### Community 61 - "List"
Cohesion: 0.24
Nodes (4): MonitorInfo, Header, OrientIndex, Summary

### Community 62 - "[Monitor0]"
Cohesion: 0.05
Nodes (36): BitsPerPixel, DisplayFlags, DisplayFrequency, DisplayOrientation, Height, MonitorID, Name, PositionX (+28 more)

### Community 63 - "ComboBox"
Cohesion: 0.40
Nodes (5): SchemePicker, SettingsLangCombo, SettingsThemeCombo, VoiceDeviceCombo, ComboBox

### Community 64 - "WaveInStream"
Cohesion: 0.13
Nodes (7): WaveInStream, CanRead, CanSeek, CanWrite, Length, Position, Аудио

### Community 65 - "WindowLayoutStore.List"
Cohesion: 0.14
Nodes (13): Локализация, Монтаж в коде, Намерение, Не делаем, Ограничения / оговорки, Подменю «Значки», Подменю «Значки» и «Окна» в меню трея — короткий дизайн, Подменю «Окна» (+5 more)

### Community 66 - "EventBinding"
Cohesion: 0.06
Nodes (37): EventBinding, delay, enabled, icons, param, profile, profileIcons, profileMode (+29 more)

### Community 68 - "Подменю «Пресеты» в трее — короткий дизайн"
Cohesion: 0.25
Nodes (7): Намерение, Не делаем, Ограничения, Подменю «Пресеты» в трее — короткий дизайн, Подход, Проверка, Цели

### Community 70 - "MainWindow"
Cohesion: 0.06
Nodes (9): 0.0.14.1b — 24.11.2026, AboutDialog, MainWindow, SelectedEvent, SelectedHotkey, SelectedIcon, SelectedProfile, SelectedWindow (+1 more)

### Community 71 - "Task 3: UI колонки «События» и диалог"
Cohesion: 0.22
Nodes (8): EventCreateMarker, Global Constraints, Review Focus, Task 1: Общий стиль карточки привязки, Task 3: UI колонки «События» и диалог, Task 4: EventManager и общий путь применения, Task 5: Локализация и итоговая проверка, События и карточки сценариев: Implementation Plan

### Community 72 - "ListBox"
Cohesion: 0.33
Nodes (6): EventList, HotkeyList, IconList, ProfilesList, WindowList, ListBox

### Community 73 - "VoskDictationEngine"
Cohesion: 0.24
Nodes (7): VoskDictationEngine, Review Focus, Task 1: Vosk P/Invoke-обёртка и нативная библиотека, Task 2: Модель рядом с exe и в установщике, Task 3: Выбор движка по языку приложения, Task 4: Vosk-распознавание и жизненный цикл, Task 5: Сборка, установщик, проверки, релиз 0.0.14.3b (CLOSED)

### Community 76 - "Global Constraints"
Cohesion: 0.33
Nodes (5): Global Constraints, Profiles Compact Apply Implementation Plan, Task 1: RED-харнес компактной панели, Task 2: GREEN — правка XAML, Task 3: Релиз 0.0.12.11b

### Community 108 - "HotkeyDialog"
Cohesion: 0.10
Nodes (6): ComboText, HotkeyDialog, KBDLLHOOKSTRUCT, LowLevelKeyboardProc, Result, TextBox

### Community 131 - "SpkModel"
Cohesion: 0.09
Nodes (8): Vosk, Model, Vosk, EndpointerMode, DEFAULT, LONG, SHORT, VERY_LONG

### Community 135 - "Review Focus"
Cohesion: 0.29
Nodes (6): Global Constraints, Review Focus, Task 1: RED-харнесс разграничителей, Task 2: GREEN — XAML, Task 3: проверки, деплой, Граф, коммит, Разграничители колонок в «Выборе окон» Implementation Plan

### Community 136 - "Профили: компактная кнопка «Применить»"
Cohesion: 0.33
Nodes (5): Намерение, Не цели, Ограничения, Профили: компактная кнопка «Применить», Решение

### Community 137 - "MainWindow.IconPreview_Click"
Cohesion: 0.50
Nodes (4): IconPreviewImage, ProfilePreviewImage, WindowPreviewImage, Image

### Community 138 - "Вертикальные разграничители колонок в диалоге «Выбор окон»"
Cohesion: 0.33
Nodes (5): Вертикальные разграничители колонок в диалоге «Выбор окон», Намерение, Ограничения, Подходы, Решение

### Community 143 - "StackPanel"
Cohesion: 0.40
Nodes (5): DetailsPanel, EditorList, PreviewOnlyPanel, ProfileCard, StackPanel

### Community 145 - "HotkeyBinding"
Cohesion: 0.13
Nodes (16): HotkeyBinding, combo, Description, enabled, icons, profile, profileIcons, profileMode (+8 more)

### Community 149 - "IconLayoutStore"
Cohesion: 0.07
Nodes (27): IconLayoutStore, Dir, ShotsDir, Важные пути, Команды, Оговорки и ловушки, Передача состояния — Desktop Schematics, Правила пользователя (действуют) (+19 more)

### Community 151 - "Review Focus"
Cohesion: 0.25
Nodes (7): Global Constraints, Review Focus, Task 1: RED-харнесы, Task 2: XAML «Значки» и «Окна», Task 3: Обработчики, Task 4: Релиз 0.0.12.9b, Кнопки «Создать» и контекстное меню в «Значках» / «Окнах» Implementation Plan

### Community 152 - "Review Focus"
Cohesion: 0.29
Nodes (6): Global Constraints, [Preset Wording Cleanup] Implementation Plan, Review Focus, Task 1: Харнесы на формулировки (RED), Task 2: Правки live-текста, Task 3: Чистка мёртвых записей

### Community 153 - "Review Focus"
Cohesion: 0.18
Nodes (10): File ownership (не_crossing), Global Constraints, Review Focus, Task A — Инфраструктура, версия, установщик, тесты, документы, Task B — Локализация, мелочи UX, разбиение ShotViewer, Task C — Backup v2, Task D — Поведение приложения, Task E — Уборка мёртвого кода (+2 more)

### Community 154 - "Tasks 4–9: шесть изолированных детекторов (параллельная фаза)"
Cohesion: 0.16
Nodes (10): IdleTrigger, LASTINPUTINFO, Task 10: Общая верификация фазы детекторов, Task 4: `EventTriggers.Schedule.cs` — расписание, Task 5: `EventTriggers.Idle.cs` — простой, Task 6: `EventTriggers.Power.cs` — питание, Task 7: `EventTriggers.Monitor.cs` — конкретный монитор, Task 8: `EventTriggers.Foreground.cs` — приложение в фокусе (+2 more)

### Community 155 - "ProfileBinding"
Cohesion: 0.18
Nodes (11): ProfileItem, DisplayName, Info, ProfileBinding, applyIcons, applyScheme, applyWindows, icons (+3 more)

### Community 156 - "Review Focus"
Cohesion: 0.22
Nodes (8): Global Constraints, Review Focus, Task 1: Харнесы (RED), Task 2: Реализация отдельной кнопки, Task 3: Релиз 0.0.12.8b, Task 4: Ширина колонки 330 и высота кнопки «Создать» (дополнение пользователя), Task 5: Профили как Значки (прямые углы, плотные отступы), Профили: отдельная кнопка «Создать» Implementation Plan

### Community 157 - "Review Focus"
Cohesion: 0.29
Nodes (6): Dialog Spacing Implementation Plan, Global Constraints, Review Focus, Task 1: Харнесы (RED), Task 2: XAML и GREEN, Task 3: Релиз 0.0.12.6b

### Community 158 - "Идеи для будущего развития Desktop Schematics"
Cohesion: 0.33
Nodes (5): 1. Профили / «рабочие режимы» — рекомендуется начать с этого, 2. Безопасное применение / Undo, 3. Умное расписание, 4. Перенос настроек одним файлом, Идеи для будущего развития Desktop Schematics

### Community 159 - "ProfileDialog"
Cohesion: 0.24
Nodes (4): ProfileDialog, Chosen, Result, Task 3: Вкладка «Профили», диалог и применение

### Community 160 - "TextBox"
Cohesion: 0.28
Nodes (7): CommandBox, DelayBox, HourCombo, IdleTextBox, MinuteCombo, PowerPercentBox, TextBox

### Community 161 - "Дизайн: отдельная кнопка «Создать» во вкладке «Профили»"
Cohesion: 0.22
Nodes (8): Approaches, Дизайн: отдельная кнопка «Создать» во вкладке «Профили», Намерение, Ограничения, Проверки, Решение, Уточнение пользователя (23.11.2026, «Наоборот, сделай "Профили" как "Значки"», «Да»), Уточнение пользователя (23.11.2026, одобрено «Да»)

### Community 168 - "Дизайн: плотное расположение списков в диалогах"
Cohesion: 0.29
Nodes (6): Дизайн: плотное расположение списков в диалогах, Макет, Намерение, Ограничения, Подходы, Решение

### Community 172 - "EventManager"
Cohesion: 0.26
Nodes (4): EventManager, Task 11: `EventManager` — таймер, состояния, задержка B, гейтирование, Task 2: Служба распознавания и подключение к EventManager, `Events.cs`

### Community 173 - "Дорожная карта идей — Desktop Schematics"
Cohesion: 0.02
Nodes (84): Где мы сейчас, Дорожная карта идей — Desktop Schematics, Критерий готовности любого этапа, Принципы приоритизации, Этап 0 — Уборка формулировок и харнес локализации (релиз 0.0.12.11b), Этап 101 — Мягкие тени у всплывающих слоёв, Этап 102 — Семантическая палитра для проверок и ошибок, Этап 103 — Единая типографическая шкала (+76 more)

### Community 174 - "Review Focus"
Cohesion: 0.25
Nodes (7): Global Constraints, Review Focus, Task 1: Харнес визуальных правок (RED), Task 2: XAML-правки, Task 3: GREEN и сборка, Task 4: Релиз 0.0.12.3b, UI Design Fixes Implementation Plan

### Community 176 - "VoiceTriggerService.CapturePhrase"
Cohesion: 0.22
Nodes (8): Global Constraints, Self-review, Task 1: Сервис одноразового диктанта, Кнопки голосового ввода в диалоге события — план реализации, Global Constraints, Vosk Russian Dictation Implementation Plan, Техническое решение, Жизненный цикл

### Community 177 - "Профили / рабочие режимы — дизайн"
Cohesion: 0.20
Nodes (9): Интерфейс, Метки имён, Модель и данные, Подход к предпросмотру, Проверки, Профили / рабочие режимы — дизайн, Релиз, Цель (+1 more)

### Community 178 - "Сводные списки"
Cohesion: 0.67
Nodes (3): По порядку, По приоритету (без готовых), Сводные списки

### Community 179 - "Дизайн: отображение поворота монитора на схеме"
Cohesion: 0.22
Nodes (8): Дизайн: отображение поворота монитора на схеме, Намерение и причина, Не-цели и ограничения, Подходы и выбор, Проверка, Решение (как делать), Цели, Что остаётся планировщику

### Community 180 - "Review Focus"
Cohesion: 0.22
Nodes (6): Global Constraints, Review Focus, Task 2: Общий предпросмотр без дублирования, Task 4: DATA-политика и совместимость, Task 5: Релиз `0.0.10b`, Профили Implementation Plan

### Community 181 - "ProfileBinding"
Cohesion: 0.23
Nodes (7): CompatibilityResult, ProfileCompatibility, Description, ProfileStore, Path, Этап 77 — Подсказка о совместимости схемы, Этап 8 — Автоподбор профиля по мониторам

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
Cohesion: 0.18
Nodes (5): 0.0.10b — 22.11.2026, PreviewHelper, Этап 11 — Предпросмотр «до/после» профиля, Части реализации, которые остаются на исполнителя, Подходы

### Community 190 - "EventDialog.EventDialog"
Cohesion: 0.27
Nodes (7): DisplayName, NameMarks, Task 2: Модель и хранилище событий, Task 1: Модель, хранилище и метки имён, Этап 100 — Векторные пиктограммы типов в списках, Этап 13 — Поиск и фильтр в списках, Этап 43 — Метка «применено сейчас» в списках

### Community 191 - "EventRecord"
Cohesion: 0.10
Nodes (20): EventRecord, Param, Preset, Result, Time, Type, Global Constraints, Review Focus (+12 more)

### Community 192 - "Дизайн: кнопки голосового ввода в диалоге события (этап 50)"
Cohesion: 0.25
Nodes (7): Где меняется интерфейс, Дизайн: кнопки голосового ввода в диалоге события (этап 50), Запрос, Поведение, Подходы, Тесты, Что не меняется

### Community 193 - "Tools.NormalizeBindingJson"
Cohesion: 0.13
Nodes (11): EventStoreData, history, rules, Global Constraints, Review Focus, Self-Review, Task 1: RED-харнес совместимости формата, Task 2: помощник нормализации и точки загрузки (+3 more)

### Community 194 - "WindowLayoutStore.Load"
Cohesion: 0.17
Nodes (10): WindowEntry, WindowLayout, Этап 28 — Состояние окон при сохранении раскладки, Кнопки «Создать» и контекстное меню в «Значках» / «Окнах» — дизайн, Намерение, Не-цели, Ограничения, Подходы (+2 more)

### Community 195 - "WindowEntryDto"
Cohesion: 0.18
Nodes (11): WindowEntryDto, height, maximized, minimized, monitor, path, proc, title (+3 more)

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

### Community 202 - "Новые триггеры событий — дизайн"
Cohesion: 0.09
Nodes (21): UI (`EventDialog.xaml`, `EventDialog.xaml.cs`), Антицели, Архитектура детекции, Вычислитель условий (новый файл `EventTriggers.cs`, добавить в `csproj`), Главное окно (`MainWindow.xaml.cs`), Локализация (`Settings.cs`), Менеджер (`Events.cs`, `EventManager`), Модель (`Events.cs`) (+13 more)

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
Cohesion: 0.13
Nodes (8): AddTimeButton, BtnCancel, BtnOk, CommandMicButton, WakeWordMicButton, Button, Review Focus, Task 2: Кнопки микрофона в `EventDialog`

### Community 213 - "Review Focus"
Cohesion: 0.25
Nodes (7): Global Constraints, Review Focus, Task 1: RED-харнес ширины предпросмотра, Task 2: GREEN — масштаб по ширине и прокрутка, Task 3: Релиз `0.0.14.4b`, Task 5: Подпись предпросмотра в левом верхнем углу (дополнение к релизу 0.0.14.4b), Ширина предпросмотра схемы в «Профилях»: Implementation Plan

### Community 214 - "Review Focus"
Cohesion: 0.33
Nodes (5): Global Constraints, Review Focus, Task 1: Публичные документы, лицензия и инструкция публикации, Task 2: Скрипт публикации по allowlist и защита от утечек, Публикация Desktop Schematics (приватная разработка + выборочные публичные версии) Implementation Plan

### Community 215 - "CfgMonitor"
Cohesion: 0.27
Nodes (4): SchemeLayout, CfgMonitor, MonitorColumn, ColumnDefinition

### Community 216 - "RoutedEventArgs"
Cohesion: 0.08
Nodes (18): Global Constraints, Review Focus, Task 1: RED-харнесс и регистрация, Task 2: GREEN — модель, UI, guards, удаление, Task 3: проверки и деплой, Настройки скриншотов Implementation Plan, Global Constraints, Review Focus (+10 more)

### Community 217 - "Program.Main"
Cohesion: 0.15
Nodes (7): Global Constraints, Review Focus, Self-review (выполняется автором плана), Task 1: Чистые функции подбора фраз в `Services.Voice.cs`, Task 2: `EventManager.FindVoiceRules` и вызов всех совпадающих правил, Исправление голосовых команд (этап 49) — план реализации, Program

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
Nodes (4): Description, EventStore, HistoryPath, Marker

### Community 226 - "ProfilePreviewCanvas"
Cohesion: 0.50
Nodes (4): ActualWidth, ProfilePreviewCanvas, SchemeCanvas, Canvas

### Community 228 - "Подменю «Значки» и «Окна» в меню трея — план реализации"
Cohesion: 0.25
Nodes (7): Global Constraints, Review Focus, Self-Review (заполняется автором плана), Task 1: RED-харнесс и регистрация в агрегаторе, Task 2: Реализация подменю (GREEN), Task 3: Интеграция, проверки и деплой, Подменю «Значки» и «Окна» в меню трея — план реализации

### Community 231 - "Review Focus"
Cohesion: 0.29
Nodes (6): Global Constraints, Review Focus, Task 1: RED-харнесс для подменю «Пресеты», Task 2: GREEN — модель, харнесс-помощник и CreateTray, Task 3: Проверки и деплой, Подменю «Пресеты» в трее Implementation Plan

### Community 234 - "Review Focus"
Cohesion: 0.29
Nodes (6): Global Constraints, Review Focus, Task 1: RED-проверки подменю «Профили», Task 2: GREEN — локализация, подменю и помощник, Task 3: Релиз 0.0.14.9b (CLOSED), Профили в меню трея Implementation Plan

### Community 236 - "Review Focus"
Cohesion: 0.33
Nodes (5): Global Constraints, Review Focus, Task 2: Мгновенная перерисовка и указатель края, Task 3: Полная верификация, Отображение поворота монитора на схеме — план реализации

### Community 238 - "Автоматическое восстановление касания мониторов — короткий дизайн"
Cohesion: 0.33
Nodes (5): Автоматическое восстановление касания мониторов — короткий дизайн, Намерение, Оговорки, Подход, Проверка

### Community 239 - "ForegroundTrigger"
Cohesion: 0.24
Nodes (7): ForegroundTrigger, Review Focus, Task 1: Модель и валидация, Task 2: Детектор «Процесс», Task 3: Диалоги, Task 4: Применение раскладки окон, Task 5: Релиз

### Community 241 - "Привязка профилей к горячим клавишам и событиям — дизайн"
Cohesion: 0.22
Nodes (8): Валидация, Модель и данные, Подход (вариант 1, выбран пользователем), Привязка профилей к горячим клавишам и событиям — дизайн, Применение, Проверки, Цель, Что не входит

### Community 242 - "WindowLayoutDto"
Cohesion: 0.40
Nodes (5): WindowLayoutDto, mode, name, savedAt, windows

### Community 243 - "Дизайн: выбор раскладки окон и событие «Процесс»"
Cohesion: 0.29
Nodes (6): Дизайн: выбор раскладки окон и событие «Процесс», Намерение, Ограничения, Подходы, Цели, Что остаётся исполнителю

### Community 244 - "IconItem"
Cohesion: 0.50
Nodes (4): IconItem, DisplayName, Name, Saved

### Community 245 - "Border"
Cohesion: 0.50
Nodes (4): bd, CardBorder, DetailsBorder, Border

### Community 246 - "WindowItem"
Cohesion: 0.50
Nodes (4): WindowItem, DisplayName, Name, Saved

## Knowledge Gaps
- **213 isolated node(s):** `Run`, `DatePicker`, `ListBox`, `Label`, `Binding` (+208 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 1292 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **111 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `MainWindow` connect `MainWindow` to `Loc.T`, `MainWindow.xaml.cs`, `Window`, `ShotViewer`, `Scheme`, `Tools`, `HotkeyBinding`, `App`, `ProfileBinding`, `MainWindow.BuildEditorPanel`, `MainWindow.Warn`, `SelectionChangedEventArgs`, `List`, `PreviewHelper.RenderMonitors`, `EventBinding`, `Task 3: UI колонки «События» и диалог`, `RoutedEventArgs`, `Профили в меню трея — дизайн`, `Review Focus`, `HotkeyDialog`, `IconItem`, `WindowItem`?**
  _High betweenness centrality (0.146) - this node is a cross-community bridge._
- **Are the 10 inferred relationships involving `MainWindow` (e.g. with `App.ShowMain()` and `Task 4: EventManager и общий путь применения`) actually correct?**
  _`MainWindow` has 10 INFERRED edges - model-reasoned connections that need verification._
- **What connects `Run`, `DatePicker`, `ListBox` to the rest of the system?**
  _213 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `Loc.T` be split into smaller, more focused modules?**
  _Cohesion score 0.07087486157253599 - nodes in this community are weakly interconnected._
- **Why does `EventBinding` connect `EventBinding` to `MainWindow.xaml.cs`, `EventTriggers.IsTrue`, `HotkeyBinding`, `IconLayoutStore`, `Tasks 4–9: шесть изолированных детекторов (параллельная фаза)`, `VoiceTriggerService.Stop`, `VoiceTriggerService`, `VoiceSettings`, `EventManager`, `VoiceTriggerService.CapturePhrase`, `Дизайн: исправление голосовых команд (этап 49)`, `ProfileStore.Load`, `EventDialog`, `List`, `EventDialog.EventDialog`, `EventRecord`, `Tools.NormalizeBindingJson`, `MainWindow`, `Task 3: UI колонки «События» и диалог`, `Новые триггеры событий — дизайн`, `Спека: переименование поля привязок `preset` → `scheme``, `Program.Main`, `EventStore`, `ForegroundTrigger`, `Привязка профилей к горячим клавишам и событиям — дизайн`?**
  _High betweenness centrality (0.076) - this node is a cross-community bridge._
- **Are the 32 inferred relationships involving `EventBinding` (e.g. with `EventDialog.BtnOk_Click()` and `Task 2: Модель и хранилище событий`) actually correct?**
  _`EventBinding` has 32 INFERRED edges - model-reasoned connections that need verification._
- **Should `WindowLayoutStore` be split into smaller, more focused modules?**
  _Cohesion score 0.11711711711711711 - nodes in this community are weakly interconnected._