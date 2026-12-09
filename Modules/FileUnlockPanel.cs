using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using FUnlocker.Core;

namespace FUnlocker.Modules
{
    internal class FileUnlockPanel : UserControl
    {
        private TextBox path;
        private CheckBox recursive;
        private RichTextBox log;

        public FileUnlockPanel()
        {
            BackColor = Color.FromArgb(20, 20, 25);

            var title = new Label
            {
                Text = "Файлы — снятие атрибутов, ownership, ACL",
                Font = new Font("Consolas", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(120, 200, 255),
                Dock = DockStyle.Top,
                Height = 40
            };

            var bar = new Panel { Dock = DockStyle.Top, Height = 90 };

            var l = new Label
            {
                Text = "Путь:",
                Location = new Point(10, 10),
                AutoSize = true,
                ForeColor = Color.FromArgb(180, 180, 190)
            };

            path = new TextBox
            {
                Location = new Point(70, 8),
                Width = 700,
                BackColor = Color.FromArgb(30, 30, 38),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var pick = new Button
            {
                Text = "…",
                Location = new Point(780, 6),
                Width = 40,
                BackColor = Color.FromArgb(35, 35, 45),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            pick.Click += (s, e) => PickFile();

            recursive = new CheckBox
            {
                Text = "рекурсивно",
                Location = new Point(830, 8),
                AutoSize = true,
                ForeColor = Color.White
            };

            int bx = 10;
            var b1 = MakeBtn("Снять атрибуты", ref bx, () => Act(() => FileUnlocker.ClearAttributes(path.Text)));
            var b2 = MakeBtn("Take Ownership", ref bx, () => Act(() => FileUnlocker.TakeOwnership(path.Text, recursive.Checked)));
            var b3 = MakeBtn("Grant Full Control", ref bx, () => Act(() => FileUnlocker.GrantFullControl(path.Text, recursive.Checked)));
            var b4 = MakeBtn("Unblock (Zone)", ref bx, () => Act(() => FileUnlocker.UnlockFile(path.Text)));
            var b5 = MakeBtn("Удалить файл", ref bx, () => Act(() => FileUnlocker.DeleteForcefully(path.Text)));
            var b6 = MakeBtn("Полный unlock", ref bx, () => Act(FullUnlock));

            bar.Controls.Add(l);
            bar.Controls.Add(path);
            bar.Controls.Add(pick);
            bar.Controls.Add(recursive);
            bar.Controls.Add(b1);
            bar.Controls.Add(b2);
            bar.Controls.Add(b3);
            bar.Controls.Add(b4);
            bar.Controls.Add(b5);
            bar.Controls.Add(b6);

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
        }

        private Button MakeBtn(string text, ref int x, Action onClick)
        {
            var b = new Button
            {
                Text = text,
                Location = new Point(x, 45),
                Width = 160,
                Height = 30,
                BackColor = Color.FromArgb(35, 35, 45),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            b.FlatAppearance.BorderColor = Color.FromArgb(60, 60, 70);
            b.Click += (s, e) => { try { onClick(); } catch (Exception ex) { Log("ERR: " + ex.Message); } };
            x += 165;
            return b;
        }

        private void PickFile()
        {
            using (var d = new OpenFileDialog())
            {
                d.CheckFileExists = false;
                d.CheckPathExists = true;
                d.FileName = "Выбери файл или папку (можно ввести вручную)";
                if (d.ShowDialog() == DialogResult.OK) path.Text = d.FileName;
            }
        }

        private bool FullUnlock()
{
    string p = path.Text;
    Log("FullUnlock: " + p);
    bool ok = true;
    ok &= FileUnlocker.ClearAttributes(p);          Log("  ClearAttributes: " + ok);
    ok &= FileUnlocker.TakeOwnership(p, recursive.Checked); Log("  TakeOwnership:   " + ok);
    ok &= FileUnlocker.GrantFullControl(p, recursive.Checked); Log("  GrantFullControl:" + ok);
    FileUnlocker.UnlockFile(p);                     Log("  Unblock(Zone):   OK");
    Log("  Done.");
    return ok;
}

        private void Act(Func<bool> f)
        {
            bool r = f();
            Log((r ? "OK: " : "FAIL: ") + path.Text);
        }

        private void Log(string s)
        {
            log.AppendText(s + Environment.NewLine);
            log.ScrollToCaret();
        }
    }
}
