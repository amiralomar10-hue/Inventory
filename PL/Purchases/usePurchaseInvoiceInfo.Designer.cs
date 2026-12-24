using System;

namespace PL.Purchases
{
    partial class usePurchaseInvoiceInfo
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.GroupBox gbHeader;
        private ReaLTaiizor.Controls.CrownLabel lbInvoiceIdTitle;
        private ReaLTaiizor.Controls.CrownLabel lbInvoiceIdValue;
        private ReaLTaiizor.Controls.CrownLabel lbSupplierTitle;
        private ReaLTaiizor.Controls.CrownLabel lbSupplierValue;
        private ReaLTaiizor.Controls.CrownLabel lbBranchTitle;
        private ReaLTaiizor.Controls.CrownLabel lbBranchValue;
        private ReaLTaiizor.Controls.CrownLabel lbDateTitle;
        private ReaLTaiizor.Controls.CrownLabel lbDateValue;
        private ReaLTaiizor.Controls.CrownLabel lbCreatedByTitle;
        private ReaLTaiizor.Controls.CrownLabel lbCreatedByValue;
        private System.Windows.Forms.GroupBox gbItems;
        private System.Windows.Forms.DataGridView dgvItems;
        private System.Windows.Forms.Panel pnlFooter;
        private ReaLTaiizor.Controls.CrownLabel lbTotalTitle;
        private ReaLTaiizor.Controls.CrownLabel lbTotalValue;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Drawing.Color titleColor = System.Drawing.Color.FromArgb(75, 85, 99);
            System.Drawing.Color valueColor = System.Drawing.Color.FromArgb(17, 24, 39);
            System.Drawing.Color accentBlue = System.Drawing.Color.FromArgb(29, 78, 216);
            System.Drawing.Color accentGreen = System.Drawing.Color.FromArgb(22, 163, 74);

            this.gbHeader = new System.Windows.Forms.GroupBox();
            this.lbInvoiceIdTitle = new ReaLTaiizor.Controls.CrownLabel();
            this.lbInvoiceIdValue = new ReaLTaiizor.Controls.CrownLabel();
            this.lbSupplierTitle = new ReaLTaiizor.Controls.CrownLabel();
            this.lbSupplierValue = new ReaLTaiizor.Controls.CrownLabel();
            this.lbBranchTitle = new ReaLTaiizor.Controls.CrownLabel();
            this.lbBranchValue = new ReaLTaiizor.Controls.CrownLabel();
            this.lbDateTitle = new ReaLTaiizor.Controls.CrownLabel();
            this.lbDateValue = new ReaLTaiizor.Controls.CrownLabel();
            this.lbCreatedByTitle = new ReaLTaiizor.Controls.CrownLabel();
            this.lbCreatedByValue = new ReaLTaiizor.Controls.CrownLabel();
            this.gbItems = new System.Windows.Forms.GroupBox();
            this.dgvItems = new System.Windows.Forms.DataGridView();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.lbTotalTitle = new ReaLTaiizor.Controls.CrownLabel();
            this.lbTotalValue = new ReaLTaiizor.Controls.CrownLabel();

            this.gbHeader.SuspendLayout();
            this.gbItems.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).BeginInit();
            this.SuspendLayout();

            // gbHeader
            this.gbHeader.BackColor = System.Drawing.Color.White;
            this.gbHeader.Controls.Add(this.lbInvoiceIdTitle);
            this.gbHeader.Controls.Add(this.lbInvoiceIdValue);
            this.gbHeader.Controls.Add(this.lbSupplierTitle);
            this.gbHeader.Controls.Add(this.lbSupplierValue);
            this.gbHeader.Controls.Add(this.lbBranchTitle);
            this.gbHeader.Controls.Add(this.lbBranchValue);
            this.gbHeader.Controls.Add(this.lbDateTitle);
            this.gbHeader.Controls.Add(this.lbDateValue);
            this.gbHeader.Controls.Add(this.lbCreatedByTitle);
            this.gbHeader.Controls.Add(this.lbCreatedByValue);
            this.gbHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.gbHeader.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.gbHeader.ForeColor = valueColor;
            this.gbHeader.Location = new System.Drawing.Point(0, 0);
            this.gbHeader.Name = "gbHeader";
            this.gbHeader.Size = new System.Drawing.Size(960, 112);
            this.gbHeader.TabStop = false;
            this.gbHeader.Text = "Invoice Info";

            // lbInvoiceIdTitle
            this.lbInvoiceIdTitle.AutoSize = true;
            this.lbInvoiceIdTitle.BackColor = System.Drawing.Color.White;
            this.lbInvoiceIdTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lbInvoiceIdTitle.ForeColor = titleColor;
            this.lbInvoiceIdTitle.Location = new System.Drawing.Point(22, 34);
            this.lbInvoiceIdTitle.Name = "lbInvoiceIdTitle";
            this.lbInvoiceIdTitle.Text = "Invoice # :";

            // lbInvoiceIdValue
            this.lbInvoiceIdValue.AutoSize = true;
            this.lbInvoiceIdValue.BackColor = System.Drawing.Color.White;
            this.lbInvoiceIdValue.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lbInvoiceIdValue.ForeColor = accentBlue;
            this.lbInvoiceIdValue.Location = new System.Drawing.Point(22, 62);
            this.lbInvoiceIdValue.Name = "lbInvoiceIdValue";
            this.lbInvoiceIdValue.Text = "-";

            // lbSupplierTitle
            this.lbSupplierTitle.AutoSize = true;
            this.lbSupplierTitle.BackColor = System.Drawing.Color.White;
            this.lbSupplierTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lbSupplierTitle.ForeColor = titleColor;
            this.lbSupplierTitle.Location = new System.Drawing.Point(170, 34);
            this.lbSupplierTitle.Name = "lbSupplierTitle";
            this.lbSupplierTitle.Text = "Supplier :";

            // lbSupplierValue
            this.lbSupplierValue.AutoSize = true;
            this.lbSupplierValue.BackColor = System.Drawing.Color.White;
            this.lbSupplierValue.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lbSupplierValue.ForeColor = valueColor;
            this.lbSupplierValue.Location = new System.Drawing.Point(170, 62);
            this.lbSupplierValue.Name = "lbSupplierValue";
            this.lbSupplierValue.Text = "-";

            // lbBranchTitle
            this.lbBranchTitle.AutoSize = true;
            this.lbBranchTitle.BackColor = System.Drawing.Color.White;
            this.lbBranchTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lbBranchTitle.ForeColor = titleColor;
            this.lbBranchTitle.Location = new System.Drawing.Point(390, 34);
            this.lbBranchTitle.Name = "lbBranchTitle";
            this.lbBranchTitle.Text = "Branch :";

            // lbBranchValue
            this.lbBranchValue.AutoSize = true;
            this.lbBranchValue.BackColor = System.Drawing.Color.White;
            this.lbBranchValue.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lbBranchValue.ForeColor = valueColor;
            this.lbBranchValue.Location = new System.Drawing.Point(390, 62);
            this.lbBranchValue.Name = "lbBranchValue";
            this.lbBranchValue.Text = "-";

            // lbDateTitle
            this.lbDateTitle.AutoSize = true;
            this.lbDateTitle.BackColor = System.Drawing.Color.White;
            this.lbDateTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lbDateTitle.ForeColor = titleColor;
            this.lbDateTitle.Location = new System.Drawing.Point(570, 34);
            this.lbDateTitle.Name = "lbDateTitle";
            this.lbDateTitle.Text = "Date :";

            // lbDateValue
            this.lbDateValue.AutoSize = true;
            this.lbDateValue.BackColor = System.Drawing.Color.White;
            this.lbDateValue.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lbDateValue.ForeColor = valueColor;
            this.lbDateValue.Location = new System.Drawing.Point(570, 62);
            this.lbDateValue.Name = "lbDateValue";
            this.lbDateValue.Text = "-";

            // lbCreatedByTitle
            this.lbCreatedByTitle.AutoSize = true;
            this.lbCreatedByTitle.BackColor = System.Drawing.Color.White;
            this.lbCreatedByTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lbCreatedByTitle.ForeColor = titleColor;
            this.lbCreatedByTitle.Location = new System.Drawing.Point(730, 34);
            this.lbCreatedByTitle.Name = "lbCreatedByTitle";
            this.lbCreatedByTitle.Text = "Created By :";

            // lbCreatedByValue
            this.lbCreatedByValue.AutoSize = true;
            this.lbCreatedByValue.BackColor = System.Drawing.Color.White;
            this.lbCreatedByValue.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lbCreatedByValue.ForeColor = accentBlue;
            this.lbCreatedByValue.Location = new System.Drawing.Point(730, 62);
            this.lbCreatedByValue.Name = "lbCreatedByValue";
            this.lbCreatedByValue.Text = "-";

            // gbItems
            this.gbItems.BackColor = System.Drawing.Color.White;
            this.gbItems.Controls.Add(this.dgvItems);
            this.gbItems.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbItems.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.gbItems.ForeColor = valueColor;
            this.gbItems.Name = "gbItems";
            this.gbItems.Padding = new System.Windows.Forms.Padding(12, 20, 12, 12);
            this.gbItems.Text = "Invoice Items";

            // dgvItems
            this.dgvItems.AllowUserToAddRows = false;
            this.dgvItems.AllowUserToDeleteRows = false;
            this.dgvItems.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvItems.BackgroundColor = System.Drawing.Color.White;
            this.dgvItems.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvItems.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvItems.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvItems.ColumnHeadersHeight = 38;
            this.dgvItems.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvItems.EnableHeadersVisualStyles = false;
            this.dgvItems.Name = "dgvItems";
            this.dgvItems.ReadOnly = true;
            this.dgvItems.RowHeadersVisible = false;
            this.dgvItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            // pnlFooter
            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(249, 250, 251);
            this.pnlFooter.Controls.Add(this.lbTotalTitle);
            this.pnlFooter.Controls.Add(this.lbTotalValue);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Height = 56;
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Padding = new System.Windows.Forms.Padding(16, 12, 24, 12);

            // lbTotalTitle
            this.lbTotalTitle.Anchor = System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Top;
            this.lbTotalTitle.AutoSize = true;
            this.lbTotalTitle.BackColor = System.Drawing.Color.FromArgb(249, 250, 251);
            this.lbTotalTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lbTotalTitle.ForeColor = titleColor;
            this.lbTotalTitle.Location = new System.Drawing.Point(690, 16);
            this.lbTotalTitle.Name = "lbTotalTitle";
            this.lbTotalTitle.Text = "Total Amount :";

            // lbTotalValue
            this.lbTotalValue.Anchor = System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Top;
            this.lbTotalValue.AutoSize = true;
            this.lbTotalValue.BackColor = System.Drawing.Color.FromArgb(249, 250, 251);
            this.lbTotalValue.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this.lbTotalValue.ForeColor = accentGreen;
            this.lbTotalValue.Location = new System.Drawing.Point(835, 16);
            this.lbTotalValue.Name = "lbTotalValue";
            this.lbTotalValue.Text = "0.00";

            // usePurchaseInvoiceInfo
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(243, 244, 246);
            this.Controls.Add(this.gbItems);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.gbHeader);
            this.Name = "usePurchaseInvoiceInfo";
            this.Size = new System.Drawing.Size(960, 460);

            this.gbHeader.ResumeLayout(false);
            this.gbHeader.PerformLayout();
            this.gbItems.ResumeLayout(false);
            this.pnlFooter.ResumeLayout(false);
            this.pnlFooter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).EndInit();
            this.ResumeLayout(false);
        }
    }
}