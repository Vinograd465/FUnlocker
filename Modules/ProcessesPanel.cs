using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using FUnlocker.Core;

namespace FUnlocker.Modules
{
    internal class ProcessesPanel : UserControl
    {
        private ListView list;
        private Timer refresh;
        private TextBox filter;
        private TextBox runPath;
        private CheckBox runAsAdmin;
        private CheckBox highlightSuspicious;

        public ProcessesPanel()
        {
            BackColor = Color.FromArgb(20, 20, 25);

            var top = new Panel { Dock = DockStyle.Top, Height = 160, BackColor = Color.FromArgb(20, 20, 25) };

            var title = new Label
            {
                Text = "Процессы",
                Font = new Font("Consolas", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(120, 200, 255),
                Dock = DockStyle.Top,
                Height = 32
            };

            // ---- строка 1: фильтр + операции ----
            var bar1 = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 38, WrapContents = false };

            filter = new TextBox
            {
                Width = 180,
                BackColor = Color.FromArgb(30, 30, 38),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            filter.TextChanged += (s, e) => RefreshData();

            highlightSuspicious = new CheckBox
            {
                Text = "подсвечивать подозрительные",
                ForeColor = Color.White,
                AutoSize = true,
                Checked = true,
                Padding = new Padding(8, 6, 0, 0)
            };
            highlightSuspicious.CheckedChanged += (s, e) => RefreshData();

            bar1.Controls.Add(new Label { Text = "Фильтр: ", ForeColor = Color.FromArgb(180, 180, 190), AutoSize = true, Padding = new Padding(0, 6, 0, 0) });
            bar1.Controls.Add(filter);
            bar1.Controls.Add(highlightSuspicious);
            bar1.Controls.Add(MakeBtn("Обновить", () => RefreshData()));
            bar1.Controls.Add(MakeBtn("Завершить", () => ActionOnSelected(p => ProcessControl.Kill(p.Id))));
            bar1.Controls.Add(MakeBtn("Завершить дерево", () => ActionOnSelected(p => ProcessControl.KillTree(p.Id))));
            bar1.Controls.Add(MakeBtn("Заморозить", () => ActionOnSelected(p => ProcessControl.Suspend(p.Id))));
            bar1.Controls.Add(MakeBtn("Разморозить", () => ActionOnSelected(p => ProcessControl.Resume(p.Id))));
            bar1.Controls.Add(MakeBtn("Сделать критичным", () => ActionOnSelected(p => SetCriticalLogged(p, true))));
            bar1.Controls.Add(MakeBtn("Снять критичность", () => ActionOnSelected(p => SetCriticalLogged(p, false))));

            // ---- строка 2: запуск нового процесса ----
            var bar2 = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 38, WrapContents = false };

            runPath = new TextBox
            {
                Width = 460,
                BackColor = Color.FromArgb(30, 30, 38),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Text = @"C:\Windows\System32\notepad.exe"
            };
            runPath.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    RunNewProcess(runAsAdmin.Checked);
                }
            };

            runAsAdmin = new CheckBox
            {
                Text = "от админа",
                ForeColor = Color.White,
                AutoSize = true,
                Checked = false,
                Padding = new Padding(8, 6, 0, 0)
            };

            bar2.Controls.Add(new Label { Text = "Запуск: ", ForeColor = Color.FromArgb(180, 180, 190), AutoSize = true, Padding = new Padding(0, 6, 0, 0) });
            bar2.Controls.Add(runPath);
            bar2.Controls.Add(runAsAdmin);
            bar2.Controls.Add(MakeBtn("Открыть…", () => PickAndRun()));
            bar2.Controls.Add(MakeBtn("Запустить", () => RunNewProcess(false)));
            bar2.Controls.Add(MakeBtn("Запустить от админа", () => RunNewProcess(true)));

            // ---- строка 3: быстрые действия с системой ----
            var bar3 = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 38, WrapContents = false };
            bar3.Controls.Add(MakeBtn("Запустить explorer", () => StartSystem("explorer.exe")));
            bar3.Controls.Add(MakeBtn("Запустить cmd", () => StartSystem("cmd.exe")));
            bar3.Controls.Add(MakeBtn("Убить все подозрительные", () => KillAllSuspicious()));
            bar3.Controls.Add(MakeBtn("Свойства процесса", () => ShowProperties()));
            bar3.Controls.Add(MakeBtn("Обновить приоритет", () => ActionOnSelected(p => ProcessControl.SetPriority(p.Id, ProcessPriorityClass.Normal))));

            top.Controls.Add(bar1);
            top.Controls.Add(bar2);
            top.Controls.Add(bar3);
            top.Controls.Add(title);

            // ---- ListView ----
            list = new ListView
            {
                Dock = DockStyle.Fill,
                View = View.Details,
                FullRowSelect = true,
                GridLines = false,
                BackColor = Color.FromArgb(15, 15, 20),
                ForeColor = Color.White,
                Font = new Font("Consolas", 9F),
                BorderStyle = BorderStyle.None
            };
            list.Columns.Add("PID", 65);
            list.Columns.Add("PPID", 65);
            list.Columns.Add("Имя", 180);
            list.Columns.Add("Крит.", 50);
            list.Columns.Add("Память MB", 80);
            list.Columns.Add("Потоки", 60);
            list.Columns.Add("Подозр.", 200);
            list.Columns.Add("Путь", 500);
            list.DoubleClick += (s, e) => ShowProperties();

            Controls.Add(list);
            Controls.Add(top);

            RefreshData();
            refresh = new Timer { Interval = 5000 };
            refresh.Tick += (s, e) => { if (!IsDisposed) RefreshData(); };
            refresh.Start();
        }

        // ================= UI HELPERS =================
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
            b.Click += (s, e) =>
            {
                try { onClick(); }
                catch (Exception ex)
                {
                    Logging.Log("[ProcessesPanel] error: " + ex.Message);
                    MessageBox.Show(ex.Message, "FUnlocker",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
            return b;
        }

        private void ActionOnSelected(Action<Process> act)
        {
            if (list.SelectedItems.Count == 0) return;
            int pid;
            if (!int.TryParse(list.SelectedItems[0].SubItems[0].Text, out pid)) return;
            try
            {
                var p = Process.GetProcessById(pid);
                act(p);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private int GetSelectedPid()
        {
            if (list.SelectedItems.Count == 0) return -1;
            int pid;
            if (!int.TryParse(list.SelectedItems[0].SubItems[0].Text, out pid)) return -1;
            return pid;
        }

        // ================= CRITICAL =================
        private void SetCriticalLogged(Process p, bool critical)
        {
            try
            {
                bool r = ProcessControl.SetCritical(p.Id, critical);
                Logging.Log($"[CRIT] set={critical} pid={p.Id} name={p.ProcessName} result={r}");
                if (!r)
                    MessageBox.Show(
                        $"Не удалось {(critical ? "поставить" : "снять")} критичность:\n" +
                        $"{p.ProcessName} (pid={p.Id})\n\n" +
                        "Возможно, процесс защищён (PPL) или не имеет прав на изменение.",
                        "FUnlocker", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                RefreshData();
            }
            catch (Exception ex)
            {
                Logging.Log("[CRIT] error: " + ex.Message);
            }
        }

        // ================= KILL ALL SUSPICIOUS =================
        private void KillAllSuspicious()
        {
            var procs = Process.GetProcesses();
            var suspicious = new List<(int pid, string name, string reason)>();

            foreach (var p in procs)
            {
                try
                {
                    string path = ProcessControl.GetProcessPath(p.Id);
                    string reason = ProcessControl.IsSuspicious(p.Id, p.ProcessName, path);
                    if (reason != null)
                        suspicious.Add((p.Id, p.ProcessName, reason));
                }
                catch { }
            }

            if (suspicious.Count == 0)
            {
                MessageBox.Show("Подозрительных процессов не найдено.",
                    "FUnlocker", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var msg = "Найдены подозрительные процессы:\n\n";
            foreach (var s in suspicious)
                msg += $"  {s.name} (pid={s.pid}) — {s.reason}\n";
            msg += "\nЗавершить их все?";

            var r = MessageBox.Show(msg, "FUnlocker",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (r != DialogResult.Yes) return;

            int killed = 0, failed = 0;
            foreach (var s in suspicious)
            {
                if (ProcessControl.Kill(s.pid)) killed++;
                else failed++;
            }

            Logging.Log($"[KILL-ALL-SUSP] killed={killed} failed={failed} total={suspicious.Count}");
            MessageBox.Show($"Завершено: {killed}\nНе удалось: {failed}",
                "FUnlocker", MessageBoxButtons.OK, MessageBoxIcon.Information);
            RefreshData();
        }

        // ================= PROPERTIES =================
        private void ShowProperties()
        {
            int pid = GetSelectedPid();
            if (pid < 0) return;

            try
            {
                var p = Process.GetProcessById(pid);
                string path = ProcessControl.GetProcessPath(pid);
                bool crit = ProcessControl.IsCritical(pid);
                int ppid = ProcessControl.GetParentProcessIdFast(pid);
                string reason = ProcessControl.IsSuspicious(pid, p.ProcessName, path);

                long memMB = -1;
                try { memMB = p.WorkingSet64 / 1024 / 1024; } catch { }
                int threads = -1;
                try { threads = p.Threads.Count; } catch { }
                DateTime startTime = DateTime.MinValue;
                try { startTime = p.StartTime; } catch { }

                string parentName = "?";
                try { parentName = Process.GetProcessById(ppid).ProcessName; } catch { }

                string info =
                    $"PID:          {p.Id}\n" +
                    $"Имя:          {p.ProcessName}\n" +
                    $"PPID:         {ppid} ({parentName})\n" +
                    $"Путь:         {(string.IsNullOrEmpty(path) ? "(access denied)" : path)}\n" +
                    $"Критичный:    {crit}\n" +
                    $"Память:       {memMB} MB\n" +
                    $"Потоков:      {threads}\n" +
                    $"Запущен:      {(startTime == DateTime.MinValue ? "?" : startTime.ToString("yyyy-MM-dd HH:mm:ss"))}\n" +
                    (reason != null ? $"\n⚠ Подозрительный: {reason}\n" : "");

                MessageBox.Show(info, "Свойства процесса",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "FUnlocker",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================= RUN NEW PROCESS =================
        private void PickAndRun()
        {
            using (var d = new OpenFileDialog())
            {
                d.Filter = "Программы|*.exe;*.bat;*.cmd;*.ps1;*.vbs;*.msc;*.com|Все файлы|*.*";
                d.InitialDirectory = Environment.SystemDirectory;
                d.Title = "Выбрать файл для запуска";
                if (d.ShowDialog() == DialogResult.OK)
                {
                    runPath.Text = d.FileName;
                    RunNewProcess(runAsAdmin.Checked);
                }
            }
        }

        private void RunNewProcess(bool asAdmin)
        {
            string raw = runPath.Text?.Trim();
            if (string.IsNullOrEmpty(raw))
            {
                MessageBox.Show("Укажите путь к файлу или выберите через «Открыть…»",
                    "FUnlocker", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string exe = raw, args = "";
            if (raw.StartsWith("\""))
            {
                int end = raw.IndexOf('"', 1);
                if (end > 0)
                {
                    exe = raw.Substring(1, end - 1);
                    args = raw.Substring(end + 1).Trim();
                }
            }
            else
            {
                int sp = raw.IndexOf(' ');
                if (sp > 0)
                {
                    string first = raw.Substring(0, sp);
                    if (LooksLikeExecutable(first))
                    {
                        exe = first;
                        args = raw.Substring(sp + 1).Trim();
                    }
                }
            }

            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = exe,
                    Arguments = args,
                    WorkingDirectory = System.IO.Path.GetDirectoryName(exe) ?? Environment.SystemDirectory
                };

                bool wantAdmin = asAdmin || runAsAdmin.Checked;
                if (wantAdmin)
                {
                    psi.UseShellExecute = true;
                    psi.Verb = "runas";
                }
                else
                {
                    psi.UseShellExecute = false;
                }

                var p = Process.Start(psi);
                Logging.Log($"[RUN] admin={wantAdmin} pid={p?.Id} path={exe} args={args}");
            }
            catch (System.ComponentModel.Win32Exception wex) when (wex.NativeErrorCode == 1223)
            {
                Logging.Log("[RUN] UAC cancelled by user");
                MessageBox.Show("Запуск отменён пользователем (UAC).",
                    "FUnlocker", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                Logging.Log("[RUN] error: " + ex.Message);
                MessageBox.Show("Не удалось запустить:\n" + ex.Message,
                    "FUnlocker", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static bool LooksLikeExecutable(string s)
        {
            if (string.IsNullOrEmpty(s)) return false;
            string l = s.ToLowerInvariant();
            return l.EndsWith(".exe") || l.EndsWith(".bat") || l.EndsWith(".cmd")
                || l.EndsWith(".com") || l.EndsWith(".msc") || l.EndsWith(".ps1")
                || l.EndsWith(".vbs");
        }

        private void StartSystem(string exeName)
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = exeName,
                    UseShellExecute = false
                });
                Logging.Log("[RUN] system: " + exeName);
            }
            catch (Exception ex)
            {
                Logging.Log("[RUN] system error: " + ex.Message);
                MessageBox.Show("Не удалось запустить " + exeName + ":\n" + ex.Message,
                    "FUnlocker", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================= REFRESH =================
        private void RefreshData()
        {
            if (list.IsDisposed) return;
            string f = filter?.Text?.ToLowerInvariant() ?? "";
            int selPid = -1;
            if (list.SelectedItems.Count > 0)
                int.TryParse(list.SelectedItems[0].SubItems[0].Text, out selPid);

            bool doHighlight = highlightSuspicious?.Checked ?? true;

            list.BeginUpdate();
            list.Items.Clear();

            foreach (var p in Process.GetProcesses())
            {
                try
                {
                    string name = p.ProcessName;
                    if (f.Length > 0 && !name.ToLowerInvariant().Contains(f)) continue;

                    bool crit = ProcessControl.IsCritical(p.Id);

                    long mem = -1;
                    try { mem = p.WorkingSet64 / 1024 / 1024; } catch { }
                    int threads = -1;
                    try { threads = p.Threads.Count; } catch { }

                    string path = ProcessControl.GetProcessPath(p.Id);

                    int ppid = ProcessControl.GetParentProcessIdFast(p.Id);

                    string suspicious = doHighlight
                        ? ProcessControl.IsSuspicious(p.Id, name, path)
                        : null;

                    var item = new ListViewItem(p.Id.ToString());
                    item.SubItems.Add(ppid.ToString());
                    item.SubItems.Add(name);
                    item.SubItems.Add(crit ? "YES" : "");
                    item.SubItems.Add(mem.ToString());
                    item.SubItems.Add(threads.ToString());
                    item.SubItems.Add(suspicious ?? "");
                    item.SubItems.Add(path ?? "");

                    // раскраска
                    if (suspicious != null)
                        item.BackColor = Color.FromArgb(60, 20, 20);
                    else if (crit)
                        item.ForeColor = Color.FromArgb(255, 200, 100);

                    if (p.Id == selPid) item.Selected = true;

                    list.Items.Add(item);
                }
                catch { }
            }
            list.EndUpdate();
        }
    }
}
