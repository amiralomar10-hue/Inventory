using System;

namespace PL.Purchases
{
    partial class frmShowPurchaseInvoice
    {
        private System.ComponentModel.IContainer components = null;

        private FontAwesome.Sharp.IconButton ibHeader;
        private System.Windows.Forms.Panel pnlContent;
        private usePurchaseInvoiceInfo usePurchaseInvoiceInfo1;
        private System.Windows.Forms.Panel pnlBottom;
        private ReaLTaiizor.Controls.HopeButton bClose;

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
            this.ibHeader = new FontAwesome.Sharp.IconButton();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.usePurchaseInvoiceInfo1 = new PL.Purchases.usePurchaseInvoiceInfo();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.bClose = new ReaLTaiizor.Controls.HopeButton();
            this.hopeButton1 = new ReaLTaiizor.Controls.HopeButton();
            this.pnlContent.SuspendLayout();
            this.pnlBottom.SuspendLayout();
            this.SuspendLayout();
            // 
            // ibHeader
            // 
            this.ibHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.ibHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.ibHeader.FlatAppearance.BorderSize = 0;
            this.ibHeader.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ibHeader.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.ibHeader.ForeColor = System.Drawing.Color.White;
            this.ibHeader.IconChar = FontAwesome.Sharp.IconChar.FileInvoice;
            this.ibHeader.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(130)))), ((int)(((byte)(246)))));
            this.ibHeader.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.ibHeader.IconSize = 32;
            this.ibHeader.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ibHeader.Location = new System.Drawing.Point(0, 0);
            this.ibHeader.Name = "ibHeader";
            this.ibHeader.Padding = new System.Windows.Forms.Padding(18, 0, 18, 0);
            this.ibHeader.Size = new System.Drawing.Size(992, 66);
            this.ibHeader.TabIndex = 2;
            this.ibHeader.Text = "Purchase Invoice Details";
            this.ibHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ibHeader.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.ibHeader.UseVisualStyleBackColor = false;
            // 
            // pnlContent
            // 
            this.pnlContent.Controls.Add(this.usePurchaseInvoiceInfo1);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(0, 66);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Padding = new System.Windows.Forms.Padding(16, 17, 16, 17);
            this.pnlContent.Size = new System.Drawing.Size(992, 531);
            this.pnlContent.TabIndex = 0;
            // 
            // usePurchaseInvoiceInfo1
            // 
            this.usePurchaseInvoiceInfo1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.usePurchaseInvoiceInfo1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.usePurchaseInvoiceInfo1.Location = new System.Drawing.Point(16, 17);
            this.usePurchaseInvoiceInfo1.Name = "usePurchaseInvoiceInfo1";
            this.usePurchaseInvoiceInfo1.Size = new System.Drawing.Size(960, 497);
            this.usePurchaseInvoiceInfo1.TabIndex = 0;
            // 
            // pnlBottom
            // 
            this.pnlBottom.BackColor = System.Drawing.Color.White;
            this.pnlBottom.Controls.Add(this.hopeButton1);
            this.pnlBottom.Controls.Add(this.bClose);
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Location = new System.Drawing.Point(0, 597);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Size = new System.Drawing.Size(992, 64);
            this.pnlBottom.TabIndex = 1;
            // 
            // bClose
            // 
            this.bClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.bClose.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(223)))), ((int)(((byte)(230)))));
            this.bClose.ButtonType = ReaLTaiizor.Util.HopeButtonType.Info;
            this.bClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bClose.DangerColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(108)))), ((int)(((byte)(108)))));
            this.bClose.DefaultColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.bClose.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.bClose.HoverTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.bClose.InfoColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(147)))), ((int)(((byte)(153)))));
            this.bClose.Location = new System.Drawing.Point(1632, 12);
            this.bClose.Name = "bClose";
            this.bClose.PrimaryColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(158)))), ((int)(((byte)(255)))));
            this.bClose.Size = new System.Drawing.Size(120, 41);
            this.bClose.SuccessColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(194)))), ((int)(((byte)(58)))));
            this.bClose.TabIndex = 0;
            this.bClose.Text = "Close";
            this.bClose.TextColor = System.Drawing.Color.White;
            this.bClose.WarningColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(162)))), ((int)(((byte)(60)))));
            this.bClose.Click += new System.EventHandler(this.bClose_Click);
            // 
            // hopeButton1
            // 
            this.hopeButton1.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.hopeButton1.ButtonType = ReaLTaiizor.Util.HopeButtonType.Info;
            this.hopeButton1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.hopeButton1.DangerColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.hopeButton1.DefaultColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.hopeButton1.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.hopeButton1.HoverTextColor = System.Drawing.Color.White;
            this.hopeButton1.InfoColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.hopeButton1.Location = new System.Drawing.Point(843, 12);
            this.hopeButton1.Name = "hopeButton1";
            this.hopeButton1.PrimaryColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.hopeButton1.Size = new System.Drawing.Size(120, 40);
            this.hopeButton1.SuccessColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.hopeButton1.TabIndex = 3;
            this.hopeButton1.Text = "Close";
            this.hopeButton1.TextColor = System.Drawing.Color.White;
            this.hopeButton1.WarningColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(119)))), ((int)(((byte)(6)))));
            this.hopeButton1.Click += new System.EventHandler(this.hopeButton1_Click);
            // 
            // frmShowPurchaseInvoice
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.ClientSize = new System.Drawing.Size(992, 661);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.ibHeader);
            this.Name = "frmShowPurchaseInvoice";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Purchase Invoice Details";
            this.Load += new System.EventHandler(this.frmShowPurchaseInvoice_Load);
            this.pnlContent.ResumeLayout(false);
            this.pnlBottom.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private ReaLTaiizor.Controls.HopeButton hopeButton1;
    }
}