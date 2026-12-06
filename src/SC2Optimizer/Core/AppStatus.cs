namespace SC2Optimizer.Core;

/// <summary>Live state of the optimizer, shared by the main window, tray icon and flyout.</summary>
public enum AppStatus
{
    Waiting,
    Detected,
    Optimized,
    Closed,
    Failed,
}

public static class AppStatusText
{
    public static string Text(AppStatus status) => status switch
    {
        AppStatus.Detected => "StarCraft II detected",
        AppStatus.Optimized => "Optimizations applied",
        AppStatus.Closed => "StarCraft II closed",
        AppStatus.Failed => "Optimization failed",
        _ => "Waiting for StarCraft II",
    };
}
