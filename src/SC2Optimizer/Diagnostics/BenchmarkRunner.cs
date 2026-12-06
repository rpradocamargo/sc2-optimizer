using System.Diagnostics;
using System.IO;
using SC2Optimizer.Native;

namespace SC2Optimizer.Diagnostics;

/// <summary>One 500 ms sample of process and system CPU usage.</summary>
public sealed class BenchmarkSample
{
    public BenchmarkSample(DateTime timestamp, double processCpuPercent, double systemCpuPercent, long workingSetMb)
    {
        Timestamp = timestamp;
        ProcessCpuPercent = processCpuPercent;
        SystemCpuPercent = systemCpuPercent;
        WorkingSetMb = workingSetMb;
    }

    public DateTime Timestamp { get; set; }
    public double ProcessCpuPercent { get; set; }
    public double SystemCpuPercent { get; set; }
    public long WorkingSetMb { get; set; }
}

/// <summary>Summary of one benchmark leg (Default or Optimized).</summary>
public sealed class BenchmarkLegResult
{
    public BenchmarkLegResult(string legName, TimeSpan duration, int sampleCount, double averageProcessCpuPercent, double peakProcessCpuPercent, double averageSystemCpuPercent, double? manualAverageFps, double? manualOnePercentLowFps)
    {
        LegName = legName;
        Duration = duration;
        SampleCount = sampleCount;
        AverageProcessCpuPercent = averageProcessCpuPercent;
        PeakProcessCpuPercent = peakProcessCpuPercent;
        AverageSystemCpuPercent = averageSystemCpuPercent;
        ManualAverageFps = manualAverageFps;
        ManualOnePercentLowFps = manualOnePercentLowFps;
    }

    public string LegName { get; set; }
    public TimeSpan Duration { get; set; }
    public int SampleCount { get; set; }
    public double AverageProcessCpuPercent { get; set; }
    public double PeakProcessCpuPercent { get; set; }
    public double AverageSystemCpuPercent { get; set; }
    public double? ManualAverageFps { get; set; }
    public double? ManualOnePercentLowFps { get; set; }

    public string ToSummaryLine() =>
        $"{LegName}: {SampleCount} samples over {Duration.TotalSeconds:F0}s, " +
        $"process CPU avg {AverageProcessCpuPercent:F1}% peak {PeakProcessCpuPercent:F1}%, " +
        $"system CPU avg {AverageSystemCpuPercent:F1}%" +
        (ManualAverageFps.HasValue ? $", FPS avg {ManualAverageFps:F0} / 1% low {ManualOnePercentLowFps?.ToString("F0") ?? "n/a"}" : ", FPS not recorded");
}

/// <summary>
/// A/B benchmark runner. Samples real, measurable CPU data every 500 ms
/// and writes it to CSV. It does NOT invent FPS: StarCraft II exposes no
/// public API for frame times, so FPS is entered manually by the user from
/// StarCraft II's own in-game overlay (Ctrl+Alt+F) and stored alongside
/// the samples. This app has no in-game overlay of its own: no hooks, no
/// injection, no DLL, nothing drawn over the game.
/// A leg without manual FPS still yields a valid CPU comparison.
/// </summary>
public sealed class BenchmarkRunner : IDisposable
{
    private readonly List<BenchmarkSample> _samples = new();
    private System.Timers.Timer? _timer;
    private Process? _process;
    private TimeSpan _lastTotalProcessorTime;
    private DateTime _lastSampleTime;
    private ulong _lastIdle;
    private ulong _lastTotal;
    private DateTime _startedAt;
    private string _legName = string.Empty;
    private bool _running;

    public bool IsRunning => _running;
    public int SampleCount => _samples.Count;

    public event EventHandler<BenchmarkSample>? SampleTaken;
    public event EventHandler<BenchmarkLegResult>? LegFinished;

    public static string DiagnosticsDirectory =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "SC2Optimizer", "diagnostics");

    public void StartLeg(string legName, Process process)
    {
        if (_running)
            throw new InvalidOperationException("A benchmark leg is already running.");
        if (process.HasExited)
            throw new InvalidOperationException("StarCraft II is no longer running.");

        _legName = legName;
        _process = process;
        _samples.Clear();
        _startedAt = DateTime.Now;
        _lastTotalProcessorTime = process.TotalProcessorTime;
        _lastSampleTime = DateTime.Now;
        (_lastIdle, _lastTotal) = ReadSystemTimes();
        _running = true;

        _timer = new System.Timers.Timer(500) { AutoReset = true };
        _timer.Elapsed += (_, _) => TakeSample();
        _timer.Start();

        DiagnosticsLogger.Log($"Benchmark leg started: {legName} (PID {process.Id}).");
    }

    /// <summary>Stops the leg, writes CSV, returns the summary. Manual FPS may be null.</summary>
    public BenchmarkLegResult StopLeg(double? manualAverageFps, double? manualOnePercentLowFps)
    {
        if (!_running)
            throw new InvalidOperationException("No benchmark leg is running.");

        _timer?.Stop();
        _timer?.Dispose();
        _timer = null;
        _running = false;

        var result = Summarize(manualAverageFps, manualOnePercentLowFps);
        WriteCsv(result);
        DiagnosticsLogger.Log($"Benchmark leg finished: {result.ToSummaryLine()}");
        LegFinished?.Invoke(this, result);
        return result;
    }

    private void TakeSample()
    {
        try
        {
            if (_process is null || _process.HasExited)
            {
                StopLeg(null, null);
                return;
            }

            var now = DateTime.Now;
            var total = _process.TotalProcessorTime;
            double elapsedMs = (now - _lastSampleTime).TotalMilliseconds;
            double processCpu = elapsedMs > 0
                ? (total - _lastTotalProcessorTime).TotalMilliseconds / elapsedMs * 100.0 / Environment.ProcessorCount
                : 0;

            var (idle, sysTotal) = ReadSystemTimes();
            double systemCpu = 0;
            if (sysTotal > _lastTotal)
            {
                double idleDelta = idle - _lastIdle;
                double totalDelta = sysTotal - _lastTotal;
                systemCpu = totalDelta > 0 ? (1.0 - idleDelta / totalDelta) * 100.0 : 0;
            }

            _lastTotalProcessorTime = total;
            _lastSampleTime = now;
            _lastIdle = idle;
            _lastTotal = sysTotal;

            _process.Refresh();
            var sample = new BenchmarkSample(now, processCpu, systemCpu, _process.WorkingSet64 / 1024 / 1024);
            lock (_samples)
            {
                _samples.Add(sample);
            }
            SampleTaken?.Invoke(this, sample);
        }
        catch (Exception ex)
        {
            DiagnosticsLogger.Log($"Benchmark sample failed: {ex.Message}");
        }
    }

    private BenchmarkLegResult Summarize(double? avgFps, double? lowFps)
    {
        List<BenchmarkSample> copy;
        lock (_samples)
        {
            copy = _samples.ToList();
        }
        return new BenchmarkLegResult(
            _legName,
            DateTime.Now - _startedAt,
            copy.Count,
            copy.Count == 0 ? 0 : copy.Average(s => s.ProcessCpuPercent),
            copy.Count == 0 ? 0 : copy.Max(s => s.ProcessCpuPercent),
            copy.Count == 0 ? 0 : copy.Average(s => s.SystemCpuPercent),
            avgFps,
            lowFps);
    }

    private void WriteCsv(BenchmarkLegResult result)
    {
        try
        {
            Directory.CreateDirectory(DiagnosticsDirectory);
            string fileName = $"{DateTime.Now:yyyy-MM-dd_HHmmss}_{Sanitize(_legName)}.csv";
            string path = Path.Combine(DiagnosticsDirectory, fileName);
            using var writer = new StreamWriter(path);
            writer.WriteLine("# " + result.ToSummaryLine());
            writer.WriteLine("timestamp,process_cpu_percent,system_cpu_percent,working_set_mb");
            lock (_samples)
            {
                foreach (var s in _samples)
                    writer.WriteLine($"{s.Timestamp:HH:mm:ss.fff},{s.ProcessCpuPercent:F2},{s.SystemCpuPercent:F2},{s.WorkingSetMb}");
            }
            DiagnosticsLogger.Log($"Benchmark CSV written: {path}");
        }
        catch (Exception ex)
        {
            DiagnosticsLogger.Log($"Could not write benchmark CSV: {ex.Message}");
        }
    }

    private static (ulong Idle, ulong Total) ReadSystemTimes()
    {
        if (!NativeMethods.GetSystemTimes(out var idle, out var kernel, out var user))
            return (0, 0);
        ulong idleTicks = idle.ToUInt64();
        ulong total = kernel.ToUInt64() + user.ToUInt64();
        return (idleTicks, total);
    }

    private static string Sanitize(string name) =>
        string.Concat(name.Where(c => char.IsLetterOrDigit(c) || c is '-' or '_'));

    public void Dispose()
    {
        _timer?.Dispose();
    }
}
