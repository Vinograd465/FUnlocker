using System;
using System.IO;

namespace FUnlocker.Core
{
    internal static class Logging
    {
        private static readonly object sync = new object();
        private static readonly string LogPath =
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
                "FUnlocker", "funlocker.log");

        static Logging()
        {
            try { Directory.CreateDirectory(Path.GetDirectoryName(LogPath)); } catch { }
        }

        public static void Log(string msg)
        {
            try
            {
                lock (sync)
                {
                    File.AppendAllText(LogPath,
                        DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "  " + msg + Environment.NewLine);
                }
            }
            catch { }
        }

        public static string Path_ => LogPath;
    }
}
