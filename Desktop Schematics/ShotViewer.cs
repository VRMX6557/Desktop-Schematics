using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace MonitorPresets
{
    // Просмотр снимка рабочего стола в полном размере (без XAML, оформление из темы).
    // Сравнение и меню — ShotViewer.Compare.cs, оверлей границ — ShotViewer.Bounds.cs.
    public partial class ShotViewer : Window
    {
        readonly string filePath;
        BitmapImage original;
        BitmapSource comparison;
        WriteableBitmap diff;
        ScrollViewer viewer;
        Grid surface;
        Image mainImage, compareImage, diffImage;
        Canvas boundsOverlay;
        CheckBox boundsCheck, diffCheck;
        Slider opacitySlider;
        readonly ScaleTransform zoom = new ScaleTransform(1, 1);
        readonly TranslateTransform pan = new TranslateTransform(0, 0);
        Point dragStart;
        Point dragPan;
        bool dragging;
        double compareMenuWidth;
        TextBlock captionText, dateText;
        string originalName, originalCategory, originalDisplayName;

        public ShotViewer(string path, string presetName, List<CfgMonitor> monitors)
        {
            filePath = path;
            originalName = presetName;
            string dir = Path.GetDirectoryName(path) ?? "";
            originalCategory = string.Equals(dir, IconLayoutStore.Dir, StringComparison.OrdinalIgnoreCase)
                ? Loc.T("Значки")
                : string.Equals(dir, WindowLayoutStore.Dir, StringComparison.OrdinalIgnoreCase)
                    ? Loc.T("Окна") : Loc.T("Пресеты");
            originalDisplayName = DisplayOf(originalCategory, presetName);
            Title = Loc.T("Снимок рабочего стола — ") + presetName;
            Background = (Brush)FindResource("WindowBg");
            Icon = new BitmapImage(new Uri("pack://application:,,,/appicon.ico"));
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            ResizeMode = ResizeMode.CanResize;
            MinWidth = 360;
            MinHeight = 240;

            original = LoadBitmap(path);
            var root = new DockPanel { LastChildFill = true };
            root.Children.Add(BuildToolbar(presetName, monitors));

            if (original != null)
            {
                surface = new Grid { Width = original.PixelWidth, Height = original.PixelHeight };
                mainImage = new Image { Source = original, Stretch = Stretch.Fill };
                surface.Children.Add(mainImage);
                compareImage = new Image
                {
                    Stretch = Stretch.Fill,
                    IsHitTestVisible = false,
                    Opacity = 0.5
                };
                surface.Children.Add(compareImage);
                diffImage = new Image { Stretch = Stretch.Fill, IsHitTestVisible = false, Visibility = Visibility.Collapsed };
                surface.Children.Add(diffImage);

                boundsOverlay = new Canvas { IsHitTestVisible = false, ClipToBounds = true, Visibility = Visibility.Collapsed };
                BuildBoundsOverlay(boundsOverlay, original, presetName, monitors);
                surface.Children.Add(boundsOverlay);
                boundsCheck.Checked += delegate { boundsOverlay.Visibility = Visibility.Visible; };
                boundsCheck.Unchecked += delegate { boundsOverlay.Visibility = Visibility.Collapsed; };

                // LayoutTransform меняет размер содержимого — ScrollViewer показывает
                // корректные полосы прокрутки. RenderTransform используется для панорамирования.
                surface.LayoutTransform = zoom;
                surface.RenderTransform = pan;

                viewer = new ScrollViewer
                {
                    Content = surface,
                    HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
                    VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                    Background = Brushes.Transparent,
                    Cursor = Cursors.Hand
                };
                viewer.Loaded += delegate { Fit(); };
                viewer.PreviewMouseWheel += Viewer_MouseWheel;
                viewer.PreviewMouseLeftButtonDown += Viewer_MouseDown;
                viewer.PreviewMouseMove += Viewer_MouseMove;
                viewer.PreviewMouseLeftButtonUp += Viewer_MouseUp;
                root.Children.Add(viewer);

                Rect wa = SystemParameters.WorkArea;
                Width = Math.Max(360, Math.Min(original.PixelWidth + 40, wa.Width - 80));
                Height = Math.Max(240, Math.Min(original.PixelHeight + 90, wa.Height - 80));
            }
            else
            {
                root.Children.Add(new TextBlock
                {
                    Text = Loc.T("Не удалось загрузить снимок: ") + path,
                    Foreground = (Brush)FindResource("Fg"),
                    Margin = new Thickness(12)
                });
                Width = 460;
                Height = 200;
            }

            Content = root;
            Localizer.Apply(this);
            KeyDown += delegate(object sender, KeyEventArgs e)
            {
                if (e.Key == Key.Escape) { e.Handled = true; Close(); }
                if (e.Key == Key.F && e.KeyboardDevice.Modifiers == ModifierKeys.Control) { e.Handled = true; Fit(); }
                if (e.Key == Key.C && e.KeyboardDevice.Modifiers == ModifierKeys.Control) { e.Handled = true; CopyImage(); }
            };
        }

        static BitmapImage LoadBitmap(string path)
        {
            try
            {
                var bmp = new BitmapImage();
                bmp.BeginInit();
                bmp.CacheOption = BitmapCacheOption.OnLoad;
                using (var fs = new System.IO.FileStream(path, System.IO.FileMode.Open,
                    System.IO.FileAccess.Read, System.IO.FileShare.Read))
                {
                    bmp.StreamSource = fs;
                    bmp.EndInit();
                }
                bmp.Freeze();
                return bmp;
            }
            catch (Exception ex)
            {
                Log.Write("ShotViewer error: " + ex.Message);
                return null;
            }
        }

        UIElement BuildToolbar(string presetName, List<CfgMonitor> monitors)
        {
            var bar = new Grid { Margin = new Thickness(10, 8, 10, 8) };
            DockPanel.SetDock(bar, Dock.Top);
            bar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });   // подпись
            bar.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            bar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });   // Границы
            bar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });   // Разница
            bar.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(90) }); // Прозрачность
            bar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });   // Сравнить
            bar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });   // Копировать
            bar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });   // Закрыть

            captionText = new TextBlock
            {
                Text = originalCategory + " — " + presetName,
                Foreground = (Brush)FindResource("FgDim"),
                TextTrimming = TextTrimming.CharacterEllipsis
            };
            dateText = new TextBlock
            {
                Text = ModifiedAt(originalCategory, presetName),
                Foreground = (Brush)FindResource("FgDim"),
                FontSize = 11,
                Margin = new Thickness(0, 2, 0, 0),
                HorizontalAlignment = HorizontalAlignment.Stretch,
                TextAlignment = TextAlignment.Center
            };
            var captionBox = new Grid { Margin = new Thickness(0, 0, 12, 0) };
            captionBox.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            captionBox.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            Grid.SetRow(captionText, 0);
            Grid.SetRow(dateText, 1);
            captionBox.Children.Add(captionText);
            captionBox.Children.Add(dateText);
            Grid.SetColumn(captionBox, 0);
            bar.Children.Add(captionBox);

            boundsCheck = new CheckBox
            {
                Content = Loc.T("Границы"),
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 10, 0),
                ToolTip = Loc.T("Показать границы мониторов поверх снимка")
            };
            if (monitors == null || monitors.Count == 0)
            {
                boundsCheck.IsEnabled = false;
                boundsCheck.ToolTip = Loc.T("Для этого пресета нет данных о мониторах (.cfg)");
            }
            Grid.SetColumn(boundsCheck, 2);
            bar.Children.Add(boundsCheck);

            diffCheck = new CheckBox
            {
                Content = Loc.T("Разница"),
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 10, 0),
                ToolTip = Loc.T("Показать пиксели, отличающиеся от второго снимка")
            };
            diffCheck.Checked += delegate { ShowDiff(true); };
            diffCheck.Unchecked += delegate { ShowDiff(false); };
            Grid.SetColumn(diffCheck, 3);
            bar.Children.Add(diffCheck);

            opacitySlider = new Slider
            {
                Minimum = 0,
                Maximum = 1,
                Value = 0.5,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 10, 0),
                ToolTip = Loc.T("Прозрачность второго снимка"),
                IsEnabled = false
            };
            opacitySlider.ValueChanged += delegate
            {
                if (compareImage != null) compareImage.Opacity = opacitySlider.Value;
            };
            Grid.SetColumn(opacitySlider, 4);
            bar.Children.Add(opacitySlider);

            var compareBtn = new Button
            {
                Content = Loc.T("Сравнить…"),
                Margin = new Thickness(0, 0, 8, 0),
                Padding = new Thickness(10, 4, 10, 4),
                ToolTip = Loc.T("Выбрать снимок пресета, раскладки значков или окон для сравнения")
            };
            compareBtn.Click += Compare_Click;
            Grid.SetColumn(compareBtn, 5);
            bar.Children.Add(compareBtn);

            var copyBtn = new Button
            {
                Content = Loc.T("Копировать"),
                Margin = new Thickness(0, 0, 8, 0),
                Padding = new Thickness(10, 4, 10, 4),
                ToolTip = Loc.T("Скопировать снимок в буфер обмена (Ctrl+C)")
            };
            copyBtn.Click += delegate { CopyImage(); };
            Grid.SetColumn(copyBtn, 6);
            bar.Children.Add(copyBtn);

            var close = new Button
            {
                Content = Loc.T("Закрыть"),
                Width = 90,
                HorizontalAlignment = HorizontalAlignment.Right
            };
            close.Click += delegate { Close(); };
            Grid.SetColumn(close, 7);
            bar.Children.Add(close);
            return bar;
        }

        void Fit()
        {
            if (viewer == null || original == null) return;
            double w = Math.Max(1, viewer.ViewportWidth - 20);
            double h = Math.Max(1, viewer.ViewportHeight - 20);
            double f = Math.Min(w / original.PixelWidth, h / original.PixelHeight);
            if (f > 1) f = 1;
            if (f < 0.05) f = 0.05;
            zoom.ScaleX = zoom.ScaleY = f;
            pan.X = pan.Y = 0;
        }

        void Viewer_MouseWheel(object sender, MouseWheelEventArgs e)
        {
            double f = zoom.ScaleX * (e.Delta > 0 ? 1.15 : 1 / 1.15);
            if (f < 0.05) f = 0.05;
            if (f > 8) f = 8;
            zoom.ScaleX = zoom.ScaleY = f;
            e.Handled = true;
        }

        void Viewer_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton != MouseButtonState.Pressed) return;
            dragging = true;
            dragStart = e.GetPosition(viewer);
            dragPan = new Point(pan.X, pan.Y);
            viewer.CaptureMouse();
        }

        void Viewer_MouseMove(object sender, MouseEventArgs e)
        {
            if (!dragging) return;
            Point p = e.GetPosition(viewer);
            pan.X = dragPan.X + p.X - dragStart.X;
            pan.Y = dragPan.Y + p.Y - dragStart.Y;
        }

        void Viewer_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (!dragging) return;
            dragging = false;
            viewer.ReleaseMouseCapture();
        }

        void CopyImage()
        {
            if (original == null) return;
            try
            {
                System.Windows.Forms.Clipboard.SetImage(new System.Drawing.Bitmap(filePath));
                SetStatusLocal(Loc.T("Снимок скопирован в буфер обмена"));
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, Loc.T("Не удалось скопировать снимок: ") + ex.Message,
                    "Desktop Schematics", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        void SetStatusLocal(string text)
        {
            if (Owner is MainWindow) (Owner as MainWindow).SetStatusExternal(Loc.T(text));
        }

        // Имя с меткой той вкладки, из которой открыт снимок. Метка только для UI.
        static string DisplayOf(string category, string name)
        {
            if (string.Equals(category, Loc.T("Значки"), StringComparison.OrdinalIgnoreCase))
                return NameMarks.IconName(name);
            if (string.Equals(category, Loc.T("Окна"), StringComparison.OrdinalIgnoreCase))
                return NameMarks.WindowName(name);
            return NameMarks.SchemeName(name);
        }

        // Дата последнего изменения пресета, раскладки значков или окон.
        static string ModifiedAt(string category, string name)
        {
            const string format = "dd.MM.yyyy HH:mm";
            try
            {
                if (string.Equals(category, Loc.T("Значки"), StringComparison.OrdinalIgnoreCase))
                {
                    string path = IconLayoutStore.PathOf(name);
                    return File.Exists(path)
                        ? File.GetLastWriteTime(path).ToString(format, CultureInfo.InvariantCulture) : "";
                }
                if (string.Equals(category, Loc.T("Окна"), StringComparison.OrdinalIgnoreCase))
                {
                    // У раскладки окон дата хранится в app.windows.json, а не в mtime файла.
                    WindowLayout layout = WindowLayoutStore.Load(name);
                    DateTime saved;
                    if (layout != null && DateTime.TryParseExact(layout.SavedAt, "yyyy-MM-dd HH:mm:ss",
                            CultureInfo.InvariantCulture, DateTimeStyles.None, out saved))
                        return saved.ToString(format, CultureInfo.InvariantCulture);
                    string shot = WindowLayoutStore.ShotPathOf(name);
                    return File.Exists(shot)
                        ? File.GetLastWriteTime(shot).ToString(format, CultureInfo.InvariantCulture) : "";
                }
                string presetPath = SchemeStore.PathOf(name);
                return File.Exists(presetPath)
                    ? File.GetLastWriteTime(presetPath).ToString(format, CultureInfo.InvariantCulture) : "";
            }
            catch { return ""; }
        }
    }
}
