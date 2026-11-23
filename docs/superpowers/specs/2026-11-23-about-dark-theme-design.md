# Дизайн: тёмная тема окна «О программе»

Дата: 23.11.2026
Статус: одобрен пользователем («Делай», 23.11.2026)

## Намерение

Окно «О программе» сейчас — системный `MessageBox.Show` со светлой темой,
которая не следует за темой приложения. Пользователь просит оформить его
в тёмной теме приложения, добавить строку «Разработчик: VRMX» сразу под
«Программа», сделать «VRMX» ссылкой на GitHub и убрать кнопку «ОК».

## Решение

- Системный `MessageBox.Show` в `BtnAbout_Click` (`MainWindow.xaml.cs` L205-215)
  заменяется на собственную WPF-форму `AboutDialog.xaml` / `AboutDialog.xaml.cs`.
  `BtnAbout_Click` создаёт диалог с `Owner = this` и вызывает `ShowDialog()`.
- Окно строится по шаблону `EventDialog.xaml`: `Window`, `Icon="appicon.ico"`,
  `Width="460"`, `SizeToContent="Height"`, `ResizeMode="NoResize"`,
  `WindowStartupLocation="CenterOwner"`, `ShowInTaskbar="False"`,
  `FontFamily="Segoe UI" FontSize="12"`.
- Фон и цвета задаются через `DynamicResource` (`WindowBg`, `PanelBg`,
  `BorderCol`, `Fg`, `FgDim`, `Accent`), чтобы окно следовало за переключением
  темы в `App.xaml.cs` (MergedDictionaries). По умолчанию активна Dark.xaml:
  `WindowBg #FF252528`, `PanelBg #FF1E1E20`, `Fg #FFE1E1E1`, `Accent #FF0E8CD5`.
- Иконка-информация: синий круг `#0E8CD5` с белым «i».
- Шесть строк в точном порядке:
  1. `Программа: Desktop Schematics`
  2. `Разработчик: VRMX` — «VRMX» кликабельная ссылка на
     `https://github.com/VRMX6557`, акцентный цвет, подчёркивание, открытие
     во внешнем браузере через `Hyperlink.RequestNavigate` → `Process.Start`.
  3. `Версия: <AppVersion()>`
  4. `Дата сборки: <BuildDate>`
  5. `Путь программы: <Tools.Root>`
  6. `Путь журнала: <Path.Combine(Path.GetTempPath(), "DesktopSchematics.log")>`
- Кнопки «ОК» нет. Закрытие — крестиком заголовка или клавишей Esc
  (`KeyDown` → `Close()`); WPF не закрывает окно по Esc без кнопки `IsCancel`.
- Для английского режима в `Loc.En` добавлен ключ `Разработчик → Developer`
  (уже внесён в `Settings.cs` L524).

## Подходы

- **Избран: собственный WPF-диалог.** Единственный способ краситься
  ресурсами темы приложения и разместить гиперссылку внутри строки.
- Отклонён: `P/Invoke SetWindowTheme` для системного MessageBox — не даёт
  управления содержимым и ссылкой, хрупок.
- Отклонён: сторонние библиотеки — лишняя зависимость ради одного окна.

## Релиз

Мелкая правка → четвёртый компонент версии: `0.0.12.7b`,
`ASSEMBLY=0.0.12.7`. Установщик `DS_0.0.12.7b_setup.exe`.
После реализации: RED→GREEN, сборка, деплой, установщик, обновление Графа,
полный прогон, GUI-проверка по разрешению «GUI разрешаю до и после
исправления», коммит.

## Скриншоты и макет

- «До»: `docs/superpowers/screenshots/about-before.png` (системный MessageBox).
- Макет: `.superpowers/brainstorm/1190-1795420698/content/about-dark-theme-v1.html`.
- Итоговый: `docs/superpowers/screenshots/about-dark-theme-link.png`.
