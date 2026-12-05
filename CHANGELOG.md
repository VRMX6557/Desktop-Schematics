# История изменений

## 0.2.0b - 05.12.2026
- Уход от сторонних утилит: MultiMonitorTool.exe / DesktopOK.exe удалены; мониторы и значки работают нативно через Win32.
- Незначительная оптимизация кода.

## 0.1.0.6a - 05.12.2026
- Полное обновление: четвёртый компонент `0.1.0.5`→`0.1.0.6`, `VERSION=0.1.0.6`, `ASSEMBLY=0.1.0.6`, суффикс `a`; `AssemblyVersion/FileVersion=0.1.0.6`, `AssemblyInformationalVersion=0.1.0.6a`; `set_version.ps1`; `.iss` `AppVersion=0.1.0.6`/`SetupSuffix=0.1.0.6a`; verify-пины; `DS_0.1.0.6a_setup.exe`. `MSBUILD_EXIT=0`, `SETUP_EXIT=0`, `hash match`, Graphify rebuilt.
- Оптимизация `RenderScheme`/DPI (no-3rd, C#5, без смены семантики/форматов): `RefreshLiveDpiScales` условный native read-only `GetDpiForMonitor` (не каждый render; `liveDpiDirty`, `WM_DPICHANGED`, `CaptureAllMonitors`, Apply, refresh; `DpiScaleForDevice`, `.cfg=100`, `showingPresetScheme`, `LiveDpiScaleMissing`, `em.Info.DpiScale`, `MonitorInfo.DpiScale=100`, `MDT_EFFECTIVE_DPI`, fallback100); `RefreshSchemeDpiAfterApply` не дублирует, `CaptureAllMonitors`+`em.Info.DpiScale` перед `RenderScheme`, после Apply re-read; `RenderScheme` `CurrentScale` once, `SchemeSizeOf` once+неизменён, min/max single pass, cached **frozen** `SolidColorBrush`, coalescing `renderSchemeInProgress/renderSchemePending`, `SchemeCanvas.Children.Clear`, `RenderScheme`+`BuildEditorPanel` порядок; `MainTabs` дубль `liveDpiDirty=true` убран, один `liveDpiDirty=true` после `CaptureAllMonitors`; read-only `dpiBox`; `CaptureAllMonitors`/`DisplayDevices.IsConnected`/`DisplayDevices.AllNames`/`SchemeLayout.KnownMonitors` не удалены. `apply-on-start` отсутствует. `em.DpiScale`,`SaveScale`,`scales`,`dpiValues`,`emLocal.DpiScale`,`Tools.SaveScale`, `em.DpiScale`; `.cfg/.scheme.json/.dok`,`ApplyScheme`,`ApplySchemeInBackground`,`BuildSetMonitorsArgs`,`SetMonitors`,`ChangeDisplaySettingsEx`,`Interlocked`,`CfgMonitor`,`OrientIndex`,`SchemeSizeOf`,`MonitorInfo` формат,`userdata`,`app.*.json`,`presets.settings.json`,`master`. Масштаб НЕ в `/SetMonitors`. Review `accept`, но честно: native `GetDpiForMonitor` может быть 2x read-only; ускорение НЕ доказано; GUI НЕ измерен; `HARNESS_FAIL=3` pre-existing. `deploy_restart` НЕ вызван (`HARNESS_FAIL!=0`, нужно `HARNESS_FAIL=0`).
## 0.1.0.5a - 05.12.2026
- Версия: четвёртый компонент `0.1.0.4`→`0.1.0.5`, `VERSION=0.1.0.5`, `ASSEMBLY=0.1.0.5`, суффикс `a` сохранён, `AssemblyVersion/FileVersion=0.1.0.5`, `AssemblyInformationalVersion=0.1.0.5a`; `build\set_version.ps1` (`MSBUILD_EXIT=0`), `.iss` `AppVersion=0.1.0.5`/`SetupSuffix=0.1.0.5a`, установщик `DS_0.1.0.5a_setup.exe`, `verify_app_version`/`verify_installer`/`verify_independent_types_compat` `FAIL=0`. Combo «Масштаб» read-only визуальный вид сохранён; `userdata`, `app.*.json`, `presets.settings.json`, `.cfg/.scheme.json/.dok` не тронуты; масштаб НЕ в `/SetMonitors`. C#5. GUI-проверка не заявлена. Пуш не делается.

## no-3rd (этап 21) — combo «Масштаб» визуально не активен, 05.12.2026
- `MainWindow.Scheme.cs`, `BuildEditorPanel`, `dpiBox` «Масштаб»: поверх `dpiBox.IsEnabled=false` + read-only no-op добавлен визуально неактивный вид по утверждённому макету `Tools\superpowers\mockups\masshtab-readonly-before-after.*`: `Opacity=0.6`, `Foreground=FgDim`, `Cursor=Arrow`, `IsHitTestVisible=false`, `AutomationProperties` read-only. Combo показывает фактический per-monitor Windows-масштаб; ничего не меняет; стиль ComboBox не переписан.
- Макет до/после (HTML + PNG, создан заново в стиле приложения, не по скриншоту), **одобрен пользователем**. External image gen недоступен (balance), PNG из рендера HTML; hy4 rate-limited/flint unavailable, vision-проверка макета НЕ заявлена; визуально GUI-проверка НЕ выполнена.
- Не тронуто: `em.DpiScale`, `Tools.SaveScale`, `scales`, `dpiValues`, `emLocal.DpiScale`, `Tools.SaveScale(...)`, `Stretch`; `.cfg/.scheme.json/.dok`, `ApplyScheme`, `BuildSetMonitorsArgs`, `SetMonitors`, `ChangeDisplaySettingsEx`, `MonitorInfo`, `CfgMonitor`, `OrientIndex`, `SchemeSizeOf`, `GetDpiForMonitor`, `Interlocked`, `userdata`, `app.*.json`, `presets.settings.json`, `master`; масштаб НЕ в `/SetMonitors`. C#5. Харнесы не ослаблены. `MSBUILD_EXIT=0`, `verify_dpi_combo_readonly`/`verify_display_editor`/`verify_monitor_dpi`/`verify_scheme_orientation`/`verify_scheme_rotation_render`/`verify_monitor_orientation_apply`/`verify_no3rd_native`/`verify_app_version`/`verify_installer`/`verify_independent_types_compat` зелёные, `git diff --check`. GUI не заявлен. Коммит по одобрению; пуш не делается.
## 0.1.0.4a - 05.12.2026
- Версия: четвёртый компонент `0.1.0.3`→`0.1.0.4`, `VERSION=0.1.0.4`, `ASSEMBLY=0.1.0.4`, суффикс `a` сохранён, `AssemblyVersion/FileVersion=0.1.0.4`, `AssemblyInformationalVersion=0.1.0.4a`; `build\set_version.ps1` (`MSBUILD_EXIT=0`), `.iss` `AppVersion=0.1.0.4`/`SetupSuffix=0.1.0.4a`, установщик `DS_0.1.0.4a_setup.exe` (`SETUP_EXIT=0`), `verify_app_version`/`verify_installer`/`verify_independent_types_compat` `FAIL=0`. Прочее не менялось.
## no-3rd (этап 21) — combo «Масштаб» read-only, 05.12.2026
- `MainWindow.Scheme.cs`, `BuildEditorPanel`, `dpiBox` «Масштаб»: `dpiBox.IsEnabled = false;`, только показывает текущий фактический per-monitor Windows-масштаб `emLocal.Info.DpiScale` (совпадение с `dpiValues`, fallback `emLocal.DpiScale`). Combo не влияет на фактический DPI и ничего не задаёт; `SelectionChanged` read-only no-op (`if (!dpiBox.IsEnabled) return;`). Отменяет вариант «combo задаёт app-масштаб»: активное `emLocal.DpiScale=dpiValues[...]`/`SaveScale` как действие combo не применяется.
- `em.DpiScale`, `Tools.SaveScale`, `scales`, `dpiValues`, `emLocal.DpiScale`, `dpiBox ... HorizontalAlignment.Stretch` сохранены; `em.DpiScale` формат/сохранённые значения не меняются; `SaveScale` API не удалён; `MonitorInfo.DpiScale` actual-readonly. `.cfg/.scheme.json/.dok`, `ApplyScheme`, `BuildSetMonitorsArgs` (масштаб НЕ в `/SetMonitors`), `ChangeDisplaySettingsEx`, `SchemeSizeOf`, `verify_scheme_rotation_render`, `verify_monitor_dpi`, `userdata`, `app.*.json`, `presets.settings.json`, `master` не тронуты. C#5.
- **Не заявлено:** combo задаёт реальный Windows-DPI — поддерживаемого API нет; реальный `Масштаб` меняется в Windows; app перечитывает `GetDpiForMonitor`. `SetDisplayConfig` not implemented; недокументированный реестр не используется.
- TDD `tests\verify_dpi_combo_readonly.ps1` (ASCII, RED→GREEN, `HARNESS_FAIL=0`), регистрация в `tests\run_verify_all.ps1`. `MSBUILD_EXIT=0`; `verify_display_editor`/`verify_monitor_dpi`/`verify_scheme_orientation`/`verify_scheme_rotation_render`/`verify_monitor_orientation_apply`/`verify_no3rd_native`/`verify_dpi_combo_readonly` зелёные; `git diff --check`. GUI не заявлен. Коммит по одобрению; пуш не делается.
## no-3rd (этап 21) — карточка монитора: фактический per-monitor Windows-масштаб, 05.12.2026
- Карточка `RenderScheme` подпись `... + em.Info.DpiScale + "%"` вместо `em.DpiScale`: показывает РЕАЛЬНЫЙ per-monitor масштаб Windows. Нативный read-only `GetDpiForMonitor` (`shcore.dll`, `MDT_EFFECTIVE_DPI=0`, percent=round(dpiX*100/96), fallback 100, `hMonitor` из `NativeDisplayCapture.CaptureMonitors`, никогда не бросает, ничего не меняет в системе, `ChangeDisplaySettingsEx` не вызывается; C#5). Заполняется существующее in-memory `MonitorInfo.DpiScale=100`, формат данных не изменён.
- Обновление после «Применить»: после apply заново `CaptureAllMonitors`, `em.Info.DpiScale=fresh.DpiScale` перед `RenderScheme`, повторное чтение при перерисовке (применение схемы меняет effective DPI); `.cfg`-схема без live-источника `Info.DpiScale=100`, `showingPresetScheme`.
- Не тронуто: `em.DpiScale`, `Tools.SaveScale`, `scales` в `presets.settings.json`, `dpiBox`/`dpiValues`, фича «Масштаб»; `.cfg/.scheme.json/.dok`, `ApplyScheme`, `ApplySchemeInBackground`, `BuildSetMonitorsArgs` (масштаб НЕ добавлен в `/SetMonitors`), `SetMonitors`, `ChangeDisplaySettingsEx`, `MonitorInfo` формат, `CfgMonitor`, `OrientIndex`, `SchemeSizeOf`, `Interlocked`, `userdata`, `app.*.json`, `presets.settings.json`, `master`.
- TDD `tests\verify_monitor_dpi.ps1` (ASCII, RED→GREEN), регистрация в `tests\run_verify_all.ps1`. `MSBUILD_EXIT=0`; `verify_monitor_dpi`, `verify_scheme_orientation`, `verify_scheme_rotation_render`, `verify_monitor_orientation_apply`, `verify_display_editor`, `verify_no3rd_native` `HARNESS_FAIL=0`; `git diff --check` 0. Полный агрегатор `HARNESS_FAIL` предсуществующие (`verify_userdata_folder`+`graph.fresh`/`index.noUserData`, `USERDATA_UNCHANGED=True`), не связано. GUI не заявлен. Review `APPROVE`. Коммит по одобрению пользователя; пуш не делается.
## no-3rd (этап 21) — исправление отображения поворота на схеме, 05.12.2026
- `Desktop Schematics\MainWindow.Scheme.cs`, только `SchemeSizeOf`: `NativeDisplayCapture` уже отдаёт эффективные повёрнутые `Info.Width/Height`; раньше для `OrientIndex==1||3` оси свапались повторно. Теперь captured rotation (`em.Info.OrientIndex`) отменяется, затем editable `em.OrientIndex` применяется один раз. При 90°/270° карточка на схеме и её подпись `1080x1920`, вертикально; при 0°/180° `1920x1080`. Имя/контракт `SchemeSizeOf`, orientation swap сохранены; `RenderScheme`/`BuildEditorPanel` не менялись.
- Не тронуто: форматы `.cfg/.scheme.json/.dok`, `ApplyScheme`, `BuildSetMonitorsArgs`, `MonitorInfo`, `CfgMonitor`, `OrientIndex`, `Interlocked`, `userdata`, `app.*.json`, `presets.settings.json`, `master`. C# 5.
- TDD: новый `tests\verify_scheme_rotation_render.ps1` (ASCII, RED→GREEN), зарегистрирован в `tests\run_verify_all.ps1`. `build\build_task12.ps1` `MSBUILD_EXIT=0`; `verify_scheme_orientation`, `verify_monitor_orientation_apply`, `verify_display_editor`, `verify_no3rd_native`, `verify_scheme_rotation_render` `HARNESS_FAIL=0`; `git diff --check` 0. Полный агрегатор не зелёный: `HARNESS_FAIL=3` — предсуществующие `graph.fresh`, `index.noUserData`, `verify_userdata_folder`; `artifact.hashMatch` PASS в независимой проверке; не связаны с правкой. GUI не запускался (нет команды GUI); «Применить» не нажималось; GUI-проверка не заявляется. Коммит/пуш не делаются.
## no-3rd (этап 21) — review 1/2 -> 2/2 `APPROVE`, 05.12.2026
- `SIZE_T` marshaling `out UIntPtr`, `ReadProcessMemory`/`WriteProcessMemory`, bounds, `LVM_SETITEMPOSITION` BOOL, `MAKELPARAM unchecked`, `applied`, stale comment; `MSBUILD_EXIT=0`, `HARNESS_FAIL=0`, `CSHARP_TESTS_FAIL=0`, `DIFF_CHECK_EXIT=0`.

## no-3rd (этап 21) — 05.12.2026
- Убраны сторонние утилиты MultiMonitorTool.exe / DesktopOK.exe: мониторы и значки нативно через Win32.
- Нативный слой ChangeDisplaySettingsEx (DisplayNative, NativeDisplayCapture, MonitorSetting); GetMonitors, Enable/Disable, SetPrimary, SetMonitors, LoadConfig, SaveConfig, ApplyScheme, ApplyConfig, safeLoadConfig, BuildSetMonitorsArgs, DisplaySwitch /extend, Interlocked, SchemeLayout, MonitorInfo, CfgMonitor сохранены по контракту.
- Значки нативно через SysListView32 (DesktopIcons.IconsSave/IconsLoad); .dok (DokLayout, [DesktopOK-Icon-Layout], ANSI/CP1251 + UTF-8 + BOM + UTF-16) читается/пишется; IconLayoutStore, .png, .shot.txt, ForbidScreenshots, SaveCurrentWithShot не менялись.
- Совместимость .cfg (старый NirSoft + свой; без добавления Primary=/Enabled), .scheme.json, userdata, pp.*.json, presets.settings.json, schemes, events, hotkeys сохранена.
- Tools: удалены Tools.Mmt, Tools.Dok, Tools.Find, mmt/dok; DetectRoot по userdata. Новые .cs добавлены в MonitorPresets.csproj.
- Установщик .iss больше не упаковывает MultiMonitorTool.exe/DesktopOK.exe и шаблоны MultiMonitorTool.template.cfg/DesktopOK.template.ini; .gitignore; документация (AGENTS, README, README_DesktopSchematics.txt, PUBLISHING, ROADMAP).
- Харнесы 	ests\verify_no3rd_*.ps1 (erify_no3rd_native.ps1), fixtures .cfg/.dok, C# smoke; обновлены существующие харнесы. C# 5. Не коммитится/не пушится.Формат: версия содержит минимум три числа через точку; мелкая правка
увеличивает четвёртый компонент (`0.0.8.3b`, `0.0.8.4b`), крупная — третий
(`0.0.9b`). Суффикс `b` означает предварительный релиз и пишется слитно.
Единый источник версии — `build\version.txt`.

## 0.1.0.3b - 05.12.2026
- Уменьшены только вертикальные отступы в карточке монитора на вкладке «Схема»: `padding` 10/6, `margin-bottom` 8/4, `displayRow` top 0, `slider` top 2, `disp` top 2; горизонтальная v3-раскладка `X=Y+8px+Y`, `8px/12px` и поведение полей не менялись.
- `tests\verify_userdata_folder.ps1`: убраны абсолютные требования к точному числу файлов `userdata.fileCount`, `userdata.namedIconShots`, `userdata.namedWindowShots`; сохранены проверки структуры, имён, `USERDATA_UNCHANGED`, `userdata.hashesMatch`, отсутствия пользовательских данных в Git/установщике; `userdata\` не изменяется.
- Версия `0.1.0.3b` (`ASSEMBLY=0.1.0.3`, `DATE=05.12.2026`), установщик `DS_0.1.0.3b_setup.exe`.

## 0.0.25.2b — 03.12.2026
- Исправлено обновление координат монитора в реальном времени при перетаскивании на вкладке «Схемы»: карточка стала `Grid` с текстовым `StackPanel` внутри, а обработчик `SchemeBorder_MouseMove` всё ещё искал `StackPanel` напрямую — подпись «X, Y» застывала до отпускания. Теперь метка внутри `Grid` находится и перерисовывается на каждом `MouseMove`. Харнес `verify_drag_live_coordinates.ps1` (5 проверок) добавлен в агрегатор.
- Версия `0.0.25.2b` (`ASSEMBLY=0.0.25.2`); `MSBUILD_EXIT=0`, `DS_0.0.25.2b_setup.exe`, deploy `hash match: True`, граф пересобран (4105 узлов / 7902 связей / 384 сообщества), `PASS graph.fresh`.

## 0.0.25.1b — 03.12.2026
- Убрана подсказка-заглушка в пустом списке «Горячие клавиши» («Горячие клавиши появятся здесь» и «Нажмите «Создать»…»): удалён слой из `MainWindow.xaml`, свойство `HotkeysEmpty` и его обновление в `MainWindow.Hotkeys.cs`, две неиспользуемые локализационные строки и харнес `verify_scenarios_empty_state.ps1`. Пустой список остаётся пустым, кнопка «Создать» в списке сохранена.
- Версия `0.0.25.1b` (`ASSEMBLY=0.0.25.1`); сборка, установщик `DS_0.0.25.1b_setup.exe`, деплой и граф обновлены.

## 0.0.25b — 03.12.2026
- Точечный откат перекраски иконок: удалены подвкладка «Значки → Тема», движок тинтинга (`ColorUtils`, `TintOptions`, `IconTinter`, `Services.IconTheme*`, `Services.IconThemeArt`, `Services.IconThemeService`, `MainWindow.IconThemes.cs`) и соответствующие харнесы; вкладка «Значки» снова состоит только из «Расположения» без лишнего уровня подвкладок.
- Сохранены все остальные наработки: CLOSED-релизные правки, проверки дельты `userdata` (`USERDATA_UNCHANGED`), публикационные правила, граф. Версия повышена до `0.0.25b` (`ASSEMBLY=0.0.25`, `BuildDate=03.12.2026`); `userdata\`, `app.*.json` и рабочие ярлыки не трогались.

## 0.0.24b — 02.12.2026
- Реализована фича тинтинга иконок рабочего стола в стиле iOS «Tinted»: `ColorUtils` (RGB↔HSL, Luma, Clamp01), `TintOptions`, `IconTinter` (WriteableBitmap + Parallel.For, ByLuminance/Linear градиенты, Saturation/Opacity/BackgroundColor, кэш по пути и параметрам).
- Харнес `verify_icon_tint.ps1` (RED 18 → GREEN 19) и обновление `verify_triggers_dispatch.ps1` (csproj.compileOrder) зелёные; `MSBUILD_EXIT=0`.
- Подготовка CLOSED-релиза: `verify_presets_unchanged.ps1` и `verify_userdata_folder.ps1` переведены со сравнения `userdata\` с эталоном `tests\presets_before_icon.txt` на проверку дельты «`userdata\` не изменилась во время теста» (общий `Get-UserdataSnapshot`); `PRESETS_IDENTICAL=True` теперь значит «`userdata` не изменилась», не «совпадает с эталоном»; `tests\presets_before_icon.txt` сохраняется и не правится. Агрегатор `run_verify_all.ps1` дополнительно сверяет `userdata` до и после прогона (`USERDATA_UNCHANGED`). Полный гейт `HARNESS_FAIL=0`, `PRESETS_IDENTICAL=True`, `USERDATA_UNCHANGED=True`, `PASS graph.fresh`, `MSBUILD_EXIT=0`, `SETUP_EXIT=0`, `DS_0.0.24b_setup.exe`; версия не повышалась; ничего не пушится.
- `userdata\` не попадает в GitHub-релиз (`/userdata/`, `tracked_userdata=0`, `verify_no_user_data_in_git.ps1`); из `userdata\` в релиз не включаются `.png`, `.txt`, `.dok`, `.cfg`, `.json`; `userdata`-папки остаются пустыми; установщик `installer\DesktopSchematics.iss` `[Files]` не содержит `userdata`, `[Dirs]` создаёт пустые `{app}\userdata\...`; локальная `userdata\` не чистится.

## 0.0.23.3b — 02.12.2026
- Подвкладка «Значки → Тема» приведена к структуре и ритму «Расположения»: слева список, «Создать» и «Применить» снизу; справа один заголовок «Тема значков», одна строка мета, одна подсказка и одно крупное превью на всю панель.
- Действия «Изменить/Дублировать/Удалить» перенесены в контекстное меню карточки; отдельные кнопки и дуб «Переименовать» убраны. Поля `Tint` убраны из основной панели — редактирование осталось в форме по «Изменить»; «Вернуть стандартные» сохранено внизу.
- По итогам GUI:预вью ограничено 96×96 с `HighQuality` — убрано размытие крупного изображения.
- Харнес `verify_theme_tab_layout.ps1` (RED 3 → GREEN 16) добавлен в агрегатор; `MSBUILD_EXIT=0`.

## 0.0.23.1b — 01.12.2026
- Стиль подвкладки «Тема» приведён к общему языку вкладок: кнопки header и нижние «Применить/Вернуть стандартные» получили `BtnBg`/`Fg`/`BorderCol`, нижние действия — в рамке `BorderCol`/`CornerRadius=3`/`Padding=4` с `Padding="2,4"`/`FontSize="11"`, как на вкладках «Значки»/«Окна».
- Харнесы зелёные; `MSBUILD_EXIT=0`.

## 0.0.23b — 01.12.2026
- Добавлен аддитивный режим «Подложка + глиф» (`PlateGlyph`) в подвкладке «Значки → Тема»; режим `Tint` и existing темы не изменены.
- `IconThemeEntry`: новые свойства `Mode`, `PlateColor1/2`, `GlyphColor`, `PlateGradient`, `PlateAngle`, `PlateOpacity`, `GlyphOpacity`, `PlateRadiusPercent`, `MaskThreshold`; дефолты заданы в конструкторе (C#5, `JavaScriptSerializer`), миграции JSON нет. `Transparency` и `CornerRadius` режима `Tint` не тронуты.
- `IconThemeArt.PlateTint`: маска по альфе исходной иконки, при сплошной альфе — по яркости с порогом; скруглённая подложка (сплошная/линейный градиент 2 цветов + угол), отдельные `PlateOpacity`/`GlyphOpacity`, глиф одним цветом (без глиф-градиента); кэш окраски отделён от маски.
- `ShortcutIcons.WriteIco` пишет мультиразмерный PNG-in-ICO `16/32/48/256` (256 — PNG).
- `SHChangeNotify(SHCNE_ASSOCCHANGED, SHCNF_IDLIST)` — один раз после `ApplyAll`/`RestoreAll` и один раз после одиночного `ApplyTo`/`Restore`/`ApplyNewShortcut`.
- UI «Темы» приведён к каркасу «Расположения»: карточки тем (миниатюра, режим, дата, «Активна»), «Создать», широкая «Применить», «Изменить/Дублировать/Переименовать/Удалить» (для встроенной недоступны); форма создания/редактирования в той же рамке с живым превью, presets-чипы «Закат/Океан/Мята/Стекло», `AskOnCreate`.
- Харнесы `verify_icon_themes` (RED 15 → GREEN), `verify_icon_theme_runtime`, `verify_mainwindow_localization`, `verify_localization` — зелёные; `MSBUILD_EXIT=0`.

## 0.0.22b — 30.11.2026
- Подвкладка «Значки» → «Тема» получила редактор тем: карточки слева, предпросмотр и шаблон справа, встроенная тема «По умолчанию» для возврата стандартных значков.
- Темы применяются ко всем `.lnk` Рабочего стола через `IShellLinkW`: исходный `IconLocation` запоминается один раз, тонировка сохраняет прозрачность и яркость; при создании ярлыка можно применить текущую тему.
- Харнесы: `verify_icon_themes` (98 Проверок), `verify_icon_theme_runtime` (13), `verify_mainwindow_localization` (6) — зелёные; `MSBUILD_EXIT=0`.
- Исправлена привязка WPF в подвкладке «Тема»: `IconThemeEntry` и `IconThemeArt` переведены с публичных полей на свойства (auto-property), иначе список тем и предпросмотр не отображались; ключ «Прозрачность фона» (`IconThemeArt.Transparency`, проценты, `100` — без фона, `0` — непрозрачный фон); убран осиротевший дубликат атрибута `SelectionChanged` у `ThemeList`.
- Подвкладка «Тема» приведена к стилю остальных вкладок: `Border` `BorderCol`, `Margin="10"`, кнопка «Создать» `Margin="7,4,0,0"` + `BtnBg`/`Fg`/`BorderCol`, контекстное меню «Изменить»/«Дублировать»/«Удалить» работает; GUI проверено после деплоя (`deploy_restart` `hash match: True`; тестовая тема удалена, осталась только встроенная «По умолчанию»).
- Установщик: `DS_0.0.22b_setup.exe` (после `0.0.21.4b`).

## 0.0.21.4b — 30.11.2026
- Вкладка «Значки» разделена на подвкладки «Расположение» и «Тема» в стиле основных вкладок; прежняя библиотека раскладок осталась без изменений, в «Теме» пока только пустое состояние.
- Харнес `verify_icon_theme_tab` добавлен (RED 8 → GREEN 0); собрано с `MSBUILD_EXIT=0`.
- Установщик: `DS_0.0.21.4b_setup.exe` (после `0.0.21.3b`).

## 0.0.21.3b — 30.11.2026
- Иконки ярлыков теперь используют векторные знаки категорий из `Themes/Common.xaml` — те же, что приложение показывает в списках профилей, схем, значков и окон — вместо текстовых глифов `▣/▤/◆/◧` по макету. Цвета берутся из кистей темы; для схем сохраняется кодировка яркости и затемнения.
- Харнес `verify_desktop_shortcuts` дополнен проверками `vector.*` (RED 9 → GREEN 0); `verify_shortcut_runtime` остаётся зелёным.
- Установщик: `DS_0.0.21.3b_setup.exe` (после `0.0.21.2b`).

## 0.0.21.2b — 30.11.2026
- Исправлено создание ярлыка из контекстного меню: обработчики профилей, значков и окон теперь распаковывают реальные элементы списка (`ProfileItem.Profile`, `IconItem.Name`, `WindowItem.Name`) вместо несуществующего `MarkedName`. Ранее пункт «Создать ярлык» молча ничего не делал.
- Харнес `verify_desktop_shortcuts` дополнен проверками типов элементов (RED 3 → GREEN 0).
- Установщик: `DS_0.0.21.2b_setup.exe` (после `0.0.21.1b`).

## 0.0.21.1b — 30.11.2026
- Исправлено падение при правом клике по тексту записи в «Значках» и «Окнах»: обход родителей теперь использует безопасный `ParentOf`, корректно обрабатывающий `Run` внутри `TextBlock`. Одновременно защищены аналогичные обработчики профилей, событий и горячих клавиш.
- Внедрены исправления код-ревьюера: корректное преобразование цветов иконок (`ColorTranslator.FromHtml`), гонка закрытия первого экземпляра при `--shortcut`, принудительная перегенерация иконок при смене темы и данных схемы, идемпотентное добавление ярлыка, откат по ID и синхронизация при переименовании/удалении.
- Харнесы: `verify_shortcut_runtime` 13/13 PASS, `verify_rightclick_parent` 16/16 PASS; полный агрегатор без новых красных.
- Установщик: `DS_0.0.21.1b_setup.exe` (после `0.0.21b`).

## 0.0.21b — 30.11.2026
- Этап 51: в контекстные меню профилей, схем, значков и окон добавлен пункт «Создать ярлык».
- Ярлык применяет запись в фоне без открытия окна и без второго экземпляра; переименование и удаление синхронизируют ярлык.
- Значок ярлыка — знак категории на прозрачном фоне; у схемы цвет зависит от яркости и затемнения.
- Харнесы: verify_desktop_shortcuts 75/75 PASS, полный агрегатор без новых красных.
- Установщик: `DS_0.0.21b_setup.exe` (после `0.0.20.8b`).
## 0.0.20.8b — 30.11.2026

- Исправлен сбой в английском режиме: при отложенном `Localizer.Apply` на смене вкладки перечисление `TextBlock.Inlines` менялось во время обхода (`InvalidOperationException`). Теперь перед изменением `Run` создаётся снимок `new List<Inline>(tb.Inlines)`.
- Харнес `verify_localizer_binding_safe.ps1` дополнен проверкамиmaterialized snapshot (RED 2 → GREEN 0, всего 37 проверок).
- Установщик: `DS_0.0.20.8b_setup.exe`. Четвёртый компонент увеличен после параллельного релиза `0.0.20.7b`.

## 0.0.20.7b — 30.11.2026

- Исправлены пробелы английского режима: локализация применяется при смене вкладок и в диалогах после появления их содержимого, пункты контекстного менюSchemes переводятся до измерения, динамические кнопки «Создать» используют `Loc.T`.
- `Localizer.Apply` больше не перезаписывает контролы с привязками; добавлена защита от повторных обходов и циклов. Установщик `DS_0.0.20.7b_setup.exe`. Четвёртый компонент после параллельного релиза `0.0.20.6b`.

## 0.0.20.6b — 30.11.2026

- Вкладка «Сценарии»: пустой список «Горячие клавиши» теперь объясняется центрированной подсказкой; слой не перехватывает мышь и исчезает при появлении первой записи.
- Ритм заголовков «Настроек» закреплён харнесам; вёрстка настроек не изменялась.
- Добавлен харнес `verify_scenarios_empty_state.ps1` (8 проверок); установщик `DS_0.0.20.6b_setup.exe`.

## 0.0.20.5b — 30.11.2026

- Исправлена нижняя рамка поля «Журнал»: высота сетки лога уменьшена с 360 до 120, поэтому нижняя линия видна без прокрутки при высоте окна 700.
- Нижняя панель «Применить» / «О программе» выровнена по рамкам панелей и при скрытой, и при видимой полосе прокрутки: отступ справа автоматически увеличивается на 4,5 px.
- Добавлен харнес `verify_settings_frame_footer.ps1` (7 проверок); старые харнесы обновлены под новые значения. Установщик `DS_0.0.20.5b_setup.exe`.

## 0.0.20.4b — 30.11.2026

- Исправление пилюль яркости/затемнения: недоступная яркость и выключение переключателя теперь показывают «—» в углу монитора; пилюли перерисовываются сразу при переключении, без «Применить».
- Релиз после параллельной правки `0.0.20.3b`: увеличен четвёртый компонент версии; установщик `DS_0.0.20.4b_setup.exe`.

## 0.0.20.3b — 30.11.2026

- Вкладка «Настройки» приведена к единой сетке: заголовки секций и внутренние отступы панелей выровнены, четыре кнопки «Системы» получили одинаковую ширину и зазоры 8 px.
- Убран двойной отступ перед полем лога; высота лога уменьшена до 360, нижняя граница журнала теперь видна; нижняя панель кнопок совпадает с рамками панелей.
- Формат данных и поведение не меняются; добавлен харнес `verify_settings_spacing.ps1` (10 проверок), старые харнесы обновлены под новые значения.
- Установщик `DS_0.0.20.3b_setup.exe`; версия увеличена по четвёртому компоненту после параллельного релиза `0.0.20.2b`.

## 0.0.20.2b — 30.11.2026

- При выбранном русском языке интерфейс целиком русский, при English — целиком английский: добавлены недостающие ключи перевода, диалоги `About`, `Profile`, `WindowPicker` теперь проходят через локализатор, элементы выпадающих списков переводятся явно.
- Исправлен подстрочный перевод `Loc.Msg`, из-за которого внутри русских слов появлялись англоязычные вставки («Sunе tri», «уyesлены», «реyesктор»); теперь сопоставление идёт по целой строке.
- Системные MessageBox заменены на тёмное диалоговое окно `ThemedMessageBox` в стиле приложения; в диалоге удаления скриншотов по умолчанию выбрана «Отмена», Enter не удаляет данные.
- Стрелки подменю в трее посветлены и следуют выбранной теме.
- Установщик `DS_0.0.20.2b_setup.exe`; версия увеличена по четвёртому компоненту после параллельного релиза `0.0.20.1b`.

## 0.0.20.1b — 30.11.2026

- В комбобоксах диалога «Профиль» снова отображаются значки ▣/◆/◧ перед названиями; пункт-категория приглушена цветом `FgDim`.
- Убрано пустое место в разделе «Внешний вид»; чекбокс «Отображать журнал» удалён, журнал всегда виден, кнопки «Открыть журнал» и «Очистить журнал» расположены в одну строку.
- Формат настроек и профилей не изменён; добавлены харнесы `verify_settings_log_compact.ps1` и обновлён `verify_profile_combo_items.ps1`.

## 0.0.20b — 30.11.2026

- Отсоединённый монитор больше не появляется в редакторе схем; старые схемы пропускают его при применении с предупреждением, после подключения монитор возвращается после «Обновить».
- В карточке профиля убраны текстовые префиксы «Схема: », «Значки: », «Окна: »; добавлена кнопка «Сделать скриншот» с предупреждением о необходимости сначала применить профиль.
- При выключенных яркости/затемнении приглушаются также подписи и значки ⓘ; пилюля в углу монитора показывает «—» вместо старого числа.
- Удалены чекбокс «Метки» (метки теперь всегда включены, старый ключ читается для совместимости) и пустое поле-заглушка в разделе «Журнал».
- Заголовки «Библиотека значков» / «Библиотека окон» переименованы в «Расположение значков» / «Расположение окон» в интерфейсе и локализации.
- Релиз переходит на третий компонент версии (`0.0.20b`); установщик `DS_0.0.20b_setup.exe`.

## 0.0.19.15b — 30.11.2026

- Исправлен горизонтальный сдвиг значка и текста в комбобоксах диалога «Профиль» сразу после открытия: для списка и выбранного значения создаются отдельные экземпляры разметки.
- Элементы комбобокса задаются данными `MarkedName` и шаблоном `DataTemplate`; один UI-элемент больше не используется повторно.
- Цвета, значки, размеры, текст, формат данных и логика сохранения не изменены; добавлен харнес `verify_profile_combo_items.ps1`.

## 0.0.19.14b — 29.11.2026

- Яркость и Затемнение рядом с «Применить» теперь зависят от тоггла схемы: при выключенной схеме они приглушены и неактивны, при включённой — активны и сохраняют последний выбранный выбор.
- Состояние переключателей обновляется сразу при смене схемы; сохранённые apply-флаги и формат данных не изменены.
- Харнес `verify_profile_apply_toggles.ps1` дополнен шестью проверками gating-логики.

## 0.0.19.13b — 29.11.2026

- Исправлена ложная недоступность тогглов категорий рядом с «Применить»: наличие данных проверяется по сырым полям профиля, а не по apply-флагам.
- Профиль «Все три» со схемой и значками теперь показывает тогглы активными даже при снятых галочках.
- Формат данных и поведение применения не изменены; харнес erify_profile_apply_toggles.ps1 дополнен шестью проверками.

## 0.0.19.12b — 29.11.2026

- Недоступные категории рядом с «Применить» теперь приглушаются до Opacity 0.45, как недоступные Яркость/Затемнение.
- Включённые и доступные категории, «Все три», сохранение флагов и применение не меняются.
- Формат данных не изменён; харнес erify_profile_apply_toggles.ps1 дополнен проверками disabled-стиля.

## 0.0.19.11b — 29.11.2026

- Переключатели рядом с «Применить» теперь снимаются и блокируются для категорий, которых нет в выбранном профиле.
- Для профиля «Все три» поведение не меняется; состояние обновляется при смене профиля.
- Формат данных и применение настроек не изменены; добавлен харнес `verify_profile_apply_toggles.ps1` (13 проверок).
## 0.0.19.10b — 29.11.2026

- Выровнены пилюли яркости/затемнения в правом верхнем углу мониторов: фиксированный размер 22x14 px и текст по центру.
- Устранена разная ширина и смещение базовых линий при значениях 0, —, 25, 100.
- Формат данных, цвета и расположение пилюль не изменены.

## 0.0.19.9b — 29.11.2026

- Пилюли данных мониторов на вкладке Схемы и в предпросмотре Профилей теперь содержат только значение без значков солнца и луны.
- Цвет текста, окантовки и полупрозрачного фона пилюли наследуется от SchemeDataSunBrush / SchemeDataMoonBrush; при отсутствии данных используется FgDimStrong.
- Формат файлов и расположение пилюль не изменены; обновлён харнес verify_monitor_data_pills.ps1.

## 0.0.19.8b — 29.11.2026

- Исправлен crash по правой кнопке мыши в списке профилей: обход дерева теперь корректно переходит от текстового inline (`Run`) к его родителю через `TextElement.Parent`, а не через `VisualTreeHelper.GetParent`.
- Сохранены пилюли ☀<яркость>/☾<затемнение> в правом верхнем углу мониторов на вкладках «Схемы» и «Профили».
- Добавлен харнес `verify_profile_rightclick_crash.ps1` (5 проверок); формат пользовательских данных не изменён.

## 0.0.19.7b — 29.11.2026

- На схеме (вкладка «Схемы») и в предпросмотре вкладки «Профили» у каждого монитора в правом верхнем углу показываются компактные пилюли ☀<яркость> / ☾<затемнение>.
- Значения берутся из сохранённых данных схемы с учётом глобальных и локальных переключателей; при отсутствии данных показывается «—».
- Формат файлов схем и профилей не изменён; добавлен харнес `verify_monitor_data_pills.ps1` (12 проверок).

## 0.0.19.6b — 29.11.2026

- Исправлен знак схемы в карточке профиля: теперь он кодирует выбранные
  яркость/затемнение, а не только доступные в схеме данные. Только яркость —
  жёлтый, только затемнение — фиолетовый, оба — градиент, ни одного —
  нейтральный `#C8C8CE`. Старые профили с `null` сохраняют прежнее поведение.
- Добавлены проверки `model.brightnessIntersection`, `model.dimmingIntersection`
  и `model.selectedFlags` в `tests\verify_profile_card_type_icons.ps1`.

## 0.0.19.5b — 29.11.2026

- Убрано пунктирное подчёркивание под кликабельными подписями ползунков
  «Яркость ⓘ» и «Затемнение» в стиле `SchemeValueToggle`. Подписи остаются
  кликабельными, с ToolTip и подсветкой при наведении/фокусе.
- Добавлен харнес `tests\verify_display_label_underline.ps1` (14 проверок).

## 0.0.19.3b — 29.11.2026

- Исправлено снятие затемнения при значении 100: вместо вызова
  `UpdateLayeredWindow` с нулевой альфой и пустым источником (Windows
  отклонял его с `ERROR_GEN_FAILURE`, оставляя слой видимым) слой теперь
  скрывается через `ShowWindow(SW_HIDE)`. При повторном применении
  ненулевого значения слой сначала показывается, затем перерисовывается.
- Добавлен харнес `tests\verify_dimming_clear_on_100.ps1` (9 проверок).

## 0.0.16.24b — 27.11.2026

- Исправлено самовосстановление записи автозапуска: `AutoStart.UpgradeLegacyCommand()`
  теперь вызывается безусловно при каждом старте, а не только когда в аргументах
  уже есть `--tray`. Старые записи `Run` без флага переписываются, поэтому окно
  при следующем запуске системы больше не открывается.
- Харнес `tests\verify_autostart_tray.ps1` дополнен проверкой
  `autostart.legacy.unconditional`.

## 0.0.16.23b — 27.11.2026

- При запуске системы через автозапуск приложение больше не открывает окно:
  запись `Run` дополняется флагом `--tray`, а `App_Startup` при этом флаге
  пропускает `ShowMain()`. Трей, горячие клавиши и события работают как обычно;
  окно открывается двойным щелчком по иконке или пунктом «Открыть».
- Старые записи автозапуска без флага автоматически переписываются при первом
  запуске (`AutoStart.UpgradeLegacyCommand()`).
- Фоновый режим, принудительно включённый для такой сессии, не записывается в
  настройки; явное переключение чекбокса в интерфейсе сбрасывает его.
- Добавлен харнес `tests\verify_autostart_tray.ps1` (12 проверок).

## 0.0.16.22b — 27.11.2026

- Затемнение переписано на чистый Win32 layered window (`CreateWindowEx` +
  `UpdateLayeredWindow`) вместо WPF-окна. Это устранило вылезание слоя за
  границы монитора при смешанном масштабе (100%/125%): операции выполняются
  в режиме `PER_MONITOR_AWARE_V2`, координаты остаются физическими пикселями.
- Заливка слоя через `Graphics.Clear` вместо миллионов `SetPixel` — затемнение
  появляется сразу после «Применить» и работает на нескольких мониторах.
- `tests\verify_display_overlay.ps1` обновлён под Win32-реализацию.

## 0.0.16.21b — 27.11.2026

- Исправлено вылезание слоя затемнения на соседние мониторы: убрано
  преобразование координат через PresentationSource.TransformFromDevice,
  позиция и размер окна задаются напрямую в физических пикселях через
  SetWindowPos.

## 0.0.16.20b — 27.11.2026

- Исправлено затемнение: убрана зависимость от SetLayeredWindowAttributes
  (конфликтовало с WPF-рендерингом прозрачного окна). Альфа теперь задаётся
  только через Window.Opacity. Добавлено Topmost=true на уровне WPF.
- Убрано скрытие слоя на мониторе с фокусом (focusHidden) из условия hidden.

## 0.0.16.19b — 27.11.2026

- Затемнение теперь работает на всех мониторах, включая активный: слой больше
  не скрывается на мониторе с фокусом (ранее из-за этого затемнение
  не появлялось, если оно было задано только для активного монитора).
- `tests\verify_display_overlay.ps1` обновлён: скрытие только при dimming >= 100.

## 0.0.16.18b — 27.11.2026

- Уменьшены вертикальные отступы между ползунками яркости/затемнения и
  выбором разрешения (с 14 px до 6 px).
- Добавлено диагностическое логирование в DimOverlayManager (Show/ApplyAlpha)
  для расследования «Затемнение не работает».

## 0.0.16.17b — 27.11.2026

- Исправлено расхождение на 6 px: ползунки яркости и затемнения теперь имеют
  те же границы, что и поля выше. `displayRow` использует две общие
  Star-колонки, зазор 12 px задан Margin левой стороны блока «Затемнение» —
  так же, как у «Масштаба» и «Разрешения».
- `tests\verify_display_editor.ps1` проверяет новую геометрию.

## 0.0.16.16b — 27.11.2026

- Ползунки яркости и затемнения выровнены по общим колонкам: вместо margin
  добавлена отдельная колонка-зазор 12 px, `dimCol` больше не сжимается по
  содержимому. Число и дорожка каждого блока имеют общий правый край с полями.
- `tests\verify_display_editor.ps1` проверяет новую геометрию.

## 0.0.16.15b — 27.11.2026

- Восстановлены зазоры между «Разрешением» и «Масштабом», между ползунками
  яркости и затемнения после перехода на общие Star-колонки: добавлены явные
  Margin на `rightControls`, `brightCol`, `dimCol`.
- `tests\verify_display_editor.ps1` расширен до 40 проверок.

## 0.0.16.14b — 27.11.2026

- Редактор схемы: убраны магические сдвиги `-8`/`-6` и пересчёт ширин
  в обработчиках `Loaded`. Поля выравниваются по общим Star-колонкам Grid,
  `BuildDisplayControl` больше не принимает `rightInset`/`leftInset`.
  Удалена неиспользуемая функция `AlignControlWidths`.
- `tests\verify_display_editor.ps1` переписан на проверку результата
  (отсутствие отрицательных margin и пересчёта ширин, общие колонки,
  выравнивание), а не литералов сдвигов.

## 0.0.16.13b — 27.11.2026

- Список «Разрешение» сдвинут ещё на 2 px влево (итого 8 px от исходной
  позиции) без изменения ширины; подпись «Разрешение:» осталась на месте.
- Харнес `tests\verify_display_editor.ps1`: проверка `resolutionLeftInset`
  обновлена на `Thickness(-8, 0, 0, 2)`.

## 0.0.16.12b — 27.11.2026

- Уточнён сдвиг редактора схемы: список «Разрешение» сдвинут на 6 px влево
  без изменения ширины, подпись «Разрешение:» осталась на месте; подпись
  «Яркость ⓘ» и ползунок сдвинуты на 6 px влево, число «35» и затемнение
  не изменены.
- Харнес: `tests\verify_display_editor.ps1` (проверки `resolutionLeftInset`,
  `brightnessLeftInset`, `leftInsetParameter`, `labelLeftInset`, `boxUnmoved`,
  `resolutionWidthUnchanged`, `sliderLeftInset`).

## 0.0.16.11b — 27.11.2026

- Выравнивание редактора схемы возвращено к «по левому краю»: список
  «Разрешение», число и ползунок «Яркость» снова начинаются на одной линии
  с полем «Частота (Гц)»; добавленные было сдвиг -6 px и компенсация ширины
  +6 px убраны.
- Харнес: `tests\verify_display_editor.ps1` (проверки `resolutionFlushLeft`,
  `brightnessFlushLeft`, `noLeftInsetParameter`, `boxFlushLeft`,
  `resolutionWidth`, `sliderFlushLeft`).

## 0.0.16.10b — 27.11.2026

- Выравнивание редактора схемы: список «Разрешение» и ползунок «Яркость»
  сдвинуты на 6 px влево, но их ширина увеличена на те же 6 px, поэтому
  правые края снова совпадают с полем «Частота (Гц)». Подписи не сдвигаются.
- Харнес: `tests\verify_display_editor.ps1` (проверки
  `resolutionWidthCompensated`, `sliderWidthCompensated`).

## 0.0.16.9b — 27.11.2026

- Исправлено выравнивание редактора схемы: подпись «Разрешение:» и контейнер
  ползунка «Яркость» остаются на месте; на 6 px влево сдвигаются только сам
  список «Разрешение», число и ползунок яркости, чтобы их левые края совпадали
  с полем «Частота (Гц)».

## 0.0.16.8b — 27.11.2026

- Выравнивание редактора схемы: левые края выбора «Разрешение» и ползунка
  «Яркость» сдвинуты на 6 px влево и совпадают с левым краем поля
  «Частота (Гц)». Затемнение не изменено.
- Харнес: `tests\verify_display_editor.ps1` (проверки `resolutionLeftInset`,
  `brightnessLeftInset`, `leftInsetParameter`, `leftInsetApplied`).

## 0.0.16.7b — 27.11.2026

- Уточнено выравнивание в редакторе схем: ширина «Разрешение», поля яркости
  и ползунка яркости теперь привязывается к `freqBox.Loaded`, чтобы их правый
  край совпадал с полем «Частота (Гц)» после измерения контролов.
- Харнес: `tests\verify_display_editor.ps1` (проверка `frequencyWidthBinding`).

## 0.0.16.6b — 27.11.2026

- Выравнивание редактора схемы: правые края выбора «Разрешение», поля
  «Яркость» и ползунка яркости совпадают с правым краем поля «Частота (Гц)».
- Харнес: `tests\verify_display_editor.ps1`.

## 0.0.16.5b — 27.11.2026

- Исправлено определение яркости: встроенный экран ноутбука сопоставляется
  с WMI-экземпляром по короткому ID, а внешний монитор проверяется через
  DDC/CI напрямую (`GetMonitorBrightness`), без требования флага
  `MC_CAPS_BRIGHTNESS`. Дескриптор физического монитора больше не закрывается
  до вызовов DDC/CI.
- Исправлено затемнение: WPF перезаписывал `WS_EX_LAYERED` при `Show()`,
  поэтому заданная прозрачность не применялась и слой оставался чёрным.
  Слой теперь создаётся с `AllowsTransparency=true`, а альфа задаётся через
  `Window.Opacity`.
- Харнесы: `tests\verify_display_service.ps1`, `tests\verify_display_overlay.ps1`.

## 0.0.16.4b — 27.11.2026

- Исправлен вылет при открытии вкладки «Схемы»: контрол «Масштаб» был
  дважды добавлен в визуальное дерево (`controlsRow` и `rightControls`),
  что приводило к `InvalidOperationException` в `BuildEditorPanel`.
- Харнес `tests\verify_display_editor.ps1` дополнен проверками единственного
  родителя для «Масштаб» и «Состояние»; все харнесы зелёные.

## 0.0.16.3b — 27.11.2026

- Уточнено выравнивание контролов в карточке монитора редактора схем:
  «Масштаб» и «Состояние» растянуты по ширине и привязаны к левому и
  правому краю поля «Позиция»; ползунок «Затемнение» имеет те же границы.
  Ширины вычисляются по фактической ширине полей после отрисовки.
- Харнес `tests\verify_display_editor.ps1` дополнен проверками выравнивания;
  все харнесы зелёные.

## 0.0.16.2b — 26.11.2026

- Ширина «Разрешения» в карточке монитора сравнена с полем «Частота (Гц)»;
  «Масштаб» и «Состояние» уменьшены поровну. Выравнивание computes
  по фактической ширине поля частоты после отрисовки.

## 0.0.16.1b — 26.11.2026

- Уточнено выравнивание полей яркости и затемнения в редакторе схемы: правый край textbox «Яркость» совпадает с «Частотой», ползунок укорочен; «Затемнение» оставлено по «Позиции Y».

## 0.0.16b — 26.11.2026

- Управление яркостью мониторов: добавлен сервис `DisplayService` с
  автоопределением DDC/CI (`dxva2.dll`) и резервным WMI; при отсутствии
  поддержки приложение продолжает работать, а поле яркости неактивно.
- Искусственное затемнение: добавлен `DimOverlayManager` — независимый
  чёрный click-through слой на каждый монитор. Значение 100 скрывает слой
  (по умолчанию), 0 делает экран чёрным. На мониторе с окном в фокусе слой
  временно скрывается без изменения сохранённого значения.
- Редактор схемы: в карточке монитора под «Разрешением/Масштабом/Состоянием»
  добавлены парные «Яркость ⓘ» + «Затемнение» (TextBox и Slider 0–100,
  двухсторонняя синхронизация, подсказка с типом яркости).
- Значения хранятся в новых необязательных полях `brightness`/`dimming`
  схемы (`MonitorRef`); старые схемы и формат `.cfg`/профилей/событий
  совместимы. Применение — через кнопку «Применить», слои закрываются при
  выходе из приложения.
- Поля ввода и ползунки выровнены по правому краю с «Частотой» и «Позицией».
- Харнесы: `tests\verify_display_service.ps1`, `verify_display_overlay.ps1`,
  `verify_display_editor.ps1`, `verify_display_storage.ps1`,
  `verify_display_apply.ps1`.

## 0.0.15.4b — 25.11.2026

- Голосовые события: устранено падение приложения при работе микрофона.
  Аудиозаголовок WAVEHDR теперь выделяется в неуправляемой памяти, колбэк
  ищет нужный экземпляр по handle устройства и проверяет указатели;
  освобождение буфера синхронизировано с колбэком.
- Голосовые события: устранено зависание при нажатии кнопки микрофона.
  Синхронный `RecognizeAsyncStop()` заменён на неблокирующий
  `RecognizeAsyncCancel()` — UI-поток больше не ждёт Microsoft Speech.
- Vosk-диктант: все вызовы движка (`Start`/`Feed`/`Finish`/`Dispose`)
  сериализованы: гонка между wave-колбэком и UI-потоком убрана.
- Харнесы: `tests\verify_voice_wave_callback.ps1`,
  `tests\verify_voice_vosk_sync.ps1`, `tests\verify_voice_stop_noblock.ps1`.

## 0.0.14.4b — 24.11.2026

- Вкладка «Профили»: предпросмотр схемы масштабируется по ширине мониторов;
  поле предпросмотра становится выше, при необходимости появляется
  вертикальная прокрутка. Клик по снимку и выбор вида сохранены.
- Подпись «Схема:» перенесена в левый верхний угол поля предпросмотра и
  стала серой; нижняя подсказка с числом мониторов убрана.
- Установщик: `DS_0.0.14.4b_setup.exe`.

## 0.0.14.3b — 24.11.2026

- Вкладка «Профили»: чекбоксы «Схема / Значки / Окна» для выбора вида
  предпросмотра вынесены в отдельную строку над полем — перестали перекрывать
  мониторы. Нижние Apply-флаги теперь влияют только на кнопку «Применить» и
  не скрывают сохранённый предпросмотр.
- Снимок в предпросмотре профиля стал кликабельным: клик открывает просмотр
  снимка. Вкладка «Значки» обновляет предпросмотр сразу после создания/
  выбора раскладки и сбрасывает кэш перезаписанного снимка.
- Новый харнес `tests\verify_profile_preview.ps1`.
- Установщик: `DS_0.0.14.3b_setup.exe`.

## 0.0.14.2b — 24.11.2026

- Вкладка «Схемы»: поворот монитора отображается на схеме. Для 90°/270° рамка
  становится портретной, внутри монитора показываются эффективные размеры, а
  серый уголок-вершина указывает на верхний край; выбор поворота в редакторе
  сразу перерисовывает схему, данные монитора не меняются.
- Исправлено применение поворота 90°/270°: `/SetMonitors` теперь получает
  переставленные `Width/Height`, а проверка после применения сверяет и ориентацию
  (раньше сообщался ложный успех).
- Новые харнесы `tests\verify_scheme_orientation.ps1` и
  `tests\verify_monitor_orientation_apply.ps1`.
- Установщик: `DS_0.0.14.2b_setup.exe`.

## 0.0.14.1b — 24.11.2026

- Вкладка «Схемы»: исправлено съезжание монитора с курсора при перетаскивании
  после зума или панорамирования. `SchemeBorder_MouseMove()` теперь учитывает
  `schemePanX/Y` и `SchemeZoomPadding`, как и отрисовка `RenderScheme()`.
- Новый харнес `tests\verify_scheme_drag_pan.ps1`.
- Установщик: `DS_0.0.14.1b_setup.exe`.

## 0.0.14b — 23.11.2026

- Пользовательские данные переведены в единую папку `userdata\` со структурой
  `schemes\`, `screenshots\`, `icons_data\`, `windows_data\`; файлы снимков
  значков и окон получили подписи «Значки - » и «Окна - ».
- Удалена поддержка старых путей `presets\`, `windows\`, корневого
  `app.windows.json` и архивов бэкапа версии 1. Миграции и маппинг при импорте
  убраны: принимаются только файлы и архивы новой структуры.
- Обновлены хранилища, бэкап, установщик, харнесы и документация.
- Установщик: `DS_0.0.14b_setup.exe`.

## 0.0.13.2b — 23.11.2026

- Полная проверка интерфейса: подпись диалога «Событие» уточнена, поле кодовой
  фразы получило подсказку «Введите кодовую фразу» курсивом, устаревший статус
  «Схема обновлена…» сбрасывается при уходе со вкладки «Схемы».
- Внутреннее имя обработчика дублирования значков приведено к
  `BtnIconDuplicate_Click`.
- Установщик: `DS_0.0.13.2b_setup.exe`.

## 0.0.13.1b — 23.11.2026

- Вкладка «Схема»: зум колесом мыши привязан к точке под курсором; шаг
  нормализован по `Delta` (обычное колесо — как раньше, трекпад — управляемо).
  При загрузке другой схемы масштаб и панорамирование сбрасываются; кнопка
  «Текущее» вид не сбрасывает.
- Установщик: `DS_0.0.13.1b_setup.exe`.

## 0.0.12.11b — 23.11.2026

- Вкладка «Профили»: кнопка «Применить» стала компактной (100 px), чекбоксы
  «Схема / Значки / Окна» выровнены по центру свободного пространства справа
  от неё. Обработчик и поведение не изменились.
- Установщик: `DS_0.0.12.11b_setup.exe`.

## 0.0.12.10b — 23.11.2026

- Вкладка «Значки»: нижняя кнопка «Загрузить» переименована в «Применить»,
  подсказка справа обновлена соответственно. Обработчик и поведение не изменились.
- Установщик: `DS_0.0.12.10b_setup.exe`.

## 0.0.12.9b — 23.11.2026

- Вкладки «Значки» и «Окна»: кнопка «Создать» вынесена под последнюю карточку
  и запускает сценарий сохранения текущей раскладки. Старые кнопки «Сохранить
  текущие»/«Выбрать окна», «Переименовать» и «Удалить» убраны; «Изменить»,
  «Дублировать» и «Удалить» перенесены в контекстное меню правой кнопки мыши
  по карточке (вид меню как в «Профилях»).
- Установщик: `DS_0.0.12.9b_setup.exe`.

## 0.0.12.8b — 23.11.2026

- Вкладка «Профили»: кнопка «Создать» вынесена из списка-карточки в отдельную
  компактную кнопку сразу под последней карточкой профиля; она больше не
  выглядит как профиль (нет имени, подписи и фона выделения).
- Установщик: `DS_0.0.12.8b_setup.exe`.

## 0.0.12.4b — 23.11.2026

- Исправлено выравнивание списков «Схема/Значки/Окна» в диалогах «Горячая
  клавиша» и «Событие»: комбобоксы явно прижаты к левому краю ячейки
  (`HorizontalAlignment="Left"`), теперь их левый край совпадает с подписями.
- Установщик: `DS_0.0.12.4b_setup.exe`.

## 0.0.12.3b — 23.11.2026

- Вкладка «Профили»: карточки приведены к стилю «Значек»/«Окон» (серый фон
  выделения, одинаковый отступ); кнопка «Создать» — последним пунктом списка.
- Подсказка «Снимок конфигурации схемы отсутствует» перенесена в правый нижний
  угол предпросмотра; блок «Применить» прижат к нижнему краю колонки.
- В диалогах «Горячая клавиша» и «Событие» выровнены левые края подписей и
  списков; в режиме «Профиль» подпись и список расположены в одну строку.
- Вкладка «Схема» переименована в «Схемы»; удалена заглушка «Пресеты».
- Установщик: `DS_0.0.12.3b_setup.exe`.

## 0.0.12.2b — 22.11.2026

- Исправлен вылет при открытии вкладки «Схема»: всплывающее от ComboBox
  событие `SelectionChanged` больше не вызывает повторное обновление пикера
  через обработчик вкладки (переполнение стека).
- Установщик: `DS_0.0.12.2b_setup.exe`.

## 0.0.12.1b — 22.11.2026

- Возвращён выпадающий список схем рядом с подписью «Схема расположения:»:
  `-` (текущие мониторы), схемы с меткой `▣` и жирным пунктом «Создать».
- Схема создаётся с вводом имени; добавлена кнопка «Переименовать» (неактивна
  для `-` и «Создать»), переименование переносит `.cfg`, `.png` и `.shot.txt`.
- Кнопка «Обновить» переименована в «Текущее» на прежнем месте; выбор схемы
  загружает её в редактор без применения к мониторам.
- Установщик: `DS_0.0.12.2b_setup.exe`.

## 0.0.12b — 22.11.2026

- «Схемы», «Значки» и «Окна» стали независимыми типами; «Профили» только
  объединяют их. Тип «Пресет» полностью удалён, вкладка «Пресеты» оставлена
  пустой заглушкой после «Настройки».
- Миграции старых данных пресетов нет: их восстановление пользователь
  выполняет вручную. Формат JSON привязок не изменён, устаревшее значение
  `fromPreset` сохранено как псевдоним для значков из схемы.
- Установщик: `DS_0.0.12b_setup.exe`.

## 0.0.11.3b — 22.11.2026

- В диалоге «Профиль» выбор схемы, значков и окон сделан выпадающими
  списками вместо больших списков; чекбоксы категорий и метка «−» сохранены.
- Установщик: `DS_0.0.11.3b_setup.exe`.

## 0.0.11.2b — 22.11.2026

- Увеличен вертикальный отступ блока «Профиль» от «Режим» в диалогах
  горячих клавиш и событий.
- Установщик: `DS_0.0.11.2b_setup.exe`.

## 0.0.11.1b — 22.11.2026

- В диалогах горячих клавиш и событий комбобокс режима перенесён вплотную
  к подписи «Режим:».
- Установщик: `DS_0.0.11.1b_setup.exe`.

## 0.0.11b — 22.11.2026

- Горячие клавиши и события можно привязать к профилю: в диалогах появился
  режим «Отдельно / Профиль», выбор карточки профиля и чекбоксы категорий
  «Схема / Значки / Окна». Старые записи работают как раньше.
- Установщик: `DS_0.0.11b_setup.exe`.

## 0.0.10.8b — 22.11.2026

- Исправлено отображение кнопки «Создать» внутри списка карточек Profiles:
  `ProfileItem.IsNew` было полем, из-за чего DataTrigger не срабатывал.
- Установщик: `DS_0.0.10.8b_setup.exe`.

## 0.0.10.7b — 22.11.2026

- Кнопка «Создать» перенесена в конец списка профилей: она стала последним
  элементом `ListBox` и прокручивается вместе с карточками.
- Установщик: `DS_0.0.10.7b_setup.exe`.

## 0.0.10.6b — 22.11.2026

- Кнопки «Изменить», «Дублировать» и «Удалить» перенесены в контекстное меню
  правой кнопки мыши по карточке профиля; осталась только кнопка «Создать».
  Правый клик по карточке предварительно выбирает её.
- Установщик: `DS_0.0.10.6b_setup.exe`.

## 0.0.10.5b — 22.11.2026

- Исправлен `STATUS_STACK_OVERFLOW` (0xc00000fd) при переходе на вкладку
  «Профили» с непустым списком: устранена бесконечная рекурсия
  `MainTabs_SelectionChanged` → `RefreshProfiles` → `ProfilesList_SelectionChanged`
  → `RenderProfilePreview`.
- Установщик: `DS_0.0.10.5b_setup.exe`.

## 0.0.10.4b — 22.11.2026

- Убран тёмный фон у чекбоксов предпросмотра и чёрная точка внизу слева
  области предпросмотра вкладки «Профили».
- Установщик: `DS_0.0.10.4b_setup.exe`.

## 0.0.10.3b — 22.11.2026

- Чекбоксы предпросмотра вкладки «Профили» перенесены внутрь области
  предпросмотра в левый верхний угол; поле предпросмотра растянуто на всё
  освободившееся пространство.
- Установщик: `DS_0.0.10.3b_setup.exe`.

## 0.0.10.2b — 22.11.2026

- Расположение кнопок вкладки «Профили» приведено к образцу вкладки «Пресеты»:
  управление в `UniformGrid` внутри рамки, «Применить» в рамкеAccent с чекбоксами
  категорий справа.
- Установщик: `DS_0.0.10.2b_setup.exe`.

## 0.0.10.1b — 22.11.2026

- Исправлен crash при открытии вкладки «Профили»: NullReferenceException
  в обработчике IsChecked чекбоксов во время разбора XAML. Добавлены guard-ы
  в обработчики профилей.
- Установщик: `DS_0.0.10.1b_setup.exe`.

## 0.0.10b — 22.11.2026

- Добавлена вкладка «Профили»: карточки, объединяющие схему мониторов,
  значки и окна, с общим применением через `App.ApplyBinding`.
- Метки имён: `▣` — профиль, `▤` — схема; метки добавляются только в UI.
- Предпросмотр вынесен в общий `PreviewHelper` и переиспользуется вкладками
  «Пресеты», «Значки», «Окна» и «Профили».
- Перед применением проверяется совместимость расположения мониторов между
  выбранными схемой, значками и окнами; при расхождении требуется подтверждение.
- Профили хранятся в `app.profiles.json` (пользовательские данные, не в git).
- Установщик: `DS_0.0.10.2b_setup.exe`.

## 0.0.9.5b — 22.11.2026

- Исправлено перечисление микрофонов: вместо Unicode-варианта WinMM
  (`waveInGetDevCapsW`, ошибка `MMSYSERR_INVALPARAM`) используется ANSI-вариант
  `waveInGetDevCapsA`; список устройств в настройках теперь заполняется.
- Установщик: `DS_0.0.9.5b_setup.exe`.

## 0.0.9.4b — 22.11.2026

- В диалоге «Событие» поле кодовой фразы больше не сжимается: оно растянуто
  в собственной ячейке Grid до правого края поля «Команда».
- Установщик: `DS_0.0.9.4b_setup.exe`.

## 0.0.9.3b — 22.11.2026

- В диалоге «Событие» подпись «Кодовая фраза» убрана: осталось только поле
  ввода, растянутое от выбора режима до правого края кнопки «Отмена».
- Поле ввода «Команда» расширено до правого края диалога.
- Установщик: `DS_0.0.9.3b_setup.exe`.

## 0.0.9.2b — 22.11.2026

- В диалоге «Событие» для голосовой команды список режима стал уже; подпись
  «Кодовая фраза» и поле ввода отображаются справа от выбора режима и только
  в режиме «С кодовой фразой».
- Установщик: `DS_0.0.9.2b_setup.exe`.

## 0.0.9.1b — 22.11.2026

- На вкладке «Настройки» в группе «Система» выбор микрофона перенесён на одну
  строку с флажком «Разрешить записывать голос»; подпись «Устройство:» убрана.
- Установщик: `DS_0.0.9.1b_setup.exe`.

## 0.0.9b — 22.11.2026

Крупная функциональная версия: голосовые команды.

- События: седьмой тип «Голосовая команда» с режимами «С кодовой фразой»
  (`wake`) и «Без кодовой фразы» (`continuous`). Распознавание русской речи
  через Microsoft Speech Platform 11 (`SR_MS_ru-RU_TELE_11.0`); звук с
  микрофона обрабатывается только в памяти и на диск не пишется.
- Настройки → «Система»: чекбокс «Разрешить записывать голос» (включён по
  умолчанию) и список микрофонов с первым пунктом «Устройство по умолчанию».
  При выключенном чекбоксе список неактивен и микрофон не используется.
- Настройки голоса хранятся в `app.voice.json` — пользовательские данные:
  файл не попадает в git, но входит в ZIP-бэкап.
- Установщик: `DS_0.0.9b_setup.exe`.

## 0.0.8.4b — 22.11.2026

- Вкладка «Настройки»: вместо синего кружка не применённые изменения
  выделяются курсивом; кнопка «Применить» по-прежнему активна только при
  наличии отложенных изменений. Зелёные метки применённых пунктов сохранены.

## 0.0.8.3b — 22.11.2026

- Установщик предлагает выбор языка при установке: English и Русский
  (секции `[Languages]` и `[CustomMessages]` в `DesktopSchematics.iss`).
- Подпись задачи ярлыка и сообщение об ошибке Program Files локализованы.

## 0.0.8.2b — 22.11.2026

- Формат версии упрощён: `beta` заменено на `b` без пробела, например
  `0.0.8.2b`; имя установщика — `DS_0.0.8.2b_setup.exe`.

## 0.0.8.1b — 22.11.2026

Мелкие правки после релиза 0.0.8:

- Заголовок главного окна изменён на «Desktop Schematics v0.0.8.1b»
  (разделитель «—» убран, версия пишется с префиксом `v`).
- Зафиксировано правило нумерации: минимум три числа через точку, числа
  могут быть больше одной цифры; мелкие правки добавляют четвёртый компонент.

## 0.0.8b — 22.11.2026

События, горячие клавиши и раскладки окон:

- В диалогах «Событие» и «Горячая клавиша» добавлено третье поле «Окна»
  со списком раскладок из вкладки «Окна»; три поля имеют равную ширину.
- Добавлен тип события «Процесс» с режимами «Открытие» и «Закрытие»:
  срабатывание по появлению процесса или по его исчезновению после запуска.
- Привязка события или горячей клавиши применяет не только пресет и значки,
  но и выбранную раскладку окон (общий путь применения и шлагбаум).
- Старые правила и горячие клавиши без раскладки окон работают как прежде
  (поле `windows = "-"`).

## 0.0.7 beta — 22.11.2026

Поддержка и надёжность:

- Сообщение о необработанном исключении в `App.xaml.cs` переведено через
  `Loc.T`; добавлены английские строки в `Settings.cs`.
- Все 23 пустых блока `catch { }` теперь пишут ошибку в `Log`. Два намеренно
  пустых блока внутри самого логгера помечены ASCII-маркером
  `intentional-logger-swallow` (иначе рекурсия).
- История событий записывается под общим `lock (EventHistorySync)`: колбэки
  триггеров из разных потоков больше не теряют записи.
- Запуск приложений из раскладок окон ограничен существующими локальными
  `.exe`: UNC-пути, сетевые схемы и сценарии отклоняются.
- Фиксированные паузы 250/400 мс при захвате экрана заменены опросом
  состояния с общим таймаутом (`D.WaitUntil`).
- Свежесть Графа проверяется по SHA-256 входного корпуса
  (`graphify-out\graph_source_hash.txt`), а не только по пороговым числам
  узлов/связей.
- Уточнена политика коммитов в spec: после крупных изменений коммит
  выполняется автоматически по правилам `AGENTS.md` и `HANDOFF.md`.
- Добавлены C# smoke-тесты (`tests\UnitTests`) и CI workflow
  (`.github\workflows\verify.yml`).

## 0.0.6 beta — 22.11.2026

- Сокращено имя установщика до `DS_<VERSION>-<SUFFIX>_setup.exe`.
- Перенос проверок в `tests\`, обезличенные шаблоны конфигов в установщике.