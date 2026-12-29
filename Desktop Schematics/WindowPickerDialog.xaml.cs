using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.Win32;

namespace MonitorPresets
{
    // Диалог ручного выбора внешних окон: пользователь выбирает нужные окна
    // кликом по имени процесса в списке открытых (Процесс / Заголовок / Монитор).
    // Чекбокс «Выбрать все» выбирает/снимает все строки разом и пересчитывает своё
    // состояние после ручных изменений (в том числе смешанное: null = часть выбрана).
    // Счётчик «Выбрано N из M» показывает число выбранных из общего числа.
    // Имена мониторов берутся только через WindowLayoutStore.MonitorOf()
    // (custom + " (" + shortId + ")"). Выбранные строки подсвечиваются фоном,
    // привязанным к PickerRow.Selected (а не к ListBoxItem.IsSelected).
    // В Result возвращаются только отмеченные окна.
    public partial class WindowPickerDialog : Window
    {
        class PickerRow : INotifyPropertyChanged
        {
            public WindowInfo Info;
            public WindowEntry Original;   // сохранённая строка, если окно восстанавливается из раскладки
            public bool SavedOnly;         // окна нет в Enumerate, но оно есть в сохранённой раскладке
            bool selected;
            string monitor;

            public bool Selected
            {
                get { return selected; }
                set
                {
                    if (selected == value) return;
                    selected = value;
                    Notify("Selected");
                }
            }

            int desktop;
            public int Desktop
            {
                get { return desktop; }
                set { if (desktop == value) return; desktop = value; Notify("Desktop"); }
            }

            // Общие варианты «Не менять / Стол 1..N» для всех строк.
            public List<VirtualDesktopService.DesktopChoice> DesktopChoices { get; set; }

            bool showDesktop;

            // Последняя колонка показывает либо имя монитора, либо выбор стола.
            public Visibility MonitorVisibility { get { return showDesktop ? Visibility.Collapsed : Visibility.Visible; } }
            public Visibility DesktopVisibility { get { return showDesktop ? Visibility.Visible : Visibility.Collapsed; } }

            public void ShowDesktop(bool value)
            {
                if (showDesktop == value) return;
                showDesktop = value;
                Notify("MonitorVisibility");
                Notify("DesktopVisibility");
            }

            void Notify(string name)
            {
                if (PropertyChanged != null)
                    PropertyChanged(this, new PropertyChangedEventArgs(name));
            }

            public string Proc { get { return Info.Proc; } }
            public string Title { get { return Info.Title; } }

            // Имя монитора окна: только через WindowLayoutStore.MonitorOf().
            public string Monitor { get { return monitor; } set { monitor = value ?? ""; } }

            // Строка добавлена вручную по пути к локальному файлу (не открытое окно).
            // У таких строк монитор «—», открытого окна нет, полный путь в Info.Path.
            public bool Added;

            public event PropertyChangedEventHandler PropertyChanged;
        }

        // ---- Сохранённые / неоткрытые окна ----

        static PickerRow FindRow(IEnumerable<PickerRow> list, string proc, string title)
        {
            if (list == null) return null;
            string p = proc ?? "";
            string t = title ?? "";
            foreach (PickerRow r in list)
            {
                if (r == null || r.Info == null) continue;
                if (string.Equals(r.Info.Proc, p, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(r.Info.Title, t, StringComparison.OrdinalIgnoreCase))
                    return r;
            }
            return null;
        }

        static WindowEntry CopyWindowEntry(WindowEntry s)
        {
            return new WindowEntry
            {
                Proc = s.Proc ?? "",
                Path = s.Path ?? "",
                Title = s.Title ?? "",
                Monitor = s.Monitor ?? "",
                X = s.X, Y = s.Y, Width = s.Width, Height = s.Height,
                Minimized = s.Minimized, Maximized = s.Maximized,
                SourcePath = s.SourcePath ?? "",
                Desktop = s.Desktop
            };
        }

        static WindowInfo SavedToWindowInfo(WindowEntry s)
        {
            return new WindowInfo
            {
                Hwnd = IntPtr.Zero,
                Proc = s.Proc ?? "",
                Path = s.Path ?? "",
                Title = s.Title ?? "",
                Monitor = s.Monitor ?? "",
                X = s.X, Y = s.Y, Width = s.Width, Height = s.Height,
                Minimized = s.Minimized, Maximized = s.Maximized,
                Class = ""
            };
        }

        // ---- «Добавить» любой локальный файл ----

        // Допустимые типы файлов: программы и сценарии + ярлыки.
        static readonly string[] AddAllowedExtensions = new string[] { ".exe", ".bat", ".cmd", ".ps1", ".lnk" };

        // Фильтр OpenFileDialog (только по исходникам/кнопке «Обзор…»).
        const string AddFileFilter =
            "Исполняемые и сценарии (*.exe;*.bat;*.cmd;*.ps1;*.lnk)|*.exe;*.bat;*.cmd;*.ps1;*.lnk";

        // Монитор добавленной строки (нет открытого окна).
        const string AddedMonitor = "—";

        // Этап 123: «Добавить» принимает ЛЮБОЙ существующий файл, не только программы/сценарии.
        // AddAllowedExtensions сохраняется для безопасного запуска/фильтра; запуск проверяется отдельно.
        static bool IsAllowedAddExtension(string ext)
        {
            if (string.IsNullOrEmpty(ext)) return true;     // файл без расширения тоже можно добавить
            for (int i = 0; i < AddAllowedExtensions.Length; i++)
            {
                if (string.Equals(AddAllowedExtensions[i], ext, StringComparison.OrdinalIgnoreCase))
                { /* безопасный запускаемый тип, см. WindowLayoutStore.IsSafeLaunchPath */ }
            }
            return true;                                    // any file
        }

        readonly ObservableCollection<PickerRow> rows;

        bool updating;

        public List<WindowEntry> Result { get; private set; }
        public string Mode { get; private set; }

        // Пересчитанное состояние чекбокса «Выбрать все» (все ли строки отмечены).
        public bool AllChecked { get; private set; }

        // Этап 116: чекбокс «Запомнить свернутые». По умолчанию включён. Влияет только
        // на восстановление свёрнутых окон в свёрнутом виде, не на состав Result и снимок.
        public bool RememberMinimized { get; private set; }

        public WindowPickerDialog(List<WindowInfo> windows, List<WindowEntry> selected)
        {
            InitializeComponent();
            DialogFocus.Remember(this);

            RememberMinimized = true;

            rows = new ObservableCollection<PickerRow>();
            List<VirtualDesktopService.DesktopChoice> desktopChoices = VirtualDesktopService.Choices();

            if (windows != null)
            {
                foreach (WindowInfo w in windows)
                {
                    if (w == null) continue;
                    // Имя монитора только через MonitorOf(); фолбэк — WindowInfo.Monitor,
                    // которое само заполнено через MonitorOf() в Enumerate().
                    string monName;
                    if (w.Hwnd == IntPtr.Zero) monName = w.Monitor ?? "";
                    else monName = WindowLayoutStore.MonitorOf(w.Hwnd);
                    if (string.IsNullOrEmpty(monName)) monName = w.Monitor ?? "";
                    rows.Add(new PickerRow { Info = w, Monitor = monName, DesktopChoices = desktopChoices });
                }
            }

            // Сохраняем уже выбранные окна (при повторном вызове диалога).
            if (selected != null)
            {
                foreach (WindowEntry s in selected)
                {
                    if (s == null) continue;
                    PickerRow match = FindRow(rows, s.Proc, s.Title);
                    if (match != null)
                    {
                        match.Selected = true;
                        match.Desktop = s.Desktop;
                        match.Original = CopyWindowEntry(s);
                    }
                    else
                    {
                        // Сохранённое окно сейчас не открыто (в т.ч. cloaked / на другом столе /
                        // disconnected): показываем его выбранным, не теряя. Можно снять.
                        match = new PickerRow
                        {
                            Info = SavedToWindowInfo(s),
                            Monitor = s.Monitor ?? "",
                            DesktopChoices = desktopChoices,
                            Selected = true,
                            Desktop = s.Desktop,
                            Original = CopyWindowEntry(s),
                            SavedOnly = true
                        };
                        rows.Add(match);
                    }
                }
            }

            WindowList.ItemsSource = rows;
            RecalcSelectAll();
            Localizer.Apply(this);
            Loaded += delegate { Localizer.Apply(this); };
        }

        // --- Счётчик «Выбрано N из M» ---

        void UpdateCounter(int total, int selected)
        {
            if (CounterText == null) return;
            CounterText.Text = string.Format("Выбрано {0} из {1}", selected, total);
        }

        // --- Подсчёт ---

        int SelectedCount()
        {
            int n = 0;
            foreach (PickerRow r in rows) if (r.Selected) n++;
            return n;
        }

        // --- «Выбрать все» ---

        void RecalcSelectAll()
        {
            int total = rows.Count;
            int selected = SelectedCount();
            bool all = total > 0 && selected == total;

            AllChecked = all;

            updating = true;
            // Смешанное состояние: часть окон отмечена -> null (indeterminate).
            // true — все; false — ни одного. IsThreeState пользователя выключен.
            if (selected == 0) SelectAllCheck.IsChecked = false;
            else if (all) SelectAllCheck.IsChecked = true;
            else SelectAllCheck.IsChecked = null;
            updating = false;

            UpdateCounter(total, selected);
        }

        void SelectAllCheck_Checked(object sender, RoutedEventArgs e)
        {
            if (updating) return;
            foreach (PickerRow r in rows) r.Selected = true;
            RecalcSelectAll();
        }

        void SelectAllCheck_Unchecked(object sender, RoutedEventArgs e)
        {
            if (updating) return;
            foreach (PickerRow r in rows) r.Selected = false;
            RecalcSelectAll();
        }

        void RowProc_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            FrameworkElement el = sender as FrameworkElement;
            if (el == null) return;
            PickerRow row = el.DataContext as PickerRow;
            if (row == null) return;
            row.Selected = !row.Selected;
            RecalcSelectAll();
            e.Handled = true;
        }

        // Этап 127: переключатель «Монитор / Рабочий стол» в шапке колонки.
        void PickerMode_Checked(object sender, RoutedEventArgs e)
        {
            if (rows == null) return;
            bool desktop = DesktopModeButton != null && DesktopModeButton.IsChecked == true;
            foreach (PickerRow r in rows) r.ShowDesktop(desktop);
        }

        void WindowList_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (MonitorColumn == null) return;
            // Шапка и строки используют общие SharedSizeGroup. Последняя колонка
            // должна заканчиваться у правой рамки списка: правое поле шапки больше
            // не резервирует место под полосу прокрутки.
            Grid headerGrid = ModeTogglePanel == null ? null : ModeTogglePanel.Parent as Grid;
            double available = headerGrid != null && headerGrid.ActualWidth > 142 + 208
                ? headerGrid.ActualWidth - 142 - 208
                : WindowList.ActualWidth - 7 - 142 - 208 - 1;
            // Гарантия отсутствия обрезки: колонка не уже самого переключателя.
            if (ModeTogglePanel != null)
            {
                // Сегмент растянут на всю колонку; замеряем его естественную ширину,
                // чтобы гарантия не читала уже растянутое значение DesiredSize.
                ModeTogglePanel.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
                double need = ModeTogglePanel.DesiredSize.Width + 12;
                if (available < need) available = need;
            }
            if (available < 130) available = 130;
            MonitorColumn.Width = new GridLength(available);
        }

        void WindowList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Изменение выделения ListBox не меняет выбор строк;
            // состояние «Выбрать все» и счётчик пересчитываем на случай
            // программных изменений списка. Выбор ведёт PickerRow.Selected.
            RecalcSelectAll();
        }

        // --- «Добавить» любой локальный файл ---

        void AddButton_Click(object sender, RoutedEventArgs e)
        {
            // Раскрыть/закрыть встроенную панель. При раскрытии — пустое поле.
            bool open = AddPanel.Visibility != Visibility.Visible;
            AddPanel.Visibility = open ? Visibility.Visible : Visibility.Collapsed;
            if (open)
            {
                AddPathBox.Text = "";
                UpdateAddConfirmEnabled();
                AddPathBox.Focus();
            }
        }

        void AddPathBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateAddConfirmEnabled();
        }

        // Подтверждение «Добавить» неактивно при пустом поле.
        void UpdateAddConfirmEnabled()
        {
            if (AddConfirmButton == null || AddPathBox == null) return;
            AddConfirmButton.IsEnabled = !string.IsNullOrWhiteSpace(AddPathBox.Text);
        }

        void AddBrowseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                OpenFileDialog dlg = new OpenFileDialog();
                dlg.Filter = Loc.T(AddFileFilter) + "|All files (*.*)|*.*";   // + any file (*.*)
                dlg.CheckFileExists = true;
                dlg.Multiselect = false;
                dlg.Title = Loc.T("Путь к файлу:");
                bool? ok = dlg.ShowDialog(this);
                if (ok == true && !string.IsNullOrEmpty(dlg.FileName))
                {
                    if (IsAllowedAddExtension(System.IO.Path.GetExtension(dlg.FileName)))
                        AddPathBox.Text = dlg.FileName;
                }
            }
            catch (Exception ex) { Log.Write("add process browse: " + ex.Message); }
        }

        // --- Drag-and-drop в зону «Добавить» (.lnk/.exe/.bat/.cmd/.ps1) ---

        void AddDropZone_DragOver(object sender, DragEventArgs e)
        {
            try
            {
                e.Effects = HasDropFile(e) ? DragDropEffects.Copy : DragDropEffects.None;
                e.Handled = true;
            }
            catch (Exception ex) { Log.Write("add process dragover: " + ex.Message); e.Effects = DragDropEffects.None; e.Handled = true; }
        }

        void AddDropZone_DragLeave(object sender, DragEventArgs e)
        {
            // Ничего не меняем; состояние зоны восстанавливается по умолчанию.
            e.Handled = true;
        }

        void AddDropZone_Drop(object sender, DragEventArgs e)
        {
            try
            {
                e.Handled = true;
                string file = FirstDropFile(e);
                if (string.IsNullOrEmpty(file)) return;
                if (!IsAllowedAddExtension(System.IO.Path.GetExtension(file))) return;
                AddPathBox.Text = file;                     // перетаскивание кладёт путь в поле
                UpdateAddConfirmEnabled();
            }
            catch (Exception ex) { Log.Write("add process drop: " + ex.Message); }
        }

        bool HasDropFile(DragEventArgs e)
        {
            return FirstDropFile(e) != null;
        }

        // Первый перетащенный файл допустимого типа (.lnk/.exe/.bat/.cmd/.ps1) или null.
        string FirstDropFile(DragEventArgs e)
        {
            if (e == null || e.Data == null) return null;
            if (!e.Data.GetDataPresent(DataFormats.FileDrop)) return null;
            string[] files = e.Data.GetData(DataFormats.FileDrop) as string[];
            if (files == null) return null;
            for (int i = 0; i < files.Length; i++)
            {
                string f = files[i];
                if (string.IsNullOrEmpty(f)) continue;
                if (!System.IO.File.Exists(f)) continue;
                if (IsAllowedAddExtension(System.IO.Path.GetExtension(f))) return f;
            }
            return null;
        }

        void AddCancelButton_Click(object sender, RoutedEventArgs e)
        {
            // Отмена: закрыть панель, ничего не добавлять.
            AddPanel.Visibility = Visibility.Collapsed;
            AddPathBox.Text = "";
            UpdateAddConfirmEnabled();
        }

        void AddConfirmButton_Click(object sender, RoutedEventArgs e)
        {
            string raw = AddPathBox.Text == null ? "" : AddPathBox.Text.Trim();
            if (raw.Length == 0) return;                     // «Добавить» неактивна при пустом поле
            if (AddProcessFromPath(raw))
            {
                // После добавления закрываем панель и очищаем поле.
                AddPanel.Visibility = Visibility.Collapsed;
                AddPathBox.Text = "";
                UpdateAddConfirmEnabled();
            }
        }

        // Создаёт новую отмеченную строку из пути к локальному файлу.
        // Процесс = имя файла без расширения; Заголовок = имя файла с расширением;
        // Монитор = «—»; полный путь сохраняется для запуска (Path + SourcePath).
        bool AddProcessFromPath(string rawPath)
        {
            string path = rawPath == null ? "" : rawPath.Trim();
            if (path.Length == 0) return false;
            // Снять обрамляющие кавычки, если вставлен путь вида "C:\Tools\myfile.exe".
            if (path.Length >= 2 && path[0] == '"' && path[path.Length - 1] == '"')
                path = path.Substring(1, path.Length - 2).Trim();
            if (path.Length == 0) return false;

            string full;
            try { full = System.IO.Path.GetFullPath(path); }
            catch (Exception ex) { Log.Write("add process path: " + ex.Message); return false; }

            string ext = System.IO.Path.GetExtension(full);
            if (!IsAllowedAddExtension(ext)) { Log.Write("add process rejected type: " + full); return false; }
            // Этап 123: любой файл, но он должен существовать (не каталог).
            if (!System.IO.File.Exists(full)) { Log.Write("add file not found: " + full); return false; }

            string fileName = System.IO.Path.GetFileName(full);
            if (string.IsNullOrEmpty(fileName)) return false;
            string proc = System.IO.Path.GetFileNameWithoutExtension(full);
            if (string.IsNullOrEmpty(proc)) proc = fileName;

            var info = new WindowInfo
            {
                Hwnd = IntPtr.Zero,
                Proc = proc,
                Path = full,                 // полный путь для запуска
                Title = fileName,            // имя файла с расширением
                Monitor = AddedMonitor,      // «—»
                X = 0, Y = 0, Width = 0, Height = 0,
                Minimized = false,
                Maximized = false
            };

            var row = new PickerRow { Info = info, Monitor = AddedMonitor, Added = true, DesktopChoices = VirtualDesktopService.Choices() };
            row.Selected = true;             // строка выбрана
            rows.Add(row);

            // Счётчик «Выбрано N из M», «Выбрать все», выделение пересчитываем.
            // Выделить добавленную строку в ListBox.
            if (WindowList != null)
            {
                WindowList.SelectedItem = row;
                WindowList.ScrollIntoView(row);
            }
            RecalcSelectAll();
            return true;
        }

        void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            Result = new List<WindowEntry>();
            string mode = OpenAppsCheck.IsChecked == true ? "OpenAndMove" : "MoveOnly";
            Mode = mode;
            // Этап 116: флаг «Запомнить свернутые». По умолчанию включён.
            RememberMinimized = RememberMinimizedCheck.IsChecked == true;
            foreach (PickerRow r in rows)
            {
                if (!r.Selected) continue;
                WindowInfo w = r.Info;
                // Saved-only окно не теряем и не пересоздаём из пустого WindowInfo:
                // сохраняем все уже записанные поля, меняется только Selected (снятие)
                // или Desktop, доступный в picker.
                if (r.SavedOnly && r.Original != null)
                {
                    WindowEntry copy = CopyWindowEntry(r.Original);
                    copy.Desktop = r.Desktop;
                    Result.Add(copy);
                    continue;
                }
                Result.Add(new WindowEntry
                {
                    Proc = w.Proc ?? "",
                    Path = w.Path ?? "",
                    Title = w.Title ?? "",
                    Monitor = r.Added ? AddedMonitor : (w.Monitor ?? ""),
                    X = w.X,
                    Y = w.Y,
                    Width = w.Width,
                    Height = w.Height,
                    Minimized = w.Minimized,
                    Maximized = w.Maximized,
                    // Добавленный файл: полный путь для открытия/запуска; для уже
                    // сохранённых окон SourcePath не теряем.
                    SourcePath = r.Added ? (w.Path ?? "") : (r.Original == null ? "" : (r.Original.SourcePath ?? "")),
                    Desktop = r.Desktop
                });
            }
            // Вызывающий код создаёт WindowLayout сам и передаёт в WindowLayoutStore.Save;
            // передаём флаг одноразово, не меняя сигнатур вызывающего кода. Без выбранных
            // окон раскладка не сохраняется — не оставляем флаг «висеть» для следующего Save.
            if (Result.Count > 0) WindowLayoutStore.pendingRememberMinimized = RememberMinimized;
            DialogResult = true;
        }

        void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            // Этап 116: отмена диалога не передаёт флаг.
            WindowLayoutStore.pendingRememberMinimized = null;
            DialogResult = false;
        }
    }
}
