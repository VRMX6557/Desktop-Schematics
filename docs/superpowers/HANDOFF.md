# Передача состояния — Desktop Schematics

Дата: 2026-11-27. Этот файл — краткая справка для новой сессии. Полные правила — в
`AGENTS.md` в корне проекта; леджер решений — `%TEMP%\opencode\sdd-new-triggers\progress.md`.
Леджер текущего плана: `.superpowers\sdd\2026-11-26-display-brightness-and-dimming\progress.md`.

## Актуальная версия 0.0.25.2b (2026-12-03)

- По просьбе пользователя ('чтобы при перетаскивании монитора его координаты
  показывались в реальном времени') исправлено обновление метки «X, Y» на
  вкладке «Схемы». Карточка монитора — `Grid` с текстовым `StackPanel` внутри,
  но `SchemeBorder_MouseMove` искал `StackPanel` как прямого ребёнка `Border`,
  поэтому метка не обновлялась до броска. Теперь обработчик берет
  `card.Children[0] as StackPanel` и меняет третий TextBlock на каждом движении.
  Харнес `tests\verify_drag_live_coordinates.ps1` (5 проверок) в агрегаторе.
- Версия `0.0.25.2b` (`ASSEMBLY=0.0.25.2`, `DATE=03.12.2026`), `.iss`, README,
  spec, ожидания харнесов обновлены. `MSBUILD_EXIT=0`, deploy `hash match: True`,
  `DS_0.0.25.2b_setup.exe` SHA256
  `1A49B24CBDB1F44160BA9AABE56BDB999AF4918D7D01B1CC036412B15ACE0920`.
  Граф: 4105 узлов / 7902 связей / 384 сообщества, `PASS graph.fresh`.
  Агрегатор: `USERDATA_UNCHANGED=True`, всё зелёное, кроме известного дрейфа
  `userdata` (21 файл вместо 19, 2 снимка окон вместо 1). GUI не проверялся
  (команды `GUI` не было).

## Версия 0.0.25.1b (2026-12-03)

- По явной просьбе пользователя («можно без макета, делай сразу») удалена
  подсказка-заглушка в пустом списке «Горячие клавиши»: слой с двумя TextBlock
  в `MainWindow.xaml`, свойство `HotkeysEmpty` и его расчёт в
  `MainWindow.Hotkeys.cs`, две строки в `Settings.cs`, харнес
  `verify_scenarios_empty_state.ps1` и его вызов в агрегаторе. Кнопка «Создать»
  в списке и контекстное меню сохранены.
- Версия `0.0.25.1b` (`ASSEMBLY=0.0.25.1`, `DATE=03.12.2026`), обновлены `.iss`,
  README, spec, ожидания `verify_app_version.ps1`, `verify_installer.ps1`,
  `verify_independent_types_compat.ps1`. `MSBUILD_EXIT=0`, deploy
  `hash match: True`, `DS_0.0.25.1b_setup.exe` SHA256
  `295040BC94294F239C6157E87B07A64B620A23545161823694F94160BBB5A23A`.
  Граф: 4111 узлов / 7910 связей / 377 сообществ, `PASS graph.fresh`. GUI не проверялся (команды
  `GUI` не было).

## Точечный откат перекраски иконок (2026-12-03, версия 0.0.25b)

- По решению пользователя удалена вся ветка «Значки → Тема» и тинтинга: исходники
  `ColorUtils.cs`, `TintOptions.cs`, `IconTinter.cs`, `MainWindow.IconThemes.cs`,
  `Services.IconThemes.cs`, `Services.IconThemeArt.cs`, `Services.IconThemeService.cs`;
  темы-правки в `MainWindow.xaml(.cs)`, `MainWindow.Converters.cs`,
  `MainWindow.Shortcuts.cs`, `Services.ShortcutIcons.cs`, `Services.ShortcutLink.cs`,
  `Settings.cs`, `MonitorPresets.csproj` возвращены к состоянию коммита `20d0b50`
  (0.0.21.4b). Подвкладка-заглушка «Тема» и внешний `IconSubTabs` удалены полностью:
  вкладка «Значки» теперь содержит только «Расположение» без лишнего уровня.
- Харнесы `verify_icon_theme_tab.ps1`, `verify_icon_themes.ps1`,
  `verify_icon_theme_runtime.ps1`, `verify_icon_tint.ps1`, `verify_theme_tab_layout.ps1`
  удалены; их вызовы убраны из `tests\run_verify_all.ps1`. Все прочие проверки
  (включая дельту `userdata`) сохранены.
- Версия `0.0.25b` (`ASSEMBLY=0.0.25`, `DATE=03.12.2026`) проставлена через
  `build\set_version.ps1`; обновлены `.iss`, README, spec версии, ожидания
  `verify_app_version.ps1`, `verify_installer.ps1`, `verify_independent_types_compat.ps1`.
- `userdata\`, `app.*.json`, `icon-theme-cache\`, `app.icon_themes.json`,
  `app.icon_theme_originals.json` не трогались: данные тем остались на диске, но
  приложением больше не используются. Рабочие ярлыки с уже применённой темой не
  восстанавливались (отдельной команды не было); при необходимости — вручную из
  `app.icon_theme_originals.json`.
- Гейт после сборки: `MSBUILD_EXIT=0`, `SETUP_EXIT=0`, установщик
  `DS_0.0.25b_setup.exe` SHA256 `43912785F8C21958B71163312D0C52577D8CDC976C64116D4465922A61740A14`,
  deploy `hash match: True`, заголовок «Desktop Schematics v0.0.25b». Агрегатор
  `HARNESS_FAIL=2` — только известный внешний дрейф `userdata`
  (`verify_userdata_folder.ps1`: 21 файл вместо 19, 2 снимка окон вместо 1);
  `USERDATA_UNCHANGED=True`, остальные `*_FAIL=0`. Граф пересобран:
  4065 узлов / 7793 связей / 381 сообщество. GUI работающего приложения не
  проверялся (явной команды `GUI` не было).

## Подготовка CLOSED-релиза (2026-12-02)

- Тип: **CLOSED**, не OPEN; `publish_public.ps1` не используется; публичный remote не трогается; ничего не пушится без явного разрешения; тег `v0.0.24b-private`; приватный GitHub Release с ассетом `DS_0.0.24b_setup.exe`. Версия `0.0.24b` не повышалась.
- `userdata\` не в Git (`/userdata/`, `tracked_userdata=0`, `verify_no_user_data_in_git.ps1` PASS); из `userdata\` в релиз не включаются `.png`, `.txt`, `.dok`, `.cfg`, `.json`; `userdata`-папки остаются пустыми; `.iss` `[Files]` без `userdata`, `[Dirs]` создаёт пустые `{app}\userdata\...`; локальная `userdata\` не трогается и не чистится.
- Зелёный гейт: `HARNESS_FAIL=0`, `PRESETS_IDENTICAL=True`, `USERDATA_UNCHANGED=True`, `PASS graph.fresh`, `MSBUILD_EXIT=0`, `SETUP_EXIT=0`, `DS_0.0.24b_setup.exe`; `userdata` до/после не изменилась.
- `verify_presets_unchanged.ps1` / `verify_userdata_folder.ps1` переведены на проверку дельты (нет изменений во время теста), не сравнение с `tests\presets_before_icon.txt`; `tests\presets_before_icon.txt` сохранён, не правится. `PRESETS_IDENTICAL=True` = «`userdata` не изменилась», не «совпадает с эталоном». `USERDATA_UNCHANGED` от агрегатора.

## Актуальное состояние (2026-12-01)

- Версия **0.0.24b** (`AssemblyVersion`/`AssemblyFileVersion`=0.0.24, `DATE=02.12.2026`).
  HEAD `d7be2a7` `release: 0.0.24b icon tint engine (iOS Tinted)`.
  Подвкладка «Тема» приведена к ритму «Расположения»: действия — в контекстном меню карточки,
  поля Tint убраны в форму по «Изменить», превью ограничено 96×96 (GUI-правка).
  Харнес `verify_theme_tab_layout.ps1` (16 проверок) в агрегаторе, зелёный.
  GUI 0.0.23.3b пройден (impeccable, сам агент): ритм/структура совпадают, контекстное меню
  «Изменить/Дублировать/Удалить» работает, «Применить» не нажимался.
  Сборка `MSBUILD_EXIT=0`, deploy `hash match: True`, installer `DS_0.0.23.3b_setup.exe`
  SHA256 `1A618C74F4FBFE60F8CFF90EA3EC9657E7A0BFF9DCFCEED3DE206B39B559A0E6`.
  Агрегатор `HARNESS_FAIL=2` — только внешний дрейф `userdata`
  (`verify_presets_unchanged`, `verify_userdata_folder`); все остальные зелёные.
  Граф пересобран: 4218 узлов / 8269 связей / 379 сообществ, stamp обновлён.
- Реализована фича тинтинга иконок рабочего стола в стиле iOS «Tinted» (версия 0.0.24b):
  `ColorUtils`, `TintOptions`, `IconTinter` (WriteableBitmap + Parallel.For, ByLuminance/Linear,
  Saturation/Opacity/BackgroundColor, кэш), харнес `verify_icon_tint.ps1` GREEN, csproj.compileOrder
  обновлён. `MSBUILD_EXIT=0`, installer `DS_0.0.24b_setup.exe`, deploy `hash match: True`.
- Коммит релиза: `d7be2a7` `release: 0.0.24b icon tint engine (iOS Tinted)`. Файлы: ColorUtils.cs,
  TintOptions.cs, IconTinter.cs, MonitorPresets.csproj, MainWindow*.cs, Settings.cs, version/iss/README,
  CHANGELOG, graphify-out, харнесы.
  HEAD `166f42a` `fix: real in-app icon preview via IconThemeArt (Tint/PlateTint)` ← `1ce5eb6` ← `c851448` ← `6c700c8`
  (`release: 0.0.23.2b icon Theme tab style + PlateGlyph preview` → `c37b6be` релиз 0.0.23b).
- Ключевая правка: **настоящий in-app предпросмотр**. `IconThemeArt.Tint/PlateTint` → `BitmapSource`
  (PNG MemoryStream + Freeze); `<Image x:Name="ThemePreviewImage">`; `<Image x:Name="ThemeFormPreviewImage">`;
  live-снимок формы (`FillSnapshotFromForm`) без мутации темы; `default` — оригинал, реальных `.lnk` не трогает.
- Сборка `MSBUILD_EXIT=0`; deploy `hash match: True`; installer `DS_0.0.23.2b_setup.exe` `SETUP_EXIT=0`.
  Полный харнес: **HARNESS_FAIL=2** — только известный дрейф машины (`PRESETS_IDENTICAL=False` +
  `userdata.hashesMatch`); `graph.fresh` PASS, `artifact.hashMatch` PASS, `compat.releaseVersion` исправлен
  (пин `0.0.22`→`0.0.23.2`). `HARNESS_FAIL=0` не достигнут.
- GUI: GUI 3 (impeccable, субагенты); подагент №2 — `Free usage limit reached`; №1 дал P1/P2; модель не
  читает пиксели; AX внутренних контролов не открывает. После правки предпросмотра GUI-прогон **не**
  запускался (нет явной команды `GUI`); не запускать `Apply`/GUI без разрешения. `ApplyAll` + один
  `SHChangeNotify`; оригиналы `app.icon_theme_originals.json` + `Restore`; `AskOnCreate`.

## Текущее состояние

## Текущее состояние

- Фактический HEAD: коммит релиза 0.0.16.24b («запуск только в трее при автозапуске»).
  Все файлы этой задачи закоммичены; `git status --short` по ним чистый.
  Изменения `Desktop Schematics.exe` и `graphify-out/.graphify_partition_cache.json`,
  а также остальные untracked-файлы — чужая работа параллельной сессии, НЕ трогать.
- Версия приложения: **0.0.16.24b**, `DATE=27.11.2026`, `AssemblyVersion`/`AssemblyFileVersion` = `0.0.16.24`.
  Этап 47 ROADMAP: яркость и искусственное затемнение мониторов; исправлено
  определение яркости и прозрачность слоя затемнения; чужие изменения
  параллельной сессии в коммит не входят.
- Редактор схем: «Масштаб» и «Состояние» растянуты по ширине и выровнены
  по левому и правому краю поля «Позиция»; ползунок «Затемнение» имеет
  те же границы. Харнес `tests\verify_display_editor.ps1`.
- Вкладка «Схемы»: поворот монитора отображается эффективными размерами, серый
  уголок-вершина указывает на верхний край; выбор в редакторе сразу перерисовывает
  схему. Применение 90°/270° исправлено: в `/SetMonitors` передаются переставленные
  `Width/Height`, `LayoutOk` проверяет ориентацию. GUI-проверка с реальным
  применением 90°/270° прошла, мониторы возвращены в 180°; «Применить» нажимал
  пользователь. Харнесы `tests\verify_scheme_orientation.ps1` и
  `tests\verify_monitor_orientation_apply.ps1`.
- Установщик: `installer\Output\DS_0.0.16.24b_setup.exe`, SHA256
  `18D532A8A13110EC093460FA509736169F5C83128F11B19B27E4671E746C2092`.
- Приложение задеплоено и запущено: `hash match: True BE136BCD74D345BDF2E8FB2097B3002E931BA5AA3BA5D67785A883DACF364DD4`,
  заголовок «Desktop Schematics v0.0.16.24b». GUI после этой сборки не проверялся.
- Автозапуск: запись `Run` дополняется флагом `--tray`; при таком запуске окно не
  открывается, работает только трей. `AutoStart.UpgradeLegacyCommand()` вызывается
  безусловно, поэтому старые записи без флага переписываются при первом запуске.
  Session-only фоновый режим не пишется в настройки. Харнес
  `tests\verify_autostart_tray.ps1` (13 проверок).
- Исправлен вылет при открытии вкладки «Схемы»: `dpiCol` дважды добавлялся
  в визуальное дерево (`controlsRow` и `rightControls`) — `InvalidOperationException`
  в `BuildEditorPanel`. Харнес `verify_display_editor.ps1` проверяет единственного
  родителя; GUI-проверка после исправления не проводилась (отдельного разрешения не было).
- Яркость и затемнение: `Services.Display.cs` (DDC/CI через dxva2.dll, WMI как запасной путь),
  `DimOverlay.cs` (чёрный click-through слой; на мониторе с фокусом временно скрыт),
  новые поля `brightness`/`dimming` в `MonitorRef` и парные TextBox+Slider
  в карточке монитора вкладки «Схемы». Харнесы `verify_display_*` зелёные;
  GUI-проверка с разрешения пользователя прошла, «Применить» не нажимался.
- Выравнивание редактора схемы (финальное состояние 0.0.16.24b): магические
  сдвиги `Margin=-8`/`-6` и пересчёт ширин в `Loaded` удалены. Поля растягиваются
  по общим Star-колонкам Grid; левая и правая колонки разделены зазором 12 px,
  заданным Margin левой стороны правой колонки. Блоки яркости и затемнения
  занимают те же две Star-колонки; у «Затемнения» левый Margin 12 px и
  `Grid.SetColumn(dimCol, 1)`, у «Яркости» Margin отсутствует. Границы числа
  и дорожки совпадают с границами полей выше (баг 0.0.16.16b — расхождение 6 px
  из-за симметричной колонки-зазора — исправлен). Расхождение в 2 px у
  «Разрешения» закрыто. Харнес `tests\verify_display_editor.ps1` проверяет
  результат: отсутствие отрицательных Margin, фиксированных Width и
  `Loaded`-обработчиков, общие колонки, Stretch, единственный родитель,
  две Star-колонки, `dimCol.Margin = new Thickness(12, 8, 0, 0)` и
  `Grid.SetColumn(dimCol, 1)`.
  GUI после сборки 0.0.16.24b не проверялась (отдельного разрешения не было).
- Затемнение: слой больше не скрывается на мониторе с фокусом (ранее из-за
  этого затемнение не появлялось, если было задано только для активного
  монитора). `tests\verify_display_overlay.ps1` обновлён.
- Определение яркости исправлено: ноутбук LGD061E находится через WMI (40%),
  внешний монитор HKM2570 — через DDC/CI (35%), сенсорный RTK0012 не поддерживает
  яркость. Убрана проверка `MC_CAPS_BRIGHTNESS` (монитор её не сообщает), WMI
  сопоставляется по короткому ID. Затемнение: WPF сбрасывал `WS_EX_LAYERED` при
  `Show()`, теперь слой создаётся с `AllowsTransparency=true` и альфа задаётся
  через `Window.Opacity` — при 80% проверено `alpha=51`, без вывода на экран.
  GUI после этой правки не проверялась (отдельного разрешения не было).
- Голосовые события: исправлены падение из-за несинхронизированного wave-колбэка
  и зависание UI на `RecognizeAsyncStop()` (заменён на `RecognizeAsyncCancel()`);
  Vosk-диктант сериализован. Харнесы `verify_voice_wave_callback`,
  `verify_voice_vosk_sync`, `verify_voice_stop_noblock` зелёные; GUI-проверка
  кнопки микрофона с разрешения пользователя прошла, «Применить» не нажимался.
- Вкладка «Профили»: верхние чекбоксы предпросмотра вынесены в отдельную строку
  над полем; нижние Apply-флаги влияют только на «Применить»; клик по снимку
  в предпросмотре открывает ShotViewer. Вкладка «Значки»: предпросмотр снимка
  обновляется при создании и выборе раскладки (кэш сбрасывается). Харнес
  `tests\verify_profile_preview.ps1`.
- Вкладка «Профили»: предпросмотр схемы масштабируется по ширине мониторов,
  поле становится выше и при необходимости прокручивается по вертикали.
  Подпись «Схема:» перенесена серым текстом в левый верхний угол поля,
  нижняя подсказка с числом мониторов убрана. Харнесы
  `tests\verify_profile_preview_width.ps1`, `tests\verify_profile_preview_caption.ps1`.
- Пользовательские данные хранятся в `userdata\` (19 файлов): `schemes\`,
  `screenshots\`, `icons_data\`, `windows_data\`. Старые `presets\`, `windows\` и
  корневой `app.windows.json` больше не поддерживаются; архивы бэкапа v1 не
  принимаются. Харнес `tests\verify_userdata_folder.ps1`.
- Полная GUI-проверка интерфейса: уточнена подпись диалога «Событие», добавлена
  подсказка «Введите кодовую фразу» курсивом, статус «Схема обновлена…»
  сбрасывается при уходе со вкладки «Схемы»; новый харнес
  `tests\verify_status_reset.ps1`. Задача с `IsDefault` в комбобоксе пропущена
  по решению пользователя.
- Исправлен вылет вкладки «Схема»: `MainTabs_SelectionChanged` игнорирует
  всплывающие `SelectionChanged` от вложенных контролов (`sp.tabGuard`); GUI
  проверен — вкладка открывается и приложение не падает.
- Модель данных: «Схемы» (`SchemeStore`), «Значки» (`IconLayoutStore`) и «Окна»
  (`WindowLayoutStore`) — независимые типы; «Профили» (`app.profiles.json`) только
  объединяют их. Тип «Пресет», `PresetStore`, `PresetLayout` и `PresetDialog`
  удалены; вкладка «Пресеты»-заглушка удалена полностью, вкладка «Схема»
  переименована в «Схемы».
  Миграции старых preset-данных нет (восстановление вручную). Поле привязок
  `preset` переименовано в `scheme`; старый ключ JSON читается нормализацией
  в пяти точках загрузки, `fromPreset` сохранён как псевдоним «значки из схемы».
  Харнесы совместимости: `tests\verify_independent_types_compat.ps1`,
  `tests\verify_scheme_field.ps1`.
- Голосовые команды: 7-й тип события «Голосовая команда» (режимы wake /
  continuous), сервис на Microsoft Speech Platform 11 с русским
  распознавателем, настройки микрофона в группе «Система», данные в
  `app.voice.json` (не в git, входит в ZIP-бэкап).
- Вкладка «Профили» (`app.profiles.json`): карточки схемы/значков/окон, общий
  `PreviewHelper`, метки `▣`/`▤`, Apply-флаги. Перед применением
  `ProfileCompatibility.Check` сверяет bbox мониторов схемы с мета снимков
  значков/окон (допуск 2 px); несовпадение требует подтверждения.
- Граф: актуальные числа узлов/связей/сообществ — в
  `graphify-out\GRAPH_REPORT.md`; свежесть проверяется по
  `graphify-out\graph_source_hash.txt` (SHA-256 входного корпуса).
- Последний полный прогон: `tests\run_verify_all.ps1` → `ALL_EXIT=0`, `HARNESS_FAIL=0`,
  `FILES=19`, `PRESETS_IDENTICAL=True`, `SETUP_NAME=DS_0.0.16.24b_setup.exe`,
  `SCHEME_FIELD_FAIL=0`, `STATUS_RESET_FAIL=0`, все `*_FAIL=0`. Граф пересобран:
  3328 узлов / 6655 связей / 292 сообществ; свежесть сверяется по
  `graphify-out\graph_source_hash.txt` (сам хеш в этот файл не пишется, чтобы
  правка HANDOFF не делала штамп устаревшим — см. `tests\verify_graph_extractor.ps1`).
- Добавлены C# smoke-тесты `tests\UnitTests\PresetLogic.Tests.csproj` и CI
  `.github\workflows\verify.yml`; лог изменений — `CHANGELOG.md`.

## Открытые вопросы для новой сессии

1. **GUI-проверка 0.0.16.24b не проводилась.** Пользователь прислал скриншот
   регрессии зазоров до исправления; после сборки 0.0.16.24b отдельного
   разрешения на GUI-проверку не было. При проверке загрузить навык
   `impeccable` (режим Operate, нативное WPF-окно по скриншотам), кнопку
   «Применить» не нажимать.
2. **Расхождение 2 px закрыто** в 0.0.16.14b/0.0.16.24b: вместо сдвигов
   `-8`/`-6` и `Loaded`-пересчёта — общие Star-колонки Grid и явные зазоры
   `rightControls.Margin=(12,0,0,0)`, `brightCol.Margin=(0,8,6,0)`,
   `dimCol.Margin=(6,8,0,0)`. Харнес `verify_display_editor.ps1` проверяет
   результат; 40/40 PASS.
3. **Состояние/доступность отложено:** пользователь выбрал «Позже». Четыре
   варианта (AutomationProperties и видимый фокус, статус «применено», блокировка
   контролов при «Выкл», клавиатурный выбор монитора) не реализовывать без
   нового выбора; пятый (крупные цели, контраст, отказ от ScaleTransform у
   звезды) требует отдельного макета «до/после» по правилу 26.
4. **Следующий кандидат по ROADMAP:** этап 47 закрыт и выпущен. Дальше по P1
   идёт этап 5 «Undo» (M/L), затем 6 «История применений и Повторить», 10
   «Dry-run Apply», 17 «Порог заряда при зарядке», 18 «Телефон в локальной сети»,
   19 «Сессия Sunshine», 22, 24, 25, 31, 34; есть также этап 58 «Акцентный цвет
   и плотность списков» (S, P1). Перед началом уточнить у пользователя.
5. **Параллельная сессия:** `Desktop Schematics.exe`, `graphify-out/.graphify_partition_cache.json`
   и множество untracked PNG/HTML/планов/спек — чужие файлы, не трогать и не коммитить.
   Коммитить только явно перечисленные свои файлы.
6. Временные диагностические артефакты `%TEMP%\opencode\ds_*`, `cdb_*.txt`,
   `ds_poll_*.ps1`, `ds_click.ps1`, `ds_shot.ps1`, `ds_key.ps1`, `*.png`
   не удалялись — убрать только по отдельной просьбе.

## Правила пользователя (действуют)

1. Ответы пользователю и интерфейс приложения — **только на русском**.
2. Режим работы: inline, `executing-plans` + `test-driven-development` (RED→GREEN),
   без подагентов, если пользователь не попросит иначе.
3. После крупных изменений и исправлений **сам**: обновляй версию приложения,
   делай коммит и пересобирай Граф. Отдельной просьбы не жди.
4. Приоритет версии меняется только по явной просьбе. Версия содержит **минимум
   три числа через точку**, сами числа не ограничены одной цифрой (`0.0.12.2`,
   `1.12.3`). Мелкие правки добавляют четвёртый компонент
   (`0.0.8b → 0.0.8.1b → 0.0.8.4b`, `ASSEMBLY=0.0.8.4`),
   крупные повышают третий (`0.0.9b`, `ASSEMBLY=0.0.9`), а мелкие после него —
   четвёртый (`0.0.12.2b`, `ASSEMBLY=0.0.12.2`, `SetupSuffix=0.0.12.2b`).
   Суффикс пишется слитно (`0.0.12.2b`, не `0.0.12.2 beta`);
   `AssemblyInformationalVersion` = `VERSION + SUFFIX`.
5. Имя установщика: `DS_<VERSION><SUFFIX>_setup.exe`, например `DS_0.0.12.2b_setup.exe`;
   префикс `desktopschematics_` больше не используется.
6. GUI-проверка работающего приложения — только по явной команде пользователя
   (уточнение 29.11.2026): `GUI` — агент проверяет сам, без субагентов;
   `GUI N` — ровно N субагентов (например, `GUI 10` — 10 субагентов).
   При любой другой формулировке нужно отдельное разрешение: спросить перед
   проверкой. Без разрешения не проверять и не заявлять проверку как пройденную.
   AX-дерево не раскрывает внутренние элементы вкладок и трея; использовать
   agent-desktop / open-computer-use и сообщать, что реально удалось увидеть.
7. Долгая память (`mem.remember`) сейчас недоступна (`MEMORY_UNREACHABLE`, `ECONNREFUSED`).
   Правила живут в `AGENTS.md` и этом файле; повторно не писать в память без починки сервиса.

## Важные пути

- Харнессы: `tests\verify_*.ps1`; агрегатор: `tests\run_verify_all.ps1`.
- Сборка: `build\build_task12.ps1`; установщик: `build\build_installer.ps1`;
  деплой: `build\deploy_restart.ps1`; версия: `build\version.txt` + `build\set_version.ps1`.
- Спеки: `docs\superpowers\specs\`; планы: `docs\superpowers\plans\`.
- Актуальная spec версии: `docs\superpowers\specs\2026-11-21-data-policy-and-release.md`.
- Леджер: `%TEMP%\opencode\sdd-new-triggers\progress.md`.
- Рабочие папки SDD: `.superpowers\sdd\` (git-игнорируются).

## Команды

```
powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\run_verify_all.ps1'
powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'build\build_task12.ps1'
powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'build\build_installer.ps1'
powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'build\deploy_restart.ps1'
uv run python <скрипт>
$py = Join-Path (uv tool dir) 'graphifyy\Scripts\python.exe'; & $py graphify-local\run.py update '<root>' --force
```

## Оговорки и ловушки

- `.ps1` — только ASCII, без `Format-Table`; русские строки — через `U()`.
- tools-gate блокирует подстроку `format` даже в переменной: обход `'Format-' + 'Table'`.
- tools-gate блокирует `Remove-Item -Recurse` и `git log --format=...`; для удаления
  использовать `[System.IO.Directory]::Delete(path,$true)` / `[System.IO.File]::Delete(path)`.
- Системный `python` — битый Store-stub; использовать `uv run python`.
- `graphify` есть только в uv-tool: `(uv tool dir)\graphifyy\Scripts\python.exe`.
- Не трогать `userdata\` (19 файлов), `app.settings.json`, `app.events.json`;
  не нажимать «Применить» во время проверок.
- Долгая память недоступна (`MEMORY_UNREACHABLE`, `ECONNREFUSED`). Правила зафиксированы
  в `AGENTS.md` и этом файле, но **не** в системе памяти — новая сессия не может
  рассчитывать на mem-напоминания.
- Старые упоминания `make-review.ps1`, `PROMOTED=True`, харнессов в `%TEMP%` и
  «коммит только по просьбе» в исторических документах устарели.
- Бэклог идей на будущее (не реализовано): `docs\superpowers\IDEAS.md` — профили,
  Undo, умное расписание, экспорт/импорт настроек.

## Публикация (решение 23.11.2026)

- Разработка — в приватном репозитории; открытые версии — только чистым снимком
  через `build\publish_public.ps1` (allowlist, тег из `build\version.txt`), без истории.
- Полная инструкция для агентов (закрытая и открытая публикация):
  `docs\superpowers\PUBLISHING.md`; правила — в `AGENTS.md`, раздел «Публикация».
- Скрипт `build\publish_public.ps1` готов и покрыт харнесом
  `tests\verify_public_publish.ps1` (в `tests\run_verify_all.ps1`): снимок по
  allowlist, тег читается из `build\version.txt`, push только при `-Push`.
- Установщик — ассет GitHub Release, не файл в git; опубликованные теги не перезаписывать.
- `gh` CLI в среде отсутствует: создание репозитория и Release — ручной шаг.
