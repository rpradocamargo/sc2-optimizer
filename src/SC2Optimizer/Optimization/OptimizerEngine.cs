using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using SC2Optimizer.Diagnostics;
using SC2Optimizer.Native;
using SC2Optimizer.Settings;
using SC2Optimizer.Topology;

namespace SC2Optimizer.Optimization;

public enum SchedulingMode
{
    Automatic,
    PerformanceCores,
    WindowsDefault,
}

public enum PriorityMode
{
    WindowsDefault,
    AboveNormal,
    High,
}

/// <summary>What was actually applied, for honest UI reporting.</summary>
public sealed class OptimizationResult
{
    public OptimizationResult(bool success, string profileDescription, string cpuSetsDescription, ProcessPriorityClass appliedPriority, string? errorMessage)
    {
        Success = success;
        ProfileDescription = profileDescription;
        CpuSetsDescription = cpuSetsDescription;
        AppliedPriority = appliedPriority;
        ErrorMessage = errorMessage;
    }

    public bool Success { get; set; }
    public string ProfileDescription { get; set; }
    public string CpuSetsDescription { get; set; }
    public ProcessPriorityClass AppliedPriority { get; set; }
    public string? ErrorMessage { get; set; }
}

/// <summary>
/// Applies reversible CPU scheduling changes to the StarCraft II process
/// only. Never touches system-wide settings, services, the registry,
/// power plans, or security features. Never uses REALTIME priority.
/// Every change is recorded so Restore() can undo it exactly.
/// </summary>
public sealed class OptimizerEngine
{
    private readonly CpuTopology _topology;
    private Process? _process;
    private ProcessPriorityClass? _originalPriority;
    private UIntPtr _originalAffinity;
    private bool _originalAffinityKnown;
    private bool _applied;

    public OptimizerEngine(CpuTopology topology)
    {
        _topology = topology;
    }

    public bool IsApplied => _applied;
    public Process? TargetProcess => _process;

    /// <summary>Apply the selected settings once. Idempotent: a second call without a Restore is a no-op.</summary>
    public OptimizationResult Apply(Process process, AppSettings settings)
    {
        if (_applied && ReferenceEquals(_process, process))
        {
            DiagnosticsLogger.Log("Optimization already applied to this process; skipping duplicate apply.");
            return new OptimizationResult(true, CurrentProfile(settings), "already applied", process.PriorityClass, null);
        }

        _process = process;
        try
        {
            SaveOriginals(process);
        }
        catch (Exception ex)
        {
            string msg = $"Could not read original process settings: {ex.Message}";
            DiagnosticsLogger.Log(msg);
            return new OptimizationResult(false, CurrentProfile(settings), "none", process.PriorityClass, msg);
        }

        string cpuSetsDescription = "Windows default scheduling";
        try
        {
            var mode = EffectiveMode(settings);
            switch (mode)
            {
                case SchedulingMode.PerformanceCores:
                    cpuSetsDescription = ApplyPerformanceCores(process);
                    break;
                case SchedulingMode.WindowsDefault:
                    cpuSetsDescription = "Windows default scheduling (no CPU set change)";
                    break;
                case SchedulingMode.Automatic:
                default:
                    cpuSetsDescription = ApplyAutomatic(process);
                    break;
            }
        }
        catch (Exception ex)
        {
            string msg = $"CPU scheduling change failed: {ex.Message}";
            DiagnosticsLogger.Log(msg);
            TryRestorePriorityOnly(process);
            return new OptimizationResult(false, CurrentProfile(settings), cpuSetsDescription, process.PriorityClass, msg);
        }

        ProcessPriorityClass appliedPriority;
        try
        {
            appliedPriority = ApplyPriority(process, settings.Priority);
        }
        catch (Exception ex)
        {
            string msg = $"Priority change failed: {ex.Message}";
            DiagnosticsLogger.Log(msg);
            return new OptimizationResult(false, CurrentProfile(settings), cpuSetsDescription, process.PriorityClass, msg);
        }

        // Thread-level: give the single busiest thread (by total processor
        // time at apply time, usually the simulation thread) a preference
        // for P-cores. Other threads keep the process-wide CPU sets.
        // Nothing is pinned to one core.
        try
        {
            PreferBusiestThreadOnPerformanceCores(process);
        }
        catch (Exception ex)
        {
            DiagnosticsLogger.Log($"Thread-level preference skipped: {ex.Message}");
        }

        _applied = true;
        string profile = CurrentProfile(settings);
        DiagnosticsLogger.Log(
            $"Optimization applied to SC2_x64.exe (PID {process.Id}): {profile}; {cpuSetsDescription}; priority {appliedPriority}.");
        return new OptimizationResult(true, profile, cpuSetsDescription, appliedPriority, null);
    }

    /// <summary>Restore the exact original priority and clear any CPU set / affinity changes.</summary>
    public void Restore()
    {
        if (_process is null)
            return;

        var process = _process;
        try
        {
            if (process.HasExited)
            {
                DiagnosticsLogger.Log($"SC2 process (PID {process.Id}) already exited; nothing to restore.");
            }
            else
            {
                // Clear default CPU sets (null, 0 = no restriction).
                try
                {
                    if (!NativeMethods.SetProcessDefaultCpuSets(process.Handle, null, 0))
                        DiagnosticsLogger.Log($"Clearing default CPU sets failed: Win32 {Marshal.GetLastWin32Error()}");
                }
                catch (Exception ex)
                {
                    DiagnosticsLogger.Log($"Clearing default CPU sets failed: {ex.Message}");
                }

                if (_originalAffinityKnown)
                {
                    try
                    {
                        if (!NativeMethods.SetProcessAffinityMask(process.Handle, _originalAffinity))
                            DiagnosticsLogger.Log($"Restoring affinity mask failed: Win32 {Marshal.GetLastWin32Error()}");
                    }
                    catch (Exception ex)
                    {
                        DiagnosticsLogger.Log($"Restoring affinity mask failed: {ex.Message}");
                    }
                }

                if (_originalPriority.HasValue)
                {
                    try
                    {
                        process.PriorityClass = _originalPriority.Value;
                    }
                    catch (Exception ex)
                    {
                        DiagnosticsLogger.Log($"Restoring priority failed: {ex.Message}");
                    }
                }

                DiagnosticsLogger.Log($"Original settings restored for SC2 (PID {process.Id}).");
            }
        }
        finally
        {
            _applied = false;
            _process = null;
            _originalPriority = null;
            _originalAffinityKnown = false;
        }
    }

    // ------------------------------------------------------------------
    // Scheduling strategies
    // ------------------------------------------------------------------

    private SchedulingMode EffectiveMode(AppSettings settings)
    {
        if (settings.Scheduling == SchedulingMode.WindowsDefault)
            return SchedulingMode.WindowsDefault;
        if (settings.Scheduling == SchedulingMode.PerformanceCores)
            return SchedulingMode.PerformanceCores;
        // Automatic: P-core prioritization only when the CPU is hybrid
        // with enough P-cores to run the game comfortably. Otherwise
        // Windows 11 already schedules well; leave it alone and say so.
        if (_topology.IsHybrid && _topology.PerformanceCpuSetIds.Count >= 4)
            return SchedulingMode.PerformanceCores;
        return SchedulingMode.WindowsDefault;
    }

    private string CurrentProfile(AppSettings settings) =>
        EffectiveMode(settings) switch
        {
            SchedulingMode.PerformanceCores => "Performance-core scheduling",
            SchedulingMode.WindowsDefault => "Windows default scheduling",
            _ => "Automatic",
        };

    private string ApplyAutomatic(Process process)
    {
        if (_topology.IsHybrid && _topology.PerformanceCpuSetIds.Count >= 4)
            return ApplyPerformanceCores(process);
        return "Windows default scheduling (Automatic: no benefit expected on this CPU, left unchanged)";
    }

    /// <summary>
    /// Restrict the process default CPU sets to P-cores. This is a
    /// preference, not a hard pin: Windows may still schedule elsewhere
    /// under pressure, and worker threads keep all P-core SMT siblings.
    /// Falls back to an affinity mask over P-core logical processors
    /// when SetProcessDefaultCpuSets is unavailable.
    /// </summary>
    private string ApplyPerformanceCores(Process process)
    {
        uint[] pCoreSets = _topology.PerformanceCpuSetIds.ToArray();
        if (pCoreSets.Length == 0)
            return "Windows default scheduling (no P-core CPU sets detected)";

        if (NativeMethods.SetProcessDefaultCpuSets(process.Handle, pCoreSets, (uint)pCoreSets.Length))
        {
            return $"Default CPU sets: P-cores only ({pCoreSets.Length} logical processors: {string.Join(", ", pCoreSets)})";
        }

        int win32Error = Marshal.GetLastWin32Error();
        DiagnosticsLogger.Log(
            $"SetProcessDefaultCpuSets failed (Win32 {win32Error}); falling back to affinity mask.");

        UIntPtr mask = BuildAffinityMask(_topology.PerformanceLogicalIds);
        if (mask == UIntPtr.Zero)
            throw new Win32Exception(win32Error, "SetProcessDefaultCpuSets failed and no P-core affinity mask could be built.");

        if (!NativeMethods.SetProcessAffinityMask(process.Handle, mask))
            throw new Win32Exception(Marshal.GetLastWin32Error(), "SetProcessAffinityMask failed.");

        return $"Affinity mask: P-core logical processors ({string.Join(", ", _topology.PerformanceLogicalIds)})";
    }

    private static UIntPtr BuildAffinityMask(IReadOnlyList<uint> logicalIds)
    {
        ulong mask = 0;
        foreach (uint id in logicalIds)
        {
            if (id < 64)
                mask |= 1UL << (int)id;
        }
        return new UIntPtr(mask);
    }

    // ------------------------------------------------------------------
    // Priority
    // ------------------------------------------------------------------

    private static ProcessPriorityClass ApplyPriority(Process process, PriorityMode mode)
    {
        ProcessPriorityClass target = mode switch
        {
            PriorityMode.AboveNormal => ProcessPriorityClass.AboveNormal,
            PriorityMode.High => ProcessPriorityClass.High,
            _ => ProcessPriorityClass.Normal,
        };

        // REALTIME is never used. High is opt-in only (advanced setting).
        if (mode == PriorityMode.WindowsDefault)
        {
            DiagnosticsLogger.Log("Priority left at Windows default (Normal).");
            return process.PriorityClass;
        }

        try
        {
            process.PriorityClass = target;
        }
        catch (Win32Exception ex) when (ex.NativeErrorCode == 5)
        {
            // Access denied: the game may run elevated. Report, do not crash.
            DiagnosticsLogger.Log(
                "Priority change denied (access denied). Run SC2 Optimizer as administrator to change priority.");
            throw new UnauthorizedAccessException(
                "Access denied changing process priority. Run SC2 Optimizer as administrator.", ex);
        }
        return target;
    }

    // ------------------------------------------------------------------
    // Thread-level preference
    // ------------------------------------------------------------------

    private void PreferBusiestThreadOnPerformanceCores(Process process)
    {
        if (!_topology.IsHybrid || _topology.PerformanceCpuSetIds.Count == 0)
            return;

        process.Refresh();
        ProcessThread? busiest = null;
        TimeSpan busiestTime = TimeSpan.Zero;
        foreach (ProcessThread thread in process.Threads)
        {
            try
            {
                if (thread.TotalProcessorTime > busiestTime)
                {
                    busiestTime = thread.TotalProcessorTime;
                    busiest = thread;
                }
            }
            catch
            {
                // Thread may have exited; skip it.
            }
        }

        if (busiest is null)
            return;

        IntPtr threadHandle = NativeMethods.OpenThread(
            NativeMethods.THREAD_SET_INFORMATION | NativeMethods.THREAD_QUERY_LIMITED_INFORMATION,
            false, (uint)busiest.Id);
        if (threadHandle == IntPtr.Zero)
        {
            DiagnosticsLogger.Log($"Could not open busiest thread {busiest.Id} (Win32 {Marshal.GetLastWin32Error()}).");
            return;
        }

        try
        {
            uint[] pCoreSets = _topology.PerformanceCpuSetIds.ToArray();
            if (NativeMethods.SetThreadSelectedCpuSets(threadHandle, pCoreSets, (uint)pCoreSets.Length))
            {
                DiagnosticsLogger.Log(
                    $"Busiest thread {busiest.Id} ({busiestTime.TotalSeconds:F1}s CPU) given P-core CPU set preference.");
            }
            else
            {
                DiagnosticsLogger.Log(
                    $"SetThreadSelectedCpuSets failed for thread {busiest.Id} (Win32 {Marshal.GetLastWin32Error()}).");
            }
        }
        finally
        {
            NativeMethods.CloseHandle(threadHandle);
        }
    }

    // ------------------------------------------------------------------
    // Originals
    // ------------------------------------------------------------------

    private void SaveOriginals(Process process)
    {
        _originalPriority = process.PriorityClass;
        if (NativeMethods.GetProcessAffinityMask(process.Handle, out var processMask, out _))
        {
            _originalAffinity = processMask;
            _originalAffinityKnown = true;
        }
        DiagnosticsLogger.Log(
            $"Saved original settings for PID {process.Id}: priority {_originalPriority}, affinity 0x{_originalAffinity.ToUInt64():X}.");
    }

    private void TryRestorePriorityOnly(Process process)
    {
        if (_originalPriority.HasValue)
        {
            try { process.PriorityClass = _originalPriority.Value; } catch { /* best effort */ }
        }
    }
}
