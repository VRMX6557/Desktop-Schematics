using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace MonitorPresets
{
    public partial class PresetDialog : Window
    {
        public Preset Result;

        List<MonitorInfo> mons;
        Preset editing;

        class Row
        {
            public MonitorInfo Info;
            public CheckBox EnabledBox;
            public CheckBox PrimaryBox;
            public bool WasEnabled;
            public bool WasPrimary;
        }

        List<Row> rows = new List<Row>();
        bool updatingPrimary;

        public PresetDialog(List<MonitorInfo> captured, Preset presetToEdit)
        {
            InitializeComponent();
            Localizer.Apply(this);
            mons = captured;
            editing = presetToEdit;

            if (editing != null)
            {
                this.Title = Loc.T("Изменить пресет: ") + NameMarks.PresetName(editing.name);
                NameBox.Text = NameMarks.PresetName(editing.name);
                ExtendFirstBox.IsChecked = editing.extendFirst;
                DesktopOkBox.IsChecked = editing.desktopok;
            }
            else
            {
                NameBox.Text = NameMarks.Preset;
            }
            BuildRows();
            Loaded += delegate { NameBox.Focus(); NameBox.SelectAll(); };
        }

        void BuildRows()
        {
            MonList.Children.Clear();
            rows.Clear();
            foreach (MonitorInfo mi in mons)
            {
                var row = new Row();
                row.Info = mi;
                if (editing != null)
                {
                    MonitorRef old = editing.monitors.Find(m => m.shortId == mi.ShortId);
                    row.WasEnabled = old != null ? old.enabled : false;
                    row.WasPrimary = old != null ? old.primary : mi.Primary;
                }
                else
                {
                    row.WasEnabled = mi.Active;
                    row.WasPrimary = mi.Primary;
                }

                var sp = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 10) };
                var en = new CheckBox
                {
                    Content = new TextBlock
                    {
                        Text = mi.Header,
                        FontWeight = FontWeights.SemiBold,
                        Margin = new Thickness(0, 0, 8, 0)
                    },
                    IsChecked = row.WasEnabled,
                    VerticalAlignment = VerticalAlignment.Center
                };
                var pr = new CheckBox
                {
                    Content = Loc.T("Основной"),
                    IsChecked = row.WasPrimary,
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(0, 0, 0, 0)
                };
                var sum = new TextBlock
                {
                    Text = mi.Summary,
                    Foreground = (System.Windows.Media.Brush)FindResource("FgDim"),
                    FontSize = 11,
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(10, 0, 0, 0)
                };
                // «Основной» должен переключать эксклюзивность, а не галочка «Включён».
                pr.Checked += delegate { EnsureSinglePrimary(row, pr); };
                pr.Unchecked += delegate { EnsureAtLeastOnePrimary(row, pr); };
                sp.Children.Add(en);
                sp.Children.Add(pr);
                sp.Children.Add(sum);
                row.EnabledBox = en;
                row.PrimaryBox = pr;
                MonList.Children.Add(sp);
                rows.Add(row);
            }
        }

        void EnsureSinglePrimary(Row changed, CheckBox prBox)
        {
            if (updatingPrimary || prBox.IsChecked != true) return;
            updatingPrimary = true;
            try
            {
                foreach (Row r in rows)
                    if (r != changed && r.PrimaryBox != null && r.PrimaryBox.IsChecked == true)
                        r.PrimaryBox.IsChecked = false;
            }
            finally { updatingPrimary = false; }
        }

        void EnsureAtLeastOnePrimary(Row changed, CheckBox prBox)
        {
            if (updatingPrimary || prBox.IsChecked == true) return;
            foreach (Row r in rows)
                if (r != changed && r.EnabledBox != null && r.EnabledBox.IsChecked == true &&
                    r.PrimaryBox != null && r.PrimaryBox.IsChecked == true)
                    return;
            // Не даём сохранить пресет вообще без основного монитора.
            prBox.IsChecked = true;
        }

        void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }

        void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            string name = NameMarks.Strip(NameMarks.Preset, (NameBox.Text ?? "").Trim());
            if (name.Length == 0) { Warn("Введите название пресета."); return; }
            if (name.IndexOfAny(System.IO.Path.GetInvalidFileNameChars()) >= 0)
            { Warn("Название содержит недопустимые для имени файла символы."); return; }

            var existing = PresetStore.LoadAll();
            foreach (Preset p in existing)
                if (p.name.Equals(name, StringComparison.OrdinalIgnoreCase) &&
                    (editing == null || !p.name.Equals(editing.name, StringComparison.OrdinalIgnoreCase)))
                { Warn("Пресет с таким названием уже существует."); return; }

            var pr = new Preset();
            pr.name = name;
            pr.created = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
            pr.extendFirst = ExtendFirstBox.IsChecked == true;
            pr.desktopok = DesktopOkBox.IsChecked == true;
            foreach (Row r in rows)
            {
                bool en = r.EnabledBox.IsChecked == true;
                bool pri = r.PrimaryBox.IsChecked == true;
                if (!en && pri) pri = false;
                pr.monitors.Add(new MonitorRef
                {
                    name = r.Info.Name,
                    shortId = r.Info.ShortId,
                    monitorId = r.Info.MonitorId,
                    summary = r.Info.Summary,
                    enabled = en,
                    primary = pri
                });
            }
            // Среди включённых мониторов должен быть хотя бы один основной.
            // Если включённых нет, ограничение не навязываем.
            bool hasEnabled = false;
            bool hasPrimary = false;
            foreach (MonitorRef mr in pr.monitors)
            {
                if (!mr.enabled) continue;
                hasEnabled = true;
                if (mr.primary) { hasPrimary = true; break; }
            }
            if (hasEnabled && !hasPrimary)
            {
                Warn(Loc.T("Выберите основной монитор среди включённых."));
                return;
            }
            Result = pr;
            DialogResult = true;
        }

        void Warn(string msg)
        {
            System.Windows.MessageBox.Show(this, Loc.T(msg), Loc.T("Пресет мониторов"),
                MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}
