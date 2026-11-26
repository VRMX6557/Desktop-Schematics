# Дизайн: исправление темы popup календаря

Дата: 26.11.2026. Короткий дизайн для небольшого исправления.

## Намерение
После правки 0.0.15.6b popup календаря в диалоге «Событие» («По расписанию» → «Один раз») по-прежнему рисуется системным Aero-шаблоном: белая рамка 2 px `#FFFFFF`, дни недели и стрелки `#333333` (контраст 1.1–1.3:1). Нужно, чтобы календарь использовал кастомный тёмный шаблон `CalendarItem`, не изменив геометрию (popup 180×158, сетка 7×6) и совместимость со светлой темой.

## Цели
- Стиль `DarkCalendarItemStyle` разрешается в визуальном дереве popup.
- Рамка, заголовки дней и стрелки используют токены темы (`BorderCol`, `Fg`), а не системные кисти.
- Неактивные даты приглушаются и через `TextElement.Foreground`.
- Сохранены все существующие XAML-контракты харнесов и формат данных.

## Не-цели
- Не трогать `Placement`, `MenuDropAlignment` и Z-порядок popup (это системное поведение).
- Не менять размеры/отступы/шрифты календаря.
- Не трогать `userdata\`, `app.*.json`, формат даты в `EventDialog.xaml.cs`.

## Ограничения
- C# 5 / .NET 4.8, WPF, классический MSBuild.
- `App.xaml.cs:486–488` пересоздаёт `MergedDictionaries` при смене темы → внутри `Common.xaml` нельзя использовать `StaticResource` для темовых кистей; только `DynamicResource` или литералы.
- `.ps1` только ASCII, без `Format-Table`, русские строки через `U()`.

## Подходы
1. **Минимальная подмена цветов (отклонён):** поменять hex-литералы на месте. При системном шаблоне `CalendarItem` эффект нулевой — дефект остаётся.
2. **C#-обход через визуальное дерево (отклонён):** вешать кисти на `CalendarOpened`; хрупко, требует повтора при смене месяца/темы.
3. **Вынесение стиля на верхний уровень `Common.xaml` (выбран):** `DatePicker.OnApplyTemplate()` подменяет содержимое `Popup` на `_calendar`, поэтому `Border.Resources` внутри шаблона недостижим. Перенос `DarkCalendarItemStyle` в ресурсы upper-level делает `DynamicResource` разрешимым; ссылка `CalendarItemStyle="{DynamicResource DarkCalendarItemStyle}"` и токены кистей сохраняются. Риск низкий/средний; единственный вариант, устраняющий первопричину.

## Решение
Перенести `DarkCalendarItemStyle` из `Border.Resources` (Common.xaml:610–759) на верхний уровень сразу после `DarkCalendarStyle`; оставить `CalendarItemStyle="{DynamicResource DarkCalendarItemStyle}"` на `PART_Calendar` и `BorderBrush="{DynamicResource BorderCol}"` / `BorderThickness="1"`. Добавить `TextElement.Foreground="{DynamicResource Fg}"` в `DayTitleTemplate` и в `DarkCalendarDayButtonStyle` (базовый set и триггер `IsInactive`). Не трогать Width/Height/Margin/FontSize и `Placement`.

## Проверка
- RED→GREEN: новый харнес `tests\verify_calendar_item_theme.ps1` проверяет структуру XAML; существующие харнесы остаются зелёными.
- Сборка, версия 0.0.15.8b, установщик, деплой, Граф, коммит — автоматически после GREEN.
- Затем (по отдельному разрешению пользователя) повторная GUI-проверка 5 агентами с `impeccable` + пиксельный замер.
