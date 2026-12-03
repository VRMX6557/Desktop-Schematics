# Спека 2026-12-03 — счётчик в строке кнопок + «Открывать приложения» вместо ModeCombo

## Контекст

Диалог «Выбор окон» (`Desktop Schematics\WindowPickerDialog.xaml` / `.xaml.cs`), C# 5, WPF, .NET Framework 4.8.
База — текущее состояние после удаления чипов мониторов (`MonitorChipStyle` / `ChipsPanel` остаются удалёнными),
этапы 116 («Запомнить свернутые», `RememberMinimized`, `pendingRememberMinimized`), 119 («Добавить» свой процесс,
`AddButton`, `AddPanel`, `ModeCombo`-соседство), колонка «Монитор», `selBar`, «Выбрать все», `Grid.Row=4`,
«Сохранить выбранные» `Width=160` / «Отмена» `Width=90`.

Макет «до/после» v2 УТВЕРЖДЁН:
`docs\prototypes\2026-12-03-счётчик-строка-кнопок-открывать-приложения-после-v2.html` /
`docs\prototypes\2026-12-03-счётчик-строка-кнопок-открывать-приложения-после-v2.png`.
Одобренные макеты не меняются. Стиль/токены (`DynamicResource FgDim`, `WindowBg`, `BtnBg`, `Accent`, стиль чекбокса
приложения, `FontFamily`/`FontSize`, `Grid.Margin="14"`, `Grid.IsSharedSizeScope`, `SharedSizeGroup`, `Margin=12`) сохраняются.

## Требования

### 1. Счётчик «Выбрано N из M» на уровне кнопок

- `x:Name="CounterText"` сохраняется; текст прежний hardcoded `string.Format("Выбрано {0} из {1}", ...)`.
- Убрать `CounterText` из тулбара `Grid.Row=1`.
- `CounterText` переносится на `Grid.Row=4`, слева; `Foreground="{DynamicResource FgDim}"`, `VerticalAlignment="Center"`;
  кнопки остаются справа (`Width=160` / `Width=90`, `Margin=0,8,0,0`, `IsDefault` / `IsCancel` не меняются).
- Строка 4: Grid с двумя колонками `*` + `Auto`, `CounterText` в `Grid.Column=0`, кнопки в `Grid.Column=1`.
- Счётчик по-прежнему отражает частичный выбор (включая indeterminate «Выбрать все» и добавленные строки «Добавить»,
  `total=rows.Count`, выбранные added считаются); `UpdateCounter` / `RecalcSelectAll` не меняются по сути.
- Подписи не меняются: `Выбрано N из M`, `Сохранить выбранные`, `Отмена`, `Добавить`, `Выбрать все`, `Запомнить свернутые`.

### 2. `ModeCombo` → CheckBox «Открывать приложения»

- ComboBox `x:Name="ModeCombo"` (Width=170, «Открыть и переместить» / «Только переместить») удалён.
- `CheckBox x:Name="OpenAppsCheck" Content="Открывать приложения" IsChecked="True"`.
- В макете «Открывать приложения» свап с «Добавить» (как v2): «Открывать приложения» — в левой группе тулбара
  (после «Запомнить свернутые», `Margin="12,0,0,0"`), «Добавить» — в последней колонке тулбара (`Grid.Column=2`,
  `Margin="12,0,0,0"`); отступ 12; ничего прочего не меняется. «Добавить», `AddButton_Click`, `AddPanel`, `Grid.Row=2`,
  `Grid.Row="4"`, `BtnOk`, `BtnCancel`, `SelectAllCheck`, `RememberMinimizedCheck`, `MonitorColumn`, `PickerRowStyle`,
  `selBar`, `IsDefault`, `IsCancel`, ширины 160/90 не меняются.
- Маппинг режима не меняется; `Mode` остаётся `string` `"OpenAndMove"` / `"MoveOnly"`, сохраняется как раньше:
  - `OpenAppsCheck.IsChecked == true` (включён; default) → `Mode = "OpenAndMove"` (раньше `SelectedIndex==0` «Открыть и переместить»);
  - `OpenAppsCheck.IsChecked == false` (выключен) → `Mode = "MoveOnly"` (раньше `SelectedIndex==1` «Только переместить»);
  - `BtnOk_Click` читает `OpenAppsCheck.IsChecked == true` вместо `ModeCombo.SelectedIndex`;
  - `Mode = mode` в `BtnOk_Click`, `DialogResult = true`, `Mode = picker.Mode`, `WindowLayoutStore.Save(layout)`,
    `WindowLayoutStore.Save` → `d.mode = string.IsNullOrEmpty(l.Mode) ? "MoveOnly" : l.Mode`, `OpenAndMove`-ветка
    в `Services.Windows`, `pendingRememberMinimized`, `RememberMinimized` не меняются; поведение сохранения/запуска не меняется.

### 3. Локализация

- Точечно в `Settings.cs`: `Loc.En["Открывать приложения"] = "Open apps";` (или эквивалент, коротко).
- Не переписывать существующие блоки `Loc.En` (в т.ч. этапы 116/119/119-чипы, «Добавить», «Отмена», `lang`/`theme` defaults `system`);
  не трогать `lang` / `theme`. Существующие ключи «Открыть и переместить» / «Только переместить» не удаляются.
- `Localizer.Apply(this)` вызывается как раньше.

### 4. C# 5

- Без C# 6+: без interpolation `$"..."`, `nameof`, `?.`, `??=`, `out var`, expression-bodied members, auto-property initializers.

## Харнес `tests\verify_layout_mode.ps1`

- Чистый ASCII; русские литералы через `U()`; без `Format-Table` (и подстроки `format`); `. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')`;
  `Check`; `Finalize`; вывод `HARNESS_FAIL=...`; `EXIT=0` при зелёном; проверки по исходникам (XAML / `.xaml.cs` / `Settings.cs`), без GUI/сборки.
- Проверяет: `CounterText` на `Grid.Row=4`, не в тулбаре `Grid.Row=1`; `FgDim`; `VerticalAlignment=Center`; кнопки справа 160/90;
  `ModeCombo` удалён (`x:Name="ModeCombo"`, `ModeCombo.SelectedIndex`, «Открыть и переместить»/«Только переместить» в XAML диалога);
  `OpenAppsCheck` `Content="Открывать приложения"` `IsChecked="True"`; маппинг вкл→`OpenAndMove` / выкл→`MoveOnly`;
  `OpenAppsCheck.IsChecked`; `Mode` сохранение (`Mode = mode`, `public string Mode`, `Mode = picker.Mode`, `WindowLayoutStore.Save`, `d.mode`);
  `Save`/`Ok` сохранение `Mode`; `Loc.En` ключ «Открывать приложения»; C# 5;
  не трогать 116/119-чипы (`RememberMinimizedCheck`, `SelectAllCheck`, `AddButton`, `Grid.Row="4"`, `BtnOk`, `BtnCancel`,
  `MonitorColumn`, `selBar`, `MonitorChipStyle`/`ChipsPanel` отсутствуют).
- `tests\run_verify_all.ps1`: одна добавленная строка `'verify_layout_mode.ps1',`, все существующие вставки сохранены.

## Обновление устаревших проверок соседних харнесов

Точечно, без переписывания файлов, только про `ModeCombo` / `Открыть и переместить` / `Только переместить` / `ModeCombo.SelectedIndex`:
- `tests\verify_add_process.ps1` (`xaml.modeComboKept`, `xaml.addBeforeMode`, `$iMode`);
- `tests\verify_window_picker_chips.ps1` (`chips.modeComboKept`);
- `tests\verify_windows_picker.ps1` (`picker.modeCombo`, `modeOpenLabel`, `modeMoveLabel`, `modeComboWidth170`, `modeComboNotAutoNot200`, `modeSelectedIndex`).
Проверки 116/119-чипов, `CounterText`, `MonitorColumn`, `selBar`, `Grid.Row="2"`, `Width="170"`-колонок и т.п. сохраняются.

## Ограничения задачи

RED→GREEN без подагентов; без GUI, сборки, коммита, деплоя, «Применить», изменения версии;
не трогать `build`, `README`, `.iss`, `ROADMAP`, `HANDOFF`, `AGENTS`, `CHANGELOG`, `graphify-out`, `userdata`, `app.*.json`,
одобренные макеты, `MonitorChipStyle`, `ChipsPanel`; не менять `UpdateCounter` / `RecalcSelectAll` по сути;
не менять `Services.Windows.cs`, `MainWindow.Windows.cs` (Mode-цепочка уже корректна).
