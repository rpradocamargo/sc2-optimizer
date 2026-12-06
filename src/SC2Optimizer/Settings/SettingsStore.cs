using System.IO;
using System.Text.Json;
using SC2Optimizer.Diagnostics;

namespace SC2Optimizer.Settings;

/// <summary>JSON persistence under %LocalAppData%\SC2Optimizer\settings.json.</summary>
public static class SettingsStore
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public static string SettingsPath =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "SC2Optimizer", "settings.json");

    public static AppSettings Load()
    {
        try
        {
            if (File.Exists(SettingsPath))
            {
                var settings = JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(SettingsPath), JsonOptions);
                if (settings is not null)
                    return settings;
            }
        }
        catch (Exception ex)
        {
            DiagnosticsLogger.Log($"Could not load settings ({ex.Message}); using defaults.");
        }
        return AppSettings.Defaults();
    }

    public static void Save(AppSettings settings)
    {
        try
        {
            string? directory = Path.GetDirectoryName(SettingsPath);
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);
            File.WriteAllText(SettingsPath, JsonSerializer.Serialize(settings, JsonOptions));
        }
        catch (Exception ex)
        {
            DiagnosticsLogger.Log($"Could not save settings: {ex.Message}");
        }
    }
}
