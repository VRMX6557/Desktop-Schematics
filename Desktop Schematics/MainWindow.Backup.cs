using System;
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
            dlg.Filter = "Архив данных (*.zip)|*.zip";
            dlg.FilterIndex = 1;
            if (dlg.ShowDialog(this) != true) return;
            try
            {
                string report = BackupService.ExportBackup(dlg.FileName);
                Log.Write("backup export dialog: " + dlg.FileName);
                LogUi(report);
                SetStatus(report);
                MessageBox.Show(this, report + Environment.NewLine + Environment.NewLine + dlg.FileName,
                    Loc.T("Экспорт данных…"), MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                Log.Write("backup export UI error: " + ex);
                Warn("Не удалось экспортировать данные: " + ex.Message);
            }
        }

        void BtnBackupImport_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog();
            dlg.InitialDirectory = Tools.Root;
            dlg.DefaultExt = ".zip";
            dlg.Filter = "Архив данных (*.zip)|*.zip";
            dlg.FilterIndex = 1;
            dlg.CheckFileExists = true;
            if (dlg.ShowDialog(this) != true) return;

            var confirm = MessageBox.Show(this,
                "Импортировать данные из архива?\nСуществующие файлы не будут перезаписаны: для коллизий создаются копии.\nПеред импортом текущие данные будут сохранены в отдельную папку.",
                Loc.T("Импорт данных…"), MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (confirm != MessageBoxResult.Yes) return;
            try
            {
                string report = BackupService.ImportBackup(dlg.FileName);
                Log.Write("backup import dialog: " + dlg.FileName);
                LogUi(report);
                SetStatus(report);
                RefreshPresets();
                MessageBox.Show(this, report, Loc.T("Импорт данных…"),
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                Log.Write("backup import UI error: " + ex);
                Warn("Не удалось импортировать данные: " + ex.Message);
            }
        }
    }
}
