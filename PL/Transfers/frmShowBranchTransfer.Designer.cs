using System.Drawing;
using System.Windows.Forms;
using FontAwesome.Sharp;

namespace PL.Transfers
{
    partial class frmShowBranchTransfer
    {
        private System.ComponentModel.IContainer components = null;
        private Panel pnlTopBanner;
        private IconPictureBox picBannerIcon;
        private Label lblBannerTitle;
        private usefrmBranchTransferInfo transferInfoControl;
        private Panel pnlBottom;
        private IconButton btnApprove;
        private IconButton btnExecute;
        private IconButton btnCancelTransfer;
        private IconButton btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlTopBanner = new Panel();
            this.picBannerIcon = new IconPictureBox();
            this.lblBannerTitle = new Label();
            this.transferInfoControl = new usefrmBranchTransferInfo();
            this.pnlBottom = new Panel();
            this.btnApprove = new IconButton();
            this.btnExecute = new IconButton();
            this.btnCancelTransfer = new IconButton();
            this.btnClose = new IconButton();

            ((System.ComponentModel.ISupportInitialize)(this.picBannerIcon)).BeginInit();
            this.pnlTopBanner.SuspendLayout();
            this.pnlBottom.SuspendLayout();
            this.SuspendLayout();

            // pnlTopBanner
            this.pnlTopBanner.BackColor = Color.FromArgb(15, 23, 42);
            this.pnlTopBanner.Controls.Add(this.picBannerIcon);
            this.pnlTopBanner.Controls.Add(this.lblBannerTitle);
            this.pnlTopBanner.Dock = DockStyle.Top;
            this.pnlTopBanner.Height = 68;
            this.pnlTopBanner.Location = new Point(0, 0);
            this.pnlTopBanner.Name = "pnlTopBanner";
            this.pnlTopBanner.Padding = new Padding(16, 0, 16, 0);

            // picBannerIcon
            this.picBannerIcon.IconChar = IconChar.RightLeft;
            this.picBannerIcon.IconColor = Color.FromArgb(59, 130, 246);
            this.picBannerIcon.IconSize = 30;
            this.picBannerIcon.Location = new Point(20, 18);
            this.picBannerIcon.Name = "picBannerIcon";
            this.picBannerIcon.Size = new Size(32, 32);

            // lblBannerTitle
            this.lblBannerTitle.AutoSize = true;
            this.lblBannerTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblBannerTitle.ForeColor = Color.White;
            this.lblBannerTitle.Location = new Point(62, 18);
            this.lblBannerTitle.Name = "lblBannerTitle";
            this.lblBannerTitle.Text = "Branch Transfer Details";

            // transferInfoControl
            this.transferInfoControl.Dock = DockStyle.Fill;
            this.transferInfoControl.Location = new Point(0, 68);
            this.transferInfoControl.Name = "transferInfoControl";
            this.transferInfoControl.Size = new Size(920, 412);

            // pnlBottom
            this.pnlBottom.BackColor = Color.White;
            this.pnlBottom.Controls.AddRange(new Control[] { btnApprove, btnExecute, btnCancelTransfer, btnClose });
            this.pnlBottom.Dock = DockStyle.Bottom;
            this.pnlBottom.Height = 64;
            this.pnlBottom.Location = new Point(0, 480);
            this.pnlBottom.Name = "pnlBottom";

            // btnApprove
            this.btnApprove.BackColor = Color.FromArgb(37, 99, 235);
            this.btnApprove.FlatAppearance.BorderSize = 0;
            this.btnApprove.FlatStyle = FlatStyle.Flat;
            this.btnApprove.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnApprove.ForeColor = Color.White;
            this.btnApprove.IconChar = IconChar.Check;
            this.btnApprove.IconColor = Color.White;
            this.btnApprove.IconSize = 18;
            this.btnApprove.ImageAlign = ContentAlignment.MiddleLeft;
            this.btnApprove.Location = new Point(18, 14);
            this.btnApprove.Name = "btnApprove";
            this.btnApprove.Padding = new Padding(8, 0, 0, 0);
            this.btnApprove.Size = new Size(125, 36);
            this.btnApprove.Text = "Approve";

            // btnExecute
            this.btnExecute.BackColor = Color.FromArgb(22, 163, 74);
            this.btnExecute.FlatAppearance.BorderSize = 0;
            this.btnExecute.FlatStyle = FlatStyle.Flat;
            this.btnExecute.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnExecute.ForeColor = Color.White;
            this.btnExecute.IconChar = IconChar.Play;
            this.btnExecute.IconColor = Color.White;
            this.btnExecute.IconSize = 18;
            this.btnExecute.ImageAlign = ContentAlignment.MiddleLeft;
            this.btnExecute.Location = new Point(153, 14);
            this.btnExecute.Name = "btnExecute";
            this.btnExecute.Padding = new Padding(8, 0, 0, 0);
            this.btnExecute.Size = new Size(135, 36);
            this.btnExecute.Text = "Execute";

            // btnCancelTransfer
            this.btnCancelTransfer.BackColor = Color.FromArgb(220, 38, 38);
            this.btnCancelTransfer.FlatAppearance.BorderSize = 0;
            this.btnCancelTransfer.FlatStyle = FlatStyle.Flat;
            this.btnCancelTransfer.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnCancelTransfer.ForeColor = Color.White;
            this.btnCancelTransfer.IconChar = IconChar.Ban;
            this.btnCancelTransfer.IconColor = Color.White;
            this.btnCancelTransfer.IconSize = 18;
            this.btnCancelTransfer.ImageAlign = ContentAlignment.MiddleLeft;
            this.btnCancelTransfer.Location = new Point(298, 14);
            this.btnCancelTransfer.Name = "btnCancelTransfer";
            this.btnCancelTransfer.Padding = new Padding(8, 0, 0, 0);
            this.btnCancelTransfer.Size = new Size(125, 36);
            this.btnCancelTransfer.Text = "Cancel";

            // btnClose
            this.btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnClose.BackColor = Color.FromArgb(100, 116, 139);
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = FlatStyle.Flat;
            this.btnClose.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnClose.ForeColor = Color.White;
            this.btnClose.IconChar = IconChar.Xmark;
            this.btnClose.IconColor = Color.White;
            this.btnClose.IconSize = 18;
            this.btnClose.ImageAlign = ContentAlignment.MiddleLeft;
            this.btnClose.Location = new Point(782, 14);
            this.btnClose.Name = "btnClose";
            this.btnClose.Padding = new Padding(8, 0, 0, 0);
            this.btnClose.Size = new Size(120, 36);
            this.btnClose.Text = "Close";

            // frmShowBranchTransfer
            this.BackColor = Color.FromArgb(244, 246, 249);
            this.ClientSize = new Size(920, 544);
            this.Controls.Add(this.transferInfoControl);
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.pnlTopBanner);
            this.Name = "frmShowBranchTransfer";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Branch Transfer Details";

            ((System.ComponentModel.ISupportInitialize)(this.picBannerIcon)).EndInit();
            this.pnlTopBanner.ResumeLayout(false);
            this.pnlTopBanner.PerformLayout();
            this.pnlBottom.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}