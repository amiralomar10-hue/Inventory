using System.Drawing;
using System.Windows.Forms;
using FontAwesome.Sharp;

namespace PL.Transfers
{
    partial class frmBranchTransfersInfo
    {
        private System.ComponentModel.IContainer components = null;
        private Panel pnlTopBanner;
        private IconPictureBox picBannerIcon;
        private Label lblBannerTitle;
        private GroupBox grpHeader;
        private Label lblSource;
        private ComboBox cmbSourceBranch;
        private Label lblTarget;
        private ComboBox cmbTargetBranch;
        private Label lblDate;
        private DateTimePicker dtpRequestDate;
        private Label lblCreatedByTitle;
        private Label lblCreatedByValue;
        private GroupBox grpItems;
        private Label lblProduct;
        private ComboBox cmbProduct;
        private Label lblQty;
        private NumericUpDown numQuantity;
        private IconButton btnAddItem;
        private IconButton btnRemoveItem;
        private DataGridView dgvItems;
        private Panel pnlBottom;
        private Label lblTotalItemsTitle;
        private Label lblTotalItemsValue;
        private IconButton btnSave;
        private IconButton btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlTopBanner = new System.Windows.Forms.Panel();
            this.picBannerIcon = new FontAwesome.Sharp.IconPictureBox();
            this.lblBannerTitle = new System.Windows.Forms.Label();
            this.grpHeader = new System.Windows.Forms.GroupBox();
            this.lblSource = new System.Windows.Forms.Label();
            this.cmbSourceBranch = new System.Windows.Forms.ComboBox();
            this.lblTarget = new System.Windows.Forms.Label();
            this.cmbTargetBranch = new System.Windows.Forms.ComboBox();
            this.lblDate = new System.Windows.Forms.Label();
            this.dtpRequestDate = new System.Windows.Forms.DateTimePicker();
            this.lblCreatedByTitle = new System.Windows.Forms.Label();
            this.lblCreatedByValue = new System.Windows.Forms.Label();
            this.grpItems = new System.Windows.Forms.GroupBox();
            this.lblProduct = new System.Windows.Forms.Label();
            this.cmbProduct = new System.Windows.Forms.ComboBox();
            this.lblQty = new System.Windows.Forms.Label();
            this.numQuantity = new System.Windows.Forms.NumericUpDown();
            this.btnAddItem = new FontAwesome.Sharp.IconButton();
            this.btnRemoveItem = new FontAwesome.Sharp.IconButton();
            this.dgvItems = new System.Windows.Forms.DataGridView();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.lblTotalItemsTitle = new System.Windows.Forms.Label();
            this.lblTotalItemsValue = new System.Windows.Forms.Label();
            this.btnSave = new FontAwesome.Sharp.IconButton();
            this.btnCancel = new FontAwesome.Sharp.IconButton();
            this.pnlTopBanner.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBannerIcon)).BeginInit();
            this.grpHeader.SuspendLayout();
            this.grpItems.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).BeginInit();
            this.pnlBottom.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTopBanner
            // 
            this.pnlTopBanner.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.pnlTopBanner.Controls.Add(this.picBannerIcon);
            this.pnlTopBanner.Controls.Add(this.lblBannerTitle);
            this.pnlTopBanner.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopBanner.Location = new System.Drawing.Point(0, 0);
            this.pnlTopBanner.Name = "pnlTopBanner";
            this.pnlTopBanner.Size = new System.Drawing.Size(980, 64);
            this.pnlTopBanner.TabIndex = 3;
            // 
            // picBannerIcon
            // 
            this.picBannerIcon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.picBannerIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(130)))), ((int)(((byte)(246)))));
            this.picBannerIcon.IconChar = FontAwesome.Sharp.IconChar.ExchangeAlt;
            this.picBannerIcon.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(130)))), ((int)(((byte)(246)))));
            this.picBannerIcon.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.picBannerIcon.IconSize = 30;
            this.picBannerIcon.Location = new System.Drawing.Point(18, 17);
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
            this.lblBannerTitle.Location = new System.Drawing.Point(58, 17);
            this.lblBannerTitle.Name = "lblBannerTitle";
            this.lblBannerTitle.Size = new System.Drawing.Size(286, 35);
            this.lblBannerTitle.TabIndex = 1;
            this.lblBannerTitle.Text = "Branch Transfer Details";
            // 
            // grpHeader
            // 
            this.grpHeader.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpHeader.BackColor = System.Drawing.Color.White;
            this.grpHeader.Controls.Add(this.lblSource);
            this.grpHeader.Controls.Add(this.cmbSourceBranch);
            this.grpHeader.Controls.Add(this.lblTarget);
            this.grpHeader.Controls.Add(this.cmbTargetBranch);
            this.grpHeader.Controls.Add(this.lblDate);
            this.grpHeader.Controls.Add(this.dtpRequestDate);
            this.grpHeader.Controls.Add(this.lblCreatedByTitle);
            this.grpHeader.Controls.Add(this.lblCreatedByValue);
            this.grpHeader.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpHeader.Location = new System.Drawing.Point(14, 78);
            this.grpHeader.Name = "grpHeader";
            this.grpHeader.Size = new System.Drawing.Size(952, 98);
            this.grpHeader.TabIndex = 1;
            this.grpHeader.TabStop = false;
            this.grpHeader.Text = "Transfer Header";
            // 
            // lblSource
            // 
            this.lblSource.AutoSize = true;
            this.lblSource.Location = new System.Drawing.Point(18, 28);
            this.lblSource.Name = "lblSource";
            this.lblSource.Size = new System.Drawing.Size(127, 21);
            this.lblSource.TabIndex = 0;
            this.lblSource.Text = "Source Branch :";
            // 
            // cmbSourceBranch
            // 
            this.cmbSourceBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSourceBranch.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbSourceBranch.Location = new System.Drawing.Point(18, 52);
            this.cmbSourceBranch.Name = "cmbSourceBranch";
            this.cmbSourceBranch.Size = new System.Drawing.Size(235, 29);
            this.cmbSourceBranch.TabIndex = 1;
            // 
            // lblTarget
            // 
            this.lblTarget.AutoSize = true;
            this.lblTarget.Location = new System.Drawing.Point(275, 28);
            this.lblTarget.Name = "lblTarget";
            this.lblTarget.Size = new System.Drawing.Size(123, 21);
            this.lblTarget.TabIndex = 2;
            this.lblTarget.Text = "Target Branch :";
            // 
            // cmbTargetBranch
            // 
            this.cmbTargetBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTargetBranch.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbTargetBranch.Location = new System.Drawing.Point(275, 52);
            this.cmbTargetBranch.Name = "cmbTargetBranch";
            this.cmbTargetBranch.Size = new System.Drawing.Size(235, 29);
            this.cmbTargetBranch.TabIndex = 3;
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(532, 28);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(54, 21);
            this.lblDate.TabIndex = 4;
            this.lblDate.Text = "Date :";
            // 
            // dtpRequestDate
            // 
            this.dtpRequestDate.Enabled = false;
            this.dtpRequestDate.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpRequestDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpRequestDate.Location = new System.Drawing.Point(532, 52);
            this.dtpRequestDate.Name = "dtpRequestDate";
            this.dtpRequestDate.Size = new System.Drawing.Size(165, 29);
            this.dtpRequestDate.TabIndex = 5;
            // 
            // lblCreatedByTitle
            // 
            this.lblCreatedByTitle.AutoSize = true;
            this.lblCreatedByTitle.Location = new System.Drawing.Point(725, 28);
            this.lblCreatedByTitle.Name = "lblCreatedByTitle";
            this.lblCreatedByTitle.Size = new System.Drawing.Size(100, 21);
            this.lblCreatedByTitle.TabIndex = 6;
            this.lblCreatedByTitle.Text = "Created By :";
            // 
            // lblCreatedByValue
            // 
            this.lblCreatedByValue.AutoSize = true;
            this.lblCreatedByValue.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCreatedByValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.lblCreatedByValue.Location = new System.Drawing.Point(725, 56);
            this.lblCreatedByValue.Name = "lblCreatedByValue";
            this.lblCreatedByValue.Size = new System.Drawing.Size(101, 21);
            this.lblCreatedByValue.TabIndex = 7;
            this.lblCreatedByValue.Text = "CurrentUser";
            // 
            // grpItems
            // 
            this.grpItems.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpItems.BackColor = System.Drawing.Color.White;
            this.grpItems.Controls.Add(this.lblProduct);
            this.grpItems.Controls.Add(this.cmbProduct);
            this.grpItems.Controls.Add(this.lblQty);
            this.grpItems.Controls.Add(this.numQuantity);
            this.grpItems.Controls.Add(this.btnAddItem);
            this.grpItems.Controls.Add(this.btnRemoveItem);
            this.grpItems.Controls.Add(this.dgvItems);
            this.grpItems.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpItems.Location = new System.Drawing.Point(14, 188);
            this.grpItems.Name = "grpItems";
            this.grpItems.Size = new System.Drawing.Size(952, 336);
            this.grpItems.TabIndex = 0;
            this.grpItems.TabStop = false;
            this.grpItems.Text = "Transfer Items";
            // 
            // lblProduct
            // 
            this.lblProduct.AutoSize = true;
            this.lblProduct.Location = new System.Drawing.Point(18, 28);
            this.lblProduct.Name = "lblProduct";
            this.lblProduct.Size = new System.Drawing.Size(78, 21);
            this.lblProduct.TabIndex = 0;
            this.lblProduct.Text = "Product :";
            // 
            // cmbProduct
            // 
            this.cmbProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProduct.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbProduct.Location = new System.Drawing.Point(18, 52);
            this.cmbProduct.Name = "cmbProduct";
            this.cmbProduct.Size = new System.Drawing.Size(310, 29);
            this.cmbProduct.TabIndex = 1;
            // 
            // lblQty
            // 
            this.lblQty.AutoSize = true;
            this.lblQty.Location = new System.Drawing.Point(345, 28);
            this.lblQty.Name = "lblQty";
            this.lblQty.Size = new System.Drawing.Size(85, 21);
            this.lblQty.TabIndex = 2;
            this.lblQty.Text = "Quantity :";
            // 
            // numQuantity
            // 
            this.numQuantity.DecimalPlaces = 3;
            this.numQuantity.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numQuantity.Location = new System.Drawing.Point(345, 52);
            this.numQuantity.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numQuantity.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            196608});
            this.numQuantity.Name = "numQuantity";
            this.numQuantity.Size = new System.Drawing.Size(125, 29);
            this.numQuantity.TabIndex = 3;
            this.numQuantity.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // btnAddItem
            // 
            this.btnAddItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnAddItem.FlatAppearance.BorderSize = 0;
            this.btnAddItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddItem.ForeColor = System.Drawing.Color.White;
            this.btnAddItem.IconChar = FontAwesome.Sharp.IconChar.Plus;
            this.btnAddItem.IconColor = System.Drawing.Color.White;
            this.btnAddItem.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnAddItem.IconSize = 16;
            this.btnAddItem.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAddItem.Location = new System.Drawing.Point(490, 50);
            this.btnAddItem.Name = "btnAddItem";
            this.btnAddItem.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.btnAddItem.Size = new System.Drawing.Size(118, 32);
            this.btnAddItem.TabIndex = 4;
            this.btnAddItem.Text = "Add Item";
            this.btnAddItem.UseVisualStyleBackColor = false;
            // 
            // btnRemoveItem
            // 
            this.btnRemoveItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnRemoveItem.FlatAppearance.BorderSize = 0;
            this.btnRemoveItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveItem.ForeColor = System.Drawing.Color.White;
            this.btnRemoveItem.IconChar = FontAwesome.Sharp.IconChar.Trash;
            this.btnRemoveItem.IconColor = System.Drawing.Color.White;
            this.btnRemoveItem.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnRemoveItem.IconSize = 16;
            this.btnRemoveItem.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRemoveItem.Location = new System.Drawing.Point(620, 50);
            this.btnRemoveItem.Name = "btnRemoveItem";
            this.btnRemoveItem.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.btnRemoveItem.Size = new System.Drawing.Size(110, 32);
            this.btnRemoveItem.TabIndex = 5;
            this.btnRemoveItem.Text = "Remove";
            this.btnRemoveItem.UseVisualStyleBackColor = false;
            // 
            // dgvItems
            // 
            this.dgvItems.AllowUserToAddRows = false;
            this.dgvItems.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvItems.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvItems.BackgroundColor = System.Drawing.Color.White;
            this.dgvItems.ColumnHeadersHeight = 29;
            this.dgvItems.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dgvItems.Location = new System.Drawing.Point(18, 94);
            this.dgvItems.Name = "dgvItems";
            this.dgvItems.ReadOnly = true;
            this.dgvItems.RowHeadersVisible = false;
            this.dgvItems.RowHeadersWidth = 51;
            this.dgvItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvItems.Size = new System.Drawing.Size(916, 226);
            this.dgvItems.TabIndex = 6;
            // 
            // pnlBottom
            // 
            this.pnlBottom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.pnlBottom.Controls.Add(this.lblTotalItemsTitle);
            this.pnlBottom.Controls.Add(this.lblTotalItemsValue);
            this.pnlBottom.Controls.Add(this.btnSave);
            this.pnlBottom.Controls.Add(this.btnCancel);
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Location = new System.Drawing.Point(0, 549);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Size = new System.Drawing.Size(980, 66);
            this.pnlBottom.TabIndex = 2;
            // 
            // lblTotalItemsTitle
            // 
            this.lblTotalItemsTitle.AutoSize = true;
            this.lblTotalItemsTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTotalItemsTitle.Location = new System.Drawing.Point(18, 22);
            this.lblTotalItemsTitle.Name = "lblTotalItemsTitle";
            this.lblTotalItemsTitle.Size = new System.Drawing.Size(116, 25);
            this.lblTotalItemsTitle.TabIndex = 0;
            this.lblTotalItemsTitle.Text = "Total Items :";
            // 
            // lblTotalItemsValue
            // 
            this.lblTotalItemsValue.AutoSize = true;
            this.lblTotalItemsValue.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTotalItemsValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.lblTotalItemsValue.Location = new System.Drawing.Point(140, 22);
            this.lblTotalItemsValue.Name = "lblTotalItemsValue";
            this.lblTotalItemsValue.Size = new System.Drawing.Size(22, 25);
            this.lblTotalItemsValue.TabIndex = 1;
            this.lblTotalItemsValue.Text = "0";
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.IconChar = FontAwesome.Sharp.IconChar.FloppyDisk;
            this.btnSave.IconColor = System.Drawing.Color.White;
            this.btnSave.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnSave.IconSize = 16;
            this.btnSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSave.Location = new System.Drawing.Point(712, 15);
            this.btnSave.Name = "btnSave";
            this.btnSave.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnSave.Size = new System.Drawing.Size(142, 36);
            this.btnSave.TabIndex = 2;
            this.btnSave.Text = "Save Transfer";
            this.btnSave.UseVisualStyleBackColor = false;
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.IconChar = FontAwesome.Sharp.IconChar.Remove;
            this.btnCancel.IconColor = System.Drawing.Color.White;
            this.btnCancel.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnCancel.IconSize = 16;
            this.btnCancel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCancel.Location = new System.Drawing.Point(862, 15);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnCancel.Size = new System.Drawing.Size(106, 36);
            this.btnCancel.TabIndex = 3;
            this.btnCancel.Text = "Close";
            this.btnCancel.UseVisualStyleBackColor = false;
            // 
            // frmBranchTransfersInfo
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(980, 615);
            this.Controls.Add(this.grpItems);
            this.Controls.Add(this.grpHeader);
            this.Controls.Add(this.pnlTopBanner);
            this.Controls.Add(this.pnlBottom);
            this.MinimumSize = new System.Drawing.Size(820, 560);
            this.Name = "frmBranchTransfersInfo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Branch Transfer";
            this.pnlTopBanner.ResumeLayout(false);
            this.pnlTopBanner.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBannerIcon)).EndInit();
            this.grpHeader.ResumeLayout(false);
            this.grpHeader.PerformLayout();
            this.grpItems.ResumeLayout(false);
            this.grpItems.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).EndInit();
            this.pnlBottom.ResumeLayout(false);
            this.pnlBottom.PerformLayout();
            this.ResumeLayout(false);

        }
    }
}