using SimpleIP.Models;
using System.IO;
using System.Text.Json;
using System.Windows;

namespace SimpleIP.Services
{
    public class ConfigurationManager
    {
        private readonly string _configDirectory;
        private readonly JsonSerializerOptions _options;

        public ConfigurationManager()
        {
            _configDirectory = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "SimpleIP",
                "Configurations");

            if (!Directory.Exists(_configDirectory))
            {
                Directory.CreateDirectory(_configDirectory);
            }

            _options = new JsonSerializerOptions { WriteIndented = true };
        }

        public List<NetworkConfiguration> GetAllConfigurations()
        {
            var configurations = new List<NetworkConfiguration>();

            if (!Directory.Exists(_configDirectory))
                return configurations;

            var files = Directory.GetFiles(_configDirectory, "*.json");
            foreach (var file in files)
            {
                try
                {
                    var json = File.ReadAllText(file);
                    var config = JsonSerializer.Deserialize<NetworkConfiguration>(json);
                    if (config != null)
                    {
                        configurations.Add(config);
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error loading {file}: {ex.Message}");
                }
            }

            return configurations.OrderByDescending(c => c.CreatedDate).ToList();
        }

        public bool SaveConfiguration(NetworkConfiguration configuration)
        {
            try
            {
                var fileName = SanitizeFileName(configuration.Name) + ".json";
                var filePath = Path.Combine(_configDirectory, fileName);

                var json = JsonSerializer.Serialize(configuration, _options);
                File.WriteAllText(filePath, json);

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving configuration: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }

        public NetworkConfiguration? LoadConfiguration(string name)
        {
            try
            {
                var fileName = SanitizeFileName(name) + ".json";
                var filePath = Path.Combine(_configDirectory, fileName);

                if (!File.Exists(filePath))
                    return null;

                var json = File.ReadAllText(filePath);
                return JsonSerializer.Deserialize<NetworkConfiguration>(json);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading configuration: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return null;
            }
        }

        public bool DeleteConfiguration(string name)
        {
            try
            {
                var fileName = SanitizeFileName(name) + ".json";
                var filePath = Path.Combine(_configDirectory, fileName);

                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting configuration: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }

        private static string SanitizeFileName(string fileName)
        {
            return Path.GetInvalidFileNameChars()
                .Aggregate(fileName, (current, c) => current.Replace(c.ToString(), "_"));
        }
    }
}
