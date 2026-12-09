using System;
using System.IO;
using static FUnlocker.Core.Native;

namespace FUnlocker.Core
{
    internal class BackupInfo
    {
        public string Name;    // "MBR", "GPT", "ESP"
        public string Path;    // где лежит бэкап
        public long Size;
        public DateTime When;
    }

    internal static class DiskBackup
    {
        public static string BackupDir =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
                "FUnlocker", "backups");

        static DiskBackup()
        {
            try { Directory.CreateDirectory(BackupDir); } catch { }
        }

        public static bool BackupMBR(string outFile)
        {
            return ReadDisk(0, 0, 512, outFile);
        }

        public static bool BackupGPT(string outFile)
        {
            // 512 (MBR) + 512 (GPT header) + 32*128 (entries) = 5120 байт
            return ReadDisk(0, 0, 5120, outFile);
        }

        public static bool BackupDisk(string outFile, long bytes)
        {
            return ReadDisk(0, 0, bytes, outFile);
        }

        public static bool RestoreToDisk(string inFile, long bytes)
        {
            return WriteDisk(0, 0, bytes, inFile);
        }

        // ---- низкоуровневые операции ----
        private static bool ReadDisk(int driveNum, long offset, long length, string outFile)
        {
            IntPtr h = CreateFileW(@"\\.\PhysicalDrive" + driveNum,
                GENERIC_READ, FILE_SHARE_READ | FILE_SHARE_WRITE,
                IntPtr.Zero, OPEN_EXISTING, 0, IntPtr.Zero);
            if (h == IntPtr.Zero || h == new IntPtr(-1))
                return false;

            try
            {
                // seek
                long newPos;
                SetFilePointerEx(h, offset, out newPos, FILE_BEGIN);

                using (var fs = new FileStream(outFile, FileMode.Create, FileAccess.Write))
                {
                    byte[] buffer = new byte[65536];
                    long remaining = length;
                    while (remaining > 0)
                    {
                        int chunk = (int)Math.Min(buffer.Length, remaining);
                        uint read;
                        if (!ReadFile(h, buffer, (uint)chunk, out read, IntPtr.Zero)) break;
                        if (read == 0) break;
                        fs.Write(buffer, 0, (int)read);
                        remaining -= read;
                    }
                }
                return true;
            }
            finally { CloseHandle(h); }
        }

        private static bool WriteDisk(int driveNum, long offset, long length, string inFile)
        {
            if (!File.Exists(inFile)) return false;

            IntPtr h = CreateFileW(@"\\.\PhysicalDrive" + driveNum,
                GENERIC_READ | GENERIC_WRITE, FILE_SHARE_READ | FILE_SHARE_WRITE,
                IntPtr.Zero, OPEN_EXISTING, 0, IntPtr.Zero);
            if (h == IntPtr.Zero || h == new IntPtr(-1))
                return false;

            try
            {
                long newPos;
                SetFilePointerEx(h, offset, out newPos, FILE_BEGIN);

                using (var fs = new FileStream(inFile, FileMode.Open, FileAccess.Read))
                {
                    byte[] buffer = new byte[65536];
                    long remaining = Math.Min(length, fs.Length);
                    while (remaining > 0)
                    {
                        int chunk = (int)Math.Min(buffer.Length, remaining);
                        int got = fs.Read(buffer, 0, chunk);
                        if (got <= 0) break;
                        uint written;
                        if (!WriteFile(h, buffer, (uint)got, out written, IntPtr.Zero)) return false;
                        remaining -= got;
                    }
                }
                return true;
            }
            finally { CloseHandle(h); }
        }

        // ---- Backup logonui / wallpaper ----
        public static bool BackupLogonUI(string outFile)
        {
            string source = @"C:\Windows\System32\LogonUI.exe";
            if (!File.Exists(source)) return false;
            File.Copy(source, outFile, overwrite: true);
            return true;
        }

        public static bool RestoreLogonUI(string inFile)
        {
            if (!File.Exists(inFile)) return false;
            try
            {
                File.Copy(inFile, @"C:\Windows\System32\LogonUI.exe", overwrite: true);
                return true;
            }
            catch { return false; }
        }

        public static bool BackupLogonBackground(string outFile)
        {
            string source = @"C:\Windows\System32\oobe\info\backgrounds\backgroundDefault.jpg";
            if (!File.Exists(source)) return false;
            File.Copy(source, outFile, overwrite: true);
            return true;
        }

        // ---- Backup MBR on selected drive ----
        public static bool BackupDriveMBR(int driveNumber, string outFile)
        {
            return ReadDisk(driveNumber, 0, 512, outFile);
        }

        public static bool RestoreDriveMBR(int driveNumber, string inFile)
        {
            return WriteDisk(driveNumber, 0, 512, inFile);
        }
    }
}
