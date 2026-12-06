using System.Windows;
using System.Windows.Media;
using Microsoft.Win32;
using SC2Optimizer.Core;
using SC2Optimizer.Diagnostics;
using SC2Optimizer.Settings;
using SC2Optimizer.Topology;

namespace SC2Optimizer;

public partial class App : System.Windows.Application
{
    /// <summary>Topology detected once at startup and shared with the main window.</summary>
    public CpuTopology Topology { get; set; } = null!;

    public AppSettings Settings { get; private set; } = AppSettings.Defaults();

    /// <summary>--tray: start hidden in the tray. --portable: skip Start with Windows registry behaviour.</summary>
    public bool StartHidden { get; private set; }
    public bool Portable { get; private set; }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        foreach (string arg in e.Args)
        {
            if (arg == "--tray")
                StartHidden = true;
            if (arg == "--portable")
                Portable = true;
        }

        Settings = SettingsStore.Load();
        ApplyAppearance(Settings.Appearance);
        if (!Portable)
            StartupManager.Apply(Settings.StartWithWindows, portable: false);

        DiagnosticsLogger.Log("SC2 Optimizer started.");
        Topology = CpuTopologyDetector.Detect();
        DiagnosticsLogger.Log($"CPU: {Topology.DetailLine}");

        var main = new MainWindow(Settings, Portable);
        MainWindow = main;
        if (!StartHidden)
            main.Show();
    }

    /// <summary>Apply System (follow Windows), Light, or Dark. Sets every theme brush explicitly, so switching at runtime works.</summary>
    public void ApplyAppearance(AppearanceMode mode)
    {
        bool light = mode switch
        {
            AppearanceMode.Light => true,
            AppearanceMode.Dark => false,
            _ => ReadWindowsLightTheme(),
        };
        ApplyTheme(light);
    }

    /// <summary>Reads HKCU ...\Themes\Personalize AppsUseLightTheme (1 = light, 0 = dark).</summary>
    private static bool ReadWindowsLightTheme()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(
                @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");
            if (key?.GetValue("AppsUseLightTheme") is int value)
                return value != 0;
        }
        catch
        {
            // Default to light when the key cannot be read.
        }
        return true;
    }

    private void ApplyTheme(bool light)
    {
        if (light)
        {
            Set("WindowBackground", 0xF3, 0xF3, 0xF3);
            Set("CardBackground", 0xFF, 0xFF, 0xFF);
            Set("HoverBackground", 0xE8, 0xE8, 0xE8);
            Set("SidebarBackground", 0xF9, 0xF9, 0xF9);
            Set("SidebarSelectedBackground", 0xE8, 0xE8, 0xE8);
            Set("PrimaryText", 0x1B, 0x1B, 0x1B);
            Set("SecondaryText", 0x61, 0x61, 0x61);
            Set("BorderBrush", 0xE0, 0xE0, 0xE0);
        }
        else
        {
            Set("WindowBackground", 0x20, 0x20, 0x20);
            Set("CardBackground", 0x2B, 0x2B, 0x2B);
            Set("HoverBackground", 0x3A, 0x3A, 0x3A);
            Set("SidebarBackground", 0x1A, 0x1A, 0x1A);
            Set("SidebarSelectedBackground", 0x33, 0x33, 0x33);
            Set("PrimaryText", 0xFF, 0xFF, 0xFF);
            Set("SecondaryText", 0xC7, 0xC7, 0xC7);
            Set("BorderBrush", 0x3F, 0x3F, 0x3F);
        }
        // Green accent in both themes.
        Set("AccentBrush", 0x16, 0xA3, 0x4A);
        Set("StatusOkBrush", 0x16, 0xA3, 0x4A);
    }

    private void Set(string key, byte r, byte g, byte b) =>
        Resources[key] = new SolidColorBrush(System.Windows.Media.Color.FromRgb(r, g, b));
}
