namespace FUnlocker
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TreeView treeCategories;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;
        private System.Windows.Forms.ToolStripStatusLabel lblAdmin;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.treeCategories = new System.Windows.Forms.TreeView();
            this.panelContent = new System.Windows.Forms.Panel();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblAdmin = new System.Windows.Forms.ToolStripStatusLabel();

            this.SuspendLayout();

            this.Text = "FUnlocker | System Recovery & Control";
            this.Size = new System.Drawing.Size(1360, 860);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.FromArgb(17, 21, 29);
            this.ForeColor = System.Drawing.Color.White;
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1024, 680);

            // panelHeader
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Height = 70;
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(25, 32, 43);
            this.panelHeader.Padding = new System.Windows.Forms.Padding(20, 10, 20, 10);

            this.lblTitle.Text = "FUnlocker";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(94, 174, 232);
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Height = 32;

            this.lblSubtitle.Text = "Anti-restriction · Recovery · System control · Privileged toolkit";
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(140, 140, 150);
            this.lblSubtitle.Dock = System.Windows.Forms.DockStyle.Fill;

            this.panelHeader.Controls.Add(this.lblSubtitle);
            this.panelHeader.Controls.Add(this.lblTitle);

            // treeCategories
            this.treeCategories.Dock = System.Windows.Forms.DockStyle.Left;
            this.treeCategories.Width = 250;
            this.treeCategories.BackColor = System.Drawing.Color.FromArgb(22, 28, 38);
            this.treeCategories.ForeColor = System.Drawing.Color.White;
            this.treeCategories.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.treeCategories.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.treeCategories.ItemHeight = 34;
            this.treeCategories.Indent = 16;
            this.treeCategories.ShowLines = false;
            this.treeCategories.ShowPlusMinus = false;
            this.treeCategories.ShowRootLines = false;
            this.treeCategories.FullRowSelect = true;
            this.treeCategories.HideSelection = false;
            this.treeCategories.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.TreeCategories_AfterSelect);

            // panelContent
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.BackColor = System.Drawing.Color.FromArgb(17, 21, 29);
            this.panelContent.Padding = new System.Windows.Forms.Padding(12);

            // statusStrip
            this.statusStrip.BackColor = System.Drawing.Color.FromArgb(25, 32, 43);
            this.statusStrip.ForeColor = System.Drawing.Color.FromArgb(180, 180, 190);
            this.lblStatus.Text = "Готов.";
            this.lblStatus.Spring = true;
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblAdmin.Text = "ADMIN";
            this.lblAdmin.ForeColor = System.Drawing.Color.FromArgb(120, 220, 140);
            this.statusStrip.Items.Add(this.lblStatus);
            this.statusStrip.Items.Add(this.lblAdmin);

            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.treeCategories);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.statusStrip);

            this.ResumeLayout(false);
        }
    }
}
