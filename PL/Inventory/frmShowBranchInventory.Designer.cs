using System;
using System.Windows.Forms;

namespace PL.Inventory
{
    partial class frmShowBranchInventory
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
            this.ibShowBranchInventory = new FontAwesome.Sharp.IconButton();
            this.pnlCard = new System.Windows.Forms.Panel();
            this.bClose = new ReaLTaiizor.Controls.HopeButton();
            this.lilbShowProduct = new System.Windows.Forms.LinkLabel();
            this.linkLabelEditBranchInv = new ReaLTaiizor.Controls.LinkLabelEdit();
            this.uscBranchInventoryInfo1 = new PL.Inventory.uscBranchInventoryInfo();
            this.pnlCard.SuspendLayout();
            this.SuspendLayout();
            // 
            // ibShowBranchInventory
            // 
            this.ibShowBranchInventory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.ibShowBranchInventory.FlatAppearance.BorderSize = 0;
            this.ibShowBranchInventory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ibShowBranchInventory.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.ibShowBranchInventory.ForeColor = System.Drawing.Color.White;
            this.ibShowBranchInventory.IconChar = FontAwesome.Sharp.IconChar.BoxesStacked;
            this.ibShowBranchInventory.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(189)))), ((int)(((byte)(248)))));
            this.ibShowBranchInventory.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.ibShowBranchInventory.IconSize = 36;
            this.ibShowBranchInventory.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ibShowBranchInventory.Location = new System.Drawing.Point(20, 16);
            this.ibShowBranchInventory.Name = "ibShowBranchInventory";
            this.ibShowBranchInventory.Padding = new System.Windows.Forms.Padding(18, 0, 18, 0);
            this.ibShowBranchInventory.Size = new System.Drawing.Size(660, 70);
            this.ibShowBranchInventory.TabIndex = 0;
            this.ibShowBranchInventory.Text = "Branch Inventory Details";
            this.ibShowBranchInventory.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ibShowBranchInventory.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.ibShowBranchInventory.UseVisualStyleBackColor = false;
            // 
            // pnlCard
            // 
            this.pnlCard.BackColor = System.Drawing.Color.White;
            this.pnlCard.Controls.Add(this.lilbShowProduct);
            this.pnlCard.Controls.Add(this.linkLabelEditBranchInv);
            this.pnlCard.Controls.Add(this.uscBranchInventoryInfo1);
            this.pnlCard.Location = new System.Drawing.Point(20, 100);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Padding = new System.Windows.Forms.Padding(8);
            this.pnlCard.Size = new System.Drawing.Size(660, 336);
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
            this.bClose.Location = new System.Drawing.Point(560, 452);
            this.bClose.Name = "bClose";
            this.bClose.PrimaryColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.bClose.Size = new System.Drawing.Size(120, 40);
            this.bClose.SuccessColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.bClose.TabIndex = 2;
            this.bClose.Text = "Close";
            this.bClose.TextColor = System.Drawing.Color.White;
            this.bClose.WarningColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(119)))), ((int)(((byte)(6)))));
            this.bClose.Click += new System.EventHandler(this.bClose_Click);
            // 
            // lilbShowProduct
            // 
            this.lilbShowProduct.AutoSize = true;
            this.lilbShowProduct.Location = new System.Drawing.Point(128, 137);
            this.lilbShowProduct.Name = "lilbShowProduct";
            this.lilbShowProduct.Size = new System.Drawing.Size(70, 20);
            this.lilbShowProduct.TabIndex = 1;
            this.lilbShowProduct.TabStop = true;
            this.lilbShowProduct.Text = "see more";
            this.lilbShowProduct.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lilbShowProduct_LinkClicked);
            // 
            // linkLabelEditBranchInv
            // 
            this.linkLabelEditBranchInv.ActiveLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(34)))), ((int)(((byte)(34)))));
            this.linkLabelEditBranchInv.AutoSize = true;
            this.linkLabelEditBranchInv.BackColor = System.Drawing.Color.Transparent;
            this.linkLabelEditBranchInv.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.linkLabelEditBranchInv.LinkBehavior = System.Windows.Forms.LinkBehavior.NeverUnderline;
            this.linkLabelEditBranchInv.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(34)))), ((int)(((byte)(37)))));
            this.linkLabelEditBranchInv.Location = new System.Drawing.Point(507, 26);
            this.linkLabelEditBranchInv.Name = "linkLabelEditBranchInv";
            this.linkLabelEditBranchInv.Size = new System.Drawing.Size(145, 18);
            this.linkLabelEditBranchInv.TabIndex = 2;
            this.linkLabelEditBranchInv.TabStop = true;
            this.linkLabelEditBranchInv.Text = "edit Branch Inevntory";
            this.linkLabelEditBranchInv.VisitedLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(34)))), ((int)(((byte)(37)))));
            this.linkLabelEditBranchInv.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabelEditBranchInv_LinkClicked);
            this.linkLabelEditBranchInv.MouseLeave += new System.EventHandler(this.linkLabelEditBranchInv_MouseLeave);
            this.linkLabelEditBranchInv.MouseHover += new System.EventHandler(this.linkLabelEditBranchInv_MouseHover);
            // 
            // uscBranchInventoryInfo1
            // 
            this.uscBranchInventoryInfo1.BackColor = System.Drawing.Color.White;
            this.uscBranchInventoryInfo1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uscBranchInventoryInfo1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.uscBranchInventoryInfo1.Location = new System.Drawing.Point(8, 8);
            this.uscBranchInventoryInfo1.Name = "uscBranchInventoryInfo1";
            this.uscBranchInventoryInfo1.Size = new System.Drawing.Size(644, 320);
            this.uscBranchInventoryInfo1.TabIndex = 0;
            // 
            // frmShowBranchInventory
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.ClientSize = new System.Drawing.Size(700, 508);
            this.Controls.Add(this.bClose);
            this.Controls.Add(this.pnlCard);
            this.Controls.Add(this.ibShowBranchInventory);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "frmShowBranchInventory";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Branch Inventory Details";
            this.Load += new System.EventHandler(this.frmShowBranchInventory_Load);
            this.pnlCard.ResumeLayout(false);
            this.pnlCard.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private FontAwesome.Sharp.IconButton ibShowBranchInventory;
        private System.Windows.Forms.Panel pnlCard;
        private uscBranchInventoryInfo uscBranchInventoryInfo1;
        private ReaLTaiizor.Controls.HopeButton bClose;
        private LinkLabel lilbShowProduct;
        private ReaLTaiizor.Controls.LinkLabelEdit linkLabelEditBranchInv;
    }
}