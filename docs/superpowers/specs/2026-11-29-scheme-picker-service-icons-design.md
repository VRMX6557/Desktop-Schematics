# Design — иконки служебных пунктов пикера «Схема расположения»

Дата: 29.11.2026  
Макет: `docs/prototypes/empty-scheme-icon-mockup.html` / `.png` — одобрен пользователем 29.11.2026.

## Намерение

В комбобоксе «Схема расположения» первый пункт сейчас отображается голым текстом `-`, а пункт «Создать» — текстом без иконки. Пользователь попросил: у пустого пункта showing серая иконка схемы без текста, у «Создать» — значок «+». Внутренние имена и логика выбора/сброса/создания должны остаться прежними.

## Цели

- Пустой пункт: та же геометрия монитора, что у схем, нейтральный серый цвет, без текстовой метки `-` в UI.
- «Создать»: геометрия «+» в акцентном цвете темы, подпись «Создать» остаётся.
- Окраска现存 схем (синий/жёлтый/фиолетовый/двухцветный) и автоподгон ширины пикера не меняются.
- Внутреннее имя `-` сохраняется: по нему работают `SchemePicker_SelectionChanged`, сброс и проверки при сохранении.

## Не-цели

- Не трогать цветовую кодировку данных схем (P1 из GUI-5) и расхождение цвета в закрытом пикере после сохранения (P2 из GUI-5) — отдельные решения пользователя.
- Не исправлять deferred-дефект полужирности «Создать» без отдельного указания.
- Не менять форматы данных, `userdata\`, `app.*.json`, не нажимать «Применить».

## Ограничения

- C# 5, классический MSBuild, AnyCPU.
- `.ps1` — только ASCII, без `Format-Table`; русские строки через `U()`.
- Иконки рисуются в `ComboBox.ItemTemplate` (`MainWindow.xaml:519–529`) через `MarkIconConverter` (геометрия) и `SchemeIconBrushConverter` (цвет).
- Окраска пикера не зависит от `AppUiSettings.Marks`.

## Подходы

1. **Два новых значения `NameKind` (выбран).** `NoScheme` для пустого пункта и `CreateScheme` для «Создать» добавляются в конец enum; конвертеры возвращают для них геометрию и кисть; `DataTrigger` в `ItemTemplate` скрывает TextBlock только у `NoScheme`. Плюсы: типы различаются по смыслу, не смешиваются с `NameKind.None` («нет иконки») и не требуют проверок по тексту; внутреннее имя `-` остаётся. Минусы: два новых значения enum и две новые кисти в каждой теме.
2.Перегрузить `NameKind.None` проверкой текста (`-` против `PickerCreateText`). Отклонено: смешивает等不同 состояния в одном типе и ломает контракт `MarkIconConverter`/`SchemeIconBrushConverter`.
3. Добавить bool-флаги в `MarkedName`. Отклонено: дублирует `Kind`, требует править `Equals`/`GetHashCode` и все конструкторы.

Выбран подход 1: он изолирует изменение в пикере и не затрагивает остальные списки, где используется `MarkVisual`.

## Решения (как реализовать)

- `Settings.cs`: `enum NameKind` дополнить `NoScheme`, `CreateScheme` в конце.
- `Themes/Common.xaml`: добавить `CreateMarkGeometry` с figures `M6,1 L6,11 M1,6 L11,6` (12×12, в стиле остальных глифов).
- `Themes/Dark.xaml`: `EmptySchemeIconBrush` = `#FFC8C8CE`, `CreateSchemeIconBrush` = `#FF0E8CD5` (как `Accent`). Первоначально был `#FF8A8A92`, но повторная GUI-проверка подняла P2 контраста (2.61:1 на выделении) — цвет усилен до 5.37:1.
- `Themes/Light.xaml`: `EmptySchemeIconBrush` = `#FF404048`, `CreateSchemeIconBrush` = `#FF0E75BC` (как `Accent`). Был `#FF9A9AA0`, усилен с 2.80:1 до 10.27:1 на белом.
- `MarkIconConverter.cs`: `NoScheme → SchemeMarkGeometry`, `CreateScheme → CreateMarkGeometry`; `None → null` как раньше.
- `SchemeIconBrushConverter.cs`: `NoScheme → EmptySchemeIconBrush`, `CreateScheme → CreateSchemeIconBrush`; остальные ветви без изменений.
- `MainWindow.Scheme.cs`: `RefreshSchemePicker()` создаёт пустой пункт как `new MarkedName(NameKind.NoScheme, "-")`, «Создать» как `new MarkedName(NameKind.CreateScheme, PickerCreateText)`.
- `MainWindow.xaml`: в `ItemTemplate` добавить `DataTrigger` по `Kind == NoScheme`, который ставит `TextBlock.Visibility = Collapsed`; `TextBlock Text="{Binding Text}"` сохраняется для всех остальных пунктов.

## Что остаётся реализатору

План, RED-харнес, TDD RED→GREEN, сборка, релиз 0.0.17.25b, ровно 5 GUI-субагентов после релиза.

## Итог повторной GUI-проверки и второй fix-pass

Пять субагентов (`GUI 5`) подтвердили: P0 нет, визуальная часть и содержимое пикера соответствуют макету, основной P2 контраста устранён. Одновременно найдены остатки старой name-based логики: `SchemeNameFromMenu` и `MainTabs_SelectionChanged` сравнивали имя `-` вместо `Kind`, а create/rename/duplicate Assign-или `SelectedItem` без флагов данных. Это исправлено в `0.0.17.25b`: служебные пункты везде различаются только `NameKind`, а реальный item берётся через `IndexOf(saved)` с `HasBrightnessData`/`HasDimmingData`. Не изменены (нужно отдельное одобрение макета или наследие): обрезка очень длинных имён без ellipsis, различие пустого слота и схемы без данных только цветом, жирность/контраст плюса «Создать».
