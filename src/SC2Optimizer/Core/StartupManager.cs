using System.Diagnostics;
using System.Reflection;
using Microsoft.Win32;
using SC2Optimizer.Diagnostics;

namespace SC2Optimizer.Core;

/// <summary>
/// Start with Windows, via the per-user Run key only. This is the one
/// registry write the app ever makes, and only when the user turns the
/// setting on. Turning it off removes the value. Portable mode skips it.
/// </summary>
public static class StartupManager
{
    private const string ValueName = "SC2Optimizer";
    private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";

    public static void Apply(bool enabled, bool portable = false)
    {
        if (portable)
            return;
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(RunKey, writable: true);
            if (key is null)
                return;
            if (enabled)
            {
                string exe = Process.GetCurrentProcess().MainModule?.FileName
                    ?? Assembly.GetExecutingAssembly().Location;
                if (string.IsNullOrWhiteSpace(exe))
                    return;
                key.SetValue(ValueName, $"\"{exe}\" --tray");
                DiagnosticsLogger.Log("Start with Windows enabled.");
            }
            else
            {
                key.DeleteValue(ValueName, throwOnMissingValue: false);
                DiagnosticsLogger.Log("Start with Windows disabled.");
            }
        }
        catch (Exception ex)
        {
            DiagnosticsLogger.Log($"Start with Windows could not be applied: {ex.Message}");
        }
    }
}
