# Разные цвета ползунков яркости/затемнения Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans (inline) to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Сделать ползунок яркости янтарным, а затемнения фиолетовым во вкладке «Схема», не изменив другие ползунки приложения.

**Architecture:** Общий шаблон `Slider` параметризуется через `FrameworkElement.Tag`: по умолчанию `Tag={DynamicResource Accent}`, два именованных стиля переопределяют его на `DisplaySunBorder` и `DisplayMoonBorder`. `BuildDisplayControl` получает ключ стиля и применяет его только к двум ползункам схемы.

**Tech Stack:** WPF, C# 5, .NET Framework 4.8, классический MSBuild, PowerShell-харнесы.

**Spec:** `docs/superpowers/specs/2026-11-29-scheme-slider-colors-design.md`; макет `docs/prototypes/scheme-slider-colors-mockup.png` (утверждён).

## Global Constraints

- C# 5, AnyCPU, `Prefer32Bit=false`, классический MSBuild; не использовать синтаксис C# 6+.
- Ответы и интерфейс — только на русском; `.ps1` — только ASCII, русские строки — через `U()`.
- Не трогать `userdata\`, `app.settings.json`, `app.events.json`, `presets.settings.json`; не нажимать «Применить», не перестраивать мониторы.
- Харнесы — `tests\verify_*.ps1`, агрегатор `tests\run_verify_all.ps1`; успех = `HARNESS_FAIL=0`.
- Версия минимум из трёх чисел через точку; мелкая правка увеличивает четвёртый компонент: `0.0.17.27b` → `0.0.17.28b`, `ASSEMBLY=0.0.17.28`, BUILD_DATE=29.11.2026.
- Имя установщика `DS_0.0.17.28b_setup.exe`; `build_installer.ps1` запускать только после deploy.
- GUI разрешён ровно командой `GUI`: агент сам, без субагентов, с навыком `impeccable` в Operate; только скриншоты/код.
- Референсный коммит начала: `107d265` (HEAD на момент написания плана).

## Review Focus

- `ShotViewer.opacitySlider` не должен изменить цвет: проверка `shotviewer.untouched` в Task 2.
- Неактивный ползунок должен оставаться приглушённым, с сохранённой геометрией: `editor.disabledStyle` в Task 2.
- Тёмная и светлая темы должны давать разные, но согласованные с ☀/☾ пары цветов: `theme.brushes` в Task 1.
- Подсветка при наведении должна совпадать с цветом заливки, а не возвращаться к синему: `style.hoverFromTag` в Task 1.
- Оба ползунка должны получить разные стили — перепутанные ключи ловят `call.brightKey`/`call.dimKey` в Task 2.

---

### Task 1: Параметризованный шаблон и два именованных стиля

**Files:**
- Modify: `Desktop Schematics/Themes/Common.xaml` (глобальный стиль `Slider`, строки 116–169)
- Create: `tests/verify_scheme_slider_colors.ps1`

**Interfaces:**
- Consumes: кисти тем `DisplaySunBorder`, `DisplayMoonBorder`, `Accent`; глобальный стиль `{x:Type Slider}`.
- Produces: `Slider.Tag` по умолчанию `{DynamicResource Accent}`; ключи стилей `SchemeBrightnessSlider` (`Tag={DynamicResource DisplaySunBorder}`) и `SchemeDimmingSlider` (`Tag={DynamicResource DisplayMoonBorder}`), оба `BasedOn={StaticResource {x:Type Slider}}`.

- [ ] **Step 1: Write the failing test**

В `tests/verify_scheme_slider_colors.ps1` добавить проверки (ASCII, Verify-Lib, функции чтения файла и подстрок): `style.tagDefault`, `style.fillFromTag`, `style.hoverFromTag`, `style.brightness`, `style.dimming`, `style.globalAccentKept`, `theme.brushes`. Ожидать: глобальный стиль содержит `Setter Property="Tag" Value="{DynamicResource Accent}"`, заливка DecreaseRepeatButton — `{TemplateBinding Tag}`, hover Thumb — `{Binding Tag, RelativeSource={RelativeSource AncestorType={x:Type Slider}}}`, именованные стили с нужными `Tag`, темы сохраняют значения кистей. На этом шаге харнес отсутствует/красен.

- [ ] **Step 2: Run test to verify it fails**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_scheme_slider_colors.ps1'`
Expected: `HARNESS_FAIL` ≥ 5, красны только `style.*` и `theme.*` по отсутствующим конструкциям.

- [ ] **Step 3: Implement the XAML changes**

В `Themes/Common.xaml`: добавить в глобальный стиль `Setter Property="Tag" Value="{DynamicResource Accent}"`; заменить в DecreaseRepeatButton `Background="{DynamicResource Accent}"` на `Background="{TemplateBinding Tag}"`; в триггере `IsMouseOver` заменить `Value="{DynamicResource Accent}"` на `Value="{Binding Tag, RelativeSource={RelativeSource AncestorType={x:Type Slider}}}"`. После глобального стиля добавить два `Style x:Key` с `BasedOn` и нужными `Tag`.

- [ ] **Step 4: Run test to verify it passes**

Run: тот же харнес. Expected: `HARNESS_FAIL=0`, все проверки `PASS`.

- [ ] **Step 5: Build and commit**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'build\build_task12.ps1'` → `MSBUILD_EXIT=0`. Коммит: `feat: parameterize slider color and add scheme slider styles`.

---

### Task 2: Подключение стилей к ползункам схемы

**Files:**
- Modify: `Desktop Schematics/MainWindow.Scheme.cs` (`BuildDisplayControl`, строки 54–99; вызовы 898–915)
- Modify: `tests/verify_scheme_slider_colors.ps1`
- Modify: `tests/run_verify_all.ps1` (список харнесов)

**Interfaces:**
- Consumes: ключи `SchemeBrightnessSlider`, `SchemeDimmingSlider` из Task 1.
- Produces: `StackPanel BuildDisplayControl(string title, string hint, bool enabled, int value, Action<int> onValue, string sliderStyleKey)`; в `new Slider` выставляется `Style = (Style)FindResource(sliderStyleKey)`.

- [ ] **Step 1: Write the failing test**

Добавить проверки `call.signature`, `call.styleSet`, `call.brightKey`, `call.dimKey`, `shotviewer.untouched`, `editor.disabledStyle`, `harness.registered`. RED-ожидание: `HARNESS_FAIL=6` ровно по этим проверкам (старые из Task 1 зелёные).

- [ ] **Step 2: Run test to verify it fails**

Run: тот же харнес. Expected: `HARNESS_FAIL=6`.

- [ ] **Step 3: Implement the wiring**

Добавить шестой параметр `string sliderStyleKey` в `BuildDisplayControl`; в инициализатор `new Slider` добавить `Style = (Style)FindResource(sliderStyleKey)`; в вызове яркости передать `"SchemeBrightnessSlider"`, в вызове затемнения — `"SchemeDimmingSlider"`. Больше ничего не трогать.

- [ ] **Step 4: Run test to verify it passes**

Run: харнес → `HARNESS_FAIL=0`; затем `tests\run_verify_all.ps1` → только ожидаемые внешние userdata red'ы, `FILES=19`, `TOTAL=106`.

- [ ] **Step 5: Build and commit**

Run: `build/build_task12.ps1` → `MSBUILD_EXIT=0`. Коммит: `feat: color brightness amber and dimming purple in scheme editor`.

---

### Task 3: Релиз 0.0.17.28b и GUI

**Files:**
- Modify: `build/version.txt`, `Desktop Schematics/AssemblyInfo.cs`, `installer/DesktopSchematics.iss`, `README_DesktopSchematics.txt`, `docs/superpowers/ROADMAP.md`, `docs/superpowers/specs/2026-11-21-data-policy-and-release.md`, `tests/verify_app_version.ps1`, `tests/verify_installer.ps1`, `tests/verify_independent_types_compat.ps1`, `docs/superpowers/specs/2026-11-29-scheme-slider-colors-design.md`
- Modify: `graphify-out/*` (пересборка графа)

**Interfaces:**
- Consumes: зелёные харнесы Task 1–2.
- Produces: установщик `DS_0.0.17.28b_setup.exe`, запущенное приложение «Desktop Schematics v0.0.17.28b», свежий штамп графа.

- [ ] **Step 1: Update version**

`build/version.txt` → `VERSION=0.0.17.28`, `SUFFIX=b`, `DATE=29.11.2026`; `build/set_version.ps1` → `PATCHED=3+1`; заменить `0.0.17.27` на `0.0.17.28` в перечисленных файлах; в дизайн-специфике добавить раздел «Итог реализации».

- [ ] **Step 2: Build, deploy, installer, graph**

`build/build_task12.ps1` → `MSBUILD_EXIT=0`; `build/deploy_restart.ps1` → `hash match: True`; только затем `build/build_installer.ps1` → `SETUP_EXIT=0`, `DS_0.0.17.28b_setup.exe`; stale `DS_0.0.17.27b_setup.exe` удалить через `[System.IO.File]::Delete`; граф через uv-tool python → `GRAPH_EXIT=0`, записать чистый хэш, служебные файлы удалить; `tests/verify_graph_extractor.ps1` → `HARNESS_FAIL=0`.

- [ ] **Step 3: Final suite and commit**

`tests/run_verify_all.ps1` → только ожидаемые внешние userdata red'ы, `FILES=19`, `TOTAL=106`, `SETUP_NAME=DS_0.0.17.28b_setup.exe`; `git status --porcelain --untracked-files=no` чист после коммита `release: 0.0.17.28b and slider colors`.

- [ ] **Step 4: GUI (permission `GUI`)**

Загрузить `impeccable`, Operate, без субагентов. Снять скриншот вкладки «Схема» в работающем приложении, проверить по макету: яркость янтарная, затемнение фиолетовое, активные цвета ☀/☾ не изменились, неактивный ползунок приглушён, `ShotViewer` не проверяется визуально, «Применить» не нажимать. При findings P0/P1 — один fix-pass со следующим компонентом версии.
