# Профили: отдельная кнопка «Создать» Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans (inline, без подагентов) для пошагового выполнения. Шаги помечаются через `- [ ]`.

**Goal:** Вкладка «Профили»: кнопка «Создать» остаётся сразу под последней карточкой профиля, но перестаёт быть элементом списка/карточкой.

**Architecture:** Удалить псевдоэлемент `ProfileItem { IsNew = true }` и `DataTrigger` из `ListBox.ItemTemplate`; разместить отдельную компактную кнопку в левой колонке под списком, выровненную по левому краю текста карточек. Обработчик `BtnProfileNew_Click` → `EditProfile(null)` сохраняется. Стили — через DynamicResource активной темы.

**Tech Stack:** WPF / C# 5 / .NET Framework 4.8, классический MSBuild, PowerShell-харнесы.

**Spec:** `docs/superpowers/specs/2026-11-23-profiles-create-button-design.md`

## Global Constraints

- C# 5, AnyCPU, `Prefer32Bit=false`, классический MSBuild (не SDK-стиль); не использовать синтаксис C# 6+.
- `.ps1` только ASCII, без `Format-Table`; русские строки都是通过 `U()`; `format` и `Remove-Item -Recurse` блокируются tools-gate, удаление — через .NET Delete.
- Не трогать `presets\`, `app.*.json`, `windows\`, `events\`, `hotkeys\`; не нажимать «Применить» и не перестраивать мониторы во время проверок.
- Версия релиза `0.0.12.8b`, `ASSEMBLY=0.0.12.8` — ровно четыре числовых компонента (пять дают CS0647).
- TDD RED→GREEN; полный прогон `tests\run_verify_all.ps1` перед коммитом.
- Граф и `graphify-out\graph_source_hash.txt` пересобирать после ЛЮБЫХ правок `.md/.txt/.cs`, иначе `graph.fresh` красный.
- Язык ответов и интерфейса — русский.

## Review Focus

- Пустой список профилей: кнопка «Создать» остаётся доступной и не зависит от `SelectedItem` — проверка `profiles.handler` и GUI «после» с пустым списком не требуется, но обработчик не должен читать `SelectedProfile`.
- Клик по кнопке не должен выделять/profile-элемент списка: кнопка вне `ListBox` — проверка `profiles.outsideList`.
- Выравнивание: левый край кнопки совпадает с текстом карточек, отступ 7 px, зазор 4 px — проверка `profiles.margin` + GUI «после».
- Тема: цвета кнопки через DynamicResource, без жёстких hex — проверка `profiles.dynamicResources`.
- Старый сценарий `IsNew` полностью удалён, чтобы в списке не появлялась пустая строка — проверки `profiles.noIsNewXaml`, `profiles.noIsNewCode`.

---

### Task 1: Харнесы (RED)

**Files:**
- Create: `tests/verify_profiles_create_button.ps1`
- Modify: `docs/superpowers/specs/2026-11-23-profiles-create-button-design.md` (если нужно уточнение), `docs/superpowers/plans/2026-11-23-profiles-create-button.md`

**Interfaces:**
- Consumes: существующие `Src`, `Check`, `Finalize`, `Slice`, `U` из `tests/Verify-Lib.ps1`; разметка `Desktop Schematics/MainWindow.xaml` L174-222; `RefreshProfiles()` в `Desktop Schematics/MainWindow.Profiles.cs` L36-45.
- Produces: `EXIT=1` с ожидаемыми FAIL до реализации; проверки `profiles.*`.

- [x] **Step 1: Создать харнес**

Создать `tests/verify_profiles_create_button.ps1` (ASCII, русский через `U()`), который:
- читает `Src 'MainWindow.xaml'` и `Src 'MainWindow.Profiles.cs'`;
- `itemTemplate = Slice $xaml '<ListBox.ItemTemplate>' '</ListBox.ItemTemplate>'`;
- `between = Slice $xaml '</ListBox>' '<StackPanel Grid.Row="1"'`;
- проверяет `profiles.noIsNewXaml`: `$xaml -notmatch 'IsNew'`;
- `profiles.noIsNewCode`: `$code -notmatch 'IsNew = true'`;
- `profiles.noIsNewTrigger`: `$xaml -notmatch 'DataTrigger'` (в пределах Profiles-вкладки);
- `profiles.cardKept`: `$itemTemplate.Contains('ProfileCard')` и `.Contains('DisplayName')`;
- `profiles.noButtonInTemplate`: `$itemTemplate -notmatch '<Button'`;
- `profiles.outsideList`: `$between.Contains('BtnProfileNew')` и `$between.Contains('Click="BtnProfileNew_Click"')`;
- `profiles.margin`: `$between` содержит `Margin="7,4,0,0"`, `Padding="3,12"`, `FontSize="11"`;
- `profiles.dynamicResources`: `$between` содержит `DynamicResource` (не `StaticResource`) для фона/границы/текста;
- `profiles.handler`: `$code.Contains('BtnProfileNew_Click')` и `$code.Contains('EditProfile(null)')`.

- [x] **Step 2: RED-прогон**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_profiles_create_button.ps1'; 'EXIT=' + $LASTEXITCODE`  
Expected: `EXIT=1`, FAIL все проверки pro кнопку, PASS только `profiles.cardKept`/`profiles.handler` (они уже верны).

- [x] **Step 3: Коммит**

`git add tests/verify_profiles_create_button.ps1 docs/superpowers/specs/... docs/superpowers/plans/... && git commit -m "Test: profiles create button harness (RED)."`  
Включить spec и план (созданы, но ещё не в git).

---

### Task 2: Реализация отдельной кнопки

**Files:**
- Modify: `Desktop Schematics/MainWindow.xaml:181-223`
- Modify: `Desktop Schematics/MainWindow.Profiles.cs:36-45`
- Test: `tests/verify_profiles_create_button.ps1`

**Interfaces:**
- Consumes: проверки `profiles.*` из Task 1; `BtnProfileNew_Click` (L196) и `EditProfile(null)` без изменений.
- Produces: GREEN-харнес, собираемый exe, неизменный обработчик.

- [x] **Step 1: PLAIN RED (подтверждение)**

Run: тот же харнес. Expected: `EXIT=1`, те же FAIL.

- [x] **Step 2: Править XAML**

В `MainWindow.xaml` внутри левой колонки `Grid.Column="0"` (L181-223):
- обернуть `ListBox x:Name="ProfilesList"` и новую кнопку в `<StackPanel Orientation="Vertical">` в `Grid.Row="0"`;
- у `ListBox` добавить `VerticalAlignment="Top"` и `MaxHeight="430"`;
- в `ListBox.ItemTemplate` удалить `Button x:Name="BtnProfileNew"`, `DataTemplate.Triggers` и `DataTrigger`, оставив только `StackPanel x:Name="ProfileCard"` с `DisplayName`/`Info`;
- сразу после `</ListBox>` (внутри StackPanel) добавить отдельную кнопку:

```xml
<Button x:Name="BtnProfileNew" Content="Создать"
        Click="BtnProfileNew_Click"
        HorizontalAlignment="Left" Margin="7,4,0,0"
        Padding="3,12" FontSize="11"
        Background="{DynamicResource BtnBg}" Foreground="{DynamicResource Fg}"
        BorderBrush="{DynamicResource BorderCol}"/>
```

- панель «Применить» (`Grid.Row="1"`) оставить без изменений.

- [x] **Step 3: Править код**

В `MainWindow.Profiles.cs` `RefreshProfiles()` удалить строку `items.Add(new ProfileItem { IsNew = true });`. Свойство `SelectedProfile` оставить как есть (проверка `it.IsNew` безвредна, но харнес требует отсутствия `IsNew` только в XAML; при желании убрать `|| it.IsNew` из L32 — это в рамках задачи).

- [x] **Step 4: GREEN-прогон**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_profiles_create_button.ps1'; 'EXIT=' + $LASTEXITCODE`  
Expected: 10 PASS, `EXIT=0`.

- [x] **Step 5: Сборка**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'build\build_task12.ps1'`  
Expected: `MSBUILD_EXIT=0`, только штатные предупреждения.

- [x] **Step 6: Коммит**

`git add 'Desktop Schematics/MainWindow.xaml' 'Desktop Schematics/MainWindow.Profiles.cs' && git commit -m "UI: separate Create button under last profile card."`

---

### Task 3: Релиз 0.0.12.8b

**Files:**
- Modify: `build/version.txt`, `CHANGELOG.md`, `README_DesktopSchematics.txt`, `installer/DesktopSchematics.iss`, `tests/verify_app_version.ps1`, `tests/verify_installer.ps1`, `docs/superpowers/HANDOFF.md`, `docs/superpowers/specs/2026-11-21-data-policy-and-release.md`
- Produces: `DS_0.0.12.8b_setup.exe`, обновлённый Граф, чистый полный прогон, GUI-проверка.

**Interfaces:**
- Consumes: GREEN + собранный exe из Task 2; BASE `89c63cc`.
- Produces: закоммиченный релиз.

- [x] **Step 1: Версия**

Заменить `0.0.12.7` → `0.0.12.8` в перечисленных файлах (не трогать исторические планы/спеки). Обновить текст CHANGELOG под новую фичу. В HANDOFF поставить `PENDING_SETUP_SHA256` / `PENDING_EXE_SHA256`. Run `build\set_version.ps1`; Expected `VERSION=0.0.12.8b`, `ASSEMBLY=0.0.12.8`.

- [x] **Step 2: Сборка, деплой, установщик**

Закрыть процесс Desktop Schematics перед сборкой. `build\build_task12.ps1` → `MSBUILD_EXIT=0`; `build\deploy_restart.ps1` → `hash match: True`; `build\build_installer.ps1` → `DS_0.0.12.8b_setup.exe`. Подставить хеши в HANDOFF.

- [x] **Step 3: Граф и полный прогон**

Пересобрать Граф через uv-tool python; служебные файлы удалить из `graphify-out\` через .NET Delete; записать чистый 64-hex в `graphify-out\graph_source_hash.txt`. Run `tests\run_verify_all.ps1`. Expected: `HARNESS_FAIL=0`, `FILES=13`, `PRESETS_IDENTICAL=True`, `SETUP_NAME=DS_0.0.12.8b_setup.exe`, `CSHARP_TESTS_FAIL=0`, `BACKUP_V2_FAIL=0`, `graph.fresh` PASS, `artifact.hashMatch` PASS.

- [x] **Step 4: GUI-проверка**

Разрешение пользователя есть. Открыть вкладку «Профили» (OCU `perform_secondary_action` Select), проверить: 3 карточки без пустой строки; компактная кнопка «Создать» сразу под последней карточкой, левый край совпадает с текстом карточек, нет имени/подписи/фона выделения; «Применить» не нажимать. Закрыть/оставить приложение в исходном состоянии.

- [x] **Step 5: task-done и коммит**

`task-done` Task 3 с BASE `89c63cc`. Затем `git commit -m "UI: separate Create button in Profiles tab release 0.0.12.8b."` — включить скриншот макета, не включать пользовательские данные.

---

### Task 4: Ширина колонки 330 и высота кнопки «Создать» (дополнение пользователя)

**Новое требование:** «Ширина колонки "Профили" должна быть той же, что и у колонки "Значки", кнопка "Создать" - высота как у кнопки "Применить"».

- [x] **Step 1: Макет и утверждение**

Однопанельный макет `.superpowers/brainstorm/profiles-width-create-height-mockup.html` → `docs/superpowers/screenshots/profiles-width-create-height-mockup.png`. Пользователь одобрил («Да»).

- [x] **Step 2: Харнесы (RED→GREEN)**

Обновлены `tests/verify_profiles_create_button.ps1` (`profiles.margin`: нет `Padding=`/`FontSize=`) и `tests/verify_profiles_ui.ps1` (`profiles.newButtonStyle`, новый `profiles.sameHeight`, новый `profiles.columnWidth`). RED зафиксирован, после правки XAML — GREEN.

- [x] **Step 3: XAML**

`ColumnDefinition Width="300"` → `Width="330"`; у `BtnProfileNew` удалены `Padding="3,12"` и `FontSize="11"` — кнопка наследует общий стиль `Button` из `Themes/Common.xaml` (`Padding="10,5"`), как и «Применить». Остальное (рамка до «Применить», список прежней высоты, одна панель «Применить») сохранить.

- [x] **Step 4: Релиз**

Повторить `/t:Rebuild`, deploy, installer, Граф/хеш, полный прогон, GUI (отдельное разрешение), записать новые хеши в HANDOFF/леджер, коммит.

---

### Task 5: Профили как Значки (прямые углы, плотные отступы)

- [x] **Step 1: Макет**

Пользователь указал «Наоборот, сделай "Профили" как "Значки"» и одобрил («Да»).
Макет `docs/superpowers/screenshots/icons-round-profiles-indent-mockup.png` — после:
у «Профилей» прямые углы и содержимое вплотную к рамке, как у «Значек».

- [x] **Step 2: RED→GREEN**

`tests/verify_profiles_ui.ps1`, проверка `profiles.fieldFrame`: ожидает отсутствие
`CornerRadius=` и `Margin="2"` при сохранении `BorderBrush="{DynamicResource BorderCol}"`,
`Background="Transparent"`, `BorderThickness="0"`. RED зафиксирован, после правки XAML — GREEN.

- [x] **Step 3: XAML**

У внешнего `Border` удалены `CornerRadius="3"` и `Margin="2"`; у `ListBox ProfilesList`
удалён `Margin="2"`. Остальное без изменений.

- [x] **Step 4: Релиз** — `/t:Rebuild`, deploy, installer, Граф, полный прогон, GUI, хеши, коммит.
