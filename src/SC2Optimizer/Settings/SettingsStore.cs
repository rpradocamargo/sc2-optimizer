using System.Globalization;
using System.IO;
using SC2Optimizer.Diagnostics;
using SC2Optimizer.Optimization;

namespace SC2Optimizer.Settings;

/// <summary>
/// Dependency-free persistence: one key=value line per setting in
/// %LocalAppData%\SC2Optimizer\settings.txt. System.Text.Json is not
/// built into .NET Framework 4.8, and no NuGet package is added for it.
/// An old settings.json from the .NET 10 build, if present, is ignored
/// and defaults are used instead.
/// </summary>
public static class SettingsStore
{
    public static string SettingsPath =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "SC2Optimizer", "settings.txt");

    public static AppSettings Load()
    {
        var settings = AppSettings.Defaults();
        try
        {
            if (!File.Exists(SettingsPath))
                return settings;

            foreach (string rawLine in File.ReadAllLines(SettingsPath))
            {
                string line = rawLine.Trim();
                if (line.Length == 0 || line.StartsWith("#", StringComparison.Ordinal))
                    continue;
                int eq = line.IndexOf('=');
                if (eq <= 0)
                    continue;
                string key = line.Substring(0, eq).Trim();
                string value = line.Substring(eq + 1).Trim();
                switch (key)
                {
                    case "AutoOptimize":
                        if (bool.TryParse(value, out bool auto))
                            settings.AutoOptimize = auto;
                        break;
                    case "Scheduling":
                        if (Enum.TryParse(value, out SchedulingMode scheduling))
                            settings.Scheduling = scheduling;
                        break;
                    case "Priority":
                        if (Enum.TryParse(value, out PriorityMode priority))
                            settings.Priority = priority;
                        break;
                    case "AfterClose":
                        if (Enum.TryParse(value, out AfterCloseAction afterClose))
                            settings.AfterClose = afterClose;
                        break;
                    case "StartWithWindows":
                        if (bool.TryParse(value, out bool start))
                            settings.StartWithWindows = start;
                        break;
                    case "Appearance":
                        if (Enum.TryParse(value, out AppearanceMode appearance))
                            settings.Appearance = appearance;
                        break;
                }
            }
        }
        catch (Exception ex)
        {
            DiagnosticsLogger.Log($"Could not load settings ({ex.Message}); using defaults.");
            return AppSettings.Defaults();
        }
        return settings;
    }

    public static void Save(AppSettings settings)
    {
        try
        {
            string? directory = Path.GetDirectoryName(SettingsPath);
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);
            string[] lines =
            {
                "# SC2 Optimizer settings (key=value, one per line)",
                "AutoOptimize=" + settings.AutoOptimize.ToString(CultureInfo.InvariantCulture),
                "Scheduling=" + settings.Scheduling,
                "Priority=" + settings.Priority,
                "AfterClose=" + settings.AfterClose,
                "StartWithWindows=" + settings.StartWithWindows.ToString(CultureInfo.InvariantCulture),
                "Appearance=" + settings.Appearance,
            };
            File.WriteAllLines(SettingsPath, lines);
        }
        catch (Exception ex)
        {
            DiagnosticsLogger.Log($"Could not save settings: {ex.Message}");
        }
    }
}
