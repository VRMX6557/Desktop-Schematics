# Дизайн: пикер схем на вкладке «Схема»

Дата: 22.11.2026  
Статус: одобрен пользователем (вариант 2 + метка, 22.11.2026)

## Намерение и причина

До удаления типа `Preset` рядом с подписью «Схема расположения:» был выпадающий список,
который позволял загрузить схему из пресета в редактор и создать новую схему из текущего
состояния мониторов. После перехода на независимые типы (`Scheme`) пикер исчез — вкладка
«Схема» потеряла быстрый доступ к сохранённым схемам. Пользователь просит вернуть тот же
пикер, но работающий со схемами из `SchemeStore`, с строго заданным составом пунктов.

Кроме того, кнопка «Обновить» переименовывается в «Текущее»: по факту она не обновляет схему,
а захватывает текущее расположение мониторов в редактор.

## Цели

- Вернуть ComboBox рядом с «Схема расположения:» с пунктами в порядке:
  1. `"-"` — текущее расположение мониторов;
  2. все имена схем из `SchemeStore.LoadAll()` **с меткой `▣`** (`NameMarks.SchemeName`), как в «Значках», «Окнах» и «Профилях»; метка добавляется только в UI, в файлы не пишется;
  3. последний пункт `PickerCreateText` («Создать») **полужирным**.
- Поведение пунктов:
  - `"-"` — захватить текущие мониторы в редактор (эквивалент нажатия «Текущее»), не применяя к мониторам;
  - имя схемы — загрузить сохранённую `.cfg` схемы в редактор **без применения** к мониторам;
  - «Создать» — открыть `RenameDialog` для ввода имени, создать новую схему из текущих мониторов под этим именем, сохранить и выбрать её в пикере.
- Рядом с пикером кнопка «Переименовать» для переименования выбранной схемы (аналог старого `BtnRename`). Кнопка **неактивна**, когда в пикере выбрано `-` или «Создать» (активна только для имени схемы).
- Переименовать `BtnRefreshScheme` с «Обновить» на «Текущее» на том же месте справа в панели (в UI и локализации), без переноса кнопки.

## Не-цели / анти-цели

- Не менять формат данных `*.scheme.json`, `*.cfg` и привязок.
- Не мигрировать старые preset-файлы (решение пользователя от 22.11.2026).
- Не использовать авто-имя при создании — имя вводится пользователем в `RenameDialog`.
- Не применять схемы к физическим мониторам из пикера (только загрузка в редактор).
- Не трогать вкладку «Пресеты» (заглушка) и пользовательские данные.

## Ограничения

- C# 5, классический MSBuild, .NET Framework 4.8.
- Ответы/UI только на русском; локализация через `Loc.T` и словарь `Settings.cs`.
- `.ps1` — ASCII-only, русские строки через `U()`, без `Format-Table`.
- GUI-проверка только после отдельного разрешения пользователя.
- Изменения `.cs`/`.ps1`/`.md`/`.iss`/`.txt` после пересчёта stamp ломают `graph.fresh` —
  stamp пересчитывать последним.

## Подходы и выбор

1. ~~Вернуть пикер по образцу старого с авто-именем.~~ Отклонено пользователем.
2. **Пикер + ввод имени в `RenameDialog` + кнопка «Переименовать» (выбрано).** Загрузка через
   `SchemeLayout.Load`, сохранение через `SchemeStore.Save` + `SchemeLayout.SaveConfig`,
   переименование через `SchemeStore.Rename`. Пользователь уточнил требование 22.11.2026.
3. Пикер только для загрузки, создание через кнопку «Сохранить». Не выполняет требование
   про последний пункт «Создать».

Пользователь выбрал вариант 2 с дополнительной кнопкой переименования.

## Как это делается (решённые детали)

- XAML: в DockPanel `MainWindow.xaml` L281-310 рядом с текстом «Схема расположения:»
  добавить `ComboBox x:Name="SchemePicker"` шириной ~130 с
  `ItemContainerStyle="{StaticResource PresetPickerItemStyle}"` (стиль уже есть, L15-40,
  DataTrigger на `{x:Static local:MainWindow.PickerCreateText}` задаёт `FontWeight=Bold`),
  `SelectionChanged="SchemePicker_SelectionChanged"`, подсказкой про загрузку схемы в редактор.
- `MainWindow.xaml.cs`: уже есть `PickerCreateText` (L65-66) и `bool _pickerSync` (L39) —
  использовать как есть.
- `SchemePicker_SelectionChanged`: если выбран `PickerCreateText` → вернуть PreviousSelected
  и вызвать `CreateSchemeFromCurrentState()`; если `"-"` → `BtnRefreshScheme_Click`;
  иначе снять метку через `NameMarks.Strip(NameMarks.Scheme, selected)`, найти схему по
  сырому имени и `OpenSchemeInEditor(scheme, false)`. То же снятие метки — в
  `BtnRenameScheme_Click`.
- `OpenSchemeInEditor(Scheme s, bool edit)`: адаптация старого `OpenPresetScheme` —
  `SchemeLayout.Load(s)` → `List<CfgMonitor>`; пусто → `Warn`; очистить
  editorMonitors/editorBoxes/editorPrimaryBoxes/editorPosBoxes; для каждого `CfgMonitor`
  собрать `MonitorInfo` + `EditableMonitor` (X/Y/Freq/OrientIndex/Primary/Enabled,
  CustomName из `Tools.LoadNames()`); `selectedEm=null`; `RenderScheme()`; `BuildEditorPanel()`;
  `editingScheme = edit ? s : null`; `suppressNextSchemeAutoRefresh=true`;
  `showingPresetScheme=true`; `MainTabs.SelectedIndex = 1` (схема — индекс 1, не 2).
- `CreateSchemeFromCurrentState()`: `CaptureAllMonitors()`; пусто → `Warn` + выход;
  `RenameDialog` с пустым начальным именем, списком существующих имён и `prefix: NameMarks.Scheme`,
  `allowExisting: false` (дубликаты отклоняет диалог); `created=DateTime.Now.ToString("yyyy-MM-dd HH:mm")`;
  `order` = количеству существующих; заполнить `MonitorRef` из мониторов;
  `SchemeStore.Save(scheme)` + `SchemeLayout.SaveConfig(...)`; обновить ItemsSource пикера;
  выбрать новое имя; `OpenSchemeInEditor(target, true)`.
- `BtnRenameScheme_Click`: взять выбранную схему из пикера (не `-` и не «Создать»), иначе `Warn`;
  `RenameDialog` с текущим именем и списком остальных имён, `allowExisting: false`,
  `prefix: NameMarks.Scheme`; `SchemeStore.Rename(s, dlg.Result)`; `RefreshSchemePicker()`;
  программно выбрать новое имя через `_pickerSync`; `LogUi`/`SetStatus`. Обработать
  `IOException` («Схема с таким именем уже существует») через `Warn`.
- Синхронизация списка: `RefreshSchemePicker()` читает `SchemeStore.LoadAll()` и строит
  `ObservableCollection<string>`/List: `"-"` + `NameMarks.SchemeName(name)` + `PickerCreateText`.
  Вызывать при входе
  на вкладку «Схема» (`MainTabs_SelectionChanged`, индекс 1), после создания и после
  `BtnSaveScheme_Click` (переименование/сохранение). `_pickerSync` оборачивает программную
  установку `SelectedItem`, чтобы не срабатывал `SelectionChanged`.
- Переименование: `BtnRefreshScheme Content="Текущее"` (на месте, справа в DockPanel); рядом с пикером `Button x:Name="BtnRenameScheme" Content="Переименовать" Click="BtnRenameScheme_Click"`. В XAML у кнопки `IsEnabled="False"` initial, а `RefreshSchemePicker()` и `SchemePicker_SelectionChanged` включают её только для выбранного имени схемы: `BtnRenameScheme.IsEnabled = RawSchemeName(SchemePicker.SelectedItem) != "-" && selected != PickerCreateText && !string.IsNullOrEmpty(...)`. Для `-` и «Создать» кнопка остаётся неактивной.
- Локализация в `Settings.cs`: `{ "Текущее", "Current" }`, `{ "Имя схемы", "Scheme name" }`,
  `{ "Новое имя схемы:", "New scheme name:" }`, `{ "Введите имя схемы.", "Enter a scheme name." }`,
  `{ "Схема с таким именем уже существует.", "A scheme with this name already exists." }`.
  «Переименовать» уже есть в словаре (L316). Обновить харнесы, которые ищут старую подпись.

## Что остаётся исполнителю

- Точные имена методов и расположение кода — по факту файлов (C# 5).
- Формат сообщений `SchemeHint`/`SetStatus` — в стиле существующих.
- Харнесы `tests\verify_*.ps1` и реестр `tests\run_verify_all.ps1`; TDD RED→GREEN.
- Сборка, версия (мелкая правка → 0.0.12b.1), деплой, установщик, Граф, коммит — по
  правилам AGENTS.md после зелёных проверок.
