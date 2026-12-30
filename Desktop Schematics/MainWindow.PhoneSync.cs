using System;

namespace MonitorPresets
{
    // Обновление списков ПК после команд мобильного приложения.
    // Новых визуальных элементов не добавляет.
    public partial class MainWindow
    {
        internal void PhoneRefresh(string kind)
        {
            try
            {
                if (kind == "all" || kind == "profiles") RefreshProfiles();
                if (kind == "all" || kind == "schemes") RefreshSchemePicker();
                if (kind == "all" || kind == "icons") RefreshIconLibrary();
                if (kind == "all" || kind == "windows") RefreshWindowLibrary();
                if (kind == "all" || kind == "events") RefreshEvents();
                if (kind == "all" || kind == "hotkeys") RefreshHotkeys();
            }
            catch (Exception ex)
            {
                Log.Write("PhoneRefresh error: " + ex.Message);
            }
        }
    }
}
