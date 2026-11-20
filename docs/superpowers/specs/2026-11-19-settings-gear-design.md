# Дизайн: вкладка «Настройки» в программе

## Намерение

Собрать все настройки программы в отдельную пятую вкладку в правом краю строки вкладок, вместо разрозненных кнопок в статус-баре и выпадающего меню. Состав пунктов согласован с пользователем.

## Решения пользователя

- Вкладка «Настройки» — пятая, у правого края строки вкладок. Заголовок — только слово «Настройки», без шестерёнки; отдельной кнопки-шестерёнки тоже нет.
- Вкладка содержит: тема, язык, автозапуск, метки ▣/◆, открыть папку данных, открыть журнал, показать/скрыть журнал, очистить журнал, «О программе».
- При смене темы или языка окно по-прежнему пересоздаётся, но после этого открывается та же вкладка, которая была открыта до пересоздания.

## Подходы

1. **Пятая вкладка в существующем `TabControl` (выбран).** Добавляется `TabItem` после «Сценариев»; кастомный шаблон `TabControl` в `Dark.xaml`/`Light.xaml` не трогается — вкладка автоматически подхватывает общий стиль.
2. Overlay-кнопка ⚙ с `ContextMenu` поверх вкладок (первый вариант). Отвергнуто пользователем: заменено на вкладку.
3. Отказ от пересоздания окна при смене темы. Отвергнуто: все кисти в XAML — `StaticResource`; без массового перевода на `DynamicResource` старое окно не перекрасится. Язык можно применить на месте через `Localizer.Apply`, но часть текстов задаётся в коде, что даёт непоследовательный результат. Поэтому пересоздание сохраняется, а открытая вкладка восстанавливается.

## Детали реализации

### XAML (`MainWindow.xaml`)

- После `TabItem` «Сценарии» (до закрытия `TabControl` в строке 479) добавить:
  `<TabItem Header="Настройки">` с `ScrollViewer` и вертикальным `StackPanel` секций.
- Секции с подзаголовками: «Внешний вид» (тема, язык, метки), «Система» (автозапуск, папка данных), «Журнал» (открыть, показать/скрыть, очистить), «О программе» (кнопка).
- Элементы: `BtnSettingsTheme` (Content «☾ Тёмная» / «☀ Светлая»), `SettingsLang` (Content «RU» / «EN»), `SettingsAutostart` (CheckBox), `SettingsMarks` (CheckBox), `BtnSettingsOpenFolder`, `BtnSettingsOpenLog`, `SettingsShowLog` (CheckBox), `BtnSettingsClearLog`, `BtnAbout`.
- У TextBlock «Журнал:» (строка 234) добавить `x:Name="LogLabel"` для синхронного скрытия с `LogBox`.
- Статус-бар (`BtnTheme`, `BtnLang`, `AutostartBox`) оставить без изменений как быстрый доступ — пользователь не просил его убирать.

### Код (`Settings.cs`)

- Новый класс `AppUiSettings`: файл `app.ui.settings.json` в `Tools.Root`, ключи `marks` и `showLog` (по умолчанию `true`), чтение/запись через `JavaScriptSerializer` и `Tools.WriteTextAtomic`. Не писать в `app.settings.json` — реальные привязки пользователя остаются побайтово неизменными.
- `NameMarks.With()`: если `AppUiSettings.Marks == false`, возвращать имя без префикса; `Strip()` не менять. Метки останутся только в интерфейсе, в файлы не попадут.
- В `Loc.En` добавить новые строки: «Настройки», «Метки ▣/◆», «Открыть папку», «Открыть журнал», «Показать журнал», «Скрыть журнал», «Очистить журнал», «О программе», «Внешний вид», «Система», «Журнал», «Тёмная», «Светлая», «Версия», «Программа», «Путь программы», «Путь журнала».

### Код (`App.xaml.cs`)

- В `RebuildUi()` запомнить `old.MainTabs.SelectedIndex`, после `ShowMain()` присвоить его новому окну с проверкой границ (`Math.Min(index, Items.Count - 1)`). Если старого окна нет — ничего не делать.
- `SwitchTheme()`/`SwitchLang()` не меняются.

### Код (`MainWindow.xaml.cs`)

- В конструкторе после `Localizer.Apply`: инициализировать `SettingsAutostart.IsChecked = AutoStart.IsEnabled()` (с `_suppress`), `SettingsMarks.IsChecked = AppUiSettings.Marks`, `SettingsShowLog.IsChecked = AppUiSettings.ShowLog`, применить `LogLabel/LogBox.Visibility`, обновить подписи кнопок темы/языка через `RefreshSettingsUi()`.
- `RefreshSettingsUi()`: проставить Content кнопок («☾ Тёмная»/«☀ Светлая», «RU»/«EN»), состояние чекбоксов и видимость журнала; вызывается в конструкторе и после сохранения настроек.
- Обработчики:
  - `SettingsTheme_Click` → `((App)Application.Current).SwitchTheme()`.
  - `SettingsLang_Click` → `((App)Application.Current).SwitchLang()`.
  - `SettingsAutostart_Changed` → `AutoStart.Set(on)` + `AutostartBox.IsChecked = on` + статус (аналог `Autostart_Changed`), с защитой `_suppress`.
  - `SettingsMarks_Changed` → `AppUiSettings.Marks = on`, затем `RefreshPresets()`, `RefreshIconLibrary()`, `RefreshHotkeys()` (обновить `DisplayName`).
  - `SettingsShowLog_Changed` → `AppUiSettings.ShowLog = on`, `LogLabel.Visibility`/`LogBox.Visibility`.
  - `BtnSettingsOpenFolder_Click` → `Process.Start("explorer.exe", Tools.Root)` (как `EmptyViewRoot_Click`).
  - `BtnSettingsOpenLog_Click` → открыть `%TEMP%\DesktopSchematics.log` через `Process.Start` с обработкой ошибок.
  - `BtnSettingsClearLog_Click` → `File.WriteAllText(logPath, "")` и `LogBox.Clear()` (подтверждение не требуется — пользователь просил просто очистку).
  - `BtnAbout_Click` → `MessageBox.Show` с названием, версией сборки (`Assembly.GetExecutingAssembly().GetName().Version`), путями программы и журнала.

## Проверка

- Обновить `verify_hotkey_cards.ps1`: наличие вкладки, всех девяти контролов, `AppUiSettings`, условных меток, восстановления вкладки в `RebuildUi`, новых ключей `Loc.En`.
- Сборка `MSBUILD_EXIT=0` (только известные MSB3644/MSB3270), харнесс `RESULT=PASS`.
- Визуально: вкладка крайняя справа, все контролы работают; метки выключаются/включаются без изменения имён файлов; журнал скрывается/показывается; после смены темы/языка открывается вкладка «Настройки».
- `PRESETS_IDENTICAL=True`, `SETTINGS_IDENTICAL=True`; мониторы не перестраиваются.
