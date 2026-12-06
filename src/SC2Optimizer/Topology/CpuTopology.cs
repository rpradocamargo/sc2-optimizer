namespace SC2Optimizer.Topology;

/// <summary>Detected processor topology. All counts are measured at runtime.</summary>
public sealed class CpuTopology
{
    public required string CpuModel { get; init; }
    public required int PhysicalCores { get; init; }
    public required int LogicalProcessors { get; init; }
    public required int PerformancePhysicalCores { get; init; }
    public required int EfficiencyPhysicalCores { get; init; }
    public required IReadOnlyList<uint> PerformanceLogicalIds { get; init; }
    public required IReadOnlyList<uint> EfficiencyLogicalIds { get; init; }

    /// <summary>Raw CPU Set Ids reported by GetSystemCpuSetInformation, in P-core order.</summary>
    public required IReadOnlyList<uint> PerformanceCpuSetIds { get; init; }
    public required IReadOnlyList<uint> EfficiencyCpuSetIds { get; init; }
    public required IReadOnlyList<uint> AllCpuSetIds { get; init; }

    public required bool SmtEnabled { get; init; }
    public required bool IsHybrid { get; init; }
    public required int ProcessorGroups { get; init; }
    public required string DetectionMethod { get; init; }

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
