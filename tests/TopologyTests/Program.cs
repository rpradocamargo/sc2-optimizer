// Topology classifier tests. Pure logic, no Windows APIs, so this runs
// on Linux with `dotnet run`. Every case is built from raw
// (logical index, core index, efficiency class) records, exactly the
// shape GetSystemCpuSetInformation produces.
using SC2Optimizer.Topology;

int failures = 0;

void Check(bool condition, string name)
{
    Console.WriteLine($"{(condition ? "PASS" : "FAIL")}  {name}");
    if (!condition) failures++;
}

// --- Case 1: Intel Core i5-13400F shape -------------------------------
// 6 P-cores with Hyper-Threading (efficiency class 1, 2 logical each)
// + 4 E-cores without SMT (efficiency class 0, 1 logical each).
// Expected: 6P + 4E / 16 Threads. No CPU model or count is hardcoded in
// the classifier; this input is only test data.
{
    var records = new List<LogicalProcessorInfo>();
    byte logical = 0;
    for (byte core = 0; core < 6; core++)
    {
        records.Add(new LogicalProcessorInfo(logical++, core, 1));
        records.Add(new LogicalProcessorInfo(logical++, core, 1));
    }
    for (byte core = 6; core < 10; core++)
    {
        records.Add(new LogicalProcessorInfo(logical++, core, 0));
    }

    var result = CpuTopologyClassifier.Classify(records);
    Check(result.IsHybrid, "i5-13400F shape: IsHybrid");
    Check(result.PhysicalCores == 10, $"i5-13400F shape: PhysicalCores == 10 (got {result.PhysicalCores})");
    Check(result.LogicalProcessors == 16, $"i5-13400F shape: LogicalProcessors == 16 (got {result.LogicalProcessors})");
    Check(result.PerformancePhysicalCores == 6, $"i5-13400F shape: PerformancePhysicalCores == 6 (got {result.PerformancePhysicalCores})");
    Check(result.EfficiencyPhysicalCores == 4, $"i5-13400F shape: EfficiencyPhysicalCores == 4 (got {result.EfficiencyPhysicalCores})");
    Check(result.SmtEnabled, "i5-13400F shape: SmtEnabled");
    Check(result.PerformanceLogicalIds.Count == 12, $"i5-13400F shape: 12 P logical ids (got {result.PerformanceLogicalIds.Count})");
    Check(result.EfficiencyLogicalIds.Count == 4, $"i5-13400F shape: 4 E logical ids (got {result.EfficiencyLogicalIds.Count})");
    Check(result.Summary == "6P + 4E / 16 Threads", $"i5-13400F shape: Summary == \"6P + 4E / 16 Threads\" (got \"{result.Summary}\")");
}

// --- Case 2: homogeneous CPU, no SMT ----------------------------------
{
    var records = new List<LogicalProcessorInfo>();
    for (byte core = 0; core < 4; core++)
        records.Add(new LogicalProcessorInfo(core, core, 0));

    var result = CpuTopologyClassifier.Classify(records);
    Check(!result.IsHybrid, "Homogeneous 4C/4T: not hybrid");
    Check(result.PhysicalCores == 4, "Homogeneous 4C/4T: PhysicalCores == 4");
    Check(result.LogicalProcessors == 4, "Homogeneous 4C/4T: LogicalProcessors == 4");
    Check(!result.SmtEnabled, "Homogeneous 4C/4T: SMT off");
    Check(result.PerformancePhysicalCores == 4, "Homogeneous 4C/4T: all cores are performance class");
    Check(result.EfficiencyPhysicalCores == 0, "Homogeneous 4C/4T: no E-cores");
    Check(result.Summary == "4 Cores / 4 Threads", $"Homogeneous 4C/4T: Summary (got \"{result.Summary}\")");
}

// --- Case 3: homogeneous CPU with SMT (e.g. older Intel / AMD Ryzen) ---
{
    var records = new List<LogicalProcessorInfo>();
    byte logical = 0;
    for (byte core = 0; core < 8; core++)
    {
        records.Add(new LogicalProcessorInfo(logical++, core, 0));
        records.Add(new LogicalProcessorInfo(logical++, core, 0));
    }

    var result = CpuTopologyClassifier.Classify(records);
    Check(!result.IsHybrid, "Ryzen-like 8C/16T: not hybrid");
    Check(result.PhysicalCores == 8, "Ryzen-like 8C/16T: PhysicalCores == 8");
    Check(result.LogicalProcessors == 16, "Ryzen-like 8C/16T: LogicalProcessors == 16");
    Check(result.SmtEnabled, "Ryzen-like 8C/16T: SMT on");
    Check(result.Summary == "8 Cores / 16 Threads", $"Ryzen-like 8C/16T: Summary (got \"{result.Summary}\")");
}

// --- Case 4: multi-CCD AMD shape, two processor groups ---------------
{
    var records = new List<LogicalProcessorInfo>();
    byte logical = 0;
    for (ushort group = 0; group < 2; group++)
    {
        for (byte core = 0; core < 8; core++)
        {
            records.Add(new LogicalProcessorInfo(logical++, core, 0, group));
            records.Add(new LogicalProcessorInfo(logical++, core, 0, group));
        }
    }

    var result = CpuTopologyClassifier.Classify(records);
    Check(result.ProcessorGroups == 2, $"Two groups: ProcessorGroups == 2 (got {result.ProcessorGroups})");
    Check(result.PhysicalCores == 16, $"Two groups: PhysicalCores == 16 (got {result.PhysicalCores})");
    Check(result.LogicalProcessors == 32, $"Two groups: LogicalProcessors == 32 (got {result.LogicalProcessors})");
    Check(!result.IsHybrid, "Two groups: not hybrid");
}

// --- Case 5: empty input ----------------------------------------------
{
    var result = CpuTopologyClassifier.Classify(Array.Empty<LogicalProcessorInfo>());
    Check(result.PhysicalCores == 0 && result.LogicalProcessors == 0, "Empty input: zeroed classification");
    Check(!result.IsHybrid, "Empty input: not hybrid");
}

// --- Case 6: three efficiency classes (future hybrid) -----------------
{
    var records = new List<LogicalProcessorInfo>
    {
        new(0, 0, 2), new(1, 0, 2),
        new(2, 1, 1), new(3, 1, 1),
        new(4, 2, 0),
    };
    var result = CpuTopologyClassifier.Classify(records);
    Check(result.IsHybrid, "Three classes: hybrid");
    Check(result.PerformancePhysicalCores == 1, "Three classes: fastest class is the P class");
    Check(result.EfficiencyPhysicalCores == 1, "Three classes: slowest class is the E class");
    Check(result.PhysicalCores == 3, "Three classes: PhysicalCores == 3");
}

Console.WriteLine(failures == 0 ? "All topology tests passed." : $"{failures} test(s) failed.");
return failures == 0 ? 0 : 1;
