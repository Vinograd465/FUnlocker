using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Microsoft.Win32;

namespace FUnlocker.Core
{
    internal static class RecoveryControl
    {
        public static bool IsWinRE
        {
            get
            {
                try { using (var key = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Control\MiniNT")) return key != null; }
                catch { return false; }
            }
        }

        public static string EnvironmentSummary()
        {
            return "Среда: " + (IsWinRE ? "Windows Recovery Environment (WinRE)" : "Установленная Windows") + Environment.NewLine +
                   "SystemRoot: " + Environment.GetEnvironmentVariable("SystemRoot") + Environment.NewLine +
                   "Разрядность процесса: " + (Environment.Is64BitProcess ? "64-bit" : "32-bit") + Environment.NewLine +
                   "Доступные тома Windows: " + string.Join(", ", FindWindowsInstallations().ToArray());
        }

        public static string[] FindWindowsInstallations()
        {
            return DriveInfo.GetDrives().Where(d => d.IsReady && Directory.Exists(Path.Combine(d.RootDirectory.FullName, "Windows", "System32", "config")))
                .Select(d => d.RootDirectory.FullName.TrimEnd('\\')).ToArray();
        }

        public static string RunTool(string file, string args, int timeoutMs = 600000)
        {
            try
            {
                var psi = new ProcessStartInfo(file, args) { UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true };
                using (var p = Process.Start(psi))
                {
                    var stdout = p.StandardOutput.ReadToEndAsync();
                    var stderr = p.StandardError.ReadToEndAsync();
                    if (!p.WaitForExit(timeoutMs)) { try { p.Kill(); } catch { } return "Тайм-аут выполнения: " + file + " " + args; }
                    return "Код завершения: " + p.ExitCode + Environment.NewLine + stdout.Result + stderr.Result;
                }
            }
            catch (Exception ex) { return "Не удалось запустить " + file + ": " + ex.Message; }
        }

        public static string RunCmd(string args, int timeoutMs = 15000) => RunTool("cmd.exe", "/d /c " + args, timeoutMs);
        public static string ReagentInfo() => RunTool("reagentc.exe", "/info");
        public static string BcdInfo() => RunTool("bcdedit.exe", "/enum all");
        public static string BootRecStatus() => RunTool("bootrec.exe", "/?");

        public static string RunSfcScan() => IsWinRE ? "В WinRE выберите установленную Windows и запустите Offline SFC." : RunTool("sfc.exe", "/scannow", 1800000);
        public static string RunDism() => IsWinRE ? "В WinRE выберите установленную Windows и запустите Offline DISM." : RunTool("dism.exe", "/Online /Cleanup-Image /RestoreHealth", 3600000);
        public static string RunChkDsk(string drive = "C:") => RunTool("chkdsk.exe", drive + " /scan", 3600000);
        public static string RunChkDskRepair(string drive = "C:") => RunTool("chkdsk.exe", drive + " /f /r", 7200000);
        public static string RunBootRec() => RunTool("cmd.exe", "/d /c bootrec /scanos & bootrec /rebuildbcd", 1800000);
        public static string RunBootRecRepair() => RunTool("cmd.exe", "/d /c bootrec /fixmbr & bootrec /fixboot & bootrec /rebuildbcd", 1800000);

        public static string RunOfflineSfc(string windowsRoot)
        {
            string root = ValidateWindowsRoot(windowsRoot);
            if (root == null) return "Укажите корень установленной Windows, например D:\\Windows.";
            string boot = Path.GetPathRoot(root);
            return RunTool("sfc.exe", "/scannow /offbootdir=" + Quote(boot) + " /offwindir=" + Quote(root), 3600000);
        }

        public static string RunOfflineDism(string windowsRoot, string source = "")
        {
            string root = ValidateWindowsRoot(windowsRoot);
            if (root == null) return "Укажите корень установленной Windows, например D:\\Windows.";
            string imageRoot = Path.GetPathRoot(root);
            string args = "/Image=" + Quote(imageRoot) + " /Cleanup-Image /RestoreHealth";
            if (!string.IsNullOrWhiteSpace(source)) args += " /Source:" + Quote(source.Trim());
            return RunTool("dism.exe", args, 3600000);
        }

        public static string RunDismScan() => RunTool("dism.exe", (IsWinRE ? "/Image=" + Quote((FindWindowsInstallations().FirstOrDefault() ?? "") + "\\") : "/Online") + " /Cleanup-Image /ScanHealth", 1800000);

        public static string RepairFontCache()
        {
            if (IsWinRE) return "Кэш шрифтов будет пересоздан при следующем запуске установленной Windows. Для восстановления самих файлов выполните Offline SFC и DISM.";
            string result = RunTool("cmd.exe", "/d /c net stop FontCache & del /q /f %windir%\\ServiceProfiles\\LocalService\\AppData\\Local\\FontCache\\* & del /q /f %windir%\\System32\\FNTCACHE.DAT & net start FontCache", 120000);
            return result + Environment.NewLine + "Файлы системных шрифтов восстанавливаются через SFC/DISM, а не скачиваются из сторонних источников.";
        }

        public static string AntiBsodStatus()
        {
            return "HVCI / Memory Integrity: " + ReadDword(@"SYSTEM\CurrentControlSet\Control\DeviceGuard\Scenarios\HypervisorEnforcedCodeIntegrity", "Enabled") + Environment.NewLine +
                   "Блок-лист уязвимых драйверов: " + ReadDword(@"SYSTEM\CurrentControlSet\Control\CI\Config", "VulnerableDriverBlocklistEnable") + Environment.NewLine +
                   "Проверка целостности загрузки: " + RunTool("bcdedit.exe", "/enum {current}", 15000);
        }

        public static string EnableAntiBsodHardening()
        {
            if (IsWinRE) return "Настройка AntiBSOD доступна только в загруженной Windows. WinRE можно использовать для офлайн-восстановления.";
            try
            {
                SetDword(@"SYSTEM\CurrentControlSet\Control\DeviceGuard\Scenarios\HypervisorEnforcedCodeIntegrity", "Enabled", 1);
                SetDword(@"SYSTEM\CurrentControlSet\Control\CI\Config", "VulnerableDriverBlocklistEnable", 1);
                return "Политики включены. Для HVCI может потребоваться перезагрузка. Проверьте совместимость драйверов и статус в Безопасности Windows. Это повышает защиту ядра, но не блокирует гарантированно bugcheck, вызванный уже исполняющимся вредоносным кодом ядра.";
            }
            catch (Exception ex) { return "Ошибка настройки: " + ex.Message; }
        }

        public static string DisableAntiBsodHardening()
        {
            try
            {
                SetDword(@"SYSTEM\CurrentControlSet\Control\DeviceGuard\Scenarios\HypervisorEnforcedCodeIntegrity", "Enabled", 0);
                SetDword(@"SYSTEM\CurrentControlSet\Control\CI\Config", "VulnerableDriverBlocklistEnable", 0);
                return "Параметры отключены. Для применения может потребоваться перезагрузка.";
            }
            catch (Exception ex) { return "Ошибка настройки: " + ex.Message; }
        }

        public static string EnableRestoreProtection()
        {
            if (IsWinRE) return "Создание точки восстановления выполняется из установленной Windows.";
            return RunTool("powershell.exe", "-NoProfile -ExecutionPolicy Bypass -Command \"Enable-ComputerRestore -Drive $env:SystemDrive; Checkpoint-Computer -Description 'FUnlocker recovery point' -RestorePointType MODIFY_SETTINGS\"", 180000);
        }

        private static string ValidateWindowsRoot(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return null;
            string p = value.Trim().TrimEnd('\\');
            if (p.Length == 2 && p[1] == ':') p += "\\Windows";
            if (!Directory.Exists(Path.Combine(p, "System32", "config"))) return null;
            return p;
        }
        private static string Quote(string value) => "\"" + value.Replace("\"", "") + "\"";
        private static string ReadDword(string path, string name)
        {
            try { using (var k = Registry.LocalMachine.OpenSubKey(path)) return k == null ? "не задано" : Convert.ToString(k.GetValue(name, "не задано")); }
            catch { return "недоступно"; }
        }
        private static void SetDword(string path, string name, int value)
        {
            using (var k = Registry.LocalMachine.CreateSubKey(path)) k.SetValue(name, value, RegistryValueKind.DWord);
        }

        public static bool EnableRecovery() { RunTool("reagentc.exe", "/enable"); RunTool("bcdedit.exe", "/set {default} recoveryenabled Yes"); RunTool("bcdedit.exe", "/set {default} bootstatuspolicy DisplayAllFailures"); return true; }
        public static bool DisableRecovery() { RunTool("bcdedit.exe", "/set {default} recoveryenabled No"); return true; }
        public static bool ForceBootToRecovery() { RunTool("reagentc.exe", "/boottore"); RunTool("bcdedit.exe", "/set {default} recoveryenabled Yes"); RunTool("bcdedit.exe", "/set {default} bootstatuspolicy DisplayAllFailures"); return true; }
        public static bool RebootNowToRecovery() { ForceBootToRecovery(); Process.Start(new ProcessStartInfo("shutdown.exe", "/r /o /t 5") { UseShellExecute = false, CreateNoWindow = true }); return true; }
    }
}
