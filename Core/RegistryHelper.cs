using System;
using Microsoft.Win32;

namespace FUnlocker.Core
{
    internal static class RegistryHelper
    {
        public static RegistryKey OpenBase(string hive)
        {
            switch (hive.ToUpperInvariant())
            {
                case "HKLM": return Registry.LocalMachine;
                case "HKCU": return Registry.CurrentUser;
                case "HKCR": return Registry.ClassesRoot;
                case "HKU":  return Registry.Users;
                case "HKCC": return Registry.CurrentConfig;
                default: throw new ArgumentException("unknown hive: " + hive);
            }
        }

        public static RegistryKey OpenPath(string path, bool writable = true)
        {
            int i = path.IndexOf('\\');
            if (i < 0) return OpenBase(path);
            string hive = path.Substring(0, i);
            string sub = path.Substring(i + 1);
            return OpenBase(hive).OpenSubKey(sub, writable);
        }

        public static bool SetDword(string path, string name, int value)
        {
            try
            {
                using (var k = OpenPath(path, true))
                {
                    if (k == null) return false;
                    k.SetValue(name, value, RegistryValueKind.DWord);
                    return true;
                }
            }
            catch { return false; }
        }

        public static bool SetValue(string path, string name, object value, RegistryValueKind kind)
        {
            try
            {
                using (var k = OpenPath(path, true))
                {
                    if (k == null) return false;
                    k.SetValue(name, value, kind);
                    return true;
                }
            }
            catch { return false; }
        }

        public static bool DeleteValue(string path, string name)
        {
            try
            {
                using (var k = OpenPath(path, true))
                {
                    if (k == null) return false;
                    k.DeleteValue(name, throwOnMissingValue: false);
                    return true;
                }
            }
            catch { return false; }
        }

        public static bool DeleteKey(string path)
        {
            try
            {
                int i = path.LastIndexOf('\\');
                if (i < 0) return false;
                string parent = path.Substring(0, i);
                string sub = path.Substring(i + 1);
                using (var k = OpenPath(parent, true))
                {
                    if (k == null) return false;
                    k.DeleteSubKeyTree(sub, throwOnMissingSubKey: false);
                    return true;
                }
            }
            catch { return false; }
        }

        public static bool CreateKey(string path)
        {
            try
            {
                using (var k = OpenPath(path, true)) return k != null;
            }
            catch { return false; }
        }

        public static object GetValue(string path, string name)
        {
            try
            {
                using (var k = OpenPath(path, false))
                {
                    if (k == null) return null;
                    return k.GetValue(name);
                }
            }
            catch { return null; }
        }

        public static string[] GetSubKeys(string path)
        {
            try
            {
                using (var k = OpenPath(path, false))
                {
                    if (k == null) return new string[0];
                    return k.GetSubKeyNames();
                }
            }
            catch { return new string[0]; }
        }

        public static string[] GetValueNames(string path)
        {
            try
            {
                using (var k = OpenPath(path, false))
                {
                    if (k == null) return new string[0];
                    return k.GetValueNames();
                }
            }
            catch { return new string[0]; }
        }
    }
}
