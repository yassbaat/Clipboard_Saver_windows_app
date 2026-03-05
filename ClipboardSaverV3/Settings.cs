using System;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;

namespace ClipboardSaver
{
    public class AppSettings
    {
        public string SavePath { get; set; } = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "ClipboardSaver");
        public bool SaveInActiveExplorer { get; set; } = true;
        public bool IsFirstRun { get; set; } = true;
        
        // Hotkey Settings
        public Keys HotKey { get; set; } = Keys.V;
        public KeyModifiers Modifiers { get; set; } = KeyModifiers.Control | KeyModifiers.Alt;

        private static string ConfigFile => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ClipboardSaverV3", "settings.json");

        public static AppSettings Load()
        {
            try
            {
                if (File.Exists(ConfigFile))
                {
                    string json = File.ReadAllText(ConfigFile);
                    return JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
                }
            }
            catch { }
            return new AppSettings();
        }

        public void Save()
        {
            try
            {
                string dir = Path.GetDirectoryName(ConfigFile);
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                string json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(ConfigFile, json);
            }
            catch { }
        }
    }
    
    [Flags]
    public enum KeyModifiers
    {
        None = 0,
        Alt = 1,
        Control = 2,
        Shift = 4,
        Windows = 8
    }
}
