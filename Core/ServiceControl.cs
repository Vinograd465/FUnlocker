using System;
using System.ServiceProcess;

namespace FUnlocker.Core
{
    internal static class ServiceControl
    {
        public static ServiceController Get(string name)
        {
            try { return new ServiceController(name); }
            catch { return null; }
        }

        public static bool Start(string name)
        {
            try
            {
                var s = new ServiceController(name);
                if (s.Status == ServiceControllerStatus.Running) return true;
                s.Start();
                s.WaitForStatus(ServiceControllerStatus.Running, TimeSpan.FromSeconds(10));
                return true;
            }
            catch { return false; }
        }

        public static bool Stop(string name)
        {
            try
            {
                var s = new ServiceController(name);
                if (s.Status == ServiceControllerStatus.Stopped) return true;
                s.Stop();
                s.WaitForStatus(ServiceControllerStatus.Stopped, TimeSpan.FromSeconds(10));
                return true;
            }
            catch { return false; }
        }

        public static bool Restart(string name)
        {
            Stop(name);
            Start(name);
            return true;
        }

        public static bool SetStartMode(string name, string mode)
        {
            // "auto" | "demand" | "disabled" | "boot" | "system"
            try
            {
                var psi = new System.Diagnostics.ProcessStartInfo("sc.exe",
                    $"config \"{name}\" start= {mode}")
                {
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true
                };
                using (var p = System.Diagnostics.Process.Start(psi))
                {
                    p.WaitForExit();
                    return p.ExitCode == 0;
                }
            }
            catch { return false; }
        }

        public static bool Delete(string name)
        {
            try
            {
                var psi = new System.Diagnostics.ProcessStartInfo("sc.exe", $"delete \"{name}\"")
                {
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true
                };
                using (var p = System.Diagnostics.Process.Start(psi))
                {
                    p.WaitForExit();
                    return p.ExitCode == 0;
                }
            }
            catch { return false; }
        }
    }
}
