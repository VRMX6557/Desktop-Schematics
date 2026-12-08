using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace MonitorPresets
{
    // Небольшой диалог переименования пресета (без XAML, оформление из тёмной темы).
    public class RenameDialog : Window
    {
        readonly TextBox box;
        readonly IEnumerable<string> taken;
        readonly bool allowExisting;
        readonly string emptyMessage;
        readonly string duplicateMessage;
        readonly string messageTitle;
        readonly string prefix;
        public string Result { get; private set; }

        public RenameDialog(string current, IEnumerable<string> existingNames,
            string title = null,
            string nameLabel = null,
            string emptyMessage = null,
            string duplicateMessage = null,
            string messageTitle = null,
            bool allowExisting = false,
            string prefix = null)
        {
            DialogFocus.Remember(this);
            // Значения по умолчанию не могут быть вызовами Loc.T (C# 5 требует констант),
            // поэтому подставляем и переводим их уже в конструкторе.
            title = Loc.T(title ?? "Переименовать");
            nameLabel = Loc.T(nameLabel ?? "Новое имя:");
            emptyMessage = Loc.T(emptyMessage ?? "Введите имя.");
            duplicateMessage = Loc.T(duplicateMessage ?? "Такое имя уже существует.");
            messageTitle = Loc.T(messageTitle ?? "Переименовать");
            this.prefix = prefix;
            taken = existingNames ?? new List<string>();
            this.allowExisting = allowExisting;
            this.emptyMessage = emptyMessage;
            this.duplicateMessage = duplicateMessage;
            this.messageTitle = messageTitle;
            Title = title;
            Width = 380;
            SizeToContent = SizeToContent.Height;
            ResizeMode = ResizeMode.NoResize;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            Background = (Brush)FindResource("WindowBg");
            Icon = new BitmapImage(new Uri("pack://application:,,,/appicon.ico"));

            var sp = new StackPanel { Margin = new Thickness(16) };
            sp.Children.Add(new TextBlock
            {
                Text = nameLabel,
                Foreground = (Brush)FindResource("Fg"),
                Margin = new Thickness(0, 0, 0, 8)
            });
            NameKind kind = prefix == NameMarks.Scheme ? NameKind.Scheme
                : prefix == NameMarks.Icon ? NameKind.Icon : NameKind.Window;
            StackPanel nameRow = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 14) };
            if (AppUiSettings.Marks)
            {
                nameRow.Children.Add(new System.Windows.Shapes.Path
                {
                    Data = MarkVisual.GeometryFor(this, kind),
                    Style = FindResource("ListMarkIcon") as Style,
                    Margin = new Thickness(0, 0, 6, 4),
                    VerticalAlignment = VerticalAlignment.Center,
                    IsHitTestVisible = false
                });
            }
            box = new TextBox
            {
                Text = current ?? "",
                Padding = new Thickness(6, 4, 6, 4),
                VerticalAlignment = VerticalAlignment.Center
            };
            nameRow.Children.Add(box);
            sp.Children.Add(nameRow);

            var row = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
            var ok = new Button { Content = Loc.T("ОК"), Width = 84, Margin = new Thickness(0, 0, 8, 0), IsDefault = true };
            var cancel = new Button { Content = Loc.T("Отмена"), Width = 84, IsCancel = true };
            ok.Click += Ok_Click;
            row.Children.Add(ok);
            row.Children.Add(cancel);
            sp.Children.Add(row);
            Content = sp;
            Localizer.Apply(this);

            Loaded += delegate { box.Focus(); box.SelectAll(); };
        }

        void Ok_Click(object sender, RoutedEventArgs e)
        {
            string name = (box.Text ?? "").Trim();
            if (name.Length == 0)
            {
                ThemedMessageBox.Show(this, emptyMessage, messageTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (name.IndexOfAny(System.IO.Path.GetInvalidFileNameChars()) >= 0)
            {
                ThemedMessageBox.Show(this, Loc.T("Имя содержит недопустимые для файла символы."), messageTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!allowExisting && taken.Any(x => string.Equals(x, name, StringComparison.OrdinalIgnoreCase)))
            {
                ThemedMessageBox.Show(this, duplicateMessage, messageTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            Result = name;
            DialogResult = true;
        }
    }
}
