# Два выбора в окне горячей клавиши — план реализации

**Goal:** диалог горячей клавиши задаёт пресет и/или значки; сочетание применяет оба выбранных действия.

**Architecture:** в привязку добавляется поле `icons`; диалог получает второй ComboBox со служебными значениями «-» и «fromPreset»; `App` диспетчеризует применение через перегрузку `ApplyPresetInBackground`, сохраняя один `Interlocked`-флаг.

**Tech Stack:** C# 5, WPF, .NET Framework 4.8, классический MSBuild, без внешних зависимостей.

**Spec:** `docs/superpowers/specs/2026-11-19-hotkey-dialog-two-choices-design.md`

## Global Constraints
- C# 5 / .NET Framework 4.8 / AnyCPU / `Prefer32Bit=false`; только встроенные MSBuild/Windows.
- `.ps1` — ASCII-only, PowerShell 5.1; `Out-String`, не `Format-Table`.
- Не изменять данные в `presets\`; не подписывать скриншоты; не запускать `label_shots.ps1`.
- Применение к мониторам только вручную; тесты не меняют конфигурацию мониторов.
- Ответы пользователю — только на русском.

## Review Focus
- Старый JSON без `icons` — должен трактоваться как «значки не трогать».
- «Из пресета» без выбранного пресета — ошибка валидации, не сбой.
- Оба списка «-» — ошибка валидации, не пустая привязка.
- Пресет + явная раскладка — применяются оба действия, не одно вместо другого.
- Клон `Preset` должен нести `iconLayout`, иначе «Из пресета» игнорирует привязанную раскладку.

---

### Task 1: Модель, валидация, локализация

**Files:**
- Modify: `MonitorPresetsApp/Hotkeys.cs`
- Modify: `MonitorPresetsApp/Settings.cs`

- [ ] **Step 1: RED-харнесс**
  Создать ASCII-only `verify_hotkey_dialog_two_choices.ps1`: проверить наличие `public string icons` в `Hotkeys.cs`, констант `None`/`FromPreset`, `Validate` с четырьмя параметрами. Запустить → FAIL.

- [ ] **Step 2: Добавить `icons`, константы, хелперы и новую Validate**
  В `Hotkeys.cs`: `public string icons { get; set; }`; `public const string None = "-"`, `public const string FromPreset = "fromPreset"`; `PresetOf`, `IconOf`; `Validate(b, usedCombos, presetNames, iconNames)`; оставить 3-аргументную перегрузку, делегирующую с пустым списком раскладок.

- [ ] **Step 3: Локализация**
  В `Settings.cs/Loc.En` добавить ключи: «Пресеты:», «Значки:», «Выберите пресет или значки», «Сначала выберите пресет», «Раскладка значков не найдена».

- [ ] **Step 4: Сборка** → `MSBUILD_EXIT=0`.

### Task 2: Диалог

**Files:**
- Modify: `MonitorPresetsApp/HotkeyDialog.xaml`
- Modify: `MonitorPresetsApp/HotkeyDialog.xaml.cs`

- [ ] **Step 1: XAML** — Height 300, 9 строк, добавить `Label «Значки:»` и `ComboBox x:Name="IconCombo"` (строки 5–6), сдвинув `ErrorText` и кнопки.

- [ ] **Step 2: Конструктор** — новая сигнатура `(HotkeyBinding existing, IList<string> presetNames, IList<string> iconNames, bool duplicate = false)`; заполнить оба ComboBox элементами `ComboBoxItem { Content, Tag }`; «-» с `Foreground = (Brush)FindResource("FgDim")`; «Из пресета» через `Loc.T`; восстановить выбор существующей привязки под флагом `loading`.

- [ ] **Step 3: Автопереключение** — `PresetCombo_SelectionChanged`: при выборе пресета и `IconOf == None` → `FromPreset`; при сбросе пресета и `FromPreset` → `None`; явную раскладку не трогать.

- [ ] **Step 4: Сохранение** — `BtnOk_Click` собирает `preset`/`icons` из `Tag`, вызывает `Validate` со списком раскладок.

- [ ] **Step 5: Сборка** → `MSBUILD_EXIT=0`.

### Task 3: Вызовы и диспетчеризация

**Files:**
- Modify: `MonitorPresetsApp/MainWindow.xaml.cs`
- Modify: `MonitorPresetsApp/App.xaml.cs`
- Modify: `MonitorPresetsApp/Services.cs` (только при необходимости)

- [ ] **Step 1: Вызовы диалога** — `EditHotkey`: собрать `iconNames = IconLayoutStore.List()` и передать в конструктор; `HotkeyMenuImport_Click`: передать `IconLayoutStore.List()` в `Validate`.

- [ ] **Step 2: Перегрузка применения** — в `App.xaml.cs` добавить `ApplyPresetInBackground(Preset p, string source, bool withIcons, string iconLayout, Action<string> onFinished)`; старый 4-аргументный вызов делегирует с `iconLayout = null`; клон `Preset` копирует `iconLayout`; после `MonitorService.ApplyPreset(ap)` при непустом `iconLayout` вызвать `IconLayoutStore.Load(iconLayout)` с обработкой ошибок; `p == null` допустим при непустом `iconLayout`.

- [ ] **Step 3: Обработчик горячей клавиши** — использовать `PresetOf`/`IconOf`, проверить наличие пресета и раскладки, передать `withIcons = (icons == FromPreset)` и явный `iconLayout`; статус показывает оба действия.

- [ ] **Step 4: Сборка** → `MSBUILD_EXIT=0`.

### Task 4: Проверка и скриншот

- [ ] **Step 1: RED-харнесс → PASS**.
- [ ] **Step 2: Сборка** → `MSBUILD_EXIT=0`.
- [ ] **Step 3: Деплой** — `deploy_restart.ps1`.
- [ ] **Step 4: Скриншот** диалога через ПКМ по пустой области списка «Создать», сохранить без подписей в `opencode\hotkey_create_dialog_two_choices.png`; показать пользователю ссылкой `file:///`.
- [ ] **Step 5: Сверить** `presets\` с бэкапом; подтвердить, что мониторы не менялись; закрыть диалог по «Отмена», `app.settings.json` не сохранять.
