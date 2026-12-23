using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace DesktopDeck;

// https://learn.microsoft.com/windows/win32/api/powrprof/nf-powrprof-setsuspendstate
internal static class WindowsSleep {
    public static void Suspend() {
        if (!IsPwrSuspendAllowed()) {
            throw new InvalidOperationException("Спящий режим недоступен в текущих настройках Windows.");
        }
        using var process = Process.GetCurrentProcess();
        if (!OpenProcessToken(process.Handle, 0x28, out var token)) {
            throw new Win32Exception(Marshal.GetLastWin32Error());
        }
        using (token) {
            if (!LookupPrivilegeValue(null, "SeShutdownPrivilege", out long luid)) {
                throw new Win32Exception(Marshal.GetLastWin32Error());
            }
            var enable = new Privileges { Count = 1, Luid = luid, Attributes = 2 };
            if (!AdjustTokenPrivileges(token, false, ref enable, 16, out var previous, out _)) {
                throw new Win32Exception(Marshal.GetLastWin32Error());
            }
            int error = Marshal.GetLastWin32Error();
            if (error != 0) {
                throw new Win32Exception(error);
            }
            try {
                if (!SetSuspendState(false, false, false)) {
                    throw new Win32Exception(Marshal.GetLastWin32Error());
                }
            } finally {
                RestoreTokenPrivileges(token, false, ref previous, 0, IntPtr.Zero, IntPtr.Zero);
            }
        }
    }
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    struct Privileges {
        public uint Count;
        public long Luid;
        public uint Attributes;
    }
    [DllImport("powrprof.dll")]
    [return: MarshalAs(UnmanagedType.U1)]
    static extern bool IsPwrSuspendAllowed();
    [DllImport("powrprof.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.U1)]
    static extern bool SetSuspendState([MarshalAs(UnmanagedType.U1)] bool hibernate,
        [MarshalAs(UnmanagedType.U1)] bool force, [MarshalAs(UnmanagedType.U1)] bool disableWake);
    [DllImport("advapi32.dll", SetLastError = true)]
    static extern bool OpenProcessToken(IntPtr process, uint access, out SafeAccessTokenHandle token);
    [DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    static extern bool LookupPrivilegeValue(string? system, string name, out long luid);
    [DllImport("advapi32.dll", SetLastError = true)]
    static extern bool AdjustTokenPrivileges(SafeAccessTokenHandle token, bool disableAll, ref Privileges state,
        uint length, out Privileges previous, out uint required);
    [DllImport("advapi32.dll", EntryPoint = "AdjustTokenPrivileges", SetLastError = true)]
    static extern bool RestoreTokenPrivileges(SafeAccessTokenHandle token, bool disableAll, ref Privileges state,
        uint length, IntPtr previous, IntPtr required);
}
