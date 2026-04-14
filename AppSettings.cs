using System;
using System.IO;
using System.Text.Json;

namespace SpeechToWordApp
{
    internal class AppSettings
    {
        private static readonly string SettingsFilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "SpeechToWordApp",
            "settings.json"
        );

        public string SpeechApiKey { get; set; } = string.Empty;
        public string SpeechRegion { get; set; } = string.Empty;
        public string RecognitionLanguage { get; set; } = "th-TH";
        public string DefaultSaveDirectory { get; set; } = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

        public static AppSettings Load()
        {
            try
            {
                if (File.Exists(SettingsFilePath))
                {
                    string json = File.ReadAllText(SettingsFilePath);
                    return JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
                }
            }
            catch (Exception)
            {
                // Return default settings if file is corrupted or unreadable
            }
            return new AppSettings();
        }

        public void Save()
        {
            try
            {
                string? directory = Path.GetDirectoryName(SettingsFilePath);
                if (directory != null && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                string json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(SettingsFilePath, json);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"ไม่สามารถบันทึกการตั้งค่าได้: {ex.Message}", ex);
            }
        }

        public bool IsConfigured()
        {
            return !string.IsNullOrWhiteSpace(SpeechApiKey) &&
                   !string.IsNullOrWhiteSpace(SpeechRegion);
        }
    }
}
