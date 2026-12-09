using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using static FUnlocker.Core.Native;

namespace FUnlocker.Core
{
    internal static class ProcessControl
    {
        // ================================================================
        // CRITICAL
        // ================================================================
        public static bool SetCritical(int pid, bool critical)
        {
            IntPtr h = OpenProcess(PROCESS_QUERY_INFORMATION | PROCESS_SET_INFORMATION, false, pid);
            if (h == IntPtr.Zero) return false;
            try
            {
                int flag = critical ? 1 : 0;
                int status = NtSetInformationProcess(h, ProcessBreakOnTermination, ref flag, sizeof(int));
                return status == 0;
            }
            finally { CloseHandle(h); }
        }

        public static bool IsCritical(int pid)
        {
            IntPtr h = OpenProcess(PROCESS_QUERY_INFORMATION, false, pid);
            if (h == IntPtr.Zero) return false;
            try
            {
                int flag = 0; int retLen;
                int status = NtQueryInformationProcess(h, ProcessBreakOnTermination, ref flag, sizeof(int), out retLen);
                return status == 0 && flag != 0;
            }
            finally { CloseHandle(h); }
        }

        // ================================================================
        // SUSPEND / RESUME
        // ================================================================
        public static bool Suspend(int pid)
        {
            IntPtr h = OpenProcess(PROCESS_SUSPEND_RESUME, false, pid);
            if (h == IntPtr.Zero) return false;
            try { return NtSuspendProcess(h) == 0; }
            finally { CloseHandle(h); }
        }

        public static bool Resume(int pid)
        {
            IntPtr h = OpenProcess(PROCESS_SUSPEND_RESUME, false, pid);
            if (h == IntPtr.Zero) return false;
            try { return NtResumeProcess(h) == 0; }
            finally { CloseHandle(h); }
        }

        // ================================================================
        // KILL
        // ================================================================
        public static bool Kill(int pid)
        {
            try
            {
                var p = Process.GetProcessById(pid);
                p.Kill();
                p.WaitForExit(3000);
                return true;
            }
            catch { return false; }
        }

        public static bool KillTree(int rootPid)
        {
            try
            {
                var tree = BuildProcessTree(rootPid);

                // снизу вверх (дети первыми)
                for (int i = tree.Count - 1; i >= 0; i--)
                {
                    try
                    {
                        var p = Process.GetProcessById(tree[i]);
                        p.Kill();
                        p.WaitForExit(2000);
                    }
                    catch { }
                }
                return true;
            }
            catch { return false; }
        }

        private static List<int> BuildProcessTree(int rootPid)
        {
            var result = new List<int> { rootPid };
            var toVisit = new Queue<int>();
            toVisit.Enqueue(rootPid);

            var parentMap = new Dictionary<int, int>();
            foreach (var p in Process.GetProcesses())
            {
                try
                {
                    int ppid = GetParentProcessIdFast(p.Id);
                    if (ppid > 0) parentMap[p.Id] = ppid;
                }
                catch { }
            }

            while (toVisit.Count > 0)
            {
                int cur = toVisit.Dequeue();
                foreach (var kv in parentMap)
                {
                    if (kv.Value == cur && !result.Contains(kv.Key))
                    {
                        result.Add(kv.Key);
                        toVisit.Enqueue(kv.Key);
                    }
                }
            }

            return result;
        }

        // ================================================================
        // PARENT PID — через NtQueryInformationProcess (Native.PROCESS_BASIC_INFORMATION)
        // ================================================================
        public static int GetParentProcessIdFast(int pid)
        {
            IntPtr h = OpenProcess(PROCESS_QUERY_INFORMATION, false, pid);
            if (h == IntPtr.Zero) return 0;
            try
            {
                Native.PROCESS_BASIC_INFORMATION pbi = new Native.PROCESS_BASIC_INFORMATION();
                int retLen;
                int status = Native.NtQueryInformationProcess2(h, Native.ProcessBasicInformation,
                    ref pbi, Marshal.SizeOf(typeof(Native.PROCESS_BASIC_INFORMATION)), out retLen);
                if (status != 0) return 0;
                return pbi.InheritedFromUniqueProcessId.ToInt32();
            }
            finally { CloseHandle(h); }
        }

        // ================================================================
        // PATH — через NtQueryInformationProcess(ProcessImageFileName) + ReadProcessMemory
        // ================================================================
        public static string GetProcessPath(int pid)
        {
            // сначала штатный способ
            try
            {
                var p = Process.GetProcessById(pid);
                var path = p.MainModule?.FileName;
                if (!string.IsNullOrEmpty(path)) return path;
            }
            catch { }

            // fallback через NtQueryInformationProcess
            IntPtr h = OpenProcess(PROCESS_QUERY_INFORMATION | PROCESS_VM_READ, false, pid);
            if (h == IntPtr.Zero)
            {
                // пробуем с ограниченными правами
                h = OpenProcess(PROCESS_QUERY_LIMITED_INFORMATION, false, pid);
                if (h == IntPtr.Zero) return "";
            }

            try
            {
                int size = 4096;
                IntPtr buffer = Marshal.AllocHGlobal(size);
                try
                {
                    // обнуляем буфер
                    for (int i = 0; i < size; i += 8)
                        Marshal.WriteInt64(buffer, i, 0);

                    int retLen;
                    int status = Native.NtQueryInformationProcess3(h, Native.ProcessImageFileName,
                        buffer, size, out retLen);
                    if (status != 0) return "";

                    // buffer содержит UNICODE_STRING в начале:
                    // offset 0: USHORT Length
                    // offset 2: USHORT MaximumLength
                    // offset 8: PWSTR Buffer
                    ushort length = (ushort)Marshal.ReadInt16(buffer, 0);
                    IntPtr strPtr = Marshal.ReadIntPtr(buffer, 8);

                    if (length > 0 && length < size)
                    {
                        byte[] data = new byte[length];
                        uint read;
                        if (Native.ReadProcessMemory(h, strPtr, data, (uint)length, out read))
                        {
                            return Encoding.Unicode.GetString(data, 0, (int)read);
                        }
                    }
                }
                finally { Marshal.FreeHGlobal(buffer); }
            }
            catch { }
            finally { CloseHandle(h); }

            return "";
        }

        // ================================================================
        // PRIORITY / AFFINITY
        // ================================================================
        public static bool SetPriority(int pid, ProcessPriorityClass priority)
        {
            try { Process.GetProcessById(pid).PriorityClass = priority; return true; }
            catch { return false; }
        }

        public static bool SetAffinity(int pid, IntPtr mask)
        {
            try { Process.GetProcessById(pid).ProcessorAffinity = mask; return true; }
            catch { return false; }
        }

        // ================================================================
        // ПОДОЗРИТЕЛЬНОСТЬ
        // ================================================================
        public static string IsSuspicious(int pid, string name, string path)
        {
            if (string.IsNullOrEmpty(name)) return null;

            string lname = name.ToLowerInvariant();
            string lpath = (path ?? "").ToLowerInvariant();

            string[] systemNames = {
                "svchost", "lsass", "csrss", "smss", "wininit", "winlogon",
                "services", "lsaiso", "dwm", "explorer", "taskhostw",
                "conhost", "dllhost", "rundll32", "regsvr32",
                "spoolsv", "searchindexer", "audiodg"
            };

            bool isSystemName = false;
            foreach (var sys in systemNames)
            {
                if (lname == sys) { isSystemName = true; break; }
            }

            if (isSystemName && !string.IsNullOrEmpty(lpath))
            {
                if (!lpath.StartsWith(@"c:\windows\system32\") &&
                    !lpath.StartsWith(@"c:\windows\syswow64\") &&
                    !lpath.StartsWith(@"c:\windows\") &&
                    !lpath.StartsWith(@"c:\program files\windowsapps\"))
                {
                    return "системное имя вне системного пути";
                }
            }

            if (!string.IsNullOrEmpty(lpath))
            {
                string[] badPrefixes = {
                    @"c:\users\public\",
                    @"c:\programdata\",
                    @"c:\windows\temp\"
                };
                foreach (var bp in badPrefixes)
                {
                    if (lpath.StartsWith(bp))
                    {
                        if (isSystemName) return "в " + bp;
                    }
                }

                if (lpath.Contains(@"\appdata\local\temp\"))
                    return "в Local\\Temp";

                if (isSystemName && lpath.Contains(@"\appdata\"))
                    return "системное имя в AppData";
            }

            if (System.Text.RegularExpressions.Regex.IsMatch(name, @"^[a-f0-9]{8,16}$"))
                return "случайное hex имя";

            return null;
        }
    }
}
