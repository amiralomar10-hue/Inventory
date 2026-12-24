namespace PL.Sales
{
    partial class uscSaleInvoiceInfo
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.gbMeta = new System.Windows.Forms.GroupBox();
            this.lbInvoiceID = new ReaLTaiizor.Controls.CrownLabel();
            this.lbBranch = new ReaLTaiizor.Controls.CrownLabel();
            this.lbUser = new ReaLTaiizor.Controls.CrownLabel();
            this.lbDate = new ReaLTaiizor.Controls.CrownLabel();
            this.lbStatus = new ReaLTaiizor.Controls.CrownLabel();
            this.lbTotal = new ReaLTaiizor.Controls.CrownLabel();
            this.dgvDetails = new System.Windows.Forms.DataGridView();

            this.gbMeta.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetails)).BeginInit();
            this.SuspendLayout();

            this.gbMeta.BackColor = System.Drawing.Color.White;
            this.gbMeta.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lbInvoiceID, this.lbBranch, this.lbUser, this.lbDate, this.lbStatus, this.lbTotal });
            this.gbMeta.Dock = System.Windows.Forms.DockStyle.Top;
            this.gbMeta.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.gbMeta.Size = new System.Drawing.Size(960, 110);
            this.gbMeta.Text = "Invoice Summary";

            this.lbInvoiceID.AutoSize = true; this.lbInvoiceID.Location = new System.Drawing.Point(18, 34);
            this.lbBranch.AutoSize = true; this.lbBranch.Location = new System.Drawing.Point(240, 34);
            this.lbUser.AutoSize = true; this.lbUser.Location = new System.Drawing.Point(520, 34);
            this.lbDate.AutoSize = true; this.lbDate.Location = new System.Drawing.Point(18, 70);
            this.lbStatus.AutoSize = true; this.lbStatus.Location = new System.Drawing.Point(240, 70);
            this.lbTotal.AutoSize = true; this.lbTotal.Location = new System.Drawing.Point(520, 70);
            this.lbTotal.ForeColor = System.Drawing.Color.FromArgb(29, 78, 216);

            this.dgvDetails.AllowUserToAddRows = false;
            this.dgvDetails.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDetails.BackgroundColor = System.Drawing.Color.White;
            this.dgvDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDetails.ReadOnly = true;

            this.BackColor = System.Drawing.Color.FromArgb(243, 244, 246);
            this.Controls.Add(this.dgvDetails);
            this.Controls.Add(this.gbMeta);
            this.Size = new System.Drawing.Size(960, 520);

            this.gbMeta.ResumeLayout(false);
            this.gbMeta.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetails)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.GroupBox gbMeta;
        private ReaLTaiizor.Controls.CrownLabel lbInvoiceID, lbBranch, lbUser, lbDate, lbStatus, lbTotal;
        private System.Windows.Forms.DataGridView dgvDetails;
    }
}