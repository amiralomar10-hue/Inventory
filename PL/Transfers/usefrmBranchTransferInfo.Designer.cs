using System.Drawing;
using System.Windows.Forms;
using FontAwesome.Sharp;

namespace PL.Transfers
{
    partial class usefrmBranchTransferInfo
    {
        private System.ComponentModel.IContainer components = null;
        private GroupBox grpTransferInfo;
        private GroupBox grpTransferItems;
        private Label lblTransferIdTitle;
        private Label lblTransferIdValue;
        private Label lblSourceTitle;
        private Label lblSourceValue;
        private Label lblTargetTitle;
        private Label lblTargetValue;
        private Label lblStatusTitle;
        private Label lblStatusValue;
        private Label lblRequestedTitle;
        private Label lblRequestedValue;
        private Label lblApprovedTitle;
        private Label lblApprovedValue;
        private Label lblExecutedTitle;
        private Label lblExecutedValue;
        private DataGridView dgvDetails;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.grpTransferInfo = new GroupBox();
            this.lblTransferIdTitle = new Label();
            this.lblTransferIdValue = new Label();
            this.lblSourceTitle = new Label();
            this.lblSourceValue = new Label();
            this.lblTargetTitle = new Label();
            this.lblTargetValue = new Label();
            this.lblStatusTitle = new Label();
            this.lblStatusValue = new Label();
            this.lblRequestedTitle = new Label();
            this.lblRequestedValue = new Label();
            this.lblApprovedTitle = new Label();
            this.lblApprovedValue = new Label();
            this.lblExecutedTitle = new Label();
            this.lblExecutedValue = new Label();
            this.grpTransferItems = new GroupBox();
            this.dgvDetails = new DataGridView();

            this.grpTransferInfo.SuspendLayout();
            this.grpTransferItems.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetails)).BeginInit();
            this.SuspendLayout();

            // grpTransferInfo
            this.grpTransferInfo.BackColor = Color.White;
            this.grpTransferInfo.Controls.AddRange(new Control[]
            {
                lblTransferIdTitle, lblTransferIdValue,
                lblSourceTitle, lblSourceValue,
                lblTargetTitle, lblTargetValue,
                lblStatusTitle, lblStatusValue,
                lblRequestedTitle, lblRequestedValue,
                lblApprovedTitle, lblApprovedValue,
                lblExecutedTitle, lblExecutedValue
            });
            this.grpTransferInfo.Dock = DockStyle.Top;
            this.grpTransferInfo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.grpTransferInfo.ForeColor = Color.FromArgb(15, 23, 42);
            this.grpTransferInfo.Height = 148;
            this.grpTransferInfo.Location = new Point(0, 0);
            this.grpTransferInfo.Name = "grpTransferInfo";
            this.grpTransferInfo.Padding = new Padding(12);
            this.grpTransferInfo.Text = "Transfer Info";

            // Row 1 Titles
            this.lblTransferIdTitle.AutoSize = true;
            this.lblTransferIdTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblTransferIdTitle.ForeColor = Color.FromArgb(30, 41, 59);
            this.lblTransferIdTitle.Location = new Point(18, 30);
            this.lblTransferIdTitle.Name = "lblTransferIdTitle";
            this.lblTransferIdTitle.Text = "Transfer # :";

            this.lblSourceTitle.AutoSize = true;
            this.lblSourceTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblSourceTitle.ForeColor = Color.FromArgb(30, 41, 59);
            this.lblSourceTitle.Location = new Point(165, 30);
            this.lblSourceTitle.Name = "lblSourceTitle";
            this.lblSourceTitle.Text = "Source Branch :";

            this.lblTargetTitle.AutoSize = true;
            this.lblTargetTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblTargetTitle.ForeColor = Color.FromArgb(30, 41, 59);
            this.lblTargetTitle.Location = new Point(335, 30);
            this.lblTargetTitle.Name = "lblTargetTitle";
            this.lblTargetTitle.Text = "Target Branch :";

            this.lblStatusTitle.AutoSize = true;
            this.lblStatusTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblStatusTitle.ForeColor = Color.FromArgb(30, 41, 59);
            this.lblStatusTitle.Location = new Point(505, 30);
            this.lblStatusTitle.Name = "lblStatusTitle";
            this.lblStatusTitle.Text = "Status :";

            // Row 1 Values
            this.lblTransferIdValue.AutoSize = true;
            this.lblTransferIdValue.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblTransferIdValue.ForeColor = Color.FromArgb(37, 99, 235);
            this.lblTransferIdValue.Location = new Point(18, 54);
            this.lblTransferIdValue.Name = "lblTransferIdValue";
            this.lblTransferIdValue.Text = "-";

            this.lblSourceValue.AutoSize = true;
            this.lblSourceValue.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.lblSourceValue.ForeColor = Color.FromArgb(15, 23, 42);
            this.lblSourceValue.Location = new Point(165, 54);
            this.lblSourceValue.Name = "lblSourceValue";
            this.lblSourceValue.Text = "-";

            this.lblTargetValue.AutoSize = true;
            this.lblTargetValue.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.lblTargetValue.ForeColor = Color.FromArgb(15, 23, 42);
            this.lblTargetValue.Location = new Point(335, 54);
            this.lblTargetValue.Name = "lblTargetValue";
            this.lblTargetValue.Text = "-";

            this.lblStatusValue.AutoSize = true;
            this.lblStatusValue.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblStatusValue.ForeColor = Color.FromArgb(37, 99, 235);
            this.lblStatusValue.Location = new Point(505, 54);
            this.lblStatusValue.Name = "lblStatusValue";
            this.lblStatusValue.Text = "-";

            // Row 2 Titles
            this.lblRequestedTitle.AutoSize = true;
            this.lblRequestedTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblRequestedTitle.ForeColor = Color.FromArgb(30, 41, 59);
            this.lblRequestedTitle.Location = new Point(18, 88);
            this.lblRequestedTitle.Name = "lblRequestedTitle";
            this.lblRequestedTitle.Text = "Requested By :";

            this.lblApprovedTitle.AutoSize = true;
            this.lblApprovedTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblApprovedTitle.ForeColor = Color.FromArgb(30, 41, 59);
            this.lblApprovedTitle.Location = new Point(265, 88);
            this.lblApprovedTitle.Name = "lblApprovedTitle";
            this.lblApprovedTitle.Text = "Approved By :";

            this.lblExecutedTitle.AutoSize = true;
            this.lblExecutedTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblExecutedTitle.ForeColor = Color.FromArgb(30, 41, 59);
            this.lblExecutedTitle.Location = new Point(505, 88);
            this.lblExecutedTitle.Name = "lblExecutedTitle";
            this.lblExecutedTitle.Text = "Executed By :";

            // Row 2 Values
            this.lblRequestedValue.AutoSize = true;
            this.lblRequestedValue.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.lblRequestedValue.ForeColor = Color.FromArgb(15, 23, 42);
            this.lblRequestedValue.Location = new Point(18, 112);
            this.lblRequestedValue.Name = "lblRequestedValue";
            this.lblRequestedValue.Text = "-";

            this.lblApprovedValue.AutoSize = true;
            this.lblApprovedValue.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.lblApprovedValue.ForeColor = Color.FromArgb(15, 23, 42);
            this.lblApprovedValue.Location = new Point(265, 112);
            this.lblApprovedValue.Name = "lblApprovedValue";
            this.lblApprovedValue.Text = "-";

            this.lblExecutedValue.AutoSize = true;
            this.lblExecutedValue.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.lblExecutedValue.ForeColor = Color.FromArgb(15, 23, 42);
            this.lblExecutedValue.Location = new Point(505, 112);
            this.lblExecutedValue.Name = "lblExecutedValue";
            this.lblExecutedValue.Text = "-";

            // grpTransferItems
            this.grpTransferItems.BackColor = Color.White;
            this.grpTransferItems.Controls.Add(this.dgvDetails);
            this.grpTransferItems.Dock = DockStyle.Fill;
            this.grpTransferItems.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.grpTransferItems.ForeColor = Color.FromArgb(15, 23, 42);
            this.grpTransferItems.Location = new Point(0, 148);
            this.grpTransferItems.Name = "grpTransferItems";
            this.grpTransferItems.Padding = new Padding(10);
            this.grpTransferItems.Text = "Transfer Items";

            // dgvDetails
            this.dgvDetails.AllowUserToAddRows = false;
            this.dgvDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDetails.BackgroundColor = Color.White;
            this.dgvDetails.BorderStyle = BorderStyle.FixedSingle;
            this.dgvDetails.Dock = DockStyle.Fill;
            this.dgvDetails.EnableHeadersVisualStyles = false;
            this.dgvDetails.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.dgvDetails.Name = "dgvDetails";
            this.dgvDetails.ReadOnly = true;
            this.dgvDetails.RowHeadersVisible = false;
            this.dgvDetails.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // usefrmBranchTransferInfo
            this.BackColor = Color.FromArgb(244, 246, 249);
            this.Controls.Add(this.grpTransferItems);
            this.Controls.Add(this.grpTransferInfo);
            this.Name = "usefrmBranchTransferInfo";
            this.Size = new Size(880, 390);

            this.grpTransferInfo.ResumeLayout(false);
            this.grpTransferInfo.PerformLayout();
            this.grpTransferItems.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetails)).EndInit();
            this.ResumeLayout(false);
        }
    }
}