using System.Runtime.InteropServices;
using Microsoft.Win32;
using SC2Optimizer.Diagnostics;
using SC2Optimizer.Native;

namespace SC2Optimizer.Topology;

/// <summary>
/// Detects the real processor topology using Windows native APIs.
/// Order: GetSystemCpuSetInformation (EfficiencyClass per logical
/// processor) → GetLogicalProcessorInformationEx (RelationProcessorCore)
/// → Environment.ProcessorCount. No CPU model or core count is ever
/// hardcoded; P-cores are whatever carries the highest EfficiencyClass
/// present on this machine.
/// </summary>
public static class CpuTopologyDetector
{
    public static CpuTopology Detect()
    {
        string model = ReadCpuModel();

        try
        {
            var cpuSets = ReadCpuSets();
            if (cpuSets.Count > 0)
            {
                var infos = cpuSets.Select(c => c.Info).ToList();
                var classification = CpuTopologyClassifier.Classify(infos);
                // P/E CpuSet ids are taken directly from the raw records so
                // the ids are the OS-reported CpuSet Ids, not indexes.
                byte maxClass = cpuSets.Max(p => p.Info.EfficiencyClass);
                byte minClass = cpuSets.Min(p => p.Info.EfficiencyClass);
                var perfSetIds = cpuSets.Where(p => p.Info.EfficiencyClass == maxClass)
                    .Select(p => p.CpuSetId).OrderBy(i => i).ToList();
                var effSetIds = classification.IsHybrid
                    ? cpuSets.Where(p => p.Info.EfficiencyClass == minClass)
                        .Select(p => p.CpuSetId).OrderBy(i => i).ToList()
                    : new List<uint>();
                var allSetIds = cpuSets.Select(p => p.CpuSetId).OrderBy(i => i).ToList();

                DiagnosticsLogger.Log(
                    $"Topology via GetSystemCpuSetInformation: {classification.Summary}, " +
                    $"EfficiencyClasses present: {string.Join(",", cpuSets.Select(p => p.Info.EfficiencyClass).Distinct().OrderBy(c => c))}");

                return new CpuTopology
                {
                    CpuModel = model,
                    PhysicalCores = classification.PhysicalCores,
                    LogicalProcessors = classification.LogicalProcessors,
                    PerformancePhysicalCores = classification.PerformancePhysicalCores,
                    EfficiencyPhysicalCores = classification.EfficiencyPhysicalCores,
                    PerformanceLogicalIds = classification.PerformanceLogicalIds,
                    EfficiencyLogicalIds = classification.EfficiencyLogicalIds,
                    PerformanceCpuSetIds = perfSetIds,
                    EfficiencyCpuSetIds = effSetIds,
                    AllCpuSetIds = allSetIds,
                    SmtEnabled = classification.SmtEnabled,
                    IsHybrid = classification.IsHybrid,
                    ProcessorGroups = classification.ProcessorGroups,
                    DetectionMethod = "GetSystemCpuSetInformation",
                };
            }
        }
        catch (Exception ex)
        {
            DiagnosticsLogger.Log($"GetSystemCpuSetInformation failed ({ex.Message}); trying GetLogicalProcessorInformationEx.");
        }

        try
        {
            var cores = ReadProcessorCores();
            if (cores.Count > 0)
            {
                var classification = CpuTopologyClassifier.Classify(cores);
                byte maxClass = cores.Max(p => p.EfficiencyClass);
                byte minClass = cores.Min(p => p.EfficiencyClass);
                DiagnosticsLogger.Log(
                    $"Topology via GetLogicalProcessorInformationEx: {classification.Summary}");
                return new CpuTopology
                {
                    CpuModel = model,
                    PhysicalCores = classification.PhysicalCores,
                    LogicalProcessors = classification.LogicalProcessors,
                    PerformancePhysicalCores = classification.PerformancePhysicalCores,
                    EfficiencyPhysicalCores = classification.EfficiencyPhysicalCores,
                    PerformanceLogicalIds = classification.PerformanceLogicalIds,
                    EfficiencyLogicalIds = classification.EfficiencyLogicalIds,
                    // Fallback path has no CpuSet Ids; logical indexes are
                    // the best available ids (correct on single-group PCs).
                    PerformanceCpuSetIds = classification.PerformanceLogicalIds,
                    EfficiencyCpuSetIds = classification.EfficiencyLogicalIds,
                    AllCpuSetIds = cores.Select(p => (uint)p.LogicalProcessorIndex).OrderBy(i => i).ToList(),
                    SmtEnabled = classification.SmtEnabled,
                    IsHybrid = classification.IsHybrid,
                    ProcessorGroups = classification.ProcessorGroups,
                    DetectionMethod = "GetLogicalProcessorInformationEx",
                };
            }
        }
        catch (Exception ex)
        {
            DiagnosticsLogger.Log($"GetLogicalProcessorInformationEx failed ({ex.Message}); using fallback.");
        }

        DiagnosticsLogger.Log("Topology fallback: Environment.ProcessorCount only.");
        return CpuTopology.Fallback(model);
    }

    // ------------------------------------------------------------------
    // GetSystemCpuSetInformation
    // ------------------------------------------------------------------

    private sealed class CpuSetEntry
    {
        public CpuSetEntry(uint cpuSetId, LogicalProcessorInfo info)
        {
            CpuSetId = cpuSetId;
            Info = info;
        }

        public uint CpuSetId { get; set; }
        public LogicalProcessorInfo Info { get; set; }
    }

    private static List<CpuSetEntry> ReadCpuSets()
    {
        uint returnedLength = 0;
        // First call with a null buffer to learn the required size.
        NativeMethods.GetSystemCpuSetInformation(IntPtr.Zero, 0, out returnedLength, IntPtr.Zero, 0);
        if (returnedLength == 0)
            return new List<CpuSetEntry>();

        IntPtr buffer = Marshal.AllocHGlobal((int)returnedLength);
        try
        {
            if (!NativeMethods.GetSystemCpuSetInformation(buffer, returnedLength, out _, IntPtr.Zero, 0))
                throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());

            var entries = new List<CpuSetEntry>();
            long offset = 0;
            while (offset < returnedLength)
            {
                var header = Marshal.PtrToStructure<NativeMethods.SYSTEM_CPU_SET_INFORMATION_HEADER>(buffer + (int)offset);
                if (header.Size == 0)
                    break;
                if (header.Type == NativeMethods.CPU_SET_INFORMATION_TYPE.CpuSetInformation)
                {
                    var record = Marshal.PtrToStructure<NativeMethods.CPU_SET_RECORD>(buffer + (int)offset + 8);
                    entries.Add(new CpuSetEntry(record.Id, new LogicalProcessorInfo(
                        record.LogicalProcessorIndex,
                        record.CoreIndex,
                        record.EfficiencyClass,
                        record.Group)));
                }
                offset += header.Size;
            }
            return entries;
        }
        finally
        {
            Marshal.FreeHGlobal(buffer);
        }
    }

    // ------------------------------------------------------------------
    // GetLogicalProcessorInformationEx (RelationProcessorCore)
    // ------------------------------------------------------------------

    private static List<LogicalProcessorInfo> ReadProcessorCores()
    {
        uint returnedLength = 0;
        NativeMethods.GetLogicalProcessorInformationEx(
            NativeMethods.LOGICAL_PROCESSOR_RELATIONSHIP.RelationProcessorCore,
            IntPtr.Zero, ref returnedLength);
        if (returnedLength == 0)
            return new List<LogicalProcessorInfo>();

        IntPtr buffer = Marshal.AllocHGlobal((int)returnedLength);
        try
        {
            if (!NativeMethods.GetLogicalProcessorInformationEx(
                    NativeMethods.LOGICAL_PROCESSOR_RELATIONSHIP.RelationProcessorCore,
                    buffer, ref returnedLength))
                throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());

            var result = new List<LogicalProcessorInfo>();
            long offset = 0;
            while (offset < returnedLength)
            {
                // PROCESSOR_RELATIONSHIP: DWORD Length (0), DWORD Relationship (4),
                // BYTE Flags (8), BYTE EfficiencyClass (9), BYTE Reserved[20] (10..29),
                // WORD GroupCount (30), GROUP_AFFINITY GroupMask[] (32).
                uint length = (uint)Marshal.ReadInt32(buffer + (int)offset);
                if (length == 0)
                    break;
                byte efficiencyClass = Marshal.ReadByte(buffer + (int)offset + 9);
                ushort groupCount = (ushort)Marshal.ReadInt16(buffer + (int)offset + 30);

                // Each RelationProcessorCore entry describes one physical core.
                // CoreIndex is assigned sequentially per group in enumeration order.
                for (int g = 0; g < groupCount; g++)
                {
                    IntPtr affinityPtr = buffer + (int)offset + 32 + g * 16;
                    ulong mask = (ulong)Marshal.ReadIntPtr(affinityPtr).ToInt64();
                    ushort group = (ushort)Marshal.ReadInt16(affinityPtr + 8);
                    byte coreIndex = (byte)result.Count(p => p.Group == group);
                    for (int bit = 0; bit < 64; bit++)
                    {
                        if ((mask & (1UL << bit)) != 0)
                        {
                            result.Add(new LogicalProcessorInfo((byte)bit, coreIndex, efficiencyClass, group));
                        }
                    }
                }
                offset += length;
            }
            return result;
        }
        finally
        {
            Marshal.FreeHGlobal(buffer);
        }
    }

    // ------------------------------------------------------------------
    // CPU model string
    // ------------------------------------------------------------------

    private static string ReadCpuModel()
    {
        try
        {
            using var key = Registry.LocalMachine.OpenSubKey(
                @"HARDWARE\DESCRIPTION\System\CentralProcessor\0");
            var name = key?.GetValue("ProcessorNameString") as string;
            if (name != null && !string.IsNullOrWhiteSpace(name))
                return name.Trim();
        }
        catch (Exception ex)
        {
            DiagnosticsLogger.Log($"Could not read CPU model from registry: {ex.Message}");
        }
        return "Unknown CPU";
    }
}
