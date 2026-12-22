using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Input;
using System.Windows.Navigation;

namespace MonitorPresets
{
    // Окно «О программе» в теме приложения.
    public partial class AboutDialog : Window
    {
        readonly string _version;

        public AboutDialog(string version, string buildDate, string appPath, string logPath)
        {
            InitializeComponent();
            DialogFocus.Remember(this);
            _version = version;

            ProgramRow.Text = Loc.T("Программа") + ": Desktop Schematics";
            DeveloperLabel.Text = Loc.T("Разработчик") + ": ";
            RefreshVersionRow();
            BuildRow.Text = Loc.T("Дата сборки") + ": " + buildDate;
            AppPathRow.Text = Loc.T("Путь программы") + ": " + appPath;
            LogPathRow.Text = Loc.T("Путь журнала") + ": " + logPath;
            Localizer.Apply(this);
            Loaded += delegate { Localizer.Apply(this); };
        }

        void RefreshVersionRow()
        {
            string baseText = Loc.T("Версия") + ": " + _version;
            // Подсказок/счётчика кликов нет; статус показывается только после фактического переключения.
            VersionRow.Text = baseText;
        }

        void VersionRow_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                bool toggled = DemoMode.RegisterVersionClick();
                if (!toggled) return;
                RefreshVersionRow();
                string state = DemoMode.Enabled ? "включён" : "выключен";
                VersionRow.Text = Loc.T("Версия") + ": " + _version + "   " + Loc.T("Тестовый режим") + ": " + Loc.T(state);
                Log.Write("Demo mode toggled from About: " + state);
            }
            catch (Exception ex)
            {
                Log.Write("AboutDialog demo toggle error: " + ex.Message);
            }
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
