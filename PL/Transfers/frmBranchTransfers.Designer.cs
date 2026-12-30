using System.Drawing;
using System.Windows.Forms;
using FontAwesome.Sharp;

namespace PL.Transfers
{
    partial class frmBranchTransfers
    {
        private System.ComponentModel.IContainer components = null;
        private Panel pnlTopBanner;
        private IconPictureBox picBannerIcon;
        private Label lblBannerTitle;
        private IconButton btnNewTransfer;
        private ComboBox cmbStatusFilter;
        private DataGridView dgvTransfers;
        private Panel pnlBottom;
        private Label lblTotalTransfersTitle;
        private Label lblTotalTransfersValue;
        private IconButton btnClose;
        private ContextMenuStrip cmsTransfers;
        private ToolStripMenuItem mniShow;
        private ToolStripMenuItem mniEdit;
        private ToolStripMenuItem mniApprove;
        private ToolStripMenuItem mniExecute;
        private ToolStripMenuItem mniCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlTopBanner = new System.Windows.Forms.Panel();
            this.picBannerIcon = new FontAwesome.Sharp.IconPictureBox();
            this.lblBannerTitle = new System.Windows.Forms.Label();
            this.cmbStatusFilter = new System.Windows.Forms.ComboBox();
            this.btnNewTransfer = new FontAwesome.Sharp.IconButton();
            this.dgvTransfers = new System.Windows.Forms.DataGridView();
            this.cmsTransfers = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mniShow = new System.Windows.Forms.ToolStripMenuItem();
            this.mniEdit = new System.Windows.Forms.ToolStripMenuItem();
            this.mniApprove = new System.Windows.Forms.ToolStripMenuItem();
            this.mniExecute = new System.Windows.Forms.ToolStripMenuItem();
            this.mniCancel = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.lblTotalTransfersTitle = new System.Windows.Forms.Label();
            this.lblTotalTransfersValue = new System.Windows.Forms.Label();
            this.btnClose = new FontAwesome.Sharp.IconButton();
            this.pnlTopBanner.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBannerIcon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransfers)).BeginInit();
            this.cmsTransfers.SuspendLayout();
            this.pnlBottom.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTopBanner
            // 
            this.pnlTopBanner.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.pnlTopBanner.Controls.Add(this.picBannerIcon);
            this.pnlTopBanner.Controls.Add(this.lblBannerTitle);
            this.pnlTopBanner.Controls.Add(this.cmbStatusFilter);
            this.pnlTopBanner.Controls.Add(this.btnNewTransfer);
            this.pnlTopBanner.Location = new System.Drawing.Point(20, 18);
            this.pnlTopBanner.Name = "pnlTopBanner";
            this.pnlTopBanner.Size = new System.Drawing.Size(940, 66);
            this.pnlTopBanner.TabIndex = 1;
            // 
            // picBannerIcon
            // 
            this.picBannerIcon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.picBannerIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(130)))), ((int)(((byte)(246)))));
            this.picBannerIcon.IconChar = FontAwesome.Sharp.IconChar.ExchangeAlt;
            this.picBannerIcon.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(130)))), ((int)(((byte)(246)))));
            this.picBannerIcon.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.picBannerIcon.IconSize = 30;
            this.picBannerIcon.Location = new System.Drawing.Point(16, 18);
            this.picBannerIcon.Name = "picBannerIcon";
            this.picBannerIcon.Size = new System.Drawing.Size(30, 30);
            this.picBannerIcon.TabIndex = 0;
            this.picBannerIcon.TabStop = false;
            // 
            // lblBannerTitle
            // 
            this.lblBannerTitle.AutoSize = true;
            this.lblBannerTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblBannerTitle.ForeColor = System.Drawing.Color.White;
            this.lblBannerTitle.Location = new System.Drawing.Point(56, 18);
            this.lblBannerTitle.Name = "lblBannerTitle";
            this.lblBannerTitle.Size = new System.Drawing.Size(285, 35);
            this.lblBannerTitle.TabIndex = 1;
            this.lblBannerTitle.Text = "Transfers Management";
            // 
            // cmbStatusFilter
            // 
            this.cmbStatusFilter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatusFilter.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbStatusFilter.Location = new System.Drawing.Point(628, 19);
            this.cmbStatusFilter.Name = "cmbStatusFilter";
            this.cmbStatusFilter.Size = new System.Drawing.Size(145, 29);
            this.cmbStatusFilter.TabIndex = 2;
            // 
            // btnNewTransfer
            // 
            this.btnNewTransfer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNewTransfer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnNewTransfer.FlatAppearance.BorderSize = 0;
            this.btnNewTransfer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNewTransfer.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnNewTransfer.ForeColor = System.Drawing.Color.White;
            this.btnNewTransfer.IconChar = FontAwesome.Sharp.IconChar.Plus;
            this.btnNewTransfer.IconColor = System.Drawing.Color.White;
            this.btnNewTransfer.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnNewTransfer.IconSize = 12;
            this.btnNewTransfer.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNewTransfer.Location = new System.Drawing.Point(783, 15);
            this.btnNewTransfer.Name = "btnNewTransfer";
            this.btnNewTransfer.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnNewTransfer.Size = new System.Drawing.Size(154, 36);
            this.btnNewTransfer.TabIndex = 3;
            this.btnNewTransfer.Text = " Create Transfer";
            this.btnNewTransfer.UseVisualStyleBackColor = false;
            // 
            // dgvTransfers
            // 
            this.dgvTransfers.AllowUserToAddRows = false;
            this.dgvTransfers.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvTransfers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTransfers.BackgroundColor = System.Drawing.Color.White;
            this.dgvTransfers.ColumnHeadersHeight = 29;
            this.dgvTransfers.ContextMenuStrip = this.cmsTransfers;
            this.dgvTransfers.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dgvTransfers.Location = new System.Drawing.Point(20, 102);
            this.dgvTransfers.Name = "dgvTransfers";
            this.dgvTransfers.ReadOnly = true;
            this.dgvTransfers.RowHeadersVisible = false;
            this.dgvTransfers.RowHeadersWidth = 51;
            this.dgvTransfers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTransfers.Size = new System.Drawing.Size(940, 412);
            this.dgvTransfers.TabIndex = 2;
            // 
            // cmsTransfers
            // 
            this.cmsTransfers.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.cmsTransfers.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mniShow,
            this.mniEdit,
            this.mniApprove,
            this.mniExecute,
            this.mniCancel});
            this.cmsTransfers.Name = "cmsTransfers";
            this.cmsTransfers.Size = new System.Drawing.Size(172, 124);
            // 
            // mniShow
            // 
            this.mniShow.Name = "mniShow";
            this.mniShow.Size = new System.Drawing.Size(171, 24);
            this.mniShow.Text = "Show Details";
            // 
            // mniEdit
            // 
            this.mniEdit.Name = "mniEdit";
            this.mniEdit.Size = new System.Drawing.Size(171, 24);
            this.mniEdit.Text = "Edit (Pending)";
            // 
            // mniApprove
            // 
            this.mniApprove.Name = "mniApprove";
            this.mniApprove.Size = new System.Drawing.Size(171, 24);
            this.mniApprove.Text = "Approve";
            // 
            // mniExecute
            // 
            this.mniExecute.Name = "mniExecute";
            this.mniExecute.Size = new System.Drawing.Size(171, 24);
            this.mniExecute.Text = "Execute";
            // 
            // mniCancel
            // 
            this.mniCancel.Name = "mniCancel";
            this.mniCancel.Size = new System.Drawing.Size(171, 24);
            this.mniCancel.Text = "Cancel";
            // 
            // pnlBottom
            // 
            this.pnlBottom.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlBottom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.pnlBottom.Controls.Add(this.lblTotalTransfersValue);
            this.pnlBottom.Controls.Add(this.lblTotalTransfersTitle);
            this.pnlBottom.Controls.Add(this.btnClose);
            this.pnlBottom.Location = new System.Drawing.Point(20, 522);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Size = new System.Drawing.Size(940, 56);
            this.pnlBottom.TabIndex = 3;
            // 
            // lblTotalTransfersTitle
            // 
            this.lblTotalTransfersTitle.AutoSize = true;
            this.lblTotalTransfersTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTotalTransfersTitle.Location = new System.Drawing.Point(4, 18);
            this.lblTotalTransfersTitle.Name = "lblTotalTransfersTitle";
            this.lblTotalTransfersTitle.Size = new System.Drawing.Size(136, 23);
            this.lblTotalTransfersTitle.TabIndex = 0;
            this.lblTotalTransfersTitle.Text = "Total Transfers :";
            // 
            // lblTotalTransfersValue
            // 
            this.lblTotalTransfersValue.AutoSize = true;
            this.lblTotalTransfersValue.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTotalTransfersValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.lblTotalTransfersValue.Location = new System.Drawing.Point(125, 18);
            this.lblTotalTransfersValue.Name = "lblTotalTransfersValue";
            this.lblTotalTransfersValue.Size = new System.Drawing.Size(20, 23);
            this.lblTotalTransfersValue.TabIndex = 1;
            this.lblTotalTransfersValue.Text = "0";
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.IconChar = FontAwesome.Sharp.IconChar.Remove;
            this.btnClose.IconColor = System.Drawing.Color.White;
            this.btnClose.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnClose.IconSize = 16;
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClose.Location = new System.Drawing.Point(822, 10);
            this.btnClose.Name = "btnClose";
            this.btnClose.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnClose.Size = new System.Drawing.Size(118, 36);
            this.btnClose.TabIndex = 2;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            // 
            // frmBranchTransfers
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(980, 590);
            this.Controls.Add(this.pnlTopBanner);
            this.Controls.Add(this.dgvTransfers);
            this.Controls.Add(this.pnlBottom);
            this.Name = "frmBranchTransfers";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Transfers Management";
            this.pnlTopBanner.ResumeLayout(false);
            this.pnlTopBanner.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBannerIcon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransfers)).EndInit();
            this.cmsTransfers.ResumeLayout(false);
            this.pnlBottom.ResumeLayout(false);
            this.pnlBottom.PerformLayout();
            this.ResumeLayout(false);

        }
    }
}