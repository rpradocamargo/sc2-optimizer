// All P/Invoke declarations for SC2 Optimizer. No third-party native
// wrapper (e.g. Vanara) is used; every signature here is hand-written
// against the documented Windows API surface.
using System.Runtime.InteropServices;

namespace SC2Optimizer.Native;

internal static class NativeMethods
{
    // ------------------------------------------------------------------
    // Kernel32: CPU sets and processor topology
    // ------------------------------------------------------------------

    internal const int ERROR_INSUFFICIENT_BUFFER = 122;

    internal enum LOGICAL_PROCESSOR_RELATIONSHIP : int
    {
        RelationProcessorCore = 0,
        RelationNumaNode = 1,
        RelationCache = 2,
        RelationProcessorPackage = 3,
        RelationGroup = 4,
        RelationProcessorDie = 5,
        RelationNumaNodeEx = 6,
        RelationProcessorModule = 7,
        RelationAll = 0xffff,
    }

    internal enum CPU_SET_INFORMATION_TYPE : int
    {
        CpuSetInformation = 0,
    }

    // SYSTEM_CPU_SET_INFORMATION (documented layout):
    //   DWORD Size; DWORD Type; then a union whose CpuSet member is:
    //   DWORD Id; WORD Group; BYTE LogicalProcessorIndex; BYTE CoreIndex;
    //   BYTE LastLevelCacheIndex; BYTE NumaNodeIndex; BYTE EfficiencyClass;
    //   BYTE AllFlags; DWORD SchedulingClass; DWORD64 AllocationTag.
    // Total CpuSet payload after Size+Type: 32 bytes.
    [StructLayout(LayoutKind.Sequential)]
    internal struct SYSTEM_CPU_SET_INFORMATION_HEADER
    {
        public uint Size;
        public CPU_SET_INFORMATION_TYPE Type;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    internal struct CPU_SET_RECORD
    {
        public uint Id;
        public ushort Group;
        public byte LogicalProcessorIndex;
        public byte CoreIndex;
        public byte LastLevelCacheIndex;
        public byte NumaNodeIndex;
        public byte EfficiencyClass;
        public byte AllFlags;
        public uint SchedulingClass;
        public ulong AllocationTag;
    }

    // PROCESSOR_RELATIONSHIP (GetLogicalProcessorInformationEx):
    //   BYTE Flags; BYTE EfficiencyClass; BYTE Reserved[20];
    //   WORD GroupCount; GROUP_AFFINITY GroupMask[ANYSIZE_ARRAY];
    // GROUP_AFFINITY: ULONG_PTR Mask; WORD Group; WORD Reserved[3].
    [StructLayout(LayoutKind.Sequential)]
    internal struct GROUP_AFFINITY
    {
        public UIntPtr Mask;
        public ushort Group;
        public ushort Reserved0;
        public ushort Reserved1;
        public ushort Reserved2;
    }

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static extern bool GetSystemCpuSetInformation(
        IntPtr Information,
        uint BufferLength,
        out uint ReturnedLength,
        IntPtr Process,
        uint Flags);

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static extern bool GetLogicalProcessorInformationEx(
        LOGICAL_PROCESSOR_RELATIONSHIP RelationshipType,
        IntPtr Buffer,
        ref uint ReturnedLength);

    [DllImport("kernel32.dll")]
    internal static extern ushort GetActiveProcessorGroupCount();

    [DllImport("kernel32.dll")]
    internal static extern uint GetActiveProcessorCount(ushort GroupNumber);

    [DllImport("kernel32.dll")]
    internal static extern uint GetActiveProcessorCountAllGroups();

    // ------------------------------------------------------------------
    // Kernel32: CPU sets / affinity assignment
    // ------------------------------------------------------------------

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static extern bool SetProcessDefaultCpuSets(
        IntPtr Process,
        uint[]? CpuSetIds,
        uint CpuSetCount);

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static extern bool SetThreadSelectedCpuSets(
        IntPtr Thread,
        uint[]? CpuSetIds,
        uint CpuSetCount);

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static extern bool SetProcessAffinityMask(
        IntPtr Process,
        UIntPtr ProcessAffinityMask);

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static extern bool GetProcessAffinityMask(
        IntPtr Process,
        out UIntPtr ProcessAffinityMask,
        out UIntPtr SystemAffinityMask);

    // ------------------------------------------------------------------
    // Kernel32: system times (for benchmark CPU sampling)
    // ------------------------------------------------------------------

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static extern bool GetSystemTimes(
        out FILETIME IdleTime,
        out FILETIME KernelTime,
        out FILETIME UserTime);

    [StructLayout(LayoutKind.Sequential)]
    internal struct FILETIME
    {
        public uint dwLowDateTime;
        public uint dwHighDateTime;

        public ulong ToUInt64() => ((ulong)dwHighDateTime << 32) | dwLowDateTime;
    }

    // ------------------------------------------------------------------
    // Process access rights
    // ------------------------------------------------------------------

    internal const uint PROCESS_SET_INFORMATION = 0x0200;
    internal const uint PROCESS_QUERY_INFORMATION = 0x0400;
    internal const uint PROCESS_QUERY_LIMITED_INFORMATION = 0x1000;
    internal const uint PROCESS_SET_QUOTA = 0x0100;
    internal const uint THREAD_SET_INFORMATION = 0x0020;
    internal const uint THREAD_QUERY_INFORMATION = 0x0040;
    internal const uint THREAD_QUERY_LIMITED_INFORMATION = 0x0800;

    [DllImport("kernel32.dll", SetLastError = true)]
    internal static extern IntPtr OpenProcess(
        uint dwDesiredAccess,
        [MarshalAs(UnmanagedType.Bool)] bool bInheritHandle,
        uint dwProcessId);

    [DllImport("kernel32.dll", SetLastError = true)]
    internal static extern IntPtr OpenThread(
        uint dwDesiredAccess,
        [MarshalAs(UnmanagedType.Bool)] bool bInheritHandle,
        uint dwThreadId);

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static extern bool CloseHandle(IntPtr hObject);

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static extern bool GetThreadTimes(
        IntPtr hThread,
        out FILETIME lpCreationTime,
        out FILETIME lpExitTime,
        out FILETIME lpKernelTime,
        out FILETIME lpUserTime);
}
