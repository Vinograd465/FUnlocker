using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Win32;

namespace FUnlocker.Core
{
    internal class AutorunEntry
    {
        public string Source;
        public string Name;
        public string Value;
        public string Hive;
        public string Path;
        public string Type;
        public bool Exists;
    }

    internal static class AutorunScanner
    {
        public static List<AutorunEntry> Scan()
        {
            var list = new List<AutorunEntry>();

            ScanKey(list, @"HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\Run", "Run (HKLM)");
            ScanKey(list, @"HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\RunOnce", "RunOnce (HKLM)");
            ScanKey(list, @"HKCU\Software\Microsoft\Windows\CurrentVersion\Run", "Run (HKCU)");
            ScanKey(list, @"HKCU\Software\Microsoft\Windows\CurrentVersion\RunOnce", "RunOnce (HKCU)");
            ScanKey(list, @"HKLM\SOFTWARE\Wow6432Node\Microsoft\Windows\CurrentVersion\Run", "Run (HKLM WOW64)");
            ScanKey(list, @"HKLM\SOFTWARE\Wow6432Node\Microsoft\Windows\CurrentVersion\RunOnce", "RunOnce (HKLM WOW64)");
            ScanKey(list, @"HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\Explorer\Run", "Policy Run (HKLM)");
            ScanKey(list, @"HKCU\Software\Microsoft\Windows\CurrentVersion\Policies\Explorer\Run", "Policy Run (HKCU)");
            ScanKey(list, @"HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\RunServices", "RunServices (HKLM)");
            ScanKey(list, @"HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\RunServicesOnce", "RunServicesOnce (HKLM)");

            ScanSingleValue(list, @"HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Winlogon", "Shell", "Winlogon Shell");
            ScanSingleValue(list, @"HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Winlogon", "Userinit", "Winlogon Userinit");
            ScanSingleValue(list, @"HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Winlogon", "Taskman", "Winlogon Taskman");
            ScanSingleValue(list, @"HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Winlogon", "VmApplet", "Winlogon VmApplet");
            ScanSingleValue(list, @"HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Winlogon", "AppSetup", "Winlogon AppSetup");
            ScanSubKeyValues(list, @"HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Winlogon\Notify", "Winlogon Notify");

            ScanSingleValue(list, @"HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Windows", "AppInit_DLLs", "AppInit_DLLs");
            ScanSingleValue(list, @"HKLM\SOFTWARE\Wow6432Node\Microsoft\Windows NT\CurrentVersion\Windows", "AppInit_DLLs", "AppInit_DLLs (WOW64)");

            // IFEO
            try
            {
                using (var k = Registry.LocalMachine.OpenSubKey(
                    @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Image File Execution Options"))
                {
                    if (k != null)
                    {
                        foreach (var sub in k.GetSubKeyNames())
                        {
                            using (var s = k.OpenSubKey(sub))
                            {
                                if (s == null) continue;
                                var dbg = s.GetValue("Debugger") as string;
                                if (!string.IsNullOrEmpty(dbg))
                                {
                                    list.Add(new AutorunEntry
                                    {
                                        Source = "IFEO / " + sub,
                                        Name = "Debugger",
                                        Value = dbg,
                                        Hive = "HKLM",
                                        Path = @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Image File Execution Options\" + sub,
                                        Type = "Registry",
                                        Exists = true
                                    });
                                }
                            }
                        }
                    }
                }
            }
            catch { }

            // Startup folders
            string userStartup = SafeGetString(@"HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Shell Folders", "Startup");
            string commonStartup = SafeGetString(@"HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\Shell Folders", "Common Startup");
            ScanFolder(list, userStartup, "Startup (user)");
            ScanFolder(list, commonStartup, "Startup (common)");

            // Tasks
            try
            {
                string sysRoot = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows),
                    "System32", "Tasks");
                if (Directory.Exists(sysRoot))
                {
                    foreach (var f in Directory.GetFiles(sysRoot))
                    {
                        list.Add(new AutorunEntry
                        {
                            Source = "Task (file)",
                            Name = Path.GetFileName(f),
                            Value = f,
                            Type = "Task",
                            Exists = true
                        });
                    }
                }
            }
            catch { }

            // Services auto
            try
            {
                using (var k = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Services"))
                {
                    if (k != null)
                    {
                        foreach (var svc in k.GetSubKeyNames())
                        {
                            using (var s = k.OpenSubKey(svc))
                            {
                                if (s == null) continue;
                                var startObj = s.GetValue("Start");
                                int start = startObj == null ? -1 : Convert.ToInt32(startObj);
                                string img = s.GetValue("ImagePath") as string;
                                if (start == 2 && !string.IsNullOrEmpty(img))
                                {
                                    list.Add(new AutorunEntry
                                    {
                                        Source = "Service (auto)",
                                        Name = svc,
                                        Value = img,
                                        Hive = "HKLM",
                                        Path = @"SYSTEM\CurrentControlSet\Services\" + svc,
                                        Type = "Service",
                                        Exists = true
                                    });
                                }
                            }
                        }
                    }
                }
            }
            catch { }

            return list;
        }

        private static void ScanKey(List<AutorunEntry> list, string full, string source)
        {
            try
            {
                int i = full.IndexOf('\\');
                string hive = full.Substring(0, i);
                string path = full.Substring(i + 1);
                using (var k = RegistryHelper.OpenBase(hive).OpenSubKey(path))
                {
                    if (k == null) return;
                    foreach (var name in k.GetValueNames())
                    {
                        var val = k.GetValue(name);
                        if (val == null) continue;
                        string sval = val.ToString();
                        list.Add(new AutorunEntry
                        {
                            Source = source,
                            Name = name,
                            Value = sval,
                            Hive = hive,
                            Path = path,
                            Type = "Registry",
                            Exists = PathExists(sval)
                        });
                    }
                }
            }
            catch { }
        }

        private static void ScanSubKeyValues(List<AutorunEntry> list, string full, string source)
        {
            try
            {
                int i = full.IndexOf('\\');
                string hive = full.Substring(0, i);
                string path = full.Substring(i + 1);
                using (var k = RegistryHelper.OpenBase(hive).OpenSubKey(path))
                {
                    if (k == null) return;
                    foreach (var sub in k.GetSubKeyNames())
                    {
                        using (var s = k.OpenSubKey(sub))
                        {
                            if (s == null) continue;
                            foreach (var name in s.GetValueNames())
                            {
                                var val = s.GetValue(name);
                                list.Add(new AutorunEntry
                                {
                                    Source = source + " / " + sub,
                                    Name = name,
                                    Value = val?.ToString() ?? "",
                                    Hive = hive,
                                    Path = path + "\\" + sub,
                                    Type = "Registry",
                                    Exists = true
                                });
                            }
                        }
                    }
                }
            }
            catch { }
        }

        private static void ScanSingleValue(List<AutorunEntry> list, string full, string name, string source)
        {
            try
            {
                var v = RegistryHelper.GetValue(full, name);
                if (v == null) return;
                int i = full.IndexOf('\\');
                string hive = full.Substring(0, i);
                string path = full.Substring(i + 1);
                string s = v.ToString();
                list.Add(new AutorunEntry
                {
                    Source = source,
                    Name = name,
                    Value = s,
                    Hive = hive,
                    Path = path,
                    Type = "Registry",
                    Exists = PathExists(s)
                });
            }
            catch { }
        }

        private static void ScanFolder(List<AutorunEntry> list, string dir, string source)
        {
            try
            {
                if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) return;
                foreach (var f in Directory.GetFiles(dir))
                {
                    list.Add(new AutorunEntry
                    {
                        Source = source,
                        Name = Path.GetFileName(f),
                        Value = f,
                        Type = "File",
                        Exists = true
                    });
                }
                foreach (var d in Directory.GetDirectories(dir))
                {
                    list.Add(new AutorunEntry
                    {
                        Source = source,
                        Name = Path.GetFileName(d) + "\\",
                        Value = d,
                        Type = "File",
                        Exists = true
                    });
                }
            }
            catch { }
        }

        private static string SafeGetString(string path, string name)
        {
            try { return RegistryHelper.GetValue(path, name) as string; }
            catch { return null; }
        }

        private static bool PathExists(string cmd)
        {
            try
            {
                if (string.IsNullOrEmpty(cmd)) return false;
                string p = cmd.Trim();
                if (p.StartsWith("\""))
                {
                    int end = p.IndexOf('"', 1);
                    if (end > 0) p = p.Substring(1, end - 1);
                }
                else
                {
                    int sp = p.IndexOf(' ');
                    if (sp > 0 && (p.Contains("\\") || p.Contains("/")))
                        p = p.Substring(0, sp);
                }
                return File.Exists(p);
            }
            catch { return false; }
        }
    }
}
