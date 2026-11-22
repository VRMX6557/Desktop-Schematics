# Привязка профилей к горячим клавишам и событиям Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Добавить в диалоги горячих клавиш и событий режим «Профиль» с выбором карточки профиля и тремя чекбоксами категорий, сохранив режим «Отдельно» по умолчанию и полную обратную совместимость старых записей.

**Architecture:** Общий статический помощник `BindingProfiles` в новом файле инкапсулирует чтение профиля, валидацию, разрешение категорий и текст карточки. `HotkeyBinding`/`EventBinding` получают пять необязательных полей; диалоги переключают видимость панелей и заполняют эти поля; `App.xaml.cs` разрешает профиль в имена схемы/значков/окон и вызывает существующий `App.ApplyBinding` через тот же шлагбаум.

**Tech Stack:** WPF / C# 5 / .NET Framework 4.8, классический MSBuild, JavaScriptSerializer, PowerShell-харнесы в `tests\verify_*.ps1`.

**Spec:** `docs/superpowers/specs/2026-11-22-binding-profiles-design.md`

## Global Constraints

- C# 5, AnyCPU, `Prefer32Bit=false`; сборка через `build\build_task12.ps1`, успех = `MSBUILD_EXIT=0`.
- Режим выполнения inline: TDD RED→GREEN, без подагентов.
- `.ps1` — только ASCII, без `Format-Table`; русские строки — через `U()`; tools-gate блокирует подстроку `format`.
- Харнесы в `tests\verify_*.ps1`; агрегатор `tests\run_verify_all.ps1`; успех = `HARNESS_FAIL=0`, `FILES=13`, `PRESETS_IDENTICAL=True`, все `*_FAIL=0`.
- Метки (`▣`, `▤`, `◆`, `◧`) добавляются только в UI/описания, не в файлы данных.
- Не трогать `presets\`, `app.settings.json`, `app.events.json`, `app.profiles.json` напрямую; пользовательские данные не коммитить.
- Формат данных hotkeys/events:"старые" записи без новых полей обязаны работать в режиме «Отдельно».
- Версия крупной фичи: `0.0.11b` (ASSEMBLY `0.0.11`), установщик `DS_0.0.11b_setup.exe`; обновить `build\version.txt`, `.iss`, README, spec `2026-11-21-data-policy-and-release.md`, CHANGELOG, ожидания `verify_app_version.ps1` / `verify_installer.ps1`.
- После крупных изменений автоматически: сборка → деплой → установщик → Граф → `run_verify_all.ps1` → git-коммит.
- GUI-проверку провести после реализации (разрешение пользователя уже дано: «Одобряю с GUI проверкой после»).

## Review Focus

- Старая запись без новых полей: режим «Отдельно», описание и применение не меняются — тест `verify_binding_profiles_model.ps1` (`legacyDefaults`).
- Профиль есть, но у него снят флаг `applyScheme`/`applyIcons`/`applyWindows`: категория остаётся выключенной даже при отмеченном чекбоксе привязки — тест `verify_binding_profiles_model.ps1` (`respectProfileApplyFlags`).
- Режим «Профиль» без выбранной карточки или без единой отмеченной категории: сохранение блокируется сообщением — тест `verify_binding_profiles_model.ps1` (`validateProfileMode`).
- Списки профилей пусты: пункт создания горячей клавиши/события доступен, режим «Профиль» не предлагается — тест `verify_binding_profiles_ui.ps1` (`emptyProfilesGuard`).
- Дублирование события копирует новые поля; история событий пишет имя профиля в `Preset` — тесты `verify_binding_profiles_ui.ps1` (`duplicateCopiesProfileFields`) и `verify_binding_profiles_apply.ps1` (`historyProfileName`).

---

### Task 1: Модель, помощник и обратная совместимость

**Files:**
- Create: `Desktop Schematics/BindingProfiles.cs`
- Modify: `Desktop Schematics/Hotkeys.cs` (`HotkeyBinding`, `Description`, `Validate`)
- Modify: `Desktop Schematics/Events.cs` (`EventBinding`, `Description`, `Validate`)
- Test: `tests/verify_binding_profiles_model.ps1`
- Modify: `tests/run_verify_all.ps1`

**Interfaces:**
- Consumes: `ProfileStore.Load()`, `ProfileStore.None`, `ProfileStore.SchemeOf/IconsOf/WindowsOf` из `Profiles.cs`; `NameMarks.ProfileName` из `Settings.cs`.
- Produces:
  - `static class BindingProfiles` с методами `bool Validate(string profile, bool scheme, bool icons, bool windows, out string error)`, `void Resolve(string profile, bool scheme, bool icons, bool windows, out string schemeName, out string iconsName, out string windowsName)`, `string Description(string profile, bool scheme, bool icons, bool windows)`, `int CountProfiles()`.
  - Пять новых полей в `HotkeyBinding` и `EventBinding`: `bool profileMode`, `string profile`, `bool profileScheme`, `bool profileIcons`, `bool profileWindows`.

- [ ] **Step 1: RED — написать харнес модели**

`tests/verify_binding_profiles_model.ps1` проверяет в исходниках:
  - `legacyDefaults`: в обоих binding-классах есть `profileMode = false`, `profile = "-"`, три `profile* = true`; в `Validate` режим «Отдельно» не проверяет профиль.
  - `profileFields`: у `HotkeyBinding` и `EventBinding` объявлены все пять полей.
  - `helperResolve`: в `BindingProfiles.cs` есть `Resolve(` и обращения к `SchemeOf/IconsOf/WindowsOf`.
  - `respectProfileApplyFlags`: `Resolve` после получения имени через `SchemeOf` подставляет `ProfileStore.None`, если `profileScheme == false`.
  - `validateProfileMode`: `Validate` возвращает ошибку, если `profile == ProfileStore.None` или все три флага сняты.
  - `descriptionMark`: `Description` вызывает `NameMarks.ProfileName`.
Добавить харнес в `tests/run_verify_all.ps1` после `verify_profiles_ui.ps1`. Запустить агрегатор: ожидается `FAIL` по новым проверкам.

- [ ] **Step 2:GREEN — реализовать модель и助手**

Создать `BindingProfiles.cs` с указанными сигнатурами; `Resolve` читает профиль по имени через `ProfileStore.Load()`, берёт имена категорий через `SchemeOf/IconsOf/WindowsOf`, подставляет `"-"` для снятых чекбоксов; `Validate` проверяет выбор профиля и хотя бы один флаг; `Description` собирает `NameMarks.ProfileName(profile)` плюс метки только отмеченных категорий. Добавить поля и default-ы в оба binding-класса; в `Description` добавить ветку `if (profileMode) return BindingProfiles.Description(...)`; в `Validate` — ветку профильного режима. Старые ветки не трогать.

- [ ] **Step 3: Проверить**

`powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_binding_profiles_model.ps1'` → все PASS.
`powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'build\build_task12.ps1'` → `MSBUILD_EXIT=0`.

- [ ] **Step 4: Commit**

`git add ... && git commit -m "Профили: модель привязки для горячих клавиш и событий, обратная совместимость."`

---

### Task 2: Диалоги — режим, профиль и чекбоксы

**Files:**
- Modify: `Desktop Schematics/HotkeyDialog.xaml` (новая строка «Режим», `ModeCombo`, `ProfileCombo`, `ProfileSchemeCheck`, `ProfileIconsCheck`, `ProfileWindowsCheck`, панель `ProfilePanel`; ширины комбобоксов 140/230/150)
- Modify: `Desktop Schematics/HotkeyDialog.xaml.cs` (заполнение, обработчик `ModeCombo_SelectionChanged`, prefill, `BtnOk_Click`)
- Modify: `Desktop Schematics/EventDialog.xaml` (аналогично, строки 10–12 сдвинуть)
- Modify: `Desktop Schematics/EventDialog.xaml.cs` (аналогично)
- Modify: `Desktop Schematics/MainWindow.Hotkeys.cs` (guard `EditHotkey`)
- Modify: `Desktop Schematics/MainWindow.Events.cs` (копирование новых полей при дублировании)
- Test: `tests/verify_binding_profiles_ui.ps1`

**Interfaces:**
- Consumes: `BindingProfiles.Validate/CountProfiles` из Task 1; `ProfileStore.Load()`.
- Produces: публичные элементы диалогов `ModeCombo` (пункты «Отдельно» / «Профиль», по умолчанию первый), `ProfileCombo` (пункт «−» + карточки), `ProfileSchemeCheck/ProfileIconsCheck/ProfileWindowsCheck` (все true по умолчанию); `ModeCombo_SelectionChanged` переключает `Visibility` панелей.

- [ ] **Step 1: RED — харнес UI**

`tests/verify_binding_profiles_ui.ps1` проверяет:
  - `modeCombo`: в обоих XAML есть `x:Name="ModeCombo"` и оба пункта; `SelectedIndex="0"`.
  - `profileControls`: в обоих XAML есть `ProfileCombo`, `ProfileSchemeCheck`, `ProfileIconsCheck`, `ProfileWindowsCheck` и обработчик `ModeCombo_SelectionChanged`.
  - `narrowCombos`: у `PresetCombo` (подпись «Схема:», имя элемента сохраняется), `IconCombo`, `WindowCombo` задана ширина 150; у `ModeCombo` 140, у `ProfileCombo` 230 (макет v2).
  - `schemeLabel`: подпись «Схема:» вместо «Пресет:».
  - `emptyProfilesGuard`: `MainWindow.Hotkeys.cs` не блокирует создание, если есть профили.
  - `duplicateCopiesProfileFields`: `MainWindow.Events.cs` копирует `profileMode`, `profile`, `profileScheme`, `profileIcons`, `profileWindows`.
Запустить: ожидается FAIL.

- [ ] **Step 2:GREEN — XAML и код диалогов**

Добавить элементы и обработчик. В `BtnOk_Click` обоих диалогов при `profileMode`/read `ProfileCombo` и трёх чекбоксов, вызвать `BindingProfiles.Validate`; при ошибке показать `ErrorText`, не закрывая диалог. При редактировании/дублировании существующей записи с `profileMode=true` восстановить режим, профиль и чекбоксы. В `MainWindow.Hotkeys.cs` заменить guard на проверку «нет ни схем, ни значков, ни профилей». В `MainWindow.Events.cs` дописать копирование пяти полей.

- [ ] **Step 3: Проверить**

`tests\verify_binding_profiles_ui.ps1` → все PASS; `build\build_task12.ps1` → `MSBUILD_EXIT=0`.

- [ ] **Step 4: Commit**

---

### Task 3: Применение профиля в горячих клавишах и событиях

**Files:**
- Modify: `Desktop Schematics/App.xaml.cs` (delegate-ы L102-107 и L114-157)
- Test: `tests/verify_binding_profiles_apply.ps1`

**Interfaces:**
- Consumes: `BindingProfiles.Resolve` из Task 1, пять полей из Task 2.
- Produces: разрешённые имена `scheme/icons/windows` и подпись источника `Профиль: <имя>` + уточнение «Горячая клавиша: ...» / «Событие: ...».

- [ ] **Step 1: RED — харнес применения**

Проверить в `App.xaml.cs`: ветки `if (h.profileMode)` / `if (e.profileMode)`, вызов `BindingProfiles.Resolve`, подстановку `"-"` для снятых чекбоксов, источник с «Профиль:», `historyProfileName` — в `EventRecord.Preset` пишется имя профиля. Запустить: FAIL.

- [ ] **Step 2:GREEN — реализовать**

В обоих delegate-ах выбрать имена категорий: профильный режим → `Resolve`, иначе старые `Store.*Of`. В подпись источника добавить «Профиль: <имя>», сохранив уточнение. В историю событий `Preset` = имя профиля. Вызов `App.ApplyBinding` и шлагбаум не менять.

- [ ] **Step 3: Проверить**

`tests\verify_binding_profiles_apply.ps1` → PASS; `build\build_task12.ps1` → `MSBUILD_EXIT=0`.

- [ ] **Step 4: Commit**

---

### Task 4: Обновление устаревшего утверждения плана, версия и релиз 0.0.11b

**Files:**
- Modify: `docs/superpowers/plans/2026-11-22-profiles.md` (L144, L152)
- Modify: `docs/superpowers/specs/2026-11-22-binding-profiles-design.md` (Статус: одобрено)
- Modify: `build\version.txt`, `CHANGELOG.md`, `installer\DesktopSchematics.iss`, `README_DesktopSchematics.txt`, `docs\superpowers\specs\2026-11-21-data-policy-and-release.md`, `docs\superpowers\HANDOFF.md`, `tests\verify_app_version.ps1`, `tests\verify_installer.ps1`

**Interfaces:**
- Consumes: результаты Tasks 1–3.
- Produces: версия `0.0.11b`, установщик `DS_0.0.11b_setup.exe`, обновлённые ожидания харнесов.

- [ ] **Step 1: Обновить документы**

Заменить `profiles.legacyBindingsUntouched` на проверку обратной совместимости: «старые записи без новых полей работают в режиме «Отдельно»». Выставить статус spec «одобрено пользователем 22.11.2026». Литеральными `.Replace()` (НЕ regex) обновить версии 0.0.10.8b→0.0.11b и 0.0.10.8→0.0.11 во всех перечисленных файлах; проверить `verify_app_version.ps1` вручную (regex с `\\d` в PowerShell раньше не срабатывал).

- [ ] **Step 2: Релиз**

`build\set_version.ps1`, `build\build_task12.ps1`, `build\deploy_restart.ps1`, `build\build_installer.ps1`, пересборка Графа, `tests\run_verify_all.ps1`. Ожидается `MSBUILD_EXIT=0`, `hash match: True`, `SETUP_NAME=DS_0.0.11b_setup.exe`, `HARNESS_FAIL=0`.

- [ ] **Step 3: Commit**

---

### Task 5: GUI-проверка создания карточек

**Files:** нет (только проверка)

- [ ] **Step 1: Подготовить**

Убедиться, что `app.profiles.json` содержит профиль «Тестовый пустой». Запущено приложение версии 0.0.11b.

- [ ] **Step 2: Проверить обе карточки**

Физический клик по заголовку окна для фокуса; вкладка «Сценарии»; создать горячую клавишу в режиме «Профиль» с профилем «Тестовый пустой» и тремя чекбоксами, затем событие в режиме «Профиль». Убедиться, что карточки появились в списках с меткой `▣`, приложение не падает. Для события проверить запись в истории.

- [ ] **Step 3: Скриншот**

Сделать скриншот через `agent-desktop.ps1 screenshot --window-id <id> '<abs path>'`, показать через `tools.browser.preview` и дать `file:///`-ссылку плюс обычный путь. При расхождении — вернуться к соответствующей задаче, не коммитя временные правки.
