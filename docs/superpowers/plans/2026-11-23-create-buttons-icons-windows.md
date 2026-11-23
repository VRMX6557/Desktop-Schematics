# Кнопки «Создать» и контекстное меню в «Значках» / «Окнах» Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [x]`) syntax for tracking.

**Goal:** Привести вкладки «Значки» и «Окна» к паттерну «Профилей»: отдельная кнопка «Создать» под карточкой и контекстное меню правой кнопки «Изменить / Дублировать / Удалить».

**Architecture:** XAML повторяет структуру «Профилей» (Border + ListBox + отдельная Button, ContextMenu на ListBox); обработчики в существующих partial-классах переиспользуют готовые методы сохранения/переименования/удаления. Для «Окон» добавляется только отсутствующий обработчик дублирования. Тесты — PowerShell-харнесы, проверяющие разметку и код.

**Tech Stack:** WPF / C# 5 / .NET Framework 4.8, классический MSBuild, PowerShell-харнесы.

**Spec:** `docs/superpowers/specs/2026-11-23-create-buttons-icons-windows-design.md`

## Global Constraints
- C# 5, AnyCPU, `Prefer32Bit=false`; `.ps1` только ASCII, русские строки через `U()`; без `Format-Table`.
- Не трогать `presets\`, `app.settings.json`, `app.events.json`, пользовательские данные; не нажимать «Применить» при проверках.
- Колонки «Значки»/«Окна» остаются 330 px; список без MaxHeight-изменений (новый Border только обрамляет список).
- Версия релиза `0.0.12.9b`, `ASSEMBLY=0.0.12.9`; установщик `DS_0.0.12.9b_setup.exe`.
- GUI-проверка только по отдельному разрешению.

## Review Focus
- Кнопка «Создать» вызывает тот же сценарий, что старая «Сохранить текущие» / «Выбрать окна» → тест `create.callsSave`.
- Контекстное меню открывается по правой кнопке именно на карточке и выбирает её → тест `create.rightClickSelect`.
- «Изменить» переименовывает, «Дублировать» копирует, «Удалить» удаляет → тесты `create.iconMenu`, `create.windowMenu`, `create.windowDuplicate`.
- Удалённые кнопки не остались ни в XAML, ни в виде обращений из кода → тест `create.noLegacyButtons`.
- Текущие харнесы не регрессируют → `tests\run_verify_all.ps1`.

---

### Task 1: RED-харнесы

**Files:**
- Create: `tests/verify_create_buttons.ps1`
- Modify: `tests/verify_windows_ui.ps1:32-35`

**Interfaces:**
- Consumes: текущие имена обработчиков `BtnIconSaveCurrent_Click`, `BtnIconFromPreset_Click`, `BtnIconRename_Click`, `BtnIconDelete_Click`, `BtnWindowSaveCurrent_Click`, `BtnWindowRename_Click`, `BtnWindowDelete_Click` из `MainWindow.Icons.cs` / `MainWindow.Windows.cs`.
- Produces: имена новых элементов `BtnIconNew`, `BtnWindowNew`, `BtnWindowDuplicate_Click`, `IconList_PreviewMouseRightButtonUp`, `WindowList_PreviewMouseRightButtonUp`.

- [x] **Step 1: Создать харнес `tests/verify_create_buttons.ps1` (ASCII only)**

Шаблон: `$repo = Split-Path -Parent $PSScriptRoot`; `. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')`; `Check([bool]$ok,[string]$name)`; `ReadText([string]$name)` через `[System.IO.File]::ReadAllText(..., UTF8)`; `U([int[]]$codes)`; в конце `Finalize`.
Вырезать `$icons = $xaml.Substring($xaml.IndexOf('<TabItem Header="' + $iconsTab + '">'), ...)` до `<TabItem Header="' + $windowsTab + '">`, и `$windows` — до `<TabItem Header="' + $scenariosTab + '">`. Код собрать из всех `MainWindow*.cs`.

Ожидаемые проверки (имена в кавычках — точные):
- `create.iconNew`: `$icons.Contains('x:Name="BtnIconNew"')` и `Click="BtnIconNew_Click"`; то же для windows → `create.windowNew`.
- `create.iconCreateStyle`: фрагмент 400 символов от `x:Name="BtnIconNew"` содержит `Margin="7,4,0,0"`, `DynamicResource`, не содержит `Padding=` и `FontSize=`.
- `create.iconMenu`: `$icons` содержит `PreviewMouseRightButtonUp="IconList_PreviewMouseRightButtonUp"`, `ListBox.ContextMenu`, `Click="BtnIconRename_Click"`, `Click="BtnIconFromPreset_Click"`, `Click="BtnIconDelete_Click"`, `ContextMenu_Opened`; menu headers через `U()` («Изменить», «Дублировать», «Удалить»).
- `create.windowMenu`: то же для `WindowList_PreviewMouseRightButtonUp`, `BtnWindowRename_Click`, `BtnWindowDuplicate_Click`, `BtnWindowDelete_Click`.
- `create.noLegacyButtons`: ни в `$icons`, ни в `$windows` нет `x:Name="BtnIconSaveCurrent"`, `x:Name="BtnIconRename"`, `x:Name="BtnIconDelete"`, `x:Name="BtnWindowSaveCurrent"`, `x:Name="BtnWindowRename"`, `x:Name="BtnWindowDelete"`; `$code` не содержит `.IsEnabled` в строках с этими именами.
- `create.loadersKept`: `$icons` содержит `x:Name="BtnIconLoad"`; `$windows` содержит `x:Name="BtnWindowLoad"`.
- `create.callsSave`: `$code` содержит `void BtnIconNew_Click(` и `BtnIconSaveCurrent_Click(sender, e);`; `void BtnWindowNew_Click(` и `BtnWindowSaveCurrent_Click(sender, e);`.
- `create.rightClickSelect`: тела `IconList_PreviewMouseRightButtonUp` и `WindowList_PreviewMouseRightButtonUp` содержат `InputHitTest`, `VisualTreeHelper.GetParent`, `ItemContainerGenerator.IndexFromContainer`, `SelectedIndex`.
- `create.windowDuplicate`: тело `BtnWindowDuplicate_Click` содержит `AskWindowName(`, `WindowLayoutStore.Load(`, `new WindowLayout`, `WindowLayoutStore.Save(`, `Windows =`, `Mode =`.

- [x] **Step 2: Обновить `tests/verify_windows_ui.ps1`**

В строках 32, 34, 35 заменить проверки старых кнопок на: `create`-совместимые — `x:Name="BtnWindowNew"` и `Click="BtnWindowNew_Click"`, отсутствие трёх старых `x:Name=...`, наличие `x:Name="BtnWindowLoad"` (уже проверяется строкой 33). Остальные проверки (включая `$save` по `BtnWindowSaveCurrent_Click`) оставить.

- [x] **Step 3: Запустить харнесы и зафиксировать RED**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_create_buttons.ps1'`; ожидаем EXIT=1 и FAIL по всем новым проверкам.
Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_windows_ui.ps1'`; ожидаем FAIL по трём заменённым проверкам.

- [x] **Step 4: Commit RED**

`git add tests/verify_create_buttons.ps1 docs/superpowers/specs/2026-11-23-create-buttons-icons-windows-design.md docs/superpowers/plans/2026-11-23-create-buttons-icons-windows.md tests/verify_windows_ui.ps1`
`git commit -m "Test: create buttons and context menus harness (RED)."`

### Task 2: XAML «Значки» и «Окна»

**Files:** Modify `Desktop Schematics/MainWindow.xaml:358-520`

**Interfaces:**
- Consumes: `ContextMenu_Opened` из `MainWindow.Hotkeys.cs:82`; общий стиль Button (без Padding/FontSize).
- Produces: `BtnIconNew`, `BtnWindowNew`, `BtnWindowDuplicate_Click`, `IconList_PreviewMouseRightButtonUp`, `WindowList_PreviewMouseRightButtonUp` — обработчики добавляются в Task 3.

- [x] **Step 1: Переделать левую колонку «Значков»**

В `Grid Grid.Column="0" Grid.RowSpan="2"` заменить `ListBox x:Name="IconList" Grid.Row="0" SelectionChanged="IconList_SelectionChanged"` на `<Border Grid.Row="0" BorderBrush="{DynamicResource BorderCol}" BorderThickness="1">` + `<StackPanel Orientation="Vertical">`, внутри: `<ListBox x:Name="IconList" VerticalAlignment="Top" Margin="2" Background="Transparent" BorderThickness="0" SelectionChanged="IconList_SelectionChanged" PreviewMouseRightButtonUp="IconList_PreviewMouseRightButtonUp">` (без изменения высоты списка) с `<ListBox.ContextMenu FlowDirection="LeftToRight" Placement="MousePoint" Opened="ContextMenu_Opened">` и MenuItems «Изменить» → `BtnIconRename_Click`, «Дублировать» → `BtnIconFromPreset_Click`, «Удалить» → `BtnIconDelete_Click`; существующие ItemContainerStyle/ItemTemplate перенести без изменений. После `</ListBox>` добавить `<Button x:Name="BtnIconNew" Content="Создать" Click="BtnIconNew_Click" HorizontalAlignment="Left" Margin="7,4,0,0" Background="{DynamicResource BtnBg}" Foreground="{DynamicResource Fg}" BorderBrush="{DynamicResource BorderCol}"/>`; закрыть StackPanel/Border.

- [x] **Step 2: Убрать старые кнопки в «Значках»**

В нижнем `StackPanel Grid.Row="1"` удалить весь первый `Border` с `UniformGrid Columns="3"` (`BtnIconSaveCurrent`, `BtnIconRename`, `BtnIconDelete`) и `Margin="0,0,0,6"`; оставить второй `Border` с `BtnIconLoad` «Загрузить» без изменений.

- [x] **Step 3: Аналогично переделать «Окна»**

Повторить Step 1 для `WindowList`: `PreviewMouseRightButtonUp="WindowList_PreviewMouseRightButtonUp"`, MenuItems «Изменить» → `BtnWindowRename_Click`, «Дублировать» → `BtnWindowDuplicate_Click`, «Удалить» → `BtnWindowDelete_Click`, кнопка `BtnWindowNew` → `BtnWindowNew_Click`. В Step 2 удалить Border с `BtnWindowSaveCurrent`/`BtnWindowRename`/`BtnWindowDelete`; оставить `BtnWindowLoad` «Применить».

- [x] **Step 4: GREEN XAML-частей харнеса**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_create_buttons.ps1'`; ожидаем PASS `create.iconNew`, `create.windowNew`, `create.iconCreateStyle`, `create.iconMenu`, `create.windowMenu`, `create.noLegacyButtons`, `create.loadersKept`; остальные FAIL до Task 3.

### Task 3: Обработчики

**Files:**
- Modify `Desktop Schematics/MainWindow.Icons.cs:25-70,167-221` (убрать обращения к `BtnIconSaveCurrent`, добавить `BtnIconNew_Click` и `IconList_PreviewMouseRightButtonUp`)
- Modify `Desktop Schematics/MainWindow.Windows.cs:84-168` (убрать обращения к `BtnWindowSaveCurrent`, добавить `BtnWindowNew_Click`, `WindowList_PreviewMouseRightButtonUp`, `BtnWindowDuplicate_Click`)

**Interfaces:**
- Consumes: `SelectedIcon`, `SelectedWindow`, `AskIconName`, `AskWindowName`, `IconLayoutStore.PathOf/Save`, `WindowLayoutStore.Load/Save`.
- Produces: те же имена обработчиков, что перечислены в Interfaces Task 2 + `BtnWindowDuplicate_Click`.

- [x] **Step 1: Убрать ссылки на удалённые кнопки**

Удалить четыре строки `BtnIconSaveCurrent.IsEnabled = false/true;` в `BtnIconsSave_Click` и `BtnIconSaveCurrent_Click`; две строки `BtnWindowSaveCurrent.IsEnabled = false/true;` в `BtnWindowSaveCurrent_Click`. Сохранить весь остальной bodies без изменений.

- [x] **Step 2: Добавить «Создать» и правый клик для Значков**

В `MainWindow.Icons.cs` добавить:
```
void BtnIconNew_Click(object sender, RoutedEventArgs e) { BtnIconSaveCurrent_Click(sender, e); }

void IconList_PreviewMouseRightButtonUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
{
    // Копия ProfilesList_PreviewMouseRightButtonUp с заменой ProfilesList на IconList.
}
```
Тело правого клика: `if (IconList == null) return;` → `DependencyObject hit = IconList.InputHitTest(e.GetPosition(IconList)) as DependencyObject;` → цикл `while (hit != null)` с `ListBoxItem`, `ItemContainerGenerator.IndexFromContainer(item)`, `IconList.SelectedIndex = index`, `hit = VisualTreeHelper.GetParent(hit);`.

- [x] **Step 3: Добавить «Создать», правый клик и дублирование для Окон**

В `MainWindow.Windows.cs` добавить `BtnWindowNew_Click` → `BtnWindowSaveCurrent_Click(sender, e);`, `WindowList_PreviewMouseRightButtonUp` по образцу Step 2 с `WindowList`, и:
```
void BtnWindowDuplicate_Click(object sender, RoutedEventArgs e)
{
    string old = SelectedWindow;
    if (string.IsNullOrEmpty(old)) { Warn(Loc.T("Выберите раскладку окон.")); return; }
    WindowLayout src = WindowLayoutStore.Load(old);
    if (src == null) { Warn(Loc.T("Раскладка окон не найдена.")); return; }
    string name = AskWindowName(old, false);
    if (name == null) return;
    var copy = new WindowLayout { Name = name, Mode = src.Mode, Windows = src.Windows };
    try
    {
        WindowLayoutStore.Save(copy);
        RefreshWindowLibrary();
        LogUi(Loc.T("Раскладка окон скопирована: ") + old + " -> " + name);
    }
    catch (Exception ex) { Warn(Loc.T("Ошибка копирования окон: ") + ex.Message); }
}
```

- [x] **Step 4: GREEN всех харнесов и сборка**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_create_buttons.ps1'` → EXIT=0, все PASS.
Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_windows_ui.ps1'` → RESULT=PASS, FAIL=0.
Run: `build\build_task12.ps1` → `MSBUILD_EXIT=0`.

- [x] **Step 5: Commit**
`git add Desktop\ Schematics/MainWindow.xaml Desktop\ Schematics/MainWindow.Icons.cs Desktop\ Schematics/MainWindow.Windows.cs tests/verify_create_buttons.ps1 tests/verify_windows_ui.ps1`
`git commit -m "UI: Create buttons and context menus in Icons and Windows."`

### Task 4: Релиз 0.0.12.9b

**Files:** `build\version.txt`, версионные файлы через `build\set_version.ps1`, HANDOFF, леджер, Граф, установщик.

- [x] **Step 1: Версия** — `build\version.txt` → `0.0.12.9`, `set_version.ps1` → VERSION `0.0.12.9b`, ASSEMBLY `0.0.12.9`; обновить ожидания `verify_app_version.ps1` / `verify_installer.ps1`, README и spec релиза.
- [x] **Step 2: Сборка/деплой/установщик** — закрыть процесс, `/t:Rebuild`, `build\deploy_restart.ps1` → `hash match: True`, `build\build_installer.ps1` → `DS_0.0.12.9b_setup.exe`; записать хеши в HANDOFF и леджер.
- [x] **Step 3: Граф и прогон** — пересобрать Граф uv-tool, удалить служебные файлы .NET Delete, записать 64-hex; `tests\run_verify_all.ps1` → HARNESS_FAIL=0, FILES=16, PRESETS_IDENTICAL=True, CSHARP_TESTS_FAIL=0, BACKUP_V2_FAIL=0, graph.fresh PASS, artifact.hashMatch PASS, RESULT=PASS. Перепроверить хеш после правок .md (при несовпадении — повторная пересборка и amend).
- [x] **Step 4: GUI** — только после отдельного разрешения: проверить «Создать» и меню в двух вкладках; «Применить» не нажимать.
- [x] **Step 5: Коммит** — только одобренный макет `create-buttons-icons-windows-mockup.png`, без пользовательских данных; `git commit -m "UI: Create buttons and context menus in Icons and Windows, release 0.0.12.9b."`
