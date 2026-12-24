namespace PL.Sales
{
    partial class frmShowSaleInvoice
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.uscInfo = new uscSaleInvoiceInfo();
            this.bClose = new ReaLTaiizor.Controls.HopeButton();
            this.SuspendLayout();

            this.uscInfo.Dock = System.Windows.Forms.DockStyle.Fill;

            this.bClose.ButtonType = ReaLTaiizor.Util.HopeButtonType.Info;
            this.bClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bClose.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.bClose.Size = new System.Drawing.Size(960, 44);
            this.bClose.Text = "Close";
            this.bClose.TextColor = System.Drawing.Color.White;
            this.bClose.Click += new System.EventHandler(this.bClose_Click);

            this.BackColor = System.Drawing.Color.FromArgb(243, 244, 246);
            this.ClientSize = new System.Drawing.Size(960, 564);
            this.Controls.Add(this.uscInfo);
            this.Controls.Add(this.bClose);
            this.Name = "frmShowSaleInvoice";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Sale Invoice Details";
            this.Load += new System.EventHandler(this.frmShowSaleInvoice_Load);
            this.ResumeLayout(false);
        }

        private uscSaleInvoiceInfo uscInfo;
        private ReaLTaiizor.Controls.HopeButton bClose;
    }
}