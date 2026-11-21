# Отложенное применение настроек — Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Перевести выбор темы и языка в два ряда с выпадающими списками и сделать все Five настроек вкладки «Настройки» отложенными: до нажатия «Применить» ничего не сохраняется, неактивная кнопка и синие точки показывают ожидающие изменения.

**Architecture:** XAML получает два `ComboBox` и пять маркеров; code-behind хранит базовый снимок и выбранные значения, сравнивает их и применяет одной операцией; `App.xaml.cs` получает публичный вход в пересоздание окна. Тесты статические (харнесс) + визуальный скрипт без нажатия Apply.

**Tech Stack:** C# 5, WPF, .NET Framework 4.8, classic non-SDK MSBuild, AnyCPU.

**Spec:** `C:\Users\VRMX\Documents\OpenCode projects\Desktop Schematics\docs\superpowers\specs\2026-11-20-settings-apply-design.md`

## Global Constraints

- Отвечать пользователю ТОЛЬКО на русском; комментарии в коде — на русском.
- `.ps1` только ASCII; кириллица в проверках — через `\uXXXX`; не использовать `Format-Table`.
- Не удалять/перезаписывать `presets\`; `app.settings.json` неChanging; мониторы не перестраивать; «Применить» на вкладке «Схема» не нажимать.
- Не подписывать скриншоты; не запускать `label_shots.ps1`.
- Маркер — точка цвета `Accent` (`#FF0E8CD5`) слева от подписи; кнопка «Применить» неактивна при отсутствии изменений.
- Do NOT press the new «Применить» during visual tests: это записало бы `app.settings.json` и изменило тему/язык пользователя. Перезапуск приложения сбрасывает pending-состояние.
- git отсутствует: вместо коммитов — снапшоты файлов в `C:\Users\VRMX\AppData\Local\Temp\opencode\sdd-settings-apply\` и записи в `settings_apply_ledger.md`.

## Review Focus

| Риск | Тест, который его закрывает |
|---|---|
| Изменения применяются до нажатия Apply | Харнесс: в Changed-обработчиках нет присваиваний `AppSettings.Theme`, `AppSettings.Lang`, `AutoStart.Set`, `AppUiSettings.Marks`, `AppUiSettings.ShowLog`; все присваивания — внутри `ApplyPendingSettings()`. |
| Выбор в ComboBox пересоздаёт окно | Харнесс: обработчики `SettingsThemeCombo_SelectionChanged` / `SettingsLangCombo_SelectionChanged` вызывают только `UpdatePendingMarkers()`; `RebuildUiPublic()` встречается только в `ApplyPendingSettings()`. |
| Кнопка/точки рассинхронизированы с состоянием | Харнесс: `HasPendingChanges()` и `UpdatePendingMarkers()` определены; визуальный скрипт снимает `settings_apply_pending.png` с активной кнопкой и пятью точками, `settings_apply_clean.png` — с неактивной кнопкой без точек. |
| Apply пишет не все пять настроек или пересоздаёт окно дважды | Харнесс: все пять присваиваний внутри `ApplyPendingSettings()`; ровно один вызов `RebuildUiPublic()`; `App.ApplyResources()` — только при смене темы. |
| В статус-баре остались старые элементы/обработчики | Харнесс: отсутствие `AutostartBox`, `BtnLang`, `BtnTheme`, `BtnTheme_Click`, `BtnLang_Click`, `Autostart_Changed` в XAML и code-behind; строка состояния `StatusText` сохранена. |

---

### Task 1: XAML вкладки и локализация

**Files:**
- Modify: `MonitorPresetsApp\MainWindow.xaml` (строки 480-559)
- Modify: `MonitorPresetsApp\Settings.cs` (`Loc.En`)
- Test: `C:\Users\VRMX\AppData\Local\Temp\opencode\verify_hotkey_cards.ps1`

**Interfaces:**
- Consumes: `Accent` brush (`Themes/Dark.xaml:12`, `#FF0E8CD5`).
- Produces (точные имена): `SettingsThemeCombo`, `SettingsLangCombo`, `ThemeDirty`, `LangDirty`, `AutostartDirty`, `MarksDirty`, `ShowLogDirty`, `BtnSettingsApply`; обработчики `SettingsThemeCombo_SelectionChanged`, `SettingsLangCombo_SelectionChanged`, `SettingsApply_Click`.

- [ ] **Step 1: Добавить RED-проверки в харнесс**

В конец `verify_hotkey_cards.ps1` перед `Write-Output ('RESULT=' ...)` добавить ASCII-строки:

```powershell
Check ([regex]::IsMatch($xaml, 'x:Name="SettingsThemeCombo"')) 'apply.themeCombo'
Check ([regex]::IsMatch($xaml, 'x:Name="SettingsLangCombo"')) 'apply.langCombo'
Check ([regex]::IsMatch($xaml, '\u0422\u0435\u043c\u0430:')) 'apply.themeLabel'
Check ([regex]::IsMatch($xaml, '\u042f\u0437\u044b\u043a:')) 'apply.langLabel'
Check ([regex]::IsMatch($xaml, 'x:Name="ThemeDirty"')) 'apply.themeDirty'
Check ([regex]::IsMatch($xaml, 'x:Name="LangDirty"')) 'apply.langDirty'
Check ([regex]::IsMatch($xaml, 'x:Name="AutostartDirty"')) 'apply.autostartDirty'
Check ([regex]::IsMatch($xaml, 'x:Name="MarksDirty"')) 'apply.marksDirty'
Check ([regex]::IsMatch($xaml, 'x:Name="ShowLogDirty"')) 'apply.showLogDirty'
Check ([regex]::IsMatch($xaml, 'x:Name="BtnSettingsApply"')) 'apply.applyBtn'
Check ([regex]::IsMatch($xaml, '{StaticResource Accent}')) 'apply.accentMark'
Check (-not [regex]::IsMatch($xaml, 'x:Name="BtnTheme"|x:Name="BtnLang"|x:Name="AutostartBox"')) 'apply.noStatusBarControls'
```

- [ ] **Step 2: Запустить харнесс и подтвердить FAIL**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'C:\Users\VRMX\AppData\Local\Temp\opencode\verify_hotkey_cards.ps1'`
Expected: новые `apply.*` — FAIL, `RESULT=FAIL`.

- [ ] **Step 3: Изменить XAML**

Заменить `BtnSettingsTheme`/`SettingsLang` на два горизонтальных `StackPanel`: `TextBlock Text="Тема:"` + `ComboBox x:Name="SettingsThemeCombo"` с элементами «Тёмная»/«Светлая»; `TextBlock Text="Язык:"` + `ComboBox x:Name="SettingsLangCombo"` с элементами «Русский»/«English». Добавить `SelectedValue` не задавать —初始值 выставит code-behind. Установить `SelectionChanged="SettingsThemeCombo_SelectionChanged"` и `SelectionChanged="SettingsLangCombo_SelectionChanged"`.

Перед подписью каждой из пяти настроек (`SettingsMarks`, `SettingsAutostart`, `SettingsShowLog`, и двух новых рядов) поставить `<Ellipse x:Name="...Dirty" Width="8" Height="8" Fill="{StaticResource Accent}" Visibility="Collapsed" Margin="0,0,6,0" VerticalAlignment="Center"/>`.

После секции «О программе» добавить `<Button x:Name="BtnSettingsApply" Content="Применить" IsEnabled="False" Click="SettingsApply_Click" HorizontalAlignment="Left" Margin="0,12,0,0"/>`.

Удалить из статус-бара `AutostartBox`, `BtnLang`, `BtnTheme`, оставить `StatusText`. Прочие вкладки не трогать.

- [ ] **Step 4: Дополнить `Loc.En`**

Индексатором (не `Add`, чтобы не дублировать) записать ключи: «Тема:», «Язык:», «Русский», «English», «Применить», «Настройки применены.», «Изменения не применены.». Уже существующие «Тёмная»/«Светлая» не дублировать.

- [ ] **Step 5: Запустить харнесс и подтвердить PASS**

Run: та же команда, что в Step 2.
Expected: все `apply.*` PASS, `RESULT=PASS`. Build на этом шаге ожидаемо красный (отсутствуют обработчики из Task 2) — зафиксировать в ledger как ожидаемое.

- [ ] **Step 6: Снапшот и ledger**

Скопировать три файла в `sdd-settings-apply\snapshots\task-1-{before,after}\`, записать `Task 1: complete` в `settings_apply_ledger.md`.

---

### Task 2: Отложенное состояние и Apply в MainWindow

**Files:**
- Modify: `MonitorPresetsApp\MainWindow.xaml.cs` (конструктор 102-108; 1437-1562)
- Test: `C:\Users\VRMX\AppData\Local\Temp\opencode\verify_hotkey_cards.ps1`

**Interfaces:**
- Consumes: имена контролов Task 1; `App.ApplyResources()` (already public); `App.RebuildUiPublic()` — задача Task 3.
- Produces (точные сигнатуры): `bool HasPendingChanges()`, `void UpdatePendingMarkers()`, `void ApplyPendingSettings()`, `void SettingsApply_Click(object sender, RoutedEventArgs e)`; поля `baseTheme`, `baseLang`, `baseAutostart`, `baseMarks`, `baseShowLog`, `selTheme`, `selLang`, `selAutostart`, `selMarks`, `selShowLog`.

- [ ] **Step 1: Добавить RED-проверки в харнесс**

```powershell
Check ([regex]::IsMatch($code, 'bool HasPendingChanges\(')) 'apply.hasPending'
Check ([regex]::IsMatch($code, 'void UpdatePendingMarkers\(')) 'apply.markersFn'
Check ([regex]::IsMatch($code, 'void ApplyPendingSettings\(')) 'apply.applyFn'
Check ([regex]::IsMatch($code, 'void SettingsApply_Click\(')) 'apply.applyHandler'
Check ([regex]::IsMatch($code, 'baseTheme')) 'apply.baseline'
Check ([regex]::IsMatch($code, 'AppSettings\.Theme\s*=')) 'apply.writesTheme'
Check ([regex]::IsMatch($code, 'AppSettings\.Lang\s*=')) 'apply.writesLang'
Check ([regex]::IsMatch($code, 'AutoStart\.Set\(')) 'apply.writesAutostart'
Check ([regex]::IsMatch($code, 'AppUiSettings\.Marks\s*=')) 'apply.writesMarks'
Check ([regex]::IsMatch($code, 'AppUiSettings\.ShowLog\s*=')) 'apply.writesShowLog'
Check ([regex]::IsMatch($code, 'RebuildUiPublic\(\)')) 'apply.singleRebuild'
Check (-not [regex]::IsMatch($code, 'void BtnTheme_Click|void BtnLang_Click')) 'apply.noLegacyHandlers'
```

- [ ] **Step 2: Запустить харнесс и подтвердить FAIL**

Run: та же команда.
Expected: новые `apply.hasPending` … PASS/FAIL как на 단계 RED — FAIL, `RESULT=FAIL`.

- [ ] **Step 3: Реализовать отложенное состояние**

В конструкторе удалить строки с `AutostartBox.IsChecked`, `BtnLang.Content`, `BtnTheme.Content`; после `RefreshSettingsUi()` инициализировать `base*`/`sel*` из `AppSettings.Theme`, `AppSettings.Lang`, `AutoStart.IsEnabled()`, `AppUiSettings.Marks`, `AppUiSettings.ShowLog`.

Переписать `RefreshSettingsUi()` так, чтобы он только выставлял выбранные значения в `SettingsThemeCombo`/`SettingsLangCombo` и чекбоксы, обновлял `LogLabel`/`LogBox` по `selShowLog` и вызывал `UpdatePendingMarkers()`; убрать чтение файловых настроек внутри него.

Обработчики `SettingsMarks_Changed`, `SettingsAutostart_Changed`, `SettingsShowLog_Changed` и новые `SettingsThemeCombo_SelectionChanged`, `SettingsLangCombo_SelectionChanged` должны только обновлять соответствующие `sel*` и вызывать `UpdatePendingMarkers()`. Удалить `Autostart_Changed`, `BtnTheme_Click`, `BtnLang_Click`.

Реализовать `HasPendingChanges()` — попарное сравнение `sel*` с `base*`; `UpdatePendingMarkers()` — `Visibility.Visible/Collapsed` у пяти точек и `BtnSettingsApply.IsEnabled = HasPendingChanges()`.

Реализовать `ApplyPendingSettings()`: если нет изменений — вернуться; иначе записать пять значений, при смене темы вызвать `App.ApplyResources()`, при смене темы или языка — один раз `((App)Application.Current).RebuildUiPublic()`; иначе обновить `RefreshPresets()`, `RefreshIconLibrary()`, `RefreshHotkeys()`, `LogLabel`/`LogBox`; `SetStatus(Loc.T("Настройки применены."))`. `SettingsApply_Click` просто вызывает `ApplyPendingSettings()`.

- [ ] **Step 4: GREEN + сборка**

Run: харнесс; затем
`& 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\MSBuild.exe' 'C:\Users\VRMX\Documents\OpenCode projects\Desktop Schematics\Desktop Schematics\MonitorPresets.csproj' /p:Configuration=Debug /p:Platform=AnyCPU /v:minimal /nologo`
Expected: `RESULT=PASS`; `MSBUILD_EXIT=0` ожидается после Task 3 (пока `RebuildUiPublic` отсутствует — зафиксировать как ожидаемое).

- [ ] **Step 5: Снапшот и ledger**

Снапшоты `task-2-{before,after}` (MainWindow.xaml.cs, harness), строка `Task 2: complete`.

---

### Task 3: Публичный RebuildUiPublic и финальная верификация

**Files:**
- Modify: `MonitorPresetsApp\App.xaml.cs` (226-238)
- Test: `C:\Users\VRMX\AppData\Local\Temp\opencode\verify_hotkey_cards.ps1`
- Create: `C:\Users\VRMX\AppData\Local\Temp\opencode\verify_settings_apply.ps1`

**Interfaces:**
- Consumes: `ApplyPendingSettings()` из Task 2.
- Produces: `public void RebuildUiPublic()` — обёртка над существующим `RebuildUi()`.

- [ ] **Step 1: RED-проверка**

```powershell
$appCode = [System.IO.File]::ReadAllText((Join-Path $root 'App.xaml.cs'))
Check ([regex]::IsMatch($appCode, 'public void RebuildUiPublic\(')) 'apply.rebuildPublic'
```

- [ ] **Step 2: Запустить харнесс — FAIL `apply.rebuildPublic`, `RESULT=FAIL`.**

- [ ] **Step 3: Реализовать и собрать**

Добавить в `App.xaml.cs` рядом с `RebuildUi()`:

```csharp
public void RebuildUiPublic() { RebuildUi(); }
```

Запустить MSBuild (команда из Task 2 Step 4). Expected: `MSBUILD_EXIT=0` (только известные MSB3270/MSB3644).

- [ ] **Step 4: Визуальная проверка без Apply**

Создать ASCII-скрипт `verify_settings_apply.ps1` по образцу `verify_scheme_snap.ps1`: открыть вкладку «Настройки», снять `settings_apply_clean.png` (кнопка неактивна, точек нет); выбрать другую тему и язык, изменить метки и журнал, снять `settings_apply_pending.png` (пять синих точек, кнопка активна); убрать одно изменение, снять `settings_apply_partial.png`; вывести хэш `app.settings.json` до/после и `UNCHANGED=True`; НЕ нажимать «Применить». Затем закрыть приложение и запустить `deploy_restart.ps1` — pending сбрасывается.

- [ ] **Step 5: Финальные проверки**

Run: харнесс; `verify_presets_unchanged.ps1`; сравнение хэшей `app.settings.json` и `app.settings.user.real.json`; `Get-Process 'Desktop Schematics'`.
Expected: `RESULT=PASS`, `PRESETS_IDENTICAL=True` (13 файлов), `SETTINGS_IDENTICAL=True`, приложение запущено.

- [ ] **Step 6: Ledger и отчёт**

Снапшоты `task-3-{before,after}`, `settings_apply_ledger.md` со строкой `Task 3: complete`, отчёт с командами и путями снимков.

## Self-Review

- Spec coverage: два ряда с подписями (Task 1), ComboBox (Task 1), Apply и неактивность (Task 1+2), синие точки (Task 1+2), все пять настроек отложены и применяются вместе (Task 2), удаление трёх элементов статус-бара (Task 1), трейное меню не тронуто (Task 3), тест без нажатия Apply (Task 3) — покрыто.
- Step scan: каждый шаг содержит одну проверку или одно конкретное изменение.
- Type consistency: имена контролов и методов совпадают во всех задачах.
- Review Focus: пять рисков закрыты проверками в Task 1–3.
- Proportion: план короче описываемого кода, детали_impl заданы сигнатурами и именами, а не телами.
