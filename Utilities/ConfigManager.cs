using System;
using System.IO;
using System.Text.Json;

namespace ChangeBackground.Utilities
{
    public static class ConfigManager
    {
        private static readonly string ConfigDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "Roaming",
            "Autodesk",
            "ApplicationPlugins",
            "ChangeBackground.bundle",
            "Contents");
        
        private static readonly string ConfigFilePath = Path.Combine(ConfigDir, "config.json");
        private static Config _config;

        public class Config
        {
            public double ClickWindowMs { get; set; } = 2000;
        }

        /// <summary>
        /// Loads the configuration from the JSON file. Creates a default config if it doesn't exist.
        /// </summary>
        public static void LoadConfig()
        {
            try
            {
                // Ensure directory exists
                if (!Directory.Exists(ConfigDir))
                {
                    Directory.CreateDirectory(ConfigDir);
                    LoggingUtility.Log($"Created config directory: {ConfigDir}");
                }

                // Load existing config or create default
                if (File.Exists(ConfigFilePath))
                {
                    string jsonContent = File.ReadAllText(ConfigFilePath);
                    _config = JsonSerializer.Deserialize<Config>(jsonContent);
                    LoggingUtility.Log($"Loaded config from: {ConfigFilePath} (ClickWindowMs: {_config.ClickWindowMs})");
                }
                else
                {
                    _config = new Config();
                    SaveConfig();
                    LoggingUtility.Log($"Created default config at: {ConfigFilePath}");
                }
            }
            catch (Exception ex)
            {
                LoggingUtility.Log($"Error loading config: {ex.Message}. Using default config.");
                _config = new Config();
            }
        }

        /// <summary>
        /// Saves the current configuration to the JSON file.
        /// </summary>
        private static void SaveConfig()
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string jsonContent = JsonSerializer.Serialize(_config, options);
                File.WriteAllText(ConfigFilePath, jsonContent);
                LoggingUtility.Log($"Saved config to: {ConfigFilePath}");
            }
            catch (Exception ex)
            {
                LoggingUtility.Log($"Error saving config: {ex.Message}");
            }
        }

        /// <summary>
        /// Gets the configured click window duration in milliseconds.
        /// </summary>
        public static double GetClickWindowMs()
        {
            if (_config == null)
            {
                LoadConfig();
            }

            return _config.ClickWindowMs;
        }

        /// <summary>
        /// Sets the click window duration and saves it to the config file.
        /// </summary>
        public static void SetClickWindowMs(double clickWindowMs)
        {
            if (_config == null)
            {
                LoadConfig();
            }

            _config.ClickWindowMs = clickWindowMs;
            SaveConfig();
            LoggingUtility.Log($"Updated ClickWindowMs to: {clickWindowMs}");
        }
    }
}
