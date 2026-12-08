using System.Diagnostics;
using System.Windows;
using System.Windows.Input;
using System.Windows.Navigation;

namespace MonitorPresets
{
    // Окно «О программе» в теме приложения.
    public partial class AboutDialog : Window
    {
        public AboutDialog(string version, string buildDate, string appPath, string logPath)
        {
            InitializeComponent();
            DialogFocus.Remember(this);

            ProgramRow.Text = Loc.T("Программа") + ": Desktop Schematics";
            DeveloperLabel.Text = Loc.T("Разработчик") + ": ";
            VersionRow.Text = Loc.T("Версия") + ": " + version;
            BuildRow.Text = Loc.T("Дата сборки") + ": " + buildDate;
            AppPathRow.Text = Loc.T("Путь программы") + ": " + appPath;
            LogPathRow.Text = Loc.T("Путь журнала") + ": " + logPath;
            Localizer.Apply(this);
            Loaded += delegate { Localizer.Apply(this); };
        }

        void Hyperlink_RequestNavigate(object sender, RequestNavigateEventArgs e)
        {
            Process.Start(e.Uri.ToString());
        }

        void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape) Close();
        }
    }
}
