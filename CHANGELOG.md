# История изменений

## 0.3.5b - 30.12.2026

- В «Настройки → Внешний вид» — выбор акцентного цвета (6 вариантов) и плотности списков «Компактно / Просторно»; предпросмотр акцента справа в карточке.
- У применённой записи в списках профилей, схем, значков и окон — круглая метка с галочкой «Применено сейчас».
- На иконке в трее — цветная точка текущего профиля или схемы, в подсказке — время применения.
- В строке состояния — текущий профиль или схема и время последнего применения; включается настройкой «Показывать строку состояния».
- Установщик DS_0.3.5b_setup.exe.

## 0.3.4b - 30.12.2026

- Индикатор «Применяю…» в строке состояния во время применения.
- Режим «Только чтение»: защита от случайных изменений записей.
- Пауза автоматизации из меню трея.
- Гостевой профиль/схема: правый клик по пункту в меню трея — выбор времени с автооткатом.
- На карточках схемы — разрешение, частота и ориентация монитора; бейдж порта подключения.
- «Проверить все схемы» в меню списка схем: метки ✓/⚠/✕ без применения.
- Метка конфликта горячей клавиши, занятой другой программой.
- Поддержка 4 и более мониторов.
- Установщик DS_0.3.4b_setup.exe.


## 0.3.4b - 30.12.2026 - Этапы 30, 31, 34 (V2), 35, 41, 45, 67, 68, 70

- **Этап 31 (V1):** индикатор «Применяю…» в строке состояния (неопределённый прогресс + текст действия) на время применения; `ApplyProgress.cs`, событие `Changed`, очистка в `EndApply` (включая ошибки).
- **Этап 34 (V2):** метка конфликта в списке горячих клавиш — `HotkeyManager` помнит не зарегистрированные Windows комбинации (`IsConflict`), карточка показывает бейдж «занято»; снимается после успешной перерегистрации.
- **Этап 41:** режим «только чтение» — чекбокс в «Настройках» (`AppUiSettings.ReadOnly`), пилюля «Только чтение» в строке состояния, единая блокировка `ReadOnlyGuard` в хранилищах схем/профилей/значков/окон/горячих клавиш/событий; применение и автоматизация не блокируются. В демо-режиме переключатель работает только в памяти.
- **Этап 30:** пауза автоматизации — подменю в меню трея («15 минут», «30 минут», «До снятия вручную», «Снять паузу»), `AutomationPause` с таймером (в памяти), пропуск событий и горячих клавиш с записью в лог, пилюля «Автоматизация на паузе · до …» в строке состояния; ручное применение работает.
- **Этап 35 — проверено:** жёсткого ограничения на 3 монитора нет; перечисление, `.cfg`, редактор, рендер, демо-режим, профили, значки/окна и события работают с 4+ мониторами. Харнес `verify_stage35_multi_monitor.ps1`.
- **Этап 45 (V2):** на карточках `SchemeCanvas` — пилюли разрешения, частоты (Гц) и ориентации (90°/180°/270°); без дублирующей плашки «основной» (остаётся ★). DPI-процент не выводится (этап 126).
- **Этап 70 (V1):** бейдж порта подключения в левом нижнем углу карточки (`WmiMonitorConnectionParams`, `MonitorPort`, неизвестный — без бейджа), подсказка «Порт: …».
- **Этап 67 (V2):** пункт «Проверить все схемы» в контекстном меню выпадающего списка схем; метки ✓/⚠/✕ и причина в пунктах списка (`DryRunPlan.CheckAllSchemes`), итог в строке состояния; ничего не применяется.
- **Этап 68 (V1):** гостевой профиль/схема из трея: ЛКМ — обычное применение, ПКМ — выбор времени (30 минут / 1 час / 2 часа / До выхода из системы); `GuestMode.cs` (снимок до, автооткат по таймеру/выходу, «Вернуть сейчас» в строке состояния и трее), снимок не портит стек Undo (`UndoStore.RestoreCapture`).
- **Версия и установщик.** `0.3.4b`, `ASSEMBLY=0.3.4`, `DATE=30.12.2026`; установщик `DS_0.3.4b_setup.exe` (SHA256 `6AACB3F7A3B4A171FF6FE495575EEDBFF79546D4998A224F65A4769164313C0D`).
- **Проверки.** Харнесы `verify_stage30_automation_pause.ps1`, `verify_stage31_apply_progress.ps1`, `verify_stage34_hotkey_conflicts.ps1`, `verify_stage35_multi_monitor.ps1`, `verify_stage41_readonly.ps1`, `verify_stage45_monitor_specs.ps1`, `verify_stage67_batch_scheme_check.ps1`, `verify_stage68_guest_mode.ps1`, `verify_stage70_monitor_ports.ps1`; `MSBUILD_EXIT=0`, `run_verify_ci.ps1 HARNESS_FAIL=0`, деплой `hash match: True`. GUI: в окне «Схемы» видны пилюли характеристик и бейджи портов (eDP/DP); в тестовом режиме проверены «Только чтение», «Показать план», Undo.
- **Релиз.** Опубликованы CLOSED `v0.3.4b-private` (https://github.com/VRMX6557/Desktop-Schematics-private/releases/tag/v0.3.4b-private) и OPEN `v0.3.4b` (https://github.com/VRMX6557/Desktop-Schematics/releases/tag/v0.3.4b) с установщиком `DS_0.3.4b_setup.exe`.

## 0.3.3b - 29.12.2026 - Этап 10: Dry-run Apply («Показать план»)

- **Пункт «Показать план» в меню ПКМ** у профилей, схем, значков и окон. Открывает диалог V1 «План применения»: что будет применено (схема/мониторы, значки, окна, предпроверка) без реального изменения, шлагбаума и снимка Undo (`DryRunPlan.cs`). Отдельная кнопка на панели не добавлялась (решение пользователя).
- **Планы и макеты следующих этапов:** 31 (индикатор «Применяю…»), 34 (конфликты горячих клавиш), 41 (режим «только чтение»), 30 (пауза автоматизации) — в `Tools\superpowers\plans\` и `.tmp-mockups\`; статусы в ROADMAP «в процессе», макеты на утверждении.
- **Версия и установщик.** `0.3.3b`, `ASSEMBLY=0.3.3`, `DATE=29.12.2026`; установщик `DS_0.3.3b_setup.exe` (SHA256 `FF7AC244E29251CBCD48CABAA1209222BBCFEFE679DDCA04C2B8F753C06B70FA`).
- **Проверки.** Харнес `verify_stage10_dryrun.ps1`; `MSBUILD_EXIT=0`, `run_verify_ci.ps1 HARNESS_FAIL=0`, деплой `hash match: True`.
- **Релиз.** Опубликованы CLOSED `v0.3.3b-private` (https://github.com/VRMX6557/Desktop-Schematics-private/releases/tag/v0.3.3b-private) и OPEN `v0.3.3b` (https://github.com/VRMX6557/Desktop-Schematics/releases/tag/v0.3.3b) с установщиком `DS_0.3.3b_setup.exe`.

## 0.3.2b - 29.12.2026 - Этапы 5, 6, 74, 76: Undo, история и предпроверка Apply

- **Этап 5 — Undo последних 5 применений.** Перед применением сохраняется снимок текущего состояния (мониторы с геометрией/яркостью/затемнением, значки, окна; в демо-режиме — демо-мониторы) в `app.undo.json` (стек до 5 записей). Кнопка «Отменить: …» возвращает состояние через штатные пути восстановления; новое применение вытесняет самую старую запись. Файл добавлен в `.gitignore` и manifest бэкапа.
- **UI V1 Undo.** Пилюля «Отменить: <действие>» справа в строке состояния; скрыта, пока стек пуст. `Ctrl+Z` работает локально в активном главном окне (не в полях ввода), подсказки про сочетание в интерфейсе нет.
- **Точки захвата.** `App.ApplySchemeInBackground` (профили, трей, горячие клавиши, события, телефон) и прямые кнопки вкладок «Схемы» (обычная/зеркальная ветка), «Значки», «Окна».
- **Этап 6 — «Повторить» в истории событий.** В строке истории вкладки «Сценарии» — кнопка «Повторить» (для записей с данными повтора); повтор вызывает тот же `App.ApplyBinding`, создаёт снимок Undo и не конфликтует с отменой; ошибки в статусе и логе. `EventRecord` расширен обратносовместимо полями `Scheme`, `Icons`, `Windows`, `ApplyBrightness`, `ApplyDimming`, `ApplyLayout`; новые записи событий (включая запуск с телефона) заполняют их.
- **Этап 74 — предпроверка готовности.** `Precheck.cs`: до шлагбаума и до снимка Undo проверяются схема и подключённые мониторы, наличие/читаемость `.dok` значков, наличие раскладки окон. При провале Apply не запускается, показывается диалог «Применение отменено» со списком проблем (вариант A); запись в лог `apply precheck failed`.
- **Этап 76 — стабилизация между этапами.** После применения мониторов выполняется `MonitorService.WaitStable` и запись `apply step monitors: stable`; при неуспехе мониторов значки и окна пропускаются с понятными сообщениями (`apply step icons/windows skipped`).
- **Этап 73 — идемпотентность значков и окон (вариант V2).** Перед загрузкой значков сравниваются текущие позиции с `.dok` (`IconsLoad`/`IconLayoutStore.Load` с `out changed`); перед окнами — позиция/размер/состояние (`Restore(..., out changed)`, `IsAlreadyApplied`). Совпало → шаг пропускается (`already matches, skipped`), общий статус «Изменений не требуется.», снимок Undo не создаётся; при отличиях поведение прежнее.
- **Этап 10 (V1 диалог) + макет кнопки/меню ПКМ** (`.tmp-mockups\stage10-button-mockup.html`, статус «в процессе», ждёт утверждения).
- **Этапы 5 и 6** отмечены в `ROADMAP` как готовые.
- **Версия и установщик.** `0.3.2b`, `ASSEMBLY=0.3.2`, `DATE=29.12.2026` (версия не повышалась: предыдущая не запушена); установщик `DS_0.3.2b_setup.exe` (SHA256 `BBCA73AF9AE7CD22BB8F9CE9A1AB539E44D7E1F24459FBBEFA87761C45A99AD2`).
- **Проверки.** Харнесы `verify_stage5_undo.ps1`, `verify_stage6_history_repeat.ps1`, `verify_stage74_precheck_apply.ps1`, `verify_stage76_apply_stability.ps1`; `MSBUILD_EXIT=0`, `run_verify_ci.ps1 HARNESS_FAIL=0`, деплой `hash match: True`.
- **Релиз.** Опубликован CLOSED `v0.3.2b-private` (https://github.com/VRMX6557/Desktop-Schematics-private/releases/tag/v0.3.2b-private) и OPEN `v0.3.2b` (https://github.com/VRMX6557/Desktop-Schematics/releases/tag/v0.3.2b) с установщиком `DS_0.3.2b_setup.exe`; публичный `main` обновлён через `build\publish_public.ps1`.

## 0.3.1b - 26.12.2026 - Этап 131: действия событий

- **Единый список действий события:** «Применить профиль», «Сохранить профиль», «Применить раскладку», «Сохранить раскладку», «Яркость» (яркость + затемнение); те же действия в «Горячей клавише». Запуск приложений не добавлялся.
- **Сохранение по профилю/раскладке:** профиль V2 (подписи слева, поля справа), раскладка V1 (три поля в ряд), вместо кнопок токенов — подсказка «Поддерживаются: [N], [date], [time], [datetime], [scheme], [mon]»; предупреждение о перезаписи и запись результата в историю.
- **Яркость и затемнение:** строки «Монитор | Яркость | Затемнение» — выбор монитора + два поля значения; изначально одна строка, «Добавить» создаёт строку без уже выбранных мониторов; значения `N` (выставить), `+N` (прибавить), `−N` (отнять), ограничение 0–100; яркость только для поддерживаемых мониторов, затемнение для всех; в демо-режиме — демо-мониторы в памяти.
- **Конфликты:** запрет второго правила с тем же типом события и условием; редактирование самого правила не блокируется.
- **Исправление выбора схемы в диалогах:** выбранная схема и все пункты в списках действий отображаются корректно; «Значки из схемы» (`fromPreset`) хранится флагом, в поле остаётся «-».
- **Одиночный клик по иконке трея:** сразу открывает плоский список мониторов с ползунками яркости/затемнения (без строки «Мониторы»); правый клик — полное меню трея, двойной клик — главное окно. Заголовки «Яркость» и «Затемнение» выровнены по левому краю.
- **Версия и установщик.** `0.3.1b`, `ASSEMBLY=0.3.1`, `DATE=28.12.2026`; установщик `DS_0.3.1b_setup.exe` (SHA256 `5BB6E027643867A96F426D5297E246677CB7775B311157E0F545ACFF4FCF828C`).
- **Проверки.** Харнесы `verify_stage131_event_actions.ps1`, `verify_tray_single_click.ps1`, `verify_tray_monitors.ps1`, `verify_app_version.ps1`, `verify_installer.ps1`, `MSBUILD_EXIT=0`, деплой `hash match: True`.

## 0.3.1.0b - 26.12.2026 - Управление яркостью и затемнением мониторов из трея

- **Трей → «Мониторы».** Подменю после «Окна»: все включённые мониторы, под именем — два ползунка без подписей: яркость (золотой) и затемнение (фиолетовый), значения `%` справа; изменения применяются сразу. Недоступная яркость (нет DDC/CI и WMI) — ползунок яркости не показывается; затемнение 100% = без затемнения; в демо-режиме меняются демо-мониторы в памяти.
- **Версия и установщик.** `0.3.1.0b`, `ASSEMBLY=0.3.1.0`, `DATE=26.12.2026`; установщик `DS_0.3.1.0b_setup.exe`. Обновлены README, актуальная спека релиза и ожидания харнесов версии/установщика.
- **Проверки.** Харнес `verify_tray_monitors.ps1` RED→GREEN, `MSBUILD_EXIT=0`, `run_verify_ci.ps1 HARNESS_FAIL=0`, деплой `hash match: True`.

## 0.3.0.0b - 22.12.2026 - Полное управление с телефона, Material 3 Expressive, единый знак профиля

Изменения относительно последнего CLOSED-релиза `0.2.2.3b-private` (10.12.2026), включая подготовку `0.2.2.4b`.

- **Подключение телефона к ПК (этап 129).** Вкладка «Подключение»: TCP-слушатель, рукопожатие `PAIR;token=…`, `PING`/`PONG`, код сопряжения `ds://pair?ip=…&port=…&token=…`, генерация QR-кода на ПК собственным кодом (`Services.Qr.cs`) без сторонних утилит, проверка локальных IPv4-адресов, журнал и обновление интерфейса по событиям слушателя. Протокол, форматы пресетов, событий и горячих клавиш не изменены; пользовательские данные не затронуты.
- **Android-приложение Material 3 Expressive (`android-phone-mvp`).** Переход на Material Components 1.14.0 и `Theme.Material3Expressive.DayNight.NoActionBar`; динамический цвет из обоев, 8 цветовых схем, тёмная/светлая/системная темы, от край до край, контраст системных панелей и учёт insets.
- **Навигация и широкие экраны.** `BottomNavigationView` (5 пунктов) на телефоне и `NavigationRail` (7 пунктов) от 600dp; «Схемы», «Значки», «Окна» — отдельные пункты, «Мониторы» внутри «Схем», «Подключение» и «Тест» внутри «Настроек»; ограничение контента `840dp` с центрированием, сетка карточек на широком экране, защита от рекурсии переключения вкладок.
- **Компоненты и состояния.** Единые карточки с ролевыми цветами и состоянием закрепления, панель мониторов с доступным описанием холста, `MaterialAlertDialog`, поля `TextInputLayout`, сгруппированные настройки с внешним радиусом 24dp, ключевые клавиши, сворачиваемый журнал, StatusCard для ошибок сети и токена; состояния загрузки, пустого списка, демо-режима, движения и вибрации; локальная история применений («Применено сегодня HH:mm» / «Применено ДД.ММ HH:mm»).
- **Доступность и визуальный разбор.** Контраст текста и значков, цели нажатия не менее 48dp, состояния сегментов для TalkBack, заголовки и live region, перенос сегментов при `fontScale > 1.3`. По итогам внешнего ревью: исправлена опечатка «Внешний вид», убраны нереализованные поля из диалога и фейковые бейджи, скрыты заглушки «Язык»/«Уведомления», токен маскируется в журнале, `allowBackup=false`, настройки применяются кнопкой «Применить» под общим `Interlocked`.
- **Векторные знаки типов и навигации.** 6 отдельных иконок типов сущностей; после утверждённого макета «до/после» (H2 + P1) заменены иконки «Главная» (дом с арочным входом) и «Профили» (три ползунка) в мобильной версии, а также знак профиля `ProfileMarkGeometry` в ПК-версии (сетка 12×12, `Themes\Common.xaml` и `Services.ShortcutIcons.cs`). Знак «Значки» не дублирует шестерню «Настройки».
- **Исправление диалога горячих клавиш.** Лишний жирный пункт «Значки» (`fromPreset`) в списке выбора значков скрыт через `AddHiddenChoice`, как в диалоге событий; старые привязки с `fromPreset` по-прежнему открываются.
- **Версия и установщик.** `0.3.0.0b`, `ASSEMBLY=0.3.0.0`, `DATE=22.12.2026`; установщик `DS_0.3.0.0b_setup.exe`. Обновлены README, актуальная спека релиза и длительные проверки.
- **Проверки.** WPF `MSBUILD_EXIT=0`, Android `assembleDebug` `BUILD SUCCESSFUL`, харнесы версии и установщика, `USERDATA_UNCHANGED=True`, `PRESETS_IDENTICAL=True`; GUI-проверки ПК (знак профиля и список значков в диалоге горячих клавиш) выполнены с навыком `impeccable`, без нажатия «Применить» и без перестройки мониторов.

## 0.2.2.4b - 11.12.2026 - Незначительные визуальные улучшения

- Незначительные визуальные улучшения.

## 0.3.0.1b - 19.12.2026 - Иконка панели задач после запуска ярлыком действия

- **Причина.** Ярлык быстрого действия получал тот же AppUserModelID, что и приложение, и становился «представителем» группы панели задач: без `RelaunchIconResource` Windows брал иконку ярлыка, поэтому первый запуск через действие закреплял её в панели задач.
- **Исправление.** Ярлыки больше не получают AppID приложения и сохраняют свою иконку только на рабочем столе. Главное окно задаёт window-level AppID через `SHGetPropertyStoreForWindow` и явно указывает `RelaunchCommand`, `RelaunchDisplayNameResource` и `RelaunchIconResource` (`<exe>,0` — встроенный `appicon.ico`).
- **Проверки.** Новый статический харнес `tests\verify_taskbar_relaunch_icon.ps1`; `MSBUILD_EXIT=0`. GUI не проверялся (команды `GUI` не было).

## 0.3.0b - 17.12.2026 - Этап 129.4: подключение по коду, QR и иконки вкладок Android

- **Подключение по коду без лишних настроек.** Вкладка ПК переименована в «Подключение». Убраны ручные поля IP/порта/имени: «Показать код» сам запускает слушатель, генерирует QR-код и payload `ds://pair?...`, который копируется или сканируется телефоном. Выбор локального IPv4 предпочитает LAN (192.168/10/172), а не VPN-интерфейсы.
- **Настоящий QR-код.** Добавлен генератор QR на чистом C# (`Services.Qr.cs`), выводимый в WPF-вкладке; текст payload остаётся доступным.
- **Android-приложение (срез MVP+UI).** Нижняя навигация по макету v3 (Главная/Профили/Схемы/Значки/Окна/Сценарии/Настройки) с подвкладками и переключением повторным тапом; иконки профилей/схем/значков/окон перенесены из ПК-геометрий. Подключение — вставкой кода (IP и порт разбираются из payload), команда PING и лог.
- **Исправления GUI-проверки.** Кнопки в правой карточке переведены на WrapPanel (убранена обрезка «Тест (ПК)»); иконка настроек возвращена к стандартной шестерне.
- **Проверки.** `build_task12.ps1` → `MSBUILD_EXIT=0`; Android `assembleDebug` → `BUILD SUCCESSFUL`, APK установлен на телефон; подключение с телефона по коду проверено пользователем.

## 0.3.0b - 17.12.2026 - Этап 129.1 (MVP): вкладка "Подключение телефона"

- **Вкладка "Подключение телефона".** В главное окно добавлена вкладка подключения (между "Сценарии" и "Настройки"): статус подключения, список устройств, поля IP/порта/имени, кнопки "Подключить/Отключить/Обновить", блок QR-pairing (MVP: формирование payload и копирование).
- **Сервис подключения (MVP).** Добавлены `ConnectionDevice`/`ConnectionService` (локальный IPv4, проверка порта, add/update/disconnect, `BuildPairingPayload`); сетевой listener/handshake с Android — следующий срез.
- **Проверки.** Добавлен статический harness `tests/verify_stage129_connect_tab.ps1`; обновлён порядок компиляции в `tests/verify_triggers_dispatch.ps1` для новых файлов.

## 0.2.2.3b - 10.12.2026 - Выбор окон, виртуальные столы, основной монитор

- **Выбор окон.** В диалоге «Выбор окон» клик по процессу включает выбор, повторный клик снимает его; «Выбрать все» сохранён. Убраны чекбоксы строк и цветная полоска слева; колонки, заголовки, переключатель «Монитор / Рабочий стол» и разделители выровнены.
- **Шапка «Выбор окон».** Для заголовков «Процесс» и «Заголовок» добавлены боковые отступы `6 px`, обрезка лишнего текста многоточием и всплывающие подсказки; левое выравнивание сохранено. В XAML изменены только эти два заголовка; регрессионный тест `tests/verify_windows_picker.ps1` обновлён, версия и пользовательские данные не затронуты.
- **Виртуальные рабочие столы.** Для каждого окна можно указать стол: «Не менять» (`0` или нет поля `desktop`) либо номер `1..N`. После размещения окно переносится в выбранный стол; недоступный стол пропускается с предупреждением, новые столы не создаются. Старые раскладки совместимы.
- **Основной монитор.** Основной нельзя выключить; выключенный нельзя сделать основным; автоматическая смена основного удалена. Значок «Основной» заменён, заголовок монитора центрирован.
- **Области.** Диалог «Выбор окон», раскладки окон, виртуальные рабочие столы, вкладка «Схема», установщик `DS_0.2.2.3b_setup.exe`.

## 0.2.2.2b - 08.12.2026 - Этап 79: единый видимый фокус

- **Фокус.** Единый `FocusVisualBorder` (2 px `Accent`, утверждённый вариант A) подключён к `ComboBox`, `TabItem`, `MenuItem`, `Slider` и `DatePicker`; `Button`, `CheckBox` и `TextBox` уже имели его. `FocusVisualStyle="{x:Null}"` в `MainWindow.xaml` отсутствует.
- **Диалоги.** `DialogFocus.Remember(this)` запоминает `Keyboard.FocusedElement` и возвращает фокус после `Closed` (`DispatcherPriority.Input`) в `HotkeyDialog`, `EventDialog`, `ProfileDialog`, `RenameDialog`, `WindowPickerDialog`, `ImportDialog`, `AboutDialog` и `ShotViewer`.
- **Проверки.** `tests\verify_stage79_focus.ps1`.

## 0.2.2.1b - 08.12.2026 - Этап 125: метки в HotkeyBinding/EventBinding и режим диалогов

- **Модель.** `HotkeyBinding.CardText`, `HotkeyBinding.Marks`, `EventBinding.CardText`, `EventBinding.Marks`; все четыре помечены `[ScriptIgnore]`, `Description` сохранён для журналов и подтверждений. Цвет схемы - `SchemeIconBrushConverter` по `HasBrightnessData`/`HasDimmingData` из `SchemeStore.FindScheme`.
- **XAML.** `HotkeyEntryTemplate`/`EventEntryTemplate` - `ItemsControl` + `BindingMarkTemplate` (`MarkIcon`, `SchemeIconBrush`).
- **Диалоги.** `MarkVisual.Label(FrameworkElement, MarkedName)`: `DockPanel`, `TextTrimming=CharacterEllipsis`, `ToolTip` полного имени; `SchemeIconBrushConverter` для `NameKind.Scheme`. `ProfilePanel` в строке режима (`Grid.Column=6`), `ToggleButton`-пилюли `DialogApplyIconToggle` (`SchemeMarkGeometry`/`IconMarkGeometry`/`WindowMarkGeometry`). Сегмент `SegmentLeft`/`SegmentRight`, `ModeSeparateButton`/`ModeProfileButton`; `ModeCombo` скрыт и хранит состояние, синхронизация `SelectedIndex`. `ErrorBadge` вместо одиночного `TextBlock`.
- **Версия.** `0.2.2.1b`, установщик `DS_0.2.2.1b_setup.exe`. `DesktopOK.ini` и `MultiMonitorTool.cfg` сняты с учёта git и остались на диске - наследие отказа от сторонних утилит.
- **Проверки.** `verify_stage125_card_marks`, `verify_stage125_scheme_colors`, `verify_stage125_none_choice`, `verify_stage125_ellipsis`, `verify_stage125_profile_pills`, `verify_stage125_mode_segment`, `verify_stage125_error_badge`; `verify_binding_profiles_ui` обновлён.

## 0.2.2b - 08.12.2026 — Этап 126: full mirror

- **`mode=mirror`.** Для выхода B `mirrorSource` хранит ключ источника A `MonitorService.MonitorKey(MonitorId,ShortId,Name)`, `OrdinalIgnoreCase`; A `mode=extend`, B `mode=mirror`, `mode=off`, `mode=mirror + mirrorSource`; `mode=off` shorthand disabled; `mode=mirror + mirrorSource` required for enabled output; invalid `mirrorSource`, removed/disabled/disconnected/source=target/source mode=mirror, conflicts, cycles, chains, duplicates, `Primary` conflicts отклоняются без silent `mode=mirror -> mode=extend`; `mirrorTarget` и `mirrorSourceBox` не добавляются. Disabled `mode=mirror` output сохраняет `mode`,`mirrorSource`, last-known `X`,`Y`,`Width`,`Height`,`Freq`,`Orient`, `mr`, `.cfg`, `.scheme.json`, `mr.summary`, brightness/dimming; `Primary=false`; no `mirrorSource` remap.
- **`modeBox`.** Source choice inside `modeBox`, `extendItem`, `mirrorItem`, `mirrorItem.Tag`, `SourceDisplayName`, `mirrorSource`; `modeBox.Items`, `modeBox.SelectedItem`, `modeBox.SelectedIndex`, `modeBox.SelectionChanged`, `modeBox.Tag`, `modeBox.IsEnabled=em.Enabled`, wider labels; invalid disabled invalid item preserves `mode=mirror + mirrorSource`; `mode=extend`,`mode=mirror`,`mode=off`; `mode=extend` clears `mirrorSource`. `GetMirrorSourceCandidates` excludes self, disabled, disconnected, removed, source `mode=mirror`, conflicts/cycles/chains; disambiguates duplicate names.
- **`Primary`.** `PrimaryOnlyExtend`; `PrimaryTransfer`; exactly one `Primary` on enabled connected `mode=extend`; `mode=mirror` `Primary=false`; choosing `mode=mirror` clears output B `Primary`, prefers source output A, else first enabled `mode=extend`, clears other `Primary`, preserves unrelated outputs; at least one `mode=extend`.
- **Format + lifecycle.** `MonitorRef`, `EditableMonitor`, `CfgMonitor`, `Scheme`, `SchemeStore`, `SchemeLayout`, `SchemeSnapshot`, `SaveScheme`, `OpenSchemeInEditor`, `CreateSchemeFromCurrentState`, `BtnSchemeDuplicate`, `SchemeStore.SaveOrder`, `SchemeStore.Rename`, `SchemeStore.Delete`, `SchemeStore.LoadAll`, `SchemeStore.FromJson`, `SchemeStore.PathOf`, `SchemeLayout.SaveConfig`, `SchemeLayout.Load`, `SchemeLayout.ParseCfgFile`, `SchemeLayout.ParseSummary`, `SchemeLayout.KnownMonitors`, `SchemeLayout.CfgPath`, `App.ApplySchemeInBackground`, `ApplyBinding`, `ProfileDisplayFlags`, `Profile`, `PreviewHelper`, `ProfileCompatibility`, `MonitorService`, `SetMonitors`, `ApplyScheme`, `renderScheme`, `RenderScheme`. Optional backward-compatible `mode`,`mirrorSource`; legacy absent `mode=extend`, `mirrorSource=null`; invalid `mode=mirror` missing `mirrorSource` invalid not extend; unknown keys ignored; no invented fields; no format rename; `mode`,`mirrorSource`,`mr`,`cm`,`em`,`m`,`mr.enabled`,`mr.primary`,`mr.brightness`,`mr.dimming`,`mr.summary`,`applyBrightness`,`applyDimming`.
- **Render + contact.** `renderScheme`, `RenderScheme`, `ModeSizeText`, `PositionText`, `SchemeSizeOf`, `MonitorDataPills`, `SchemeDisplayToggles`, `SchemeZoom`, `Enabled`, `Disabled`, `ВЫКЛЮЧЕН`, `Primary`, disabled, invalid + source display; `mode=mirror` output alias/mirror output; no DPI. Contact snapping `EnsureAllMonitorsTouch`, `RectFits`, `ResolveToContact`, `NearestContact`, `CurrentScale`, `SchemeCanvas`, `renderScheme`: exclude `mode=mirror`, include `mode=extend`, preserve disabled + independent + cloned + unrelated outputs. Brightness/dimming only `m.Enabled` / `mr.enabled` / `em.Enabled`; `mode=mirror`,`mode=extend`,`mode=off`.
- **`MirrorSchemePlanner`.** Pure C#5 `MonitorMode`, `MirrorNode`, `NormalizeMode`, `ModeOf`, `KeyOf`, `Validate`, `Find`, `FindSource`, `FindOutput`, `FindMirrorSource`; DFS cycle + chain rejection; disabled last-known; no third-party.
- **Native `DisplayConfigMirror`.** C#5 `SetDisplayConfig`, `QueryDisplayConfig`, `GetDisplayConfigBufferSizes`, `DisplayConfigGetDeviceInfo`; `LUID`, `DISPLAYCONFIG_PATH_INFO`, `DISPLAYCONFIG_MODE_INFO`, `DISPLAYCONFIG_PATH_SOURCE_INFO`, `DISPLAYCONFIG_PATH_TARGET_INFO`, `DISPLAYCONFIG_SOURCE_MODE`, `DISPLAYCONFIG_TARGET_MODE`, `DISPLAYCONFIG_VIDEO_SIGNAL_INFO`, `DISPLAYCONFIG_DESKTOP_IMAGE_INFO`, `DISPLAYCONFIG_MODE_INFO_TYPE`, `DISPLAYCONFIG_SCANLINE_ORDERING`, `DISPLAYCONFIG_PIXELFORMAT`, `DISPLAYCONFIG_ROTATION`, `DISPLAYCONFIG_SCALING`, `DISPLAYCONFIG_VIDEO_OUTPUT_TECHNOLOGY`, `DISPLAYCONFIG_RATIONAL`, `DISPLAYCONFIG_TOPOLOGY_ID`, `DISPLAYCONFIG_DEVICE_INFO_*`, sentinel `DISPLAYCONFIG_*`, `DISPLAYCONFIG_PATH_ACTIVE`, `DISPLAYCONFIG_PATH_SUPPORT_VIRTUAL_MODE`; `Marshal`, `IntPtr`, `CharSet`, `SetLastError`, `ExactSpelling`, `StructLayout`, `Pack`.
- **Core native transform.** output B `sourceInfo.adapterId`, `sourceInfo.id`, `sourceInfo.modeInfoIdx` repointed to source output A shared source; B output id/adapter, `targetInfo`, `targetInfo.modeInfoIdx`, refresh/rotation/scaling/scanline/outputTechnology/targetAvailable/statusFlags, `flags`, `modeInfoArray`, `DISPLAYCONFIG_MODE_INFO_TYPE_*`, `DISPLAYCONFIG_SOURCE_MODE`, `DISPLAYCONFIG_TARGET_MODE`, `DISPLAYCONFIG_DESKTOP_IMAGE_INFO`, shared source, B original source removal only if unreferenced + remap, `modeInfoIdx`; output C/D + unrelated + independent + cloned outputs preserved; no `mirrorTarget`.
- **Apply routing.** `MonitorService.HasMirror`, `MonitorService.ApplyMirrorScheme`, `MonitorService.ApplyScheme`, `BtnApplyScheme`, `BtnApplyScheme_Click`, `BtnSaveScheme`, `SaveScheme`, `Save`, `Apply`, `App.ApplySchemeInBackground`. If any `mode=mirror`, full scheme pre-validation before `MonitorService.Disable`, `MonitorService.Enable`, `MonitorService.SetMonitors`, `MonitorService.SetPrimary`, `MonitorService.Extend`, `DisplaySwitch`, `ChangeDisplaySettingsEx`, `SetDisplayConfig`; only `DisplayConfigMirror`. No partial `BuildSetMonitorsArgs` / `SetMonitors`; no `DisplaySwitch`, no `CDS_SET_PRIMARY`, no `SetPrimary`, no `mode=extend`, `mode=off`, `mode=mirror`, `mode=extend`, `mode=off`, `mode=mirror`. `mode=extend`-only schemes retain current `ChangeDisplaySettingsEx` path.
- **Native flags.** `SetDisplayConfig` apply `SDC_APPLY | SDC_USE_SUPPLIED_DISPLAY_CONFIG | SDC_ALLOW_CHANGES`; validate `SDC_VALIDATE | SDC_USE_SUPPLIED_DISPLAY_CONFIG`, `SDC_ALLOW_CHANGES`; matching `SDC_VIRTUAL_MODE_AWARE`; optional `SDC_SAVE_TO_DATABASE`, `SDC_NO_OPTIMIZATION`, `SDC_FORCE_MODE_ENUMERATION`; `QDC_ONLY_ACTIVE_PATHS`, `QDC_ALL_PATHS`, `QDC_DATABASE_CURRENT`, `QDC_VIRTUAL_MODE_AWARE`, `QDC_INCLUDE_HMD`, `QDC_VIRTUAL_REFRESH_RATE_AWARE`. No `SDC_TOPOLOGY_CLONE`, `DISPLAYCONFIG_TOPOLOGY_CLONE`, `SDC_TOPOLOGY_MIRROR`, `DISPLAYCONFIG_TOPOLOGY_MIRROR`, `SDC_TOPOLOGY_EXTEND`, `SDC_TOPOLOGY_INTERNAL`, `SDC_TOPOLOGY_EXTERNAL`, `SDC_TOPOLOGY_SUPPLIED`, `SDC_USE_DATABASE_CURRENT`, `SDC_ALLOW_PATH_ORDER_CHANGES`, `DISP_CHANGE_*`, `DisplaySwitch /clone`, `DisplaySwitch /mirror`.
- **Full outputs + rollback.** query currently active + `modeInfoArray`; full active outputs require currently active + target disabled/enabled in scheme or explicit `full mirror native topology unavailable`; output set mismatch rejected before native calls; no silent output removal. Snapshot original `DISPLAYCONFIG_PATH_INFO`, `DISPLAYCONFIG_MODE_INFO`, `DISPLAYCONFIG_*`, `Primary`, `mode`, `mirrorSource`, outputs `A`,`B`,`C`,`D`, `mr`, `cm`, `em`, `m`, `.cfg`, `.scheme.json`, disabled + independent outputs; restore original on failure; re-query verify; `mode=mirror not applied; rollback failed/partial`; no silent `mode=mirror -> mode=extend`. No accidental clones; source `position`, `width`, `height`, `pixelFormat`, `DisplayFrequency`, `DisplayOrientation`, `X`,`Y`, `Freq`, `Orient`, refresh, scaling, rotation, `scanLineOrdering`, last-known disabled; `mode=mirror`, `mode=extend`, `mode=off`, `mode=mirror`, `mode=extend`, `mode=mirror`.
- **Post-review source fixes (08.12.2026).** `DisplayConfigMirror`: preflight/target-set для native mirror строит только enabled-мониторы (`activeMons`), disabled-записи схемы сохраняются как last-known, но исключаются из active DisplayConfig matching; проверка 1:1 с активными `QDC_ONLY_ACTIVE_PATHS` остаётся жёсткой (explicit reject, без silent fallback/remap). `App.ApplySchemeInBackground`: brightness/dimming/overlay extras не применяются к отключённым мониторам (`!m.enabled` continue) и только после явного успеха (`schemeApplied`); `verify_display_flags_apply.ps1` усилен точечной проверкой исключения disabled-мониторов.
- **Короткая подпись mirror + выравнивание (08.12.2026).** В `modeBox` пункт зеркалирования сокращён до `Зеркало: <короткое имя>` (`SourceDisplayNamePlain`: своё имя монитора или `ShortId`; invalid-пункт `Зеркало: <недопустимый источник>`); добавлен `En["Зеркало"] = "Mirror"`. Полные имя и ключ `mirrorSource` остаются в tooltip, длинное описание `Зеркалирование другого монитора` - в automation help и подписи карточки схемы. Подпись поля - `Режим:`. Сетка: правый край ComboBox «Разрешение» совпадает с правым краем «Частоты», левый край «Режима» - с левым краем «Позиции X» (зазор 12 px); жёсткий `MinWidth` убран. Формат и сохранённые ключи не затронуты. Харнесы `verify_stage126_monitor_mode`, `verify_dpi_combo_readonly`, `verify_stage126_full_mirror`, `verify_display_editor` обновлены без ослабления проверок.
- **Кнопка состояния (08.12.2026).** «Вкл/Выкл» в карточке монитора оформлен как кнопка (`SchemeStateButton`: фон `BtnBg`/`BtnHover`/`BtnDown`, рамка, скругление 3, pressed `Accent`); правый край совпадает с правым краем TextBox «Своё имя монитора». Переключение по-прежнему меняет только состояние схемы (enable/disable, Primary transfer), без применения к системе.
- **Проверки.** Added `tests\verify_stage126_full_mirror.ps1`, registered in `tests\run_verify_all.ps1`; pure `MirrorSchemePlanner`, native transform, format tests; focused safe + full mirror + `verify_disabled_monitor_scheme`, `verify_duplicate_monitor_cards`, `verify_display_editor`, `verify_scheme_display_data_save`, `verify_scheme_per_monitor_toggles`, `verify_csharp_unit`, `verify_no3rd_native`, `MSBUILD_EXIT=0`. Full `tests\run_verify_all.ps1` (clean5, 08.12.2026): `HARNESS_FAIL=6`, not `HARNESS_FAIL=0`; failures `verify_installer`, `verify_presets_unchanged`, `verify_graph_extractor`, `verify_build_artifacts`, `verify_userdata_folder`, `verify_public_publish` (окружение/worktree); `USERDATA_UNCHANGED=True`, `PRESETS_IDENTICAL=False`, `FILES=0`. **Нативный `SetDisplayConfig`, `Apply`, `GUI`, monitor rebuild, hardware test, real cloned pixels, rollback hardware, cross-adapter, virtual mode, disabled/disconnected/removed hardware, 3+ hardware не запускались; нативная проверка `mode=mirror` pending/failed honestly.** No claims `PASS hardware`, `PASS graph.fresh`, `PASS artifact.hashMatch`, `hash match`, `FILES`, `PRESETS_IDENTICAL`, `USERDATA_UNCHANGED`, `MSBUILD_EXIT=0 + full green`.

## 0.2.2b - 08.12.2026 — Этап 126: режим монитора, safe slice

- **Карточки монитора.** Удалены per-monitor `DPI`, read-only `Масштаб`, `dpiCol`, `dpiBox`, `dpiValues`, `enBox`, `stateCol`, `DpiScale%`. `RenderScheme` теперь показывает только `ModeSizeText`, без `DpiScale`. `Состояние` `Вкл/Выкл` вынесено в `stateBtn`, `Основной` (`star`) остаётся отдельным `Primary`; при отключении `Primary` передаётся другому enabled-монитору, если он есть.
- **Режим.** Поля `Масштаб` + `Состояние` заменены `modeCol` + `modeBox`. `mode=extend`, `mode=mirror`, `mode=off`, `mirrorSource`, full mirror вынесены в отдельную запись Unreleased выше; `mode=mirror` не подменяется `mode=extend`. Disabled monitor, orientation, resolution, position, frequency, `Primary`, Brightness/Dimming, `mr.brightness`, `mr.dimming`, `applyBrightness`, `applyDimming`, legacy schemes и Apply/Save сохранены.
- **Внутреннее DPI.** `MonitorInfo.DpiScale`, `EditableMonitor.DpiScale`, `Tools.LoadScales`, `Tools.SaveScale`, `scales`, `GetDpiForMonitor`, `RefreshLiveDpiScales`, `RefreshSchemeDpiAfterApply`, `WM_DPICHANGED`, scheme zoom не удалялись; per-monitor Windows scaling не меняется.
- **Safe-slice.** Отдельно safe slice не менял `.scheme.json`, `.cfg`, `Scheme`, `MonitorRef`, `CfgMonitor`, `SchemeStore`, `SchemeLayout`, `SchemeSnapshot`, `MonitorService`, `SetMonitors`, `BuildSetMonitorsArgs`, `ApplyScheme`, `SaveScheme`; full mirror выше добавляет только `mode`,`mirrorSource`; пользовательские данные не трогались. Визуальный макет `stage126-monitor-mode-before-after.html`, PNG, spec `Tools\superpowers\specs\2026-12-07-stage-126-monitor-mode-safe-slice.md`, plan `Tools\superpowers\plans\2026-12-07-stage-126-monitor-mode-safe-slice.md`.
- **Safe-slice checks.** Focused `verify_stage126_monitor_mode`, `verify_monitor_dpi`, `verify_dpi_combo_readonly`, `verify_display_editor`, `verify_disabled_monitor_scheme`, `verify_drag_live_coordinates`, `verify_duplicate_monitor_cards`. Full mirror checks — отдельная запись выше. Review: `PASS safe slice; full repo not green`. GUI / `Apply` / мониторы не запускались; commit/push не выполнялись.

## 0.2.1.4b - 07.12.2026 — Надёжность, безопасность и панель «Добавить»

- **`OpenAndMove`:** перед `SetWindowPlacement` дожидается готовности окна: видимость, не `cloaked`, не splash, непустой заголовок, `Proc+Title`, ненулевой размер и стабильный `rect`; добавлены retry `SetWindowPlacement`, таймаут и мягкий fallback.
- **`.bat`, `.cmd`, `.ps1`.** `WorkingDirectory`=папка скрипта; `.bat`/`.cmd` запускаются через `cmd.exe /c`, `.ps1` — через `powershell -File`, пути корректно экранируются. Для вручную добавленных записей используется `SourcePath`, если `Path` пуст. `.bat`/`.cmd`/`.ps1` не считаются перемещаемым окном.
- **`.lnk`.** Ярлык `.lnk` открывается через `ShellExecute`; сам shortcut запускается как `.lnk`, target/shortcut раскрывается через `ResolveShortcutTarget`, рабочая папка задаётся по папке target (не читается отдельное `WorkingDirectory` из shortcut); `IsSafeShortcutTargetPath` отклоняет UNC/non-file/wildcards/нелокальный target и опасные target extensions, но не блокирует data `.txt`, `.png`, `.pdf`, `.exe`, `.bat`, `.cmd`, `.ps1`, `.lnk`; пустой target не блокирует сам `.lnk`. Исправлен `0xc0000005` в `IShellLinkW.GetPath`, передаётся `IntPtr.Zero`, отдельный `WIN32_FIND_DATA` не требуется.
- **Локальные файлы и безопасность.** «Добавить» принимает любой существующий локальный файл. `.txt`, `.png`, `.pdf` и файлы-данные открываются в ассоциированном приложении `ShellExecute` `Verb="open"`, а не исполняются как скрипты. Ограничение `.exe`, `.bat`, `.cmd`, `.ps1`, `.lnk` относится только к запускаемым программам/сценариям; `.png`, `.txt` и другие данные не отклоняются из-за расширения. Отклоняются опасные `.vbs`, `.vbe`, `.js`, `.jse`, `.wsf`, `.wsh`, `.msi`, `.msp`, `.com`, `.pif`, `.scr`, `.cpl`, `.msc`, `.reg`, `.dll`, `.hta`, `.url`, `.appref-ms`, `.application`, `.appx`, `.msix`, `.jar`, `.py`, `.pyw`, `.pyc`, `.pyo`, `.psm1`, `.psd1`, `.ps1xml`, `.sct`, `.wsc`, `.inf`, `.ins`, `.isp` и др. `AddProcessFromPath` при добавлении использует `Path.GetFullPath` + `File.Exists`; запуск отдельно проверяет локальный абсолютный путь, отсутствие UNC, не-file URI, wildcards `*`/`?`, безопасное расширение для запускаемых типов, `File.Exists`, существующий файл, а не каталог; `.lnk` target дополнительно проверяется `IsSafeShortcutTargetPath`.
- **`AddPanel`.** `Grid.ColumnDefinitions` `Auto`, `Width="*"`, `Auto` (`1*` `Width="*"`); `AddPathBox`, `AddBrowseButton`, `AddDropZone`; `AddPathLabel.Text="Путь к файлу:"`; `AddBrowseButton Content="Обзор…"`, кнопка уже, поле пути получает свободную ширину; `AddPathBox` расширяется влево/вправо. `AddDropZone` содержит `TextBlock` `Или перетащите сюда`; `AddDropZone.Margin="0"`, `AddDropZone.MinHeight="50"`, `AddDropZone.Padding="8"`, `AddDropZone` top `8`, bottom `8`, `Grid.Margin="0,0,0,8"`, `AddConfirmButton` stack `Margin="0,8,0,0"`, equal insets/отступы `8`, левый/правый inset; `AddHint Visibility="Collapsed"`. `AddButton`, `AddConfirmButton`, `AddCancelButton`, `AddPathLabel`, `AddDropZone`, `AddHint`, `AddPathBox`, `AddBrowseButton`, `AddProcessFromPath`, `IsAllowedAddExtension` сохранены/совместимы; `AddButton`/`AddBrowseButton` tooltips, `OpenFileDialog.Title`, `AddFileFilter` + `All files (*.*)|*.*`; `AddFileFilter` original filter preserved; `Settings.En` `Путь к файлу:`, `File path:`, `Или перетащите сюда`, `Or drag it here`, `Добавить любой локальный файл`, `Add any local file`, `Открыть выбор файла`, `Choose a file`, `Обзор…`, `Browse…`; `X/Y=0`, `Width/Height=0`. Макет Варианта 2 `Tools\superpowers\mockups\123-add-panel-layout-variant2-narrow-browse.*`, `123-add-panel-wording-before-after.*`; одобрено. C#5.
- **Совместимость.** `MoveOnly`, `RememberMinimized`, `Maximized`, `SourcePath` (`sourcePath` в DTO); `app.windows.json`/`WindowEntry`/`WindowEntryDto`, `proc`, `path`, `title`, `x`, `y`, `width`, `height`, `minimized`, `maximized`, `rememberMinimized`, `mode`, `Monitor`, `WindowInfo.Class` только в памяти; формат `app.windows.json`, `app.*.json`, `userdata`, `events`, `hotkeys`, `presets.settings.json`, `Minimized`/`Maximized`; `SourcePath`, `rememberMinimized`, `mode`, `X`, `Y`, `Width`, `Height`; старые раскладки читаются; формат данных не менялся. `MoveOnly` не запускает программы и файлы.
- **Папка приложения.** `EmptyViewRoot_Click` `Tools.Root` передаётся в `explorer.exe` в кавычках (`Process.Start("explorer.exe", "\"" + Tools.Root + "\"")`); `BtnSettingsOpenLog_Click` notepad quoted сохранён; открытие папки приложения корректно работает с пробелами в пути.
- **Спеки/планы/проверки.** `Tools\superpowers\specs\2026-12-06-window-restore-ready-and-own-files.md`, `Tools\superpowers\plans\2026-12-06-window-restore-ready-and-own-files.md`, `2026-12-07-add-panel-layout-variant2`. `tests\verify_window_restore_ready.ps1`, `tests\verify_window_restore_bat.ps1`, `tests\verify_add_any_file.ps1`, `tests\verify_add_panel_layout.ps1`, `tests\verify_add_panel_wording.ps1`, `tests\verify_add_process.ps1`, `tests\run_verify_all.ps1`. Релизный version-prep `0.2.1.4b`.

## 0.2.1.2b - 06.12.2026 — Полное обновление: CH-08/CH-09 + гарнес

- **CH-08:** выключенный, но подключённый монитор сохраняет last-known `X/Y`, `WxH`, `Freq`, `OrientIndex`; не выдумывать `0×0`/`0,0`/`60`/`1920×1080`; можно двигать на схеме при `Enabled=false`; при включении применяются сохранённые данные; `BuildSetMonitorsArgs` без invented; `MainWindow.Scheme`, `SchemeLayout`, `Services.Monitors`, `NativeDisplayCapture`, `Services.Capture`. C#5.
- **CH-09:** убран `SchemeHint`; остаётся один нижний `SetStatus`; `MainWindow.xaml`, `MainWindow.Scheme`.
- **Verification:** исправлены `dup.bottomStatusOnly` (ASCII `U()`, `.ps1` только ASCII; `SetStatus(Loc.T("Схема обновлена ("...`) и `dup.ch08.knownMonitorsLastKnown` (`$km`-срез `SchemeLayout.KnownMonitors` включает `ParseCfgFile`; `Freq/PosX/Width/Height/OrientIndex/HasPosition`); `tests\verify_duplicate_monitor_cards.ps1`, `tests\verify_disabled_monitor_scheme.ps1`.
- **Release:** версия `0.2.1.2`, `SUFFIX=b`, `ASSEMBLY=0.2.1.2`, `0.2.1.2b`; `build\set_version.ps1`; `.iss` `AppVersion=0.2.1.2`/`SetupSuffix=0.2.1.2b`; `DS_0.2.1.2b_setup.exe`; verify-ожидания; `CHANGELOG.md`. Без `Apply`, GUI, мониторов, `userdata`, формата данных, push.

## 0.2.1.3b - 06.12.2026 — Полное обновление: disabled last-known + применение

- **Symptom1/CH-08:** `CaptureAllMonitors` для disabled-but-connected (`!Active`) восстанавливает saved last-known `X/Y` из `KnownMonitors` `cm`: `cm.HasPosition`→`PosX/PosY`+`PositionText`, `WxH`, `Freq`, match `Name||MonitorId||ShortId`; no invented `0,0`/`0×0`/`60`; real saved `0,0` остаётся. Пересечение `RTK0012`/`LGD061E`. `CaptureAllMonitors`, `MainWindow.Scheme`.
- **Symptom2:** `apply scheme attempt<1` (no retry `SetMonitors`); no `DisplaySwitch /extend`; `ApplySettings` `DM_PELSWIDTH/HEIGHT` только `>0`, `DM_DISPLAYFREQUENCY` только `>0`, `s.Freq>0?s.Freq:dm.dmDisplayFrequency`, no invented; primary `HKM2570` `2560×1080` не меняется в repro. `Services.Monitors`, `MainWindow.Scheme`.
- **EnableDevice:** no invented `dmPelsWidth=1920`/`dmPelsHeight=1080`/`dmDisplayFrequency=60`.
- **Яркость `RTK0012`:** no software setting; `apply brightness failed`, не разрешение; `apply failed`/`verify mismatch` в repro отсутствуют.
- **Release:** `0.2.1.3`, `SUFFIX=b`, `ASSEMBLY=0.2.1.3`, `0.2.1.3b`; `set_version`; `.iss`; verify; spec; `CHANGELOG`. `MSBUILD_EXIT=0`, `HARNESS_FAIL=0`, `hash match`. No Apply-by-agent, GUI-check, monitor rebuild by agent, userdata, format, push. Commit только по явной команде.

## Unreleased - 06.12.2026 — лишние карточки одного монитора

- **CH-01:** одна карточка на физический монитор. Дедуп `OrdinalIgnoreCase` `MonitorId -> ShortId -> Name`; `NativeDisplayCapture`, `MonitorService.GetMonitors`, `CaptureAllMonitors`, `KnownMonitors`, `editorMonitors`, `RenderScheme`; `RTK0012` `DISPLAY2/3/4` -> один; `5/3 -> 3/1`; no invented identity; disabled-but-connected сохраняется; `Disconnected`/`DISPLAY_DEVICE_DISCONNECT` filtered; active + valid mode preferred; `Primary` active-only; no-arg `GetMonitors()` сохранён; `mark`, `MonitorDataPills`, CH-05, CH-06 not included. C#5, формат данных не менялся.
- **CH-02:** no invented `0×0` / `Разрешение 0×0` / `1920×1080`; `HasMode`; `ResolutionText`/`ModeSizeText` `—`; real current/registry/saved positive mode; `.cfg Width/Height=0`, no `1920/1080`, `mr.summary` no `0×0`.
- **CH-03:** no invented `60 Гц`; `Freq=0 -> —`; `em.Freq=mi.Freq/cm.Freq`, no `:60`; `DisplayFrequency=0`, no saved `60`; `mr.summary @— Hz`, no invented `60`.
- **CH-04:** no invented `X=0/Y=0`, `0/0`, `0,0`; `HasPosition`, `DM_POSITION`, `XPositionText`, `PositionText`, `posSummary`; unknown vs real `0,0`; user edit sets `HasPosition=true`; no invented `0,0` in `mr.summary`.
- **`HasPosition` сохранение/reload:** in-memory `CfgMonitor.HasPosition/HasPositionX/HasPositionY`, `EditableMonitor.HasPosition`; `SchemeLayout.SaveConfig` blank `PositionX/Y` unknown vs numeric real; `ParseCfgFile`/`ParseSummary`; `KnownMonitors`/`OpenScheme`/`CreateSchemeFromCurrentState`/`BtnSchemeDuplicate`; overflow safe; `[основной]` cannot re-enable `Primary` for disabled; no serialized field added.
- **CH-07:** no truncation; full `Захвачено мониторов: N (выключено: M)` + `Схема обновлена (N мониторов, выключено: M).`; counts after dedup; `SchemeHint TextWrapping=Wrap TextTrimming=None`; `!em.Enabled`.
- **Verification:** `MSBUILD_EXIT=0`; `tests\verify_duplicate_monitor_cards.ps1` `HARNESS_FAIL=0`; stage124 `HARNESS_FAIL=0`; `tests\run_verify_all.ps1` `HARNESS_FAIL=0`, `EXIT_CODE=0`, `PASS graph.fresh`, `PASS artifact.hashMatch`, `PRESETS_IDENTICAL=True`, `USERDATA_UNCHANGED=True`; `git diff --check` clean. No GUI/Apply; no monitor changes; no userdata/preset/event format change; no commit/push. Review `critical 0`; review2 findings post-review fixed; no third review due max2.
- Spec/plan `Tools\superpowers\specs|plans\2026-12-06-duplicate-rtk0012-cards.md`; tests `tests\verify_duplicate_monitor_cards.ps1`, `tests\run_verify_all.ps1`.

## 0.2.1.1b - 06.12.2026 — Этап 124: выключенные мониторы

- Полное обновление: четвёртый компонент `0.2.1`→`0.2.1.1`, `VERSION=0.2.1.1`, `ASSEMBLY=0.2.1.1`, `SUFFIX=b`, `AssemblyVersion/FileVersion=0.2.1.1`, `AssemblyInformationalVersion=0.2.1.1b`, `.iss` `AppVersion=0.2.1.1`/`SetupSuffix=0.2.1.1b`, установщик `DS_0.2.1.1b_setup.exe`, `build\set_version.ps1`, verify-пины, `MSBUILD_EXIT=0`, `SETUP_EXIT=0`, `HARNESS_FAIL=0`, `USERDATA_UNCHANGED=True`, `PRESETS_IDENTICAL=True`, `PASS graph.fresh`, `artifact.hashMatch`, деплой `hash match`, CLOSED push `private`, tag `v0.2.1.1b-private`, private GitHub Release. `userdata`, `app.*.json`, `presets.settings.json`, `installer\Output` не коммитятся.
- `NativeDisplayCapture`: выключенные, но физически подключённые мониторы не отбрасываются; `DISPLAY_DEVICE_DISCONNECT` учитывается end-to-end; `Active=false`, `Disconnected=false`, last-known режим, `DpiScale=100`, child `DeviceID`/EDID.
- `MonitorService`: сохранён no-arg `GetMonitors()`, добавлен `GetMonitors(bool includeDisabled)`; disconnected-фильтр всегда; no-arg apply-path не изменён; `SetPrimary` пропускает неактивные/отключённые.
- `Primary` для выключенных не сохраняется/не показывается: `mi.Primary=primary && active`, `em.Primary && on`, `mr.primary=em.Enabled && em.Primary`, `SchemeLayout Primary=... && Enabled`.
- `MainWindow.Scheme`: `CaptureAllMonitors` использует `GetMonitors(true)`, `em.Enabled=mi.Active`, `KnownMonitors` fallback сохранён; существующий `RenderScheme !on`, `ВЫКЛЮЧЕН`, `PanelBg`, `FgDim`, `Opacity=0.8`, `Canvas.SetZIndex=0`; активные мониторы не меняются.
- Формат данных не менялся; `userdata`, `app.*.json`, `*.scheme.json`, `*.cfg`, `presets.settings.json` не тронуты; apply-path не расширялась; «Применить» не нажималось; мониторы не перестраивались; GUI не запускался.
- Тесты: `tests\verify_disabled_monitor_scheme.ps1`, `verify_disconnected_monitor`, `verify_display_flags_*`, `verify_scheme_*`; `MSBUILD_EXIT=0`, `tests\run_verify_all.ps1` `HARNESS_FAIL=0`, `USERDATA_UNCHANGED=True`, `PRESETS_IDENTICAL=True`, `PASS graph.fresh`, `artifact.hashMatch`; review без critical/major, остаточные minor задокументированы.
- Артефакты макета сохранены в папке планов; спека/план `Tools\superpowers\specs|plans\2026-12-06-stage-124-disabled-monitors.md`.

## 0.2.1b - 06.12.2026

### Значительная оптимизация кода
- Значительно оптимизирован код без изменения поведения.

### Незначительные визуальные изменения
- Внесены незначительные визуальные изменения.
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
- Харнесы 	ests\verify_no3rd_*.ps1 (
erify_no3rd_native.ps1), fixtures .cfg/.dok, C# smoke; обновлены существующие харнесы. C# 5. Не коммитится/не пушится.Формат: версия содержит минимум три числа через точку; мелкая правка
увеличивает четвёртый компонент (`0.0.8.3b`, `0.0.8.4b`), крупная — третий
(`0.0.9b`). Суффикс `b` означает предварительный релиз и пишется слитно.
Единый источник версии — `build\version.txt`.

## 0.1.0.3b - 05.12.2026

### Что изменилось
- Карточки мониторов на вкладке «Схема» стали компактнее
- Выбор частоты монитора теперь из доступных значений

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
- Формат данных и поведение применения не изменены; харнес 
erify_profile_apply_toggles.ps1 дополнен шестью проверками.

## 0.0.19.12b — 29.11.2026

- Недоступные категории рядом с «Применить» теперь приглушаются до Opacity 0.45, как недоступные Яркость/Затемнение.
- Включённые и доступные категории, «Все три», сохранение флагов и применение не меняются.
- Формат данных не изменён; харнес 
erify_profile_apply_toggles.ps1 дополнен проверками disabled-стиля.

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
