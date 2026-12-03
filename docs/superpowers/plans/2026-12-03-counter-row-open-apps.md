# План 2026-12-03 — счётчик в строке кнопок + «Открывать приложения» вместо ModeCombo

Спека: `docs\superpowers\specs\2026-12-03-counter-row-open-apps.md`.
Макет v2 утверждён: `docs\prototypes\2026-12-03-счётчик-строка-кнопок-открывать-приложения-после-v2.*`.
Режим: inline, TDD RED→GREEN, без подагентов. C# 5. Без GUI/сборки/коммита/деплоя/версии/«Применить».

## Шаг 1 — RED

1. Написать `tests\verify_layout_mode.ps1` (ASCII, `U()`, `Verify-Lib`, `Check`, `Finalize`, без `Format-Table`,
   проверки по источникам): `CounterText` на `Grid.Row=4`, не в тулбаре; `FgDim`; `VerticalAlignment=Center`;
   кнопки справа 160/90; `ModeCombo` удалён; `OpenAppsCheck` `Content="Открывать приложения"` `IsChecked="True"`;
   маппинг вкл→`OpenAndMove` / выкл→`MoveOnly`; `OpenAppsCheck.IsChecked`; `Mode` сохранение; `Save`/`Ok` сохранение `Mode`;
   `Loc.En["Открывать приложения"]`; C#5; `HARNESS_FAIL=`; `Finalize`.
2. Прогнать `powershell.exe -NoProfile -ExecutionPolicy Bypass -File tests\verify_layout_mode.ps1` → `FAIL>0`, `EXIT=1`. Показать RED.

## Шаг 2 — GREEN: `WindowPickerDialog.xaml`

1. Строка 1 (тулбар): убрать `CounterText`; убрать `ComboBox ModeCombo`; «Открывать приложения» `CheckBox OpenAppsCheck`
   `IsChecked="True"` `Margin="12,0,0,0"` в левой группе (после `RememberMinimizedCheck`); `AddButton` `Content="Добавить"`
   `Margin="12,0,0,0"` в последней колонке `Grid.Column=2` (свап с места `ModeCombo`, как v2); `Grid.ColumnDefinitions`
   3 колонки `*` сохранены; остальное без изменений.
2. Строка 4: `StackPanel` → `Grid` 2 колонки `*` + `Auto`; `CounterText` `Grid.Row=4` `Grid.Column=0` `FgDim`
   `VerticalAlignment=Center` `Margin="12,0,8,0"`; кнопки `Grid.Column=1` справа `BtnOk` 160 `BtnCancel` 90 `Margin=0,8,0,0`;
   `Grid.Row="4"` сохранён. Подписи не менять.

## Шаг 3 — GREEN: `WindowPickerDialog.xaml.cs`

- `BtnOk_Click`: `string mode = OpenAppsCheck.IsChecked == true ? "OpenAndMove" : "MoveOnly";` (было
  `ModeCombo.SelectedIndex == 1 ? "MoveOnly" : "OpenAndMove"`); `Mode = mode;` и остальное в `BtnOk_Click` без изменений.
- `UpdateCounter` / `RecalcSelectAll` без изменений. C# 5.

## Шаг 4 — GREEN: `Settings.cs`

- Точечно в `static Loc()` добавить `Loc.En["Открывать приложения"] = "Open apps";`; не переписывать существующие блоки;
  `lang`/`theme` не трогать.

## Шаг 5 — обновить устаревшие проверки соседних харнесов (точечно)

- `tests\verify_add_process.ps1`: `xaml.modeComboKept`→проверка `OpenAppsCheck`; `$iMode`→`$iOpen`; `xaml.addBeforeMode`→`xaml.addAfterOpenApps` (свап v2); комментарий.
- `tests\verify_window_picker_chips.ps1`: `chips.modeComboKept`→`chips.openAppsCheckKept`.
- `tests\verify_windows_picker.ps1`: `picker.modeCombo`→`picker.openAppsCheck`; `modeOpenLabel`/`modeMoveLabel`→проверка `OpenAppsCheck`/`IsChecked="True"`/«Открывать приложения»; `modeComboWidth170`→удалить (Width=170 удалён); `modeComboNotAutoNot200`→переименовать без `ModeCombo`; `modeSelectedIndex`→`OpenAppsCheck.IsChecked`.
- Проверки 116/119-чипов и `CounterText` не трогать.

## Шаг 6 — агрегатор

- `tests\run_verify_all.ps1`: одна строка `'verify_layout_mode.ps1',`; не переписывать файл; сохранить все существующие вставки.

## Шаг 7 — проверка

- `tests\verify_layout_mode.ps1` → `HARNESS_FAIL=0`, `EXIT=0`.
- Соседние (все `EXIT=0`): `verify_add_process`, `verify_window_picker_chips`, `verify_windows_picker`, `verify_remember_minimized`,
  `verify_dialog_localization`, `verify_loc_exact_match`, `verify_monitor_connect_mode`, `verify_window_apply`, `verify_windows_model`,
  `verify_windows_ui`, `verify_localization`, `verify_dialogs_and_menus_localized`, `verify_default_language`.
- Подтвердить, что не изменены `build`, `README`, `.iss`, `ROADMAP`, `HANDOFF`, `AGENTS`, `CHANGELOG`, `graphify-out`, `userdata`,
  `app.*.json`, одобренные макеты `docs\prototypes\...`, `Services.Windows.cs`, `MainWindow.Windows.cs`, `MonitorChipStyle`, `ChipsPanel`.

## Не делать

GUI, сборка, коммит, деплой, версия, «Применить», изменение формата данных, изменение поведения сохранения/запуска,
изменение `UpdateCounter`/`RecalcSelectAll`, субагенты.
