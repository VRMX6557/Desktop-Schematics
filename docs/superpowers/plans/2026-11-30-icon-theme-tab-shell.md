# Icon Theme Tab Shell Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Split the existing «Значки» tab into «Расположение» and «Тема» subtabs using the application's standard tab styling, with no theme functionality yet.

**Architecture:** A nested `TabControl` inside the existing `TabItem` inherits the implicit `TabControl`/`TabItem` styles from `Themes/Common.xaml`, so the subtabs look like the main tabs. The original layout markup moves unchanged into the first subtab; the second subtab is a localized empty-state placeholder. Localization keys live in `Settings.cs` (`Loc.En`).

**Tech Stack:** WPF / C# 5 / .NET Framework 4.8, classic MSBuild, PowerShell ASCII verification harnesses.

**Spec:** `docs/superpowers/specs/2026-11-30-icon-theme-tab-shell-design.md`

## Global Constraints

- Ответы и интерфейс — только на русском; логи и имена файлов остаются на русском.
- C# 5, AnyCPU, `Prefer32Bit=false`, классический MSBuild (не SDK-стиль).
- `.ps1` — только ASCII; русские строки — через `U()`; без `Format-Table`.
- Харнесы: `tests\verify_*.ps1`; успех — `MSBUILD_EXIT=0`, `HARNESS_FAIL=0` для целевого харнеса.
- Не трогать `userdata\`, `app.settings.json`, `app.events.json`, `presets.settings.json`, не нажимать «Применить».
- Локализацию уже существующих надписей не переписывать; добавлять только новые ключи.
- GUI-проверка — только по сообщению `GUI разрешаю`; до деплоя пройденной не заявлять.

## Review Focus

- English mode: новые подписи «Расположение» и текст пустого состояния должны переводиться через `Loc.En`; проверка — `loc.keys`.
- Existing layout regression: все прежние элементы вкладки «Значки» должны остаться внутри подвкладки «Расположение»; проверка — `shell.layoutPreserved`.
- Empty-state restraint: подвкладка «Тема» не должна создавать файлы, настройки или вызывать `.lnk`; проверка — `shell.noThemeLogic`.
- Tab styling: подвкладки должны использовать неявный стиль `TabItem`, а не самодельные кнопки; проверка — `shell.usesTabControl`.
- Scope discipline: не изменять форматы данных и не добавлять наборы/шаблоны; проверка — `shell.noDataChanges`.

---

### Task 1: Оболочка вкладки «Значки» с подвкладками

**Files:**
- Modify: `Desktop Schematics\MainWindow.xaml:654–746`
- Modify: `Desktop Schematics\Settings.cs` (словарь `Loc.En`)
- Test: `tests\verify_icon_theme_tab.ps1`

**Interfaces:**
- Consumes: неявные стили `TabControl`/`TabItem` из `Themes\Common.xaml`; существующие `IconList`, `BtnIconNew`, `BtnIconLoad`, `IconDetails`, `IconPreviewImage`, `IconPreviewHint`.
- Produces: `TabControl x:Name="IconSubTabs"` с двумя `TabItem`; новые ключи `Loc.En`.

- [ ] **Step 1: Write the failing test**

Создать `tests\verify_icon_theme_tab.ps1`: dot-source `Verify-Lib.ps1`, `$fail = 0`, прочитать `MainWindow.xaml` и `Settings.cs` через `Src()`. Проверки (имена ASCII):
`shell.regionFound` — между `x:Name="IconSubTabs"` и закрывающим `</TabItem>` вкладки «Значки» есть разметка;
`shell.usesTabControl` — есть `<TabControl x:Name="IconSubTabs" SelectedIndex="0">` и два `TabItem Header="..."`;
`shell.subtabLabels` — есть `Header="Расположение"` и `Header="Тема"` (русские строки через `U()`);
`shell.layoutPreserved` — внутри FIRST TabItem есть `x:Name="IconList"`, `x:Name="BtnIconNew"`, `x:Name="BtnIconLoad"`, `x:Name="IconDetails"`, `x:Name="IconPreviewImage"`, `x:Name="IconPreviewHint"`;
`shell.noThemeLogic` — во второй TabItem нет `Click=`, `Shortcut`, `IconLayoutStore`, `ProfileStore`, `SchemeStore`, `WindowLayoutStore`, `.lnk`;
`shell.emptyState` — во второй TabItem есть приглушённый `TextBlock` с текстом пустого состояния через `U()` и `Foreground="{StaticResource FgDim}"`;
`loc.keys` — в `Settings.cs` есть ключи `"Расположение"` и текст пустого состояния с английскими переводами `Layout` / `Icon theme management will be available later.`;
`shell.noDataChanges` — харнес не меняет файлы данных (только чтение).
Завершить `Finalize`.

- [ ] **Step 2: Run test to verify it fails**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_icon_theme_tab.ps1'`
Expected: FAIL по всем проверкам раздела `shell.*` и `loc.keys`; `EXIT=1`.

- [ ] **Step 3: Implement the tab shell**

В `MainWindow.xaml` заменить содержимое `TabItem Header="Значки"` на `TabControl x:Name="IconSubTabs" SelectedIndex="0"` с двумя `TabItem`:
первый `Header="Расположение"` — перенести существующий `Grid Margin="10"` без изменений;
второй `Header="Тема"` — `Grid Margin="10"` с центрированным `TextBlock` пустого состояния (`FgDim`, `TextWrapping="Wrap"`, текст из `U()`-ключа).
В `Settings.cs` рядом с `"Значки"->"Icons"` и `"Тема"->"Theme"` добавить `"Расположение"->"Layout"` и `"Управление темами значков появится позже."->"Icon theme management will be available later."`. Никаких обработчиков, файлов, .lnk и вызовов хранилищ не добавлять.

- [ ] **Step 4: Run test to verify it passes**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_icon_theme_tab.ps1'`
Expected: все проверки PASS, `EXIT=0`.

- [ ] **Step 5: Verify build and suite**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'build\build_task12.ps1'`
Expected: `MSBUILD_EXIT=0`.
Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\run_verify_all.ps1'`
Expected: только известные внешние красные `userdata.hashesMatch` и пресетный; новых `*_FAIL` по нашей правке нет.

- [ ] **Step 6: Commit**

```bash
git add "Desktop Schematics/MainWindow.xaml" "Desktop Schematics/Settings.cs" tests/verify_icon_theme_tab.ps1
git commit -m "feat: split icons tab into layout and theme subtabs"
```

Если в `MainWindow.xaml`/`Settings.cs` есть чужие незакоммиченные правки, коммитить только наши hunks через `git diff` + `git apply --cached`.
