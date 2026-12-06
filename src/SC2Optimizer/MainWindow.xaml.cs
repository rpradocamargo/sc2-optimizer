using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Media;
using SC2Optimizer.Core;
using SC2Optimizer.Detection;
using SC2Optimizer.Diagnostics;
using SC2Optimizer.Optimization;
using SC2Optimizer.Settings;
using SC2Optimizer.Topology;
using SC2Optimizer.Views;

namespace SC2Optimizer;

public partial class MainWindow : Window
{
    private enum Page { Overview, Benchmark, Settings }

    private enum BenchmarkPhase { None, DefaultLegRunning, DefaultLegDone, OptimizedLegRunning, Done }

    private readonly AppSettings _settings;
    private readonly bool _portable;
    private CpuTopology _topology;
    private readonly Sc2Detector _detector;
    private OptimizerEngine _engine;
    private readonly BenchmarkRunner _benchmark = new();
    private readonly TrayIconManager _tray;
    private TrayFlyout? _flyout;

    private bool _initializing = true;
    private bool _isQuitting;
    private bool _shutdownDone;
    private AppStatus _status = AppStatus.Waiting;
    private string _priorityText = "Above Normal";
    private string _lastSeenText = "—";
    private string _processText = string.Empty;
    private BenchmarkPhase _benchmarkPhase = BenchmarkPhase.None;
    private BenchmarkLegResult? _defaultLegResult;
    private BenchmarkLegResult? _optimizedLegResult;

    public MainWindow(AppSettings settings, bool portable)
    {
        InitializeComponent();
        _settings = settings;
        _portable = portable;
        _topology = ((App)System.Windows.Application.Current).Topology;
        _detector = new Sc2Detector();
        _engine = new OptimizerEngine(_topology);
        _priorityText = PriorityDisplay(_settings.Priority);

        _tray = new TrayIconManager();
        _tray.OpenRequested += (_, _) => ShowMainWindow();
        _tray.FlyoutRequested += (_, _) => ShowFlyout();
        _tray.RefreshRequested += (_, _) => RefreshNow();
        _tray.QuitRequested += (_, _) => QuitApplication();

        _detector.GameDetected += OnGameDetected;
        _detector.GameExited += OnGameExited;
        _benchmark.SampleTaken += (_, _) =>
            Dispatcher.Invoke(() => BenchmarkStatusText.Text =
                $"Benchmark running ({_benchmark.SampleCount} samples)…");

        Closing += MainWindow_Closing;
        Closed += MainWindow_Closed;

        Initialize();
    }

    private void Initialize()
    {
        SchedulingCombo.ItemsSource = new[]
        {
            "Automatic (recommended)",
            "Performance cores prioritized",
            "Windows default scheduling",
        };
        PriorityCombo.ItemsSource = new[]
        {
            "Windows default",
            "Above Normal",
            "High (advanced)",
        };
        AfterCloseCombo.ItemsSource = new[]
        {
            "Keep SC2 Optimizer open",
            "Automatically close SC2 Optimizer",
        };
        AppearanceCombo.ItemsSource = new[]
        {
            "System (follow Windows)",
            "Light",
            "Dark",
        };

        AutoOptimizeToggle.IsChecked = _settings.AutoOptimize;
        SchedulingCombo.SelectedIndex = (int)_settings.Scheduling;
        PriorityCombo.SelectedIndex = (int)_settings.Priority;
        AfterCloseCombo.SelectedIndex = (int)_settings.AfterClose;
        StartWithWindowsToggle.IsChecked = _settings.StartWithWindows;
        AppearanceCombo.SelectedIndex = (int)_settings.Appearance;

        _initializing = false;

        UpdateOverview();
        SetStatus(AppStatus.Waiting);
        _detector.Check(); // Pick up a game that is already running.
        _detector.Start();
    }

    // ------------------------------------------------------------------
    // Pages and window behaviour
    // ------------------------------------------------------------------

    private void NavRadio_Checked(object sender, RoutedEventArgs e)
    {
        if (_initializing)
            return;
        if (NavOverviewRadio.IsChecked == true)
            SelectPage(Page.Overview);
        else if (NavBenchmarkRadio.IsChecked == true)
            SelectPage(Page.Benchmark);
        else if (NavSettingsRadio.IsChecked == true)
            SelectPage(Page.Settings);
    }

    private void SelectPage(Page page)
    {
        OverviewPage.Visibility = page == Page.Overview ? Visibility.Visible : Visibility.Collapsed;
        BenchmarkPage.Visibility = page == Page.Benchmark ? Visibility.Visible : Visibility.Collapsed;
        SettingsPage.Visibility = page == Page.Settings ? Visibility.Visible : Visibility.Collapsed;
    }

    public void ShowMainWindow()
    {
        _flyout?.Hide();
        Show();
        if (WindowState == WindowState.Minimized)
            WindowState = WindowState.Normal;
        Activate();
    }

    public void ShowSettingsPage()
    {
        ShowMainWindow();
        NavSettingsRadio.IsChecked = true;
    }

    public void ShowFlyout()
    {
        _flyout ??= new TrayFlyout(ShowMainWindow, RefreshNow, QuitApplication, ShowSettingsPage);
        _flyout.Update(_status, _topology.Summary, _priorityText, _lastSeenText, _processText);
        _flyout.ShowFlyout();
    }

    public void RefreshNow()
    {
        try
        {
            var fresh = CpuTopologyDetector.Detect();
            if (!_engine.IsApplied)
            {
                _topology = fresh;
                _engine = new OptimizerEngine(fresh);
                ((App)System.Windows.Application.Current).Topology = fresh;
            }
            UpdateOverview();
            _detector.Check();
            DiagnosticsLogger.Log("Refreshed.");
        }
        catch (Exception ex)
        {
            DiagnosticsLogger.Log($"Refresh failed: {ex.Message}");
        }
    }

    public void QuitApplication()
    {
        if (_isQuitting)
            return;
        _isQuitting = true;
        _flyout?.Hide();
        Close();
        System.Windows.Application.Current.Shutdown();
    }

    private void MainWindow_Closing(object? sender, CancelEventArgs e)
    {
        if (_isQuitting)
            return;
        // Closing the window hides it to the tray and keeps it running.
        // Quit lives in the tray menu and in the flyout.
        e.Cancel = true;
        Hide();
        _flyout?.Hide();
        DiagnosticsLogger.Log("Hidden to tray.");
    }

    private void MainWindow_Closed(object? sender, EventArgs e)
    {
        if (_shutdownDone)
            return;
        _shutdownDone = true;
        _detector.Stop();
        if (_benchmark.IsRunning)
        {
            try { _benchmark.StopLeg(null, null); } catch { /* best effort */ }
        }
        _engine.Restore();
        _tray.Dispose();
        _benchmark.Dispose();
        _detector.Dispose();
    }

    // ------------------------------------------------------------------
    // Overview: small technical display
    // ------------------------------------------------------------------

    private void UpdateOverview()
    {
        CpuModelText.Text = $"CPU: {_topology.CpuModel}";
        TopologyText.Text = $"Topology: {_topology.Summary}";
        TilePCores.Text = _topology.PerformancePhysicalCores.ToString();
        TileECores.Text = _topology.EfficiencyPhysicalCores.ToString();
        TileThreads.Text = _topology.LogicalProcessors.ToString();
        TilePriority.Text = _priorityText;
        ProfileQuietText.Text = PlainProfileText();
        UpdateRing();
        RefreshFlyout();
    }

    private void UpdateRing()
    {
        // P-core share: P-core logical processors over all logical
        // processors, computed live. i5-13400F: 12 of 16 = 75%.
        double share = _topology.LogicalProcessors > 0
            ? (double)_topology.PerformanceLogicalIds.Count / _topology.LogicalProcessors
            : 0;
        RingPercentText.Text = $"{Math.Round(share * 100)}%";
        RingDetailText.Text =
            $"{_topology.PerformanceLogicalIds.Count} of {_topology.LogicalProcessors} logical processors";
        double circumference = 2 * Math.PI * 65;
        RingArc.StrokeDashArray = new DoubleCollection
        {
            share * circumference,
            (1 - share) * circumference,
        };
    }

    private string PlainProfileText() => _settings.Scheduling switch
    {
        SchedulingMode.PerformanceCores => "Performance cores first.",
        SchedulingMode.WindowsDefault => "Windows default scheduling.",
        _ => _topology.IsHybrid
            ? "Automatic: P-cores first when the game runs."
            : "Automatic: Windows default scheduling on this CPU.",
    };

    private static string PriorityDisplay(PriorityMode mode) => mode switch
    {
        PriorityMode.AboveNormal => "Above Normal",
        PriorityMode.High => "High",
        _ => "Normal",
    };

    private static string PriorityDisplay(ProcessPriorityClass priority) => priority switch
    {
        ProcessPriorityClass.AboveNormal => "Above Normal",
        ProcessPriorityClass.High => "High",
        ProcessPriorityClass.Normal => "Normal",
        _ => priority.ToString(),
    };

    private void SetStatus(AppStatus status)
    {
        _status = status;
        Dispatcher.Invoke(() =>
        {
            string text = AppStatusText.Text(status);
            string shortText = status switch
            {
                AppStatus.Optimized => "Optimized",
                AppStatus.Detected => "Detected",
                AppStatus.Failed => "Failed",
                AppStatus.Closed => "Closed",
                _ => "Waiting",
            };
            string brushKey = status switch
            {
                AppStatus.Optimized or AppStatus.Detected => "StatusOkBrush",
                AppStatus.Failed => "StatusBadBrush",
                _ => "StatusWaitingBrush",
            };
            var brush = (System.Windows.Media.Brush)System.Windows.Application.Current.Resources[brushKey];
            OverviewStatusText.Text = text;
            OverviewStatusDot.Fill = brush;
            SidebarStatusText.Text = shortText;
            SidebarStatusDot.Fill = brush;
            SidebarProgressBar.Background = status == AppStatus.Optimized
                ? (System.Windows.Media.Brush)System.Windows.Application.Current.Resources["StatusOkBrush"]
                : (System.Windows.Media.Brush)System.Windows.Application.Current.Resources["StatusWaitingBrush"];

            if (status == AppStatus.Optimized)
            {
                OptimizeButton.IsEnabled = false;
                OptimizeButton.Content = "Optimized";
                OptimizeHint.Text = "Optimizations applied. They are restored when the game closes.";
            }
            else if (_detector.IsGameRunning)
            {
                OptimizeButton.IsEnabled = true;
                OptimizeButton.Content = "Optimize now";
                OptimizeHint.Text = "Apply the selected profile now.";
            }
            else
            {
                OptimizeButton.IsEnabled = false;
                OptimizeButton.Content = "Optimize now";
                OptimizeHint.Text = "Start StarCraft II to optimize.";
            }

            _tray.SetStatus(status);
            RefreshFlyout();
        });
    }

    private void RefreshFlyout()
    {
        if (_flyout?.IsVisible == true)
            _flyout.Update(_status, _topology.Summary, _priorityText, _lastSeenText, _processText);
    }

    private void UpdateProcessInfo(Process? process)
    {
        Dispatcher.Invoke(() =>
        {
            if (process is null)
            {
                PidText.Text = "Process: —";
                _processText = string.Empty;
                return;
            }
            PidText.Text = $"Process: {process.ProcessName}.exe  •  PID {process.Id}";
            _processText = $"PID {process.Id}";
        });
    }

    // ------------------------------------------------------------------
    // Game lifecycle
    // ------------------------------------------------------------------

    private void OnGameDetected(object? sender, Process process)
    {
        _lastSeenText = "just now";
        UpdateProcessInfo(process);
        if (_settings.AutoOptimize)
        {
            ApplyOptimization(process);
        }
        else
        {
            SetStatus(AppStatus.Detected);
            ProfileText.Text = "Profile: automatic optimization is off";
            PriorityText.Text = "Priority: unchanged";
        }
    }

    private void OnGameExited(object? sender, Process process)
    {
        if (_benchmark.IsRunning)
        {
            try { _benchmark.StopLeg(null, null); } catch { /* best effort */ }
            _benchmarkPhase = BenchmarkPhase.None;
            Dispatcher.Invoke(() =>
            {
                BenchmarkButton.Content = "Start A/B benchmark";
                StopBenchmarkButton.IsEnabled = false;
            });
        }

        _engine.Restore();
        _lastSeenText = DateTime.Now.ToString("HH:mm");
        UpdateProcessInfo(null);
        Dispatcher.Invoke(() =>
        {
            ProfileText.Text = "Profile: restored to original settings";
            PriorityText.Text = "Priority: restored";
        });
        _priorityText = PriorityDisplay(_settings.Priority);
        UpdateOverview();
        SetStatus(AppStatus.Waiting);
        DiagnosticsLogger.Log("Returned to waiting mode.");

        if (_settings.AfterClose == AfterCloseAction.AutoClose)
            Dispatcher.Invoke(QuitApplication);
    }

    private void ApplyOptimization(Process process)
    {
        var result = _engine.Apply(process, _settings);
        Dispatcher.Invoke(() =>
        {
            if (result.Success)
            {
                SetStatus(AppStatus.Optimized);
                ProfileText.Text = $"Profile: {result.ProfileDescription} — {result.CpuSetsDescription}";
                PriorityText.Text = $"Priority: {result.AppliedPriority}";
                _priorityText = PriorityDisplay(result.AppliedPriority);
                TilePriority.Text = _priorityText;
            }
            else
            {
                SetStatus(AppStatus.Failed);
                ProfileText.Text = $"Profile: failed — {result.ErrorMessage}";
                PriorityText.Text = $"Priority: {process.PriorityClass} (unchanged)";
            }
        });
    }

    // ------------------------------------------------------------------
    // Overview buttons
    // ------------------------------------------------------------------

    private void OptimizeButton_Click(object sender, RoutedEventArgs e)
    {
        var process = _detector.CurrentProcess;
        if (process is null)
        {
            DiagnosticsLogger.Log("Optimize now: StarCraft II is not running.");
            return;
        }
        ApplyOptimization(process);
    }

    private void RefreshButton_Click(object sender, RoutedEventArgs e) => RefreshNow();

    // ------------------------------------------------------------------
    // Settings
    // ------------------------------------------------------------------

    private void SettingChanged(object sender, RoutedEventArgs e)
    {
        if (_initializing)
            return;
        _settings.AutoOptimize = AutoOptimizeToggle.IsChecked == true;
        _settings.Scheduling = (SchedulingMode)Math.Max(0, SchedulingCombo.SelectedIndex);
        _settings.Priority = (PriorityMode)Math.Max(0, PriorityCombo.SelectedIndex);
        _settings.AfterClose = (AfterCloseAction)Math.Max(0, AfterCloseCombo.SelectedIndex);
        _settings.StartWithWindows = StartWithWindowsToggle.IsChecked == true;
        _settings.Appearance = (AppearanceMode)Math.Max(0, AppearanceCombo.SelectedIndex);
        SettingsStore.Save(_settings);
        ((App)System.Windows.Application.Current).ApplyAppearance(_settings.Appearance);
        if (!_portable)
            StartupManager.Apply(_settings.StartWithWindows, portable: false);
        _priorityText = PriorityDisplay(_settings.Priority);
        UpdateOverview();
        DiagnosticsLogger.Log(
            $"Settings saved: AutoOptimize={_settings.AutoOptimize}, Scheduling={_settings.Scheduling}, " +
            $"Priority={_settings.Priority}, AfterClose={_settings.AfterClose}, " +
            $"StartWithWindows={_settings.StartWithWindows}, Appearance={_settings.Appearance}.");
    }

    private void RestoreDefaultsButton_Click(object sender, RoutedEventArgs e)
    {
        var defaults = AppSettings.Defaults();
        _settings.AutoOptimize = defaults.AutoOptimize;
        _settings.Scheduling = defaults.Scheduling;
        _settings.Priority = defaults.Priority;
        _settings.AfterClose = defaults.AfterClose;
        _settings.StartWithWindows = defaults.StartWithWindows;
        _settings.Appearance = defaults.Appearance;
        SettingsStore.Save(_settings);

        _initializing = true;
        AutoOptimizeToggle.IsChecked = _settings.AutoOptimize;
        SchedulingCombo.SelectedIndex = (int)_settings.Scheduling;
        PriorityCombo.SelectedIndex = (int)_settings.Priority;
        AfterCloseCombo.SelectedIndex = (int)_settings.AfterClose;
        StartWithWindowsToggle.IsChecked = _settings.StartWithWindows;
        AppearanceCombo.SelectedIndex = (int)_settings.Appearance;
        _initializing = false;

        ((App)System.Windows.Application.Current).ApplyAppearance(_settings.Appearance);
        if (!_portable)
            StartupManager.Apply(_settings.StartWithWindows, portable: false);
        _priorityText = PriorityDisplay(_settings.Priority);
        UpdateOverview();
        DiagnosticsLogger.Log("Settings restored to defaults.");
    }

    private void OpenLogLink_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            Directory.CreateDirectory(DiagnosticsLogger.LogDirectory);
            Process.Start(new ProcessStartInfo
            {
                FileName = "explorer.exe",
                Arguments = $"\"{DiagnosticsLogger.LogDirectory}\"",
                UseShellExecute = true,
            });
        }
        catch (Exception ex)
        {
            DiagnosticsLogger.Log($"Could not open log folder: {ex.Message}");
        }
    }

    // ------------------------------------------------------------------
    // A/B benchmark
    // ------------------------------------------------------------------

    private void BenchmarkButton_Click(object sender, RoutedEventArgs e)
    {
        var process = _detector.CurrentProcess;
        if (process is null)
        {
            DiagnosticsLogger.Log("Benchmark: StarCraft II is not running.");
            BenchmarkStatusText.Text = "StarCraft II is not running.";
            return;
        }

        switch (_benchmarkPhase)
        {
            case BenchmarkPhase.None:
            case BenchmarkPhase.Done:
                // Leg 1: Windows default scheduling. Restore first so the
                // leg is a true baseline.
                _engine.Restore();
                _defaultLegResult = null;
                _optimizedLegResult = null;
                _benchmark.StartLeg("Default", process);
                _benchmarkPhase = BenchmarkPhase.DefaultLegRunning;
                BenchmarkButton.Content = "Start optimized leg";
                BenchmarkButton.IsEnabled = false;
                StopBenchmarkButton.IsEnabled = true;
                BenchmarkStatusText.Text = "Leg 1 of 2 running: Windows default scheduling. Play the same heavy scene (e.g. a large co-op battle) for both legs.";
                BenchmarkResultText.Text = string.Empty;
                break;

            case BenchmarkPhase.DefaultLegDone:
                // Leg 2: optimized configuration.
                ApplyOptimization(process);
                _benchmark.StartLeg("Optimized", process);
                _benchmarkPhase = BenchmarkPhase.OptimizedLegRunning;
                BenchmarkButton.IsEnabled = false;
                StopBenchmarkButton.IsEnabled = true;
                BenchmarkStatusText.Text = "Leg 2 of 2 running: optimized configuration. Play the same scene as leg 1.";
                break;
        }
    }

    private void StopBenchmarkButton_Click(object sender, RoutedEventArgs e)
    {
        if (!_benchmark.IsRunning)
            return;

        double? avgFps = ParseFps(AvgFpsBox.Text);
        double? lowFps = ParseFps(LowFpsBox.Text);
        var result = _benchmark.StopLeg(avgFps, lowFps);
        StopBenchmarkButton.IsEnabled = false;

        if (_benchmarkPhase == BenchmarkPhase.DefaultLegRunning)
        {
            _defaultLegResult = result;
            _benchmarkPhase = BenchmarkPhase.DefaultLegDone;
            BenchmarkButton.IsEnabled = true;
            BenchmarkStatusText.Text = "Leg 1 finished. Enter the FPS values for leg 1 if you have them, then start the optimized leg and play the same scene.";
            BenchmarkResultText.Text = result.ToSummaryLine();
        }
        else if (_benchmarkPhase == BenchmarkPhase.OptimizedLegRunning)
        {
            _optimizedLegResult = result;
            _benchmarkPhase = BenchmarkPhase.Done;
            BenchmarkButton.IsEnabled = true;
            BenchmarkButton.Content = "Start A/B benchmark";
            BenchmarkStatusText.Text = "A/B benchmark complete.";
            BenchmarkResultText.Text = BuildComparison();
        }
    }

    private static double? ParseFps(string text) =>
        double.TryParse(text, System.Globalization.NumberStyles.Float,
            System.Globalization.CultureInfo.InvariantCulture, out double value) && value > 0
            ? value
            : null;

    private string BuildComparison()
    {
        if (_defaultLegResult is null || _optimizedLegResult is null)
            return "Comparison unavailable: both legs are required.";

        var d = _defaultLegResult;
        var o = _optimizedLegResult;
        var lines = new List<string>
        {
            d.ToSummaryLine(),
            o.ToSummaryLine(),
        };

        if (d.ManualAverageFps.HasValue && o.ManualAverageFps.HasValue)
        {
            double avgDelta = o.ManualAverageFps.Value - d.ManualAverageFps.Value;
            double lowDelta = (o.ManualOnePercentLowFps ?? 0) - (d.ManualOnePercentLowFps ?? 0);
            lines.Add(avgDelta > 0
                ? $"Average FPS: {d.ManualAverageFps:F0} → {o.ManualAverageFps:F0} ({avgDelta:+0;-0} FPS with optimization)."
                : avgDelta < 0
                    ? $"Average FPS: {d.ManualAverageFps:F0} → {o.ManualAverageFps:F0} ({avgDelta:+0;-0} FPS with optimization). Optimization did not help this scene; Windows default scheduling is the better choice here."
                    : "Average FPS unchanged between the two legs.");
            if (d.ManualOnePercentLowFps.HasValue && o.ManualOnePercentLowFps.HasValue)
            {
                lines.Add(lowDelta > 0
                    ? $"1% low FPS improved by {lowDelta:F0} FPS with optimization (better frame pacing)."
                    : lowDelta < 0
                        ? $"1% low FPS fell by {-lowDelta:F0} FPS with optimization."
                        : "1% low FPS unchanged between the two legs.");
            }
        }
        else
        {
            lines.Add("No FPS values were entered, so no FPS claim is made. " +
                $"Process CPU: default avg {d.AverageProcessCpuPercent:F1}% vs optimized avg {o.AverageProcessCpuPercent:F1}%. " +
                "CPU usage alone does not prove better frame pacing; repeat with FPS values from StarCraft II's own overlay (Ctrl+Alt+F) for a real verdict.");
        }

        string comparison = string.Join(Environment.NewLine, lines);
        DiagnosticsLogger.Log("A/B comparison:" + Environment.NewLine + comparison);
        return comparison;
    }
}
