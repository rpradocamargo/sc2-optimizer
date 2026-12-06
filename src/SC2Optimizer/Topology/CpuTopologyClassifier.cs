// Pure, platform-independent CPU topology classification.
// No Windows APIs are used here, so this file is shared with the
// Linux-runnable TopologyTests console project via a linked compile item.
// Classification rule (per GetSystemCpuSetInformation semantics):
//   Higher EfficiencyClass = faster core. On Intel 12th/13th gen,
//   EfficiencyClass 1 = P-core, 0 = E-core. Nothing here assumes a
//   fixed CPU model or fixed logical processor numbers: P-cores are
//   the cores carrying the maximum EfficiencyClass present, E-cores
//   the cores carrying the minimum, and only when more than one
//   distinct class exists is the CPU treated as hybrid.

namespace SC2Optimizer.Topology;

/// <summary>One logical processor as reported by the OS.</summary>
public sealed class LogicalProcessorInfo
{
    public LogicalProcessorInfo(byte logicalProcessorIndex, byte coreIndex, byte efficiencyClass, ushort group = 0)
    {
        LogicalProcessorIndex = logicalProcessorIndex;
        CoreIndex = coreIndex;
        EfficiencyClass = efficiencyClass;
        Group = group;
    }

    public byte LogicalProcessorIndex { get; set; }
    public byte CoreIndex { get; set; }
    public byte EfficiencyClass { get; set; }
    public ushort Group { get; set; }
}

/// <summary>Result of classifying a raw list of logical processors.</summary>
public sealed class CpuClassification
{
    public int PhysicalCores { get; set; }
    public int LogicalProcessors { get; set; }
    public int PerformancePhysicalCores { get; set; }
    public int EfficiencyPhysicalCores { get; set; }
    public IReadOnlyList<uint> PerformanceLogicalIds { get; set; } = Array.Empty<uint>();
    public IReadOnlyList<uint> EfficiencyLogicalIds { get; set; } = Array.Empty<uint>();
    public bool SmtEnabled { get; set; }
    public bool IsHybrid { get; set; }
    public int ProcessorGroups { get; set; }

    /// <summary>Example: "6P + 4E / 16 Threads". Computed, never hardcoded.</summary>
    public string Summary =>
        IsHybrid
            ? $"{PerformancePhysicalCores}P + {EfficiencyPhysicalCores}E / {LogicalProcessors} Threads"
            : $"{PhysicalCores} Cores / {LogicalProcessors} Threads";
}

public static class CpuTopologyClassifier
{
    /// <summary>
    /// Classify raw logical-processor records. Empty input returns a
    /// zeroed, non-hybrid classification (caller falls back to
    /// Environment.ProcessorCount instead of guessing).
    /// </summary>
    public static CpuClassification Classify(IReadOnlyList<LogicalProcessorInfo> logicalProcessors)
    {
        if (logicalProcessors.Count == 0)
        {
            return new CpuClassification
            {
                PhysicalCores = 0,
                LogicalProcessors = 0,
                PerformancePhysicalCores = 0,
                EfficiencyPhysicalCores = 0,
                PerformanceLogicalIds = Array.Empty<uint>(),
                EfficiencyLogicalIds = Array.Empty<uint>(),
                SmtEnabled = false,
                IsHybrid = false,
                ProcessorGroups = 0,
            };
        }

        var classes = logicalProcessors.Select(p => p.EfficiencyClass).Distinct().ToList();
        bool isHybrid = classes.Count > 1;
        byte maxClass = classes.Max();
        byte minClass = classes.Min();

        // A physical core is one distinct CoreIndex within a group.
        var physicalCoreIds = logicalProcessors
            .Select(p => (p.Group, p.CoreIndex))
            .Distinct()
            .ToList();

        var perfCoreIds = logicalProcessors
            .Where(p => p.EfficiencyClass == maxClass)
            .Select(p => (p.Group, p.CoreIndex))
            .Distinct()
            .ToList();

        var effCoreIds = isHybrid
            ? logicalProcessors
                .Where(p => p.EfficiencyClass == minClass)
                .Select(p => (p.Group, p.CoreIndex))
                .Distinct()
                .ToList()
            : new List<(ushort, byte)>();

        // Logical processor ids used by SetProcessDefaultCpuSets are the
        // CpuSet Id values, which equal the logical processor index within
        // the group on current Windows builds. The detector maps Id
        // directly from SYSTEM_CPU_SET_INFORMATION instead of assuming it.
        // The classifier keeps the OS-reported index as the id.
        var perfLogical = logicalProcessors
            .Where(p => p.EfficiencyClass == maxClass)
            .Select(p => (uint)p.LogicalProcessorIndex)
            .OrderBy(i => i)
            .ToList();

        var effLogical = isHybrid
            ? logicalProcessors
                .Where(p => p.EfficiencyClass == minClass)
                .Select(p => (uint)p.LogicalProcessorIndex)
                .OrderBy(i => i)
                .ToList()
            : new List<uint>();

        return new CpuClassification
        {
            PhysicalCores = physicalCoreIds.Count,
            LogicalProcessors = logicalProcessors.Count,
            PerformancePhysicalCores = perfCoreIds.Count,
            EfficiencyPhysicalCores = effCoreIds.Count,
            PerformanceLogicalIds = perfLogical,
            EfficiencyLogicalIds = effLogical,
            SmtEnabled = logicalProcessors.Count > physicalCoreIds.Count,
            IsHybrid = isHybrid,
            ProcessorGroups = logicalProcessors.Select(p => p.Group).Distinct().Count(),
        };
    }
}
