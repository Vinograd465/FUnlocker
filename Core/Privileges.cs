using System;
using System.Collections.Generic;
using System.Diagnostics;
using static FUnlocker.Core.Native;

namespace FUnlocker.Core
{
    internal static class Privileges
    {
        private static readonly string[] NEEDED =
        {
            "SeDebugPrivilege",
            "SeBackupPrivilege",
            "SeRestorePrivilege",
            "SeTakeOwnershipPrivilege",
            "SeLoadDriverPrivilege",
            "SeShutdownPrivilege",
            "SeSecurityPrivilege",
            "SeTcbPrivilege",
            "SeAssignPrimaryTokenPrivilege",
            "SeIncreaseQuotaPrivilege",
            "SeSystemEnvironmentPrivilege",
            "SeCreatePagefilePrivilege",
            "SeManageVolumePrivilege",
            "SeProfileSingleProcessPrivilege",
            "SeIncreaseBasePriorityPrivilege",
            "SeCreateSymbolicLinkPrivilege",
        };

        public static List<string> EnableAll()
        {
            var failed = new List<string>();
            IntPtr hToken;
            if (!OpenProcessToken(Process.GetCurrentProcess().Handle,
                TOKEN_ADJUST_PRIVILEGES | TOKEN_QUERY, out hToken))
                throw new Exception("OpenProcessToken failed");

            try
            {
                foreach (var name in NEEDED)
                {
                    if (!Enable(hToken, name)) failed.Add(name);
                }
            }
            finally { CloseHandle(hToken); }

            Logging.Log("Privileges enabled, failed: " + string.Join(", ", failed));
            return failed;
        }

        private static bool Enable(IntPtr hToken, string name)
        {
            LUID luid;
            if (!LookupPrivilegeValue(null, name, out luid)) return false;

            var tp = new TOKEN_PRIVILEGES
            {
                PrivilegeCount = 1,
                Privileges = new[]
                {
                    new LUID_AND_ATTRIBUTES { Luid = luid, Attributes = SE_PRIVILEGE_ENABLED }
                }
            };

            if (!AdjustTokenPrivileges(hToken, false, ref tp, 0, IntPtr.Zero, IntPtr.Zero))
                return false;

            return System.Runtime.InteropServices.Marshal.GetLastWin32Error() != ERROR_NOT_ALL_ASSIGNED;
        }
    }
}
