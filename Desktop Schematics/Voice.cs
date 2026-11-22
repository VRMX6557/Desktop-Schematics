using System;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;

namespace MonitorPresets
{
    // Глобальные настройки голосовых команд (app.voice.json).
    public class VoiceSettings
    {
        public bool allowRecording { get; set; }
        public int deviceIndex { get; set; }
        public string language { get; set; }
        public int timeoutMs { get; set; }

        public VoiceSettings()
        {
            allowRecording = true;
            deviceIndex = -1;
            language = "ru-RU";
            timeoutMs = 5000;
        }
    }

    public static class VoiceStore
    {
        public static VoiceSettings Load()
        {
            string path = Path.Combine(Tools.Root, "app.voice.json");
            try
            {
                if (!File.Exists(path)) return new VoiceSettings();
                string json = File.ReadAllText(path);
                if (string.IsNullOrEmpty(json)) return new VoiceSettings();
                JavaScriptSerializer js = new JavaScriptSerializer();
                VoiceSettings settings = js.Deserialize<VoiceSettings>(json);
                return settings ?? new VoiceSettings();
            }
            catch (Exception ex)
            {
                Log.Write("VoiceStore.Load error: " + ex.Message);
                return new VoiceSettings();
            }
        }

        public static void Save(VoiceSettings settings)
        {
            if (settings == null) settings = new VoiceSettings();
            string path = Path.Combine(Tools.Root, "app.voice.json");
            try
            {
                JavaScriptSerializer js = new JavaScriptSerializer();
                Tools.WriteTextAtomic(path, js.Serialize(settings), new UTF8Encoding(true));
            }
            catch (Exception ex)
            {
                Log.Write("VoiceStore.Save error: " + ex.Message);
            }
        }
    }
}
