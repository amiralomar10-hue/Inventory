using System;

namespace PL.Products
{
    partial class frmShowProduct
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
            this.ibShowProduct = new FontAwesome.Sharp.IconButton();
            this.pnlCard = new System.Windows.Forms.Panel();
            this.bClose = new ReaLTaiizor.Controls.HopeButton();
            this.uscProductInfo1 = new PL.Products.uscProductInfo();
            this.pnlCard.SuspendLayout();
            this.SuspendLayout();
            // 
            // ibShowProduct
            // 
            this.ibShowProduct.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.ibShowProduct.FlatAppearance.BorderSize = 0;
            this.ibShowProduct.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ibShowProduct.Flip = FontAwesome.Sharp.FlipOrientation.Normal;
            this.ibShowProduct.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.ibShowProduct.ForeColor = System.Drawing.Color.White;
            this.ibShowProduct.IconChar = FontAwesome.Sharp.IconChar.Archive;
            this.ibShowProduct.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(189)))), ((int)(((byte)(248)))));
            this.ibShowProduct.IconSize = 38;
            this.ibShowProduct.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ibShowProduct.Location = new System.Drawing.Point(20, 16);
            this.ibShowProduct.Name = "ibShowProduct";
            this.ibShowProduct.Padding = new System.Windows.Forms.Padding(18, 0, 18, 0);
            this.ibShowProduct.Rotation = 0D;
            this.ibShowProduct.Size = new System.Drawing.Size(660, 70);
            this.ibShowProduct.TabIndex = 0;
            this.ibShowProduct.Text = "Product Details";
            this.ibShowProduct.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ibShowProduct.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.ibShowProduct.UseVisualStyleBackColor = false;
            // 
            // pnlCard
            // 
            this.pnlCard.BackColor = System.Drawing.Color.White;
            this.pnlCard.Controls.Add(this.uscProductInfo1);
            this.pnlCard.Location = new System.Drawing.Point(20, 100);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Padding = new System.Windows.Forms.Padding(8);
            this.pnlCard.Size = new System.Drawing.Size(660, 376);
            this.pnlCard.TabIndex = 1;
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
            this.bClose.Location = new System.Drawing.Point(560, 492);
            this.bClose.Name = "bClose";
            this.bClose.PrimaryColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.bClose.Size = new System.Drawing.Size(120, 40);
            this.bClose.SuccessColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.bClose.TabIndex = 2;
            this.bClose.Text = "Close";
            this.bClose.TextColor = System.Drawing.Color.White;
            this.bClose.WarningColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(119)))), ((int)(((byte)(6)))));
            this.bClose.Click += new System.EventHandler(this.bClose_Click_1);
            // 
            // uscProductInfo1
            // 
            this.uscProductInfo1.BackColor = System.Drawing.Color.White;
            this.uscProductInfo1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uscProductInfo1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.uscProductInfo1.Location = new System.Drawing.Point(8, 8);
            this.uscProductInfo1.Name = "uscProductInfo1";
            this.uscProductInfo1.Size = new System.Drawing.Size(644, 360);
            this.uscProductInfo1.TabIndex = 0;
            // 
            // frmShowProduct
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.ClientSize = new System.Drawing.Size(700, 548);
            this.Controls.Add(this.bClose);
            this.Controls.Add(this.pnlCard);
            this.Controls.Add(this.ibShowProduct);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "frmShowProduct";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Show Product Details";
            this.Load += new System.EventHandler(this.frmShowProduct_Load_1);
            this.pnlCard.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private FontAwesome.Sharp.IconButton ibShowProduct;
        private System.Windows.Forms.Panel pnlCard;
        private uscProductInfo uscProductInfo1;
        private ReaLTaiizor.Controls.HopeButton bClose;
        private EventHandler frmShowProduct_Load;
        private EventHandler bClose_Click;
    }
}