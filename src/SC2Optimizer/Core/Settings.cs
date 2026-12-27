using System;
using System.Collections.Generic;
using System.IO;

namespace SC2Optimizer.Core
{
    public enum ThemeMode { System, Light, Dark }

    /// <summary>A handful of settings, kept in %APPDATA%\SC2Optimizer\settings.ini.</summary>
    public sealed class Settings
    {
        public bool Enabled = true;
        public bool ExitWithGame = false;
        /// <summary>GitHub build only: the Store updates its own.</summary>
        public bool AutoUpdate = true;
        public ThemeMode Theme = ThemeMode.System;
        public bool TrayHintShown = false;
        /// <summary>Language code, or empty to follow Windows.</summary>
        public string Language = "";

        private static string Dir { get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SC2Optimizer"); } }
        private static string FilePath { get { return Path.Combine(Dir, "settings.ini"); } }

        public static Settings Load()
        {
            var s = new Settings();
            try
            {
                if (!File.Exists(FilePath)) return s;
                var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                foreach (var line in File.ReadAllLines(FilePath))
                {
                    int eq = line.IndexOf('=');
                    if (eq > 0) map[line.Substring(0, eq).Trim()] = line.Substring(eq + 1).Trim();
                }
                string v;
                if (map.TryGetValue("enabled", out v)) s.Enabled = v != "0" && !v.Equals("false", StringComparison.OrdinalIgnoreCase);
                if (map.TryGetValue("exit_with_game", out v)) s.ExitWithGame = v == "1" || v.Equals("true", StringComparison.OrdinalIgnoreCase);
                if (map.TryGetValue("auto_update", out v)) s.AutoUpdate = v != "0" && !v.Equals("false", StringComparison.OrdinalIgnoreCase);
                if (map.TryGetValue("tray_hint_shown", out v)) s.TrayHintShown = v == "1";
                if (map.TryGetValue("language", out v)) s.Language = v;
                ThemeMode t;
                if (map.TryGetValue("theme", out v) && Enum.TryParse(v, true, out t)) s.Theme = t;
            }
            catch { }
            return s;
        }

        public void Save()
        {
            try
            {
                Directory.CreateDirectory(Dir);
                File.WriteAllLines(FilePath, new[]
                {
                    "enabled=" + (Enabled ? "1" : "0"),
                    "exit_with_game=" + (ExitWithGame ? "1" : "0"),
                    "auto_update=" + (AutoUpdate ? "1" : "0"),
                    "theme=" + Theme.ToString().ToLowerInvariant(),
                    "tray_hint_shown=" + (TrayHintShown ? "1" : "0"),
                    "language=" + (Language ?? ""),
                });
            }
            catch { }
        }
    }
}
