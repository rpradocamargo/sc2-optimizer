using SC2Optimizer.Optimization;

namespace SC2Optimizer.Settings;

public enum AfterCloseAction
{
    KeepOpen,
    AutoClose,
}

public enum AppearanceMode
{
    System,
    Light,
    Dark,
}

/// <summary>User preferences. Minimal by design: six settings, nothing else.</summary>
public sealed class AppSettings
{
    public bool AutoOptimize { get; set; } = true;
    public SchedulingMode Scheduling { get; set; } = SchedulingMode.Automatic;
    public PriorityMode Priority { get; set; } = PriorityMode.AboveNormal;
    public AfterCloseAction AfterClose { get; set; } = AfterCloseAction.KeepOpen;
    public bool StartWithWindows { get; set; } = false;
    public AppearanceMode Appearance { get; set; } = AppearanceMode.System;

    public static AppSettings Defaults() => new();
}
