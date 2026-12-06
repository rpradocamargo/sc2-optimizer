using System.Diagnostics;
using System.IO;

namespace SC2Optimizer.Diagnostics;

/// <summary>Append-only plain-text log under %LocalAppData%\SC2Optimizer\logs\.</summary>
public static class DiagnosticsLogger
{
    private static readonly object Lock = new();
    private static readonly List<string> RecentLines = new();

    public static string LogDirectory =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "SC2Optimizer", "logs");

    public static string LogPath => Path.Combine(LogDirectory, "optimizer.log");

    public static event EventHandler<string>? LineLogged;

    public static void Log(string message)
    {
        string line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss}  {message}";
        lock (Lock)
        {
            RecentLines.Add(line);
            if (RecentLines.Count > 200)
                RecentLines.RemoveAt(0);
            try
            {
                Directory.CreateDirectory(LogDirectory);
                File.AppendAllText(LogPath, line + Environment.NewLine);
            }
            catch
            {
                // Logging must never crash the optimizer.
            }
        }
        LineLogged?.Invoke(null, line);
    }

    public static IReadOnlyList<string> GetRecentLines(int count = 30)
    {
        lock (Lock)
        {
            return RecentLines.Skip(Math.Max(0, RecentLines.Count - count)).ToList();
        }
    }
}
