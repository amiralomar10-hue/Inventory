using System;
using System.Drawing;
using System.Windows.Forms;
namespace PL.Adjustments
{
    partial class frmStockAdjustments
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
            this.ibStockAdjustments = new FontAwesome.Sharp.IconButton();
            this.cmbTypeFilter = new System.Windows.Forms.ComboBox();
            this.lblTypeFilter = new ReaLTaiizor.Controls.CrownLabel();
            this.dgvStockAdjustments = new System.Windows.Forms.DataGridView();
            this.cmsStockAdjustments = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tsmShowDetails = new System.Windows.Forms.ToolStripMenuItem();
            this.bAdd = new ReaLTaiizor.Controls.HopeButton();
            this.bClose = new ReaLTaiizor.Controls.HopeButton();
            this.lbCount = new ReaLTaiizor.Controls.CrownLabel();
            this.tlbCount = new ReaLTaiizor.Controls.CrownLabel();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStockAdjustments)).BeginInit();
            this.cmsStockAdjustments.SuspendLayout();
            this.SuspendLayout();
            // 
            // ibStockAdjustments
            // 
            this.ibStockAdjustments.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ibStockAdjustments.BackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.ibStockAdjustments.FlatAppearance.BorderSize = 0;
            this.ibStockAdjustments.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ibStockAdjustments.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.ibStockAdjustments.ForeColor = System.Drawing.Color.White;
            this.ibStockAdjustments.IconChar = FontAwesome.Sharp.IconChar.SlidersH;
            this.ibStockAdjustments.IconColor = System.Drawing.Color.FromArgb(56, 189, 248);
            this.ibStockAdjustments.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.ibStockAdjustments.IconSize = 36;
            this.ibStockAdjustments.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ibStockAdjustments.Location = new System.Drawing.Point(20, 16);
            this.ibStockAdjustments.Name = "ibStockAdjustments";
            this.ibStockAdjustments.Padding = new System.Windows.Forms.Padding(18, 0, 18, 0);
            this.ibStockAdjustments.Size = new System.Drawing.Size(920, 70);
            this.ibStockAdjustments.TabIndex = 0;
            this.ibStockAdjustments.Text = "Stock Adjustments Management";
            this.ibStockAdjustments.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ibStockAdjustments.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.ibStockAdjustments.UseVisualStyleBackColor = false;
            // 
            // lblTypeFilter
            // 
            this.lblTypeFilter.AutoSize = true;
            this.lblTypeFilter.BackColor = System.Drawing.Color.FromArgb(243, 244, 246);
            this.lblTypeFilter.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTypeFilter.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblTypeFilter.Location = new System.Drawing.Point(20, 112);
            this.lblTypeFilter.Name = "lblTypeFilter";
            this.lblTypeFilter.Size = new System.Drawing.Size(55, 23);
            this.lblTypeFilter.TabIndex = 6;
            this.lblTypeFilter.Text = "Type :";
            // 
            // cmbTypeFilter
            // 
            this.cmbTypeFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTypeFilter.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbTypeFilter.FormattingEnabled = true;
            this.cmbTypeFilter.Location = new System.Drawing.Point(82, 108);
            this.cmbTypeFilter.Name = "cmbTypeFilter";
            this.cmbTypeFilter.Size = new System.Drawing.Size(180, 31);
            this.cmbTypeFilter.TabIndex = 7;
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
            this.bAdd.Text = "+ New Adjustment";
            this.bAdd.TextColor = System.Drawing.Color.White;
            this.bAdd.WarningColor = System.Drawing.Color.FromArgb(217, 119, 6);
            // 
            // dgvStockAdjustments
            // 
            this.dgvStockAdjustments.AllowUserToAddRows = false;
            this.dgvStockAdjustments.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(249, 250, 251);
            this.dgvStockAdjustments.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvStockAdjustments.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvStockAdjustments.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStockAdjustments.BackgroundColor = System.Drawing.Color.White;
            this.dgvStockAdjustments.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvStockAdjustments.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            this.dgvStockAdjustments.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvStockAdjustments.ColumnHeadersHeight = 40;
            this.dgvStockAdjustments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvStockAdjustments.ContextMenuStrip = this.cmsStockAdjustments;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle3.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(239, 246, 255);
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(29, 78, 216);
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvStockAdjustments.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvStockAdjustments.EnableHeadersVisualStyles = false;
            this.dgvStockAdjustments.GridColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.dgvStockAdjustments.Location = new System.Drawing.Point(20, 153);
            this.dgvStockAdjustments.MultiSelect = false;
            this.dgvStockAdjustments.Name = "dgvStockAdjustments";
            this.dgvStockAdjustments.ReadOnly = true;
            this.dgvStockAdjustments.RowHeadersVisible = false;
            this.dgvStockAdjustments.RowHeadersWidth = 51;
            this.dgvStockAdjustments.RowTemplate.Height = 36;
            this.dgvStockAdjustments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStockAdjustments.Size = new System.Drawing.Size(920, 410);
            this.dgvStockAdjustments.TabIndex = 2;
            // 
            // cmsStockAdjustments
            // 
            this.cmsStockAdjustments.BackColor = System.Drawing.Color.White;
            this.cmsStockAdjustments.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmsStockAdjustments.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.cmsStockAdjustments.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmShowDetails});
            this.cmsStockAdjustments.Name = "cmsStockAdjustments";
            this.cmsStockAdjustments.Size = new System.Drawing.Size(210, 32);
            // 
            // tsmShowDetails
            // 
            this.tsmShowDetails.Name = "tsmShowDetails";
            this.tsmShowDetails.Size = new System.Drawing.Size(209, 26);
            this.tsmShowDetails.Text = "Show Adjustment Details";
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
            // frmStockAdjustments
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(243, 244, 246);
            this.ClientSize = new System.Drawing.Size(960, 640);
            this.Controls.Add(this.cmbTypeFilter);
            this.Controls.Add(this.lblTypeFilter);
            this.Controls.Add(this.bClose);
            this.Controls.Add(this.tlbCount);
            this.Controls.Add(this.lbCount);
            this.Controls.Add(this.dgvStockAdjustments);
            this.Controls.Add(this.bAdd);
            this.Controls.Add(this.ibStockAdjustments);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "frmStockAdjustments";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Stock Adjustments";
            ((System.ComponentModel.ISupportInitialize)(this.dgvStockAdjustments)).EndInit();
            this.cmsStockAdjustments.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private FontAwesome.Sharp.IconButton ibStockAdjustments;
        private System.Windows.Forms.ComboBox cmbTypeFilter;
        private ReaLTaiizor.Controls.CrownLabel lblTypeFilter;
        private System.Windows.Forms.DataGridView dgvStockAdjustments;
        private System.Windows.Forms.ContextMenuStrip cmsStockAdjustments;
        private System.Windows.Forms.ToolStripMenuItem tsmShowDetails;
        private ReaLTaiizor.Controls.HopeButton bAdd;
        private ReaLTaiizor.Controls.HopeButton bClose;
        private ReaLTaiizor.Controls.CrownLabel lbCount;
        private ReaLTaiizor.Controls.CrownLabel tlbCount;
    }
}