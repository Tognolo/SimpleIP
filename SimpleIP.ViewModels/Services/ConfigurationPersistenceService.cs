using SimpleIP.Models;
using System.IO;
using System.Text.Json;

namespace SimpleIP.ViewModels.Services;

public class ConfigurationPersistenceService
{
    private readonly string _configurationDirectory;
    private readonly string _configurationsFilePath;

    public ConfigurationPersistenceService()
    {
        // Use AppData\Local\SimpleIP for user configurations
        _configurationDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "SimpleIP"
        );

        _configurationsFilePath = Path.Combine(_configurationDirectory, "configurations.json");

        // Create directory if it doesn't exist
        if (!Directory.Exists(_configurationDirectory))
        {
            Directory.CreateDirectory(_configurationDirectory);
        }
    }

    public List<NetworkConfiguration> LoadConfigurations()
    {
        try
        {
            if (!File.Exists(_configurationsFilePath))
            {
                return new List<NetworkConfiguration>();
            }

            var json = File.ReadAllText(_configurationsFilePath);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var configurations = JsonSerializer.Deserialize<List<NetworkConfiguration>>(json, options);
            return configurations ?? new List<NetworkConfiguration>();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error loading configurations: {ex.Message}");
            return new List<NetworkConfiguration>();
        }
    }

    public void SaveConfigurations(List<NetworkConfiguration> configurations)
    {
        try
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(configurations, options);
            File.WriteAllText(_configurationsFilePath, json);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error saving configurations: {ex.Message}");
        }
    }

    public void SaveConfiguration(NetworkConfiguration configuration)
    {
        try
        {
            var configurations = LoadConfigurations();
            var existingIndex = configurations.FindIndex(c => c.Name == configuration.Name);
            
            if (existingIndex >= 0)
            {
                configurations[existingIndex] = configuration;
            }
            else
            {
                configurations.Add(configuration);
            }

            SaveConfigurations(configurations);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error saving configuration: {ex.Message}");
        }
    }

    public void DeleteConfiguration(NetworkConfiguration configuration)
    {
        try
        {
            var configurations = LoadConfigurations();
            configurations.RemoveAll(c => c.Name == configuration.Name);
            SaveConfigurations(configurations);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error deleting configuration: {ex.Message}");
        }
    }
}
