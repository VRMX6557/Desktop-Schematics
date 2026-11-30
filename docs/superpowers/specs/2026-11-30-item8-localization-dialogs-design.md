# Пункт 8 — полная локализация и тёмные диалоги

Дата: 30.11.2026  
Версия релиза: `0.0.20.2b` (`ASSEMBLY=0.0.20.2`) — четвёртый компонент после параллельного релиза `0.0.20.1b`; перепроверить перед релизом.

## Намерение

Сейчас интерфейс смешанный: вкладки, статус и часть пунктов трея на английском, а внутренние подписи — на русском. Пользователь уточнил: «Если в настройках русский — всё на русском, если English — всё на английском». Цель — единообразие языка в обоих режимах, светлые стрелки подменю на тёмном фоне и диалоги подтверждения в стиле приложения.

## Подходы

1. **Полный перевод через существующую карту `Loc.T` / `Loc.Msg`.** Все запутанные строки переводятся в `Settings.cs`, вызовы в `App.xaml.cs` и `MainWindow.*.cs`都离不开 `Loc.T`. Плюс: один механизм на весь интерфейс, уже есть переключение темы/языка с пересозданием `MainWindow`. Минус: нужно покрыть ~47 вызовов `MessageBox.Show` и все пункты трея.
2. **Код-only `ThemedMessageBox : Window` + статический фасад вместо системного `MessageBox`.** Системный Win32-диалог не красится WPF-ресурсами; отдельный `Window` повторяет проверенный паттерн `RenameDialog.cs` и автоматически подхватывает активную тему. Альтернативы (подмена Win32-диалога, переиспользование `RenameDialog`) отклонены: первая невозможна без P/Invoke и owner-draw, вторая привносит чужую логику валидации.
3. **Переопределение `OnRenderArrow` в уже существующем `TrayMenuRenderer`.** Цвет стрелки задаёт `ToolStripProfessionalRenderer` через `SystemColors.ControlText` (чёрный), а не `ForeColor` и не палитра. Одно переопределение с `e.ArrowColor = e.Item.ForeColor` работает для всех подменю и обеих тем без новых констант. Альтернатива — ручная отрисовка треугольника через `FillPolygon` — избыточна для .NET 4.8.

Выбран вариант 1 + 2 + 3.

## Что делается

### 8а. Полная локализация RU/EN

Три системные причины смешенного языка (важнее отдельных строк):

1. `Loc.Msg` (`Settings.cs:729–746`) ищет подстроки внутри слов: из‑за ключей `Вс→Sun`, `да→yes`, `из→of` получается «Sunе tri», «уyesлены», «реyesктор». Перевод должен идти по **целой строке** (точное совпадение), а не по подстрокам.
2. `Localizer.Apply` (`Settings.cs:751–812`) не вызывается в `WindowPickerDialog`, `AboutDialog`, `ProfileDialog`; `ComboBoxItem.Content` в закрытом списке не попадает в визуальное дерево. Нужно вызвать локайзер в этих диалогах и явно локализовать элементы выпадающих списков.
3. Динамические подписи в `MainWindow.Scheme.cs:718–954` (`BuildEditorPanel`) и `MainWindow.Settings.cs` создаются литералами, минуя `Loc.T`. Все такие подписи перевести через `Loc.T`.

Действия:
- `Settings.cs`: дополнить словарь `En` (около строки 298) переводами для всех оставшихся русских строк; добавить `En["Да"]="Yes"`, `En["Нет"]="No"` при необходимости.
- `App.xaml.cs`: пункты трея «Показать», «Схемы», «Значки», «Окна», «Внешний вид», «Тема», «Язык», «Метки», «Система», «Журнал», «Удалить скриншоты», «Выход» создавать через `Loc.T(...)`; подменю «Профили/Схемы/Значки/Окна» — тоже. Сырые литералы «Тема»/«Язык» (687–688), «DesktopOK icons: » (525), «Windows: » (535), «ОШИБКА: » (542), «Профиль (трей): » (839) перевести.
- `MainWindow.*.cs` и диалоги: все сообщения проходят через `Loc.T` / `Loc.Msg`; русские литералы в `MessageBox.Show` недопустимы. Отдельно: «Выберите профиль.» (`MainWindow.Profiles.cs:424,509,516,532,569`), compat-сообщения (`Profiles.Compatibility.cs:90,95,97`), статусы схемы/значков/профилей, подписи редактора (`Основной монитор`, `Ориентация:`, `Частота (Гц):`, `Разрешение:`, `Вкл/Выкл`, `Яркость ⓘ`, `Затемнение`, `100 = скрыт` и др.).
- `EventDialog.xaml`, `HotkeyDialog.xaml`, `ProfileDialog.xaml`, `WindowPickerDialog.xaml`, `AboutDialog.xaml`: добавить недостающие ключи и вызвать `Localizer.Apply` в коде диалогов; `ComboBoxItem` перевести явно.
- Вкладки и статус «Готово.» уже локализуются — проверить, что в English-режиме нет русских остатков.
- Имена пользовательских данных («Все три», «Для стриминга» и т.п.) **не переводить** — это данные пользователя.

### 8б. Стрелки подменю трея

- `TrayColors.cs` (внутри `TrayMenuRenderer`): добавить `protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)` с `e.ArrowColor = e.Item != null ? e.Item.ForeColor : System.Drawing.SystemColors.ControlText;` перед `base.OnRenderArrow(e)`.
- `App.xaml.cs`, темы и `.csproj` не меняются; `ApplyTrayColors()` и `MakeLayoutSubmenu()` уже задают `ForeColor` для меню и подменю.

### 8в. Безопасное подтверждение удаления скриншотов

- `MainWindow.Settings.cs` (около строк 240–241): заменить `MessageBoxButton.YesNo` на диалог с «Отмена» как default/cancel и явно помеченной «Удалить» как основной кнопкой. Enter должен выбирать «Отмена», ESC — тоже отмену.

### 8г. Тёмный MessageBox

- Новый файл `Desktop Schematics\ThemedMessageBox.cs`: `public sealed class ThemedMessageBox : Window`, code-only, без XAML. Статический фасад:
  - `Show(Window owner, string message, string title, MessageBoxButton buttons, MessageBoxImage image)`
  - `Show(string message, string title, MessageBoxButton buttons, MessageBoxImage image)`
- Окно: `Owner`, `CenterOwner`/`CenterScreen`, `SizeToContent=WidthAndHeight`, `ResizeMode=NoResize`, `ShowInTaskbar=false`, фон через `SetResourceReference(Window.BackgroundProperty, "WindowBg")`, кнопки `OK`/`OKCancel`/`YesNo`/`YesNoCancel`, подписи через `Loc.T`, `Localizer.Apply(this)` после построения контента.
- `MonitorPresets.csproj`: одна строка `<Compile Include="ThemedMessageBox.cs" />` рядом с `TrayColors.cs`.
- Замена `MessageBox.Show(...)` → `ThemedMessageBox.Show(...)` в 26 вызовах в 14 файлах: `App.xaml.cs` (3), `MainWindow.Backup.cs` (5), `MainWindow.Scheme.cs` (3), `MainWindow.Profiles.cs` (2), `MainWindow.Events.cs` (2), `MainWindow.Icons.cs`, `MainWindow.Windows.cs`, `MainWindow.Hotkeys.cs`, `MainWindow.xaml.cs`, `MainWindow.Settings.cs`, `ProfileDialog.xaml.cs`, `RenameDialog.cs` (3), `ShotViewer.cs`, `ShotViewer.Compare.cs`.
- Важно для харнесов: подстрока `MessageBox.Show(` сохраняется внутри `ThemedMessageBox.Show(`, поэтому старые проверки её наличия не выявят пропуски — нужна отдельная проверка количества `ThemedMessageBox.Show(` и отсутствия чистых `System.Windows.MessageBox.Show(`.

## Ограничения

- C# 5 / .NET 4.8, классический MSBuild, без C# 6+ синтаксиса.
- `.ps1` только ASCII, русские строки через `U()`, без `Format-Table`.
- `userdata\`, `app.*.json`, `presets.settings.json` не трогать; «Применить» и перестройку мониторов не нажимать.
- GUI-проверка — только по данному разрешению: ровно 2 субагента на каждую задачу с навыком `impeccable`.
- Визуальный макет уже создан: `docs\superpowers\mockups\2026-11-30-ux8-before-after.jpg`; до его утверждения код не пишется.

## Что остаётся исполнителю

- TDD RED→GREEN харнесы: `verify_full_localization.ps1`, `verify_tray_arrows.ps1`, `verify_delete_screenshots_enter.ps1`, `verify_themed_messagebox.ps1`.
- Обновить агрегатор `tests\run_verify_all.ps1`, версию, `.iss`, README, CHANGELOG, spec `2026-11-21-data-policy-and-release.md`, ожидания харнесов версии.
- Сборка, деплой, установщик, граф, коммит без пуша.
- GUI: 2 субагента на каждую задачу (1–8) с `impeccable`, только после релиза.
