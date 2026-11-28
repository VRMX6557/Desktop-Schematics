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

        public ProfileDialog(IEnumerable<string> schemes, IEnumerable<string> icons,
            IEnumerable<string> windows, ProfileBinding editing)
        {
            // Схемы приходят из SchemeStore.LoadAll() через вызывающую вкладку.
            System.Collections.Generic.List<Scheme> allSchemes = SchemeStore.LoadAll();
            InitializeComponent();
            Fill(SchemeList, schemes, editing == null ? ProfileStore.None : editing.scheme);
            Fill(IconsList, icons, editing == null ? ProfileStore.None : editing.icons);
            Fill(WindowsList, windows, editing == null ? ProfileStore.None : editing.windows);
            if (editing == null)
            {
                NameBox.Text = NameMarks.Profile;
            }
            else
            {
                NameBox.Text = NameMarks.ProfileName(editing.name);
                ApplySchemeCheck.IsChecked = editing.applyScheme;
                ApplyIconsCheck.IsChecked = editing.applyIcons;
                ApplyWindowsCheck.IsChecked = editing.applyWindows;
                ApplyBrightnessCheck.IsChecked = editing.ApplyBrightness;
                ApplyDimmingCheck.IsChecked = editing.ApplyDimming;
            }
        }

        static void Fill(ComboBox box, IEnumerable<string> names, string selected)
        {
            box.Items.Clear();
            box.Items.Add(Dash);
            if (names != null)
                foreach (string n in names.Where(x => !string.IsNullOrEmpty(x)).Distinct().OrderBy(x => x))
                    box.Items.Add(n);
            box.SelectedItem = string.IsNullOrEmpty(selected) ? Dash : selected;
            if (box.SelectedItem == null) box.SelectedItem = Dash;
        }

        static string Pick(ComboBox box)
        {
            string s = box.SelectedItem as string;
            return string.IsNullOrEmpty(s) || s == Dash ? ProfileStore.None : s;
        }

        void OkButton_Click(object sender, RoutedEventArgs e)
        {
            string name = NameMarks.Strip(NameMarks.Profile, (NameBox.Text ?? "").Trim());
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
                ApplyScheme = ApplySchemeCheck.IsChecked == true,
                ApplyIcons = ApplyIconsCheck.IsChecked == true,
                ApplyWindows = ApplyWindowsCheck.IsChecked == true,
                ApplyBrightness = ApplyBrightnessCheck.IsChecked == true,
                ApplyDimming = ApplyDimmingCheck.IsChecked == true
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
