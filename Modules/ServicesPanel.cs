using System;
using System.Drawing;
using System.ServiceProcess;
using System.Windows.Forms;
using FUnlocker.Core;

namespace FUnlocker.Modules
{
    internal class ServicesPanel : UserControl
    {
        private ListView list;
        private TextBox filter;
        private Timer refresh;

        public ServicesPanel()
        {
            BackColor = Color.FromArgb(20, 20, 25);

            var top = new Panel { Dock = DockStyle.Top, Height = 70 };

            var title = new Label
            {
                Text = "Службы",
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
            bar.Controls.Add(MakeBtn("Старт", () => ActionOnSelected(n => ServiceControl.Start(n))));
            bar.Controls.Add(MakeBtn("Стоп", () => ActionOnSelected(n => ServiceControl.Stop(n))));
            bar.Controls.Add(MakeBtn("Рестарт", () => ActionOnSelected(n => ServiceControl.Restart(n))));
            bar.Controls.Add(MakeBtn("Авто", () => ActionOnSelected(n => ServiceControl.SetStartMode(n, "auto"))));
            bar.Controls.Add(MakeBtn("Вручную", () => ActionOnSelected(n => ServiceControl.SetStartMode(n, "demand"))));
            bar.Controls.Add(MakeBtn("Отключить", () => ActionOnSelected(n => ServiceControl.SetStartMode(n, "disabled"))));
            bar.Controls.Add(MakeBtn("Удалить", () => ActionOnSelected(n => ServiceControl.Delete(n))));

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
            list.Columns.Add("Имя", 220);
            list.Columns.Add("Отображаемое имя", 320);
            list.Columns.Add("Статус", 120);
            list.Columns.Add("StartMode", 120);

            Controls.Add(list);
            Controls.Add(top);

            RefreshData();
            refresh = new Timer { Interval = 10000 };
            refresh.Tick += (s, e) => { if (!IsDisposed) RefreshData(); };
            refresh.Start();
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
            b.Click += (s, e) => { try { onClick(); } catch (Exception ex) { MessageBox.Show(ex.Message); } };
            return b;
        }

        private void ActionOnSelected(Action<string> act)
        {
            if (list.SelectedItems.Count == 0) return;
            string name = list.SelectedItems[0].SubItems[0].Text;
            act(name);
            RefreshData();
        }

        private void RefreshData()
        {
            if (list.IsDisposed) return;
            string f = filter?.Text?.ToLowerInvariant() ?? "";

            list.BeginUpdate();
            list.Items.Clear();
            try
            {
                foreach (var s in ServiceController.GetServices())
                {
                    if (f.Length > 0 && !s.ServiceName.ToLowerInvariant().Contains(f)
                        && !(s.DisplayName.ToLowerInvariant().Contains(f))) continue;

                    var it = new ListViewItem(s.ServiceName);
                    it.SubItems.Add(s.DisplayName);
                    string status = "";
                    try { status = s.Status.ToString(); } catch { }
                    it.SubItems.Add(status);
                    string mode = "";
                    try
                    {
                        var psi = new System.Diagnostics.ProcessStartInfo("sc.exe", $"qc \"{s.ServiceName}\"")
                        {
                            UseShellExecute = false,
                            CreateNoWindow = true,
                            RedirectStandardOutput = true
                        };
                        using (var p = System.Diagnostics.Process.Start(psi))
                        {
                            string outp = p.StandardOutput.ReadToEnd();
                            p.WaitForExit();
                            foreach (var line in outp.Split('\n'))
                                if (line.Trim().StartsWith("START_TYPE")) { mode = line.Trim().Substring(11).Trim(); break; }
                        }
                    }
                    catch { }
                    it.SubItems.Add(mode);
                    list.Items.Add(it);
                }
            }
            catch { }
            list.EndUpdate();
        }
    }
}
