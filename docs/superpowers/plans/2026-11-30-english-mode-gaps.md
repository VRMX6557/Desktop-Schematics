# English Mode Gaps Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans (or subagent-driven-development) to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Устранить P1-пробелы английского режима: русский текст внутри неактивных вкладок, диалогов, контекстных меню и динамических шаблонов.

**Architecture:** Причины две: (1) `Localizer.Apply` обходит только визуальное дерево и вызывается в конструкторе/`Loaded`, когда содержимое неактивных вкладок и диалогов ещё не реализовано; (2) повторный `Apply` может перезаписать `TextBlock.Text` с привязкой. Исправление — отложенный `Apply` на `MainTabs.SelectionChanged` и на `Loaded` диалогов, обход контекстных меню при открытии, защита привязанных свойств в `Translate`. Ключи `En` уже есть — новые не добавляем, кроме реально недостающих.

**Tech Stack:** WPF / C# 5 / .NET Framework 4.8, классический MSBuild; харнесы PowerShell ASCII-only с `U()`.

**Spec:** `docs/superpowers/specs/2026-11-30-english-mode-gaps-design.md`

## Global Constraints

- Код только C# 5, без синтаксиса C# 6+.
- `.ps1` только ASCII, русские строки через `U()`, без `Format-Table`; tools-gate блокирует `format` даже в переменной и `Remove-Item -Recurse`.
- Не трогать `userdata\`, `app.settings.json`, `app.events.json`, `presets.settings.json`; не нажимать «Применить» и не перестраивать мониторы во время проверок.
- GUI-проверка — только по явной команде пользователя `GUI` / `GUI N`, с навыком `impeccable`.
- Версия — только 4-й компонент; перед релизом перепроверить `build\version.txt` (параллельные сессии уже выпустили `0.0.20.5b`/`0.0.20.6b`).
- Коммит — только своих файлов, явным `git add`, без `git add -A`, без пуша.

## Review Focus

- Переключение вкладки «Настройки» после запуска: всё содержимое должно быть английским, а не только заголовки вкладок.
- Диалоги `Profile`, `Choose windows`, `Event`, `Hotkey`, `About`: при открытии в английском режиме все подписи и кнопки английские.
- Контекстное меню выбора схемы и кнопки «Создать» в динамических шаблонах: не остаются русскими.
- `TextBlock.Text` с привязкой не должен терять привязку при повторном `Localizer.Apply`; пользовательские имена не переводятся.
- Сстрелки трея и тёмный диалог удаления не регрессируют.

---

### Task G1: Защита привязок в `Localizer.Apply`

**Files:**
- Modify: `Desktop Schematics\Settings.cs:968-1011` (`Translate`)
- Test: `tests\verify_localizer_binding_safe.ps1`

**Interfaces:**
- Consumes: `Loc.T(string)`, `Localizer.Apply(DependencyObject)`.
- Produces: `Translate` пропускает контролы с активным `BindingExpression`; повторный `Apply` не ломает биндинги.

- [ ] **Step 1: RED-харнес**
  Создать ASCII-харнес: `$src = Src 'Settings.cs'`, вырезать метод `Translate`; потребовать, чтобы перед присваиванием `tb.Text`, `Label.Content`, `Button.Content`, `ComboBoxItem.Content`, `MenuItem.Header`, `TabItem.Header`, `ContentPresenter.Content` была проверка `BindingOperations.GetBindingExpression` (или эквивалентная проверка). Запуск: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_localizer_binding_safe.ps1'`; ожидать `HARNESS_FAIL>0`.

- [ ] **Step 2: GREEN — минимальная правка**
  В `Translate` добавить helper `HasBinding(DependencyObject obj, DependencyProperty prop)` и guards перед каждым присваиванием строковых свойств. Не трогать `Loc.T` и карту `En`.

- [ ] **Step 3: Проверка**
  Run: тот же харнес; Expected: `HARNESS_FAIL=0`. Плюс `verify_loc_exact_match.ps1` и `verify_localization.ps1` — зелёные.

- [ ] **Step 4: Commit** — вместе с остальными задачами потока G не коммитить до интеграции D.

### Task G2: Отложенный `Apply` при смене вкладки

**Files:**
- Modify: `Desktop Schematics\MainWindow.Scheme.cs:199-245` (`MainTabs_SelectionChanged`)
- Modify: `Desktop Schematics\MainWindow.xaml.cs` (если нужен helper для выбранного `TabItem`)
- Test: `tests\verify_tab_localization.ps1`

**Interfaces:**
- Consumes: `Localizer.Apply(DependencyObject)` из G1.
- Produces: при выборе любой вкладки её содержимое переводится в текущем языке.

- [ ] **Step 1: RED-харнес**
  Харнес проверяет, что `MainTabs_SelectionChanged` содержит отложенный вызов `Dispatcher.BeginInvoke(DispatcherPriority.Loaded, ...)` с `Localizer.Apply` до всех early returns, и что `LocalizeItemContainerToolTip` остаётся в конструкторе. Expected: RED.

- [ ] **Step 2: GREEN**
  Добавить в `MainTabs_SelectionChanged` сразу после guard: `Dispatcher.BeginInvoke(DispatcherPriority.Loaded, new Action(delegate { Localizer.Apply(this); }));` — либо точечный `Apply` к `ti.Content`, если полный обход опасен. Не трогать логику выбора вкладок.

- [ ] **Step 3: Проверка** — харнес GREEN, `verify_mainwindow_xaml_localization.ps1` зелёный.

### Task G3: Локализация диалогов, меню и шаблонов

**Files:**
- Modify: `Desktop Schematics\ProfileDialog.xaml.cs`, `WindowPickerDialog.xaml.cs`, `EventDialog.xaml.cs`, `HotkeyDialog.xaml.cs`, `AboutDialog.xaml.cs`
- Modify: `Desktop Schematics\MainWindow.Scheme.cs` (`SchemeContextMenu_Opened`)
- Test: `tests\verify_dialogs_and_menus_localized.ps1`

**Interfaces:**
- Consumes: `Localizer.Apply` из G1.
- Produces: диалоги и контекстные меню переводятся при появлении в визуальном дереве.

- [ ] **Step 1: RED-харнес**
  Проверить наличие `Loaded += delegate { Localizer.Apply(this); };` (или equivalent) в пяти диалогах, `Localizer.Apply(menu)` в `SchemeContextMenu_Opened`, и `Loc.T("Создать")` в динамических шаблонах. Expected: RED.

- [ ] **Step 2: GREEN**
  Добавить `Loaded`-Apply в пять диалогов; в `SchemeContextMenu_Opened` вызвать `Localizer.Apply(menu)`; в шаблонах `MainWindow.xaml:262,308` заменить литерал на `Loc.T("Создать")` через подходящий обработчик/конвертер. Не трогать ключи `En` (уже есть).

- [ ] **Step 3: Проверка** — харнес GREEN, `verify_dialog_localization.ps1` зелёный.

### Task D: Релиз `0.0.20.x+1b`

- Перепроверить `build\version.txt`; увеличить 4-й компонент; прогнать `build\set_version.ps1`; обновить `.iss`, README, CHANGELOG, ROADMAP, `2026-11-21-data-policy-and-release.md`, версионные харнесы.
- `build\build_task12.ps1` → `MSBUILD_EXIT=0`; `tests\run_verify_all.ps1` → только известные external userdata failures; `build\deploy_restart.ps1` → `hash match: True`; `build\build_installer.ps1`; граф + свежая метка источника.
- Коммит только своих файлов, без пуша. GUI — только по отдельной команде `GUI` / `GUI N`.

## Self-review

- Spec coverage: G1–G3 покрывают три механические причины; D — релиз.
- Step scan: каждый шаг имеет RED-харнес и GREEN-правку.
- Type consistency: `Localizer.Apply(DependencyObject)` используется одинаково во всех задачах.
- Review Focus: все пять пунктов покрыты G1–G3.
- Proportion: план короче кода, который описывает.
