using System;
using System.IO;
using System.Security.AccessControl;
using System.Security.Principal;
using static FUnlocker.Core.Native;

namespace FUnlocker.Core
{
    internal static class FileUnlocker
    {
        public static bool ClearAttributes(string path)
        {
            try
            {
                uint a = GetFileAttributesW(path);
                if (a == INVALID_FILE_ATTRIBUTES) return false;
                uint newAttr = a & ~(FILE_ATTRIBUTE_READONLY | FILE_ATTRIBUTE_HIDDEN | FILE_ATTRIBUTE_SYSTEM);
                if (newAttr == 0) newAttr = FILE_ATTRIBUTE_NORMAL;
                return SetFileAttributesW(path, newAttr);
            }
            catch { return false; }
        }

        public static bool TakeOwnership(string path, bool recursive)
        {
            try
            {
                var fi = new FileInfo(path);
                if (fi.Exists)
                {
                    var sec = fi.GetAccessControl();
                    var user = WindowsIdentity.GetCurrent().User;
                    sec.SetOwner(user);
                    fi.SetAccessControl(sec);
                    if (recursive) { /* для файла не нужно */ }
                    return true;
                }

                var di = new DirectoryInfo(path);
                if (di.Exists)
                {
                    var sec = di.GetAccessControl();
                    var user = WindowsIdentity.GetCurrent().User;
                    sec.SetOwner(user);
                    di.SetAccessControl(sec);

                    if (recursive)
                    {
                        foreach (var f in Directory.GetFiles(path, "*", SearchOption.AllDirectories))
                        {
                            try
                            {
                                var fsec = new FileInfo(f).GetAccessControl();
                                fsec.SetOwner(user);
                                new FileInfo(f).SetAccessControl(fsec);
                            }
                            catch { }
                        }
                    }
                    return true;
                }
            }
            catch { }
            return false;
        }

        public static bool GrantFullControl(string path, bool recursive)
        {
            try
            {
                var user = WindowsIdentity.GetCurrent().User;
                var rule = new FileSystemAccessRule(user,
                    FileSystemRights.FullControl,
                    InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit,
                    PropagationFlags.None,
                    AccessControlType.Allow);

                if (File.Exists(path))
                {
                    var sec = new FileInfo(path).GetAccessControl();
                    sec.AddAccessRule(new FileSystemAccessRule(user,
                        FileSystemRights.FullControl, AccessControlType.Allow));
                    new FileInfo(path).SetAccessControl(sec);
                    return true;
                }
                else if (Directory.Exists(path))
                {
                    var sec = new DirectoryInfo(path).GetAccessControl();
                    sec.AddAccessRule(rule);
                    new DirectoryInfo(path).SetAccessControl(sec);
                    return true;
                }
            }
            catch { }
            return false;
        }

        public static bool DeleteForcefully(string path)
        {
            try
            {
                ClearAttributes(path);
                TakeOwnership(path, true);
                GrantFullControl(path, true);

                if (File.Exists(path)) File.Delete(path);
                else if (Directory.Exists(path)) Directory.Delete(path, true);
                return true;
            }
            catch { return false; }
        }

        public static bool UnlockFile(string path)
        {
            // "разблокировка" через alternate stream Zone.Identifier
            try
            {
                string zone = path + ":Zone.Identifier";
                if (File.Exists(zone)) File.Delete(zone);
                return true;
            }
            catch { return false; }
        }
    }
}
