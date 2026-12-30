using System;
using System.Drawing;

namespace PL.Returns
{
    partial class frmSaleReturns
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
            this.ibSaleReturns = new FontAwesome.Sharp.IconButton();
            this.lblInvoiceFilter = new ReaLTaiizor.Controls.CrownLabel();
            this.txtInvoiceFilter = new System.Windows.Forms.TextBox();
            this.bFilter = new ReaLTaiizor.Controls.HopeButton();
            this.bAdd = new ReaLTaiizor.Controls.HopeButton();
            this.dgvSaleReturns = new System.Windows.Forms.DataGridView();
            this.cmsSaleReturns = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tsmShowDetails = new System.Windows.Forms.ToolStripMenuItem();
            this.lbCount = new ReaLTaiizor.Controls.CrownLabel();
            this.tlbCount = new ReaLTaiizor.Controls.CrownLabel();
            this.bClose = new ReaLTaiizor.Controls.HopeButton();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSaleReturns)).BeginInit();
            this.cmsSaleReturns.SuspendLayout();
            this.SuspendLayout();
            // 
            // ibSaleReturns
            // 
            this.ibSaleReturns.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ibSaleReturns.BackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.ibSaleReturns.FlatAppearance.BorderSize = 0;
            this.ibSaleReturns.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ibSaleReturns.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.ibSaleReturns.ForeColor = System.Drawing.Color.White;
            this.ibSaleReturns.IconChar = FontAwesome.Sharp.IconChar.RotateLeft;
            this.ibSaleReturns.IconColor = System.Drawing.Color.FromArgb(56, 189, 248);
            this.ibSaleReturns.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.ibSaleReturns.IconSize = 36;
            this.ibSaleReturns.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ibSaleReturns.Location = new System.Drawing.Point(20, 16);
            this.ibSaleReturns.Name = "ibSaleReturns";
            this.ibSaleReturns.Padding = new System.Windows.Forms.Padding(18, 0, 18, 0);
            this.ibSaleReturns.Size = new System.Drawing.Size(920, 70);
            this.ibSaleReturns.TabIndex = 0;
            this.ibSaleReturns.Text = "Sale Returns Management";
            this.ibSaleReturns.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ibSaleReturns.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.ibSaleReturns.UseVisualStyleBackColor = false;
            // 
            // lblInvoiceFilter
            // 
            this.lblInvoiceFilter.AutoSize = true;
            this.lblInvoiceFilter.BackColor = System.Drawing.Color.FromArgb(243, 244, 246);
            this.lblInvoiceFilter.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblInvoiceFilter.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblInvoiceFilter.Location = new System.Drawing.Point(20, 112);
            this.lblInvoiceFilter.Name = "lblInvoiceFilter";
            this.lblInvoiceFilter.Size = new System.Drawing.Size(96, 23);
            this.lblInvoiceFilter.TabIndex = 6;
            this.lblInvoiceFilter.Text = "Invoice ID :";
            // 
            // txtInvoiceFilter
            // 
            this.txtInvoiceFilter.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtInvoiceFilter.Location = new System.Drawing.Point(124, 108);
            this.txtInvoiceFilter.Name = "txtInvoiceFilter";
            this.txtInvoiceFilter.Size = new System.Drawing.Size(140, 31);
            this.txtInvoiceFilter.TabIndex = 7;
            // 
            // bFilter
            // 
            this.bFilter.BorderColor = System.Drawing.Color.FromArgb(209, 213, 219);
            this.bFilter.ButtonType = ReaLTaiizor.Util.HopeButtonType.Info;
            this.bFilter.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bFilter.DangerColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.bFilter.DefaultColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.bFilter.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.bFilter.HoverTextColor = System.Drawing.Color.White;
            this.bFilter.InfoColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.bFilter.Location = new System.Drawing.Point(274, 104);
            this.bFilter.Name = "bFilter";
            this.bFilter.PrimaryColor = System.Drawing.Color.FromArgb(29, 78, 216);
            this.bFilter.Size = new System.Drawing.Size(100, 38);
            this.bFilter.SuccessColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.bFilter.TabIndex = 8;
            this.bFilter.Text = "Filter";
            this.bFilter.TextColor = System.Drawing.Color.White;
            this.bFilter.WarningColor = System.Drawing.Color.FromArgb(217, 119, 6);
            // 
            // bAdd
            // 
            this.bAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.bAdd.BorderColor = System.Drawing.Color.FromArgb(29, 78, 216);
            this.bAdd.ButtonType = ReaLTaiizor.Util.HopeButtonType.Primary;
            this.bAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bAdd.DangerColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.bAdd.DefaultColor = System.Drawing.Color.FromArgb(29, 78, 216);
            this.bAdd.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.bAdd.HoverTextColor = System.Drawing.Color.White;
            this.bAdd.InfoColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.bAdd.Location = new System.Drawing.Point(775, 102);
            this.bAdd.Name = "bAdd";
            this.bAdd.PrimaryColor = System.Drawing.Color.FromArgb(29, 78, 216);
            this.bAdd.Size = new System.Drawing.Size(165, 42);
            this.bAdd.SuccessColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.bAdd.TabIndex = 1;
            this.bAdd.Text = "+ New Return";
            this.bAdd.TextColor = System.Drawing.Color.White;
            this.bAdd.WarningColor = System.Drawing.Color.FromArgb(217, 119, 6);
            // 
            // dgvSaleReturns
            // 
            this.dgvSaleReturns.AllowUserToAddRows = false;
            this.dgvSaleReturns.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(249, 250, 251);
            this.dgvSaleReturns.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvSaleReturns.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvSaleReturns.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSaleReturns.BackgroundColor = System.Drawing.Color.White;
            this.dgvSaleReturns.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvSaleReturns.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            this.dgvSaleReturns.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvSaleReturns.ColumnHeadersHeight = 40;
            this.dgvSaleReturns.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvSaleReturns.ContextMenuStrip = this.cmsSaleReturns;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle3.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(239, 246, 255);
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(29, 78, 216);
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvSaleReturns.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvSaleReturns.EnableHeadersVisualStyles = false;
            this.dgvSaleReturns.GridColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.dgvSaleReturns.Location = new System.Drawing.Point(20, 153);
            this.dgvSaleReturns.MultiSelect = false;
            this.dgvSaleReturns.Name = "dgvSaleReturns";
            this.dgvSaleReturns.ReadOnly = true;
            this.dgvSaleReturns.RowHeadersVisible = false;
            this.dgvSaleReturns.RowHeadersWidth = 51;
            this.dgvSaleReturns.RowTemplate.Height = 36;
            this.dgvSaleReturns.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSaleReturns.Size = new System.Drawing.Size(920, 410);
            this.dgvSaleReturns.TabIndex = 2;
            // 
            // cmsSaleReturns
            // 
            this.cmsSaleReturns.BackColor = System.Drawing.Color.White;
            this.cmsSaleReturns.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmsSaleReturns.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.cmsSaleReturns.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmShowDetails});
            this.cmsSaleReturns.Name = "cmsSaleReturns";
            this.cmsSaleReturns.Size = new System.Drawing.Size(210, 32);
            // 
            // tsmShowDetails
            // 
            this.tsmShowDetails.Name = "tsmShowDetails";
            this.tsmShowDetails.Size = new System.Drawing.Size(209, 26);
            this.tsmShowDetails.Text = "Show Return Details";
            // 
            // lbCount
            // 
            this.lbCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lbCount.AutoSize = true;
            this.lbCount.BackColor = System.Drawing.Color.FromArgb(243, 244, 246);
            this.lbCount.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lbCount.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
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
            this.tlbCount.BackColor = System.Drawing.Color.FromArgb(239, 246, 255);
            this.tlbCount.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.tlbCount.ForeColor = System.Drawing.Color.FromArgb(29, 78, 216);
            this.tlbCount.Location = new System.Drawing.Point(155, 588);
            this.tlbCount.Name = "tlbCount";
            this.tlbCount.Size = new System.Drawing.Size(20, 23);
            this.tlbCount.TabIndex = 4;
            this.tlbCount.Text = "0";
            // 
            // bClose
            // 
            this.bClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.bClose.BorderColor = System.Drawing.Color.FromArgb(209, 213, 219);
            this.bClose.ButtonType = ReaLTaiizor.Util.HopeButtonType.Info;
            this.bClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bClose.DangerColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.bClose.DefaultColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.bClose.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.bClose.HoverTextColor = System.Drawing.Color.White;
            this.bClose.InfoColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.bClose.Location = new System.Drawing.Point(820, 582);
            this.bClose.Name = "bClose";
            this.bClose.PrimaryColor = System.Drawing.Color.FromArgb(29, 78, 216);
            this.bClose.Size = new System.Drawing.Size(120, 40);
            this.bClose.SuccessColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.bClose.TabIndex = 3;
            this.bClose.Text = "Close";
            this.bClose.TextColor = System.Drawing.Color.White;
            this.bClose.WarningColor = System.Drawing.Color.FromArgb(217, 119, 6);
            // 
            // frmSaleReturns
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(243, 244, 246);
            this.ClientSize = new System.Drawing.Size(960, 640);
            this.Controls.Add(this.bFilter);
            this.Controls.Add(this.txtInvoiceFilter);
            this.Controls.Add(this.lblInvoiceFilter);
            this.Controls.Add(this.bClose);
            this.Controls.Add(this.tlbCount);
            this.Controls.Add(this.lbCount);
            this.Controls.Add(this.dgvSaleReturns);
            this.Controls.Add(this.bAdd);
            this.Controls.Add(this.ibSaleReturns);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "frmSaleReturns";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sale Returns";
            ((System.ComponentModel.ISupportInitialize)(this.dgvSaleReturns)).EndInit();
            this.cmsSaleReturns.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private FontAwesome.Sharp.IconButton ibSaleReturns;
        private ReaLTaiizor.Controls.CrownLabel lblInvoiceFilter;
        private System.Windows.Forms.TextBox txtInvoiceFilter;
        private ReaLTaiizor.Controls.HopeButton bFilter;
        private ReaLTaiizor.Controls.HopeButton bAdd;
        private System.Windows.Forms.DataGridView dgvSaleReturns;
        private System.Windows.Forms.ContextMenuStrip cmsSaleReturns;
        private System.Windows.Forms.ToolStripMenuItem tsmShowDetails;
        private ReaLTaiizor.Controls.CrownLabel lbCount;
        private ReaLTaiizor.Controls.CrownLabel tlbCount;
        private ReaLTaiizor.Controls.HopeButton bClose;
    }
}