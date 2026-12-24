using System;
using System.Drawing;

namespace PL.Inventory
{
    partial class frmBranchInventory
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.ibBranchInventory = new FontAwesome.Sharp.IconButton();
            this.dgvBranchInventory = new System.Windows.Forms.DataGridView();
            this.cmsBranchInventory = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tsmShowDetails = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmEditStock = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmDeleteStock = new System.Windows.Forms.ToolStripMenuItem();
            this.bAdd = new ReaLTaiizor.Controls.HopeButton();
            this.bClose = new ReaLTaiizor.Controls.HopeButton();
            this.lbCount = new ReaLTaiizor.Controls.CrownLabel();
            this.tlbCount = new ReaLTaiizor.Controls.CrownLabel();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBranchInventory)).BeginInit();
            this.cmsBranchInventory.SuspendLayout();
            this.SuspendLayout();
            // 
            // ibBranchInventory
            // 
            this.ibBranchInventory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.ibBranchInventory.FlatAppearance.BorderSize = 0;
            this.ibBranchInventory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ibBranchInventory.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.ibBranchInventory.ForeColor = System.Drawing.Color.White;
            this.ibBranchInventory.IconChar = FontAwesome.Sharp.IconChar.Warehouse;
            this.ibBranchInventory.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(189)))), ((int)(((byte)(248)))));
            this.ibBranchInventory.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.ibBranchInventory.IconSize = 36;
            this.ibBranchInventory.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ibBranchInventory.Location = new System.Drawing.Point(20, 16);
            this.ibBranchInventory.Name = "ibBranchInventory";
            this.ibBranchInventory.Padding = new System.Windows.Forms.Padding(18, 0, 18, 0);
            this.ibBranchInventory.Size = new System.Drawing.Size(920, 70);
            this.ibBranchInventory.TabIndex = 0;
            this.ibBranchInventory.Text = "Branch Inventory Management";
            this.ibBranchInventory.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ibBranchInventory.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.ibBranchInventory.UseVisualStyleBackColor = false;
            // 
            // dgvBranchInventory
            // 
            this.dgvBranchInventory.AllowUserToAddRows = false;
            this.dgvBranchInventory.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.dgvBranchInventory.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvBranchInventory.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvBranchInventory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBranchInventory.BackgroundColor = System.Drawing.Color.White;
            this.dgvBranchInventory.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvBranchInventory.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            this.dgvBranchInventory.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvBranchInventory.ColumnHeadersHeight = 40;
            this.dgvBranchInventory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvBranchInventory.ContextMenuStrip = this.cmsBranchInventory;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            dataGridViewCellStyle3.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvBranchInventory.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvBranchInventory.EnableHeadersVisualStyles = false;
            this.dgvBranchInventory.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.dgvBranchInventory.Location = new System.Drawing.Point(20, 153);
            this.dgvBranchInventory.MultiSelect = false;
            this.dgvBranchInventory.Name = "dgvBranchInventory";
            this.dgvBranchInventory.ReadOnly = true;
            this.dgvBranchInventory.RowHeadersVisible = false;
            this.dgvBranchInventory.RowHeadersWidth = 51;
            this.dgvBranchInventory.RowTemplate.Height = 36;
            this.dgvBranchInventory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBranchInventory.Size = new System.Drawing.Size(920, 410);
            this.dgvBranchInventory.TabIndex = 2;
            // 
            // cmsBranchInventory
            // 
            this.cmsBranchInventory.BackColor = System.Drawing.Color.White;
            this.cmsBranchInventory.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmsBranchInventory.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.cmsBranchInventory.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmShowDetails,
            this.tsmEditStock,
            this.tsmDeleteStock});
            this.cmsBranchInventory.Name = "cmsBranchInventory";
            this.cmsBranchInventory.Size = new System.Drawing.Size(241, 82);
            // 
            // tsmShowDetails
            // 
            this.tsmShowDetails.Name = "tsmShowDetails";
            this.tsmShowDetails.Size = new System.Drawing.Size(240, 26);
            this.tsmShowDetails.Text = "Show Inventory Details";
            this.tsmShowDetails.Click += new System.EventHandler(this.tsmShowDetails_Click);
            // 
            // tsmEditStock
            // 
            this.tsmEditStock.Name = "tsmEditStock";
            this.tsmEditStock.Size = new System.Drawing.Size(240, 26);
            this.tsmEditStock.Text = "Edit Stock";
            this.tsmEditStock.Click += new System.EventHandler(this.tsmEditStock_Click);
            // 
            // tsmDeleteStock
            // 
            this.tsmDeleteStock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.tsmDeleteStock.Name = "tsmDeleteStock";
            this.tsmDeleteStock.Size = new System.Drawing.Size(240, 26);
            this.tsmDeleteStock.Text = "Delete Stock";
            this.tsmDeleteStock.Click += new System.EventHandler(this.tsmDeleteStock_Click);
            // 
            // bAdd
            // 
            this.bAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.bAdd.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.bAdd.ButtonType = ReaLTaiizor.Util.HopeButtonType.Primary;
            this.bAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bAdd.DangerColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.bAdd.DefaultColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.bAdd.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.bAdd.HoverTextColor = System.Drawing.Color.White;
            this.bAdd.InfoColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.bAdd.Location = new System.Drawing.Point(805, 102);
            this.bAdd.Name = "bAdd";
            this.bAdd.PrimaryColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.bAdd.Size = new System.Drawing.Size(135, 42);
            this.bAdd.SuccessColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.bAdd.TabIndex = 1;
            this.bAdd.Text = "+ Add Stock";
            this.bAdd.TextColor = System.Drawing.Color.White;
            this.bAdd.WarningColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(119)))), ((int)(((byte)(6)))));
            this.bAdd.Click += new System.EventHandler(this.bAdd_Click);
            // 
            // bClose
            // 
            this.bClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.bClose.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.bClose.ButtonType = ReaLTaiizor.Util.HopeButtonType.Info;
            this.bClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bClose.DangerColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.bClose.DefaultColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.bClose.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.bClose.HoverTextColor = System.Drawing.Color.White;
            this.bClose.InfoColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.bClose.Location = new System.Drawing.Point(820, 582);
            this.bClose.Name = "bClose";
            this.bClose.PrimaryColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.bClose.Size = new System.Drawing.Size(120, 40);
            this.bClose.SuccessColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.bClose.TabIndex = 3;
            this.bClose.Text = "Close";
            this.bClose.TextColor = System.Drawing.Color.White;
            this.bClose.WarningColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(119)))), ((int)(((byte)(6)))));
            this.bClose.Click += new System.EventHandler(this.bClose_Click);
            // 
            // lbCount
            // 
            this.lbCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lbCount.AutoSize = true;
            this.lbCount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.lbCount.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lbCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lbCount.Location = new System.Drawing.Point(20, 588);
            this.lbCount.Name = "lbCount";
            this.lbCount.Size = new System.Drawing.Size(127, 23);
            this.lbCount.TabIndex = 5;
            this.lbCount.Text = "Total Records :";
            // 
            // tlbCount
            // 
            this.tlbCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.tlbCount.AutoSize = true;
            this.tlbCount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.tlbCount.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.tlbCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.tlbCount.Location = new System.Drawing.Point(155, 588);
            this.tlbCount.Name = "tlbCount";
            this.tlbCount.Size = new System.Drawing.Size(20, 23);
            this.tlbCount.TabIndex = 4;
            this.tlbCount.Text = "0";
            // 
            // frmBranchInventory
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.ClientSize = new System.Drawing.Size(960, 640);
            this.Controls.Add(this.bClose);
            this.Controls.Add(this.tlbCount);
            this.Controls.Add(this.lbCount);
            this.Controls.Add(this.dgvBranchInventory);
            this.Controls.Add(this.bAdd);
            this.Controls.Add(this.ibBranchInventory);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "frmBranchInventory";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Branch Inventory";
            this.Load += new System.EventHandler(this.frmBranchInventory_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBranchInventory)).EndInit();
            this.cmsBranchInventory.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private FontAwesome.Sharp.IconButton ibBranchInventory;
        private System.Windows.Forms.DataGridView dgvBranchInventory;
        private ReaLTaiizor.Controls.HopeButton bAdd;
        private ReaLTaiizor.Controls.HopeButton bClose;
        private ReaLTaiizor.Controls.CrownLabel lbCount;
        private ReaLTaiizor.Controls.CrownLabel tlbCount;
        private System.Windows.Forms.ContextMenuStrip cmsBranchInventory;
        private System.Windows.Forms.ToolStripMenuItem tsmShowDetails;
        private System.Windows.Forms.ToolStripMenuItem tsmEditStock;
        private System.Windows.Forms.ToolStripMenuItem tsmDeleteStock;

    }
}