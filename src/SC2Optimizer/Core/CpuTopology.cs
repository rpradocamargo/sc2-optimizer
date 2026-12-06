using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace SC2Optimizer.Core
{
    /// <summary>
    /// Which logical processors are performance cores, read from Windows itself
    /// (GetSystemCpuSetInformation → EfficiencyClass). Nothing is hardcoded:
    /// on an i5-13400F this finds logical processors 0-11 (6 P-cores with Hyper-Threading).
    /// </summary>
    public sealed class CpuTopology
    {
        public string Model { get; private set; }
        public int LogicalProcessors { get; private set; }
        public int PerformanceCores { get; private set; }
        public int EfficiencyCores { get; private set; }
        public List<int> PerformanceLogical { get; private set; }

        /// <summary>True when the CPU mixes P-cores and E-cores (Intel 12th gen and newer).</summary>
        public bool IsHybrid { get { return EfficiencyCores > 0 && PerformanceLogical.Count > 0; } }

        /// <summary>Affinity mask over the P-core logical processors of processor group 0.</summary>
        public long PerformanceMask
        {
            get
            {
                long mask = 0;
                foreach (int i in PerformanceLogical) if (i < 64) mask |= 1L << i;
                return mask;
            }
        }

        public string Summary
        {
            get
            {
                if (IsHybrid)
                    return string.Format("{0} P-cores · {1} E-cores · {2} threads", PerformanceCores, EfficiencyCores, LogicalProcessors);
                return string.Format("{0} cores · {1} threads", PerformanceCores, LogicalProcessors);
            }
        }

        public string PerformanceRange { get { return Ranges(PerformanceLogical); } }

        public static CpuTopology Detect()
        {
            var t = new CpuTopology { Model = ReadModel(), PerformanceLogical = new List<int>(), LogicalProcessors = Environment.ProcessorCount };
            try
            {
                var sets = ReadCpuSets().Where(s => s.Group == 0).ToList();
                if (sets.Count == 0) { t.PerformanceCores = Environment.ProcessorCount; return t; }

                byte top = sets.Max(s => s.EfficiencyClass);
                byte bottom = sets.Min(s => s.EfficiencyClass);
                var p = sets.Where(s => s.EfficiencyClass == top).ToList();
                var e = sets.Where(s => s.EfficiencyClass != top).ToList();

                t.LogicalProcessors = sets.Count;
                t.PerformanceCores = p.Select(s => s.CoreIndex).Distinct().Count();
                t.EfficiencyCores = top == bottom ? 0 : e.Select(s => s.CoreIndex).Distinct().Count();
                t.PerformanceLogical = (top == bottom ? sets : p).Select(s => (int)s.LogicalIndex).OrderBy(i => i).ToList();
            }
            catch
            {
                t.PerformanceCores = Environment.ProcessorCount;
            }
            return t;
        }

        private static string Ranges(List<int> ids)
        {
            if (ids.Count == 0) return "-";
            var parts = new List<string>();
            int start = ids[0], prev = ids[0];
            for (int i = 1; i <= ids.Count; i++)
            {
                if (i < ids.Count && ids[i] == prev + 1) { prev = ids[i]; continue; }
                parts.Add(start == prev ? start.ToString() : start + "-" + prev);
                if (i < ids.Count) { start = prev = ids[i]; }
            }
            return string.Join(", ", parts);
        }

        private static string ReadModel()
        {
            try
            {
                using (var k = Registry.LocalMachine.OpenSubKey(@"HARDWARE\DESCRIPTION\System\CentralProcessor\0"))
                {
                    var name = k == null ? null : k.GetValue("ProcessorNameString") as string;
                    if (!string.IsNullOrWhiteSpace(name))
                        return System.Text.RegularExpressions.Regex.Replace(name.Trim(), @"\s+", " ")
                            .Replace("(R)", "").Replace("(TM)", "").Replace(" CPU", "").Replace("  ", " ");
                }
            }
            catch { }
            return "Your processor";
        }

        // ------------------------------------------------------------------ native

        private struct CpuSet
        {
            public ushort Group;
            public byte LogicalIndex;
            public byte CoreIndex;
            public byte EfficiencyClass;
        }

        // SYSTEM_CPU_SET_INFORMATION: Size(0) Type(4) | Id(8) Group(12) LogicalProcessorIndex(14)
        // CoreIndex(15) LastLevelCacheIndex(16) NumaNodeIndex(17) EfficiencyClass(18)
        private static List<CpuSet> ReadCpuSets()
        {
            var list = new List<CpuSet>();
            uint len;
            GetSystemCpuSetInformation(IntPtr.Zero, 0, out len, IntPtr.Zero, 0);
            if (len == 0) return list;
            IntPtr buf = Marshal.AllocHGlobal((int)len);
            try
            {
                if (!GetSystemCpuSetInformation(buf, len, out len, IntPtr.Zero, 0)) return list;
                int off = 0;
                while (off < len)
                {
                    int size = Marshal.ReadInt32(buf, off);
                    int type = Marshal.ReadInt32(buf, off + 4);
                    if (size <= 0) break;
                    if (type == 0)
                    {
                        list.Add(new CpuSet
                        {
                            Group = (ushort)Marshal.ReadInt16(buf, off + 12),
                            LogicalIndex = Marshal.ReadByte(buf, off + 14),
                            CoreIndex = Marshal.ReadByte(buf, off + 15),
                            EfficiencyClass = Marshal.ReadByte(buf, off + 18),
                        });
                    }
                    off += size;
                }
            }
            finally { Marshal.FreeHGlobal(buf); }
            return list;
        }

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool GetSystemCpuSetInformation(IntPtr information, uint bufferLength, out uint returnedLength, IntPtr process, uint flags);
    }
}
