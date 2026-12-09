using System;
using System.Drawing;
using System.Windows.Forms;
using FUnlocker.Core;

namespace FUnlocker.Modules
{
    internal class UacPanel : UserControl
    {
        private Label status;
        private Button toggle;

        public UacPanel()
        {
            BackColor = Color.FromArgb(20, 20, 25);

            var title = new Label
            {
                Text = "UAC — Управление контролем учётных записей",
                Font = new Font("Consolas", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(120, 200, 255),
                Dock = DockStyle.Top,
                Height = 40
            };

            var info = new Label
            {
                Text =
@"UAC (User Account Control) — контролирует повышение прав администратора.
Отключение UAC даёт полный доступ без запросов, но снижает безопасность.

Изменения вступают в силу после перезагрузки.

Полезно для восстановления системы, когда вирус блокирует UAC-запросы
или мешает работе административных инструментов.",
                Dock = DockStyle.Top,
                Height = 120,
                ForeColor = Color.FromArgb(200, 200, 210),
                Padding = new Padding(10)
            };

            status = new Label
            {
                Dock = DockStyle.Top,
                Height = 40,
                Font = new Font("Consolas", 12F, FontStyle.Bold),
                ForeColor = Color.White,
                Padding = new Padding(10)
            };

            toggle = new Button
            {
                Text = "Переключить UAC",
                Width = 220,
                Height = 40,
                BackColor = Color.FromArgb(35, 35, 45),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            toggle.FlatAppearance.BorderColor = Color.FromArgb(60, 60, 70);
            toggle.Click += (s, e) => Toggle();

            var panel = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 60,
                Padding = new Padding(10)
            };
            panel.Controls.Add(toggle);

            Controls.Add(panel);
            Controls.Add(status);
            Controls.Add(info);
            Controls.Add(title);

            RefreshStatus();
        }

        private void RefreshStatus()
        {
            bool on = UacControl.IsEnabled();
            status.Text = on ? "UAC: ВКЛЮЧЁН" : "UAC: ВЫКЛЮЧЕН";
            status.ForeColor = on ? Color.FromArgb(120, 220, 140) : Color.FromArgb(255, 120, 120);
        }

        private void Toggle()
        {
            bool on = UacControl.IsEnabled();
            var r = MessageBox.Show(
                on
                    ? "Отключить UAC? Изменения вступят в силу после перезагрузки."
                    : "Включить UAC? Изменения вступят в силу после перезагрузки.",
                "FUnlocker", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (r != DialogResult.Yes) return;

            if (UacControl.SetEnabled(!on))
            {
                RefreshStatus();
                MessageBox.Show("Готово. Перезагрузите компьютер.", "FUnlocker");
            }
            else
            {
                MessageBox.Show("Ошибка. Проверьте права администратора.", "FUnlocker");
            }
        }
    }
}
