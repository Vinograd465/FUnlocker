using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using FUnlocker.Core;

namespace FUnlocker.Modules
{
    internal class BackupPanel : UserControl
    {
        private RichTextBox log;
        private NumericUpDown driveNum;

        public BackupPanel()
        {
            BackColor = Color.FromArgb(20, 20, 25);

            var title = new Label
            {
                Text = "Бэкапы — MBR, GPT, EFI, LogonUI",
                Font = new Font("Consolas", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(120, 200, 255),
                Dock = DockStyle.Top,
                Height = 40
            };

            var bar = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 200,
                Padding = new Padding(10),
                WrapContents = true
            };

            driveNum = new NumericUpDown
            {
                Minimum = 0,
                Maximum = 15,
                Value = 0,
                Width = 60,
                BackColor = Color.FromArgb(30, 30, 38),
                ForeColor = Color.White
            };

            bar.Controls.Add(new Label { Text = "Drive#:", ForeColor = Color.FromArgb(180, 180, 190), AutoSize = true, Padding = new Padding(0, 6, 0, 0) });
            bar.Controls.Add(driveNum);

            bar.Controls.Add(MakeBtn("Бэкап MBR",          () => Backup("mbr", 512)));
            bar.Controls.Add(MakeBtn("Бэкап GPT (5KB)",    () => Backup("gpt", 5120)));
            bar.Controls.Add(MakeBtn("Бэкап первых 1MB",   () => Backup("first1mb", 1024 * 1024)));
            bar.Controls.Add(MakeBtn("Бэкап LogonUI.exe",  () => BackupLogonUI()));
            bar.Controls.Add(MakeBtn("Бэкап LogonUI.bak",  () => BackupLogonUI2()));
            bar.Controls.Add(MakeBtn("Бэкап LogonUI фон",  () => BackupLogonBg()));
            bar.Controls.Add(MakeBtn("Восст. MBR",         () => Restore("mbr", 512)));
            bar.Controls.Add(MakeBtn("Восст. GPT",         () => Restore("gpt", 5120)));
            bar.Controls.Add(MakeBtn("Восст. LogonUI",     () => RestoreLogonUI()));
            bar.Controls.Add(MakeBtn("Открыть папку бэкапов", () => System.Diagnostics.Process.Start(DiskBackup.BackupDir)));
            bar.Controls.Add(MakeBtn("Очистить log",        () => log.Clear()));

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
            Controls.Add(bar);
            Controls.Add(title);

            Log("Backup directory: " + DiskBackup.BackupDir);
        }

        private Button MakeBtn(string text, Action onClick)
        {
            var b = new Button
            {
                Text = text,
                Width = 230,
                Height = 32,
                BackColor = Color.FromArgb(35, 35, 45),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Margin = new Padding(3)
            };
            b.FlatAppearance.BorderColor = Color.FromArgb(60, 60, 70);
            b.Click += (s, e) => { try { onClick(); } catch (Exception ex) { Log("ERR: " + ex.Message); } };
            return b;
        }

        private void Backup(string name, long size)
        {
            int dn = (int)driveNum.Value;
            string file = Path.Combine(DiskBackup.BackupDir,
                $"{name}_drive{dn}_{DateTime.Now:yyyyMMdd_HHmmss}.bin");

            bool r;
            if (name == "mbr") r = DiskBackup.BackupDriveMBR(dn, file);
            else r = DiskBackup.BackupDisk(file, size);

            Log($"[BACKUP {name} drive{dn}] {(r ? "OK: " : "FAIL: ")}{file}");
        }

        private void Restore(string name, long size)
        {
            using (var d = new OpenFileDialog())
            {
                d.InitialDirectory = DiskBackup.BackupDir;
                d.Filter = "*.bin|*.bin|*.*|*.*";
                if (d.ShowDialog() != DialogResult.OK) return;

                int dn = (int)driveNum.Value;
                var r = MessageBox.Show(
                    $"ВНИМАНИЕ! Записать {d.FileName} на PhysicalDrive{dn}?\n" +
                    "Это перезапишет существующие данные!",
                    "FUnlocker", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (r != DialogResult.Yes) return;

                bool ok = DiskBackup.RestoreDriveMBR(dn, d.FileName);
                Log($"[RESTORE {name}] {(ok ? "OK" : "FAIL")}");
            }
        }

        private void BackupLogonUI()
        {
            string file = Path.Combine(DiskBackup.BackupDir,
                $"LogonUI_{DateTime.Now:yyyyMMdd_HHmmss}.exe");
            bool r = DiskBackup.BackupLogonUI(file);
            Log($"[BACKUP LogonUI] {(r ? "OK: " : "FAIL: ")}{file}");
        }

        private void BackupLogonUI2()
        {
            string file = Path.Combine(DiskBackup.BackupDir,
                $"LogonUI.bak_{DateTime.Now:yyyyMMdd_HHmmss}.exe");
            bool r = DiskBackup.BackupLogonUI(file);
            Log($"[BACKUP LogonUI2] {(r ? "OK: " : "FAIL: ")}{file}");
        }

        private void BackupLogonBg()
        {
            string file = Path.Combine(DiskBackup.BackupDir,
                $"LogonBg_{DateTime.Now:yyyyMMdd_HHmmss}.jpg");
            bool r = DiskBackup.BackupLogonBackground(file);
            Log($"[BACKUP Logon bg] {(r ? "OK: " : "FAIL: ")}{file}");
        }

        private void RestoreLogonUI()
        {
            using (var d = new OpenFileDialog())
            {
                d.InitialDirectory = DiskBackup.BackupDir;
                d.Filter = "*.exe;*.bak_*|*.exe;*.bak_*|*.*|*.*";
                if (d.ShowDialog() != DialogResult.OK) return;
                bool r = DiskBackup.RestoreLogonUI(d.FileName);
                Log($"[RESTORE LogonUI] {(r ? "OK" : "FAIL")}");
            }
        }

        private void Log(string s)
        {
            log.AppendText(s + Environment.NewLine);
            log.ScrollToCaret();
        }
    }
}
