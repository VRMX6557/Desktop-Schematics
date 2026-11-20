using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Windows.Media;

namespace MonitorPresets
{
    // Диалог предпросмотра пакета: показывает состав и позволяет выбрать,
    // какие пресеты импортировать.
    public class ImportDialog : Window
    {
        private static readonly string[] Exts = { ".preset.json", ".cfg", ".dok", ".png", ".shot.txt" };
        private readonly List<CheckBox> _boxes = new List<CheckBox>();

        public HashSet<string> Selected { get; private set; }

        public ImportDialog(Dictionary<string, Dictionary<string, byte[]>> groups, string sourcePath)
        {
            Title = Loc.T("Импорт пакета");
            Width = 540;
            Height = 440;
            MinWidth = 400;
            MinHeight = 300;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            ShowInTaskbar = false;
            Background = (Brush)FindResource("WindowBg");
            Icon = new BitmapImage(new Uri("pack://application:,,,/appicon.ico"));

            Selected = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            Grid root = new Grid { Margin = new Thickness(16) };
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            TextBlock title = new TextBlock
            {
                Text = Loc.T("Импорт пакета") + ": " + Path.GetFileName(sourcePath),
                Foreground = (Brush)FindResource("Fg"),
                FontWeight = FontWeights.SemiBold,
                FontSize = 14,
                Margin = new Thickness(0, 0, 0, 8)
            };
            Grid.SetRow(title, 0);
            root.Children.Add(title);

            TextBlock hint = new TextBlock
            {
                Text = Loc.T("Отмеченные пресеты будут добавлены (существующие не заменяются).") + "\n" +
                       Loc.T("Перед импортом создаётся резервная копия."),
                Foreground = (Brush)FindResource("FgDim"),
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 0, 0, 10)
            };
            Grid.SetRow(hint, 1);
            root.Children.Add(hint);

            ListBox list = new ListBox
            {
                Background = (Brush)FindResource("PanelBg"),
                Foreground = (Brush)FindResource("Fg"),
                BorderBrush = (Brush)FindResource("BorderCol"),
                BorderThickness = new Thickness(1),
                Margin = new Thickness(0, 0, 0, 12)
            };
            Grid.SetRow(list, 2);
            root.Children.Add(list);

            foreach (KeyValuePair<string, Dictionary<string, byte[]>> kv in groups)
            {
                bool exists = false;
                foreach (string ext in Exts)
                    if (File.Exists(Path.Combine(Tools.DirForExt(ext), kv.Key + ext))) { exists = true; break; }

                StackPanel content = new StackPanel();
                TextBlock name = new TextBlock
                {
                    Text = kv.Key,
                    Foreground = (Brush)FindResource("Fg"),
                    FontWeight = FontWeights.SemiBold
                };
                content.Children.Add(name);

                string files = "";
                foreach (string ext in Exts)
                    if (kv.Value.ContainsKey(ext)) files += (files.Length > 0 ? ", " : "") + ext;
                content.Children.Add(new TextBlock
                {
                    Text = files,
                    Foreground = (Brush)FindResource("FgDim"),
                    FontSize = 11
                });

                if (exists)
                    content.Children.Add(new TextBlock
                    {
                        Text = Loc.T("уже существует — будет создана копия"),
                        Foreground = (Brush)FindResource("Accent"),
                        FontSize = 11
                    });

                CheckBox box = new CheckBox
                {
                    Content = content,
                    IsChecked = true,
                    Foreground = (Brush)FindResource("Fg"),
                    Margin = new Thickness(4, 2, 4, 2)
                };
                box.Tag = kv.Key;
                _boxes.Add(box);
                list.Items.Add(box);
            }

            StackPanel buttons = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right
            };
            Button ok = new Button
            {
                Content = Loc.T("Импортировать"),
                Padding = new Thickness(16, 5, 16, 5),
                Margin = new Thickness(0, 0, 8, 0),
                IsDefault = true
            };
            ok.Click += delegate
            {
                Selected.Clear();
                foreach (CheckBox box in _boxes)
                    if (box.IsChecked == true) Selected.Add((string)box.Tag);
                DialogResult = true;
            };
            Button cancel = new Button
            {
                Content = Loc.T("Отмена"),
                Padding = new Thickness(16, 5, 16, 5),
                IsCancel = true
            };
            buttons.Children.Add(ok);
            buttons.Children.Add(cancel);
            Grid.SetRow(buttons, 3);
            root.Children.Add(buttons);

            Content = root;
            Localizer.Apply(this);
        }
    }
}
