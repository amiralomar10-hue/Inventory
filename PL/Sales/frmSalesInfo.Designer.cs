using System;

namespace PL.Sales
{
    partial class frmSalesInfo
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle s1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle s2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle s3 = new System.Windows.Forms.DataGridViewCellStyle();

            this.iBInvoiceInfo = new FontAwesome.Sharp.IconButton();
            this.gbHeader = new System.Windows.Forms.GroupBox();
            this.lbUserValue = new ReaLTaiizor.Controls.CrownLabel();
            this.lbUser = new ReaLTaiizor.Controls.CrownLabel();
            this.dtpInvoiceDate = new System.Windows.Forms.DateTimePicker();
            this.lbDate = new ReaLTaiizor.Controls.CrownLabel();
            this.cbBranch = new System.Windows.Forms.ComboBox();
            this.lbBranch = new ReaLTaiizor.Controls.CrownLabel();
            this.gbDetails = new System.Windows.Forms.GroupBox();
            this.bRemoveItem = new ReaLTaiizor.Controls.HopeButton();
            this.bAddItem = new ReaLTaiizor.Controls.HopeButton();
            this.txtUnitPrice = new System.Windows.Forms.TextBox();
            this.lbUnitPrice = new ReaLTaiizor.Controls.CrownLabel();
            this.nudQuantity = new System.Windows.Forms.NumericUpDown();
            this.lbQuantity = new ReaLTaiizor.Controls.CrownLabel();
            this.cbProduct = new System.Windows.Forms.ComboBox();
            this.lbProduct = new ReaLTaiizor.Controls.CrownLabel();
            this.dgvDetails = new System.Windows.Forms.DataGridView();
            this.lbTotalTitle = new ReaLTaiizor.Controls.CrownLabel();
            this.tlbTotalAmount = new ReaLTaiizor.Controls.CrownLabel();
            this.bSave = new ReaLTaiizor.Controls.HopeButton();
            this.bClose = new ReaLTaiizor.Controls.HopeButton();

            this.gbHeader.SuspendLayout();
            this.gbDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetails)).BeginInit();
            this.SuspendLayout();

            // iBInvoiceInfo
            this.iBInvoiceInfo.BackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.iBInvoiceInfo.FlatAppearance.BorderSize = 0;
            this.iBInvoiceInfo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iBInvoiceInfo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.iBInvoiceInfo.ForeColor = System.Drawing.Color.White;
            this.iBInvoiceInfo.IconChar = FontAwesome.Sharp.IconChar.Receipt;
            this.iBInvoiceInfo.IconColor = System.Drawing.Color.FromArgb(29, 78, 216);
            this.iBInvoiceInfo.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iBInvoiceInfo.IconSize = 36;
            this.iBInvoiceInfo.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.iBInvoiceInfo.Location = new System.Drawing.Point(24, 18);
            this.iBInvoiceInfo.Name = "iBInvoiceInfo";
            this.iBInvoiceInfo.Padding = new System.Windows.Forms.Padding(18, 0, 18, 0);
            this.iBInvoiceInfo.Size = new System.Drawing.Size(1214, 62);
            this.iBInvoiceInfo.Text = "Sale Invoice Details";
            this.iBInvoiceInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.iBInvoiceInfo.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.iBInvoiceInfo.UseVisualStyleBackColor = false;

            // gbHeader
            this.gbHeader.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.gbHeader.BackColor = System.Drawing.Color.White;
            this.gbHeader.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lbUserValue, this.lbUser, this.dtpInvoiceDate, this.lbDate, this.cbBranch, this.lbBranch });
            this.gbHeader.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.gbHeader.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.gbHeader.Location = new System.Drawing.Point(24, 94);
            this.gbHeader.Name = "gbHeader";
            this.gbHeader.Size = new System.Drawing.Size(1214, 118);
            this.gbHeader.Text = "Invoice Header";

            this.lbBranch.AutoSize = true;
            this.lbBranch.Location = new System.Drawing.Point(22, 34);
            this.lbBranch.Text = "Branch :";
            this.cbBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbBranch.Location = new System.Drawing.Point(22, 59);
            this.cbBranch.Size = new System.Drawing.Size(320, 29);

            this.lbDate.AutoSize = true;
            this.lbDate.Location = new System.Drawing.Point(374, 34);
            this.lbDate.Text = "Date :";
            this.dtpInvoiceDate.Enabled = false;
            this.dtpInvoiceDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpInvoiceDate.Location = new System.Drawing.Point(374, 59);
            this.dtpInvoiceDate.Size = new System.Drawing.Size(210, 29);

            this.lbUser.AutoSize = true;
            this.lbUser.Location = new System.Drawing.Point(620, 34);
            this.lbUser.Text = "Created By :";
            this.lbUserValue.AutoSize = true;
            this.lbUserValue.BackColor = System.Drawing.Color.FromArgb(239, 246, 255);
            this.lbUserValue.ForeColor = System.Drawing.Color.FromArgb(29, 78, 216);
            this.lbUserValue.Location = new System.Drawing.Point(620, 64);
            this.lbUserValue.Text = "CurrentUser";

            // gbDetails
            this.gbDetails.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.gbDetails.BackColor = System.Drawing.Color.White;
            this.gbDetails.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.bRemoveItem, this.bAddItem, this.txtUnitPrice, this.lbUnitPrice,
                this.nudQuantity, this.lbQuantity, this.cbProduct, this.lbProduct, this.dgvDetails });
            this.gbDetails.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.gbDetails.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.gbDetails.Location = new System.Drawing.Point(24, 226);
            this.gbDetails.Name = "gbDetails";
            this.gbDetails.Size = new System.Drawing.Size(1214, 424);
            this.gbDetails.Text = "Invoice Items";

            this.lbProduct.AutoSize = true;
            this.lbProduct.Location = new System.Drawing.Point(22, 34);
            this.lbProduct.Text = "Product :";
            this.cbProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbProduct.Location = new System.Drawing.Point(22, 59);
            this.cbProduct.Size = new System.Drawing.Size(340, 29);
            this.cbProduct.SelectedIndexChanged += new System.EventHandler(this.cbProduct_SelectedIndexChanged);

            this.lbQuantity.AutoSize = true;
            this.lbQuantity.Location = new System.Drawing.Point(384, 34);
            this.lbQuantity.Text = "Quantity :";
            this.nudQuantity.Location = new System.Drawing.Point(384, 59);
            this.nudQuantity.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.nudQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudQuantity.Size = new System.Drawing.Size(130, 29);
            this.nudQuantity.Value = 1;

            this.lbUnitPrice.AutoSize = true;
            this.lbUnitPrice.Location = new System.Drawing.Point(536, 34);
            this.lbUnitPrice.Text = "Unit Price :";
            this.txtUnitPrice.Location = new System.Drawing.Point(536, 59);
            this.txtUnitPrice.ReadOnly = true;
            this.txtUnitPrice.Size = new System.Drawing.Size(160, 29);

            this.bAddItem.ButtonType = ReaLTaiizor.Util.HopeButtonType.Primary;
            this.bAddItem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bAddItem.Location = new System.Drawing.Point(720, 56);
            this.bAddItem.Size = new System.Drawing.Size(140, 38);
            this.bAddItem.Text = "+ Add Item";
            this.bAddItem.TextColor = System.Drawing.Color.White;
            this.bAddItem.Click += new System.EventHandler(this.bAddItem_Click);

            this.bRemoveItem.ButtonType = ReaLTaiizor.Util.HopeButtonType.Danger;
            this.bRemoveItem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bRemoveItem.Location = new System.Drawing.Point(874, 56);
            this.bRemoveItem.Size = new System.Drawing.Size(130, 38);
            this.bRemoveItem.Text = "Remove";
            this.bRemoveItem.TextColor = System.Drawing.Color.White;
            this.bRemoveItem.Click += new System.EventHandler(this.bRemoveItem_Click);

            // dgvDetails
            this.dgvDetails.AllowUserToAddRows = false;
            this.dgvDetails.AllowUserToDeleteRows = false;
            s1.BackColor = System.Drawing.Color.FromArgb(249, 250, 251);
            this.dgvDetails.AlternatingRowsDefaultCellStyle = s1;
            this.dgvDetails.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dgvDetails.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDetails.BackgroundColor = System.Drawing.Color.White;
            s2.BackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            s2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            s2.ForeColor = System.Drawing.Color.White;
            this.dgvDetails.ColumnHeadersDefaultCellStyle = s2;
            this.dgvDetails.ColumnHeadersHeight = 40;
            this.dgvDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            s3.BackColor = System.Drawing.Color.White;
            s3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            s3.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.dgvDetails.DefaultCellStyle = s3;
            this.dgvDetails.EnableHeadersVisualStyles = false;
            this.dgvDetails.Location = new System.Drawing.Point(18, 112);
            this.dgvDetails.MultiSelect = false;
            this.dgvDetails.ReadOnly = true;
            this.dgvDetails.RowHeadersVisible = false;
            this.dgvDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDetails.Size = new System.Drawing.Size(1178, 294);

            // Footer
            this.lbTotalTitle.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.lbTotalTitle.AutoSize = true;
            this.lbTotalTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lbTotalTitle.Location = new System.Drawing.Point(24, 674);
            this.lbTotalTitle.Text = "Total Amount :";

            this.tlbTotalAmount.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.tlbTotalAmount.AutoSize = true;
            this.tlbTotalAmount.BackColor = System.Drawing.Color.FromArgb(239, 246, 255);
            this.tlbTotalAmount.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.tlbTotalAmount.ForeColor = System.Drawing.Color.FromArgb(29, 78, 216);
            this.tlbTotalAmount.Location = new System.Drawing.Point(162, 674);
            this.tlbTotalAmount.Text = "0.00";

            this.bSave.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.bSave.ButtonType = ReaLTaiizor.Util.HopeButtonType.Success;
            this.bSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bSave.Location = new System.Drawing.Point(944, 666);
            this.bSave.Size = new System.Drawing.Size(160, 40);
            this.bSave.Text = "Save Invoice";
            this.bSave.TextColor = System.Drawing.Color.White;
            this.bSave.Click += new System.EventHandler(this.bSave_Click);

            this.bClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.bClose.ButtonType = ReaLTaiizor.Util.HopeButtonType.Info;
            this.bClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bClose.Location = new System.Drawing.Point(1118, 666);
            this.bClose.Size = new System.Drawing.Size(120, 40);
            this.bClose.Text = "Close";
            this.bClose.TextColor = System.Drawing.Color.White;
            this.bClose.Click += new System.EventHandler(this.bClose_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(243, 244, 246);
            this.ClientSize = new System.Drawing.Size(1262, 725);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.bClose, this.bSave, this.tlbTotalAmount, this.lbTotalTitle, this.gbDetails, this.gbHeader, this.iBInvoiceInfo });
            this.Name = "frmSalesInfo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sale Invoice";
            this.Load += new System.EventHandler(this.frmSalesInfo_Load);

            this.gbHeader.ResumeLayout(false);
            this.gbHeader.PerformLayout();
            this.gbDetails.ResumeLayout(false);
            this.gbDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetails)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private FontAwesome.Sharp.IconButton iBInvoiceInfo;
        private System.Windows.Forms.GroupBox gbHeader;
        private ReaLTaiizor.Controls.CrownLabel lbUserValue, lbUser, lbDate, lbBranch, lbUnitPrice, lbQuantity, lbProduct, lbTotalTitle, tlbTotalAmount;
        private System.Windows.Forms.DateTimePicker dtpInvoiceDate;
        private System.Windows.Forms.ComboBox cbBranch, cbProduct;
        private System.Windows.Forms.GroupBox gbDetails;
        private ReaLTaiizor.Controls.HopeButton bRemoveItem, bAddItem, bSave, bClose;
        private System.Windows.Forms.TextBox txtUnitPrice;
        private System.Windows.Forms.NumericUpDown nudQuantity;
        private System.Windows.Forms.DataGridView dgvDetails;
    }
}