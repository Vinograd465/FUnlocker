using System;
using System.Security.Principal;
using System.Threading;
using System.Windows.Forms;

namespace FUnlocker
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            bool createdNew;
            using (var mutex = new Mutex(true, "FUnlocker_SingleInstance", out createdNew))
            {
                if (!createdNew)
                {
                    MessageBox.Show("FUnlocker уже запущен.", "FUnlocker",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (!IsElevated())
                {
                    MessageBox.Show(
                        "FUnlocker требует прав администратора.\nЗапустите заново от имени администратора.",
                        "FUnlocker", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);

                try { Core.Privileges.EnableAll(); }
                catch (Exception ex)
                {
                    MessageBox.Show("Не удалось поднять привилегии:\n" + ex.Message,
                        "FUnlocker", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                Application.ThreadException += (s, e) =>
                {
                    try { Core.Logging.Log("UNHANDLED: " + e.Exception); } catch { }
                    MessageBox.Show("Необработанная ошибка:\n" + e.Exception.Message,
                        "FUnlocker", MessageBoxButtons.OK, MessageBoxIcon.Error);
                };

                Application.Run(new MainForm());
            }
        }

        private static bool IsElevated()
        {
            using (var identity = WindowsIdentity.GetCurrent())
            {
                var principal = new WindowsPrincipal(identity);
                return principal.IsInRole(WindowsBuiltInRole.Administrator);
            }
        }
    }
}
