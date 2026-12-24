namespace PL.Sales
{
    partial class frmSales
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button bAdd;
        private System.Windows.Forms.Button bClose;
        private System.Windows.Forms.Label tlbCount;
        private System.Windows.Forms.DataGridView dgvSales;
        private System.Windows.Forms.ContextMenuStrip cmsSales;
        private System.Windows.Forms.ToolStripMenuItem tsmShowInvoice;
        private System.Windows.Forms.ToolStripMenuItem tsmCancelInvoice;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.bAdd = new System.Windows.Forms.Button();
            this.bClose = new System.Windows.Forms.Button();
            this.tlbCount = new System.Windows.Forms.Label();
            this.dgvSales = new System.Windows.Forms.DataGridView();
            this.cmsSales = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tsmShowInvoice = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmCancelInvoice = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSales)).BeginInit();
            this.cmsSales.SuspendLayout();
            this.SuspendLayout();

            // pnlTop
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Controls.Add(this.bClose);
            this.pnlTop.Controls.Add(this.bAdd);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Size = new System.Drawing.Size(960, 56);

            // lblTitle
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.lblTitle.Text = "Sales Invoices";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // bAdd
            this.bAdd.BackColor = System.Drawing.Color.FromArgb(29, 78, 216);
            this.bAdd.Dock = System.Windows.Forms.DockStyle.Right;
            this.bAdd.FlatAppearance.BorderSize = 0;
            this.bAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bAdd.ForeColor = System.Drawing.Color.White;
            this.bAdd.Size = new System.Drawing.Size(120, 56);
            this.bAdd.Text = "+ New Sale";
            this.bAdd.UseVisualStyleBackColor = false;
            this.bAdd.Click += new System.EventHandler(this.bAdd_Click);

            // bClose
            this.bClose.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.bClose.Dock = System.Windows.Forms.DockStyle.Right;
            this.bClose.FlatAppearance.BorderSize = 0;
            this.bClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bClose.ForeColor = System.Drawing.Color.White;
            this.bClose.Size = new System.Drawing.Size(96, 56);
            this.bClose.Text = "Close";
            this.bClose.UseVisualStyleBackColor = false;
            this.bClose.Click += new System.EventHandler(this.bClose_Click);

            // dgvSales
            this.dgvSales.AllowUserToAddRows = false;
            this.dgvSales.AllowUserToDeleteRows = false;
            this.dgvSales.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSales.BackgroundColor = System.Drawing.Color.White;
            this.dgvSales.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvSales.ContextMenuStrip = this.cmsSales;
            this.dgvSales.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSales.ReadOnly = true;
            this.dgvSales.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            // cmsSales
            this.cmsSales.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.tsmShowInvoice, this.tsmCancelInvoice });
            this.tsmShowInvoice.Text = "Show Invoice";
            this.tsmShowInvoice.Click += new System.EventHandler(this.tsmShowInvoice_Click);
            this.tsmCancelInvoice.Text = "Cancel Invoice";
            this.tsmCancelInvoice.Click += new System.EventHandler(this.tsmCancelInvoice_Click);

            // tlbCount
            this.tlbCount.BackColor = System.Drawing.Color.White;
            this.tlbCount.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tlbCount.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.tlbCount.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.tlbCount.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.tlbCount.Size = new System.Drawing.Size(960, 34);
            this.tlbCount.Text = "0";
            this.tlbCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // frmSales
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(243, 244, 246);
            this.ClientSize = new System.Drawing.Size(960, 600);
            this.Controls.Add(this.dgvSales);
            this.Controls.Add(this.tlbCount);
            this.Controls.Add(this.pnlTop);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "frmSales";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sales";
            this.Load += new System.EventHandler(this.frmSales_Load);

            this.pnlTop.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSales)).EndInit();
            this.cmsSales.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}