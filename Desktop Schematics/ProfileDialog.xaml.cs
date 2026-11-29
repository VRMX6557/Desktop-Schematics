using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace MonitorPresets
{
    public partial class ProfileDialog : Window
    {
        public class Result
        {
            public string Name = "";
            public string Scheme = ProfileStore.None;
            public string Icons = ProfileStore.None;
            public string Windows = ProfileStore.None;
            public bool ApplyScheme = true;
            public bool ApplyIcons = true;
            public bool ApplyWindows = true;
            public bool ApplyBrightness = true;
            public bool ApplyDimming = true;
        }

        public Result Chosen { get; private set; }

        static readonly string Dash = "−";
        static readonly string schemeWord = Loc.T("Схема");
        static readonly string iconsWord = Loc.T("Значки");
        static readonly string windowsWord = Loc.T("Окна");

        public ProfileDialog(IEnumerable<string> schemes, IEnumerable<string> icons,
            IEnumerable<string> windows, ProfileBinding editing)
        {
            // Схемы приходят из SchemeStore.LoadAll() через вызывающую вкладку.
            System.Collections.Generic.List<Scheme> allSchemes = SchemeStore.LoadAll();
            InitializeComponent();
            Fill(SchemeList, NameKind.Scheme, schemes,
                editing == null ? ProfileStore.None :
                (editing.applyScheme ? editing.scheme : ProfileStore.None), schemeWord);
            Fill(IconsList, NameKind.Icon, icons,
                editing == null ? ProfileStore.None :
                (editing.applyIcons ? editing.icons : ProfileStore.None), iconsWord);
            Fill(WindowsList, NameKind.Window, windows,
                editing == null ? ProfileStore.None :
                (editing.applyWindows ? editing.windows : ProfileStore.None), windowsWord);
            NameMarkIcon.Data = MarkVisual.GeometryFor(this, NameKind.Profile);
            NameMarkIcon.Visibility = AppUiSettings.Marks ? Visibility.Visible : Visibility.Collapsed;
            if (editing == null)
            {
                NameBox.Text = "";
            }
            else
            {
                NameBox.Text = NameMarks.ProfileName(editing.name).Text;
                ApplyBrightnessIcon.IsChecked = editing.ApplyBrightness;
                ApplyDimmingIcon.IsChecked = editing.ApplyDimming;
            }
        }

        static void UpdateCategoryForeground(ComboBox box)
        {
            string key = Pick(box) == ProfileStore.None ? "FgDim" : "Fg";
            System.Windows.Media.Brush brush = box.FindResource(key) as System.Windows.Media.Brush;
            if (brush != null) box.Foreground = brush;
        }

        static void Fill(ComboBox box, NameKind kind, IEnumerable<string> names, string selected, string category)
        {
            box.Items.Clear();
            System.Windows.Media.Brush dim = box.FindResource("FgDim") as System.Windows.Media.Brush;
            box.Items.Add(new ComboBoxItem { Content = category, Tag = ProfileStore.None, Foreground = dim });
            if (names != null)
                foreach (string n in names.Where(x => !string.IsNullOrEmpty(x)).Distinct().OrderBy(x => x))
                    box.Items.Add(new ComboBoxItem { Content = MarkVisual.Label(box, kind, n), Tag = n });
            box.SelectedIndex = 0;
            if (!string.IsNullOrEmpty(selected))
            {
                foreach (object item in box.Items)
                {
                    ComboBoxItem boxItem = item as ComboBoxItem;
                    if (boxItem != null && string.Equals(boxItem.Tag as string, selected, StringComparison.Ordinal))
                    {
                        box.SelectedItem = boxItem;
                        break;
                    }
                }
            }
            box.SelectionChanged += delegate { UpdateCategoryForeground(box); };
            UpdateCategoryForeground(box);
        }

        static string Pick(ComboBox box)
        {
            ComboBoxItem item = box.SelectedItem as ComboBoxItem;
            string s = item == null ? null : item.Tag as string;
            return string.IsNullOrEmpty(s) || s == Dash ? ProfileStore.None : s;
        }

        void OkButton_Click(object sender, RoutedEventArgs e)
        {
            string name = (NameBox.Text ?? "").Trim();
            string error = ProfileStore.Validate(new ProfileBinding { name = name });
            if (!string.IsNullOrEmpty(error))
            {
                MessageBox.Show(this, error, Loc.T("Профиль"), MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            Chosen = new Result
            {
                Name = name,
                Scheme = Pick(SchemeList),
                Icons = Pick(IconsList),
                Windows = Pick(WindowsList),
                ApplyScheme = Pick(SchemeList) != ProfileStore.None,
                ApplyIcons = Pick(IconsList) != ProfileStore.None,
                ApplyWindows = Pick(WindowsList) != ProfileStore.None,
                ApplyBrightness = ApplyBrightnessIcon.IsChecked == true,
                ApplyDimming = ApplyDimmingIcon.IsChecked == true
            };
            DialogResult = true;
            Close();
        }

        void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
