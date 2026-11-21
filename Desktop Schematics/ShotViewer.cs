using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace MonitorPresets
{
    // Просмотр снимка рабочего стола в полном размере (без XAML, оформление из темы).
    public class ShotViewer : Window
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

        // Пункт меню сравнения: имя из вкладки и путь к его снимку.
        class CompareShot
        {
            public string Name { get; set; }
            public string DisplayName { get; set; }
            public string Path { get; set; }
            public string Category { get; set; }
            public CompareShot(string name, string path)
            {
                Name = name;
                DisplayName = name;
                Path = path;
            }
        }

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
                    Text = "Не удалось загрузить снимок: " + path,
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
                Content = "Границы",
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 10, 0),
                ToolTip = "Показать границы мониторов поверх снимка"
            };
            if (monitors == null || monitors.Count == 0)
            {
                boundsCheck.IsEnabled = false;
                boundsCheck.ToolTip = "Для этого пресета нет данных о мониторах (.cfg)";
            }
            Grid.SetColumn(boundsCheck, 2);
            bar.Children.Add(boundsCheck);

            diffCheck = new CheckBox
            {
                Content = "Разница",
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 10, 0),
                ToolTip = "Показать пиксели, отличающиеся от второго снимка"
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
                ToolTip = "Прозрачность второго снимка",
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
                Content = "Сравнить…",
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
                ToolTip = "Скопировать снимок в буфер обмена (Ctrl+C)"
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
                System.Windows.MessageBox.Show(this, "Не удалось скопировать снимок: " + ex.Message,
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
            return NameMarks.PresetName(name);
        }

        // Дата последнего изменения пресета, раскладки значков или окон.
        static string ModifiedAt(string category, string name)
        {
            try
            {
                string path;
                if (string.Equals(category, Loc.T("Значки"), StringComparison.OrdinalIgnoreCase))
                    path = IconLayoutStore.PathOf(name);
                else if (string.Equals(category, Loc.T("Окна"), StringComparison.OrdinalIgnoreCase))
                    path = WindowLayoutStore.Path;
                else
                    path = PresetStore.PathOf(name);
                return File.Exists(path) ? File.GetLastWriteTime(path).ToString("dd.MM.yyyy HH:mm") : "";
            }
            catch { return ""; }
        }

        void Compare_Click(object sender, RoutedEventArgs e)
        {
            if (original == null) return;
            Button btn = sender as Button;
            compareMenuWidth = btn != null && btn.ActualWidth > 0 ? btn.ActualWidth : 70;
            var menu = NewCompareMenu(btn);
            menu.Items.Add(BuildCompareGroup(Loc.T("Пресеты"), PresetShots()));
            menu.Items.Add(BuildCompareGroup(Loc.T("Значки"), IconShots()));
            menu.Items.Add(BuildCompareGroup(Loc.T("Окна"), WindowShots()));
            menu.IsOpen = true;
        }

        ContextMenu NewCompareMenu(Button target)
        {
            return new ContextMenu
            {
                PlacementTarget = target,
                Placement = System.Windows.Controls.Primitives.PlacementMode.Bottom,
                Width = compareMenuWidth
            };
        }

        // Вложенное подменю открывается при наведении на пункт «Пресеты» / «Значки» / «Окна».
        MenuItem BuildCompareGroup(string header, List<CompareShot> shots)
        {
            var group = new MenuItem { Header = header, Width = compareMenuWidth };
            if (shots.Count == 0)
            {
                group.Items.Add(new MenuItem
                {
                    Header = Loc.T("Нет сохранённых снимков"),
                    IsEnabled = false,
                    Width = compareMenuWidth
                });
                return group;
            }
            foreach (CompareShot s in shots)
            {
                s.Category = header;
                string label = string.IsNullOrEmpty(s.DisplayName) ? s.Name : s.DisplayName;
                var item = new MenuItem { Header = label, Tag = s, Width = compareMenuWidth };
                item.Click += CompareShot_Click;
                group.Items.Add(item);
            }
            return group;
        }

        // Снимки пресетов вкладки «Пресеты».
        static List<CompareShot> PresetShots()
        {
            var res = new List<CompareShot>();
            try
            {
                foreach (Preset p in PresetStore.LoadAll())
                {
                    string path = DesktopCapture.PathOf(p.name);
                    if (File.Exists(path))
                        res.Add(new CompareShot(p.name, path)
                        {
                            DisplayName = NameMarks.PresetName(p.name)
                        });
                }
            }
            catch (Exception ex) { Log.Write("compare preset list: " + ex); }
            return res;
        }

        // Снимки раскладок вкладки «Значки».
        static List<CompareShot> IconShots()
        {
            var res = new List<CompareShot>();
            try
            {
                foreach (string name in IconLayoutStore.List())
                {
                    string path = IconLayoutStore.ShotPathOf(name);
                    if (File.Exists(path))
                        res.Add(new CompareShot(name, path)
                        {
                            DisplayName = NameMarks.IconName(name)
                        });
                }
            }
            catch (Exception ex) { Log.Write("compare icon list: " + ex); }
            return res;
        }

        // Снимки раскладок вкладки «Окна».
        static List<CompareShot> WindowShots()
        {
            var res = new List<CompareShot>();
            try
            {
                foreach (string name in WindowLayoutStore.List())
                {
                    string path = WindowLayoutStore.ShotPathOf(name);
                    if (File.Exists(path))
                        res.Add(new CompareShot(name, path)
                        {
                            DisplayName = NameMarks.WindowName(name)
                        });
                }
            }
            catch (Exception ex) { Log.Write("compare window list: " + ex); }
            return res;
        }

        void CompareShot_Click(object sender, RoutedEventArgs e)
        {
            var item = sender as MenuItem;
            if (item == null) return;
            CompareShot shot = item.Tag as CompareShot;
            if (shot == null) return;
            string path = shot.Path;
            if (string.IsNullOrEmpty(path) || !File.Exists(path)) return;
            try
            {
                BitmapImage second = LoadBitmap(path);
                if (second == null) return;
                BitmapSource src = second;
                if (src.PixelWidth != original.PixelWidth || src.PixelHeight != original.PixelHeight)
                {
                    src = new TransformedBitmap(src, new ScaleTransform(
                        (double)original.PixelWidth / src.PixelWidth,
                        (double)original.PixelHeight / src.PixelHeight));
                }
                comparison = src;
                compareImage.Source = comparison;
                opacitySlider.IsEnabled = true;
                diffCheck.IsEnabled = true;
                diffCheck.IsChecked = false;
                diff = null;
                string shotName = string.IsNullOrEmpty(shot.DisplayName) ? shot.Name : shot.DisplayName;
                string pair = originalCategory + " — " + originalDisplayName + "  ⇄  " +
                    (string.IsNullOrEmpty(shot.Category) ? Loc.T("Снимок") : shot.Category) +
                    " — " + shotName;
                captionText.Text = pair;
                dateText.Text = ModifiedAt(originalCategory, originalName) + "  ⇄  " +
                                ModifiedAt(shot.Category, shot.Name);
                SetStatusLocal(Loc.T("Сравнение: ") + pair);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, Loc.T("Не удалось загрузить второй снимок: ") + ex.Message,
                    "Desktop Schematics", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        void ShowDiff(bool show)
        {
            if (diffImage == null || mainImage == null || compareImage == null) return;
            if (show)
            {
                if (comparison == null) { diffCheck.IsChecked = false; return; }
                try { if (diff == null) diff = BuildDiff(original, comparison); }
                catch (Exception ex)
                {
                    Log.Write("diff error: " + ex);
                    diffCheck.IsChecked = false;
                    return;
                }
                diffImage.Source = diff;
                diffImage.Visibility = Visibility.Visible;
                mainImage.Visibility = Visibility.Hidden;
                compareImage.Visibility = Visibility.Hidden;
            }
            else
            {
                diffImage.Visibility = Visibility.Collapsed;
                mainImage.Visibility = Visibility.Visible;
                compareImage.Visibility = Visibility.Visible;
            }
        }

        static WriteableBitmap BuildDiff(BitmapSource a, BitmapSource b)
        {
            var fa = new FormatConvertedBitmap(a, PixelFormats.Bgra32, null, 0);
            var fb = new FormatConvertedBitmap(b, PixelFormats.Bgra32, null, 0);
            int w = fa.PixelWidth, h = fa.PixelHeight;
            var pa = new int[w * h];
            var pb = new int[w * h];
            fa.CopyPixels(pa, w * 4, 0);
            fb.CopyPixels(pb, w * 4, 0);
            var result = new WriteableBitmap(w, h, 96, 96, PixelFormats.Bgra32, null);
            var outPx = new int[w * h];
            const int same = unchecked((int)0xFF303034);
            const int different = unchecked((int)0xFFFF3040);
            for (int i = 0; i < outPx.Length; i++)
            {
                outPx[i] = pa[i] == pb[i] ? same : different;
            }
            result.WritePixels(new Int32Rect(0, 0, w, h), outPx, w * 4, 0);
            return result;
        }

        // Прямоугольники мониторов поверх снимка. Координаты мониторов из .cfg
        // физические, поэтому переводим их в пиксели снимка по его метаданным.
        void BuildBoundsOverlay(Canvas overlay, BitmapImage bmp, string presetName, List<CfgMonitor> monitors)
        {
            if (monitors == null || monitors.Count == 0) return;

            int sx, sy, sw, sh;
            if (!DesktopCapture.LoadMeta(presetName, out sx, out sy, out sw, out sh) || sw <= 0 || sh <= 0)
            {
                sx = monitors[0].PosX;
                sy = monitors[0].PosY;
                int right = sx + monitors[0].Width, bottom = sy + monitors[0].Height;
                foreach (CfgMonitor cm in monitors)
                {
                    sx = Math.Min(sx, cm.PosX);
                    sy = Math.Min(sy, cm.PosY);
                    right = Math.Max(right, cm.PosX + cm.Width);
                    bottom = Math.Max(bottom, cm.PosY + cm.Height);
                }
                sw = Math.Max(1, right - sx);
                sh = Math.Max(1, bottom - sy);
            }

            double kx = (double)bmp.PixelWidth / sw;
            double ky = (double)bmp.PixelHeight / sh;
            double line = Math.Max(2, bmp.PixelWidth / 500.0);
            double font = Math.Max(14, bmp.PixelWidth / 90.0);

            foreach (CfgMonitor cm in monitors)
            {
                double x = (cm.PosX - sx) * kx;
                double y = (cm.PosY - sy) * ky;
                double w = cm.Width * kx;
                double h = cm.Height * ky;
                if (w <= 0 || h <= 0) continue;
                if (x + w <= 0 || y + h <= 0 || x >= bmp.PixelWidth || y >= bmp.PixelHeight) continue;

                Brush color = !cm.Enabled ? (Brush)FindResource("FgDim")
                            : cm.Primary ? (Brush)FindResource("PrimaryCol")
                            : new SolidColorBrush(Color.FromArgb(0xFF, 0x5A, 0xD0, 0xFF));
                var rect = new Border
                {
                    Width = w,
                    Height = h,
                    BorderBrush = color,
                    BorderThickness = new Thickness(line),
                    Background = new SolidColorBrush(Color.FromArgb(0x12, 0x00, 0x00, 0x00)),
                    SnapsToDevicePixels = true
                };
                Canvas.SetLeft(rect, x);
                Canvas.SetTop(rect, y);
                overlay.Children.Add(rect);

                if (w >= font * 6 && h >= font * 3)
                {
                    var label = new Border
                    {
                        Background = new SolidColorBrush(Color.FromArgb(0xD0, 0x10, 0x10, 0x12)),
                        Padding = new Thickness(font * 0.3),
                        Child = new TextBlock
                        {
                            Text = cm.Label + (cm.Primary ? " ★" : "") + "  " + cm.Width + "×" + cm.Height,
                            Foreground = color,
                            FontSize = font,
                            FontWeight = FontWeights.SemiBold
                        }
                    };
                    Canvas.SetLeft(label, x + line);
                    Canvas.SetTop(label, y + line);
                    overlay.Children.Add(label);
                }
            }
        }
    }
}
