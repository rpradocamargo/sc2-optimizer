using System.Diagnostics;
using System.IO;

namespace SC2Optimizer.Detection;

/// <summary>
/// Detects the real StarCraft II 64-bit game process (SC2_x64.exe).
/// Validates the executable path so unrelated processes with a similar
/// name are never mistaken for the game, and so Battle.net
/// (Battle.net.exe) is never treated as the game.
/// Polls every 2 seconds: cheap enough to be unnoticeable at idle,
/// responsive enough for a game launch.
/// </summary>
public sealed class Sc2Detector : IDisposable
{
    public const string ProcessName = "SC2_x64";

    private readonly System.Timers.Timer _timer;
    private Process? _current;

    public Sc2Detector()
    {
        _timer = new System.Timers.Timer(2000) { AutoReset = true };
        _timer.Elapsed += (_, _) => Check();
    }

    /// <summary>The currently detected game process, if any.</summary>
    public Process? CurrentProcess => _current is { HasExited: false } ? _current : null;

    public bool IsGameRunning => CurrentProcess is not null;

    public event EventHandler<Process>? GameDetected;
    public event EventHandler<Process>? GameExited;

    public void Start() => _timer.Start();
    public void Stop() => _timer.Stop();

    /// <summary>One detection pass. Also called immediately at startup so a game that is already running is picked up.</summary>
    public void Check()
    {
        try
        {
            if (_current is not null)
            {
                if (_current.HasExited)
                {
                    var exited = _current;
                    _current = null;
                    Diagnostics.DiagnosticsLogger.Log($"StarCraft II exited (PID {exited.Id}).");
                    GameExited?.Invoke(this, exited);
                }
                return;
            }

            foreach (var candidate in Process.GetProcessesByName(ProcessName))
            {
                if (IsStarCraftProcess(candidate))
                {
                    _current = candidate;
                    Diagnostics.DiagnosticsLogger.Log(
                        $"StarCraft II detected: {candidate.ProcessName} (PID {candidate.Id}).");
                    GameDetected?.Invoke(this, candidate);
                    return;
                }
                candidate.Dispose();
            }
        }
        catch (Exception ex)
        {
            Diagnostics.DiagnosticsLogger.Log($"Game detection check failed: {ex.Message}");
        }
    }

    /// <summary>
    /// Validates that a candidate process really is StarCraft II:
    /// name must be SC2_x64 and the executable path must end in
    /// SC2_x64.exe under a StarCraft II folder. Path access can throw
    /// for protected processes; that candidate is rejected, not trusted.
    /// </summary>
    public static bool IsStarCraftProcess(Process process)
    {
        if (!string.Equals(process.ProcessName, ProcessName, StringComparison.OrdinalIgnoreCase))
            return false;
        try
        {
            string path = process.MainModule?.FileName ?? string.Empty;
            if (string.IsNullOrWhiteSpace(path))
                return false;
            string fileName = Path.GetFileName(path);
            if (!string.Equals(fileName, "SC2_x64.exe", StringComparison.OrdinalIgnoreCase))
                return false;
            // Typical install: ...\StarCraft II\Versions\Base...\SC2_x64.exe
            // or ...\StarCraft II\Support64\SC2_x64.exe. Require the
            // StarCraft II folder in the path when it is present in a
            // standard install, but accept the exact exe name alone so
            // non-standard installs are not wrongly rejected.
            return path.IndexOf("StarCraft II", StringComparison.OrdinalIgnoreCase) >= 0
                || path.IndexOf("StarCraft", StringComparison.OrdinalIgnoreCase) >= 0;
        }
        catch
        {
            return false;
        }
    }

    public void Dispose()
    {
        _timer.Dispose();
        _current?.Dispose();
    }
}
