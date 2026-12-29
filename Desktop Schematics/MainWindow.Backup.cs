using System;
using System.IO;
using System.Windows;
using Microsoft.Win32;

namespace MonitorPresets
{
    // Экспорт/импорт всех пользовательских данных одним архивом .zip.
    public partial class MainWindow : Window
    {
        void BtnBackupExport_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new SaveFileDialog();
            dlg.FileName = "desktop-data-" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".zip";
            dlg.DefaultExt = ".zip";
            dlg.InitialDirectory = Tools.Root;
            dlg.Filter = Loc.T("Архив данных (*.zip)|*.zip");
            dlg.FilterIndex = 1;
            if (dlg.ShowDialog(this) != true) return;

            // FileMode.CreateNew не перезаписывает молча — спрашиваем подтверждение.
            bool overwrite = false;
            if (File.Exists(dlg.FileName))
            {
                var ask = ThemedMessageBox.Show(this,
                    Loc.T("Архив уже существует. Заменить его?") + "\n" + dlg.FileName,
                    Loc.T("Экспорт данных…"), MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (ask != MessageBoxResult.Yes) return;
                overwrite = true;
            }
            try
            {
                string report = BackupService.ExportBackup(dlg.FileName, overwrite);
                Log.Write("backup export dialog: " + dlg.FileName);
                LogUi(report);
                SetStatus(report);
                ThemedMessageBox.Show(this, report + Environment.NewLine + Environment.NewLine + dlg.FileName,
                    Loc.T("Экспорт данных…"), MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                Log.Write("backup export UI error: " + ex);
                Warn(Loc.T("Не удалось экспортировать данные: ") + ex.Message);
            }
        }

        void BtnBackupImport_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog();
            dlg.InitialDirectory = Tools.Root;
            dlg.DefaultExt = ".zip";
            dlg.Filter = Loc.T("Архив данных (*.zip)|*.zip");
            dlg.FilterIndex = 1;
            dlg.CheckFileExists = true;
            if (dlg.ShowDialog(this) != true) return;

            var confirm = ThemedMessageBox.Show(this,
                Loc.T("Импортировать данные из архива?\nПеред импортом текущие данные будут сохранены в отдельную папку.\nПо умолчанию существующие файлы не перезаписываются."),
                Loc.T("Импорт данных…"), MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (confirm != MessageBoxResult.Yes) return;

            // Отдельное подтверждение на режим «Заменить настройки».
            var replaceAsk = ThemedMessageBox.Show(this,
                Loc.T("Заменить настройки из архива?\nСуществующие файлы будут заменены, включая горячие клавиши и события.\nПри ошибке импорт будет откачен."),
                Loc.T("Импорт данных…"), MessageBoxButton.YesNo, MessageBoxImage.Question);
            bool replaceSettings = replaceAsk == MessageBoxResult.Yes;
            try
            {
                string report = BackupService.ImportBackup(dlg.FileName, replaceSettings);
                Log.Write("backup import dialog: " + dlg.FileName + " replace=" + replaceSettings);
                LogUi(report);
                SetStatus(report);

                RefreshIconLibrary();
                RefreshHotkeys();
                RefreshEvents();
                ThemedMessageBox.Show(this, report, Loc.T("Импорт данных…"),
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                Log.Write("backup import UI error: " + ex);
                Warn(Loc.T("Не удалось импортировать данные: ") + ex.Message);
            }
        }
    }
}
