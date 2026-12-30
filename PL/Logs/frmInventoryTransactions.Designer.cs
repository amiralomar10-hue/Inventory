using System;
using System.Drawing;

namespace PL.Logs
{
    partial class frmInventoryTransactions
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
            this.ibHeader = new FontAwesome.Sharp.IconButton();
            this.lblFrom = new ReaLTaiizor.Controls.CrownLabel();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new ReaLTaiizor.Controls.CrownLabel();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.bRefresh = new ReaLTaiizor.Controls.HopeButton();
            this.dgvTransactions = new System.Windows.Forms.DataGridView();
            this.cmsTransactions = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tsmShowDetails = new System.Windows.Forms.ToolStripMenuItem();
            this.lbCount = new ReaLTaiizor.Controls.CrownLabel();
            this.tlbCount = new ReaLTaiizor.Controls.CrownLabel();
            this.bClose = new ReaLTaiizor.Controls.HopeButton();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransactions)).BeginInit();
            this.cmsTransactions.SuspendLayout();
            this.SuspendLayout();
            // 
            // ibHeader
            // 
            this.ibHeader.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ibHeader.BackColor = Color.FromArgb(17, 24, 39);
            this.ibHeader.FlatAppearance.BorderSize = 0;
            this.ibHeader.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ibHeader.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.ibHeader.ForeColor = Color.White;
            this.ibHeader.IconChar = FontAwesome.Sharp.IconChar.ExchangeAlt;
            this.ibHeader.IconColor = Color.FromArgb(56, 189, 248);
            this.ibHeader.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.ibHeader.IconSize = 36;
            this.ibHeader.ImageAlign = ContentAlignment.MiddleLeft;
            this.ibHeader.Location = new Point(20, 16);
            this.ibHeader.Name = "ibHeader";
            this.ibHeader.Padding = new System.Windows.Forms.Padding(18, 0, 18, 0);
            this.ibHeader.Size = new Size(920, 70);
            this.ibHeader.TabIndex = 0;
            this.ibHeader.Text = "Inventory Transactions";
            this.ibHeader.TextAlign = ContentAlignment.MiddleLeft;
            this.ibHeader.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.ibHeader.UseVisualStyleBackColor = false;
            // 
            // lblFrom
            // 
            this.lblFrom.AutoSize = true;
            this.lblFrom.BackColor = Color.FromArgb(243, 244, 246);
            this.lblFrom.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblFrom.ForeColor = Color.FromArgb(17, 24, 39);
            this.lblFrom.Location = new Point(20, 110);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.Size = new Size(58, 23);
            this.lblFrom.TabIndex = 1;
            this.lblFrom.Text = "From :";
            // 
            // dtpFrom
            // 
            this.dtpFrom.Font = new Font("Segoe UI", 9.5F);
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFrom.Location = new Point(84, 106);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new Size(135, 31);
            this.dtpFrom.TabIndex = 2;
            // 
            // lblTo
            // 
            this.lblTo.AutoSize = true;
            this.lblTo.BackColor = Color.FromArgb(243, 244, 246);
            this.lblTo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblTo.ForeColor = Color.FromArgb(17, 24, 39);
            this.lblTo.Location = new Point(236, 110);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new Size(42, 23);
            this.lblTo.TabIndex = 3;
            this.lblTo.Text = "To :";
            // 
            // dtpTo
            // 
            this.dtpTo.Font = new Font("Segoe UI", 9.5F);
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTo.Location = new Point(284, 106);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new Size(135, 31);
            this.dtpTo.TabIndex = 4;
            // 
            // bRefresh
            // 
            this.bRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.bRefresh.BorderColor = Color.FromArgb(29, 78, 216);
            this.bRefresh.ButtonType = ReaLTaiizor.Util.HopeButtonType.Primary;
            this.bRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bRefresh.DangerColor = Color.FromArgb(220, 38, 38);
            this.bRefresh.DefaultColor = Color.FromArgb(29, 78, 216);
            this.bRefresh.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.bRefresh.HoverTextColor = Color.White;
            this.bRefresh.InfoColor = Color.FromArgb(107, 114, 128);
            this.bRefresh.Location = new Point(805, 102);
            this.bRefresh.Name = "bRefresh";
            this.bRefresh.PrimaryColor = Color.FromArgb(29, 78, 216);
            this.bRefresh.Size = new Size(135, 42);
            this.bRefresh.SuccessColor = Color.FromArgb(22, 163, 74);
            this.bRefresh.TabIndex = 5;
            this.bRefresh.Text = "Refresh";
            this.bRefresh.TextColor = Color.White;
            this.bRefresh.WarningColor = Color.FromArgb(217, 119, 6);
            // 
            // dgvTransactions
            // 
            this.dgvTransactions.AllowUserToAddRows = false;
            this.dgvTransactions.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(249, 250, 251);
            this.dgvTransactions.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvTransactions.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvTransactions.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTransactions.BackgroundColor = Color.White;
            this.dgvTransactions.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvTransactions.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            this.dgvTransactions.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvTransactions.ColumnHeadersHeight = 40;
            this.dgvTransactions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvTransactions.ContextMenuStrip = this.cmsTransactions;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle3.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(239, 246, 255);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(29, 78, 216);
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvTransactions.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvTransactions.EnableHeadersVisualStyles = false;
            this.dgvTransactions.GridColor = Color.FromArgb(229, 231, 235);
            this.dgvTransactions.Location = new Point(20, 153);
            this.dgvTransactions.MultiSelect = false;
            this.dgvTransactions.Name = "dgvTransactions";
            this.dgvTransactions.ReadOnly = true;
            this.dgvTransactions.RowHeadersVisible = false;
            this.dgvTransactions.RowHeadersWidth = 51;
            this.dgvTransactions.RowTemplate.Height = 36;
            this.dgvTransactions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTransactions.Size = new Size(920, 410);
            this.dgvTransactions.TabIndex = 6;
            // 
            // cmsTransactions
            // 
            this.cmsTransactions.BackColor = Color.White;
            this.cmsTransactions.Font = new Font("Segoe UI", 9.5F);
            this.cmsTransactions.ImageScalingSize = new Size(20, 20);
            this.cmsTransactions.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.tsmShowDetails });
            this.cmsTransactions.Name = "cmsTransactions";
            this.cmsTransactions.Size = new Size(190, 32);
            // 
            // tsmShowDetails
            // 
            this.tsmShowDetails.Name = "tsmShowDetails";
            this.tsmShowDetails.Size = new Size(189, 26);
            this.tsmShowDetails.Text = "Show Details";
            // 
            // lbCount
            // 
            this.lbCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lbCount.AutoSize = true;
            this.lbCount.BackColor = Color.FromArgb(243, 244, 246);
            this.lbCount.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lbCount.ForeColor = Color.FromArgb(107, 114, 128);
            this.lbCount.Location = new Point(20, 588);
            this.lbCount.Name = "lbCount";
            this.lbCount.Size = new Size(127, 23);
            this.lbCount.TabIndex = 7;
            this.lbCount.Text = "Total Records :";
            // 
            // tlbCount
            // 
            this.tlbCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.tlbCount.AutoSize = true;
            this.tlbCount.BackColor = Color.FromArgb(239, 246, 255);
            this.tlbCount.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.tlbCount.ForeColor = Color.FromArgb(29, 78, 216);
            this.tlbCount.Location = new Point(155, 588);
            this.tlbCount.Name = "tlbCount";
            this.tlbCount.Size = new Size(20, 23);
            this.tlbCount.TabIndex = 8;
            this.tlbCount.Text = "0";
            // 
            // bClose
            // 
            this.bClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.bClose.BorderColor = Color.FromArgb(209, 213, 219);
            this.bClose.ButtonType = ReaLTaiizor.Util.HopeButtonType.Info;
            this.bClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bClose.DangerColor = Color.FromArgb(220, 38, 38);
            this.bClose.DefaultColor = Color.FromArgb(107, 114, 128);
            this.bClose.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            this.bClose.HoverTextColor = Color.White;
            this.bClose.InfoColor = Color.FromArgb(107, 114, 128);
            this.bClose.Location = new Point(820, 582);
            this.bClose.Name = "bClose";
            this.bClose.PrimaryColor = Color.FromArgb(29, 78, 216);
            this.bClose.Size = new Size(120, 40);
            this.bClose.SuccessColor = Color.FromArgb(22, 163, 74);
            this.bClose.TabIndex = 9;
            this.bClose.Text = "Close";
            this.bClose.TextColor = Color.White;
            this.bClose.WarningColor = Color.FromArgb(217, 119, 6);
            // 
            // frmInventoryTransactions
            // 
            this.AutoScaleDimensions = new SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(243, 244, 246);
            this.ClientSize = new Size(960, 640);
            this.Controls.Add(this.bClose);
            this.Controls.Add(this.tlbCount);
            this.Controls.Add(this.lbCount);
            this.Controls.Add(this.dgvTransactions);
            this.Controls.Add(this.bRefresh);
            this.Controls.Add(this.dtpTo);
            this.Controls.Add(this.lblTo);
            this.Controls.Add(this.dtpFrom);
            this.Controls.Add(this.lblFrom);
            this.Controls.Add(this.ibHeader);
            this.Font = new Font("Segoe UI", 9F);
            this.Name = "frmInventoryTransactions";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Inventory Transactions";
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransactions)).EndInit();
            this.cmsTransactions.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private FontAwesome.Sharp.IconButton ibHeader;
        private ReaLTaiizor.Controls.CrownLabel lblFrom;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private ReaLTaiizor.Controls.CrownLabel lblTo;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private ReaLTaiizor.Controls.HopeButton bRefresh;
        private System.Windows.Forms.DataGridView dgvTransactions;
        private System.Windows.Forms.ContextMenuStrip cmsTransactions;
        private System.Windows.Forms.ToolStripMenuItem tsmShowDetails;
        private ReaLTaiizor.Controls.CrownLabel lbCount;
        private ReaLTaiizor.Controls.CrownLabel tlbCount;
        private ReaLTaiizor.Controls.HopeButton bClose;
    }
}