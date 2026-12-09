using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Win32;
using FUnlocker.Core;

namespace FUnlocker.Modules
{
    internal class DashboardPanel : UserControl
    {
        private RichTextBox log;
        private Timer refresh;

        public DashboardPanel()
        {
            BackColor = Color.FromArgb(20, 20, 25);
            ForeColor = Color.White;

            var title = new Label
            {
                Text = "Обзор системы",
                Font = new Font("Consolas", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(120, 200, 255),
                Dock = DockStyle.Top,
                Height = 40
            };

            log = new RichTextBox
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(15, 15, 20),
                ForeColor = Color.FromArgb(200, 200, 210),
                Font = new Font("Consolas", 10F),
                ReadOnly = true,
                BorderStyle = BorderStyle.None
            };

            Controls.Add(log);
            Controls.Add(title);

            RefreshData();
            refresh = new Timer { Interval = 3000 };
            refresh.Tick += (s, e) => RefreshData();
            refresh.Start();
        }

        private void RefreshData()
        {
            if (log.IsDisposed) return;
            log.SuspendLayout();
            log.Clear();

            Append("=== FUnlocker Dashboard ===\n\n", Color.FromArgb(120, 200, 255));

            Append("OS:       ", Color.FromArgb(180, 180, 190));
            Append(GetOsName() + "\n", Color.White);

            Append("Machine:  ", Color.FromArgb(180, 180, 190));
            Append(Environment.MachineName + "  User: " + Environment.UserName + "\n", Color.White);

            Append("x64:      ", Color.FromArgb(180, 180, 190));
            Append(Environment.Is64BitOperatingSystem + "\n", Color.White);

            Append("Process:  ", Color.FromArgb(180, 180, 190));
            Append((IntPtr.Size == 8 ? "x64" : "x86") + "\n\n", Color.White);

            int uac = -1;
            try
            {
                uac = Convert.ToInt32(RegistryHelper.GetValue(
                    @"HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\System", "EnableLUA") ?? -1);
            }
            catch { }

            Append("UAC:      ", Color.FromArgb(180, 180, 190));
            Append(uac == 1 ? "ON\n\n" : uac == 0 ? "OFF\n\n" : "?\n\n",
                uac == 1 ? Color.FromArgb(255, 200, 100) : Color.FromArgb(120, 220, 140));

            Append("=== Critical processes ===\n", Color.FromArgb(120, 200, 255));
            var critNames = new[] { "csrss", "wininit", "winlogon", "services", "lsass", "smss" };
            foreach (var name in critNames)
            {
                foreach (var p in Process.GetProcessesByName(name))
                {
                    bool c = ProcessControl.IsCritical(p.Id);
                    Append($"  {name,-12} pid={p.Id,-6} critical=", Color.FromArgb(180, 180, 190));
                    Append(c + "\n", c ? Color.FromArgb(120, 220, 140) : Color.FromArgb(200, 120, 120));
                }
            }
            Append("\n", Color.White);

            Append("=== Ограничения ===\n", Color.FromArgb(120, 200, 255));
            int found = 0;
            foreach (var r in Restrictions.All)
            {
                if (string.IsNullOrEmpty(r.Name)) continue;
                var v = RegistryHelper.GetValue(r.Hive + "\\" + r.Path, r.Name);
                if (v == null) continue;

                string sval = v.ToString();

                if (r.AllowedValues != null)
                {
                    bool allowed = false;
                    foreach (var av in r.AllowedValues)
                    {
                        if (string.Equals(sval, av, StringComparison.OrdinalIgnoreCase))
                        {
                            allowed = true;
                            break;
                        }
                    }
                    if (allowed) continue;
                }

                bool bad = false;
                if (r.BadValue.HasValue)
                {
                    try { bad = Convert.ToInt32(v) == r.BadValue.Value; }
                    catch { bad = false; }
                }
                else bad = true;

                if (bad)
                {
                    found++;
                    Append("  ! " + r.Description + "\n", Color.FromArgb(255, 180, 100));
                    Append($"      {r.Hive}\\{r.Path}\\{r.Name} = {sval}\n", Color.FromArgb(150, 150, 160));
                }
            }
            if (found == 0)
                Append("  Ограничений не найдено.\n", Color.FromArgb(120, 220, 140));

            log.ResumeLayout();
        }

        private void Append(string s, Color c)
        {
            log.SelectionStart = log.TextLength;
            log.SelectionLength = 0;
            log.SelectionColor = c;
            log.AppendText(s);
        }

        private string GetOsName()
        {
            try
            {
                using (var k = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion"))
                {
                    if (k == null) return "unknown";
                    string name = k.GetValue("ProductName") as string ?? "Windows";
                    string build = k.GetValue("CurrentBuild")?.ToString() ?? "";
                    return $"{name} (build {build})";
                }
            }
            catch { return "Windows"; }
        }
    }
}
