using System.Drawing;
using System.Windows.Forms;

namespace FUnlocker.Modules
{
    internal class AboutPanel : UserControl
    {
        public AboutPanel()
        {
            BackColor = Color.FromArgb(20, 20, 25);

            var lbl = new Label
            {
                Dock = DockStyle.Fill,
                ForeColor = Color.FromArgb(200, 200, 210),
                Font = new Font("Consolas", 11F),
                Padding = new Padding(20),
                Text =
@"FUnlocker — Anti-Restriction / Recovery / System Toolkit

Назначение:
  Инструмент для снятия ограничений, восстановления системы,
  управления процессами/службами/автозагрузкой/реестром,
  работы с бэкапами MBR/GPT/EFI и системными разделами.

Категории:
  Dashboard       — обзор системы, найденные ограничения
  Процессы        — kill, suspend/resume, critical flag, приоритеты
  Автозагрузка    — 15+ точек автозапуска, удаление записей
  Службы          — запуск/стоп/старт-мод/удаление
  Реестр          — встроенный редактор с полным деревом
  Ограничения     — массовое снятие известных блокировок
  Файлы           — снятие атрибутов, take ownership, ACL
  UAC             — включение/выключение
  Восстановление  — sfc, dism, bootrec, reagentc, reboot-to-recovery
  Бэкапы          — MBR, GPT, LogonUI, фон логона

Требуется: Windows 7+, права администратора.
"
            };
            Controls.Add(lbl);
        }
    }
}
