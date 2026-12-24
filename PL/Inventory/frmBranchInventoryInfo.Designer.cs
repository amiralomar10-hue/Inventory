using System;

namespace PL.Inventory
{
    partial class frmBranchInventoryInfo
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
            this.ibBranchInventoryInfo = new FontAwesome.Sharp.IconButton();
            this.pnlCard = new System.Windows.Forms.Panel();
            this.lbInventoryID = new System.Windows.Forms.Label();
            this.tlbInventoryID = new System.Windows.Forms.Label();
            this.lbBranch = new System.Windows.Forms.Label();
            this.cbBranch = new System.Windows.Forms.ComboBox();
            this.lbProduct = new System.Windows.Forms.Label();
            this.cbProduct = new System.Windows.Forms.ComboBox();
            this.lbQuantity = new System.Windows.Forms.Label();
            this.tQuantity = new ReaLTaiizor.Controls.HopeTextBox();
            this.lbReorderLevel = new System.Windows.Forms.Label();
            this.tReorderLevel = new ReaLTaiizor.Controls.HopeTextBox();
            this.bClose = new ReaLTaiizor.Controls.HopeButton();
            this.bSave = new ReaLTaiizor.Controls.HopeButton();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.pnlCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // ibBranchInventoryInfo
            // 
            this.ibBranchInventoryInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.ibBranchInventoryInfo.FlatAppearance.BorderSize = 0;
            this.ibBranchInventoryInfo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ibBranchInventoryInfo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.ibBranchInventoryInfo.ForeColor = System.Drawing.Color.White;
            this.ibBranchInventoryInfo.IconChar = FontAwesome.Sharp.IconChar.BoxesStacked;
            this.ibBranchInventoryInfo.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(189)))), ((int)(((byte)(248)))));
            this.ibBranchInventoryInfo.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.ibBranchInventoryInfo.IconSize = 36;
            this.ibBranchInventoryInfo.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ibBranchInventoryInfo.Location = new System.Drawing.Point(20, 16);
            this.ibBranchInventoryInfo.Name = "ibBranchInventoryInfo";
            this.ibBranchInventoryInfo.Padding = new System.Windows.Forms.Padding(18, 0, 18, 0);
            this.ibBranchInventoryInfo.Size = new System.Drawing.Size(740, 70);
            this.ibBranchInventoryInfo.TabIndex = 0;
            this.ibBranchInventoryInfo.Text = "Branch Stock Information";
            this.ibBranchInventoryInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ibBranchInventoryInfo.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.ibBranchInventoryInfo.UseVisualStyleBackColor = false;
            // 
            // pnlCard
            // 
            this.pnlCard.BackColor = System.Drawing.Color.White;
            this.pnlCard.Controls.Add(this.lbInventoryID);
            this.pnlCard.Controls.Add(this.tlbInventoryID);
            this.pnlCard.Controls.Add(this.lbBranch);
            this.pnlCard.Controls.Add(this.cbBranch);
            this.pnlCard.Controls.Add(this.lbProduct);
            this.pnlCard.Controls.Add(this.cbProduct);
            this.pnlCard.Controls.Add(this.lbQuantity);
            this.pnlCard.Controls.Add(this.tQuantity);
            this.pnlCard.Controls.Add(this.lbReorderLevel);
            this.pnlCard.Controls.Add(this.tReorderLevel);
            this.pnlCard.Controls.Add(this.bClose);
            this.pnlCard.Controls.Add(this.bSave);
            this.pnlCard.Location = new System.Drawing.Point(20, 100);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Size = new System.Drawing.Size(740, 360);
            this.pnlCard.TabIndex = 1;
            // 
            // lbInventoryID
            // 
            this.lbInventoryID.AutoSize = true;
            this.lbInventoryID.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lbInventoryID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lbInventoryID.Location = new System.Drawing.Point(24, 24);
            this.lbInventoryID.Name = "lbInventoryID";
            this.lbInventoryID.Size = new System.Drawing.Size(81, 21);
            this.lbInventoryID.TabIndex = 0;
            this.lbInventoryID.Text = "Stock ID :";
            // 
            // tlbInventoryID
            // 
            this.tlbInventoryID.AutoSize = true;
            this.tlbInventoryID.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.tlbInventoryID.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.tlbInventoryID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.tlbInventoryID.Location = new System.Drawing.Point(145, 24);
            this.tlbInventoryID.Name = "tlbInventoryID";
            this.tlbInventoryID.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
            this.tlbInventoryID.Size = new System.Drawing.Size(53, 25);
            this.tlbInventoryID.TabIndex = 1;
            this.tlbInventoryID.Text = "N/A";
            // 
            // lbBranch
            // 
            this.lbBranch.AutoSize = true;
            this.lbBranch.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lbBranch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lbBranch.Location = new System.Drawing.Point(24, 74);
            this.lbBranch.Name = "lbBranch";
            this.lbBranch.Size = new System.Drawing.Size(71, 21);
            this.lbBranch.TabIndex = 2;
            this.lbBranch.Text = "Branch :";
            // 
            // cbBranch
            // 
            this.cbBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbBranch.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbBranch.FormattingEnabled = true;
            this.cbBranch.Location = new System.Drawing.Point(145, 70);
            this.cbBranch.Name = "cbBranch";
            this.cbBranch.Size = new System.Drawing.Size(220, 31);
            this.cbBranch.TabIndex = 1;
            // 
            // lbProduct
            // 
            this.lbProduct.AutoSize = true;
            this.lbProduct.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lbProduct.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lbProduct.Location = new System.Drawing.Point(395, 74);
            this.lbProduct.Name = "lbProduct";
            this.lbProduct.Size = new System.Drawing.Size(78, 21);
            this.lbProduct.TabIndex = 3;
            this.lbProduct.Text = "Product :";
            // 
            // cbProduct
            // 
            this.cbProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbProduct.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbProduct.FormattingEnabled = true;
            this.cbProduct.Location = new System.Drawing.Point(495, 70);
            this.cbProduct.Name = "cbProduct";
            this.cbProduct.Size = new System.Drawing.Size(220, 31);
            this.cbProduct.TabIndex = 2;
            // 
            // lbQuantity
            // 
            this.lbQuantity.AutoSize = true;
            this.lbQuantity.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lbQuantity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lbQuantity.Location = new System.Drawing.Point(24, 134);
            this.lbQuantity.Name = "lbQuantity";
            this.lbQuantity.Size = new System.Drawing.Size(85, 21);
            this.lbQuantity.TabIndex = 4;
            this.lbQuantity.Text = "Quantity :";
            // 
            // tQuantity
            // 
            this.tQuantity.BackColor = System.Drawing.Color.White;
            this.tQuantity.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.tQuantity.BorderColorA = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.tQuantity.BorderColorB = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.tQuantity.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.tQuantity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.tQuantity.Hint = "0";
            this.tQuantity.Location = new System.Drawing.Point(145, 126);
            this.tQuantity.MaxLength = 32767;
            this.tQuantity.Multiline = false;
            this.tQuantity.Name = "tQuantity";
            this.tQuantity.PasswordChar = '\0';
            this.tQuantity.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.tQuantity.SelectedText = "";
            this.tQuantity.SelectionLength = 0;
            this.tQuantity.SelectionStart = 0;
            this.tQuantity.Size = new System.Drawing.Size(220, 39);
            this.tQuantity.TabIndex = 3;
            this.tQuantity.TabStop = false;
            this.tQuantity.UseSystemPasswordChar = false;
            // 
            // lbReorderLevel
            // 
            this.lbReorderLevel.AutoSize = true;
            this.lbReorderLevel.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lbReorderLevel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lbReorderLevel.Location = new System.Drawing.Point(377, 134);
            this.lbReorderLevel.Name = "lbReorderLevel";
            this.lbReorderLevel.Size = new System.Drawing.Size(112, 21);
            this.lbReorderLevel.TabIndex = 5;
            this.lbReorderLevel.Text = "Reorder Min :";
            // 
            // tReorderLevel
            // 
            this.tReorderLevel.BackColor = System.Drawing.Color.White;
            this.tReorderLevel.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.tReorderLevel.BorderColorA = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.tReorderLevel.BorderColorB = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.tReorderLevel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.tReorderLevel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.tReorderLevel.Hint = "0";
            this.tReorderLevel.Location = new System.Drawing.Point(495, 126);
            this.tReorderLevel.MaxLength = 32767;
            this.tReorderLevel.Multiline = false;
            this.tReorderLevel.Name = "tReorderLevel";
            this.tReorderLevel.PasswordChar = '\0';
            this.tReorderLevel.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.tReorderLevel.SelectedText = "";
            this.tReorderLevel.SelectionLength = 0;
            this.tReorderLevel.SelectionStart = 0;
            this.tReorderLevel.Size = new System.Drawing.Size(220, 39);
            this.tReorderLevel.TabIndex = 4;
            this.tReorderLevel.TabStop = false;
            this.tReorderLevel.UseSystemPasswordChar = false;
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
            this.bClose.Location = new System.Drawing.Point(458, 298);
            this.bClose.Name = "bClose";
            this.bClose.PrimaryColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.bClose.Size = new System.Drawing.Size(125, 40);
            this.bClose.SuccessColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.bClose.TabIndex = 5;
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
            this.bSave.Location = new System.Drawing.Point(595, 298);
            this.bSave.Name = "bSave";
            this.bSave.PrimaryColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.bSave.Size = new System.Drawing.Size(125, 40);
            this.bSave.SuccessColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.bSave.TabIndex = 6;
            this.bSave.Text = "Save";
            this.bSave.TextColor = System.Drawing.Color.White;
            this.bSave.WarningColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(119)))), ((int)(((byte)(6)))));
            this.bSave.Click += new System.EventHandler(this.bSave_Click);
            // 
            // errorProvider
            // 
            this.errorProvider.ContainerControl = this;
            // 
            // frmBranchInventoryInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.ClientSize = new System.Drawing.Size(780, 480);
            this.Controls.Add(this.pnlCard);
            this.Controls.Add(this.ibBranchInventoryInfo);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "frmBranchInventoryInfo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Branch Stock Information";
            this.Load += new System.EventHandler(this.frmBranchInventoryInfo_Load);
            this.pnlCard.ResumeLayout(false);
            this.pnlCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private FontAwesome.Sharp.IconButton ibBranchInventoryInfo;
        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.Label lbInventoryID;
        private System.Windows.Forms.Label tlbInventoryID;
        private System.Windows.Forms.Label lbBranch;
        private System.Windows.Forms.ComboBox cbBranch;
        private System.Windows.Forms.Label lbProduct;
        private System.Windows.Forms.ComboBox cbProduct;
        private System.Windows.Forms.Label lbQuantity;
        private ReaLTaiizor.Controls.HopeTextBox tQuantity;
        private System.Windows.Forms.Label lbReorderLevel;
        private ReaLTaiizor.Controls.HopeTextBox tReorderLevel;
        private ReaLTaiizor.Controls.HopeButton bSave;
        private ReaLTaiizor.Controls.HopeButton bClose;
        private System.Windows.Forms.ErrorProvider errorProvider;

       
    }
}