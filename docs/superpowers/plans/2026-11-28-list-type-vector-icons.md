# Векторные пиктограммы типов в списках — план реализации

> **For agentic workers:** REQUIRED SUB-SKILL: use `executing-plans` (project rule: inline, no subagents). Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Заменить текстовые метки `▣/▤/◆/◧` на четыре векторные пиктограммы во всех 12 местах интерфейса без изменения формата данных.

**Architecture:** Вводится типизированная обёртка `MarkedName` с `Kind` и чистым именем; `ToString()` возвращает имя без метки, поэтому старые строковые сравнения продолжают работать. геометрия и стиль иконки живут в `Themes/Common.xaml`, шаблоны списков получают иконку через `Path` и привязку к `Kind`.

**Tech Stack:** C# 5, WPF, .NET Framework 4.8, классический MSBuild, PowerShell-харнесы.

**Spec:** `docs/superpowers/specs/2026-11-28-list-type-vector-icons-design.md`

## Global Constraints

- C# 5 only; AnyCPU, `Prefer32Bit=false`; классический `MonitorPresets.csproj`.
- Ответы и UI — только на русском; логи/имена файлов остаются русскими.
- `userdata\`, `app.settings.json`, `app.events.json`, `presets.settings.json` не трогать напрямую.
- `.ps1` — ASCII, русские строки через `U()`, без `Format-Table`; tools-gate блокирует подстроку `format`.
- Харнесы: `tests\verify_*.ps1`; успех полного прогона: `HARNESS_FAIL=0`, `TOTAL=100`, `FILES=19`, `PRESETS_IDENTICAL=True`.
- Релиз: `0.0.17.4b`, `ASSEMBLY=0.0.17.4`, установщик `DS_0.0.17.4b_setup.exe`.
- Служебные файлы Графа, отслеживаемые git, НЕ удалять; удалять только untracked.

## Review Focus

- Имя профиля «Схема» и имя схемы «Схема» должны различаться иконками при одинаковом тексте → тест `icons.distinctKinds`.
- Отключённая настройка «Метки» скрывает иконки, но не ломает строки → тест `icons.marksToggle`.
- Старые харнесы, ожидающие символы `▣/▤/◆/◧`, должны быть обновлены → тест `icons.legacyHarnesses`.
- Сохранение имён в файлы не должно содержать метки → тест `icons.noMarksInData`.
- Все четыре геометрии и цвет темы доступны в обеих темах → тест `icons.themeResources`.

---

### Task 1 — Типизированная модель и ресурсы иконок

**Files:**
- Modify: `Desktop Schematics/Settings.cs:204-238`
- Create: `Desktop Schematics/MarkIconConverter.cs`
- Modify: `Desktop Schematics/Themes/Common.xaml`
- Test: `tests/verify_list_type_vector_icons.ps1`

**Interfaces:**
- Consumes: текущие `NameMarks.ProfileName/SchemeName/IconName/WindowName`, `AppUiSettings.Marks`.
- Produces: `enum NameKind { Profile, Scheme, Icon, Window }`, `sealed class MarkedName` with `Kind`, `Name`, `Text`, `ToString()`, `MarkIconConverter` (`NameKind` → `Geometry`), `PathGeometry` keys `ProfileMarkGeometry`, `SchemeMarkGeometry`, `IconMarkGeometry`, `WindowMarkGeometry`, style `ListMarkIcon`.

- [ ] **Step 1: RED-харнес.** Создать `tests/verify_list_type_vector_icons.ps1` с проверками `icons.nameKind`, `icons.markedName`, `icons.factoryReturnsType`, `icons.geometryKeys`, `icons.converter`, `icons.style`, `icons.themeToken`, `icons.noGlyphsInFactories`, `icons.plainToString`, `icons.marksToggle`. Запустить: ожидается FAIL.
- [ ] **Step 2: Реализовать модель.** В `Settings.cs` добавить `NameKind`, `MarkedName`; изменить четыре фабрики `NameMarks.*Name` так, чтобы они возвращали `MarkedName`, сохранив константы и `With`/`Strip` для совместимости.
- [ ] **Step 3: Реализовать ресурсы.** В `Themes/Common.xaml` добавить четыре `PathGeometry` и стиль `ListMarkIcon` с `Stroke="{DynamicResource ApplyIconGlyph}"`; в `MarkIconConverter.cs` — `IValueConverter` с сопоставлением `NameKind` → `Geometry`.
- [ ] **Step 4: GREEN.** Запустить харнес, ожидается `HARNESS_FAIL=0`.
- [ ] **Step 5: Коммит.** `git add` только своих файлов; `git commit -m "feat: typed name marks and vector mark resources"`.

### Task 2 — Списки, превью и модели описаний

**Files:**
- Modify: `Desktop Schematics/MainWindow.xaml` (`ProfilesList`, `SchemeList`, `IconList`, `WindowList`, `ProfilePreviewCaption`)
- Modify: `Desktop Schematics/MainWindow.Profiles.cs`, `MainWindow.Scheme.cs`, `MainWindow.xaml.cs`
- Modify: `Desktop Schematics/Scheme.cs`, `Profiles.cs`, `Events.cs`, `Hotkeys.cs`, `BindingProfiles.cs`, `App.xaml.cs`
- Modify: `tests/verify_settings_marks_label.ps1`, `verify_profile_marks.ps1`, `verify_marks_label.ps1`, `verify_scheme_picker.ps1`, `verify_windows_model.ps1`
- Test: `tests/verify_list_type_vector_icons.ps1`

**Interfaces:**
- Consumes: `MarkedName`, `NameKind`, `ListMarkIcon`, `MarkIconConverter` из Task 1.
- Produces: `DisplayName` typed as `MarkedName` in list item models; `DataTemplate` showing `Path` + `TextBlock Text="{Binding Name}"`.

- [ ] **Step 1: RED.** Добавить проверки `icons.profileListTemplate`, `icons.schemeListTemplate`, `icons.iconListTemplate`, `icons.windowListTemplate`, `icons.previewCaption`. Запустить → FAIL.
- [ ] **Step 2: Модели.** Изменить `DisplayName` в `Scheme`, `ProfileItem`, `IconItem`, `WindowItem` на `MarkedName`; в описаниях событий/горячих клавиш/профилей заменить конкатенацию на `MarkedName` (например `parts.Add(NameMarks.SchemeName(preset).ToString())`).
- [ ] **Step 3: Шаблоны.** В `MainWindow.xaml` заменить `TextBlock Text="{Binding DisplayName}"` на `StackPanel Orientation="Horizontal"` с `Path Style="{StaticResource ListMarkIcon}" Data="{Binding DisplayName.Kind, Converter={StaticResource MarkIcon}}"`, видимостью по `AppUiSettings.Marks`, и `TextBlock Text="{Binding DisplayName.Name}"`.
- [ ] **Step 4: Обновить старые харнесы** под новые ожидания (иконки вместо символов), сохранив проверки совместимости имён.
- [ ] **Step 5: GREEN.** Прогнать новый и затронутые харнесы, `HARNESS_FAIL=0`; собрать `build\build_task12.ps1`, `MSBUILD_EXIT=0`.
- [ ] **Step 6: Коммит.**

### Task 3 — Диалоги, настройка, статус и просмотр снимков

**Files:**
- Modify: `Desktop Schematics/EventDialog.xaml(.cs)`, `HotkeyDialog.xaml(.cs)`, `ProfileDialog.xaml(.cs)`, `RenameDialog.cs`
- Modify: `Desktop Schematics/MainWindow.xaml` (`SettingsMarks`, `StatusText`)
- Modify: `Desktop Schematics/MainWindow.xaml.cs` (`SetStatus`)
- Modify: `Desktop Schematics/ShotViewer.Compare.cs`, `ShotViewer.cs`
- Modify: `docs/superpowers/specs/2026-11-21-data-policy-and-release.md` (описание меток)
- Test: `tests/verify_list_type_vector_icons.ps1`

**Interfaces:**
- Consumes: `MarkedName`, иконки из Task 1.
- Produces: все 12 мест макета используют иконки; `SetStatus(string, NameKind?)` задаёт иконку статуса.

- [ ] **Step 1: RED.** Проверки `icons.dialogIcons`, `icons.settingsLabel`, `icons.statusIcon`, `icons.shotViewerIcons`. Запустить → FAIL.
- [ ] **Step 2: Диалоги.** Добавить `Path`/иконки рядом с полями имени и комбобоксами; сохранить значения `SelectedItem` как чистые строки через `MarkedName.ToString()`.
- [ ] **Step 3: Настройка и статус.** Заменить подпись «Метки ▣/▤/◆/◧» на «Метки» + четыре иконки; `StatusText` → `StackPanel` c `StatusMark` и `StatusLabel`, `SetStatus(string, NameKind?)`.
- [ ] **Step 4: Просмотр снимков.** Обновить `ShotViewer` списки на `MarkedName`.
- [ ] **Step 5: GREEN.** Новый харнес и затронутые харнесы зелёные, сборка `MSBUILD_EXIT=0`.
- [ ] **Step 6: Коммит.**

### Task 4 — Релиз 0.0.17.4b

**Files:**
- Modify: `build/version.txt`, `installer/DesktopSchematics.iss`, `README_DesktopSchematics.txt`, spec релиза, `tests/verify_app_version.ps1`, `tests/verify_installer.ps1`, `tests/verify_independent_types_compat.ps1`, `tests/run_verify_all.ps1`
- Modify: `docs/superpowers/ROADMAP.md` (отметить этап 100 завершённым)

**Interfaces:**
- Consumes: зелёные харнесы Tasks 1–3, `TOTAL=100`.
- Produces: версия `0.0.17.4b` / `ASSEMBLY=0.0.17.4`, установщик `DS_0.0.17.4b_setup.exe`.

- [ ] **Step 1:** Заменить `0.0.17.3` → `0.0.17.4` во всех перечисленных файлах; `set_version.ps1` → `PATCHED=3+1`.
- [ ] **Step 2:** Сборка `build\build_task12.ps1`, `MSBUILD_EXIT=0`.
- [ ] **Step 3:** Полный прогон `tests\run_verify_all.ps1`, ожидается `TOTAL=100`, `HARNESS_FAIL=0`.
- [ ] **Step 4:** Деплой `build\deploy_restart.ps1` → `hash match: True`.
- [ ] **Step 5:** Установщик `build\build_installer.ps1` → `SETUP_NAME=DS_0.0.17.4b_setup.exe`.
- [ ] **Step 6:** Граф через uv-tool, удалить только untracked служебные файлы, записать свежий `graph_source_hash.txt`.
- [ ] **Step 7:** Финальный полный прогон, коммит только своих файлов.

## Self-review notes

- Spec coverage: все четыре формы, 12 мест, цвета темы, совместимость данных и релиз покрыты задачами 1–4.
- Step scan: каждый шаг имеет проверяемый результат ( RED/GREEN, exit-код, hash, имя установщика ).
- Type consistency: `MarkedName`, `NameKind`, `MarkIconConverter`, `ListMarkIcon` используются одинаково во всех задачах.
- Review Focus: пять пунктов покрыты тестами Task 1 (`distinctKinds` входит в `icons.factoryReturnsType`, остальные — отдельными проверками).
- Execution method: inline (`executing-plans`), как зафиксировано в `AGENTS.md`; GUI-проверку не проводить без отдельного разрешения.
