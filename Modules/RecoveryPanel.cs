using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using FUnlocker.Core;

namespace FUnlocker.Modules
{
    internal class RecoveryPanel : UserControl
    {
        private readonly RichTextBox log;
        private readonly TextBox windowsPath;
        private readonly Label environment;

        private static readonly Color Back = Color.FromArgb(17, 21, 29);
        private static readonly Color Surface = Color.FromArgb(27, 33, 44);
        private static readonly Color Accent = Color.FromArgb(76, 155, 220);

        public RecoveryPanel()
        {
            BackColor = Back;
            Dock = DockStyle.Fill;
            AutoScroll = true;

            var header = new Panel { Dock = DockStyle.Top, Height = 86, BackColor = Back, Padding = new Padding(18, 12, 18, 8) };
            var title = new Label { Text = "Центр восстановления", Font = new Font("Segoe UI Semibold", 18F), ForeColor = Color.White, Dock = DockStyle.Top, Height = 34 };
            environment = new Label { Text = RecoveryControl.EnvironmentSummary(), Font = new Font("Segoe UI", 9F), ForeColor = Color.FromArgb(155, 171, 192), Dock = DockStyle.Fill };
            header.Controls.Add(environment); header.Controls.Add(title);

            var content = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true, Padding = new Padding(14), BackColor = Back };
            content.Controls.Add(Section("ОБСЛУЖИВАНИЕ ТЕКУЩЕЙ СИСТЕМЫ",
                MakeBtn("Проверка SFC", () => Write("SFC", RecoveryControl.RunSfcScan())),
                MakeBtn("DISM: восстановить хранилище", () => Write("DISM", RecoveryControl.RunDism())),
                MakeBtn("DISM: анализ состояния", () => Write("DISM ScanHealth", RecoveryControl.RunDismScan())),
                MakeBtn("Проверить диск (без исправлений)", () => Write("CHKDSK", RecoveryControl.RunChkDsk())),
                MakeBtn("CHKDSK /f /r", () => { if (MessageBox.Show("Проверка с исправлением ошибок может занять много времени и потребовать перезагрузки.", "CHKDSK", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes) Write("CHKDSK /f /r", RecoveryControl.RunChkDskRepair()); })));

            var offline = new Panel { Width = 900, Height = 132, BackColor = Surface, Padding = new Padding(14), Margin = new Padding(4, 4, 4, 10) };
            offline.Controls.Add(new Label { Text = "ВОССТАНОВЛЕНИЕ WINDOWS ОФЛАЙН (В ТОМ ЧИСЛЕ ИЗ WINRE)", ForeColor = Accent, Font = new Font("Segoe UI Semibold", 9F), Dock = DockStyle.Top, Height = 24 });
            windowsPath = new TextBox { Text = RecoveryControl.FindWindowsInstallations().Select(x => x + "\\Windows").FirstOrDefault() ?? "D:\\Windows", Width = 280, BackColor = Color.FromArgb(15, 19, 26), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 10F), Location = new Point(14, 42) };
            offline.Controls.Add(windowsPath);
            offline.Controls.Add(MakeBtn("Найти Windows", () => { var found = RecoveryControl.FindWindowsInstallations(); Write("Поиск Windows", found.Length == 0 ? "Установки Windows не найдены." : string.Join(Environment.NewLine, found.Select(x => x + "\\Windows"))); if (found.Length > 0) windowsPath.Text = found[0] + "\\Windows"; }, 130, 31, new Point(306, 39)));
            offline.Controls.Add(MakeBtn("Offline SFC", () => Write("Offline SFC", RecoveryControl.RunOfflineSfc(windowsPath.Text)), 120, 31, new Point(14, 82)));
            offline.Controls.Add(MakeBtn("Offline DISM", () => Write("Offline DISM", RecoveryControl.RunOfflineDism(windowsPath.Text)), 120, 31, new Point(144, 82)));
            offline.Controls.Add(MakeBtn("Восстановить кэш шрифтов", () => Write("Кэш шрифтов", RecoveryControl.RepairFontCache()), 205, 31, new Point(274, 82)));
            content.Controls.Add(offline);

            content.Controls.Add(Section("ЗАЩИТА ОТ СБОЕВ ЗАГРУЗКИ / BSOD",
                MakeBtn("Состояние защиты", () => Write("AntiBSOD — статус", RecoveryControl.AntiBsodStatus())),
                MakeBtn("Включить усиление защиты", () => { if (MessageBox.Show("Включить HVCI (Memory Integrity) и блок-лист уязвимых драйверов? Несовместимый драйвер может перестать загружаться. Изменения применяются после перезагрузки.", "AntiBSOD", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes) Write("AntiBSOD", RecoveryControl.EnableAntiBsodHardening()); }),
                MakeBtn("Отключить усиление", () => { if (MessageBox.Show("Отключить параметры усиления защиты ядра?", "AntiBSOD", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes) Write("AntiBSOD", RecoveryControl.DisableAntiBsodHardening()); })));

            content.Controls.Add(Section("СРЕДА ВОССТАНОВЛЕНИЯ И ЗАГРУЗКА",
                MakeBtn("reagentc /info", () => Write("WinRE", RecoveryControl.ReagentInfo())),
                MakeBtn("bcdedit /enum all", () => Write("BCD", RecoveryControl.BcdInfo())),
                MakeBtn("Включить WinRE", () => { RecoveryControl.EnableRecovery(); Write("WinRE", "Команды включения WinRE выполнены."); }),
                MakeBtn("Выключить WinRE", () => { RecoveryControl.DisableRecovery(); Write("WinRE", "Команда отключения WinRE выполнена."); }),
                MakeBtn("Подготовить загрузку в WinRE", () => { RecoveryControl.ForceBootToRecovery(); Write("WinRE", "Подготовка выполнена. Перезагрузите компьютер."); }),
                MakeBtn("Перезагрузить в WinRE", () => { if (MessageBox.Show("Компьютер будет перезагружен через 5 секунд.", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes) RecoveryControl.RebootNowToRecovery(); }),
                MakeBtn("Создать точку восстановления", () => Write("Точка восстановления", RecoveryControl.EnableRestoreProtection())),
                MakeBtn("Bootrec: поиск Windows", () => Write("Bootrec", RecoveryControl.RunBootRec())),
                MakeBtn("Bootrec: восстановить загрузку", () => { if (MessageBox.Show("Выполнить bootrec /fixmbr, /fixboot и /rebuildbcd? Это изменит загрузочные данные.", "Bootrec", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes) Write("Bootrec repair", RecoveryControl.RunBootRecRepair()); }),
                MakeBtn("Открыть System Restore", () => Write("System Restore", RecoveryControl.RunTool("rstrui.exe", "", 30000))),
                MakeBtn("Очистить журнал", () => log.Clear())));

            var note = new Label { Text = "Примечание: AntiBSOD включает защитные политики Windows (HVCI и блок-лист драйверов). Он снижает риск эксплуатации уязвимых драйверов, но не может перехватить bugcheck, который уже вызвал код с привилегиями ядра. Для восстановления системных шрифтов используйте SFC/DISM: они возвращают защищённые файлы из хранилища компонентов.", Width = 900, Height = 54, ForeColor = Color.FromArgb(150, 164, 183), Font = new Font("Segoe UI", 8.5F), Margin = new Padding(6, 0, 6, 10) };
            content.Controls.Add(note);

            log = new RichTextBox { Dock = DockStyle.Fill, BackColor = Color.FromArgb(11, 15, 21), ForeColor = Color.FromArgb(205, 218, 232), Font = new Font("Consolas", 9F), ReadOnly = true, BorderStyle = BorderStyle.None, DetectUrls = false };
            var logHost = new Panel { Dock = DockStyle.Bottom, Height = 190, Padding = new Padding(14, 8, 14, 12), BackColor = Back };
            var logTitle = new Label { Text = "ЖУРНАЛ ОПЕРАЦИЙ", ForeColor = Accent, Font = new Font("Segoe UI Semibold", 9F), Dock = DockStyle.Top, Height = 22 };
            logHost.Controls.Add(log); logHost.Controls.Add(logTitle);
            Controls.Add(content); Controls.Add(logHost); Controls.Add(header);
            Write("Готово", RecoveryControl.EnvironmentSummary());
        }

        private Panel Section(string caption, params Button[] buttons)
        {
            var panel = new Panel { Width = 900, Height = 82 + ((buttons.Length + 3) / 4) * 42, BackColor = Surface, Padding = new Padding(14), Margin = new Padding(4, 4, 4, 10) };
            panel.Controls.Add(new Label { Text = caption, ForeColor = Accent, Font = new Font("Segoe UI Semibold", 9F), Dock = DockStyle.Top, Height = 24 });
            var flow = new FlowLayoutPanel { Dock = DockStyle.Fill, BackColor = Surface, WrapContents = true, FlowDirection = FlowDirection.LeftToRight, Padding = new Padding(0, 5, 0, 0) };
            flow.Controls.AddRange(buttons); panel.Controls.Add(flow); return panel;
        }

        private Button MakeBtn(string text, Action action, int width = 205, int height = 32, Point? location = null)
        {
            var b = new Button { Text = text, Width = width, Height = height, BackColor = Color.FromArgb(39, 51, 67), ForeColor = Color.FromArgb(235, 242, 250), FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8.5F), Margin = new Padding(3), Cursor = Cursors.Hand };
            b.FlatAppearance.BorderColor = Color.FromArgb(57, 76, 98);
            if (location.HasValue) { b.Location = location.Value; b.Margin = Padding.Empty; }
            b.Click += (s, e) => { b.Enabled = false; try { action(); } catch (Exception ex) { Write("Ошибка", ex.ToString()); } finally { b.Enabled = true; } };
            return b;
        }

        private void Write(string title, string value)
        {
            log.AppendText("[" + DateTime.Now.ToString("HH:mm:ss") + "] " + title + Environment.NewLine + value + Environment.NewLine + new string('─', 56) + Environment.NewLine);
            log.ScrollToCaret();
        }
    }
}
