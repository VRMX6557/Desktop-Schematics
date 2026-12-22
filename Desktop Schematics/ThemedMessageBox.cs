using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace MonitorPresets
{
    // Диалог подтверждения в стиле приложения. Системный MessageBox рисуется
    // Win32 и не подхватывает WPF-ресурсы темы, поэтому строим окно вручную по
    // проверенному паттерну RenameDialog: code-only, без отдельного XAML.
    public sealed class ThemedMessageBox : Window
    {
        readonly MessageBoxButton buttons;
        readonly string message;

        public MessageBoxResult Result { get; private set; }

        ThemedMessageBox(Window owner, string message, string title,
            MessageBoxButton buttons, MessageBoxImage image)
        {
            this.buttons = buttons;
            this.message = message ?? "";

            Owner = owner;
            Title = Loc.T(title ?? "Подтверждение");
            SizeToContent = SizeToContent.WidthAndHeight;
            ResizeMode = ResizeMode.NoResize;
            ShowInTaskbar = false;
            WindowStartupLocation = owner != null
                ? WindowStartupLocation.CenterOwner
                : WindowStartupLocation.CenterScreen;
            SetResourceReference(Window.BackgroundProperty, "WindowBg");
            Icon = new BitmapImage(new Uri("pack://application:,,,/appicon.ico"));
            Result = MessageBoxResult.None;

            Content = BuildContent(image);
            Localizer.Apply(this);
        }

        UIElement BuildContent(MessageBoxImage image)
        {
            var root = new StackPanel { Margin = new Thickness(18, 16, 18, 14) };

            var text = new TextBlock
            {
                Text = message,
                TextWrapping = TextWrapping.Wrap,
                MaxWidth = 420,
                Foreground = (Brush)FindResource("Fg"),
                Margin = new Thickness(0, 0, 0, 16)
            };
            root.Children.Add(text);

            var row = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right
            };
            if (buttons == MessageBoxButton.OK)
                row.Children.Add(MakeButton(Loc.T("ОК"), MessageBoxResult.OK, true, true));
            else if (buttons == MessageBoxButton.OKCancel)
            {
                row.Children.Add(MakeButton(Loc.T("ОК"), MessageBoxResult.OK, false, false));
                row.Children.Add(MakeButton(Loc.T("Отмена"), MessageBoxResult.Cancel, true, true));
            }
            else if (buttons == MessageBoxButton.YesNo)
            {
                row.Children.Add(MakeButton(Loc.T("Да"), MessageBoxResult.Yes, false, false));
                row.Children.Add(MakeButton(Loc.T("Нет"), MessageBoxResult.No, true, true));
            }
            else if (buttons == MessageBoxButton.YesNoCancel)
            {
                row.Children.Add(MakeButton(Loc.T("Да"), MessageBoxResult.Yes, false, false));
                row.Children.Add(MakeButton(Loc.T("Нет"), MessageBoxResult.No, false, false));
                row.Children.Add(MakeButton(Loc.T("Отмена"), MessageBoxResult.Cancel, true, true));
            }
            else
                row.Children.Add(MakeButton(Loc.T("ОК"), MessageBoxResult.OK, true, true));
            root.Children.Add(row);
            return root;
        }

        Button MakeButton(string caption, MessageBoxResult result, bool isDefault, bool isCancel)
        {
            var btn = new Button
            {
                Content = caption,
                Width = 84,
                Margin = new Thickness(8, 0, 0, 0),
                IsDefault = isDefault,
                IsCancel = isCancel
            };
            btn.Click += delegate { Result = result; DialogResult = true; };
            return btn;
        }

        public static MessageBoxResult Show(Window owner, string message, string title,
            MessageBoxButton buttons, MessageBoxImage image)
        {
            var dlg = new ThemedMessageBox(owner, message, title, buttons, image);
            dlg.ShowDialog();
            return dlg.Result;
        }

        public static MessageBoxResult Show(Window owner, string message, string title,
            MessageBoxButton buttons)
        {
            return Show(owner, message, title, buttons, MessageBoxImage.None);
        }

        public static MessageBoxResult Show(Window owner, string message, string title)
        {
            return Show(owner, message, title, MessageBoxButton.OK, MessageBoxImage.None);
        }

        public static MessageBoxResult Show(string message, string title,
            MessageBoxButton buttons, MessageBoxImage image)
        {
            return Show(null, message, title, buttons, image);
        }

        public static MessageBoxResult Show(string message, string title,
            MessageBoxButton buttons)
        {
            return Show(null, message, title, buttons, MessageBoxImage.None);
        }

        public static MessageBoxResult Show(string message, string title)
        {
            return Show(null, message, title, MessageBoxButton.OK, MessageBoxImage.None);
        }
    }
}
