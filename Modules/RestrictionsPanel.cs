using System;
using System.Drawing;
using System.Windows.Forms;
using FUnlocker.Core;

namespace FUnlocker.Modules
{
    internal class RestrictionsPanel : UserControl
    {
        private ListView list;

        public RestrictionsPanel()
        {
            BackColor = Color.FromArgb(20, 20, 25);

            var top = new Panel { Dock = DockStyle.Top, Height = 70 };

            var title = new Label
            {
                Text = "Ограничения — обнаружение и снятие",
                Font = new Font("Consolas", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(120, 200, 255),
                Dock = DockStyle.Top,
                Height = 32
            };

            var bar = new FlowLayoutPanel { Dock = DockStyle.Fill };

            bar.Controls.Add(MakeBtn("Обнаружить", () => RefreshData()));
            bar.Controls.Add(MakeBtn("Снять выбранное", () => RemoveSelected()));
            bar.Controls.Add(MakeBtn("Снять ВСЁ найденное", () => RemoveAll()));
            bar.Controls.Add(MakeBtn("Показать все правила", () => ShowAll()));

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
            list.Columns.Add("Описание", 350);
            list.Columns.Add("Hive", 80);
            list.Columns.Add("Путь", 400);
            list.Columns.Add("Имя", 150);
            list.Columns.Add("Текущее", 100);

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
            b.Click += (s, e) => { try { onClick(); } catch (Exception ex) { MessageBox.Show(ex.Message); } };
            return b;
        }

        // Проверяет, является ли текущее значение "плохим" для правила.
        private static bool IsBad(RestrictionEntry r, object v)
        {
            if (v == null) return false;
            string sval = v.ToString();

            if (r.AllowedValues != null)
            {
                foreach (var av in r.AllowedValues)
                {
                    if (string.Equals(sval, av, StringComparison.OrdinalIgnoreCase))
                        return false;
                }
            }

            if (r.BadValue.HasValue)
            {
                try { return Convert.ToInt32(v) == r.BadValue.Value; }
                catch { return false; }
            }
            return true;
        }

        private void RefreshData()
        {
            list.BeginUpdate();
            list.Items.Clear();
            foreach (var r in Restrictions.All)
            {
                if (string.IsNullOrEmpty(r.Name)) continue;
                var v = RegistryHelper.GetValue(r.Hive + "\\" + r.Path, r.Name);
                if (v == null) continue;
                if (!IsBad(r, v)) continue;

                var it = new ListViewItem(r.Description);
                it.SubItems.Add(r.Hive);
                it.SubItems.Add(r.Path);
                it.SubItems.Add(r.Name);
                it.SubItems.Add(v.ToString());
                it.Tag = r;
                it.ForeColor = Color.FromArgb(255, 180, 100);
                list.Items.Add(it);
            }
            list.EndUpdate();
        }

        private void ShowAll()
        {
            list.BeginUpdate();
            list.Items.Clear();
            foreach (var r in Restrictions.All)
            {
                if (string.IsNullOrEmpty(r.Name)) continue;
                var v = RegistryHelper.GetValue(r.Hive + "\\" + r.Path, r.Name);
                var it = new ListViewItem(r.Description);
                it.SubItems.Add(r.Hive);
                it.SubItems.Add(r.Path);
                it.SubItems.Add(r.Name);
                it.SubItems.Add(r.BadValue?.ToString() ?? "-");
                it.SubItems.Add(v?.ToString() ?? "-");
                it.Tag = r;
                list.Items.Add(it);
            }
            list.EndUpdate();
        }

        private void RemoveSelected()
{
    foreach (ListViewItem it in list.SelectedItems)
    {
        var r = it.Tag as RestrictionEntry;
        if (r == null) continue;

        // Фикс с указанием типа RegistryValueKind.String
        if (r.Name == "Shell")
        {
            RegistryHelper.SetValue(r.Hive + "\\" + r.Path, r.Name, "explorer.exe", Microsoft.Win32.RegistryValueKind.String);
        }
        else if (r.Name == "Userinit")
        {
            RegistryHelper.SetValue(r.Hive + "\\" + r.Path, r.Name, @"C:\Windows\system32\userinit.exe,", Microsoft.Win32.RegistryValueKind.String);
        }
        else if (r.Name == "wallpaper")
        {
            RegistryHelper.SetValue(r.Hive + "\\" + r.Path, r.Name, "", Microsoft.Win32.RegistryValueKind.String);
        }
        else
        {
            RegistryHelper.DeleteValue(r.Hive + "\\" + r.Path, r.Name);
        }
    }
    RefreshData();
}

        private void RemoveAll()
{
    int n = 0;
    foreach (var r in Restrictions.All)
    {
        if (string.IsNullOrEmpty(r.Name)) continue;
        var v = RegistryHelper.GetValue(r.Hive + "\\" + r.Path, r.Name);
        if (v == null) continue;
        if (!IsBad(r, v)) continue;

        // Фикс авто-удаления с указанием RegistryValueKind.String
        if (r.Name == "Shell")
        {
            if (RegistryHelper.SetValue(r.Hive + "\\" + r.Path, r.Name, "explorer.exe", Microsoft.Win32.RegistryValueKind.String)) n++;
        }
        else if (r.Name == "Userinit")
        {
            if (RegistryHelper.SetValue(r.Hive + "\\" + r.Path, r.Name, @"C:\Windows\system32\userinit.exe,", Microsoft.Win32.RegistryValueKind.String)) n++;
        }
        else if (r.Name == "wallpaper")
        {
            if (RegistryHelper.SetValue(r.Hive + "\\" + r.Path, r.Name, "", Microsoft.Win32.RegistryValueKind.String)) n++;
        }
        else
        {
            if (RegistryHelper.DeleteValue(r.Hive + "\\" + r.Path, r.Name)) n++;
        }
    }
    MessageBox.Show($"Успешно восстановлено/удалено {n} ограничений.", "FUnlocker");
    RefreshData();
}
    }
}
