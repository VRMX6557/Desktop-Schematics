using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace MonitorPresets
{
    // Диалог ручного выбора внешних окон: пользователь отмечает галочками нужные
    // окна из списка открытых (Процесс / Заголовок / Монитор). Чекбокс «Выбрать все»
    // ставит/снимает все галочки разом и пересчитывает своё состояние после ручных
    // изменений. В Result возвращаются только отмеченные окна.
    public partial class WindowPickerDialog : Window
    {
        class PickerRow : INotifyPropertyChanged
        {
            public WindowInfo Info;
            bool selected;

            public bool Selected
            {
                get { return selected; }
                set
                {
                    if (selected == value) return;
                    selected = value;
                    if (PropertyChanged != null)
                        PropertyChanged(this, new PropertyChangedEventArgs("Selected"));
                }
            }

            public string Proc { get { return Info.Proc; } }
            public string Title { get { return Info.Title; } }
            public string Monitor { get { return Info.Monitor; } }

            public event PropertyChangedEventHandler PropertyChanged;
        }

        readonly List<PickerRow> rows;
        bool updating;

        public List<WindowEntry> Result { get; private set; }
        public string Mode { get; private set; }

        // Пересчитанное состояние чекбокса «Выбрать все» (все ли строки отмечены).
        public bool AllChecked { get; private set; }

        public WindowPickerDialog(List<WindowInfo> windows, List<WindowEntry> selected)
        {
            InitializeComponent();

            rows = new List<PickerRow>();
            foreach (WindowInfo w in windows)
                rows.Add(new PickerRow { Info = w });

            // Сохраняем уже выбранные окна (при повторном вызове диалога).
            if (selected != null)
            {
                foreach (PickerRow r in rows)
                {
                    foreach (WindowEntry s in selected)
                    {
                        if (string.Equals(r.Info.Proc, s.Proc, StringComparison.OrdinalIgnoreCase) &&
                            string.Equals(r.Info.Title, s.Title, StringComparison.OrdinalIgnoreCase))
                        {
                            r.Selected = true;
                            break;
                        }
                    }
                }
            }

            WindowList.ItemsSource = rows;
            RecalcSelectAll();
            Localizer.Apply(this);
            Loaded += delegate { Localizer.Apply(this); };
        }

        void RecalcSelectAll()
        {
            bool all = rows.Count > 0;
            foreach (PickerRow r in rows)
            {
                if (!r.Selected) { all = false; break; }
            }
            AllChecked = all;
            updating = true;
            SelectAllCheck.IsChecked = all;
            updating = false;
        }

        void SelectAllCheck_Checked(object sender, RoutedEventArgs e)
        {
            if (updating) return;
            foreach (PickerRow r in rows) r.Selected = true;
            AllChecked = true;
        }

        void SelectAllCheck_Unchecked(object sender, RoutedEventArgs e)
        {
            if (updating) return;
            foreach (PickerRow r in rows) r.Selected = false;
            AllChecked = false;
        }

        void RowCheck_Click(object sender, RoutedEventArgs e)
        {
            RecalcSelectAll();
        }

        void WindowList_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (MonitorColumn == null) return;
            // Шапка и строки используют общие SharedSizeGroup; последняя колонка
            // растягивается на оставшееся место (учитываем чекбокс 28 и полосу прокрутки).
            double available = WindowList.ActualWidth - 4 - 28 - 170 - 224 - 17;
            if (available < 60) available = 60;
            MonitorColumn.Width = new GridLength(available);
        }

        void WindowList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Изменение выделения не меняет галочки, но состояние «Выбрать все»
            // пересчитываем на случай программных изменений списка.
            RecalcSelectAll();
        }

        void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            Result = new List<WindowEntry>();
            string mode = ModeCombo.SelectedIndex == 1 ? "MoveOnly" : "OpenAndMove";
            Mode = mode;
            foreach (PickerRow r in rows)
            {
                if (!r.Selected) continue;
                WindowInfo w = r.Info;
                Result.Add(new WindowEntry
                {
                    Proc = w.Proc,
                    Path = w.Path,
                    Title = w.Title,
                    Monitor = w.Monitor,
                    X = w.X,
                    Y = w.Y,
                    Width = w.Width,
                    Height = w.Height,
                    Minimized = w.Minimized,
                    Maximized = w.Maximized
                });
            }
            DialogResult = true;
        }

        void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
