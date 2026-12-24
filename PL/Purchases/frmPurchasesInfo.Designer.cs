using System;

namespace PL
{
    partial class frmPurchasesInfo
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.iBInvoiceInfo = new FontAwesome.Sharp.IconButton();
            this.gbHeader = new System.Windows.Forms.GroupBox();
            this.lbUserValue = new ReaLTaiizor.Controls.CrownLabel();
            this.lbUser = new ReaLTaiizor.Controls.CrownLabel();
            this.dtpInvoiceDate = new System.Windows.Forms.DateTimePicker();
            this.lbDate = new ReaLTaiizor.Controls.CrownLabel();
            this.cbBranch = new System.Windows.Forms.ComboBox();
            this.lbBranch = new ReaLTaiizor.Controls.CrownLabel();
            this.cbSupplier = new System.Windows.Forms.ComboBox();
            this.lbSupplier = new ReaLTaiizor.Controls.CrownLabel();
            this.gbDetails = new System.Windows.Forms.GroupBox();
            this.bRemoveItem = new ReaLTaiizor.Controls.HopeButton();
            this.bAddItem = new ReaLTaiizor.Controls.HopeButton();
            this.txtUnitCost = new System.Windows.Forms.TextBox();
            this.lbUnitCost = new ReaLTaiizor.Controls.CrownLabel();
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
            // 
            // iBInvoiceInfo
            // 
            this.iBInvoiceInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.iBInvoiceInfo.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.iBInvoiceInfo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iBInvoiceInfo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.iBInvoiceInfo.ForeColor = System.Drawing.Color.White;
            this.iBInvoiceInfo.IconChar = FontAwesome.Sharp.IconChar.FileInvoice;
            this.iBInvoiceInfo.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.iBInvoiceInfo.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iBInvoiceInfo.IconSize = 36;
            this.iBInvoiceInfo.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.iBInvoiceInfo.Location = new System.Drawing.Point(24, 18);
            this.iBInvoiceInfo.Name = "iBInvoiceInfo";
            this.iBInvoiceInfo.Padding = new System.Windows.Forms.Padding(18, 0, 18, 0);
            this.iBInvoiceInfo.Size = new System.Drawing.Size(1214, 62);
            this.iBInvoiceInfo.TabIndex = 0;
            this.iBInvoiceInfo.Text = "Purchase Invoice Details";
            this.iBInvoiceInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.iBInvoiceInfo.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.iBInvoiceInfo.UseVisualStyleBackColor = false;
            // 
            // gbHeader
            // 
            this.gbHeader.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gbHeader.BackColor = System.Drawing.Color.White;
            this.gbHeader.Controls.Add(this.lbUserValue);
            this.gbHeader.Controls.Add(this.lbUser);
            this.gbHeader.Controls.Add(this.dtpInvoiceDate);
            this.gbHeader.Controls.Add(this.lbDate);
            this.gbHeader.Controls.Add(this.cbBranch);
            this.gbHeader.Controls.Add(this.lbBranch);
            this.gbHeader.Controls.Add(this.cbSupplier);
            this.gbHeader.Controls.Add(this.lbSupplier);
            this.gbHeader.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.gbHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.gbHeader.Location = new System.Drawing.Point(24, 94);
            this.gbHeader.Name = "gbHeader";
            this.gbHeader.Size = new System.Drawing.Size(1214, 118);
            this.gbHeader.TabIndex = 1;
            this.gbHeader.TabStop = false;
            this.gbHeader.Text = "Invoice Header";
            // 
            // lbUserValue
            // 
            this.lbUserValue.AutoSize = true;
            this.lbUserValue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.lbUserValue.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lbUserValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.lbUserValue.Location = new System.Drawing.Point(910, 64);
            this.lbUserValue.Name = "lbUserValue";
            this.lbUserValue.Size = new System.Drawing.Size(101, 21);
            this.lbUserValue.TabIndex = 7;
            this.lbUserValue.Text = "CurrentUser";
            // 
            // lbUser
            // 
            this.lbUser.AutoSize = true;
            this.lbUser.BackColor = System.Drawing.Color.White;
            this.lbUser.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lbUser.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lbUser.Location = new System.Drawing.Point(910, 34);
            this.lbUser.Name = "lbUser";
            this.lbUser.Size = new System.Drawing.Size(100, 21);
            this.lbUser.TabIndex = 6;
            this.lbUser.Text = "Created By :";
            // 
            // dtpInvoiceDate
            // 
            this.dtpInvoiceDate.Enabled = false;
            this.dtpInvoiceDate.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpInvoiceDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpInvoiceDate.Location = new System.Drawing.Point(686, 59);
            this.dtpInvoiceDate.Name = "dtpInvoiceDate";
            this.dtpInvoiceDate.Size = new System.Drawing.Size(190, 29);
            this.dtpInvoiceDate.TabIndex = 5;
            // 
            // lbDate
            // 
            this.lbDate.AutoSize = true;
            this.lbDate.BackColor = System.Drawing.Color.White;
            this.lbDate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lbDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lbDate.Location = new System.Drawing.Point(686, 34);
            this.lbDate.Name = "lbDate";
            this.lbDate.Size = new System.Drawing.Size(54, 21);
            this.lbDate.TabIndex = 4;
            this.lbDate.Text = "Date :";
            // 
            // cbBranch
            // 
            this.cbBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbBranch.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbBranch.FormattingEnabled = true;
            this.cbBranch.Location = new System.Drawing.Point(374, 59);
            this.cbBranch.Name = "cbBranch";
            this.cbBranch.Size = new System.Drawing.Size(280, 29);
            this.cbBranch.TabIndex = 3;
            // 
            // lbBranch
            // 
            this.lbBranch.AutoSize = true;
            this.lbBranch.BackColor = System.Drawing.Color.White;
            this.lbBranch.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lbBranch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lbBranch.Location = new System.Drawing.Point(374, 34);
            this.lbBranch.Name = "lbBranch";
            this.lbBranch.Size = new System.Drawing.Size(71, 21);
            this.lbBranch.TabIndex = 2;
            this.lbBranch.Text = "Branch :";
            // 
            // cbSupplier
            // 
            this.cbSupplier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbSupplier.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbSupplier.FormattingEnabled = true;
            this.cbSupplier.Location = new System.Drawing.Point(22, 59);
            this.cbSupplier.Name = "cbSupplier";
            this.cbSupplier.Size = new System.Drawing.Size(320, 29);
            this.cbSupplier.TabIndex = 1;
            // 
            // lbSupplier
            // 
            this.lbSupplier.AutoSize = true;
            this.lbSupplier.BackColor = System.Drawing.Color.White;
            this.lbSupplier.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lbSupplier.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lbSupplier.Location = new System.Drawing.Point(22, 34);
            this.lbSupplier.Name = "lbSupplier";
            this.lbSupplier.Size = new System.Drawing.Size(82, 21);
            this.lbSupplier.TabIndex = 0;
            this.lbSupplier.Text = "Supplier :";
            // 
            // gbDetails
            // 
            this.gbDetails.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gbDetails.BackColor = System.Drawing.Color.White;
            this.gbDetails.Controls.Add(this.bRemoveItem);
            this.gbDetails.Controls.Add(this.bAddItem);
            this.gbDetails.Controls.Add(this.txtUnitCost);
            this.gbDetails.Controls.Add(this.lbUnitCost);
            this.gbDetails.Controls.Add(this.nudQuantity);
            this.gbDetails.Controls.Add(this.lbQuantity);
            this.gbDetails.Controls.Add(this.cbProduct);
            this.gbDetails.Controls.Add(this.lbProduct);
            this.gbDetails.Controls.Add(this.dgvDetails);
            this.gbDetails.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.gbDetails.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.gbDetails.Location = new System.Drawing.Point(24, 226);
            this.gbDetails.Name = "gbDetails";
            this.gbDetails.Size = new System.Drawing.Size(1214, 424);
            this.gbDetails.TabIndex = 2;
            this.gbDetails.TabStop = false;
            this.gbDetails.Text = "Invoice Items";
            // 
            // bRemoveItem
            // 
            this.bRemoveItem.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.bRemoveItem.ButtonType = ReaLTaiizor.Util.HopeButtonType.Danger;
            this.bRemoveItem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bRemoveItem.DangerColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.bRemoveItem.DefaultColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.bRemoveItem.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.bRemoveItem.HoverTextColor = System.Drawing.Color.White;
            this.bRemoveItem.InfoColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.bRemoveItem.Location = new System.Drawing.Point(874, 56);
            this.bRemoveItem.Name = "bRemoveItem";
            this.bRemoveItem.PrimaryColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.bRemoveItem.Size = new System.Drawing.Size(130, 38);
            this.bRemoveItem.SuccessColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.bRemoveItem.TabIndex = 7;
            this.bRemoveItem.Text = "Remove";
            this.bRemoveItem.TextColor = System.Drawing.Color.White;
            this.bRemoveItem.WarningColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(119)))), ((int)(((byte)(6)))));
            this.bRemoveItem.Click += new System.EventHandler(this.bRemoveItem_Click);
            // 
            // bAddItem
            // 
            this.bAddItem.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.bAddItem.ButtonType = ReaLTaiizor.Util.HopeButtonType.Primary;
            this.bAddItem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bAddItem.DangerColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.bAddItem.DefaultColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.bAddItem.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.bAddItem.HoverTextColor = System.Drawing.Color.White;
            this.bAddItem.InfoColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.bAddItem.Location = new System.Drawing.Point(720, 56);
            this.bAddItem.Name = "bAddItem";
            this.bAddItem.PrimaryColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.bAddItem.Size = new System.Drawing.Size(140, 38);
            this.bAddItem.SuccessColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.bAddItem.TabIndex = 6;
            this.bAddItem.Text = "+ Add Item";
            this.bAddItem.TextColor = System.Drawing.Color.White;
            this.bAddItem.WarningColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(119)))), ((int)(((byte)(6)))));
            this.bAddItem.Click += new System.EventHandler(this.bAddItem_Click);
            // 
            // txtUnitCost
            // 
            this.txtUnitCost.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtUnitCost.Location = new System.Drawing.Point(536, 59);
            this.txtUnitCost.Name = "txtUnitCost";
            this.txtUnitCost.Size = new System.Drawing.Size(160, 29);
            this.txtUnitCost.TabIndex = 5;
            // 
            // lbUnitCost
            // 
            this.lbUnitCost.AutoSize = true;
            this.lbUnitCost.BackColor = System.Drawing.Color.White;
            this.lbUnitCost.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lbUnitCost.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lbUnitCost.Location = new System.Drawing.Point(536, 34);
            this.lbUnitCost.Name = "lbUnitCost";
            this.lbUnitCost.Size = new System.Drawing.Size(88, 21);
            this.lbUnitCost.TabIndex = 4;
            this.lbUnitCost.Text = "Unit Cost :";
            // 
            // nudQuantity
            // 
            this.nudQuantity.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.nudQuantity.Location = new System.Drawing.Point(384, 59);
            this.nudQuantity.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.nudQuantity.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudQuantity.Name = "nudQuantity";
            this.nudQuantity.Size = new System.Drawing.Size(130, 29);
            this.nudQuantity.TabIndex = 3;
            this.nudQuantity.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lbQuantity
            // 
            this.lbQuantity.AutoSize = true;
            this.lbQuantity.BackColor = System.Drawing.Color.White;
            this.lbQuantity.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lbQuantity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lbQuantity.Location = new System.Drawing.Point(384, 34);
            this.lbQuantity.Name = "lbQuantity";
            this.lbQuantity.Size = new System.Drawing.Size(85, 21);
            this.lbQuantity.TabIndex = 2;
            this.lbQuantity.Text = "Quantity :";
            // 
            // cbProduct
            // 
            this.cbProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbProduct.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbProduct.FormattingEnabled = true;
            this.cbProduct.Location = new System.Drawing.Point(22, 59);
            this.cbProduct.Name = "cbProduct";
            this.cbProduct.Size = new System.Drawing.Size(340, 29);
            this.cbProduct.TabIndex = 1;
            // 
            // lbProduct
            // 
            this.lbProduct.AutoSize = true;
            this.lbProduct.BackColor = System.Drawing.Color.White;
            this.lbProduct.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lbProduct.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lbProduct.Location = new System.Drawing.Point(22, 34);
            this.lbProduct.Name = "lbProduct";
            this.lbProduct.Size = new System.Drawing.Size(78, 21);
            this.lbProduct.TabIndex = 0;
            this.lbProduct.Text = "Product :";
            // 
            // dgvDetails
            // 
            this.dgvDetails.AllowUserToAddRows = false;
            this.dgvDetails.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.dgvDetails.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvDetails.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvDetails.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDetails.BackgroundColor = System.Drawing.Color.White;
            this.dgvDetails.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvDetails.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            this.dgvDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvDetails.ColumnHeadersHeight = 40;
            this.dgvDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            dataGridViewCellStyle3.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvDetails.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvDetails.EnableHeadersVisualStyles = false;
            this.dgvDetails.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.dgvDetails.Location = new System.Drawing.Point(18, 112);
            this.dgvDetails.MultiSelect = false;
            this.dgvDetails.Name = "dgvDetails";
            this.dgvDetails.ReadOnly = true;
            this.dgvDetails.RowHeadersVisible = false;
            this.dgvDetails.RowHeadersWidth = 51;
            this.dgvDetails.RowTemplate.Height = 34;
            this.dgvDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDetails.Size = new System.Drawing.Size(1178, 294);
            this.dgvDetails.TabIndex = 8;
            // 
            // lbTotalTitle
            // 
            this.lbTotalTitle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lbTotalTitle.AutoSize = true;
            this.lbTotalTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.lbTotalTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lbTotalTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lbTotalTitle.Location = new System.Drawing.Point(24, 674);
            this.lbTotalTitle.Name = "lbTotalTitle";
            this.lbTotalTitle.Size = new System.Drawing.Size(143, 25);
            this.lbTotalTitle.TabIndex = 3;
            this.lbTotalTitle.Text = "Total Amount :";
            // 
            // tlbTotalAmount
            // 
            this.tlbTotalAmount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.tlbTotalAmount.AutoSize = true;
            this.tlbTotalAmount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.tlbTotalAmount.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.tlbTotalAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.tlbTotalAmount.Location = new System.Drawing.Point(162, 674);
            this.tlbTotalAmount.Name = "tlbTotalAmount";
            this.tlbTotalAmount.Size = new System.Drawing.Size(50, 25);
            this.tlbTotalAmount.TabIndex = 4;
            this.tlbTotalAmount.Text = "0.00";
            // 
            // bSave
            // 
            this.bSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.bSave.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.bSave.ButtonType = ReaLTaiizor.Util.HopeButtonType.Success;
            this.bSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bSave.DangerColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.bSave.DefaultColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.bSave.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.bSave.HoverTextColor = System.Drawing.Color.White;
            this.bSave.InfoColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.bSave.Location = new System.Drawing.Point(944, 666);
            this.bSave.Name = "bSave";
            this.bSave.PrimaryColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.bSave.Size = new System.Drawing.Size(160, 40);
            this.bSave.SuccessColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.bSave.TabIndex = 5;
            this.bSave.Text = "Save Invoice";
            this.bSave.TextColor = System.Drawing.Color.White;
            this.bSave.WarningColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(119)))), ((int)(((byte)(6)))));
            this.bSave.Click += new System.EventHandler(this.bSave_Click);
            // 
            // bClose
            // 
            this.bClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.bClose.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.bClose.ButtonType = ReaLTaiizor.Util.HopeButtonType.Info;
            this.bClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bClose.DangerColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.bClose.DefaultColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.bClose.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.bClose.HoverTextColor = System.Drawing.Color.White;
            this.bClose.InfoColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.bClose.Location = new System.Drawing.Point(1118, 666);
            this.bClose.Name = "bClose";
            this.bClose.PrimaryColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.bClose.Size = new System.Drawing.Size(120, 40);
            this.bClose.SuccessColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.bClose.TabIndex = 6;
            this.bClose.Text = "Close";
            this.bClose.TextColor = System.Drawing.Color.White;
            this.bClose.WarningColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(119)))), ((int)(((byte)(6)))));
            this.bClose.Click += new System.EventHandler(this.bClose_Click);
            // 
            // frmPurchaseInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.ClientSize = new System.Drawing.Size(1262, 725);
            this.Controls.Add(this.bClose);
            this.Controls.Add(this.bSave);
            this.Controls.Add(this.tlbTotalAmount);
            this.Controls.Add(this.lbTotalTitle);
            this.Controls.Add(this.gbDetails);
            this.Controls.Add(this.gbHeader);
            this.Controls.Add(this.iBInvoiceInfo);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "frmPurchaseInfo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Purchase Invoice";
            this.Load += new System.EventHandler(this.frmPurchasesInfo_Load);
            this.gbHeader.ResumeLayout(false);
            this.gbHeader.PerformLayout();
            this.gbDetails.ResumeLayout(false);
            this.gbDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetails)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }



        #endregion

        private FontAwesome.Sharp.IconButton iBInvoiceInfo;
        private System.Windows.Forms.GroupBox gbHeader;
        private ReaLTaiizor.Controls.CrownLabel lbUserValue;
        private ReaLTaiizor.Controls.CrownLabel lbUser;
        private System.Windows.Forms.DateTimePicker dtpInvoiceDate;
        private ReaLTaiizor.Controls.CrownLabel lbDate;
        private System.Windows.Forms.ComboBox cbBranch;
        private ReaLTaiizor.Controls.CrownLabel lbBranch;
        private System.Windows.Forms.ComboBox cbSupplier;
        private ReaLTaiizor.Controls.CrownLabel lbSupplier;
        private System.Windows.Forms.GroupBox gbDetails;
        private ReaLTaiizor.Controls.HopeButton bRemoveItem;
        private ReaLTaiizor.Controls.HopeButton bAddItem;
        private System.Windows.Forms.TextBox txtUnitCost;
        private ReaLTaiizor.Controls.CrownLabel lbUnitCost;
        private System.Windows.Forms.NumericUpDown nudQuantity;
        private ReaLTaiizor.Controls.CrownLabel lbQuantity;
        private System.Windows.Forms.ComboBox cbProduct;
        private ReaLTaiizor.Controls.CrownLabel lbProduct;
        private System.Windows.Forms.DataGridView dgvDetails;
        private ReaLTaiizor.Controls.CrownLabel lbTotalTitle;
        private ReaLTaiizor.Controls.CrownLabel tlbTotalAmount;
        private ReaLTaiizor.Controls.HopeButton bSave;
        private ReaLTaiizor.Controls.HopeButton bClose;
    }
}