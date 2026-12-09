using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Win32;
using FUnlocker.Core;

namespace FUnlocker.Modules
{
    internal class RegistryPanel : UserControl
    {
        private TreeView tree;
        private ListView values;
        private TextBox address;

        public RegistryPanel()
        {
            BackColor = Color.FromArgb(20, 20, 25);

            var top = new Panel { Dock = DockStyle.Top, Height = 70 };

            var title = new Label
            {
                Text = "Встроенный редактор реестра",
                Font = new Font("Consolas", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(120, 200, 255),
                Dock = DockStyle.Top,
                Height = 32
            };

            var bar = new FlowLayoutPanel { Dock = DockStyle.Fill };

            address = new TextBox
            {
                Width = 500,
                BackColor = Color.FromArgb(30, 30, 38),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            address.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; JumpToAddress(); }
            };

            bar.Controls.Add(new Label { Text = "Путь: ", ForeColor = Color.FromArgb(180, 180, 190), AutoSize = true, Padding = new Padding(0, 6, 0, 0) });
            bar.Controls.Add(address);
            bar.Controls.Add(MakeBtn("Перейти", () => JumpToAddress()));
            bar.Controls.Add(MakeBtn("Изменить значение", () => EditSelectedValue()));
            bar.Controls.Add(MakeBtn("Создать значение", () => CreateValue()));
            bar.Controls.Add(MakeBtn("Удалить значение", () => DeleteSelectedValue()));
            bar.Controls.Add(MakeBtn("Создать ключ", () => CreateKey()));
            bar.Controls.Add(MakeBtn("Удалить ключ", () => DeleteSelectedKey()));

            top.Controls.Add(bar);
            top.Controls.Add(title);

            var split = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical,
                SplitterDistance = 400,
                BackColor = Color.FromArgb(20, 20, 25)
            };

            tree = new TreeView
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(15, 15, 20),
                ForeColor = Color.White,
                Font = new Font("Consolas", 9F),
                BorderStyle = BorderStyle.None,
                HideSelection = false
            };
            tree.BeforeExpand += Tree_BeforeExpand;
            tree.AfterSelect += Tree_AfterSelect;

            values = new ListView
            {
                Dock = DockStyle.Fill,
                View = View.Details,
                FullRowSelect = true,
                MultiSelect = false,
                BackColor = Color.FromArgb(15, 15, 20),
                ForeColor = Color.White,
                Font = new Font("Consolas", 9F),
                BorderStyle = BorderStyle.None
            };
            values.Columns.Add("Имя", 220);
            values.Columns.Add("Тип", 120);
            values.Columns.Add("Значение", 600);
            values.DoubleClick += (s, e) => EditSelectedValue();

            split.Panel1.Controls.Add(tree);
            split.Panel2.Controls.Add(values);

            Controls.Add(split);
            Controls.Add(top);

            AddRoot("HKEY_LOCAL_MACHINE", Registry.LocalMachine);
            AddRoot("HKEY_CURRENT_USER", Registry.CurrentUser);
            AddRoot("HKEY_CLASSES_ROOT", Registry.ClassesRoot);
            AddRoot("HKEY_USERS", Registry.Users);
            AddRoot("HKEY_CURRENT_CONFIG", Registry.CurrentConfig);
        }

        // ============================================================
        // HELPERS
        // ============================================================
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
                    Logging.Log("[RegistryPanel] " + ex);
                    MessageBox.Show(ex.Message, "FUnlocker",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
            return b;
        }

        private void AddRoot(string name, RegistryKey key)
        {
            var n = new TreeNode(name);
            n.Tag = key;
            n.Nodes.Add(new TreeNode("..."));
            tree.Nodes.Add(n);
        }

        // ============================================================
        // TREE
        // ============================================================
        private void Tree_BeforeExpand(object sender, TreeViewCancelEventArgs e)
        {
            var node = e.Node;
            var key = node.Tag as RegistryKey;
            if (key == null) return;

            // placeholder?
            if (!(node.Nodes.Count == 1 && node.Nodes[0].Text == "..."))
                return;

            node.Nodes.Clear();
            try
            {
                foreach (var sub in key.GetSubKeyNames())
                {
                    var n = new TreeNode(sub);

                    // пробуем открыть writable (чтобы можно было редактировать)
                    RegistryKey subKey = null;
                    try { subKey = key.OpenSubKey(sub, writable: true); }
                    catch { }
                    if (subKey == null)
                    {
                        try { subKey = key.OpenSubKey(sub, writable: false); }
                        catch { }
                    }

                    if (subKey == null)
                    {
                        // не удалось открыть — показываем, но с пометкой
                        n.ForeColor = Color.FromArgb(200, 120, 120);
                        n.Tag = null;
                    }
                    else
                    {
                        n.Tag = subKey;
                        n.Nodes.Add(new TreeNode("..."));
                    }

                    node.Nodes.Add(n);
                }
            }
            catch (Exception ex)
            {
                Logging.Log("[RegistryPanel] expand error: " + ex.Message);
                var errNode = new TreeNode("<access denied>");
                errNode.ForeColor = Color.FromArgb(200, 120, 120);
                node.Nodes.Add(errNode);
            }
        }

        private void Tree_AfterSelect(object sender, TreeViewEventArgs e)
        {
            values.BeginUpdate();
            values.Items.Clear();

            var key = e.Node.Tag as RegistryKey;
            if (key == null)
            {
                values.EndUpdate();
                address.Text = e.Node.FullPath;
                return;
            }
            address.Text = e.Node.FullPath;

            try
            {
                foreach (var vn in key.GetValueNames())
                {
                    object val = null;
                    RegistryValueKind kind = RegistryValueKind.Unknown;

                    try { val = key.GetValue(vn, null, RegistryValueOptions.DoNotExpandEnvironmentNames); }
                    catch { }

                    try { kind = key.GetValueKind(vn); }
                    catch { kind = RegistryValueKind.Unknown; }

                    var it = new ListViewItem(string.IsNullOrEmpty(vn) ? "(по умолчанию)" : vn);
                    it.SubItems.Add(kind.ToString());
                    it.SubItems.Add(FormatValue(val));
                    it.Tag = vn;   // имя значения (пустая строка для default)
                    values.Items.Add(it);
                }
            }
            catch (Exception ex)
            {
                Logging.Log("[RegistryPanel] read values error: " + ex.Message);
            }
            values.EndUpdate();
        }

        private string FormatValue(object v)
        {
            if (v == null) return "(null)";
            if (v is byte[] b) return "HEX: " + BitConverter.ToString(b).Replace("-", " ");
            if (v is string[] sa) return string.Join(" | ", sa);
            return v.ToString();
        }

        // ============================================================
        // JUMP
        // ============================================================
        private void JumpToAddress()
        {
            string path = address.Text.Trim();
            if (string.IsNullOrEmpty(path)) return;
            var parts = path.Split('\\');
            TreeNodeCollection nodes = tree.Nodes;
            TreeNode found = null;
            for (int i = 0; i < parts.Length; i++)
            {
                found = null;
                foreach (TreeNode n in nodes)
                {
                    if (string.Equals(n.Text, parts[i], StringComparison.OrdinalIgnoreCase))
                    { found = n; break; }
                }
                if (found == null) return;
                if (i < parts.Length - 1) found.Expand();
                nodes = found.Nodes;
            }
            if (found != null) { tree.SelectedNode = found; }
        }

        // ============================================================
        // EDIT VALUE
        // ============================================================
        private void EditSelectedValue()
        {
            if (values.SelectedItems.Count == 0)
            {
                MessageBox.Show("Сначала выдели значение в списке справа.",
                    "FUnlocker", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var key = tree.SelectedNode?.Tag as RegistryKey;
            if (key == null)
            {
                MessageBox.Show("Ключ недоступен (access denied).",
                    "FUnlocker", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string name = values.SelectedItems[0].Tag as string;
            if (name == null) return;

            object val = null;
            RegistryValueKind kind = RegistryValueKind.String;

            try { val = key.GetValue(name, null, RegistryValueOptions.DoNotExpandEnvironmentNames); }
            catch (Exception ex) { Logging.Log("[RegistryPanel] read value: " + ex.Message); }

            try { kind = key.GetValueKind(name); }
            catch { kind = RegistryValueKind.String; }

            // если kind не поддерживается диалогом — берём String
            if (kind == RegistryValueKind.Unknown || kind == RegistryValueKind.None)
                kind = RegistryValueKind.String;

            try
            {
                using (var dlg = new ValueEditorDialog(name, val, kind))
                {
                    if (dlg.ShowDialog(this) != DialogResult.OK) return;

                    if (dlg.Delete)
                        key.DeleteValue(name, throwOnMissingValue: false);
                    else
                        key.SetValue(name, dlg.NewValue, dlg.NewKind);

                    Tree_AfterSelect(null, new TreeViewEventArgs(tree.SelectedNode));
                }
            }
            catch (Exception ex)
            {
                Logging.Log("[RegistryPanel] write error: " + ex.Message);
                MessageBox.Show("Ошибка записи:\n" + ex.Message, "FUnlocker",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ============================================================
        // CREATE VALUE
        // ============================================================
        private void CreateValue()
        {
            var key = tree.SelectedNode?.Tag as RegistryKey;
            if (key == null)
            {
                MessageBox.Show("Сначала выбери ключ в дереве.",
                    "FUnlocker", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string name = SimpleInputDialog.Show(this, "Имя нового значения:", "");
            if (name == null) return;

            try
            {
                using (var dlg = new ValueEditorDialog(name, null, RegistryValueKind.String))
                {
                    if (dlg.ShowDialog(this) != DialogResult.OK) return;

                    key.SetValue(name, dlg.NewValue, dlg.NewKind);
                    Tree_AfterSelect(null, new TreeViewEventArgs(tree.SelectedNode));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка создания:\n" + ex.Message, "FUnlocker",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ============================================================
        // DELETE VALUE
        // ============================================================
        private void DeleteSelectedValue()
        {
            if (values.SelectedItems.Count == 0) return;
            var key = tree.SelectedNode?.Tag as RegistryKey;
            if (key == null) return;

            string name = values.SelectedItems[0].Tag as string;
            if (name == null) return;

            string display = string.IsNullOrEmpty(name) ? "(по умолчанию)" : name;
            if (MessageBox.Show($"Удалить значение '{display}'?", "FUnlocker",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                key.DeleteValue(name, throwOnMissingValue: false);
                Tree_AfterSelect(null, new TreeViewEventArgs(tree.SelectedNode));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления:\n" + ex.Message, "FUnlocker",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ============================================================
        // CREATE KEY
        // ============================================================
        private void CreateKey()
        {
            var key = tree.SelectedNode?.Tag as RegistryKey;
            if (key == null)
            {
                MessageBox.Show("Сначала выбери ключ в дереве.",
                    "FUnlocker", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string name = SimpleInputDialog.Show(this, "Имя нового ключа:", "");
            if (string.IsNullOrEmpty(name)) return;

            try
            {
                key.CreateSubKey(name);

                // перечитать поддерево
                tree.SelectedNode.Nodes.Clear();
                tree.SelectedNode.Nodes.Add(new TreeNode("..."));
                tree.SelectedNode.Collapse();
                tree.SelectedNode.Expand();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка создания ключа:\n" + ex.Message, "FUnlocker",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ============================================================
        // DELETE KEY
        // ============================================================
        private void DeleteSelectedKey()
        {
            var node = tree.SelectedNode;
            if (node == null) return;
            var parent = node.Parent;
            if (parent == null)
            {
                MessageBox.Show("Нельзя удалить корень.",
                    "FUnlocker", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Удалить ключ '{node.Text}' и всё его содержимое?", "FUnlocker",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            var pkey = parent.Tag as RegistryKey;
            if (pkey == null) return;

            try
            {
                pkey.DeleteSubKeyTree(node.Text, throwOnMissingSubKey: false);
                node.Remove();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления ключа:\n" + ex.Message, "FUnlocker",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    // ================================================================
    // VALUE EDITOR DIALOG
    // ================================================================
    internal class ValueEditorDialog : Form
    {
        public object NewValue { get; private set; }
        public RegistryValueKind NewKind { get; private set; }
        public bool Delete { get; private set; }

        private ComboBox kindBox;
        private TextBox valBox;
        private Label hint;
        private string originalName;

        public ValueEditorDialog(string name, object value, RegistryValueKind kind)
        {
            originalName = name;
            NewKind = kind;

            Text = "Редактирование: " + (string.IsNullOrEmpty(name) ? "(по умолчанию)" : name);
            Size = new Size(640, 360);
            MinimumSize = new Size(500, 300);
            BackColor = Color.FromArgb(25, 25, 32);
            ForeColor = Color.White;
            Font = new Font("Consolas", 9F);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            KeyPreview = true;

            var l1 = new Label
            {
                Text = "Тип:",
                Location = new Point(20, 20),
                AutoSize = true,
                ForeColor = Color.FromArgb(180, 180, 190)
            };

            kindBox = new ComboBox
            {
                Location = new Point(140, 18),
                Width = 240,
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(35, 35, 45),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            foreach (var k in new[]
            {
                RegistryValueKind.String,
                RegistryValueKind.ExpandString,
                RegistryValueKind.DWord,
                RegistryValueKind.QWord,
                RegistryValueKind.Binary,
                RegistryValueKind.MultiString,
            })
                kindBox.Items.Add(k);

            kindBox.SelectedItem = kind;
            if (kindBox.SelectedIndex < 0) kindBox.SelectedIndex = 0;
            kindBox.SelectedIndexChanged += (s, e) => UpdateHint();

            var l2 = new Label
            {
                Text = "Значение:",
                Location = new Point(20, 60),
                AutoSize = true,
                ForeColor = Color.FromArgb(180, 180, 190)
            };

            valBox = new TextBox
            {
                Location = new Point(140, 58),
                Width = 460,
                Height = 180,
                Multiline = true,
                AcceptsReturn = true,
                AcceptsTab = false,
                WordWrap = false,
                BackColor = Color.FromArgb(35, 35, 45),
                ForeColor = Color.White,
                ScrollBars = ScrollBars.Both,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            // ПОКАЗЫВАЕМ РЕАЛЬНОЕ ЗНАЧЕНИЕ
            valBox.Text = FormatValueForEdit(value, kind);

            hint = new Label
            {
                Location = new Point(140, 242),
                AutoSize = true,
                ForeColor = Color.FromArgb(140, 140, 150),
                Font = new Font("Consolas", 8F)
            };

            var ok = new Button
            {
                Text = "OK",
                Width = 100,
                Height = 32,
                BackColor = Color.FromArgb(35, 35, 45),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right
            };
            ok.Location = new Point(500, 290);
            ok.FlatAppearance.BorderColor = Color.FromArgb(60, 60, 70);
            ok.Click += (s, e) => { if (Parse()) DialogResult = DialogResult.OK; };

            var del = new Button
            {
                Text = "Удалить",
                Width = 100,
                Height = 32,
                BackColor = Color.FromArgb(80, 40, 40),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right
            };
            del.Location = new Point(390, 290);
            del.FlatAppearance.BorderColor = Color.FromArgb(120, 60, 60);
            del.Click += (s, e) => { Delete = true; DialogResult = DialogResult.OK; };

            var cancel = new Button
            {
                Text = "Отмена",
                Width = 100,
                Height = 32,
                BackColor = Color.FromArgb(35, 35, 45),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right
            };
            cancel.Location = new Point(280, 290);
            cancel.FlatAppearance.BorderColor = Color.FromArgb(60, 60, 70);
            cancel.Click += (s, e) => DialogResult = DialogResult.Cancel;

            Controls.Add(l1); Controls.Add(kindBox);
            Controls.Add(l2); Controls.Add(valBox);
            Controls.Add(hint);
            Controls.Add(ok); Controls.Add(del); Controls.Add(cancel);

            AcceptButton = ok;
            CancelButton = cancel;

            UpdateHint();
            Shown += (s, e) => valBox.Focus();
        }

        private void UpdateHint()
        {
            var k = (RegistryValueKind)kindBox.SelectedItem;
            switch (k)
            {
                case RegistryValueKind.DWord:
                    hint.Text = "десятичное (0..2^32-1) или 0x1234ABCD";
                    break;
                case RegistryValueKind.QWord:
                    hint.Text = "десятичное (0..2^64-1) или 0x1234567890ABCDEF";
                    break;
                case RegistryValueKind.Binary:
                    hint.Text = "hex байты через пробел/дефис/запятую: 01 02 FF";
                    break;
                case RegistryValueKind.MultiString:
                    hint.Text = "несколько строк, каждая на новой линии";
                    break;
                case RegistryValueKind.ExpandString:
                    hint.Text = "строка с %переменными% (например %SystemRoot%\\System32)";
                    break;
                default:
                    hint.Text = "обычная строка";
                    break;
            }
        }

        // форматирование исходного значения для показа в редакторе
        private string FormatValueForEdit(object v, RegistryValueKind kind)
        {
            if (v == null) return "";

            if (kind == RegistryValueKind.Binary && v is byte[] b)
                return BitConverter.ToString(b).Replace("-", " ");

            if (kind == RegistryValueKind.MultiString && v is string[] sa)
                return string.Join("\r\n", sa);

            if (v is string[] sa2)
                return string.Join("\r\n", sa2);

            if (v is byte[] b2)
                return BitConverter.ToString(b2).Replace("-", " ");

            return v.ToString();
        }

        private bool Parse()
        {
            NewKind = (RegistryValueKind)kindBox.SelectedItem;
            string s = valBox.Text ?? "";

            try
            {
                switch (NewKind)
                {
                    case RegistryValueKind.DWord:
                        NewValue = ParseInt32(s);
                        return true;
                    case RegistryValueKind.QWord:
                        NewValue = ParseInt64(s);
                        return true;
                    case RegistryValueKind.Binary:
                        NewValue = ParseBinary(s);
                        return true;
                    case RegistryValueKind.MultiString:
                        var split = s.Replace("\r\n", "\n").Split(new[] { '\n' }, StringSplitOptions.None);
                        // если одна пустая строка и значение пустое — пустой массив
                        if (split.Length == 1 && string.IsNullOrEmpty(split[0]))
                            NewValue = new string[0];
                        else
                            NewValue = split;
                        return true;
                    case RegistryValueKind.ExpandString:
                    case RegistryValueKind.String:
                    default:
                        NewValue = s;
                        NewKind = RegistryValueKind.String;
                        return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка парсинга:\n" + ex.Message,
                    "FUnlocker", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
        }

        private int ParseInt32(string s)
        {
            s = s.Trim();
            if (s.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
                return int.Parse(s.Substring(2), System.Globalization.NumberStyles.HexNumber);
            return int.Parse(s);
        }

        private long ParseInt64(string s)
        {
            s = s.Trim();
            if (s.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
                return long.Parse(s.Substring(2), System.Globalization.NumberStyles.HexNumber);
            return long.Parse(s);
        }

        private byte[] ParseBinary(string s)
        {
            var parts = s.Split(new[] { ' ', '-', ',', '\t', '\r', '\n' },
                StringSplitOptions.RemoveEmptyEntries);
            var result = new byte[parts.Length];
            for (int i = 0; i < parts.Length; i++)
                result[i] = Convert.ToByte(parts[i], 16);
            return result;
        }
    }

    // ================================================================
    // SIMPLE INPUT DIALOG
    // ================================================================
    internal static class SimpleInputDialog
    {
        public static string Show(IWin32Window owner, string prompt, string initial)
        {
            using (var f = new Form())
            {
                f.Text = "FUnlocker";
                f.Size = new Size(500, 160);
                f.StartPosition = FormStartPosition.CenterParent;
                f.BackColor = Color.FromArgb(25, 25, 32);
                f.ForeColor = Color.White;
                f.Font = new Font("Consolas", 10F);
                f.FormBorderStyle = FormBorderStyle.FixedDialog;
                f.MinimizeBox = false;
                f.MaximizeBox = false;
                f.ShowInTaskbar = false;

                var lbl = new Label
                {
                    Text = prompt,
                    Location = new Point(15, 15),
                    AutoSize = true,
                    ForeColor = Color.White
                };

                var txt = new TextBox
                {
                    Location = new Point(15, 45),
                    Width = 460,
                    Text = initial,
                    BackColor = Color.FromArgb(35, 35, 45),
                    ForeColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle
                };

                var ok = new Button
                {
                    Text = "OK",
                    Location = new Point(370, 85),
                    Width = 100,
                    BackColor = Color.FromArgb(35, 35, 45),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    DialogResult = DialogResult.OK
                };

                var cancel = new Button
                {
                    Text = "Отмена",
                    Location = new Point(260, 85),
                    Width = 100,
                    BackColor = Color.FromArgb(35, 35, 45),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    DialogResult = DialogResult.Cancel
                };

                f.Controls.Add(lbl);
                f.Controls.Add(txt);
                f.Controls.Add(ok);
                f.Controls.Add(cancel);
                f.AcceptButton = ok;
                f.CancelButton = cancel;

                return f.ShowDialog(owner) == DialogResult.OK ? txt.Text : null;
            }
        }
    }
}
