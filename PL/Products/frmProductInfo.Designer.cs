using System;

namespace PL.Products
{
    partial class frmProductInfo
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
            this.ibProductInfo = new FontAwesome.Sharp.IconButton();
            this.pnlCard = new System.Windows.Forms.Panel();
            this.lbID = new System.Windows.Forms.Label();
            this.tlbID = new System.Windows.Forms.Label();
            this.lbName = new System.Windows.Forms.Label();
            this.tProductName = new ReaLTaiizor.Controls.HopeTextBox();
            this.lbSKU = new System.Windows.Forms.Label();
            this.tSKU = new ReaLTaiizor.Controls.HopeTextBox();
            this.lbPrice = new System.Windows.Forms.Label();
            this.tPrice = new ReaLTaiizor.Controls.HopeTextBox();
            this.lbCategory = new System.Windows.Forms.Label();
            this.cbCategory = new System.Windows.Forms.ComboBox();
            this.lbSupplier = new System.Windows.Forms.Label();
            this.cbSupplier = new System.Windows.Forms.ComboBox();
            this.lbProdDate = new System.Windows.Forms.Label();
            this.dtpProductionDate = new System.Windows.Forms.DateTimePicker();
            this.lbExpDate = new System.Windows.Forms.Label();
            this.dtpExpiryDate = new System.Windows.Forms.DateTimePicker();
            this.lbIsActive = new System.Windows.Forms.Label();
            this.rbActive = new ReaLTaiizor.Controls.HopeRadioButton();
            this.rbInactive = new ReaLTaiizor.Controls.HopeRadioButton();
            this.bClose = new ReaLTaiizor.Controls.HopeButton();
            this.bSave = new ReaLTaiizor.Controls.HopeButton();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.pnlCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // ibProductInfo
            // 
            this.ibProductInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.ibProductInfo.FlatAppearance.BorderSize = 0;
            this.ibProductInfo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ibProductInfo.Flip = FontAwesome.Sharp.FlipOrientation.Normal;
            this.ibProductInfo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.ibProductInfo.ForeColor = System.Drawing.Color.White;
            this.ibProductInfo.IconChar = FontAwesome.Sharp.IconChar.ShoppingCart;
            this.ibProductInfo.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(189)))), ((int)(((byte)(248)))));
            this.ibProductInfo.IconSize = 38;
            this.ibProductInfo.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ibProductInfo.Location = new System.Drawing.Point(20, 16);
            this.ibProductInfo.Name = "ibProductInfo";
            this.ibProductInfo.Padding = new System.Windows.Forms.Padding(18, 0, 18, 0);
            this.ibProductInfo.Rotation = 0D;
            this.ibProductInfo.Size = new System.Drawing.Size(760, 70);
            this.ibProductInfo.TabIndex = 0;
            this.ibProductInfo.Text = "Product Information";
            this.ibProductInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ibProductInfo.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.ibProductInfo.UseVisualStyleBackColor = false;
            // 
            // pnlCard
            // 
            this.pnlCard.BackColor = System.Drawing.Color.White;
            this.pnlCard.Controls.Add(this.lbID);
            this.pnlCard.Controls.Add(this.tlbID);
            this.pnlCard.Controls.Add(this.lbName);
            this.pnlCard.Controls.Add(this.tProductName);
            this.pnlCard.Controls.Add(this.lbSKU);
            this.pnlCard.Controls.Add(this.tSKU);
            this.pnlCard.Controls.Add(this.lbPrice);
            this.pnlCard.Controls.Add(this.tPrice);
            this.pnlCard.Controls.Add(this.lbCategory);
            this.pnlCard.Controls.Add(this.cbCategory);
            this.pnlCard.Controls.Add(this.lbSupplier);
            this.pnlCard.Controls.Add(this.cbSupplier);
            this.pnlCard.Controls.Add(this.lbProdDate);
            this.pnlCard.Controls.Add(this.dtpProductionDate);
            this.pnlCard.Controls.Add(this.lbExpDate);
            this.pnlCard.Controls.Add(this.dtpExpiryDate);
            this.pnlCard.Controls.Add(this.lbIsActive);
            this.pnlCard.Controls.Add(this.rbActive);
            this.pnlCard.Controls.Add(this.rbInactive);
            this.pnlCard.Controls.Add(this.bClose);
            this.pnlCard.Controls.Add(this.bSave);
            this.pnlCard.Location = new System.Drawing.Point(20, 100);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Size = new System.Drawing.Size(760, 445);
            this.pnlCard.TabIndex = 1;
            // 
            // lbID
            // 
            this.lbID.AutoSize = true;
            this.lbID.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lbID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lbID.Location = new System.Drawing.Point(24, 22);
            this.lbID.Name = "lbID";
            this.lbID.Size = new System.Drawing.Size(99, 21);
            this.lbID.TabIndex = 0;
            this.lbID.Text = "Product ID :";
            // 
            // tlbID
            // 
            this.tlbID.AutoSize = true;
            this.tlbID.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.tlbID.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.tlbID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.tlbID.Location = new System.Drawing.Point(125, 22);
            this.tlbID.Name = "tlbID";
            this.tlbID.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
            this.tlbID.Size = new System.Drawing.Size(53, 25);
            this.tlbID.TabIndex = 1;
            this.tlbID.Text = "N/A";
            // 
            // lbName
            // 
            this.lbName.AutoSize = true;
            this.lbName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lbName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lbName.Location = new System.Drawing.Point(24, 68);
            this.lbName.Name = "lbName";
            this.lbName.Size = new System.Drawing.Size(128, 21);
            this.lbName.TabIndex = 2;
            this.lbName.Text = "Product Name :";
            // 
            // tProductName
            // 
            this.tProductName.BackColor = System.Drawing.Color.White;
            this.tProductName.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.tProductName.BorderColorA = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.tProductName.BorderColorB = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.tProductName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.tProductName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.tProductName.Hint = "Enter product name";
            this.tProductName.Location = new System.Drawing.Point(145, 60);
            this.tProductName.MaxLength = 32767;
            this.tProductName.Multiline = false;
            this.tProductName.Name = "tProductName";
            this.tProductName.PasswordChar = '\0';
            this.tProductName.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.tProductName.SelectedText = "";
            this.tProductName.SelectionLength = 0;
            this.tProductName.SelectionStart = 0;
            this.tProductName.Size = new System.Drawing.Size(220, 39);
            this.tProductName.TabIndex = 1;
            this.tProductName.TabStop = false;
            this.tProductName.UseSystemPasswordChar = false;
            // 
            // lbSKU
            // 
            this.lbSKU.AutoSize = true;
            this.lbSKU.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lbSKU.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lbSKU.Location = new System.Drawing.Point(400, 68);
            this.lbSKU.Name = "lbSKU";
            this.lbSKU.Size = new System.Drawing.Size(49, 21);
            this.lbSKU.TabIndex = 3;
            this.lbSKU.Text = "SKU :";
            // 
            // tSKU
            // 
            this.tSKU.BackColor = System.Drawing.Color.White;
            this.tSKU.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.tSKU.BorderColorA = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.tSKU.BorderColorB = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.tSKU.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.tSKU.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.tSKU.Hint = "Enter SKU code";
            this.tSKU.Location = new System.Drawing.Point(515, 60);
            this.tSKU.MaxLength = 32767;
            this.tSKU.Multiline = false;
            this.tSKU.Name = "tSKU";
            this.tSKU.PasswordChar = '\0';
            this.tSKU.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.tSKU.SelectedText = "";
            this.tSKU.SelectionLength = 0;
            this.tSKU.SelectionStart = 0;
            this.tSKU.Size = new System.Drawing.Size(220, 39);
            this.tSKU.TabIndex = 2;
            this.tSKU.TabStop = false;
            this.tSKU.UseSystemPasswordChar = false;
            this.tSKU.Validating += new System.ComponentModel.CancelEventHandler(this.tSKU_Validating);
            // 
            // lbPrice
            // 
            this.lbPrice.AutoSize = true;
            this.lbPrice.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lbPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lbPrice.Location = new System.Drawing.Point(24, 122);
            this.lbPrice.Name = "lbPrice";
            this.lbPrice.Size = new System.Drawing.Size(56, 21);
            this.lbPrice.TabIndex = 4;
            this.lbPrice.Text = "Price :";
            // 
            // tPrice
            // 
            this.tPrice.BackColor = System.Drawing.Color.White;
            this.tPrice.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.tPrice.BorderColorA = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.tPrice.BorderColorB = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.tPrice.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.tPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.tPrice.Hint = "0.00";
            this.tPrice.Location = new System.Drawing.Point(145, 114);
            this.tPrice.MaxLength = 32767;
            this.tPrice.Multiline = false;
            this.tPrice.Name = "tPrice";
            this.tPrice.PasswordChar = '\0';
            this.tPrice.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.tPrice.SelectedText = "";
            this.tPrice.SelectionLength = 0;
            this.tPrice.SelectionStart = 0;
            this.tPrice.Size = new System.Drawing.Size(220, 39);
            this.tPrice.TabIndex = 3;
            this.tPrice.TabStop = false;
            this.tPrice.UseSystemPasswordChar = false;
            // 
            // lbCategory
            // 
            this.lbCategory.AutoSize = true;
            this.lbCategory.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lbCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lbCategory.Location = new System.Drawing.Point(400, 122);
            this.lbCategory.Name = "lbCategory";
            this.lbCategory.Size = new System.Drawing.Size(88, 21);
            this.lbCategory.TabIndex = 5;
            this.lbCategory.Text = "Category :";
            // 
            // cbCategory
            // 
            this.cbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbCategory.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbCategory.FormattingEnabled = true;
            this.cbCategory.Location = new System.Drawing.Point(515, 118);
            this.cbCategory.Name = "cbCategory";
            this.cbCategory.Size = new System.Drawing.Size(220, 31);
            this.cbCategory.TabIndex = 4;
            // 
            // lbSupplier
            // 
            this.lbSupplier.AutoSize = true;
            this.lbSupplier.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lbSupplier.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lbSupplier.Location = new System.Drawing.Point(24, 176);
            this.lbSupplier.Name = "lbSupplier";
            this.lbSupplier.Size = new System.Drawing.Size(82, 21);
            this.lbSupplier.TabIndex = 6;
            this.lbSupplier.Text = "Supplier :";
            // 
            // cbSupplier
            // 
            this.cbSupplier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbSupplier.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbSupplier.FormattingEnabled = true;
            this.cbSupplier.Location = new System.Drawing.Point(145, 172);
            this.cbSupplier.Name = "cbSupplier";
            this.cbSupplier.Size = new System.Drawing.Size(220, 31);
            this.cbSupplier.TabIndex = 5;
            // 
            // lbProdDate
            // 
            this.lbProdDate.AutoSize = true;
            this.lbProdDate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lbProdDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lbProdDate.Location = new System.Drawing.Point(24, 232);
            this.lbProdDate.Name = "lbProdDate";
            this.lbProdDate.Size = new System.Drawing.Size(98, 21);
            this.lbProdDate.TabIndex = 7;
            this.lbProdDate.Text = "Prod. Date :";
            // 
            // dtpProductionDate
            // 
            this.dtpProductionDate.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpProductionDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpProductionDate.Location = new System.Drawing.Point(145, 228);
            this.dtpProductionDate.Name = "dtpProductionDate";
            this.dtpProductionDate.Size = new System.Drawing.Size(220, 30);
            this.dtpProductionDate.TabIndex = 6;
            // 
            // lbExpDate
            // 
            this.lbExpDate.AutoSize = true;
            this.lbExpDate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lbExpDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lbExpDate.Location = new System.Drawing.Point(400, 232);
            this.lbExpDate.Name = "lbExpDate";
            this.lbExpDate.Size = new System.Drawing.Size(107, 21);
            this.lbExpDate.TabIndex = 8;
            this.lbExpDate.Text = "Expiry Date :";
            // 
            // dtpExpiryDate
            // 
            this.dtpExpiryDate.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpExpiryDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpExpiryDate.Location = new System.Drawing.Point(515, 228);
            this.dtpExpiryDate.Name = "dtpExpiryDate";
            this.dtpExpiryDate.Size = new System.Drawing.Size(220, 30);
            this.dtpExpiryDate.TabIndex = 7;
            // 
            // lbIsActive
            // 
            this.lbIsActive.AutoSize = true;
            this.lbIsActive.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lbIsActive.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lbIsActive.Location = new System.Drawing.Point(400, 176);
            this.lbIsActive.Name = "lbIsActive";
            this.lbIsActive.Size = new System.Drawing.Size(65, 21);
            this.lbIsActive.TabIndex = 9;
            this.lbIsActive.Text = "Status :";
            // 
            // rbActive
            // 
            this.rbActive.Checked = true;
            this.rbActive.CheckedColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.rbActive.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbActive.DisabledColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(198)))), ((int)(((byte)(202)))));
            this.rbActive.DisabledStringColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(187)))), ((int)(((byte)(189)))));
            this.rbActive.Enable = true;
            this.rbActive.EnabledCheckedColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(158)))), ((int)(((byte)(255)))));
            this.rbActive.EnabledStringColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(146)))), ((int)(((byte)(146)))));
            this.rbActive.EnabledUncheckedColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(158)))), ((int)(((byte)(161)))));
            this.rbActive.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rbActive.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.rbActive.Location = new System.Drawing.Point(515, 174);
            this.rbActive.Name = "rbActive";
            this.rbActive.Size = new System.Drawing.Size(81, 20);
            this.rbActive.TabIndex = 10;
            this.rbActive.TabStop = true;
            this.rbActive.Text = "Active";
            // 
            // rbInactive
            // 
            this.rbInactive.CheckedColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.rbInactive.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbInactive.DisabledColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(198)))), ((int)(((byte)(202)))));
            this.rbInactive.DisabledStringColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(187)))), ((int)(((byte)(189)))));
            this.rbInactive.Enable = true;
            this.rbInactive.EnabledCheckedColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(158)))), ((int)(((byte)(255)))));
            this.rbInactive.EnabledStringColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(146)))), ((int)(((byte)(146)))));
            this.rbInactive.EnabledUncheckedColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(158)))), ((int)(((byte)(161)))));
            this.rbInactive.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rbInactive.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.rbInactive.Location = new System.Drawing.Point(615, 174);
            this.rbInactive.Name = "rbInactive";
            this.rbInactive.Size = new System.Drawing.Size(94, 20);
            this.rbInactive.TabIndex = 11;
            this.rbInactive.Text = "Inactive";
            // 
            // bClose
            // 
            this.bClose.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.bClose.ButtonType = ReaLTaiizor.Util.HopeButtonType.Info;
            this.bClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bClose.DangerColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.bClose.DefaultColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.bClose.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.bClose.HoverTextColor = System.Drawing.Color.White;
            this.bClose.InfoColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.bClose.Location = new System.Drawing.Point(475, 382);
            this.bClose.Name = "bClose";
            this.bClose.PrimaryColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.bClose.Size = new System.Drawing.Size(125, 40);
            this.bClose.SuccessColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.bClose.TabIndex = 8;
            this.bClose.Text = "Close";
            this.bClose.TextColor = System.Drawing.Color.White;
            this.bClose.WarningColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(119)))), ((int)(((byte)(6)))));
            this.bClose.Click += new System.EventHandler(this.bClose_Click);
            // 
            // bSave
            // 
            this.bSave.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.bSave.ButtonType = ReaLTaiizor.Util.HopeButtonType.Primary;
            this.bSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bSave.DangerColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.bSave.DefaultColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.bSave.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.bSave.HoverTextColor = System.Drawing.Color.White;
            this.bSave.InfoColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.bSave.Location = new System.Drawing.Point(612, 382);
            this.bSave.Name = "bSave";
            this.bSave.PrimaryColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.bSave.Size = new System.Drawing.Size(125, 40);
            this.bSave.SuccessColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.bSave.TabIndex = 9;
            this.bSave.Text = "Save";
            this.bSave.TextColor = System.Drawing.Color.White;
            this.bSave.WarningColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(119)))), ((int)(((byte)(6)))));
            this.bSave.Click += new System.EventHandler(this.bSave_Click);
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // frmProductInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.ClientSize = new System.Drawing.Size(800, 565);
            this.Controls.Add(this.pnlCard);
            this.Controls.Add(this.ibProductInfo);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "frmProductInfo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Product Information";
            this.Load += new System.EventHandler(this.frmProductInfo_Load);
            this.pnlCard.ResumeLayout(false);
            this.pnlCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private FontAwesome.Sharp.IconButton ibProductInfo;
        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.Label lbID;
        private System.Windows.Forms.Label tlbID;
        private System.Windows.Forms.Label lbName;
        private ReaLTaiizor.Controls.HopeTextBox tProductName;
        private System.Windows.Forms.Label lbSKU;
        private ReaLTaiizor.Controls.HopeTextBox tSKU;
        private System.Windows.Forms.Label lbPrice;
        private ReaLTaiizor.Controls.HopeTextBox tPrice;
        private System.Windows.Forms.Label lbCategory;
        private System.Windows.Forms.ComboBox cbCategory;
        private System.Windows.Forms.Label lbSupplier;
        private System.Windows.Forms.ComboBox cbSupplier;
        private System.Windows.Forms.Label lbProdDate;
        private System.Windows.Forms.DateTimePicker dtpProductionDate;
        private System.Windows.Forms.Label lbExpDate;
        private System.Windows.Forms.DateTimePicker dtpExpiryDate;
        private System.Windows.Forms.Label lbIsActive;
        private ReaLTaiizor.Controls.HopeRadioButton rbActive;
        private ReaLTaiizor.Controls.HopeRadioButton rbInactive;
        private ReaLTaiizor.Controls.HopeButton bSave;
        private ReaLTaiizor.Controls.HopeButton bClose;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        
    }
}