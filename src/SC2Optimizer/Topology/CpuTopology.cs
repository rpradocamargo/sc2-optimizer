namespace SC2Optimizer.Topology;

/// <summary>Detected processor topology. All counts are measured at runtime.</summary>
public sealed class CpuTopology
{
    public string CpuModel { get; set; } = string.Empty;
    public int PhysicalCores { get; set; }
    public int LogicalProcessors { get; set; }
    public int PerformancePhysicalCores { get; set; }
    public int EfficiencyPhysicalCores { get; set; }
    public IReadOnlyList<uint> PerformanceLogicalIds { get; set; } = Array.Empty<uint>();
    public IReadOnlyList<uint> EfficiencyLogicalIds { get; set; } = Array.Empty<uint>();

    /// <summary>Raw CPU Set Ids reported by GetSystemCpuSetInformation, in P-core order.</summary>
    public IReadOnlyList<uint> PerformanceCpuSetIds { get; set; } = Array.Empty<uint>();
    public IReadOnlyList<uint> EfficiencyCpuSetIds { get; set; } = Array.Empty<uint>();
    public IReadOnlyList<uint> AllCpuSetIds { get; set; } = Array.Empty<uint>();

    public bool SmtEnabled { get; set; }
    public bool IsHybrid { get; set; }
    public int ProcessorGroups { get; set; }
    public string DetectionMethod { get; set; } = string.Empty;

    /// <summary>Example: "6P + 4E / 16 Threads". Computed dynamically.</summary>
    public string Summary =>
        IsHybrid
            ? $"{PerformancePhysicalCores}P + {EfficiencyPhysicalCores}E / {LogicalProcessors} Threads"
            : $"{PhysicalCores} Cores / {LogicalProcessors} Threads";

    public string DetailLine =>
        $"{CpuModel} | {Summary} | SMT {(SmtEnabled ? "on" : "off")} | {ProcessorGroups} group(s) | via {DetectionMethod}";

    public static CpuTopology Fallback(string cpuModel) => new()
    {
        CpuModel = cpuModel,
        PhysicalCores = Environment.ProcessorCount,
        LogicalProcessors = Environment.ProcessorCount,
        PerformancePhysicalCores = Environment.ProcessorCount,
        EfficiencyPhysicalCores = 0,
        PerformanceLogicalIds = Enumerable.Range(0, Environment.ProcessorCount).Select(i => (uint)i).ToList(),
        EfficiencyLogicalIds = Array.Empty<uint>(),
        PerformanceCpuSetIds = Enumerable.Range(0, Environment.ProcessorCount).Select(i => (uint)i).ToList(),
        EfficiencyCpuSetIds = Array.Empty<uint>(),
        AllCpuSetIds = Enumerable.Range(0, Environment.ProcessorCount).Select(i => (uint)i).ToList(),
        SmtEnabled = false,
        IsHybrid = false,
        ProcessorGroups = 1,
        DetectionMethod = "Environment.ProcessorCount fallback",
    };
}
