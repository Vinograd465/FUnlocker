using System;
using System.Drawing;
using System.Windows.Forms;
using FUnlocker.Core;

namespace FUnlocker.Modules
{
    internal class AutorunsPanel : UserControl
    {
        private ListView list;
        private TextBox filter;

        public AutorunsPanel()
        {
            BackColor = Color.FromArgb(20, 20, 25);

            var top = new Panel { Dock = DockStyle.Top, Height = 70 };

            var title = new Label
            {
                Text = "Автозагрузка — все точки автозапуска",
                Font = new Font("Consolas", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(120, 200, 255),
                Dock = DockStyle.Top,
                Height = 32
            };

            var bar = new FlowLayoutPanel { Dock = DockStyle.Fill };

            filter = new TextBox { Width = 200, BackColor = Color.FromArgb(30, 30, 38), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            filter.TextChanged += (s, e) => RefreshData();

            bar.Controls.Add(new Label { Text = "Фильтр: ", ForeColor = Color.FromArgb(180, 180, 190), AutoSize = true, Padding = new Padding(0, 6, 0, 0) });
            bar.Controls.Add(filter);
            bar.Controls.Add(MakeBtn("Обновить", () => RefreshData()));
            bar.Controls.Add(MakeBtn("Удалить запись", () => DeleteSelected()));
            bar.Controls.Add(MakeBtn("Открыть папку файла", () => OpenContaining()));
            bar.Controls.Add(MakeBtn("Открыть regedit", () => OpenRegedit()));

            top.Controls.Add(bar);
            top.Controls.Add(title);

            list = new ListView
            {
                Dock = DockStyle.Fill,
                View = View.Details,
                FullRowSelect = true,
                BackColor = Color.FromArgb(15, 15, 20),
                ForeColor = Color.White,
                Font = new Font("Consolas", 9F),
                BorderStyle = BorderStyle.None
            };
            list.Columns.Add("Источник", 220);
            list.Columns.Add("Имя", 200);
            list.Columns.Add("Значение", 600);
            list.Columns.Add("Существует", 90);
            list.Columns.Add("Тип", 80);

            Controls.Add(list);
            Controls.Add(top);

            RefreshData();
        }

        private Button MakeBtn(string text, Action onClick)
        {
            var b = new Button
            {
                Text = text,
                AutoSize = true,
                BackColor = Color.FromArgb(35, 35, 45),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Margin = new Padding(3)
            };
            b.FlatAppearance.BorderColor = Color.FromArgb(60, 60, 70);
            b.Click += (s, ev) => { try { onClick(); } catch (Exception ex) { MessageBox.Show(ex.Message); } };
            return b;
        }

        private void RefreshData()
        {
            if (list.IsDisposed) return;
            string f = filter?.Text?.ToLowerInvariant() ?? "";

            list.BeginUpdate();
            list.Items.Clear();

            var entries = AutorunScanner.Scan();
            foreach (var en in entries)
            {
                if (f.Length > 0 &&
                    !(en.Name.ToLowerInvariant().Contains(f) ||
                      en.Value.ToLowerInvariant().Contains(f) ||
                      en.Source.ToLowerInvariant().Contains(f))) continue;

                var it = new ListViewItem(en.Source);
                it.SubItems.Add(en.Name);
                it.SubItems.Add(en.Value ?? "");
                it.SubItems.Add(en.Exists ? "да" : "нет");
                it.SubItems.Add(en.Type);
                it.Tag = en;
                if (!en.Exists) it.ForeColor = Color.FromArgb(200, 120, 120);
                else it.ForeColor = Color.White;
                list.Items.Add(it);
            }
            list.EndUpdate();
        }

        private void DeleteSelected()
        {
            if (list.SelectedItems.Count == 0) return;
            var entry = list.SelectedItems[0].Tag as AutorunEntry;
            if (entry == null) return;

            var r = MessageBox.Show($"Удалить запись?\n\n{entry.Source}\n{entry.Name} = {entry.Value}",
                "FUnlocker", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (r != DialogResult.Yes) return;

            if (entry.Type == "Registry")
            {
                if (string.IsNullOrEmpty(entry.Name))
                    RegistryHelper.DeleteKey(entry.Hive + "\\" + entry.Path);
                else
                    RegistryHelper.DeleteValue(entry.Hive + "\\" + entry.Path, entry.Name);
            }
            else if (entry.Type == "File")
            {
                try { if (System.IO.File.Exists(entry.Value)) System.IO.File.Delete(entry.Value); }
                catch { }
            }
            else if (entry.Type == "Task")
            {
                RecoveryControl.RunCmd($"schtasks /Delete /TN \"{entry.Name}\" /F");
            }
            else if (entry.Type == "Service")
            {
                ServiceControl.Delete(entry.Name);
            }

            RefreshData();
        }

        private void OpenContaining()
        {
            if (list.SelectedItems.Count == 0) return;
            var entry = list.SelectedItems[0].Tag as AutorunEntry;
            if (entry == null) return;
            string p = entry.Value;
            if (string.IsNullOrEmpty(p)) return;
            try
            {
                if (p.StartsWith("\""))
                {
                    int end = p.IndexOf('"', 1);
                    if (end > 0) p = p.Substring(1, end - 1);
                }
                else
                {
                    int sp = p.IndexOf(' ');
                    if (sp > 0 && (p.Contains("\\") || p.Contains("/"))) p = p.Substring(0, sp);
                }

                if (System.IO.File.Exists(p))
                    System.Diagnostics.Process.Start("explorer.exe", "/select,\"" + p + "\"");
                else
                    MessageBox.Show("Файл не найден: " + p);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void OpenRegedit()
        {
            if (list.SelectedItems.Count == 0) return;
            var entry = list.SelectedItems[0].Tag as AutorunEntry;
            if (entry == null || entry.Type != "Registry") return;
            try
            {
                System.Diagnostics.Process.Start("regedit.exe");
                MessageBox.Show("Открыт regedit. Перейди в:\n" + entry.Hive + "\\" + entry.Path);
            }
            catch { }
        }
    }
}
