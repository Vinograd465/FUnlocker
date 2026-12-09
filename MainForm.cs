using System;
using System.Drawing;
using System.Windows.Forms;
using FUnlocker.Modules;

namespace FUnlocker
{
    public partial class MainForm : Form
    {
        private UserControl current = null;

        public MainForm()
        {
            InitializeComponent();
            BuildTree();
        }

        private void BuildTree()
        {
            treeCategories.BeginUpdate();
            treeCategories.Nodes.Clear();

            var root = new TreeNode("FUnlocker");
            root.Nodes.Add(MakeNode("Dashboard",         () => new DashboardPanel()));
            root.Nodes.Add(MakeNode("Процессы",          () => new ProcessesPanel()));
            root.Nodes.Add(MakeNode("Автозагрузка",      () => new AutorunsPanel()));
            root.Nodes.Add(MakeNode("Службы",            () => new ServicesPanel()));
            root.Nodes.Add(MakeNode("Реестр",            () => new RegistryPanel()));
            root.Nodes.Add(MakeNode("Ограничения",       () => new RestrictionsPanel()));
            root.Nodes.Add(MakeNode("Файлы / Атрибуты",  () => new FileUnlockPanel()));
            root.Nodes.Add(MakeNode("UAC",               () => new UacPanel()));
            root.Nodes.Add(MakeNode("Восстановление",    () => new RecoveryPanel()));
            root.Nodes.Add(MakeNode("Бэкапы",            () => new BackupPanel()));
            root.Nodes.Add(MakeNode("О программе",       () => new AboutPanel()));

            treeCategories.Nodes.Add(root);
            root.Expand();
            treeCategories.EndUpdate();

            if (root.Nodes.Count > 0)
                treeCategories.SelectedNode = root.Nodes[0];
        }

        private TreeNode MakeNode(string text, Func<UserControl> factory)
        {
            var n = new TreeNode(text);
            n.Tag = factory;
            return n;
        }

        private void TreeCategories_AfterSelect(object sender, TreeViewEventArgs e)
        {
            var factory = e.Node.Tag as Func<UserControl>;
            if (factory == null) return;

            if (current != null)
            {
                panelContent.Controls.Remove(current);
                current.Dispose();
                current = null;
            }

            try
            {
                var ctrl = factory();
                ctrl.Dock = DockStyle.Fill;
                panelContent.Controls.Add(ctrl);
                current = ctrl;
                lblStatus.Text = e.Node.Text;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки модуля: " + ex.Message,
                    "FUnlocker", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void SetStatus(string text)
        {
            if (InvokeRequired) { Invoke(new Action(() => SetStatus(text))); return; }
            lblStatus.Text = text;
        }
    }
}
